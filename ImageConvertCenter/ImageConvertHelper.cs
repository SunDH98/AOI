using CameraFactory;
using HalconDotNet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace ImageConvertCenter
{

    public enum ImgConvetType
    {
        Mono8,
        BayerBG8,
        BayerRG8,
        BayerGB8,
        BayerGB12,
        RGB24_Packed,           ///< packed RGB 8:8:8, 24bpp, RGBRGB...
        BGR24_Packed,           ///< packed BGR 8:8:8, 24bpp, BGRBGR...
    }
    public enum ConverterType
    {
        HikTL,
        DaHua,
    }

    public class ImageConvertHelper
    {
        private ImageConvertHelper() { }


        private static ImageConvertHelper instance = null;


        [DisplayName("基础设置")]
        public static List<ImageConvetHelperParam> helperParams { set; get; } = new List<ImageConvetHelperParam>() { new ImageConvetHelperParam(), new ImageConvetHelperParam(), new ImageConvetHelperParam(), new ImageConvetHelperParam() };

        static string filePath = AppDomain.CurrentDomain.BaseDirectory + "\\Param\\ImgConvertParam.xml";

        public static ImageConvertHelper Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new ImageConvertHelper();
                    Load();
                  

                    foreach (ImageConvetHelperParam item in helperParams)
                    {
                       
                        switch (item.converterType)
                        {
                            case ConverterType.HikTL:
                                item.Converter = new ConvertType.HikTLConvert(item.ConvertNum);
                                break;
                            case ConverterType.DaHua:
                                item.Converter = new ConvertType.DaHuaConvert();
                                break;
                            default:
                                break;
                        }

                    }

                }

                return instance;
            }
        }
        private static void ConverterChangeMeth(ConverterType converterType)
        {
            //switch (converterType)
            //{
            //    case ConverterType.HikTL:
            //        instance.Converter = new ConvertType.HikTLConvert();
            //        break;
            //    case ConverterType.DaHua:
            //        instance.Converter = new ConvertType.DaHuaConvert();
            //        break;
            //    default:
            //        break;
            //}
        }
        public ImageConvetHelperParam GetParam(int convertIndex)
        {
            return helperParams[convertIndex];
        }
        public void SetParam()
        {
            FormImgConvertParam formImgConvertParam = new FormImgConvertParam(helperParams);
            formImgConvertParam.Show();
        }
        /// <summary>
        /// 写入图像数据至文件
        /// </summary>
        /// <param name="bytes"></param>
        /// <param name="length"></param>
        /// <param name="fileFullName"></param>
        /// <param name="errMsg"></param>
        /// <returns></returns>
        public bool WriteBytes(byte[] bytes, int length, string fileFullName, out string errMsg)
        {
            errMsg = string.Empty;
            try
            {
                int writeImgTime = 0;
                string dir = Path.GetDirectoryName(fileFullName);
                do
                {
                    try
                    {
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
                } while (!File.Exists(fileFullName) && writeImgTime < 3);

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

        public bool ReadBytes(ref byte[] bytes, ref int length, string fileFullName, out string errMsg, bool skitJudgeExit = false)
        {
            errMsg = string.Empty;
         
            length = 0;
            try
            {
                if (!skitJudgeExit)
                {
                    if (!File.Exists(fileFullName))
                    {
                        return false;
                    }
                }
              
                using (FileStream fs = new FileStream(fileFullName, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    length = (int)fs.Length;//获取流的字节长度
                    if (bytes == null || bytes.Length != length)
                    {
                        bytes = null;
                        bytes = new byte[length];
                    }

                    fs.Read(bytes, 0, length);
                    fs.Flush();//清空文件流缓存
                    fs.Close();
                }
            
            }
            catch (Exception ex)
            {
                errMsg = ex.ToString();
                return false;
            }
            return true;
        }

    
        #region 转码方法
        public bool CameraImageConvert(int convertIndex, IntPtr pSrc, int width, int height, ref IntPtr pDstRGB, out string errMsg)
        {
            errMsg = string.Empty;
            if (helperParams.Count - 1 < convertIndex)
            {
                errMsg = "转换对象为空:转码对象数" + helperParams.Count;
                return false;
            }
            ImageConvetHelperParam param = helperParams[convertIndex];
            if (param != null)
            {
                if (param.Converter.CameraImageConvert(pSrc, width, height, param.OriImgConvert, param.DstImgConvert, ref pDstRGB, ref errMsg))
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
                errMsg = "转换对象为空";
                return false;
            }

        }
        public bool CameraImageConvert(int convertIndex,IntPtr pSrc, int width, int height, out HObject img, out string errMsg)
        {
            errMsg = "";
            img = new HObject();
            if (helperParams.Count - 1 < convertIndex)
            {
                errMsg = "转换对象为空:转码对象数" + helperParams.Count;
                return false;
            }
            ImageConvetHelperParam param = helperParams[convertIndex];
            if (param != null)
            {
                img.Dispose();
                if (param.Converter.CameraImageConvert(pSrc, width, height, param.OriImgConvert, param.DstImgConvert, out img, ref errMsg))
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
                img.Dispose();
                errMsg = "转换对象为空";
                return false;
            }

        }
        public bool CameraImageConvert(int convertIndex,byte[] bytes, int ImageWidth, int ImageHeight, ref IntPtr pDstRGB, ref int nDesDataSize, out string errMsg)
        {
            errMsg = string.Empty;
            if (helperParams.Count - 1 < convertIndex)
            {
                errMsg = "转换对象为空:转码对象数" + helperParams.Count;
                return false;
            }
            ImageConvetHelperParam param = helperParams[convertIndex];
            if (param != null)
            {
                if (param.Converter.CameraImageConvert(bytes, ImageWidth, ImageHeight, param.OriImgConvert, param.DstImgConvert, ref pDstRGB, ref nDesDataSize, ref errMsg))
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
                errMsg = "转换对象为空";
                return false;
            }
        }


        //public bool CameraImageConvert(int convertIndex,byte[] bytes, int ImageWidth, int ImageHeight, out HObject img, out string errMsg)
        //{
        //    errMsg = string.Empty;
        //    img = new HObject();
        //    if (helperParams.Count - 1 < convertIndex)
        //    {
        //        errMsg = "转换对象为空:转码对象数" + helperParams.Count;
        //        return false;
        //    }
        //    ImageConvetHelperParam param = helperParams[convertIndex];
        //    if (param != null)
        //    {
        //        img.Dispose();
        //        if (param.Converter.CameraImageConvert(bytes, ImageWidth, ImageHeight, param.OriImgConvert, param.DstImgConvert, out img, ref errMsg))
        //        {
        //            if (param.ImgZoom)
        //            {
        //                HObject tran;
        //                HOperatorSet.ZoomImageFactor(img, out tran, param.ImgWidthZoomFactor, param.ImgHeightZoomFactor, "bilinear");
        //                img.Dispose();
        //                img = tran;
        //            }
        //            return true;
        //        }
        //        else
        //        {
        //            return false;
        //        }
        //    }
        //    else
        //    {
        //        img.Dispose();
        //        errMsg = "转换对象为空";
        //        return false;
        //    }
        //}
        public bool CameraImageConvert(int convertIndex, ImageStruct imgStruct, out HObject img, out string errMsg)
        {
            errMsg = "";
            img = new HObject();
            if (helperParams.Count - 1 < convertIndex)
            {
                errMsg = "转换对象为空:转码对象数" + helperParams.Count;
                return false;
            }
            ImageConvetHelperParam param = helperParams[convertIndex];
            if (param != null)
            {
                img.Dispose();
                if (param.Converter.CameraImageConvert(imgStruct, param.OriImgConvert, param.DstImgConvert, out img, ref errMsg))
                {
                    if (param.ImgZoom)
                    {
                        HObject tran;
                        HOperatorSet.ZoomImageFactor(img, out tran, param.ImgWidthZoomFactor, param.ImgHeightZoomFactor, "bilinear");
                        img.Dispose();
                        img = tran;
                       
                    }
                    if (param.ImgRotate)
                    {
                        HObject tran;
                        HOperatorSet.RotateImage(img, out tran, param.ImgRotateAngle, "constant");
                        img.Dispose();
                        img = tran;
                    }
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                img.Dispose();
                errMsg = "转换对象为空";
                return false;
            }
        }
        public bool CameraImageConvert(int convertIndex, byte[] bytes, int ImageWidth, int ImageHeight, out HObject img, out string errMsg,int threadIndex=0)
        {
            errMsg = string.Empty;
            img = new HObject();
            if (helperParams.Count - 1 < convertIndex)
            {
                errMsg = "转换对象为空:转码对象数" + helperParams.Count;
                return false;
            }
            ImageConvetHelperParam param = helperParams[convertIndex];
            if (param != null)
            {
                img.Dispose();
                if (param.Converter.CameraImageConvert(bytes, ImageWidth, ImageHeight, param.OriImgConvert, param.DstImgConvert, threadIndex, out img, ref errMsg))
                {
                    if (param.ImgZoom)
                    {
                        HObject tran;
                        HOperatorSet.ZoomImageFactor(img, out tran, param.ImgWidthZoomFactor, param.ImgHeightZoomFactor, "bilinear");
                        img.Dispose();
                        img = tran;
                    }
                    if (param.ImgRotate)
                    {
                        HObject tran;
                        HOperatorSet.RotateImage(img, out tran, param.ImgRotateAngle, "constant");
                        img.Dispose();
                        img = tran;
                    }
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                img.Dispose();
                errMsg = "转换对象为空";
                return false;
            }
        }
        public bool CameraImageConvert(int convertIndex, ImageStruct imgStruct, out HObject img, out string errMsg,int threadIndex=0)
        {
            errMsg = "";
            img = new HObject();
            if (helperParams.Count - 1 < convertIndex)
            {
                errMsg = "转换对象为空:转码对象数" + helperParams.Count;
                return false;
            }
            ImageConvetHelperParam param = helperParams[convertIndex];
            if (param != null)
            {
                img.Dispose();
                if (param.Converter.CameraImageConvert(imgStruct, param.OriImgConvert, param.DstImgConvert,threadIndex, out img, ref errMsg))
                {
                    if (param.ImgZoom)
                    {
                        HObject tran;
                        HOperatorSet.ZoomImageFactor(img, out tran, param.ImgWidthZoomFactor, param.ImgHeightZoomFactor, "bilinear");
                        img.Dispose();
                        img = tran;

                    }
                    if (param.ImgRotate)
                    {
                        HObject tran;
                        HOperatorSet.RotateImage(img, out tran, param.ImgRotateAngle, "constant");
                        img.Dispose();
                        img = tran;
                    }
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                img.Dispose();
                errMsg = "转换对象为空";
                return false;
            }
        }
        #endregion

        #region 参数设置
        public static bool Save()
        {
            string dir = Path.GetDirectoryName(filePath);
            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);
            try
            {
                if (filePath.Trim().Length == 0)
                    return false;
                string strFolder = Path.GetDirectoryName(filePath);

                XmlSerializer xs = new XmlSerializer(typeof(List<ImageConvetHelperParam>));
                using (FileStream fs = new FileStream(filePath, FileMode.Create))
                {
                    xs.Serialize(fs, helperParams);
                    fs.Close();
                }
                return true;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("序列化保存时出错，出错原因为：" + ex.ToString());
                return false;
            }
        }

        static void Load()
        {
            if (File.Exists(filePath) == false)
            {
                return;
            }

            try
            {
                XmlSerializer xml = new XmlSerializer(typeof(List<ImageConvetHelperParam>));

                using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    helperParams = (List<ImageConvetHelperParam>)xml.Deserialize(fs);
                    fs.Close();
                }

            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("当前路径::" + filePath + "序列化读取时出错，出错原因为：" + ex.ToString());
                return;
            }
        }
        #endregion
    }

    public class ImageConvetHelperParam
    {
        [XmlIgnore]
        public Action<ConverterType> ConverterChange;
        [XmlIgnore]
        public ImgConverter Converter;

        [CategoryAttribute("硬件参数"), DisplayName("图像宽度")]
        public int ImgWidth { get; set; } = 9344;
        [CategoryAttribute("硬件参数"), DisplayName("图像高度")]
        public int ImgHeight { get; set; } = 7000;
        [CategoryAttribute("硬件参数"), DisplayName("图像原始数据格式")]
        public ImgConvetType OriImgConvert { get; set; } = ImgConvetType.BayerBG8;
        [CategoryAttribute("硬件参数"), DisplayName("图像转码数据格式")]
        public ImgConvetType DstImgConvert { get; set; } = ImgConvetType.BGR24_Packed;
        [CategoryAttribute("硬件参数"), DisplayName("转码数目")]
        public int ConvertNum { get; set; } = 10;
        [CategoryAttribute("图像参数"), DisplayName("图像缩放")]
        public bool ImgZoom { get; set; } = false;

        [CategoryAttribute("图像参数"), DisplayName("宽度缩放因子")]
        public double ImgWidthZoomFactor { get; set; } = 1;

        [CategoryAttribute("图像参数"), DisplayName("高度缩放因子")]
        public double ImgHeightZoomFactor { get; set; } = 1;
        [CategoryAttribute("图像参数"), DisplayName("图像旋转")]
        public bool ImgRotate { get; set; } = false;

        [CategoryAttribute("图像参数"), DisplayName("旋转角度")]
        public double ImgRotateAngle { get; set; } = 90.00;


        public ConverterType converterType;
        [CategoryAttribute("硬件参数"), DisplayName("转码类型")]
        public ConverterType ConverterType
        {
            get
            {
                return converterType;
            }
            set
            {
          
                if (value!= converterType)
                {
                    converterType = value;
                    switch (value)
                    {
                        case ConverterType.HikTL:
                            Converter = new ConvertType.HikTLConvert(ConvertNum);
                            break;
                        case ConverterType.DaHua:
                            Converter = new ConvertType.DaHuaConvert();
                            break;
                        default:
                            break;
                    }
                }
            }
        }
  

    }


}
