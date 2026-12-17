
using HalconDotNet;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace PublicFuctionMeth
{
    public class ImageDataOperator
    {
        /// <summary>
        /// 大华相机的转码函数，后续需要定义接口类来区分对应相机
        /// </summary>
        private const string SdkFilePath = @".\ImageConvert.dll";//从运行目录中加载dll
        [DllImport (SdkFilePath, CallingConvention = CallingConvention.StdCall)]
        public static extern int IMGCNV_ConvertToBGR24_Ex(IntPtr pSrcData, ref IMGCNV_SOpenParam pOpenParam, IntPtr pDstData, ref int pDstDataSize, IMGCNV_EBayerDemosaic eBayerDemosaic);
        [StructLayout (LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 4)]
        public struct IMGCNV_SOpenParam
        {
            public int width;                           ///< 图像宽 Image width
            public int height;                          ///< 图像高 Image Height
            public int paddingX;                        ///< 图像宽填充 Padding X
            public int paddingY;                        ///< 图像高填充 Padding Y
            public int dataSize;                        ///< 图像大小   Image size
            public uint pixelForamt;                    ///< 源图像的图像格式 Image format of source image
        }
        public enum IMGCNV_EBayerDemosaic
        {
            IMGCNV_DEMOSAIC_NEAREST_NEIGHBOR,		 ///< 最近邻 Nearest neighbor
            IMGCNV_DEMOSAIC_BILINEAR,				 ///< 双线性 Bilinear
            IMGCNV_DEMOSAIC_EDGE_SENSING,			 ///< 边缘检测 Edge sensing
            IMGCNV_DEMOSAIC_NOT_SUPPORT = 255,       ///< 不支持 Not support
        }
        [DllImport("kernel32", SetLastError = true)]
        public static extern IntPtr LocalFree(IntPtr mem);
        //uFlags :0x0040申请内存并初始化为zero    0x0000//申请内存
        //uBytes：内存长度
        [DllImport("kernel32", SetLastError = true)]
        public static extern IntPtr LocalAlloc(uint uFlags, uint uBytes);

        //获取数据的指针-调用后要使用，不然会被回收
        public static IntPtr BytesToInptr2(byte[] bytes)
        {
            IntPtr pt;

            System.Runtime.InteropServices.GCHandle handle;

            //保持分配的内存不被回收
            GC.KeepAlive (bytes);
            //将地址转换为int
            handle = GCHandle.Alloc (bytes, GCHandleType.Pinned);//保护对象不被GC回收
            pt = handle.AddrOfPinnedObject ();
            handle.Free ();//允许GC对对象的回收处理
            return pt;
        }
        public static bool PtrToHObject(IntPtr pImage, out HObject hImage, int nChanel, int nWidth, int nHeight)
        {
            try
            {
                HOperatorSet.GenEmptyObj (out hImage);
                bool bRst = false;

                if (nChanel == 1)
                {
                    // 黑白图像
                    HOperatorSet.GenImage1 (out hImage, "byte", nWidth, nHeight, pImage);
                    bRst = true;
                }
                else if (nChanel == 3)
                {
                    // 彩色图案
                    HOperatorSet.GenImageInterleaved (out hImage, pImage, "bgr", nWidth, nHeight, 0, "byte", nWidth, nHeight, 0, 0, -1, 0);
                    bRst = true;
                }
                else
                    bRst = false;

                return bRst;
            }
            catch (HalconException ex)
            {
                HOperatorSet.GenEmptyObj (out hImage);

                string sMsg = "函数PtrToHObject发生异常" + ex.Message;
                return false;
            }
        }
        //保存成Raw格式的二进制文件
        //public static bool WriteBytes(byte[] bytes, int length, string fileFullName)
        //{
        //    try {
        //        DateTime s = DateTime.Now;
        //        using (FileStream fs = new FileStream (fileFullName, FileMode.Create))
        //        {
        //            fs.Write (bytes, 0, length);
        //            fs.Close ();
        //        }
        //        DateTime e = DateTime.Now;
        //        //Console.WriteLine ("存图时间::" + (e - s).TotalMilliseconds.ToString ());
        //    }
        //    catch (Exception ex)
        //    {
        //        return false;
        //    }
        //    return true;
        //}

        public static bool WriteBytes(byte[] bytes, int length, string fileFullName, out string errMsg)
        {
            errMsg = string.Empty;
            try
            {
                int writeImgTime = 0;
                do
                {
                    try
                    {
                        string dir = Path.GetDirectoryName(fileFullName);
                        if (!Directory.Exists(dir))
                        {
                            Directory.CreateDirectory(dir);
                        }
                        using (File.Create(fileFullName)) { };

                    }
                    catch (Exception ex)
                    {
                        errMsg += "创建图片文件失败" + ex;
                    }
                    writeImgTime++;
                } while (!File.Exists(fileFullName) || writeImgTime < 3);

                using (FileStream fs = new FileStream(fileFullName, FileMode.Open, FileAccess.Write, FileShare.None))
                {
                    fs.Write(bytes, 0, length);
                    fs.Flush();//清空文件流缓存
                    fs.Close();
                    fs.Dispose();
                }

            }
            catch (Exception ex)
            {
                errMsg += ex.ToString();
                return false;
            }
            return true;
        }
      

        public static bool ReadBytes(out byte[] bytes, ref int length, string fileFullName, out string errMsg)
        {
            errMsg = string.Empty;
            bytes = null;
            length = 0;
            try
                {
                //DateTime s = DateTime.Now;
                if (!File.Exists(fileFullName))
                    return false;
                using (FileStream fs = new FileStream(fileFullName, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                    length = (int)fs.Length;//获取流的字节长度
                    bytes = new byte[length];

                    fs.Read(bytes, 0, length);
                    fs.Flush();//清空文件流缓存
                    fs.Close();
                    }
                //DateTime e = DateTime.Now;
                //Console.WriteLine ("读图时间::" + (e - s).TotalMilliseconds.ToString ());
            }
            catch (Exception ex)
            {
                errMsg = ex.ToString();
                return false;
            }
            return true;
        }

        public static List<byte[]> testbyte = new List<byte[]>();

        public static bool CameraImageMemoryCopy(IntPtr pScr, int nScrLength, ref IntPtr pDst, ref int nDstLength, ref string errMsg)
        {
            try
            {
                if (pScr != IntPtr.Zero && nScrLength > 0)
                {
                    #region old
                    //byte[] bytes = new byte[nScrLength];
                    //Marshal.Copy(pScr, bytes, 0, nScrLength);
                    //if (pDst == IntPtr.Zero)
                    //{
                    //    pDst = LocalAlloc(0x0040, (uint)nScrLength);
                    //}
                    //Marshal.Copy(bytes, 0, pDst, nScrLength);
                    //bytes = null;
                    #endregion
                    Marshal.Copy(pScr, new IntPtr[] { pDst }, 0, nScrLength);
                    nDstLength = nScrLength;
                }
            }
            catch (Exception ex)
            {
                if (pDst != IntPtr.Zero)
                {
                    //Marshal.FreeHGlobal(pScrRGB);
                    IntPtr tmp = LocalFree(pDst);
                    if (tmp != IntPtr.Zero)
                    {
                        errMsg += "释放内存ScrRGB失败,异常码为::" + Marshal.GetLastWin32Error();
                        //Console.WriteLine("释放内存ScrRGB失败,异常码为::" + Marshal.GetLastWin32Error());
                    }
                    pDst = IntPtr.Zero;
                }
                string memoryErr = "内存拷贝异常:CloseHandle call failed with an error code of:" + Marshal.GetLastWin32Error();
                errMsg = memoryErr + "_" + ex.ToString();
                return false;
            }
            return true;
        }
        public static bool CameraImageMemoryCopy(IntPtr pScr, int nScrLength, ref byte[] bytes, ref int nDstLength, ref string errMsg)
        {
            try
            {
                if (pScr != IntPtr.Zero && nScrLength > 0)
                {
                    bytes = new byte[nScrLength];
                    Marshal.Copy(pScr, bytes, 0, nScrLength);
                    nDstLength = nScrLength;
                }
            }
            catch (Exception ex)
            {
                string memoryErr = "内存拷贝异常:CloseHandle call failed with an error code of:" + Marshal.GetLastWin32Error();
                errMsg = memoryErr + "_" + ex.ToString();
                return false;
            }
            return true;
        }
        public static bool CameraImageConvert(byte[] bytes, int bytesLength, int ImageWidth, int ImageHeight, int isColor, ref IntPtr pDstRGB, ref int nDesDataSize, out string errMsg)
        {
            errMsg = string.Empty;
            int ret = 0;
            if (bytes == null)
            {
                errMsg += "图像数据为NULL";
                return false;
            }
            if (bytes.Length == 0)
            {
                errMsg += "图像数据长度为0";
                return false;
            }

            try
            {
                if (bytes.Length < bytesLength)
                {
                    bytesLength = bytes.Length;
                }

                IMGCNV_SOpenParam moParam = new IMGCNV_SOpenParam();
                moParam.width = ImageWidth;
                moParam.height = ImageHeight;
                moParam.paddingX = 0;
                moParam.paddingY = 0;
                moParam.dataSize = bytesLength;
                if (isColor == 1)
                {  //moParam.pixelForamt = (uint)ThridLibray.GvspPixelFormatType.gvspPixelBayRG8;
                    moParam.pixelForamt = (uint)ThridLibray.GvspPixelFormatType.gvspPixelBayBG8;
                }
                else
                    moParam.pixelForamt = (uint)ThridLibray.GvspPixelFormatType.gvspPixelMono8;
                IntPtr pScrRGB = IntPtr.Zero;
                if (pScrRGB == IntPtr.Zero)
                {
                    //pScrRGB = Marshal.AllocHGlobal(bytesLength);
                    pScrRGB = LocalAlloc(0x0040, (uint)bytesLength);
                }

                Marshal.Copy(bytes, 0, pScrRGB, bytesLength);

                if (isColor == 0)
                {
                    if (pDstRGB == IntPtr.Zero)
                    {
                        //pDstRGB = Marshal.AllocHGlobal(bytesLength * 1);
                        pDstRGB = LocalAlloc(0x0040, (uint)bytesLength * 1);
                    }

                    nDesDataSize = bytesLength * 1;
                    Marshal.Copy(bytes, 0, pDstRGB, bytesLength);
                }
                else
                {
                    if (pDstRGB == IntPtr.Zero)
                    {
                        //pDstRGB = Marshal.AllocHGlobal(bytesLength * 3);
                        pDstRGB = LocalAlloc(0x0040, (uint)bytesLength * 3);
                    }

                    nDesDataSize = bytesLength * 3;
                    ret = IMGCNV_ConvertToBGR24_Ex(pScrRGB, ref moParam, pDstRGB, ref nDesDataSize, IMGCNV_EBayerDemosaic.IMGCNV_DEMOSAIC_EDGE_SENSING);
                }
                if (pScrRGB != IntPtr.Zero)
                {
                    //Marshal.FreeHGlobal(pScrRGB);
                    IntPtr tmp = LocalFree(pScrRGB);
                    if (tmp != IntPtr.Zero)
                    {
                        errMsg += "释放内存ScrRGB失败,异常码为::" + Marshal.GetLastWin32Error();
                        //Console.WriteLine("释放内存ScrRGB失败,异常码为::" + Marshal.GetLastWin32Error());
                    }
                    pScrRGB = IntPtr.Zero;
                }
            }
            catch (Exception ex)
            {
                string memoryErr = "CloseHandle call failed with an error code of:" + Marshal.GetLastWin32Error();
                errMsg = memoryErr + "_" + ex.ToString();
                return false;
            }
            return ret == 0 ? true : false;
        }

        public static bool CameraImageConvert(byte[] bytes, int bytesLength, int ImageWidth, int ImageHeight, int isColor, out HObject img, out string errMsg)
        {
            img = null;
            bool bret = true;
            errMsg = string.Empty;
            try
            {
                IntPtr pDstRGB = IntPtr.Zero;
                int nDesDataSize = 0;
                bret = CameraImageConvert(bytes, bytesLength, ImageWidth, ImageHeight, isColor, ref pDstRGB, ref nDesDataSize, out errMsg);
                if (isColor == 0)
                {
                    HOperatorSet.GenImage1(out img, "byte", ImageWidth, ImageHeight, pDstRGB);//图片转换
                }
                else
                {
                    HOperatorSet.GenImageInterleaved(out img, pDstRGB, "bgr", ImageWidth, ImageHeight, 0, "byte", ImageWidth, ImageHeight, 0, 0, -1, 0);
                }
                if (pDstRGB != IntPtr.Zero)
                {
                    //Marshal.FreeHGlobal(pDstRGB);
                    IntPtr tmp = LocalFree(pDstRGB);
                    if (tmp != IntPtr.Zero)
                    {
                        //Console.WriteLine("释放内存ScrRGB失败,异常码为::" + Marshal.GetLastWin32Error());
                        errMsg += "释放内存ScrRGB失败,异常码为::" + Marshal.GetLastWin32Error();
                    }
                    pDstRGB = IntPtr.Zero;
                }
            }
            catch (Exception ex)
            {
                string memoryErr = "CloseHandle call failed with an error code of:" + Marshal.GetLastWin32Error();
                errMsg = errMsg + memoryErr + "_" + ex.ToString();
                return false;
            }
            return true;
        }


        public static bool CameraImageConvert(byte[] bytes, int bytesLength, int ImageWidth, int ImageHeight, int isColor, bool isConvertFormat, ref IntPtr pDstRGB, ref int nDesDataSize, out string errMsg)
            {
            errMsg = string.Empty;
            int ret = 0;
            if (bytes == null)
                {
                errMsg = "图像数据为NULL";
                return false;
                }
            if (bytes.Length == 0)
                {
                errMsg = "图像数据长度为0";
                return false;
                }

            try
                {
                if (bytes.Length < bytesLength)
                    {
                    bytesLength = bytes.Length;
                    }

                IMGCNV_SOpenParam moParam = new IMGCNV_SOpenParam();
                moParam.width = ImageWidth;
                moParam.height = ImageHeight;
                moParam.paddingX = 0;
                moParam.paddingY = 0;
                moParam.dataSize = bytesLength;
                if (isColor == 1)
                {
                    //moParam.pixelForamt = (uint)ThridLibray.GvspPixelFormatType.gvspPixelBayRG8;
                    moParam.pixelForamt = (uint)ThridLibray.GvspPixelFormatType.gvspPixelBayBG8;
                }
                else
                    moParam.pixelForamt = (uint)ThridLibray.GvspPixelFormatType.gvspPixelMono8;
                IntPtr pScrRGB = IntPtr.Zero;
                if (pScrRGB == IntPtr.Zero)
                {
                    pScrRGB = LocalAlloc(0x0040, (uint)bytesLength);
                    //pScrRGB = Marshal.AllocHGlobal(bytesLength);
                }
                    
                Marshal.Copy(bytes, 0, pScrRGB, bytesLength);

                if (isColor == 0)
                    {
                    if (pDstRGB == IntPtr.Zero)
                    {
                        //pDstRGB = Marshal.AllocHGlobal(bytesLength * 1);
                        pDstRGB = LocalAlloc(0x040, (uint)bytesLength * 1);
                    }
                        
                    nDesDataSize = bytesLength * 1;
                    Marshal.Copy(bytes, 0, pDstRGB, bytesLength);
                    }
                else
                    {
                    if (isConvertFormat == true)
                        {
                        if (pDstRGB == IntPtr.Zero)
                            {
                            //pDstRGB = Marshal.AllocHGlobal(bytesLength * 3);
                            pDstRGB = LocalAlloc(0x040, (uint)bytesLength * 3);
                            }
                        nDesDataSize = bytesLength * 3;
                        ret = IMGCNV_ConvertToBGR24_Ex(pScrRGB, ref moParam, pDstRGB, ref nDesDataSize, IMGCNV_EBayerDemosaic.IMGCNV_DEMOSAIC_EDGE_SENSING);
                        }
                    else
                        {
                        if (pDstRGB == IntPtr.Zero)
                            {
                            //pDstRGB = Marshal.AllocHGlobal(bytesLength * 1);
                            pDstRGB = LocalAlloc(0x040, (uint)bytesLength * 1);
                            }
                        nDesDataSize = bytesLength;
                        Marshal.Copy(bytes, 0, pDstRGB, bytesLength);
                        }
                    }
                if (pScrRGB != IntPtr.Zero)
                    {
                    //Marshal.FreeHGlobal(pScrRGB);
                    IntPtr tmp = LocalFree(pScrRGB);
                    if (tmp != IntPtr.Zero)
                        {
                        errMsg += "释放内存ScrRGB失败,异常码为::" + Marshal.GetLastWin32Error();
                        //Console.WriteLine("释放内存ScrRGB失败,异常码为::" + Marshal.GetLastWin32Error());
                        }
                    pScrRGB = IntPtr.Zero;
                    }
                }
            catch (Exception ex)
                {
                string memoryErr = "CloseHandle call failed with an error code of:" + Marshal.GetLastWin32Error();
                errMsg = errMsg + memoryErr + "_" + ex.ToString();
                return false;
                }
            return ret == 0 ? true : false;
            }

        public static bool CameraImageConvert(byte[] bytes, int bytesLength, int ImageWidth, int ImageHeight, int isColor, bool isConvertFormat, out HObject img, out string errMsg)
        {
            errMsg = string.Empty;
            img = null;
            bool bret = true;
            try
            {
                IntPtr pDstRGB = IntPtr.Zero;
                int nDesDataSize = 0;
                bret = CameraImageConvert(bytes, bytesLength, ImageWidth, ImageHeight, isColor, isConvertFormat, ref pDstRGB, ref nDesDataSize, out errMsg);
                if (isColor == 0)
                {
                    HOperatorSet.GenImage1(out img, "byte", ImageWidth, ImageHeight, pDstRGB);//图片转换
                }
                else
                {
                    HOperatorSet.GenImageInterleaved(out img, pDstRGB, "bgr", ImageWidth, ImageHeight, 0, "byte", ImageWidth, ImageHeight, 0, 0, -1, 0);
                }
                if (pDstRGB != null)
                {
                    //Marshal.FreeHGlobal(pDstRGB);
                    IntPtr tmp = LocalFree(pDstRGB);
                    if (tmp != IntPtr.Zero)
                    {
                        errMsg += "释放内存ScrRGB失败,异常码为::" + Marshal.GetLastWin32Error();
                        //Console.WriteLine("释放内存ScrRGB失败,异常码为::" + Marshal.GetLastWin32Error());
                    }
                    pDstRGB = IntPtr.Zero;
                }
            }
            catch (Exception ex)
            {
                string memoryErr = "CloseHandle call failed with an error code of:" + Marshal.GetLastWin32Error();
                errMsg = errMsg + memoryErr + "_" + ex.ToString();
                return false;
            }
            return true;
        }
    }
}
