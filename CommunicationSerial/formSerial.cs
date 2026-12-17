using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CommunicationSerial
{
    public partial class formSerial : Form
    {
        public formSerial()
        {
            InitializeComponent ();
            Init ();
        }
        public formSerial(CSerialManage obj)
        {
            InitializeComponent ();
            serial = obj;
            Init ();
        }
        public CSerialManage serial;
        private string serialPortName;
        bool isContinueRevData = false;

        private void Init()
        {
            if (serial == null)
                serial = new CSerialManage ();
            serial.updateReceiveData += processRev;//绑定接收

            string[] strAllSerial;
            serial.GetAllSerial (out strAllSerial);
            comboBox_Ports.Items.Clear ();
            comboBox_Ports.Items.AddRange (strAllSerial);

            //显示串口
            if (comboBox_Ports.Items.Count > 0)
                comboBox_Ports.SelectedIndex = 0;
            for (int i= 0; i < comboBox_Ports.Items.Count; i++)
            {
                if(comboBox_Ports.Items[i].ToString() == serial.mPort)
                {
                    comboBox_Ports.SelectedIndex = i;
                }
            }
            //显示波特率
            if (comboBox_BaudRate.Items.Count > 0)
                comboBox_BaudRate.SelectedIndex = 0;
            for (int i = 0; i < comboBox_BaudRate.Items.Count; i++)
            {
                if (comboBox_BaudRate.Items[i].ToString () == serial.mBaudRate)
                    comboBox_BaudRate.SelectedIndex = i;
            }
            //显示数据位
            if (comboBox_DataBits.Items.Count > 0)
                comboBox_DataBits.SelectedIndex = 0;
            for(int i = 0; i < comboBox_DataBits.Items.Count; i++)
            {
                if (comboBox_DataBits.Items[i].ToString () == serial.mDataBits) 
                    comboBox_DataBits.SelectedIndex = i;
            }
            //显示校验位
            if (comboBox_Parity.Items.Count > 0)
                comboBox_Parity.SelectedIndex = 0;
            for(int i = 0; i < comboBox_Parity.Items.Count; i++)
            {
                if (comboBox_Parity.Items[i].ToString () == serial.mParity.ToString ())
                    comboBox_Parity.SelectedIndex = i;                   
            }
            //显示停止位
            if (comboBox_StopBit.Items.Count > 0)
                comboBox_StopBit.SelectedIndex = 0;
            for(int i = 0; i < comboBox_StopBit.Items.Count; i++)
            {
                string strStopBit = "0";
                switch(serial.mStopBit)
                {
                    case System.IO.Ports.StopBits.None:
                        strStopBit = "0";
                        break;
                    case System.IO.Ports.StopBits.One:
                        strStopBit = "1";
                        break;
                    case System.IO.Ports.StopBits.Two:
                        strStopBit = "2";
                        break;
                    case System.IO.Ports.StopBits.OnePointFive:
                        strStopBit = "1.5";
                        break;
                }
                if (comboBox_StopBit.Items[i].ToString () == strStopBit)
                    comboBox_StopBit.SelectedIndex = i;
            }
            //16进制接收
            if (serial.mIsRevHexData == true)
                checkBox_IsHex.Checked = true;
            //16进制发送
            if (serial.mIsSendHexData == true)
                checkBox_SendHex.Checked = true;
            if(serial.m_IsOpen == true)
            {
                if (serial.GetSerialPortSatae () == true)
                {
                    //记录当前打开的串口名
                    serialPortName = serial.mPort;
                    comboBox_Ports.Text = serial.mPort;
                    button_OpenSerialPort.Text = "关闭串口";
                    button_OpenSerialPort.BackColor = Color.DarkGreen;
                }
                else
                {                    
                    button_OpenSerialPort.Text = "打开串口";
                    button_OpenSerialPort.BackColor = Color.White;
                }
            }
           
            //创建读取线程
            //CreateRevThread ();
        }

        private void CreateRevThread()
        {
            //Thread t1 = new Thread (processRev);
            //isContinueRevData = true;
            //t1.Start ();
            return;
        }

        //线程读取函数
        private void processRev(string strRevData, string portName)
        {
           
                Thread.Sleep (20);
            if (serial == null)
                return;
            if (serial.GetSerialPortSatae() != true)
                return;
                               
            if( strRevData != null && strRevData != "")
              {
                    RevDataShow (strRevData);
              }
            
        }

        //用来判断热插拔
        protected override void WndProc(ref Message m)
        {
            if (serial == null)
                return;
                //WM_DEVICECHANGE
                if (m.Msg == 0x0219){//设备改变
                if (m.WParam.ToInt32() == 0x8004) {//USB串口拔出
                    string[] ports;
                    serial.GetAllSerial (out ports);//获取所有
                    comboBox_Ports.Items.Clear ();
                    comboBox_Ports.Items.AddRange (ports);
                    if(button_OpenSerialPort.Text != "打开串口") {//用户已经打开串口
                        if(serial.GetSerialPortSatae() != true) {//用户打开的串口被关闭
                            button_OpenSerialPort.Text = "打开串口";
                            button_OpenSerialPort.BackColor = Color.White;
                            serial.CloseSerial ();
                            comboBox_Ports.SelectedIndex = comboBox_Ports.Items.Count > 0 ? 0 : -1;
                        }
                        else
                        {
                            comboBox_Ports.Text = serial.mPort;//显示用户打开的串口
                        }
                    }
                    else {//用户没有开串口
                        comboBox_Ports.SelectedIndex = comboBox_Ports.Items.Count > 0 ? 0 : -1;
                    }
                 }
                 else if(m.WParam.ToInt32() == 0x8000) {//串口插入
                    string[] ports;
                    serial.GetAllSerial (out ports);//获取所有
                    comboBox_Ports.Items.Clear ();
                    comboBox_Ports.Items.AddRange (ports);
                    if (button_OpenSerialPort.Text != "打开串口"){//用户已经打开串口
                        comboBox_Ports.Text = serial.mPort;//打开用户打开的串口
                    }
                    else {
                        comboBox_Ports.SelectedIndex = comboBox_Ports.Items.Count > 0 ? 0 : -1; 
                    }
                 }
            }           
            base.WndProc (ref m);
        }

        private void button_OpenSerialPort_Click(object sender, EventArgs e)
        {
            if (button_OpenSerialPort.Text != "打开串口")
            {
                serial.CloseSerial ();
                button_OpenSerialPort.Text = "打开串口";
                button_OpenSerialPort.BackColor = Color.White;
                return;
            }
               
            serial.mPort = comboBox_Ports.Text;
            serial.mBaudRate = comboBox_BaudRate.Text;
            serial.mDataBits = comboBox_DataBits.Text;
            if (comboBox_Parity.Text == "None")
                serial.mParity = System.IO.Ports.Parity.None;
            else if (comboBox_Parity.Text == "Odd")
                serial.mParity = System.IO.Ports.Parity.Odd;
            else if (comboBox_Parity.Text == "Even")
                serial.mParity = System.IO.Ports.Parity.Even;
            if (comboBox_StopBit.Text == "0")
                serial.mStopBit = System.IO.Ports.StopBits.None;
            else if (comboBox_StopBit.Text == "1")
                serial.mStopBit = System.IO.Ports.StopBits.One;
            else if (comboBox_StopBit.Text == "2")
                serial.mStopBit = System.IO.Ports.StopBits.Two;
            else if (comboBox_StopBit.Text == "1.5")
                serial.mStopBit = System.IO.Ports.StopBits.OnePointFive;            
            bool bret = serial.OpenSerial ();
            if (bret == true)
            {
                button_OpenSerialPort.Text = "关闭串口";
                button_OpenSerialPort.BackColor = Color.DarkGreen;
            }
                
            else
            {
                button_OpenSerialPort.Text = "打开串口";
                button_OpenSerialPort.BackColor = Color.White;
                MessageBox.Show ("打开串口失败");
            }
                
        }
        private void RevDataShow(string str)
        {
            if (!this.IsHandleCreated)
                return;
            Invoke (new Action (() =>
            {
                string data = "Rev:" + str;
                textBox_Receive.AppendText (data);
                textBox_Receive.AppendText ("\r\n");
            }));
        }
        private void button_ClearReceIveArea_Click(object sender, EventArgs e)
        {
            textBox_Receive.Clear ();
        }
        private void checkBox_IsHex_CheckedChanged(object sender, EventArgs e)
        {
            if(serial!= null)
            {
                serial.mIsRevHexData = checkBox_IsHex.Checked;
            }

        }

        private void button_Send_Click(object sender, EventArgs e)
        {
            string str = textBox_Send.Text;
            if(serial != null)
            {
                if(serial.GetSerialPortSatae() == true)
                {
                    serial.SendData (str);
                    textBox_Receive.AppendText("Send:" + str);
                }
            }
        }
        private void button_ClearSendArea_Click(object sender, EventArgs e)
        {
            textBox_Send.Clear ();
        }

        private void checkBox_SendHex_CheckedChanged(object sender, EventArgs e)
        {
            if(serial != null)
            {
                serial.mIsSendHexData = checkBox_SendHex.Checked;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog dlg = new FolderBrowserDialog ();
            
            if(dlg.ShowDialog() == DialogResult.OK)
            {
                textBox1.Text = dlg.SelectedPath;
            }
        }

        private void button_Save_Click(object sender, EventArgs e)
        {
            string strPath = textBox1.Text;
            if (strPath == "")
                return;
            if(serial != null)
            {
                serial.Save (strPath, 0);
            }
        }
        private void button_Load_Click(object sender, EventArgs e)
        {
            string strPath = textBox1.Text;
            if (strPath == "")
                return;
            if (serial != null)
            {
                serial.Load (strPath, 0);
            }
        }
        private void formSerial_FormClosing(object sender, FormClosingEventArgs e)
        {
            //串口连续读取状态标志位，结束读取线程
            isContinueRevData = false;
            Thread.Sleep (100);
            if (serial != null)
            {
                serial.updateReceiveData -= processRev;
                //清空委托列表
                //Delegate[] delArray = serial.updateReceiveData.GetInvocationList ();
                //for(int i=0; i < delArray.Length; i++)
                //{
                //   serial.updateReceiveData -= delArray[i] as CSerialManage.UpdateRevData;
                //}
                //清空委托列表
                //foreach( Delegate item in delArray)
                //{
                //    item.DynamicInvoke ();
                //}
            }
        }
    }
}
