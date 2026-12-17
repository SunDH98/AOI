using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace ScannerFactory
{
    public class ScannerManager
    {
        public BindingList<Scanner> scanners = new BindingList<Scanner>();

        public bool AddNewScanner(ScanType scanType,string name)
        {
            try
            {
                switch (scanType)
                {
                    case ScanType.ZebraUsb:
                        scanners.Add(new ScannerType.ZebraUsb(scanType,name));
                        break;
                    case ScanType.MTCom:
                        scanners.Add(new ScannerType.MTScanerCom(scanType, name));
                        break;
                    case ScanType.HikScanner:
                        scanners.Add(new ScannerType.HikScanner(scanType, name));
                        break;
                    case ScanType.DaHuaScanner:
                        scanners.Add(new ScannerType.DaHuaScanner(scanType, name));
                        break;
                    default:
                        break;
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
     

        }

        public bool RemoveScanner(int index)
        {
            try
            {
                scanners.RemoveAt(index);

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool ScanerWorking(out string scanMes,out string mes)
        {
            scanMes = "";
            mes = "";
            try
            {
                Scanner scanner = scanners.FirstOrDefault();
                if (scanner!=null)
                {
                    if (scanner.GetScanMes(out scanMes,ref mes))
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    mes = "未找到扫码枪对象";
                }
                return true;
            }
            catch (Exception ex)
            {
                mes = "扫码枪扫码异常" + ex.Message;
                return false;
            }
        }
        public bool ScanerClose(out string mes)
        {
            mes = "";
            try
            {
                foreach (Scanner item in scanners)
                {
                    if (!item.Disconnect(ref mes))
                    {
                        return false;
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                mes = "扫码枪关闭异常" + ex.Message;
                return false;
            }


        }
        public bool ScanerOpen(out string mes)
        {
            mes = "";
            try
            {
                foreach (Scanner item in scanners)
                {
                    if (item.Init(ref mes))
                    {
                        if (!item.Connect(ref mes))
                        {
                            return false;
                        }
                    }
                    else
                    {
                        return false;
                    }    
                }
                return true;
            }
            catch (Exception ex)
            {
                mes = "扫码枪关闭异常" + ex.Message;
                return false;
            }


        }
    }
}
