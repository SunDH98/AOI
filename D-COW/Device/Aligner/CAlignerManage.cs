using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunicationSerial;
using System.Threading;
using System.Windows.Forms;
using System.Xml.Serialization;
using CameraFactory;
using System.IO;

namespace D_AOISystem.Device.Aligner
{
    public class CAlignerManage
    {
        //Aligner使用到的指令集
        public enum CommandInstruction
        {
            
            ORG, //回零          
            DWL, //设置轴偏移指令参数         
            //UWL, //读取设置的轴偏移参数           
            ALG, //执行寻边           
            RST,//回到待命状态
           
            WFS, //设置片大小
           
            WFT, //设置片类型

            VVN, //打开真空

            VVF, //关闭真空

            LON, //打开LED

            LOF, //关闭LED

            WCH, //检测wafer是否存在

            ALS, //寻边，然后移动到指定的内部参数值位置

            ASS, //减速停止

            AES, //急停

            ERR, //获取错误状态

            DRT, //复位错误状态
            
            IDO, //检查控制器的状态, 16hex bit0: run , bit1: stop, bit2: check origin status, bit4: error status, bit5: bit6: vacuum on

            //ALX, //寻边后,移动或旋转到指定的位置

           // CEN, //移动到中心
        }
        public enum WaferSize
        {
            inch_0 = 0,
            inch_2 = 2,
            inch_4 = 4,
            inch_6 = 6,
            inch_8 = 8,
        }
        public enum WaferType
        {
            None = 0,
            //凹口
            notch = 1,
            //平边
            flat = 2,
        }
        public enum WaferOffsetPostionNum
        {
            Num_1 = 1,
            Num_2,
            Num_3,
            Num_4,
            Num_5,
            Num_6,
            Num_7,
            Num_8,
            Num_9,
            Num_10,
        }
        //常用错误码
        private enum ErrorTableNo
        {
            No_NoData,//没有获取到错误信息
            No_000, //无错误
            No_002, //回零未完成
            No_003, //真空异常
            No_004, //突发异常停止
            No_216, //wafer超出感应器操作位
            No_217, //回零存在wafer
        }

        public CAlignerManage()
        {

        }
        public CAlignerManage( CSerialManage obj)
        {
            m_serialManage = obj;
        }

        /// <summary>
        /// 状态项
        public WaferType m_WaferType { get; set; } = WaferType.None;
        public WaferSize m_WaferSize { get; set; } = WaferSize.inch_0;
        public double m_XOffset { get; set; } = 0;
        public double m_YOffset { get; set; } = 0;
        public double m_ROffset { get; set; } = 0;
        public int m_OffsetPositionNum { get; set; } = (int)WaferOffsetPostionNum.Num_1;

        [XmlIgnore]
        private static bool isGoHome = false;
        private string ToolNmae = "Aligner";
        //串口对象
        //[XmlIgnore]
        public CSerialManage m_serialManage = new CSerialManage ();
   
        /// <summary>
        /// 初始化
        /// </summary>
        /// <returns></returns>
        public bool Init()
        {
            SetWaferSize (m_WaferSize);
            SetWaferType (m_WaferType);
            SetParammeter (m_OffsetPositionNum, m_XOffset, m_YOffset, m_ROffset);
            return true;
        }
        /// <summary>
        /// 获取串口对象
        /// </summary>
        /// <returns></returns>
        public CSerialManage GetSerialInstance()
        {
            return m_serialManage;
        }
        /// <summary>
        /// 设置串口对象
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public bool SetSerialInstance(CSerialManage obj)
        {
            m_serialManage = obj;
            return true;
        }
    
