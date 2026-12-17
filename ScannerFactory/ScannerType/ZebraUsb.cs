using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;
using CoreScanner;

namespace ScannerFactory.ScannerType
{
    public class ZebraUsb : Scanner
    {
        /// <summary>
        /// 官方扫描枪对象
        /// </summary>
        [XmlIgnore]
        CCoreScannerClass m_pCoreScanner;
        /// <summary>
        /// 获取扫描数据事件
        /// </summary>
        [XmlIgnore]
        public Action<List<string>> A_GetScanResult;
        [XmlIgnore]
        int appHandle = 0;
        [XmlIgnore]
        int status;

    
        public ZebraUsbParam param;
        
        #region 标志位
        const int NUM_SCANNER_EVENTS = 6;
        const int SUBSCRIBE_BARCODE = 1;
        const int SUBSCRIBE_IMAGE = 2;
        const int SUBSCRIBE_VIDEO = 4;
        const int SUBSCRIBE_RMD = 8;
        const int SUBSCRIBE_PNP = 16;
        const int SUBSCRIBE_OTHER = 32;
        const int REGISTER_FOR_EVENTS = 1001;
        const int STATUS_FALSE = 1;
        #endregion

        #region Scanner types
        public const short SCANNER_TYPES_ALL = 1;
        public const short SCANNER_TYPES_SNAPI = 2;
        public const short SCANNER_TYPES_SSI = 3;
        public const short SCANNER_TYPES_RSM = 4;
        public const short SCANNER_TYPES_IMAGING = 5;
        public const short SCANNER_TYPES_IBMHID = 6;
        public const short SCANNER_TYPES_NIXMODB = 7;
        public const short SCANNER_TYPES_HIDKB = 8;
        public const short SCANNER_TYPES_IBMTT = 9;
        public const short SCALE_TYPES_IBM = 10;
        public const short SCALE_TYPES_SSI_BT = 11;
        public const short CAMERA_TYPES_UVC = 14;
        #endregion

        public ZebraUsb()
        {

        }
        public ZebraUsb(ScanType scanType, string name)
        {
            param = new ZebraUsbParam();
            param.Name = name;
            param.ScanType = scanType;
        }

        /// <summary>
        /// 二维码扫描获得数据(扫码枪回调函数)
        /// </summary>
        /// <param name="eventType"></param>
        /// <param name="scanData"></param>
        private void m_pCoreScanner_BarcodeEvent(short eventType, ref string scanData)
        {
            //DateTime dt = DateTime.Now;
            //TimeSpan ts = dt - EventStartTime;

            //double inspectTime = ts.TotalMilliseconds / 1000;

            //if (inspectTime < 5)
            //{
               
            //    return;
            //}
            //EventStartTime = DateTime.Now;

            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(scanData);
            List<string> Codes = new List<string>();
            string strData = String.Empty;
            string barcode = xmlDoc.DocumentElement.GetElementsByTagName("datalabel").Item(0).InnerText;
            string symbology = xmlDoc.DocumentElement.GetElementsByTagName("datatype").Item(0).InnerText;
            string[] numbers = barcode.Split(' ');
            foreach (string number in numbers)
            {
                if (String.IsNullOrEmpty(number))
                {
                    break;
                }
                //扫描的数据
                strData += ((char)Convert.ToInt32(number, 16)).ToString();
            }
            Codes.Add(strData);
            if (A_GetScanResult != null)
            {
                A_GetScanResult(Codes);
            }
        }

        private string GetRegUnregIDs(out int nEvents)
        {
            string strIDs = "";
            nEvents = NUM_SCANNER_EVENTS;
            strIDs = SUBSCRIBE_BARCODE.ToString();
            strIDs += "," + SUBSCRIBE_IMAGE.ToString();
            strIDs += "," + SUBSCRIBE_VIDEO.ToString();
            strIDs += "," + SUBSCRIBE_RMD.ToString();
            strIDs += "," + SUBSCRIBE_PNP.ToString();
            strIDs += "," + SUBSCRIBE_OTHER.ToString();
            return strIDs;
        }

        private void registerForEvents()
        {

            int nEvents = 0;
            string strEvtIDs = GetRegUnregIDs(out nEvents);
            string inXml = "<inArgs>" +
                                "<cmdArgs>" +
                                "<arg-int>" + nEvents + "</arg-int>" +
                                "<arg-int>" + strEvtIDs + "</arg-int>" +
                                "</cmdArgs>" +
                                "</inArgs>";

            int opCode = REGISTER_FOR_EVENTS;
            string outXml = "";
            int status = STATUS_FALSE;
            ExecCmd(opCode, ref inXml, out outXml, out status);

        }

        private void ExecCmd(int opCode, ref string inXml, out string outXml, out int status)
        {
            outXml = "";
            status = STATUS_FALSE;

            try
            {
                //if (!chkAsync.Checked)
                //{
                m_pCoreScanner.ExecCommand(opCode, ref inXml, out outXml, out status);
                //}
                //else
                //{
                //    m_pCoreScanner.ExecCommandAsync(opCode, ref inXml, out status);
                //}
            }
            catch (Exception ex)
            {

            }

        }

        #region 接口方法
        public override ScanParam GetScanParam()
        {
            return param;
        }
        public override string GetScanerName()
        {
            return param.Name;
        }
        public override bool Init(ref string mes)
        {
            try
            {
                m_pCoreScanner = new CCoreScannerClass();
                m_pCoreScanner.BarcodeEvent += m_pCoreScanner_BarcodeEvent;
                return true;
            }
            catch (Exception)
            {
                return false;
            }
           
        }
        public override bool Connect(ref string mes)
        {
            short[] m_arScannerTypes = new short[] { 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };

            try
            {
                m_pCoreScanner.Open(appHandle, m_arScannerTypes, 1, out status);
                registerForEvents();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }

         
        }
        public override bool Disconnect(ref string mes)
        {
            try
            {
                m_pCoreScanner.Close(appHandle, out status);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public override void RegisterScanResult(Action<List<string>> meth_GetScanResult)
        {
            A_GetScanResult += meth_GetScanResult;
        }

        public override void DisposeScanResult(Action<List<string>> meth_GetScanResult)
        {
            A_GetScanResult -= meth_GetScanResult;
        }

        public override bool FindScanner()
        {
            try
            {
                short number;
                int[] m_arScannerTypes = new int[255];//扫码枪最大数目255
                string outxml;
                int statue;
                m_pCoreScanner.GetScanners(out number, m_arScannerTypes, out outxml, out statue);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
          
        }

        public override bool ClearError(ref string mes)
        {
            mes += "功能未实现";
            return true;
        }

        public override bool GetScanMes(out string scanMes, ref string mes)
        {
            scanMes = "";
            mes += "功能未实现";
            return false;
        }

        #endregion
    }
    public class ZebraUsbParam : ScanParam
    {
     
    }
}
