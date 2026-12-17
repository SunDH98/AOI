using MvCodeReaderSDKNet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace ScannerFactory.ScannerType
{
    public class HikScanner : Scanner
    {
        #region 接口方法
        public override bool ClearError(ref string mes)
        {
            mes += "方法未实现";
            return false;
        }

        public override bool Connect(ref string mes)
        {
            if (m_stDeviceList.nDeviceNum == 0)
            {
                mes+="No stDevInfo, please select";
                return false;
            }

            // ch:获取选择的设备信息 | en:Get selected stDevInfo information 默认获取第一个
            MvCodeReader.MV_CODEREADER_DEVICE_INFO stDevInfo;
            if (!FindScannerBySN(Param.ScannerSN,out stDevInfo))
            {
                mes += "Can Find Sames SNDevice:"+Param.ScannerSN;
                return false;
            } 


            // ch:打开设备 | en:Open stDevInfo
            if (null == m_cMyDevice)
            {
                m_cMyDevice = new MvCodeReader();
                if (null == m_cMyDevice)
                {
                    return false;
                }
            }

            int nRet = m_cMyDevice.MV_CODEREADER_CreateHandle_NET(ref stDevInfo);
            if (MvCodeReader.MV_CODEREADER_OK != nRet)
            {
                mes += "MV_CODEREADER_CreateHandle_NET fail!" + nRet;
                return false;
            }

            nRet = m_cMyDevice.MV_CODEREADER_OpenDevice_NET();
            if (MvCodeReader.MV_CODEREADER_OK != nRet)
            {
                m_cMyDevice.MV_CODEREADER_DestroyHandle_NET();
                mes += "Device open fail!" + nRet;
                return false;
            }

            // ch:设置采集连续模式 | en:Set Continues Aquisition Mode
            nRet= m_cMyDevice.MV_CODEREADER_SetEnumValue_NET("TriggerMode", (uint)MvCodeReader.MV_CODEREADER_TRIGGER_MODE.MV_CODEREADER_TRIGGER_MODE_ON);
            if (MvCodeReader.MV_CODEREADER_OK != nRet)
            {
                mes += "TriggerMode Setting failed!" + nRet;
            }

            nRet= m_cMyDevice.MV_CODEREADER_SetEnumValue_NET("TriggerSource", (uint)MvCodeReader.MV_CODEREADER_TRIGGER_SOURCE.MV_CODEREADER_TRIGGER_SOURCE_SOFTWARE);
            if (MvCodeReader.MV_CODEREADER_OK != nRet)
            {
                mes += "TriggerSource Setting failed!" + nRet;
            }

            // ch:注册回调函数 | en:Register image callback
            ImageCallback = new MvCodeReader.cbOutputEx2delegate(ImageCallbackFunc);
            nRet = m_cMyDevice.MV_CODEREADER_RegisterImageCallBackEx2_NET(ImageCallback, IntPtr.Zero);
            if (MvCodeReader.MV_CODEREADER_OK != nRet)
            {
                mes += "Register image callback failed!" + nRet;
            }
            StartGrab();
            return true;
        }

        public override bool Disconnect(ref string mes)
        {
            StopGrab();
            int nRet;
            // ch:关闭设备 | en:Close cMyDevice
            nRet = m_cMyDevice.MV_CODEREADER_CloseDevice_NET();
            if (MvCodeReader.MV_CODEREADER_OK != nRet)
            {
                mes += "Close cMyDevice failed" + nRet;
                return false;
            }

            // ch:销毁设备 | en:Destroy cMyDevice
            nRet = m_cMyDevice.MV_CODEREADER_DestroyHandle_NET();
            if (MvCodeReader.MV_CODEREADER_OK != nRet)
            {
                mes += "Destroy cMyDevice failed:" + nRet;
                return false;
            }
            return true;
        }

        public override void DisposeScanResult(Action<List<string>> meth_GetScanResult)
        {
            A_GetScanResult -= meth_GetScanResult;
        }

        public override bool FindScanner()
        {

            return false;
        }

        public override string GetScanerName()
        {
            return Param.Name;
        }

        public override bool GetScanMes(out string scanMes, ref string mes)
        {
            scanMes = "";
            List<ReadDataRecord> read = new List<ReadDataRecord>();
            m_cMyDevice.MV_CODEREADER_SetEnumValue_NET("TriggerSource", (uint)MvCodeReader.MV_CODEREADER_TRIGGER_SOURCE.MV_CODEREADER_TRIGGER_SOURCE_SOFTWARE);
            for (int i = 0; i < Param.ScanCount; i++)
            {
                if (i != 0)
                {
                    Thread.Sleep(Param.IntervalTime);
                }
                m_metux.Reset();//阻塞线程
                SoftTrigger = true;
                // ch:触发命令 | en:Trigger command
                int nRet = m_cMyDevice.MV_CODEREADER_SetCommandValue_NET("TriggerSoftware");
                if (MvCodeReader.MV_CODEREADER_OK != nRet)
                {
                    mes += "count:" + i + "Trigger Software Fail!Count" + nRet + "\r\n";
                    continue;
                }
                bool bret = m_metux.WaitOne(2000);//等待有信号
                if (bret == false)
                {
                    mes += "Error::SoftTrigger Fail\r\n";
                    continue;
                }
                if (GlobeScanMes.Count==0)
                {
                    mes += "NoRead\r\n";
                    continue;
                }
                else
                {
                    string str = GlobeScanMes.FirstOrDefault(s => s.Contains("LengthError") == false);
                    if (str!=null)
                    {
                        if (Param.JudgeIDSame)
                        {
                            ReadDataRecord record = read.Find(s => s.ReadID == str);
                            if (record != null)
                            {
                                record.Count++;
                            }
                            else
                            {
                                read.Add(new ReadDataRecord(str));
                            }
                        }
                        else
                        {
                            scanMes = str;
                            return true;
                        }
                       
                    }
                    else
                    {
                        string ErrorMes = "";
                        foreach (string item in GlobeScanMes)
                        {
                            ErrorMes += item + "||Length" + "\r\n";
                        }
                        mes += "NoRead\r\n"+ ErrorMes;
                        return false;
                    }
                }
            }
            if (Param.JudgeIDSame)
            {
                if (read.Count>0)
                {
                    read.Sort((a, b) => a.Count - b.Count);
                    scanMes = read.Last().ReadID;
                    return true;
                }
                else
                {
                    mes += "NoRead\r\n";
                }
            }
            return false;
        }

        public override ScanParam GetScanParam()
        {
            return Param;
        }

        public override bool Init(ref string mes)
        {
            // ch:创建设备列表 | en:Create Device List
            System.GC.Collect();
            m_stDeviceList.nDeviceNum = 0;
            int nRet = MvCodeReader.MV_CODEREADER_EnumDevices_NET(ref m_stDeviceList, MvCodeReader.MV_CODEREADER_GIGE_DEVICE);
            if (0 != nRet)
            {
                mes += "扫码枪:: Enumerate devices fail!" + nRet;
                return false;
            }
            if (0 == m_stDeviceList.nDeviceNum)
            {
                mes += "扫码枪::None Device!";
                return false;
            }
            
            // ch:在窗体列表中显示设备名 | en:Display stDevInfo name in the form list
            for (int i = 0; i < m_stDeviceList.nDeviceNum; i++)
            {
                MvCodeReader.MV_CODEREADER_DEVICE_INFO stDevInfo = (MvCodeReader.MV_CODEREADER_DEVICE_INFO)Marshal.PtrToStructure(m_stDeviceList.pDeviceInfo[i], typeof(MvCodeReader.MV_CODEREADER_DEVICE_INFO));
                if (stDevInfo.nTLayerType == MvCodeReader.MV_CODEREADER_GIGE_DEVICE)
                {
                    IntPtr buffer = Marshal.UnsafeAddrOfPinnedArrayElement(stDevInfo.SpecialInfo.stGigEInfo, 0);
                    MvCodeReader.MV_CODEREADER_GIGE_DEVICE_INFO stGigEDeviceInfo = (MvCodeReader.MV_CODEREADER_GIGE_DEVICE_INFO)Marshal.PtrToStructure(buffer, typeof(MvCodeReader.MV_CODEREADER_GIGE_DEVICE_INFO));

                    if (stGigEDeviceInfo.chUserDefinedName != "")
                    {
                        byte[] byteUserDefinedName = Encoding.GetEncoding("GB2312").GetBytes(stGigEDeviceInfo.chUserDefinedName);
                        bool bIsValidUTF8 = IsTextUTF8(byteUserDefinedName);
                        //if (bIsValidUTF8)
                        //{
                        //    strUserDefinedName = Encoding.UTF8.GetString(byteUserDefinedName);
                        //}
                        //else
                        //{
                        //    strUserDefinedName = Encoding.GetEncoding("GB2312").GetString(byteUserDefinedName);
                        //}
                    }
                
                }
                else
                {
                 
                }
            }
            return true;
        }

        public override void RegisterScanResult(Action<List<string>> meth_GetScanResult)
        {
            A_GetScanResult += meth_GetScanResult;
        }
        #endregion

        [XmlIgnore]
        MvCodeReader.MV_CODEREADER_DEVICE_INFO_LIST m_stDeviceList = new MvCodeReader.MV_CODEREADER_DEVICE_INFO_LIST();
        [XmlIgnore]
        private MvCodeReader m_cMyDevice = new MvCodeReader();
        [XmlIgnore]
        Thread m_hReceiveThread = null;
        [XmlIgnore]
        bool m_bGrabbing = false;
        [XmlIgnore]
        MvCodeReader.cbOutputEx2delegate ImageCallback;
        [XmlIgnore]
        MvCodeReader.MV_CODEREADER_IMAGE_OUT_INFO_EX2 stFrameInfo = new MvCodeReader.MV_CODEREADER_IMAGE_OUT_INFO_EX2();
        [XmlIgnore]
        ManualResetEvent m_metux = new ManualResetEvent(true);//定义软触发同步锁，在软触发时阻塞线程
        /// <summary>
        /// 获取扫描数据事件
        /// </summary>
        [XmlIgnore]
        public Action<List<string>> A_GetScanResult;
        /// <summary>
        /// 进行软触发
        /// </summary>
        [XmlIgnore]
        bool SoftTrigger = false;

        List<string> GlobeScanMes = new List<string>();

        public HikScanerParam Param = new HikScanerParam();
        public HikScanner()
        {
        }
        public HikScanner(ScanType scanType, string name)
        {
            Param = new HikScanerParam();
            Param.Name = name;
            Param.ScanType = scanType;
        }

        private void StartGrab()
        {
            // ch:标志位置位true | en:Set position bit true
            //m_hReceiveThread = new Thread(ReceiveThreadProcess);
            //m_hReceiveThread.Start();
            //m_bGrabbing = true;

            // ch:开始采集 | en:Start Grabbing
            int nRet = m_cMyDevice.MV_CODEREADER_StartGrabbing_NET();
            if (MvCodeReader.MV_CODEREADER_OK != nRet)
            {
                m_bGrabbing = false;
                m_hReceiveThread.Join();
                //ShowErrorMsg("Start Grabbing Fail!", nRet);
                return;
            }
        }
        private void StopGrab()
        {
            // ch:标志位设为false | en:Set flag bit false
            m_bGrabbing = false;

            // ch:停止采集 | en:Stop Grabbing
            int nRet = m_cMyDevice.MV_CODEREADER_StopGrabbing_NET();
            if (nRet != MvCodeReader.MV_CODEREADER_OK)
            {
                //ShowErrorMsg("Stop Grabbing Fail!", nRet);
            }

            if (null != m_hReceiveThread)
            {
                m_hReceiveThread.Join();
            }
        }
    
        // 判断字符编码
        public  bool IsTextUTF8(byte[] inputStream)
        {
            int encodingBytesCount = 0;
            bool allTextsAreASCIIChars = true;

            for (int i = 0; i < inputStream.Length; i++)
            {
                byte current = inputStream[i];

                if ((current & 0x80) == 0x80)
                {
                    allTextsAreASCIIChars = false;
                }
                // First byte
                if (encodingBytesCount == 0)
                {
                    if ((current & 0x80) == 0)
                    {
                        // ASCII chars, from 0x00-0x7F
                        continue;
                    }

                    if ((current & 0xC0) == 0xC0)
                    {
                        encodingBytesCount = 1;
                        current <<= 2;

                        // More than two bytes used to encoding a unicode char.
                        // Calculate the real length.
                        while ((current & 0x80) == 0x80)
                        {
                            current <<= 1;
                            encodingBytesCount++;
                        }
                    }
                    else
                    {
                        // Invalid bits structure for UTF8 encoding rule.
                        return false;
                    }
                }
                else
                {
                    // Following bytes, must start with 10.
                    if ((current & 0xC0) == 0x80)
                    {
                        encodingBytesCount--;
                    }
                    else
                    {
                        // Invalid bits structure for UTF8 encoding rule.
                        return false;
                    }
                }
            }

            if (encodingBytesCount != 0)
            {
                // Invalid bits structure for UTF8 encoding rule.
                // Wrong following bytes count.
                return false;
            }

            // Although UTF8 supports encoding for ASCII chars, we regard as a input stream, whose contents are all ASCII as default encoding.
            return !allTextsAreASCIIChars;
        }
        private void ImageCallbackFunc(IntPtr pData, IntPtr pstFrameInfoEx2, IntPtr pUser)
        {
            stFrameInfo = (MvCodeReader.MV_CODEREADER_IMAGE_OUT_INFO_EX2)Marshal.PtrToStructure(pstFrameInfoEx2, typeof(MvCodeReader.MV_CODEREADER_IMAGE_OUT_INFO_EX2));

            MvCodeReader.MV_CODEREADER_RESULT_BCR_EX2 stBcrResult = (MvCodeReader.MV_CODEREADER_RESULT_BCR_EX2)Marshal.PtrToStructure(stFrameInfo.UnparsedBcrList.pstCodeListEx2, typeof(MvCodeReader.MV_CODEREADER_RESULT_BCR_EX2));
            List<string> Codes = new List<string>();
            for (Int32 i = 0; i < stBcrResult.nCodeNum; i++)
            {
                bool bIsValidUTF8 = IsTextUTF8(stBcrResult.stBcrInfoEx2[i].chCode);
                if (bIsValidUTF8)
                {
                    string strCode = Encoding.UTF8.GetString(stBcrResult.stBcrInfoEx2[i].chCode).Replace("\0", "");
                    if (Param.JudgeIDLength)
                    {
                        if (strCode.ToCharArray().Count() == Param.WaferCount)
                        {
                            Codes.Add(strCode);
                        }
                        else
                        {
                            Codes.Add("LengthError:" + strCode.ToCharArray().Count() + "||" + strCode); ;
                        }
                    }
                    else
                    {
                        Codes.Add(strCode);
                    }
                  
                   
                }
                else
                {
                    string strCode = Encoding.GetEncoding("GB2312").GetString(stBcrResult.stBcrInfoEx2[i].chCode).Replace("\0","");
                    if (Param.JudgeIDLength)
                    {
                        if (strCode.ToCharArray().Count() == Param.WaferCount)
                        {
                            Codes.Add(strCode);
                        }
                        else
                        {
                            Codes.Add("LengthError:" + strCode.ToCharArray().Count() + "||" + strCode);
                        }
                    }
                    else
                    {
                        Codes.Add(strCode);
                    }
                }
            }

            MvCodeReader.MV_CODEREADER_OCR_INFO_LIST stOcrInfo = (MvCodeReader.MV_CODEREADER_OCR_INFO_LIST)Marshal.PtrToStructure(stFrameInfo.UnparsedOcrList.pstOcrList, typeof(MvCodeReader.MV_CODEREADER_OCR_INFO_LIST));
            for (int i = 0; i < stOcrInfo.nOCRAllNum; i++)
            {
                string strOcrCharCode = Encoding.UTF8.GetString(stOcrInfo.stOcrRowInfo[i].chOcr);
            }
          
            if (SoftTrigger)
            {
                GlobeScanMes.Clear();
                foreach (var item in Codes)
                {
                    GlobeScanMes.Add(item);
                }
                SoftTrigger = false;
                m_metux.Set();
                return;

            }
            if (A_GetScanResult!=null)
            {
                A_GetScanResult(Codes);
            }   
        }
        public bool FindScannerBySN(string sn,out MvCodeReader.MV_CODEREADER_DEVICE_INFO stDevInfo)
        {
            stDevInfo = new MvCodeReader.MV_CODEREADER_DEVICE_INFO();// 通用设备信息

            // ch:打印设备信息 en:Print device info
            for (int i = 0; i < m_stDeviceList.nDeviceNum; i++)
            {
                MvCodeReader.MV_CODEREADER_DEVICE_INFO DevInfo = (MvCodeReader.MV_CODEREADER_DEVICE_INFO)Marshal.PtrToStructure(m_stDeviceList.pDeviceInfo[i], typeof(MvCodeReader.MV_CODEREADER_DEVICE_INFO));

                if (DevInfo.nTLayerType == MvCodeReader.MV_CODEREADER_GIGE_DEVICE)
                {
                    IntPtr buffer = Marshal.UnsafeAddrOfPinnedArrayElement(DevInfo.SpecialInfo.stGigEInfo, 0);
                    MvCodeReader.MV_CODEREADER_GIGE_DEVICE_INFO stGigEDeviceInfo = (MvCodeReader.MV_CODEREADER_GIGE_DEVICE_INFO)Marshal.PtrToStructure(buffer, typeof(MvCodeReader.MV_CODEREADER_GIGE_DEVICE_INFO));
                    if (stGigEDeviceInfo.chSerialNumber== sn)
                    {
                        stDevInfo = DevInfo;
                        return true;
                    }
                }
            }
            return false;
        }
    }
    public class HikScanerParam : ScanParam
    {
        #region 参数
        [CategoryAttribute("配置参数"), DisplayName("扫码枪序列号")]
        public string ScannerSN { get; set; }

        #endregion
    }

    public class ReadDataRecord
    {
        public ReadDataRecord(string id)
        {
            this.ReadID = id;
        }
        public string ReadID { get; set; } = "";
        public int Count { get; set; } = 1;
    }
}