        /// <summary>
        /// 获取错误枚举类型的错误码
        /// </summary>
        /// <param name="erTable"></param>
        /// <returns></returns>
        private string ParseErrorTableNo(ErrorTableNo erTable)
        {
            string strErTable = erTable.ToString ();
            string strErrorNo = strErTable.Substring (3, strErTable.Length - 3);
            return strErrorNo;    
        }
        private string RecieveOverTime(int overtime, int dataLenght)
        {
            string strRevData = "";
            bool bret = false;
            int OverTime = overtime; //设置10s超时
            System.Diagnostics.Stopwatch stopwatch = new System.Diagnostics.Stopwatch ();
            stopwatch.Start ();
            //等待回原
            while (true)
            {
                Thread.Sleep (100);
                bret = m_serialManage.ReceiveData (out strRevData);
                //if(strRevData.Length > 0)
                // Console.WriteLine("测试数据长度::" + strRevData.Length);
                if (strRevData.Length > dataLenght)
                {
                    stopwatch.Stop ();
                    break;
                }
                long curTime = stopwatch.ElapsedMilliseconds;
                if (curTime >= OverTime)
                {
                    stopwatch.Stop();

                    Log.Error("Aligner::寻边器接收数据超时");

                    break;
                }
            }
            return strRevData;
        }
        public bool Run()
        {
            try
            {
                if (isGoHome != true)
                {
                    Log.Error("Aligner::寻边器未回零");
                    return false;
                }
                bool bret = false;
                int nretSum = 0;
                //判断wafer是否在设备上
                //bret = GetWaferState ();
                //if (bret != true)
                //    return false;               
                ////寻边
                //bret =  Align ();
                //nretSum += bret == true ? 0 : 1;
                //进行偏移
                //清除报警
                bret = RestError();
                //复位
                bret = Rest();

                bret = AlignAndMoveSpecifyPositonInternal (m_OffsetPositionNum);
                nretSum += bret == true ? 0 : 1;
               
                //nretSum += bret == true ? 0 : 1;
                if (nretSum == 0)
                    return true;
                else
                    return false;
            }
            catch(Exception ex)
            {
                return false;
            }
            
            return true;
        }
        /// <summary>
        /// 回零
        /// </summary>
        /// <returns></returns>
        public bool GoHome(ref string mes)
        {
            if (m_serialManage == null)
            {

                Log.Error("Aligner::串口对象为NULL");

                mes += "Aligner::串口对象为NULL\r\n";
                return false;
            }

            if (m_serialManage.GetSerialPortSatae() != true)
            {

                Log.Error("Aligner::串口未打开");

                mes += "Aligner::串口未打开\r\n";
                return false;
            }

            bool bret = false;
            int nRetSum = 0;
            RestError();
            string Command = CommandInstruction.ORG.ToString() + "\r\n";

            m_serialManage.ClearReceiveData();
            bret = m_serialManage.SendData(Command);
      
            string strRevData = "";

            int OverTime = 10000; //设置10s超时

            strRevData = RecieveOverTime(OverTime, 3);
            if (strRevData != Command)
            {
                //回零失败
                string strErrorNo = GetErrorStatus();
                if (ParseErrorTableNo(ErrorTableNo.No_217) == strErrorNo)
                {
                    Log.Error("Aligner::寻边器回零失败,设备内还存在wafer,错误码::" + strErrorNo);
                    //MessageBox.Show("寻边器回零失败,设备内还存在wafer,错误码::" + strErrorNo);
                    mes += "Aligner::寻边器回零失败,设备内还存在wafer,错误码::" + strErrorNo + "\r\n";
                    isGoHome = false;
                    return false;
                }
                else
                {

                    Log.Error("Aligner::寻边器回零失败,接收信息为::" + strRevData);
                    //MessageBox.Show("寻边器回零失败，错误码::" + strErrorNo);
                    mes += "Aligner::寻边器回零失败,接收信息为::" + strRevData + "\r\n";
                    isGoHome = false;
                    return false;
                }
            }
            isGoHome = true;
            //复位
            bret = Rest();
            if (bret != true)
            {
                string strErrorNo = GetErrorStatus();
                //MessageBox.Show("寻边器回准备位失败，错误码状态为::" + strErrorNo);
                mes += "Aligner::寻边器回准备位失败，错误码状态为::" + strErrorNo + "\r\n";
            }
            else
            {
                Log.Info("Aligner::寻边器回零成功");
            }
            return bret;
        }
        /// <summary>
        /// 复位，上料前去到开始位置
        /// </summary>
        /// <returns></returns>
        public bool Rest()
        {
            if (m_serialManage == null)
                return false;
            if (m_serialManage.GetSerialPortSatae () != true)
                return false;
            string Command = CommandInstruction.RST.ToString () + "\r\n";

            m_serialManage.ClearReceiveData();
            m_serialManage.SendData (Command);
            //Thread.Sleep (1000);
            
            string strRevData = "";
            strRevData = RecieveOverTime (2000, 3);
            //m_serialManage.ReceiveData (out strRevData);
            if (Command != strRevData)
            {
                //MessageBox.Show("复位失败");
                return false;
            }               
            return true;
        }
        /// <summary>
        /// 寻边
        /// </summary>
        /// <returns></returns>
        public bool Align()
        {
            if (m_serialManage == null)
                return false;
            if (m_serialManage.GetSerialPortSatae () != true)
                return false;
            string Command = CommandInstruction.ALG.ToString () + "\r\n";
            m_serialManage.ClearReceiveData();
            m_serialManage.SendData (Command);
            //Thread.Sleep (10000);
            string strRevData = "";
            int OverTime = 15000; //设置10s超时
            //System.Diagnostics.Stopwatch stopwatch = new System.Diagnostics.Stopwatch ();
            //stopwatch.Start ();
            ////等待回原
            //while (true)
            //{
            //    long curTime = stopwatch.ElapsedMilliseconds;
            //    if (curTime >= OverTime)
            //    {
            //        stopwatch.Stop ();
            //        //超时跳出
            //        break;
            //    }
            //    m_serialManage.ReceiveData (out strRevData);
            //    if (strRevData.Length > 3)
            //    {
            //        stopwatch.Stop ();
            //        break;
            //    }
            //}
            strRevData = RecieveOverTime (OverTime, 3);
            if (Command != strRevData)
                return false;
            return true;
        }
        /// <summary>
        /// 寻边后移动到内部设置的位置，1-10个位置
        /// </summary>
        /// <param name="num"></param>
        /// <returns></returns>
        public bool AlignAndMoveSpecifyPositonInternal(int num = 1)
        {
            if (m_serialManage == null)
            {
                Log.Error("Aligner::寻边器串口对象为NULL");
                return false;
            }
               
            if (m_serialManage.GetSerialPortSatae () != true)
            {
                Log.Error("Aligner::寻边器串口未连接");
                return false;
            }
               
            string Command = CommandInstruction.ALS.ToString ()+ num.ToString() + "\r\n";
            m_serialManage.ClearReceiveData();
            m_serialManage.SendData (Command);
            //Thread.Sleep (5000);
            string strRevData = "";
            int OverTime = 20000; //设置10s超时
            //System.Diagnostics.Stopwatch stopwatch = new System.Diagnostics.Stopwatch ();
            //stopwatch.Start ();
            ////等待回原
            //while (true)
            //{
            //    long curTime = stopwatch.ElapsedMilliseconds;
            //    if (curTime >= OverTime)
            //    {
            //        stopwatch.Stop ();
            //        //超时跳出
            //        break;
            //    }
            //    m_serialManage.ReceiveData (out strRevData);
            //    if (strRevData.Length > 3)
            //    {
            //        stopwatch.Stop ();
            //        break;
            //    }
            //}
            strRevData = RecieveOverTime (OverTime, 3);
            if ("ALS\r\n" != strRevData)
            {
                Log.Error("Aligner::寻边器寻边失败::接收信息为::" + strRevData);
                return false;
            }
               
            return true;
        }
        public bool SetParammeter(int num = 1, double x = 0, double y = 0, double r = 0)
        {
            if (m_serialManage == null)
                return false;
            if (m_serialManage.GetSerialPortSatae () != true)
                return false;
            try {
                string Command = CommandInstruction.DWL.ToString () + " " + num.ToString () + "," + x.ToString () + "," + y.ToString () + "," + r.ToString () + "\r\n";
                m_serialManage.ClearReceiveData ();
                m_serialManage.SendData (Command);
                //Thread.Sleep (100);
                string strRevData = "";
                strRevData = RecieveOverTime (500, 3);
                //m_serialManage.ReceiveData (out strRevData);
                if ("DWL\r\n" != strRevData)
                    return false;
            }
            catch(Exception ex)
            {
                return false;
            }
            return true;
        }
        /// <summary>
        /// 设置片大小
        /// </summary>
        /// <param name="wafersize"></param>
        /// <returns></returns>
        public bool SetWaferSize(WaferSize wafersize)
        {
            if (m_serialManage == null)
                return false;
            if (m_serialManage.GetSerialPortSatae () != true)
                return false;
            try
            {
                string Command = CommandInstruction.WFS.ToString () + " " + ((int)wafersize).ToString () + "\r\n";
                m_serialManage.ClearReceiveData ();
                m_serialManage.SendData (Command);
                //Thread.Sleep (100);
                string strRevData = "";
                strRevData = RecieveOverTime (500, 3);
                //m_serialManage.ReceiveData (out strRevData);
                if ("WFS\r\n" != strRevData)
                    return false;
            }
           catch(Exception ex)
           {
                return false;
           }
            return true;
        }
        /// <summary>
        /// 获取片大小
        /// </summary>
        /// <param name="wafersize"></param>
        /// <returns></returns>
        public bool GetWaferSize(out WaferSize wafersize)
        {
            wafersize = WaferSize.inch_0;
            if (m_serialManage == null)
                return false;
            if (m_serialManage.GetSerialPortSatae () != true)
                return false;

            string Command = CommandInstruction.WFS.ToString ()  + "\r\n";
            m_serialManage.SendData (Command);
            //Thread.Sleep (100);
            string strRevData = "";
            strRevData = RecieveOverTime (500, 7);
            //m_serialManage.ReceiveData (out strRevData);
            if (strRevData.Length > 9)
            {
                string strSize = strRevData.Substring (9, strRevData.Length - 10);
                int size = int.Parse (strSize);
                if(size < 10)
                {
                    wafersize = (WaferSize)size;
                }
                else {
                    if (size == 50)
                        wafersize = WaferSize.inch_2;
                    else if (size == 100)
                        wafersize = WaferSize.inch_4;
                    else if (size == 150)
                        wafersize = WaferSize.inch_6;
                    else
                        wafersize = WaferSize.inch_8;
                }
            }
            else
            {
                return false;
            }
             
            return true;
        }
        public bool SetWaferType (WaferType wafertype)
        {
            if (m_serialManage == null)
                return false;
            if (m_serialManage.GetSerialPortSatae () != true)
                return false;
            try
            {
                string Command = CommandInstruction.WFT.ToString () + " " + ((int)wafertype).ToString () + "\r\n";
                m_serialManage.ClearReceiveData ();
                m_serialManage.SendData (Command);
                //Thread.Sleep (100);
                string strRevData = "";
                strRevData = RecieveOverTime (500, 3);
                //m_serialManage.ReceiveData (out strRevData);
                if ("WFT\r\n" != strRevData)
                    return false;
            }
            catch(Exception ex)
            {
                return false;
            }
            return true;
        }
        public bool GetWaferType(out WaferType wafertype)
        {
            wafertype = WaferType.None;
            if (m_serialManage == null)
                return false;
            if (m_serialManage.GetSerialPortSatae () != true)
                return false;

            string Command = CommandInstruction.WFT.ToString () + "\r\n";
            m_serialManage.SendData (Command);
            //Thread.Sleep (100);
            string strRevData = "";
            strRevData = RecieveOverTime (500, 3);
            //m_serialManage.ReceiveData (out strRevData);
            if (strRevData.Length > 3)
            {
                string strSize = strRevData.Substring (3, strRevData.Length - 5);
                int size = int.Parse (strSize);
                if(size ==(int) WaferType.notch)
                {
                    wafertype = WaferType.notch;    
                }
                else if(size == (int)WaferType.flat)
                {
                    wafertype = WaferType.flat;
                }
                else {
                    wafertype = WaferType.None;
                }
            }
            else
            {
                return false;
            }

            return true;
        }
        /// <summary>
        /// 清空错误内容
        /// </summary>
        /// <returns></returns>
        public bool RestError()
        {
            if (m_serialManage == null)
                return false;
            if (m_serialManage.GetSerialPortSatae () != true)
                return false;

            string Command = CommandInstruction.DRT.ToString () + "\r\n";
            m_serialManage.ClearReceiveData();
            m_serialManage.SendData (Command);
            //Thread.Sleep (100);
            string strRevData = "";
            strRevData = RecieveOverTime (500, 3);
            //m_serialManage.ReceiveData (out strRevData);
            if (Command != strRevData)
                return false;
            return true;
        }
        /// <summary>
        /// 减速停止
        /// </summary>
        /// <returns></returns>
        public bool StopDecelerate()
        {
            if (m_serialManage == null)
                return false;
            if (m_serialManage.GetSerialPortSatae () != true)
                return false;

            string Command = CommandInstruction.ASS.ToString () + "\r\n";
            m_serialManage.ClearReceiveData();
            m_serialManage.SendData (Command);
            //Thread.Sleep (100);
            string strRevData = "";
            strRevData = RecieveOverTime (500, 3);
            //m_serialManage.ReceiveData (out strRevData);
            if (Command != strRevData)
                return false;
            return true;
        }
        /// <summary>
        /// 急停
        /// </summary>
        /// <returns></returns>
        public bool StopEmergency()
        {
            if (m_serialManage == null)
                return false;
            if (m_serialManage.GetSerialPortSatae () != true)
                return false;

            string Command = CommandInstruction.AES.ToString () + "\r\n";
            m_serialManage.SendData (Command);
            //Thread.Sleep (100);
            string strRevData = "";
            strRevData = RecieveOverTime (500, 3);
            //m_serialManage.ReceiveData (out strRevData);
            if (Command != strRevData)
                return false;
            return true;
        }
        /// <summary>
        /// 真空开关
        /// </summary>
        /// <param name="onOff"></param>
        /// <returns></returns>
        public bool VacuumOperate(bool onOff)
        {
            if (m_serialManage == null)
                return false;
            if (m_serialManage.GetSerialPortSatae () != true)
                return false;

            string Command;
            if (onOff == true)
                Command = CommandInstruction.VVN.ToString () + "\r\n";
            else
                Command = CommandInstruction.VVF.ToString () + "\r\n";
            m_serialManage.ClearReceiveData();

            m_serialManage.SendData (Command);
            //Thread.Sleep (100);
            string strRevData = "";
            strRevData = RecieveOverTime (500, 3);
            //m_serialManage.ReceiveData (out strRevData);
            if (Command != strRevData)
                return false;
            return true;
        }
        /// <summary>
        /// Led开关
        /// </summary>
        /// <param name="onOff"></param>
        /// <returns></returns>
        public bool LedOperate(bool onOff)
        {
            if (m_serialManage == null)
                return false;
            if (m_serialManage.GetSerialPortSatae () != true)
                return false;

            string Command;
            if (onOff == true)
                Command = CommandInstruction.LON.ToString () + "\r\n";
            else
                Command = CommandInstruction.LOF.ToString () + "\r\n";
            m_serialManage.SendData (Command);
            //Thread.Sleep (100);
            string strRevData = "";
            strRevData = RecieveOverTime (500, 3);
            //m_serialManage.ReceiveData (out strRevData);
            if (Command != strRevData)
                return false;
            return true;
        }
        /// <summary>
        /// 获取wafet的状态,true为存在，false为不存在
        /// </summary>
        /// <returns></returns>
        public bool GetWaferState()
        {
            if (m_serialManage == null)
                return false;
            if (m_serialManage.GetSerialPortSatae () != true)
                return false;

            string Command = CommandInstruction.WCH.ToString () + " " + "VR1"+ "\r\n";
            
            m_serialManage.SendData (Command);
            //Thread.Sleep (200);
            string strRevData = "";
            strRevData = RecieveOverTime (700, 3);
            //m_serialManage.ReceiveData (out strRevData);
            if (strRevData.Length > 9)
            {
                string strStatus = strRevData.Substring (9, 1);
                if (strStatus == "1")
                    return true;
                else
                    return false;
            }
            else {
                return false;
            }
                         
        }

