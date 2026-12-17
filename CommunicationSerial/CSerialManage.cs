
//using LogNetD;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace CommunicationSerial
{
    //串口管理类
    public class CSerialManage
    {
        public CSerialManage()
        {
            
        }
        
        public delegate void UpdateRevData(string RevData, string portName);
        public delegate void UpdateSendData(string sendData, string portName);
        public delegate void UpdateException(Exception e, string portName);
        public delegate void UpdateError(string error, string portName);
        public delegate void UpdateInfo(string info, string portName);
        [XmlIgnore]
        public UpdateRevData updateReceiveData;
        [XmlIgnore]
        public UpdateSendData updateSendData;
        [XmlIgnore]
        public UpdateException updateException;
        [XmlIgnore]
        public UpdateError updateError;
        [XmlIgnore]
        public UpdateInfo updateInfo;
        //[XmlIgnore]
        //public static ILogNet LogNet;
        #region 用户数据区
        [XmlIgnore]
        public static readonly string[] m_strArrayBaudRate = new string[] { "1200", "2400", "4800", "9600", "19200", "38400","57600", "115200" };
        [XmlIgnore]
        public static readonly string[] m_dArrayStopBit = new string[] { "0", "1", "1.5", "2" };
        [XmlIgnore]
        public static readonly string[] m_strArrayParity = new string[] { "None", "Odd", "Even" };
        [XmlIgnore]
        public static readonly string[] m_strArrayDataBits = new string[] { "5", "6", "7", "8" };

        public string mPort { get; set; } = "COM1";
        //波特率
        public string mBaudRate { get; set; } = m_strArrayBaudRate[6];
        //数据位
        public string mDataBits { get; set; } = m_strArrayDataBits[3];
        //校验位
        public Parity mParity { get; set; } = Parity.None;
        //停止位
        public StopBits mStopBit { get; set; } = StopBits.One;
        //接收的数据是否为16进制数
        public bool mIsRevHexData { get; set; } = false;
        //发送的数据是16进制数
        public bool mIsSendHexData { get; set; } = false;

        //是否已经打开        
        public bool m_IsOpen = false;

        object m_DataLock = new object();
        //串口对象
        [XmlIgnore]
        SerialPort m_serialPort = null;


        [XmlIgnore]
        Task ReceiveInfoTask;

        CancellationTokenSource canceltokenSourceMesState;

        [XmlIgnore]
        //List<string> m_lstrReceiveData = new List<string> ();
        System.Collections.Queue m_lstrReceiveData = new System.Collections.Queue();

        [XmlIgnore]
        System.Collections.Concurrent.ConcurrentQueue<string> m_lstrReceiveMsg = new System.Collections.Concurrent.ConcurrentQueue<string>();
        #endregion
        /// <summary>
        /// 字符数组转16进制字符串
        /// </summary>
        /// <param name="bytes"></param>
        /// <returns></returns>
        public static string byteToHexStr(byte[] bytes )
        {
            string resultStr = "";
            try {
                if(bytes != null)
                {
                    for(int i = 0;  i < bytes.Length; i++)
                    {
                        resultStr += bytes[i].ToString ("X2");
                    }
                }
            }
            catch(Exception ex)
            {
                return resultStr;
            }
            return resultStr;
        }
        public static byte[] strToHexByte(string hexString)
        {
            byte[] resultBytes = null;
            try
            {
                //清除空格
                hexString = hexString.Replace (" ", "");
                if ((hexString.Length % 2) != 0)//奇数
                {
                   resultBytes = new byte[(hexString.Length + 1) / 2];
                   for(int i = 0; i < (hexString.Length  + 1)/ 2; i++)
                   {
                        resultBytes[i] = Convert.ToByte (hexString.Substring (i * 2, 2), 16);
                   }
                    resultBytes[resultBytes.Length - 1] = Convert.ToByte (hexString.Substring (hexString.Length - 1, 1).PadLeft (2, '0'), 16);
                }
                else //偶数
                {
                    resultBytes = new byte[hexString.Length / 2];
                    for(int i= 0; i < resultBytes.Length; i++)
                    {
                        resultBytes[i] = Convert.ToByte (hexString.Substring (i * 2, 2), 16);
                    }
                }
            }
            catch(Exception ex)
            {
                return resultBytes;
            }
            return resultBytes;
        }

        //串口接收回调函数
        private void DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                //System.Threading.Thread.Sleep(50);
                //获取可以读取的字节数
                int len = m_serialPort.BytesToRead;
                //创建缓存数据数组
                byte[] buff = new byte[len];
                //读取数据到buff
                m_serialPort.Read(buff, 0, len);
                string revData = "";
                if (mIsRevHexData == true)
                {
                    revData = byteToHexStr(buff);                   
                }
                else
                {
                    revData = Encoding.Default.GetString(buff); //buff根据Ascii表转string                   
                }
                //if (updateReceiveData != null)
                //    updateReceiveData(revData, mPort);
                lock (m_lstrReceiveData)
                {
                    //m_lstrReceiveData.Add(m_strReceiveData);
                    m_lstrReceiveData.Enqueue(revData);
                }
                m_lstrReceiveMsg.Enqueue((string)revData.Clone());
                //m_lstrReceiveData.Enqueue(revData);
            }
            catch(Exception ex)
            {
                if (updateException != null)
                    updateException(ex, mPort);
                if (updateError != null)
                    updateError("错误:接收串口信息异常:" + ex.ToString(), mPort);
            }                   
        }
        /// <summary>
        /// 获取接收的数据
        /// </summary>
        /// <param name="strData"></param>
        /// <returns></returns>
        public bool ReceiveData(out string strData)
        {
            strData = "";
            try
            {
                //Task<string> rst = Task.Run(() =>
                //{
                string Rst = "";

                int nNumReceive = m_lstrReceiveData.Count;
                lock(m_lstrReceiveData)
                {
                    for (int i = 0; i < nNumReceive; i++)
                    {
                        Rst += (string)m_lstrReceiveData.Dequeue();
                    }
                }

                if (nNumReceive > 0)
                {
                    if (updateInfo != null)
                        updateInfo("接收到数据数:" + nNumReceive + "数据:" + Rst, mPort);
                }

                strData = Rst;
            }
            catch (Exception ex)
            {
                if (updateError != null)
                    updateError("错误:串口解析数据异常:" + ex.ToString(), mPort);
                return false;
            }
            return true;
        }

        /// <summary>
        /// 清空当前接收的数据
        /// </summary>
        public void ClearReceiveData()
        {        
            int length = m_lstrReceiveData.Count;
            lock(m_lstrReceiveData)
            {
                for (int i = 0; i < length; i++)
                {
                    string data = (string)m_lstrReceiveData.Dequeue();
                    if (updateInfo != null)
                        updateInfo("清空已接收数据:" + data, mPort);
                }
            }
        }
        void ReceiveLogInfo(CancellationToken ct)
        {
            while (true)
            {
                try
                {
                    //task取消
                    if (ct.IsCancellationRequested)
                    {
                        return;
                    }
                    string data = string.Empty;
                    while (m_lstrReceiveMsg.TryDequeue(out data))
                    {
                        if (updateReceiveData != null)
                            updateReceiveData(data, mPort);
                    }
                }
                catch (Exception ex)
                {
                    Task.Delay(500).Wait();
                }
                Task.Delay(50).Wait();
            }
        }
        void StartTask()
        {
            try
            {
                if (canceltokenSourceMesState != null) canceltokenSourceMesState.Dispose();
                if (ReceiveInfoTask != null) ReceiveInfoTask.Dispose();
                canceltokenSourceMesState = new CancellationTokenSource();
                ReceiveInfoTask = new Task(new Action(() => ReceiveLogInfo(canceltokenSourceMesState.Token)), canceltokenSourceMesState.Token);
                ReceiveInfoTask.Start();
            }
            catch (Exception ex)
            {
                if (updateError != null)
                {
                    updateError(ex.ToString(), mPort);
                }
            }
        }
        void EndTask()
        {
            try
            {
                if (canceltokenSourceMesState != null)
                {
                    if(canceltokenSourceMesState.IsCancellationRequested == false)
                        canceltokenSourceMesState.Cancel();
                }
                Thread.Sleep(1000);
            }
            catch (Exception ex)
            {
                if (updateError != null)
                {
                    updateError(ex.ToString(), mPort);
                }
            }
        }
        /// <summary>
        /// 获取当前所有可用串口
        /// </summary>
        /// <param name="ports"></param>
        /// <returns></returns>
        public bool GetAllSerial(out string[] ports)
        {
            //获取电脑可用串口号
            ports = SerialPort.GetPortNames ();
            return true;
        }
        /// <summary>
        /// 打开串口
        /// </summary>
        /// <returns></returns>
        public bool OpenSerial()
        {
            try {
                //CloseSerial ();
                if (m_serialPort == null || m_serialPort.IsOpen == false)
                {
                    m_serialPort = new SerialPort (mPort);
                    m_serialPort.BaudRate = int.Parse (mBaudRate);
                    m_serialPort.DataBits = int.Parse (mDataBits);
                    m_serialPort.Parity = (Parity)mParity;
                    m_serialPort.StopBits = (StopBits)mStopBit;
                    m_serialPort.WriteTimeout = 500;
                    m_serialPort.ReceivedBytesThreshold = 1;
                    m_serialPort.Open ();
                    m_serialPort.DataReceived += DataReceived;
                    m_IsOpen = true;
                    StartTask();
                }
                else
                {
                    MessageBox.Show ("串口::" + mPort + "已经打开!", "提示");
                    if (updateInfo != null)
                    {
                        updateInfo("串口操作:已经打开串口", mPort);
                    }
                    return false;
                }
                if(updateInfo != null)
                {
                    updateInfo("打开串口:" + mPort, mPort);
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show ("串口::" + mPort + "打开失败", "提示!");
                m_IsOpen = false;
                if (updateException != null)
                    updateException(ex, mPort);
                if (updateError != null)
                    updateError("错误:打开串口异常:" + ex.ToString(), mPort);
                return false;
            }
            return true;
        }
        /// <summary>
        /// Parity检验位，0无检验，1奇校验,2偶校验，3将奇偶校验位保留为1， 4将奇偶校验位保留为0
        /// StopBit停止位,0无停止位，1一个停止位，2两个停止位，3一点五个停止位
        /// </summary>
        /// <param name="Port"></param>
        /// <param name="BaudRate"></param>
        /// <param name="DataBit"></param>
        /// <param name="Parity"></param> 
        /// <param name="StopBit"></param>
        /// <returns></returns>
        public bool OpenSerial(string Port, int BaudRate, int DataBit, int Parity, int StopBit)
        {
            try
            {
                //CloseSerial ();
                if (m_serialPort == null || m_serialPort.IsOpen == false)
                {
                    m_serialPort = new SerialPort (Port);
                    m_serialPort.BaudRate = BaudRate;
                    m_serialPort.DataBits = DataBit;

                    m_serialPort.Parity = (Parity)Parity;
                    m_serialPort.StopBits = (StopBits)StopBit;
                    m_serialPort.WriteTimeout = 500;
                    m_serialPort.ReceivedBytesThreshold = 1;
                    m_serialPort.Open ();
                    m_serialPort.DataReceived += DataReceived;

                    mBaudRate = BaudRate.ToString();
                    mDataBits = DataBit.ToString ();
                    mParity = (Parity)Parity;
                    mStopBit = (StopBits)StopBit; 

                    m_IsOpen = true;
                    StartTask();
                }
                else
                {
                    MessageBox.Show ("串口" + mPort + "已经打开!", "提示");
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show ("打开失败" , "提示!");
                m_IsOpen = false;
                if (updateException != null)
                    updateException(ex, mPort);
                if (updateError != null)
                    updateError("错误:打开串口异常:" + ex.ToString(), mPort);
                return false;
            }
            return true;
        }
        /// <summary>
        /// 关闭串口
        /// </summary>
        /// <returns></returns>
        public bool CloseSerial()
        {
            try
            {
                EndTask();
                if (m_serialPort != null  )
                {
                    if(m_serialPort.IsOpen == true)
                    {
                        m_serialPort.DataReceived -= DataReceived;
                        m_serialPort.Close ();                       
                    }                   
                    m_serialPort.Dispose ();
                    m_serialPort = null;
                    m_IsOpen = false;

                    Console.WriteLine("串口关闭");

                }

            }
            catch(Exception ex)
            {
                MessageBox.Show (ex.ToString ());
                m_IsOpen = false;
                if (updateException != null)
                    updateException(ex, mPort);
                if (updateError != null)
                    updateError("错误:关闭串口异常:" + ex.ToString(), mPort);
                return false;
            }
            return true;
        }

        public bool GetSerialPortSatae()
        {
            if (m_serialPort == null)
            {
               // m_IsOpen = false;
                return false;
            }
            if (m_serialPort.IsOpen != true)
            {
               // m_IsOpen = false;
                return false;
            }
            return true;
        }
       

        /// <summary>
        /// 发送数据
        /// </summary>
        /// <param name="strData"></param>
        /// <returns></returns>
        public bool SendData(string strData)
        {
            if (m_serialPort == null)
            {
                m_IsOpen = false;
                return false;
            }
               
            if (m_serialPort.IsOpen != true)
            {
                m_IsOpen = false;
                return false;
            }
            try
            {
               if(m_serialPort.IsOpen == true)
               {
                    ClearReceiveData();
                    if (strData.Length > 0 )
                    {
                        if(mIsSendHexData == true)
                        {
                            byte[] byt = strToHexByte (strData);
                            m_serialPort.Write (byt, 0, byt.Length);
                        }
                        else
                        {
                            m_serialPort.Write (strData);
                        }
                    }
                    if (updateSendData != null)
                        updateSendData(strData, mPort);
               }
               else
               {
                    return false;
               }
            }
            catch(Exception ex)
            {
                if (updateException != null)
                    updateException(ex, mPort);
                if (updateError != null)
                    updateError("错误:发送串口信息异常:" + ex.ToString(), mPort);
                return false;
            }
            return true;
        }     
        public bool Save(string strSavePath, int index)
        {
            try
            {
                string strFullPath = strSavePath + "\\SerialCommunication_" + index.ToString () + ".xml";
                string dir = Path.GetDirectoryName (strFullPath);
                if (!Directory.Exists (dir))
                    Directory.CreateDirectory (dir);
                if (strFullPath.Trim ().Length == 0)
                    return false;              
                XmlSerializer xs = new XmlSerializer (typeof (CSerialManage));
                using (FileStream fs = new FileStream (strFullPath, FileMode.Create))
                {
                    xs.Serialize (fs, this);
                    fs.Close ();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show ("序列化保存时出错，出错原因为：" + ex.ToString ());
                return false;
            }
            return true;
        }
        public bool Load(string strLoadPath, int index)
        {
            try {
                string strFullPath = strLoadPath + "\\SerialCommunication_" + index.ToString () + ".xml";
                if (File.Exists (strFullPath) == false)
                {
                    return false;
                }
                CSerialManage obj = new CSerialManage ();
                XmlSerializer xml = new XmlSerializer (typeof (CSerialManage));
                using (FileStream fs = new FileStream (strFullPath, FileMode.Open))
                {
                    obj = (CSerialManage)xml.Deserialize (fs);
                    fs.Close ();
                }
                this.mPort = obj.mPort;
                this.mBaudRate = obj.mBaudRate;
                this.mDataBits = obj.mDataBits;
                this.mIsRevHexData = obj.mIsRevHexData;
                this.mIsSendHexData = obj.mIsSendHexData;
                this.mParity = obj.mParity;
                this.mStopBit = obj.mStopBit;
                this.m_IsOpen = obj.m_IsOpen;
                if(true == m_IsOpen )
                {
                    if(this.GetSerialPortSatae() != true)
                        this.OpenSerial ();
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show ("序列化保存时出错，出错原因为：" + ex.ToString ());
                return false;
            }
            return true;
        }
    }
}
