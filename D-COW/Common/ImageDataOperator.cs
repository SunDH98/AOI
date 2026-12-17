using CameraFactory;
using HalconDotNet;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace D_AOISystem.Common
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

        /// <summary>
        /// 判断是是进行转码，还是不转码然后输出图片
        /// </summary>
        /// <param name="imgStruct"></param>
        /// <param name="isConvertFormat"></param>
        /// <param name="img"></param>
        /// <returns></returns>
        /// 
        public static bool CameraImageConvert(ImageStruct imgStruct, out HObject img, ref string errMsg)
        {
            img = null;
            IntPtr pDstRGB = IntPtr.Zero;
            IntPtr pScrRGB = IntPtr.Zero;
            int nScrLength = 0;
            int nDstLength = 0;
            int ret = 0;
            //string errMsg = string.Empty;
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
                if (imgStruct.pixelformat == PixelFormat.Color)
                    moParam.pixelForamt = (uint)ThridLibray.GvspPixelFormatType.gvspPixelBayRG8;
                else
                    moParam.pixelForamt = (uint)ThridLibray.GvspPixelFormatType.gvspPixelMono8;


                string errMsgMemoryCopy1 = string.Empty;
                string errMsgMemoryCopy2 = string.Empty;

                pScrRGB = PublicFuctionMeth.ImageDataOperator.LocalAlloc(0x0040, (uint)imgStruct.DataLength);
                Marshal.Copy(imgStruct.bytes, 0, pScrRGB, imgStruct.DataLength);

                bool isMemoryProcessOK = true;

                if (imgStruct.pixelformat == PixelFormat.Mono)
                {
                    HOperatorSet.GenImage1(out img, "byte", imgStruct.Width, imgStruct.Height, pScrRGB);//图片转换
                }
                else
                {
                    if (pDstRGB == IntPtr.Zero)
                    {
                        pDstRGB = PublicFuctionMeth.ImageDataOperator.LocalAlloc(0x0040, (uint)imgStruct.DataLength * 3);
                    }

                    int nDesDataSize = imgStruct.DataLength * 3;
                    ret = IMGCNV_ConvertToBGR24_Ex(pScrRGB, ref moParam, pDstRGB, ref nDesDataSize, IMGCNV_EBayerDemosaic.IMGCNV_DEMOSAIC_EDGE_SENSING);

                    if (ret == 0)
                        HOperatorSet.GenImageInterleaved(out img, pDstRGB, "bgr", imgStruct.Width, imgStruct.Height, 0, "byte", imgStruct.Width, imgStruct.Height, 0, 0, -1, 0);
                }

                if (pScrRGB != IntPtr.Zero)
                {
                    IntPtr tmp = PublicFuctionMeth.ImageDataOperator.LocalFree(pScrRGB);
                    if (tmp != IntPtr.Zero)
                    {
                        errMsg += "释放内存ScrRGB失败,异常码为::" + Marshal.GetLastWin32Error();
                    }
                    pScrRGB = IntPtr.Zero;
                }
                if (pDstRGB != IntPtr.Zero)
                {
                    IntPtr tmp = PublicFuctionMeth.ImageDataOperator.LocalFree(pDstRGB);
                    if (tmp != IntPtr.Zero)
                    {
                        errMsg += "释放内存ScrRGB失败,异常码为::" + Marshal.GetLastWin32Error();
                    }
                    pDstRGB = IntPtr.Zero;
                }
                if (isMemoryProcessOK != true || errMsg != string.Empty)
                {

                }
            }
            catch (Exception ex)
            {
                if (pDstRGB != IntPtr.Zero)
                {
                    IntPtr tmp = PublicFuctionMeth.ImageDataOperator.LocalFree(pDstRGB);
                    {
                        errMsg += "释放内存ScrRGB失败,异常码为::" + Marshal.GetLastWin32Error() + ex.ToString();
                    }
                    pDstRGB = IntPtr.Zero;
                }
                if (pScrRGB != IntPtr.Zero)
                {
                    IntPtr tmp = PublicFuctionMeth.ImageDataOperator.LocalFree(pScrRGB);
                    {
                        errMsg += "释放内存ScrRGB失败,异常码为::" + Marshal.GetLastWin32Error() + ex.ToString();

                    }
                    pScrRGB = IntPtr.Zero;
                }
                return false;
            }
            return ret == 0 ? true : false;
        }
     
        /// <summary>
        /// 
        /// </summary>
        /// <param name="imgDataSoft"></param>
        /// <param name="Mode"></param>
        /// <param name="img"></param>
        public static bool GenSoftTriggetImage(ImageStruct imgDataSoft, out HObject img, ref string errMsg)
        {
            //软触发时，在相机内部进行转码
            img = null;
            bool bret = false;
            try
            {
                if (imgDataSoft.bytes ==null || imgDataSoft.Width == 0 || imgDataSoft.Height == 0 || imgDataSoft.DataLength == 0) return bret; 
                //软触发，在相机内部已经完成转码
                bret = CameraImageConvert (imgDataSoft, out img,ref errMsg);
            }
            catch(Exception ex)
            {
                errMsg += ex.ToString();
                return false;
            }
            return bret;
        }
        public static bool GenDataCenterImage(int ImgType, out HObject img, ref string errMsg)
        {
            img = null;
            bool bret = false;
            try
            {
                ImageStruct ImageData = new ImageStruct ();
                if (ImgType == 1)
                {
                    if (DataCenter.OriginImageQueue.TryDequeue(out ImageData))
                    {
                        ImageConvertCenter.ImageConvertHelper.Instance.CameraImageConvert(0, ImageData, out img, out errMsg);
                        ImageData.Using = false;
                        if (img != null)
                            bret = true;
                    }
                }
                else if (ImgType == 2)
                {
                    if (DataCenter.OriginImageBackQueue.TryDequeue(out ImageData))
                    {
                        ImageConvertCenter.ImageConvertHelper.Instance.CameraImageConvert(1, ImageData, out img, out errMsg);
                        ImageData.Using = false;
                        if (img != null)
                            bret = true;
                    }
                }
            }
            catch (Exception ex)
            {
                errMsg += ex.ToString();
                return false;
            }
            return bret;
        }
   
    }
}