        /// <summary>
        /// 获取错误状态码
        /// </summary>
        /// <returns></returns>
        public string GetErrorStatus()
        {
            
            string strNoData = ParseErrorTableNo (ErrorTableNo.No_NoData);
            if (m_serialManage == null)
                return strNoData;
            if (m_serialManage.GetSerialPortSatae () != true)
                return strNoData;

            string strErrorNo = "";

            string Command = CommandInstruction.ERR.ToString ()+"\r\n";
            m_serialManage.SendData (Command);
            //Thread.Sleep (100);
            string strRevData = "";
            //m_serialManage.ReceiveData (out strRevData);
            strRevData = RecieveOverTime (500, 3);
            if (strRevData.Length >= 8)
            {
                string strErrorData = strRevData.Substring (3, strRevData.Length - 5);
                strErrorNo = strErrorData;
            }
            else {
                strErrorNo = strNoData;
            }
            return strErrorNo;
        }
        //检查控制器的状态, 16hex 
        //bit0: run , bit1: stop, bit2: check origin status, bit4: error status, bit5: bit6: vacuum on
        public void CheckAlignStatus()
        {
            if (m_serialManage == null)
                return ;
            if (m_serialManage.GetSerialPortSatae () != true)
                return ;
            string Command = CommandInstruction.IDO.ToString () + " 1" + "\r\n";
            return;
        }

