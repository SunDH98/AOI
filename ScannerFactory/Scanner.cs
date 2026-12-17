using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace ScannerFactory
{
    public enum ScanType
    {
        ZebraUsb,
        MTCom,
        HikScanner,
        DaHuaScanner,
    }
    [XmlInclude(typeof(ScannerType.HikScanner))]
    [XmlInclude(typeof(ScannerType.ZebraUsb))]
    [XmlInclude(typeof(ScannerType.MTScanerCom))]
    [XmlInclude(typeof(ScannerType.DaHuaScanner))]
    public abstract class Scanner
    {
        /// <summary>
        /// 获取扫码枪名称
        /// </summary>
        /// <returns></returns>
        public abstract string GetScanerName();
        /// <summary>
        /// 获取扫码枪参数
        /// </summary>
        /// <returns></returns>
        public abstract ScanParam GetScanParam();
        /// <summary>
        /// 寻找扫码枪
        /// </summary>
        /// <returns></returns>
        public abstract bool FindScanner();
        /// <summary>
        /// 扫码枪初始化
        /// </summary>
        /// <returns></returns>
        public abstract bool Init(ref string mes);
        /// <summary>
        /// 连接扫码枪
        /// </summary>
        public abstract bool Connect(ref string mes);
        /// <summary>
        /// 释放扫码枪
        /// </summary>
        public abstract bool Disconnect(ref string mes);
        /// <summary>
        /// 释放扫码枪
        /// </summary>
        public abstract bool ClearError(ref string mes);
        /// <summary>
        /// 释放扫码枪
        /// </summary>
        public abstract bool GetScanMes(out string scanMes, ref string mes);

        /// <summary>
        /// 注册获取扫描结果的事件
        /// </summary>
        /// <param name="meth_GetScanResult"></param>
        public abstract void RegisterScanResult(Action<List<string>> meth_GetScanResult);

        /// <summary>
        /// 注销获取扫描结果的事件
        /// </summary>
        /// <param name="meth_GetScanResult"></param>
        public abstract void DisposeScanResult(Action<List<string>> meth_GetScanResult);
    }



    [XmlInclude(typeof(ScannerType.HikScanerParam))]
    [XmlInclude(typeof(ScannerType.ZebraUsbParam))]
    [XmlInclude(typeof(ScannerType.MTScanerComParam))]
    [XmlInclude(typeof(ScannerType.DaHuaScanerParam))]
    public abstract class ScanParam
    {
        [CategoryAttribute("扫码枪参数"), DisplayName("连扫间隔")]
        public int IntervalTime { get; set; } = 1000;
        [CategoryAttribute("扫码枪参数"), DisplayName("扫码枪类型")]
        public ScanType ScanType { get; set; }
        [CategoryAttribute("扫码枪参数"), DisplayName("名称")]
        public string Name { get; set; } = "Default";
        [CategoryAttribute("扫码枪参数"), DisplayName("扫描次数")]
        public int ScanCount { get; set; } = 3;

        [CategoryAttribute("读码参数"), DisplayName("数据长度")]
        public int WaferCount { get; set; } = 3;
        [CategoryAttribute("读码参数"), DisplayName("启用长度判断")]
        public bool JudgeIDLength { get; set; } = false;
        [CategoryAttribute("读码参数"), DisplayName("启用ID判断")]
        public bool JudgeIDSame { get; set; }
    }
 
}
