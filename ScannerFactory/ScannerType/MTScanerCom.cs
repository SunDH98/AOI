using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO.Ports;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;
using static ScannerFactory.ScannerType.MTScanerCom;

namespace ScannerFactory.ScannerType
{
    public class MTScanerCom : Scanner
    {
        [XmlIgnore]
        SerialPort serialport;

        public MTScanerComParam Param = new MTScanerComParam();
        public MTScanerCom()
        {

        }
        public MTScanerCom(ScanType scanType, string name)
        {
            Param = new MTScanerComParam();
            Param.Name = name;
            Param.ScanType = scanType;
        }

        /// <summary>
        /// 连接扫码枪
        /// </summary>
        /// <returns></returns>
        public bool Open(ref string mes)
        {
            bool re = true;
            try
            {
                if (!serialport.IsOpen)
                {
                    serialport.BaudRate = Param.mBaudRate;
                    serialport.StopBits = Param.mStopBits;
                    serialport.DataBits = Param.mDataBits;
                    serialport.PortName = Param.mPortName;
                    serialport.Parity = Parity.None;
                    serialport.Open();
                }

            }
            catch (Exception ex)
            {
                mes += "扫描枪连接异常：" + ex.Message;
                re = false;
            }

            return re;
        }

        /// <summary>
        /// 获取一维码值
        /// </summary>
        /// <param name="BarCodeValue"></param>
        /// <returns></returns>
        public bool GetBarCode(ref string BarCodeValue, ScanBarType mScanBarType, ref string mes)
        {
            bool re = true;
            int index = 0;
            mes = "";
            try
            {
                if (!Open(ref mes))
                    serialport.Open();
                serialport.DiscardInBuffer();
                serialport.DiscardOutBuffer();
                serialport.WriteLine(Param.ClearError.Trim());
                Thread.Sleep(100);
                switch (mScanBarType)
                {
                    case ScanBarType.GetScanBar:
                        serialport.WriteLine(Param.GetCodeValue.Trim());
                        break;
                    //case ScanBarType.ClearError:
                    //    serialport.WriteLine(Param.ClearError.Trim());
                    //    Thread.Sleep(1000);
                    //    break;
                    default:
                        break;
                }


                while (index < 3) //最多扫三次
                {
                    index++;
                    Thread.Sleep(100);
                    string code = serialport.ReadExisting();
                    BarCodeValue = code.Replace("\r\n", "");
                    if (mScanBarType == ScanBarType.GetScanBar)
                    {
                        if (BarCodeValue != "Noread" && BarCodeValue.Trim() != string.Empty) //扫不到码标记位，找不到码会一直扫码，知道扫到码
                        {
                            BarCodeValue = BarCodeValue.Replace("Noread", "");
                            //BarCodeValue = BarCodeValue.Replace("\r\n","");
                            return re;
                        }
                    }
                    else
                    {
                        return re;
                    }
                    Thread.Sleep(Param.IntervalTime);
                }
                for (int i = 0; i < 5; i++)
                {
                    serialport.WriteLine(Param.ClearError.Trim());
                }
             
                if (index == 3)
                {
                    mes += "扫描读码失败,请重试";
                    re = false;
                }

            }
            catch (Exception ex)
            {

                mes +="扫描枪通信异常：" + ex.Message;
                if (serialport.IsOpen) serialport.WriteLine(Param.ClearError.Trim());
                re = false;
            }


            return re;
        }

        public bool Close(out string mes)
        {
            mes = "";
            bool re = true;
            try
            {
                if (serialport!=null)
                {
                    if (serialport.IsOpen)
                        serialport.Close();
                }
                
            }
            catch (Exception ex)
            {
                mes += "扫描枪关闭异常:" + ex.ToString();
                re = false;
            }
            return re;
        }

        #region 抽象方法
        public override bool Connect(ref string mes)
        {
            mes = "";
            if (Open(ref mes))
            {
                return true;    
            }
            else
            {
                return false;
            }
       
        }

        public override bool Disconnect(ref string mes)
        {
            mes = "";
            if (Close(out mes))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public override void DisposeScanResult(Action<List<string>> meth_GetScanResult)
        {
            return;
        }

        public override bool FindScanner()
        {
            return false;
        }

        public override string GetScanerName()
        {
            return "Null";
        }

        public override ScanParam GetScanParam()
        {
            return Param;
        }

        public override bool Init(ref string mes)
        {
            try
            {
                serialport = new SerialPort();
                return true;

            }
            catch (Exception)
            {
                return false;
            }

        }

        public override void RegisterScanResult(Action<List<string>> meth_GetScanResult)
        {
            return;
        }

        public override bool ClearError(ref string mes)
        {
            try
            {
                serialport.WriteLine(Param.ClearError.Trim());
                Thread.Sleep(1000);
                return true;
            }
            catch (Exception ex)
            {
                mes += "清除扫描枪信息失败" + ex.ToString();
                return false;
            }
           
        }

        public override bool GetScanMes(out string scanMes, ref string mes)
        {
            scanMes = "";
            if (GetBarCode(ref scanMes, ScanBarType.GetScanBar, ref mes))
            {
                return true;
            } 
            else
            {
                return false;   
            }
        }
        #endregion
        public enum ScanBarType
        {
            GetScanBar = 0,
            ClearError = 1
        }
    }
    public class MTScanerComParam : ScanParam
    {
        #region 参数
        int mBaudRate_ = 9600;
        StopBits mStopBits_ = StopBits.One;
        int mDataBits_ = 8;
        string mPortName_ = "COM4";
        Parity mParity_ = Parity.None;

        string mGetCodeValue = "E";
        string mClearError = "D";

        private bool mEnableScan = false;


        [CategoryAttribute("调试参数"), DisplayName("开启扫码")]
        public bool EnableScan
        {
            get { return mEnableScan; }
            set { mEnableScan = value; }
        }
      

        [CategoryAttribute("1.连接参数"), DisplayName("COM")]
        public string mPortName
        {
            get { return mPortName_; }
            set { mPortName_ = value; }
        }

        [CategoryAttribute("1.连接参数"), DisplayName("波特率")]
        public int mBaudRate
        {
            get { return mBaudRate_; }
            set { mBaudRate_ = value; }
        }

        [CategoryAttribute("1.连接参数"), DisplayName("停止位")]
        public StopBits mStopBits
        {
            get { return mStopBits_; }
            set { mStopBits_ = value; }
        }

        [CategoryAttribute("1.连接参数"), DisplayName("数据位")]
        public int mDataBits
        {
            get { return mDataBits_; }
            set { mDataBits_ = value; }
        }

        [CategoryAttribute("1.连接参数"), DisplayName("校验位")]
        public Parity mParity
        {
            get { return mParity_; }
            set { mParity_ = value; }
        }

        [CategoryAttribute("1.扫码参数"), DisplayName("取码标记")]
        public string GetCodeValue
        {
            get { return mGetCodeValue; }
            set { mGetCodeValue = value; }
        }

        [CategoryAttribute("1.扫码参数"), DisplayName("异常清除标记")]
        public string ClearError
        {
            get { return mClearError; }
            set { mClearError = value; }
        }

     
        #endregion
    }
}