        public bool Save(string strPath,string Recipe)
        {
            bool bret = false;
            try
            {
                string strPathName = strPath + "\\" + Recipe + "\\" + ToolNmae;              
                if (!Directory.Exists (strPathName))
                    Directory.CreateDirectory (strPathName);
                string strFullName = strPathName + "\\" + "Param.xml";

                bret = XMLSerializer<CAlignerManage>.Save (this, strFullName);
                //if (m_serialManage != null)
                //    m_serialManage.Save (strPathName, 0);

            }
            catch(Exception ex)
            {
                MessageBox.Show (ex.ToString() , "寻边器参数保存异常");
                return false;
            }
            return bret;
        }
        public bool Load(string strPath, string Recipe)
        {
            try {
                string strPathName = strPath + "\\"  + Recipe + "\\" + ToolNmae;
                string strFullName = strPathName + "\\" + "Param.xml";
                if (!File.Exists (strFullName))
                    return false;
                CAlignerManage obj = null;
                obj = XMLSerializer<CAlignerManage>.Load (strFullName);
                if (obj == null)
                    return false;
                this.m_ROffset = obj.m_ROffset;
                this.m_serialManage = obj.m_serialManage;
                this.m_WaferSize = obj.m_WaferSize;
                this.m_WaferType = obj.m_WaferType;
                this.m_XOffset = obj.m_XOffset;
                this.m_YOffset = obj.m_YOffset;
            }
            catch(Exception ex)
            {
                MessageBox.Show (ex.ToString (), "寻边器加载异常");
                return false;
            }
            return true;
        }
    }
}
