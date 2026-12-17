using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using CameraFactory;
using HalconDotNet;

namespace ImageConvertCenter
{
    [XmlInclude(typeof(ConvertType.HikTLConvert))]
    [XmlInclude(typeof(ConvertType.DaHuaConvert))]
    public class ImgConverter : IImgConvert
    {
        public virtual bool CameraImageConvert(ImageStruct imgStruct, ImgConvetType oriConvertType, ImgConvetType dstConvertType,int index, out HObject img, ref string errMsg)
        {
            img = new HObject();
            errMsg = "父类未实现";
            return false;
        }
        public virtual bool CameraImageConvert(byte[] bytes, int ImageWidth, int ImageHeight, ImgConvetType oriConvertType, ImgConvetType dstConvertType, int index, out HObject img, ref string errMsg)
        {
            img = new HObject();
            errMsg = "父类未实现";
            return false;
        }



        public virtual bool CameraImageConvert(ImageStruct imgStruct, ImgConvetType oriConvertType, ImgConvetType dstConvertType, out HObject img, ref string errMsg)
        {
            img = new HObject();
            errMsg = "父类未实现";
            return false;
        }
        public virtual bool CameraImageConvert(IntPtr pSrc, int width, int height, ImgConvetType oriConvertType, ImgConvetType dstConvertType, out HObject img, ref string errMsg)
        {
            img = new HObject();
            errMsg = "父类未实现";
            return false;

        }

        public virtual bool CameraImageConvert(IntPtr pSrc, int width, int height, ImgConvetType oriConvertType, ImgConvetType dstConvertType, ref IntPtr pDstRGB, ref string errMsg)
        {
            errMsg = "父类未实现";
            return false;
        }

        public virtual bool CameraImageConvert(byte[] bytes, int ImageWidth, int ImageHeight, ImgConvetType oriConvertType, ImgConvetType dstConvertType, out HObject img, ref string errMsg)
        {
            img = new HObject();
            errMsg = "父类未实现";
            return false;
        }

        public virtual bool CameraImageConvert(byte[] bytes, int ImageWidth, int ImageHeight, ImgConvetType oriConvertType, ImgConvetType dstConvertType, ref IntPtr pDstRGB, ref int nDesDataSize, ref string errMsg)
        {
            errMsg = "父类未实现";
            return false;
        }
      
    }
}
