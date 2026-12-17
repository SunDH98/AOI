using EasyIDSDK_Net;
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
    public class DaHuaScanner : Scanner
    {
        public DaHuaScanner()
        {
        }
        public DaHuaScanner(ScanType scanType, string name)
        {
            Param = new DaHuaScanerParam();
            Param.Name = name;
            Param.ScanType = scanType;
        }

        public DaHuaScanerParam Param = new DaHuaScanerParam();
        [XmlIgnore]
        ManualResetEvent m_metux = new ManualResetEvent(true);//定义软触发同步锁，在软触发时阻塞线程
        /// <summary>
        /// 进行软触发
        /// </summary>
        [XmlIgnore]
        bool SoftTrigger = false;
        [XmlIgnore]
        EidCamera.EidConnectionCallback connectCallback;

        [XmlIgnore]
        EidCamera cam = new EidCamera();
        /// <summary>
        /// 获取扫描数据事件
        /// </summary>
        [XmlIgnore]
        public Action<List<string>> A_GetScanResult;

        #region 接口类
        public override bool ClearError(ref string mes)
        {
            mes += "方法未实现";
            return false;
        }

        public override bool Connect(ref string mes)
        {
            Console.WriteLine("\nOpen camera device.");

            // 打开相机设备 
            // Connect to camera 
            int nRet = cam.eidOpenDevice_Net();
            if (nRet != EidCamera.eidErrorOK)
            {
                mes+="打开扫码枪失败:"+ nRet;
                return false;
            }


            // software trigger
            cam.eidSetEnumFeatureSymbol_Net("TriggerType", "SingleFrame");
            cam.eidSetEnumFeatureSymbol_Net("TriggerSource", "Software");


            // 开始拉流 
            // Start grabbing 
            nRet = cam.eidStartGrabbing_Net(0);
            if (nRet != EidCamera.eidErrorOK)
            {
                mes+=("扫描枪开始采流失败:" + nRet);
                return false;
            }
            return true;
        }

        public override bool Disconnect(ref string mes)
        {
            // 停止拉流 
            // Stop grabbing 
            int nRet = cam.eidStopGrabbing_Net();
            if (nRet != EidCamera.eidErrorOK)
            {
                mes += "扫码枪关闭采集失败:" + nRet;
                return false;
            }
            //关闭相机
            //Close camera 
            nRet = cam.eidCloseDevice_Net();
            if (nRet != EidCamera.eidErrorOK)
            {
                mes += "关闭扫码枪失败:" + nRet;
                return false;
            }

            // 销毁设备句柄
            // Destroy Device Handle
            cam.eidReleaseHandle_Net();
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
         

            for (int i = 0; i < Param.ScanCount; i++)
            {
                if (i != 0)
                {
                    Thread.Sleep(Param.IntervalTime);
                }
                m_metux.Reset();//阻塞线程
                SoftTrigger = true;

                cam.eidExecCommandFeature_Net("TriggerSoftware");

                // 获取一帧图像
                // Get a frame image 
                IntPtr frame = cam.eidGetFrame_Net(2000);
                if (frame == IntPtr.Zero)
                {
                    Console.WriteLine("get frame error");
                    
                }

                // 获取帧信息
                // Get frame information
                EidCamera.EidFrameInfo frameInfo = new EidCamera.EidFrameInfo();
                int nRet = cam.eidGetFrameInfo_Net(frame, ref frameInfo);
                if (nRet != EidCamera.eidErrorOK)
                {
                    Console.WriteLine("eidGetFrameInfo error: {0}", nRet);
                    continue;
                } 
             
                List<string> codeData = new List<string>();
                showFrameInfo(ref frameInfo, out codeData);
            
                if (codeData.Count == 0)
                {
                    mes += "NoRead\r\n";
                    continue;
                }
                else
                {
                    string str = codeData.FirstOrDefault(s => s.Contains("LengthError") == false);
                    if (str != null)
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
                        foreach (string item in codeData)
                        {
                            ErrorMes += item + "||Length" + "\r\n";
                        }
                        mes += "NoRead\r\n" + ErrorMes;
                        return false;
                    }
                }
                // 必须主动释放驱动缓存
                // Must actively release the driver cache
                cam.eidReleaseFrame_Net(ref frame);
            }
            if (Param.JudgeIDSame)
            {
                if (read.Count > 0)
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
            int nRet = EidCamera.eidErrorOK;

            // find all cameras
            EidCamera.EidDeviceList devList = new EidCamera.EidDeviceList();
            nRet = EidCamera.eidEnumDevices_Net(ref devList, 0);
            if (nRet != EidCamera.eidErrorOK)
            {
                mes += "eidEnumDevices error:" + nRet;
                return false;
            }
            if (devList.num == 0)
            {
                mes += "no camera found";
                return false;
            }

            List<string> serialnumArray = new List<string>();

            // 打印设备基本信息
            // Print device info
            displayDeviceInfo(devList, serialnumArray);

            int index = serialnumArray.IndexOf(Param.ScannerSN);
            if (index==-1)
            {
                mes += "未找到对应序列号扫码枪！";
                return false;
            }

            // 创建设备句柄
            // Create Device Handle
            nRet = cam.eidCreateDevice_Net(serialnumArray.ElementAt(index),
                EidCamera.EidDeviceDataType.eidDeviceDataTypeSN);
            if (nRet != EidCamera.eidErrorOK)
            {
                mes += "创建扫描枪句柄失败:" + nRet;
                return false;
            }

     


            return true;
        }

        public override void RegisterScanResult(Action<List<string>> meth_GetScanResult)
        {
            A_GetScanResult += meth_GetScanResult;
        }
        #endregion

    

        private void displayDeviceInfo(EidCamera.EidDeviceList deviceInfoList, List<string> serialnumArray)
        {

            Console.WriteLine("Enum device size : {0}\n", deviceInfoList.num);
            for (int i = 0; i < deviceInfoList.num; i++)
            {
                EidCamera.EidDeviceInfo deviceInfo =
                    (EidCamera.EidDeviceInfo)
                        Marshal.PtrToStructure(
                            deviceInfoList.infos + Marshal.SizeOf(typeof(EidCamera.EidDeviceInfo)) * i,
                            typeof(EidCamera.EidDeviceInfo));

                // 相机设备列表的索引
                // Device index in device list
                Console.WriteLine("Camera index : {0}", i);
                // 接口类型（GigE，U3V，CL，PCIe）
                // Interface type 
                Console.WriteLine("nInterfaceType : {0}", deviceInfo.interfaceType);
                // 设备自定义名
                // cameraName
                Console.WriteLine("cameraName : {0}", Encoding.UTF8.GetString(deviceInfo.cameraName).Trim().TrimEnd('\0'));
                // 设备的型号信息
                // Device model name
                Console.WriteLine("modelName : {0}", deviceInfo.modelName);
                // 设备的序列号
                // Device serial number
                Console.WriteLine("serialNumber : {0}", deviceInfo.serialNumber);

                serialnumArray.Add(deviceInfo.serialNumber);

                if (deviceInfo.deviceType == EidCamera.EidDeviceType.eidDeviceTypeGige)
                {
                    EidCamera.EidGigeDeviceInfo gigeDeviceInfo =
                        (EidCamera.EidGigeDeviceInfo)
                            ByteToStruct(deviceInfo.stSpecialInfo.gigeDeviceInfo,
                                typeof(EidCamera.EidGigeDeviceInfo));

                    Console.WriteLine("ipAddress : {0}", gigeDeviceInfo.ipAddress);
                }
                Console.WriteLine();

            }

        }

        public object ByteToStruct(Byte[] bytes, Type type)
        {
            int size = Marshal.SizeOf(type);
            if (size > bytes.Length)
            {
                return null;
            }

            // 分配结构体内存空间
            IntPtr structPtr = Marshal.AllocHGlobal(size);

            // 将byte数组拷贝到分配好的内存空间
            Marshal.Copy(bytes, 0, structPtr, size);

            // 将内存空间转换为目标结构体
            object obj = Marshal.PtrToStructure(structPtr, type);

            // 释放内存空间
            Marshal.FreeHGlobal(structPtr);

            return obj;
        }

        void showFrameInfo(ref EidCamera.EidFrameInfo info,out List<string> codeData)
        {
            codeData = new List<string>();
            for (int i = 0; i < info.codeNum; i++)
            {
                EidCamera.EidCodeInfo codeInfo =
                    (EidCamera.EidCodeInfo)
                        Marshal.PtrToStructure(
                            info.codeList + Marshal.SizeOf(typeof(EidCamera.EidCodeInfo)) * i,
                            typeof(EidCamera.EidCodeInfo));

                string code = Marshal.PtrToStringAnsi(codeInfo.data);
                if (Param.JudgeIDLength)
                {
                    if (code.ToCharArray().Count() == Param.WaferCount)
                    {
                        codeData.Add(code);
                    }
                    else
                    {
                        codeData.Add("LengthError:" + code.ToCharArray().Count() + "||" + code);
                    }
                }
                else
                {
                    codeData.Add(code);
                }
            }
        }

    }
    public class DaHuaScanerParam : ScanParam
    {
        #region 参数
        [CategoryAttribute("配置参数"), DisplayName("扫码枪序列号")]
        public string ScannerSN { get; set; }

        #endregion
    }
}
