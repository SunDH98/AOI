using CameraFactory;
using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ImageConvertCenter.ConvertType
{
    public class DaHuaConvert:ImgConverter
    {
        /// <summary>
        /// 大华相机的转码函数，后续需要定义接口类来区分对应相机
        /// </summary>
        private const string SdkFilePath = @".\ImageConvert.dll";//从运行目录中加载dll
        [DllImport(SdkFilePath, CallingConvention = CallingConvention.StdCall)]
        public static extern int IMGCNV_ConvertToBGR24_Ex(IntPtr pSrcData, ref IMGCNV_SOpenParam pOpenParam, IntPtr pDstData, ref int pDstDataSize, IMGCNV_EBayerDemosaic eBayerDemosaic);
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 4)]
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

        private bool GetImgeConvertType(ref IMGCNV_SOpenParam moParam, ImgConvetType oriConvertType, ref string errMsg)
        {
            switch (oriConvertType)
            {
                case ImgConvetType.Mono8:
                    moParam.pixelForamt = (uint)ThridLibray.GvspPixelFormatType.gvspPixelMono8;
                    break;
                case ImgConvetType.BayerBG8:
                    moParam.pixelForamt = (uint)ThridLibray.GvspPixelFormatType.gvspPixelBayBG8;
                    break;
                case ImgConvetType.BayerGB8:
                    moParam.pixelForamt = (uint)ThridLibray.GvspPixelFormatType.gvspPixelBayGB8;
                    break;
                case ImgConvetType.BayerRG8:
                    moParam.pixelForamt = (uint)ThridLibray.GvspPixelFormatType.gvspPixelBayRG8;
                    break;
                default:
                    errMsg += "未实现改转换类型" + oriConvertType.ToString();
                    return false;
            }
            return true;
        }
        private bool GetHImg(ImgConvetType convertType, IntPtr pDstRGB, int width, int height, out HObject img)
        {
            img = new HObject();
            try
            {
                img.Dispose();
                HOperatorSet.GenImageInterleaved(out img, pDstRGB, "bgr", width, height, 0, "byte", width, height, 0, 0, -1, 0);
                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }

        #region 接口方法
        public override bool CameraImageConvert(IntPtr pSrc, int width, int height, ImgConvetType oriConvertType, ImgConvetType dstConvertType, ref IntPtr pDstRGB, ref string errMsg)
        {
            int nRet;
            errMsg = "";
            int nDesDataSize = 0;
            try
            {
                IMGCNV_SOpenParam moParam = new IMGCNV_SOpenParam();
                moParam.width = width;
                moParam.height = height;
                moParam.paddingX = 0;
                moParam.paddingY = 0;
                moParam.dataSize = width * height;
                if (!GetImgeConvertType(ref moParam, oriConvertType, ref errMsg))
                {
                    return false;
                }

                if (oriConvertType == ImgConvetType.Mono8)
                {
                    if (pDstRGB == IntPtr.Zero)
                    {
                        pDstRGB = LocalAlloc(0x0040, (uint)moParam.dataSize * 1);
                    }
                    if (!PublicFuctionMeth.ImageDataOperator.CameraImageMemoryCopy(pSrc, moParam.dataSize, ref pDstRGB, ref nDesDataSize, ref errMsg))
                    {
                        if (pDstRGB != IntPtr.Zero)
                        {
                            IntPtr tmp = LocalFree(pDstRGB);
                            if (tmp != IntPtr.Zero)
                            {
                                errMsg += "释放内存ScrRGB失败,异常码为::" + Marshal.GetLastWin32Error();
                            }
                            pDstRGB = IntPtr.Zero;
                        }
                        return false;
                    }
                    return true;
                }
                else
                {
                    if (pDstRGB == IntPtr.Zero)
                    {
                        pDstRGB = LocalAlloc(0x0040, (uint)moParam.dataSize * 3);
                    }

                    nDesDataSize = moParam.dataSize * 3;
                    nRet = IMGCNV_ConvertToBGR24_Ex(pSrc, ref moParam, pDstRGB, ref nDesDataSize, IMGCNV_EBayerDemosaic.IMGCNV_DEMOSAIC_EDGE_SENSING);
                    if (nRet==0)
                    {
                        return true;
                    }
                    else
                    {
                        if (pDstRGB != IntPtr.Zero)
                        {
                            IntPtr tmp = LocalFree(pDstRGB);
                            if (tmp != IntPtr.Zero)
                            {
                                errMsg += "释放内存pDstRGB失败,异常码为::" + Marshal.GetLastWin32Error();
                            }
                            pDstRGB = IntPtr.Zero;
                        }
                        errMsg += "转码失败";
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                if (pDstRGB != IntPtr.Zero)
                {
                    IntPtr tmp = LocalFree(pDstRGB);
                    if (tmp != IntPtr.Zero)
                    {
                        errMsg += "释放内存pDstRGB失败,异常码为::" + Marshal.GetLastWin32Error();
                    }
                    pDstRGB = IntPtr.Zero;
                }
                errMsg += "转码异常" + ex.ToString();
                return false;
            }

        }

        public override bool CameraImageConvert(IntPtr pSrc, int width, int height, ImgConvetType oriConvertType, ImgConvetType dstConvertType, out HObject img, ref string errMsg)
        {
            img = new HObject();
            bool bret = true;
            errMsg = string.Empty;
            IntPtr pDstRGB = IntPtr.Zero;
            try
            {
                bret = CameraImageConvert(pSrc, width, height, oriConvertType, dstConvertType, ref pDstRGB, ref errMsg);
                if (bret)
                {
                    img.Dispose();
                    GetHImg(oriConvertType, pDstRGB, width, height, out img);

                    if (pDstRGB != IntPtr.Zero)
                    {
                        IntPtr tmp = LocalFree(pDstRGB);
                        if (tmp != IntPtr.Zero)
                        {
                            errMsg += "释放内存pDstRGB失败,异常码为::" + Marshal.GetLastWin32Error();
                        }
                        pDstRGB = IntPtr.Zero;
                    }
                }
                else
                {
                    if (pDstRGB != IntPtr.Zero)
                    {
                        IntPtr tmp = LocalFree(pDstRGB);
                        if (tmp != IntPtr.Zero)
                        {
                            errMsg += "释放内存pDstRGB失败,异常码为::" + Marshal.GetLastWin32Error();
                        }
                        pDstRGB = IntPtr.Zero;
                    }
                    return false;
                }


            }
            catch (Exception ex)
            {
                if (pDstRGB != IntPtr.Zero)
                {
                    IntPtr tmp = LocalFree(pDstRGB);
                    if (tmp != IntPtr.Zero)
                    {
                        errMsg += "释放内存pDstRGB失败,异常码为::" + Marshal.GetLastWin32Error();
                    }
                    pDstRGB = IntPtr.Zero;
                }
                string memoryErr = "CloseHandle call failed with an error code of:" + Marshal.GetLastWin32Error();
                errMsg = errMsg + memoryErr + "_" + ex.ToString();
                return false;
            }
            return true;
        }

        public override bool CameraImageConvert(byte[] bytes, int ImageWidth, int ImageHeight, ImgConvetType oriConvertType, ImgConvetType dstConvertType, ref IntPtr pDstRGB, ref int nDesDataSize, ref string errMsg)
        {
            errMsg = string.Empty;
            int bytesLength = ImageWidth * ImageHeight;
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
            IntPtr pScrRGB = IntPtr.Zero;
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
                if (!GetImgeConvertType(ref moParam, oriConvertType,ref errMsg))
                {
                    return false;
                }

                int time = 0;
                do
                {
                    pScrRGB = Marshal.AllocHGlobal(bytesLength);
                    time++;
                } while (pScrRGB == IntPtr.Zero && time < 3);

                if (pScrRGB == IntPtr.Zero)
                {
                    errMsg += "转码pScr申请内存失败码为::" + Marshal.GetLastWin32Error();
                }

                Marshal.Copy(bytes, 0, pScrRGB, bytesLength);

                if (oriConvertType == ImgConvetType.Mono8)
                {
                    nDesDataSize = bytesLength * 1;
                    time = 0;
                    do
                    {
                        pDstRGB= Marshal.AllocHGlobal(nDesDataSize);
                        time++;
                    } while (pDstRGB == IntPtr.Zero && time < 3);

                    if (pDstRGB == IntPtr.Zero)
                    {
                        errMsg += "转码pDst申请内存失败码为::" + Marshal.GetLastWin32Error();
                    }
                    
                    Marshal.Copy(bytes, 0, pDstRGB, bytesLength);
                }
                else
                {
                    nDesDataSize = bytesLength * 3;
                    time = 0;
                    do
                    {
                        pDstRGB= Marshal.AllocHGlobal(nDesDataSize);

                        time++;
                    } while (pDstRGB == IntPtr.Zero && time < 3);

                    if (pDstRGB == IntPtr.Zero)
                    {
                        errMsg += "转码pDst申请内存失败码为::" + Marshal.GetLastWin32Error();
                    }
               
                    ret = IMGCNV_ConvertToBGR24_Ex(pScrRGB, ref moParam, pDstRGB, ref nDesDataSize, IMGCNV_EBayerDemosaic.IMGCNV_DEMOSAIC_EDGE_SENSING);
                    if (ret != 0)
                    {
                        if (pScrRGB != IntPtr.Zero)
                        {
                            Marshal.FreeHGlobal(pScrRGB);
                        }
                        if (pDstRGB != IntPtr.Zero)
                        {
                            Marshal.FreeHGlobal(pDstRGB);
                        }
                        return false;
                    }
                }
                if (pScrRGB != IntPtr.Zero)
                {
                    Marshal.FreeHGlobal(pScrRGB);
                }
                return true;
            }
            catch (Exception ex)
            {
                if (pScrRGB != IntPtr.Zero)
                {
                    Marshal.FreeHGlobal(pScrRGB);
                }
                if (pDstRGB != IntPtr.Zero)
                {
                    Marshal.FreeHGlobal(pDstRGB);
                }
                string memoryErr = "DaHua转码过程异常:" + Marshal.GetLastWin32Error();
                errMsg = memoryErr + "_" + ex.ToString();
                return false;
            }
        }

        public override bool CameraImageConvert(byte[] bytes, int ImageWidth, int ImageHeight, ImgConvetType oriConvertType, ImgConvetType dstConvertType, out HObject img, ref string errMsg)
        {
            img = new HObject();
            bool bret = true;
            errMsg = string.Empty;
            IntPtr pDstRGB = IntPtr.Zero;
            try
            {
                int nDesDataSize = 0;
                bret = CameraImageConvert(bytes, ImageWidth, ImageHeight, oriConvertType, dstConvertType, ref pDstRGB, ref nDesDataSize, ref errMsg);
                if (bret)
                {
                    img.Dispose();
                    GetHImg(oriConvertType, pDstRGB, ImageWidth, ImageHeight, out img);
                    if (pDstRGB != IntPtr.Zero)
                    {
                        Marshal.FreeHGlobal(pDstRGB);
                    }
                    return true;
                }
                else
                {
                    if (pDstRGB != IntPtr.Zero)
                    {
                        Marshal.FreeHGlobal(pDstRGB);
                    }
                    return false;
                }


            }
            catch (Exception ex)
            {
                if (pDstRGB != IntPtr.Zero)
                {
                    Marshal.FreeHGlobal(pDstRGB);
                }
                string memoryErr = "DaHua转码过程异常:" + Marshal.GetLastWin32Error();
                errMsg = errMsg + memoryErr + "_" + ex.ToString();
                return false;
            }
        }

        public override bool CameraImageConvert(ImageStruct imgStruct, ImgConvetType oriConvertType, ImgConvetType dstConvertType, out HObject img, ref string errMsg)
        {
            img = new HObject();
            IntPtr pDstRGB = IntPtr.Zero;
            IntPtr pScrRGB = IntPtr.Zero;
          
            int ret = 0;
            errMsg = string.Empty;
            if (imgStruct.bytes == null) return false;
            if (imgStruct.DataLength == 0) return false;
            try
            {
                IMGCNV_SOpenParam moParam = new IMGCNV_SOpenParam();
                moParam.width = imgStruct.Width;
                moParam.height = imgStruct.Height;
                moParam.paddingX = 0;
                moParam.paddingY = 0;
                moParam.dataSize = imgStruct.DataLength;
                if (!GetImgeConvertType(ref moParam, oriConvertType, ref errMsg))
                {
                    return false;
                }
                int time = 0;
                do
                {
                    pScrRGB = Marshal.AllocHGlobal(imgStruct.DataLength);

                    time++;
                } while (pScrRGB == IntPtr.Zero && time < 3);

                if (pScrRGB == IntPtr.Zero)
                {
                    errMsg += "转码pScr申请内存失败码为::" + Marshal.GetLastWin32Error();
                }
                Marshal.Copy(imgStruct.bytes, 0, pScrRGB, imgStruct.DataLength);
                if (oriConvertType == ImgConvetType.Mono8)
                {
                    img.Dispose();
                    HOperatorSet.GenImage1(out img, "byte", imgStruct.Width, imgStruct.Height, pScrRGB);//图片转换
                }
                else
                {
                    int nDesDataSize = imgStruct.DataLength * 3;
                    time = 0;
                    do
                    {
                        pDstRGB= Marshal.AllocHGlobal(nDesDataSize);
                        time++;
                    } while (pDstRGB == IntPtr.Zero && time < 3);

                    if (pDstRGB == IntPtr.Zero)
                    {
                        errMsg += "转码pDst申请内存失败码为::" + Marshal.GetLastWin32Error();
                    }
                    
                    ret = IMGCNV_ConvertToBGR24_Ex(pScrRGB, ref moParam, pDstRGB, ref nDesDataSize, IMGCNV_EBayerDemosaic.IMGCNV_DEMOSAIC_EDGE_SENSING);
                    if (ret == 0)
                    {
                        img.Dispose();
                        GetHImg(dstConvertType, pDstRGB, imgStruct.Width, imgStruct.Height, out img);
                    }
                }

                if (pScrRGB != IntPtr.Zero)
                {
                    Marshal.FreeHGlobal(pScrRGB);
                }
                if (pDstRGB != IntPtr.Zero)
                {
                    Marshal.FreeHGlobal(pDstRGB);
                }
             
            }
            catch (Exception ex)
            {
                if (pScrRGB != IntPtr.Zero)
                {
                    Marshal.FreeHGlobal(pScrRGB);
                }
                if (pDstRGB != IntPtr.Zero)
                {
                    Marshal.FreeHGlobal(pDstRGB);
                }
                string memoryErr = "DaHua转码过程异常:" + Marshal.GetLastWin32Error();
                errMsg = memoryErr + "_" + ex.ToString();
                return false;
            }
            return ret == 0 ? true : false;
        }
        #endregion

    }
}
