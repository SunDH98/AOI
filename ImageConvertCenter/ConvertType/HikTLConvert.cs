using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using HalconDotNet;
using CameraFactory;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace ImageConvertCenter.ConvertType
{
    public class HikTLConvert:ImgConverter
    {
        public HikTLConvert(int num)
        {
            process = new MVProcess();
            process.MV_MP_CreateHandle_NET();
            foreach (IntPtr item in pScrRGBs)
            {
                if (item!=IntPtr.Zero)
                {
                    Marshal.FreeHGlobal(item);
                }
            }
            foreach (IntPtr item in pDstRGBs)
            {
                if (item != IntPtr.Zero)
                {
                    Marshal.FreeHGlobal(item);
                }

            }
            for (int i = 0; i < num; i++)
            {
                IntPtr ptr = IntPtr.Zero;
                pScrRGBs.Add(ptr);
                IntPtr ptr1 = IntPtr.Zero;
                pDstRGBs.Add(ptr);
                DataLengths.Add(-1);
                DesDataLengths.Add(-1);
            }
        }
        MVProcess process = new MVProcess();
        [DllImport("kernel32", SetLastError = true)]
        static extern IntPtr LocalFree(IntPtr mem);
        //uFlags :0x0040申请内存并初始化为zero    0x0000//申请内存
        //uBytes：内存长度
        [DllImport("kernel32", SetLastError = true)]
        static extern IntPtr LocalAlloc(uint uFlags, uint uBytes);

        List<IntPtr> pScrRGBs = new List<IntPtr>();
        List<IntPtr> pDstRGBs = new List<IntPtr>();
        List<int> DataLengths = new List<int>();
        List<int> DesDataLengths = new List<int>();
        int nRet = MVProcess.MV_MP_OK;
     

        private bool GetImgeConvertType(ref MVProcess.MV_PIXEL_CONVERT_PARAM stConvertPixelParam, ImgConvetType oriConvertType, ImgConvetType dstConvertType, ref string errMsg)
        {
            switch (oriConvertType)
            {
                case ImgConvetType.Mono8:
                    stConvertPixelParam.enSrcPixelType = MVProcess.MV_PIXEL_TYPE.PixelType_Mono8;
                    break;
                case ImgConvetType.BayerBG8:
                    stConvertPixelParam.enSrcPixelType = MVProcess.MV_PIXEL_TYPE.PixelType_BayerBG8;
                    break;
                case ImgConvetType.BayerRG8:
                    stConvertPixelParam.enSrcPixelType = MVProcess.MV_PIXEL_TYPE.PixelType_BayerRG8;
                    break;
                case ImgConvetType.BayerGB8:
                    stConvertPixelParam.enSrcPixelType = MVProcess.MV_PIXEL_TYPE.PixelType_BayerGB8;
                    break;
                case ImgConvetType.BayerGB12:
                    stConvertPixelParam.enSrcPixelType = MVProcess.MV_PIXEL_TYPE.PixelType_BayerGB12;
                    break;
                case ImgConvetType.RGB24_Packed:
                    stConvertPixelParam.enDstPixelType = MVProcess.MV_PIXEL_TYPE.PixelType_RGB24_Packed;
                    break;
                case ImgConvetType.BGR24_Packed:
                    stConvertPixelParam.enDstPixelType = MVProcess.MV_PIXEL_TYPE.PixelType_BGR24_Packed;
                    break;
                default:
                    errMsg += "未实现改转换类型" + oriConvertType.ToString();
                    break;
            }

            switch (dstConvertType)
            {
                case ImgConvetType.Mono8:
                    stConvertPixelParam.enDstPixelType = MVProcess.MV_PIXEL_TYPE.PixelType_Mono8;
                    break;
                case ImgConvetType.BayerBG8:
                    stConvertPixelParam.enDstPixelType = MVProcess.MV_PIXEL_TYPE.PixelType_BayerBG8;
                    break;
                case ImgConvetType.BayerRG8:
                    stConvertPixelParam.enDstPixelType = MVProcess.MV_PIXEL_TYPE.PixelType_BayerRG8;
                    break;
                case ImgConvetType.BayerGB8:
                    stConvertPixelParam.enSrcPixelType = MVProcess.MV_PIXEL_TYPE.PixelType_BayerGB8;
                    break;
                case ImgConvetType.BayerGB12:
                    stConvertPixelParam.enSrcPixelType = MVProcess.MV_PIXEL_TYPE.PixelType_BayerGB12;
                    break;
                case ImgConvetType.RGB24_Packed:
                    stConvertPixelParam.enDstPixelType = MVProcess.MV_PIXEL_TYPE.PixelType_RGB24_Packed;
                    break;
                case ImgConvetType.BGR24_Packed:
                    stConvertPixelParam.enDstPixelType = MVProcess.MV_PIXEL_TYPE.PixelType_BGR24_Packed;
                    break;
                default:
                    errMsg += "未实现改转换类型" + oriConvertType.ToString();
                    break;
            }
          
            return true;
        }

        private bool GetHImg(ImgConvetType convertType, IntPtr pDstRGB, int width, int height, out HObject img)
        {
            img = new HObject();
            try
            {
                switch (convertType)
                {
                    case ImgConvetType.Mono8:
                        img.Dispose();
                        HOperatorSet.GenImage1(out img, "byte", width, height, pDstRGB);//图片转换
                        break;
                    case ImgConvetType.BayerBG8:
                        img.Dispose();
                        HOperatorSet.GenImageInterleaved(out img, pDstRGB, "bgr", width, height, 0, "byte", width, height, 0, 0, -1, 0);
                        break;
                    case ImgConvetType.BayerRG8:
                        img.Dispose();
                        HOperatorSet.GenImageInterleaved(out img, pDstRGB, "rgb", width, height, 0, "byte", width, height, 0, 0, -1, 0);
                        break;
                    case ImgConvetType.BayerGB8:
                        img.Dispose();
                        HOperatorSet.GenImageInterleaved(out img, pDstRGB, "gbr", width, height, 0, "byte", width, height, 0, 0, -1, 0);
                        break;
                    case ImgConvetType.BayerGB12:
                        img.Dispose();
                        HOperatorSet.GenImageInterleaved(out img, pDstRGB, "gbr", width, height, 0, "byte", width, height, 0, 0, -1, 0);
                        break;
                    case ImgConvetType.RGB24_Packed:
                        img.Dispose();
                        HOperatorSet.GenImageInterleaved(out img, pDstRGB, "rgb", width, height, 0, "byte", width, height, 0, 0, -1, 0);
                        break;
                    case ImgConvetType.BGR24_Packed:
                        img.Dispose();
                        HOperatorSet.GenImageInterleaved(out img, pDstRGB, "bgr", width, height, 0, "byte", width, height, 0, 0, -1, 0);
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
        #region 接口方法
  
        public override bool CameraImageConvert(byte[] bytes, int ImageWidth, int ImageHeight, ImgConvetType oriConvertType, ImgConvetType dstConvertType, ref IntPtr pDstRGB, ref int nDesDataSize, ref string errMsg)
        {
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
            IntPtr pSrc = IntPtr.Zero;
            try
            {
                if (bytes.Length < bytesLength)
                {
                    bytesLength = bytes.Length;
                }
                MVProcess.MV_PIXEL_CONVERT_PARAM stConvertPixelParam = new MVProcess.MV_PIXEL_CONVERT_PARAM();
                if (!GetImgeConvertType(ref stConvertPixelParam, oriConvertType, dstConvertType, ref errMsg))
                {
                    return false;
                }

                stConvertPixelParam.nWidth = (ushort)ImageWidth;
                stConvertPixelParam.nHeight = (ushort)ImageHeight;
                stConvertPixelParam.nSrcDataLen = (uint)bytesLength;
                stConvertPixelParam.iMethodValue = 4;

                int time = 0;
                do
                {
                    pSrc = Marshal.AllocHGlobal(bytesLength);

                    time++;
                } while (pSrc == IntPtr.Zero && time < 3);

                if (pSrc == IntPtr.Zero)
                {
                    errMsg += "转码pScr申请内存失败码为::" + Marshal.GetLastWin32Error();
                }
                Marshal.Copy(bytes, 0, pSrc, bytesLength);
                stConvertPixelParam.pSrcData = pSrc;

                if (oriConvertType == ImgConvetType.Mono8)
                {
                    nDesDataSize = bytesLength * 1;
                    time = 0;
                    do
                    {
                        pDstRGB = Marshal.AllocHGlobal(nDesDataSize);
                        time++;
                    } while (pDstRGB != IntPtr.Zero && time < 3);

                    if (pDstRGB == IntPtr.Zero)
                    {
                        errMsg += "转码pDst申请内存失败码为::" + Marshal.GetLastWin32Error();
                    }
                    stConvertPixelParam.pDstBuffer = pDstRGB;

                    Marshal.Copy(bytes, 0, pDstRGB, nDesDataSize);
                }
                else
                {
                    time = 0;
                    do
                    {
                        pDstRGB = Marshal.AllocHGlobal(bytesLength * 3);
                        time++;
                    } while (pDstRGB == IntPtr.Zero && time < 3);

                    if (pDstRGB == IntPtr.Zero)
                    {
                        errMsg += "转码pDst申请内存失败码为::" + Marshal.GetLastWin32Error();
                    }
                    stConvertPixelParam.pDstBuffer = pDstRGB;
                    stConvertPixelParam.nDstBufferSize = (uint)(bytesLength * 3);
                    int nRet = process.MV_MP_ConvertPixelType_NET(ref stConvertPixelParam);
                    if (MVProcess.MV_MP_OK != nRet)
                    {
                        errMsg += "HIK转码失败:" + nRet;
                        if (pSrc != IntPtr.Zero)
                        {
                            Marshal.FreeHGlobal(pSrc);
                        }
                        if (pDstRGB != IntPtr.Zero)
                        {
                            Marshal.FreeHGlobal(pDstRGB);
                        }
                        return false;
                    }
                }
                if (pSrc != IntPtr.Zero)
                {
                    Marshal.FreeHGlobal(pSrc);
                }
            }
            catch (Exception ex)
            {
                if (pSrc != IntPtr.Zero)
                {
                    Marshal.FreeHGlobal(pSrc);
                }
                if (pDstRGB != IntPtr.Zero)
                {
                    Marshal.FreeHGlobal(pDstRGB);
                }
                string memoryErr = "HiK转码异常:" + Marshal.GetLastWin32Error();
                errMsg = memoryErr + "_" + ex.ToString();
                return false;
            }
            return ret == 0 ? true : false;
        }


        public override bool CameraImageConvert(byte[] bytes, int ImageWidth, int ImageHeight, ImgConvetType oriConvertType, ImgConvetType dstConvertType, out HObject img, ref string errMsg)
        {
            img = new HObject();
            bool bret = true;
            IntPtr pDstRGB = IntPtr.Zero;
            try
            {
                int nDesDataSize = 0;
                bret = CameraImageConvert(bytes, ImageWidth, ImageHeight, oriConvertType, dstConvertType, ref pDstRGB, ref nDesDataSize, ref errMsg);
                if (bret)
                {
                    img.Dispose();
                    GetHImg(dstConvertType, pDstRGB, ImageWidth, ImageHeight, out img);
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
                string memoryErr = "Hik转码异常:" + Marshal.GetLastWin32Error();
                errMsg = errMsg + memoryErr + "_" + ex.ToString();
                return false;
            }
        }
        public override bool CameraImageConvert(ImageStruct imgStruct, ImgConvetType oriConvertType, ImgConvetType dstConvertType, out HObject img, ref string errMsg)
        {
            img =new HObject();
            IntPtr pScrRGB = IntPtr.Zero;
            IntPtr pDstRGB = IntPtr.Zero;
        
            if (imgStruct.bytes == null && imgStruct.DataLength < 1) return false;

            try
            {
                MVProcess.MV_PIXEL_CONVERT_PARAM stConvertPixelParam = new MVProcess.MV_PIXEL_CONVERT_PARAM();
                stConvertPixelParam.nWidth = (ushort)imgStruct.Width;
                stConvertPixelParam.nHeight = (ushort)imgStruct.Height;
                stConvertPixelParam.nSrcDataLen = (uint)imgStruct.DataLength;
                stConvertPixelParam.iMethodValue = 4;
                if (!GetImgeConvertType(ref stConvertPixelParam, oriConvertType, dstConvertType, ref errMsg))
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
                
                if (dstConvertType == ImgConvetType.Mono8)
                {
                    img.Dispose();
                    HOperatorSet.GenImage1(out img, "byte", imgStruct.Width, imgStruct.Height, pScrRGB);//图片转换
                }
                else
                {
                    stConvertPixelParam.pSrcData = pScrRGB;
                    int nDesDataSize = imgStruct.DataLength * 3;
                    time = 0;
                    do
                    {
                        pDstRGB = Marshal.AllocHGlobal(nDesDataSize);

                        time++;
                    } while (pDstRGB == IntPtr.Zero && time < 3);

                    if (pDstRGB == IntPtr.Zero)
                    {
                        errMsg += "转码pDst申请内存失败码为::" + Marshal.GetLastWin32Error();
                    }
                  
                    stConvertPixelParam.pDstBuffer = pDstRGB;
                    stConvertPixelParam.nDstBufferSize = (uint)nDesDataSize;
                    int nRet = process.MV_MP_ConvertPixelType_NET(ref stConvertPixelParam);
                    if (MVProcess.MV_MP_OK != nRet)
                    {
                        if (pScrRGB != IntPtr.Zero)
                        {
                            Marshal.FreeHGlobal(pScrRGB);
                        }
                        if (pDstRGB != IntPtr.Zero)
                        {
                            Marshal.FreeHGlobal(pDstRGB);
                        }
                        errMsg += "Hik转码失败:" + nRet;
                        return false;
                    }
                    else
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
                errMsg += "Hik转码过程异常::" + ex.ToString();
                return false;
            }
          
        }
        public override bool CameraImageConvert(ImageStruct imgStruct, ImgConvetType oriConvertType, ImgConvetType dstConvertType,int index, out HObject img, ref string errMsg)
        {
            img = new HObject();
           
            if (imgStruct.bytes == null && imgStruct.DataLength < 1) return false;

            try
            {
                MVProcess.MV_PIXEL_CONVERT_PARAM stConvertPixelParam = new MVProcess.MV_PIXEL_CONVERT_PARAM();
                stConvertPixelParam.nWidth = (ushort)imgStruct.Width;
                stConvertPixelParam.nHeight = (ushort)imgStruct.Height;
                stConvertPixelParam.nSrcDataLen = (uint)imgStruct.DataLength;
                stConvertPixelParam.iMethodValue = 4;
                if (!GetImgeConvertType(ref stConvertPixelParam, oriConvertType, dstConvertType, ref errMsg))
                {
                    return false;
                }

                if (DataLengths[index] != imgStruct.DataLength)
                {
                    if (pScrRGBs[index] != IntPtr.Zero)
                    {
                        Marshal.FreeHGlobal(pScrRGBs[index]);
                    }
                 
                    int time = 0;
                    do
                    {
                        pScrRGBs[index] = Marshal.AllocHGlobal(imgStruct.DataLength);
                        DataLengths[index] = imgStruct.DataLength;
                        time++;
                    } while (pScrRGBs[index] == IntPtr.Zero && time < 3);

                    if (pScrRGBs[index] == IntPtr.Zero)
                    {
                        errMsg += "转码pScr申请内存失败码为::" + Marshal.GetLastWin32Error();
                    }
                }
                Marshal.Copy(imgStruct.bytes, 0, pScrRGBs[index], imgStruct.DataLength);

                if (dstConvertType == ImgConvetType.Mono8)
                {
                    img.Dispose();
                    HOperatorSet.GenImage1(out img, "byte", imgStruct.Width, imgStruct.Height, pScrRGBs[index]);//图片转换
                }
                else
                {
                    stConvertPixelParam.pSrcData = pScrRGBs[index];
                    int nDesDataSize = imgStruct.DataLength * 3;

                    if (DesDataLengths[index] != nDesDataSize)
                    {
                        if (pDstRGBs[index] != IntPtr.Zero)
                        {
                            Marshal.FreeHGlobal(pDstRGBs[index]);
                        }

                        int time = 0;
                        do
                        {
                            pDstRGBs[index] = Marshal.AllocHGlobal(nDesDataSize);
                            DesDataLengths[index] = nDesDataSize;
                            time++;
                        } while (pDstRGBs[index] == IntPtr.Zero && time < 3);

                        if (pDstRGBs[index] == IntPtr.Zero)
                        {
                            errMsg += "转码pDes申请内存失败码为::" + Marshal.GetLastWin32Error();
                        }
                    }


                    stConvertPixelParam.pDstBuffer = pDstRGBs[index];
                    stConvertPixelParam.nDstBufferSize = (uint)nDesDataSize;
                    int nRet = process.MV_MP_ConvertPixelType_NET(ref stConvertPixelParam);
                    if (MVProcess.MV_MP_OK != nRet)
                    {
                        errMsg += "Hik转码失败:" + nRet;
                        return false;
                    }
                    else
                    {
                        img.Dispose();
                        GetHImg(dstConvertType, pDstRGBs[index], imgStruct.Width, imgStruct.Height, out img);
                    }
                }
              
                return true;
            }
            catch (Exception ex)
            {
             
                errMsg += "Hik转码过程异常::" + ex.ToString();
                return false;
            }

        }
        public override bool CameraImageConvert(byte[] bytes, int ImageWidth, int ImageHeight, ImgConvetType oriConvertType, ImgConvetType dstConvertType, int index, out HObject img, ref string errMsg)
        {
            img = new HObject();
            int bytesLength = bytes.Length;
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
                MVProcess.MV_PIXEL_CONVERT_PARAM stConvertPixelParam = new MVProcess.MV_PIXEL_CONVERT_PARAM();
                if (!GetImgeConvertType(ref stConvertPixelParam, oriConvertType, dstConvertType, ref errMsg))
                {
                    return false;
                }

                stConvertPixelParam.nWidth = (ushort)ImageWidth;
                stConvertPixelParam.nHeight = (ushort)ImageHeight;
                stConvertPixelParam.nSrcDataLen = (uint)bytesLength;
                stConvertPixelParam.iMethodValue = 4;

                if (DataLengths[index] != bytesLength)
                {
                    if (pScrRGBs[index] != IntPtr.Zero)
                    {
                        Marshal.FreeHGlobal(pScrRGBs[index]);
                    }

                    int time = 0;
                    do
                    {
                        pScrRGBs[index] = Marshal.AllocHGlobal(bytesLength);
                        DataLengths[index] = bytesLength;
                        time++;
                    } while (pScrRGBs[index] == IntPtr.Zero && time < 3);

                    if (pScrRGBs[index] == IntPtr.Zero)
                    {
                        errMsg += "转码pScr申请内存失败码为::" + Marshal.GetLastWin32Error();
                    }
                }
                Marshal.Copy(bytes, 0, pScrRGBs[index], bytesLength);
                if (dstConvertType == ImgConvetType.Mono8)
                {
                    img.Dispose();
                    HOperatorSet.GenImage1(out img, "byte", ImageWidth, ImageHeight, pScrRGBs[index]);//图片转换
                }
                else
                {
                    stConvertPixelParam.pSrcData = pScrRGBs[index];
                    int nDesDataSize = bytesLength * 3;

                    if (DesDataLengths[index] != nDesDataSize)
                    {
                        if (pDstRGBs[index] != IntPtr.Zero)
                        {
                            Marshal.FreeHGlobal(pDstRGBs[index]);
                        }

                        int time = 0;
                        do
                        {
                            pDstRGBs[index] = Marshal.AllocHGlobal(nDesDataSize);
                            DesDataLengths[index] = nDesDataSize;
                            time++;
                        } while (pDstRGBs[index] == IntPtr.Zero && time < 3);

                        if (pDstRGBs[index] == IntPtr.Zero)
                        {
                            errMsg += "转码pDes申请内存失败码为::" + Marshal.GetLastWin32Error();
                        }
                    }
                    stConvertPixelParam.pDstBuffer = pDstRGBs[index];
                    stConvertPixelParam.nDstBufferSize = (uint)nDesDataSize;
                    int nRet = process.MV_MP_ConvertPixelType_NET(ref stConvertPixelParam);
                    if (MVProcess.MV_MP_OK != nRet)
                    {
                        errMsg += "Hik转码失败:" + nRet;
                        return false;
                    }
                    else
                    {
                        img.Dispose();
                        GetHImg(dstConvertType, pDstRGBs[index], ImageWidth, ImageHeight, out img);
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                errMsg += "Hik转码过程异常::" + ex.ToString();
                return false;
            }
        }

        #endregion


        public class MVProcess
        {
            IntPtr handle;

            public MVProcess()
            {
                handle = IntPtr.Zero;
            }

            ~MVProcess()
            {
            }

            public IntPtr MV_MP_CreateHandle_NET()
            {
                if (IntPtr.Zero != handle)
                {
                    MV_MP_DestroyHandle(handle);
                    handle = IntPtr.Zero;
                }

                handle = MV_MP_CreateHandle();

                return handle;
            }
            [DllImport("MediaProcess.dll", EntryPoint = "MV_MP_CreateHandle")]
            private static extern IntPtr MV_MP_CreateHandle();

            public Int32 MV_MP_DestroyHandle_NET()
            {
                Int32 nRet = MV_MP_DestroyHandle(handle);
                handle = IntPtr.Zero;
                return nRet;
            }
            [DllImport("MediaProcess.dll", EntryPoint = "MV_MP_DestroyHandle")]
            private static extern Int32 MV_MP_DestroyHandle(IntPtr handle);

            public Int32 MV_MP_ConvertPixelType_NET(ref MV_PIXEL_CONVERT_PARAM pstCvtParam)
            {
                return MV_MP_ConvertPixelType(handle, ref pstCvtParam);
            }
            [DllImport("MediaProcess.dll", EntryPoint = "MV_MP_ConvertPixelType")]
            private static extern Int32 MV_MP_ConvertPixelType(IntPtr handle, ref MV_PIXEL_CONVERT_PARAM pstCvtParam);

            public struct MV_PIXEL_CONVERT_PARAM
            {
                public UInt16 nWidth;             // [IN]     图像宽
                public UInt16 nHeight;            // [IN]     图像高

                public MV_PIXEL_TYPE enSrcPixelType;     // [IN]     源像素格式
                public IntPtr pSrcData;           // [IN]     输入数据缓存
                public UInt32 nSrcDataLen;        // [IN]     输入数据大小

                public MV_PIXEL_TYPE enDstPixelType;     // [IN]     目标像素格式
                public IntPtr pDstBuffer;         // [OUT]    输出数据缓存
                public UInt32 nDstLen;            // [OUT]    输出数据大小
                public UInt32 nDstBufferSize;     // [IN]     提供的输出缓冲区大小

                // [IN]     Bayer格式转为RGB24的插值方法  0-最近邻 1-双线性 2-CFA_H 3-CFA_NH 4-快速CFA_NH
                public Int32 iMethodValue;

                [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
                public UInt32[] nRes;                       // 保留字节
            };

            // 像素格式定义
            public enum MV_PIXEL_TYPE
            {
                PixelType_Undefined = -1,
                PixelType_Mono8 = 0,            ///< 8bpp
                PixelType_Mono10,                   ///< 16bpp
                PixelType_Mono12,                   ///< 16bpp
                PixelType_Mono10_Packed,            ///< 12bpp
                PixelType_Mono12_Packed,            ///< 12bpp

                PixelType_BayerGR8,                 ///< bayer, GRGR..(odd line), BGBG..(even line), 8-bit samples
                PixelType_BayerRG8,                 ///< bayer, RGRG..(odd line), GBGB..(even line), 8-bit samples
                PixelType_BayerGB8,                 ///< bayer, GBGB..(odd line), RGRG..(even line), 8-bit samples
                PixelType_BayerBG8,                 ///< bayer, BGBG..(odd line), GRGR..(even line), 8-bit samples

                PixelType_BayerGB10,                ///< bayer, GBGB..(odd line), RGRG..(even line), 16-bit samples, little-endian, add by wxl
                PixelType_BayerGB10_Packed,         ///< bayer, GBGB..(odd line), RGRG..(even line), 12-bit samples, little-endian, add by wxl
                PixelType_BayerBG10,                ///< bayer, BGBG..(odd line), GRGR..(even line), 16-bit samples, little-endian, add by wxl
                PixelType_BayerBG10_Packed,         ///< bayer, BGBG..(odd line), GRGR..(even line), 12-bit samples, little-endian, add by wxl
                PixelType_BayerRG10,                ///< bayer, RGRG..(odd line), GBGB..(even line), 16-bit samples, little-endian, add by wxl
                PixelType_BayerRG10_Packed,         ///< bayer, RGRG..(odd line), GBGB..(even line), 12-bit samples, little-endian, add by wxl
                PixelType_BayerGR10,                ///< bayer, GRGR..(odd line), BGBG..(even line), 16-bit samples, little-endian, add by wxl
                PixelType_BayerGR10_Packed,         ///< bayer, GRGR..(odd line), BGBG..(even line), 12-bit samples, little-endian, add by wxl

                PixelType_BayerGB12,                ///< bayer, GBGB..(odd line), RGRG..(even line), 16-bit samples, little-endian
                PixelType_BayerGB12_Packed,         ///< bayer, GBGB..(odd line), RGRG..(even line), 12-bit samples, little-endian, add by lyh
                PixelType_BayerBG12,                ///< bayer, BGBG..(odd line), GRGR..(even line), 16-bit samples, little-endian
                PixelType_BayerBG12_Packed,         ///< bayer, BGBG..(odd line), GRGR..(even line), 12-bit samples, little-endian, add by wxl
                PixelType_BayerRG12,                ///< bayer, RGRG..(odd line), GBGB..(even line), 16-bit samples, little-endian
                PixelType_BayerRG12_Packed,         ///< bayer, RGRG..(odd line), GBGB..(even line), 12-bit samples, little-endian, add by wxl
                PixelType_BayerGR12,                ///< bayer, GRGR..(odd line), BGBG..(even line), 16-bit samples, little-endian
                PixelType_BayerGR12_Packed,         ///< bayer, GRGR..(odd line), BGBG..(even line), 12-bit samples, little-endian, add by wxl

                PixelType_YUV422_Packed,            ///< packed YUV 4:2:2, 16bpp, Cb Y0 Cr Y1 (UYVY)
                PixelType_YUV422_YUYV_Packed,       ///< packed YUV 4:2:2, 16bpp, Y0 Cb Y1 Cr (YUYV)

                PixelType_RGB24_Packed,             ///< packed RGB 8:8:8, 24bpp, RGBRGB...

                PixelType_YV12,                     ///< planar YUV 4:2:0, 12bpp, (1 Cr & Cb sample per 2x2 Y samples, UV Planar: CrCrCbCb)

                PixelType_RGB8_Packed,              ///< packed RGB 3:3:2,  8bpp,

                PixelType_BGR24_Packed,             ///< packed BGR 8:8:8, 24bpp, BGRBGR...

                PixelType_RGBA8_Packed,             ///< packed RGBA 8:8:8:8, 32bpp, RGBARGBA...
                PixelType_BGRA8_Packed,             ///< packed BGRA 8:8:8:8, 32bpp, BGRABGRA...

                PixelType_Coord3D_ABC32f,
                PixelType_Coord3D_AC32f,
                PixelType_Coord3D_AB32f,
                PixelType_Coord3D_A32f,
                PixelType_Coord3D_C32f,
                PixelType_Coord3D_ABC32,
                PixelType_Coord3D_AC32,
                PixelType_Coord3D_AB32,
                PixelType_Coord3D_A32,
                PixelType_Coord3D_C32,
                PixelType_Coord3D_ABC16,

                PixelType_Mono16,

                PixelType_RGB48_Packed,              ///< packed RGB 16:16:16, 48bpp, RGBRGB...
                PixelType_BGR48_Packed,              ///< packed BGR 16:16:16, 48bpp, BGRBGR...
                PixelType_RGBA16_Packed,             ///< packed RGBA 16:16:16:16, 64bpp, RGBARGBA...
                PixelType_BGRA16_Packed,             ///< packed BGRA 16:16:16:16, 64bpp, BGRABGRA...
                PixelType_NV12,                      ///< planar YUV 4:2:0, 12bpp, (1 Cr & Cb sample per 2x2 Y samples, UV Planar: CrCbCrCb)

                PixelType_BayerGR16,
                PixelType_BayerRG16,
                PixelType_BayerGB16,
                PixelType_BayerBG16,

                PixelType_RGB24_Planar,
                PixelType_BGR24_Planar,

                PixelType_BayerRBGG8,
                PixelType_BayerBRGG8,
                PixelType_BayerGGRB8,
                PixelType_BayerGGBR8,
            };

            public const Int32 MV_MP_OK = unchecked((Int32)0x00000000);

            // 通用错误码定义:范围0x80000000-0x800000FF
            /// <summary>Error or invalid handle</summary>
            public const Int32 MV_MP_E_HANDLE = unchecked((Int32)0x80000000);
            /// <summary>Not supported function</summary>
            public const Int32 MV_MP_E_SUPPORT = unchecked((Int32)0x80000001);
            /// <summary>Buffer overflow</summary>
            public const Int32 MV_MP_E_OVERFLOW = unchecked((Int32)0x80000002);
            /// <summary>Function calling order error</summary>
            public const Int32 MV_MP_E_CALLORDER = unchecked((Int32)0x80000003);
            /// <summary>Incorrect parameter</summary>
            public const Int32 MV_MP_E_PARA = unchecked((Int32)0x80000004);
            /// <summary>Applying resource failed</summary>
            public const Int32 MV_MP_E_RESOURCE = unchecked((Int32)0x80000006);
            /// <summary>Precondition error, or running environment changed</summary>
            public const Int32 MV_MP_E_PRECONDITION = unchecked((Int32)0x80000008);
            /// <summary>Load library failed</summary>
            public const Int32 MV_MP_E_LOAD_LIBRARY = unchecked((Int32)0x8000000C);
            /// <summary>Encryption error</summary>
            public const Int32 MV_MP_E_ENCRYPT = unchecked((Int32)0x8000000E);

            public const Int32 MV_MP_E_OTHER = unchecked((Int32)0x800000FF);
        }

    }


}
