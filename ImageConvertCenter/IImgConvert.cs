using CameraFactory;
using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImageConvertCenter
{
    public interface IImgConvert
    {
     
        bool CameraImageConvert(byte[] bytes, int ImageWidth, int ImageHeight, ImgConvetType oriConvertType, ImgConvetType dstConvertType, out HObject img, ref string errMsg);
       
        bool CameraImageConvert(ImageStruct imgStruct, ImgConvetType oriConvertType, ImgConvetType dstConvertType, out HObject img, ref string errMsg);


        bool CameraImageConvert(ImageStruct imgStruct, ImgConvetType oriConvertType, ImgConvetType dstConvertType,int index,out HObject img, ref string errMsg);
        bool CameraImageConvert(byte[] bytes, int ImageWidth, int ImageHeight, ImgConvetType oriConvertType, ImgConvetType dstConvertType, int index, out HObject img, ref string errMsg);

        //不使用指针进行转码
        //bool CameraImageConvert(IntPtr pSrc, int width, int height, ImgConvetType oriConvertType, ImgConvetType dstConvertType, out HObject img, ref string errMsg);
        //bool CameraImageConvert(IntPtr pSrc, int width, int height, ImgConvetType oriConvertType, ImgConvetType dstConvertType, ref IntPtr pDstRGB, ref string errMsg);
        //bool CameraImageConvert(byte[] bytes, int ImageWidth, int ImageHeight, ImgConvetType oriConvertType, ImgConvetType dstConvertType, ref IntPtr pDstRGB, ref int nDesDataSize, ref string errMsg);
    }
}
