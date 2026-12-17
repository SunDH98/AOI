
using HalconDotNet;
using PublicFuctionMeth;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PublicFuctionMeth
{
    public enum AutoFocusType
    {
        Deviation = 0,
        Laplace = 1,
        Sobel = 2,
        Energy = 3,
        Brenner = 4,
        Tenegrad = 5
    }
    public class ImageAutoFocus
    {

        public static double GetFocusValue(HObject ho_Image, AutoFocusType FocusType, int MeanImageWidth, int MeanImageHeight, ref double FocusValue, HObject ho_Region = null)
        {
            if (ho_Image == null || ho_Image.IsInitialized() == false)
                return FocusValue;
            if (ho_Region == null)
            {
                HOperatorSet.GetDomain(ho_Image, out ho_Region);
            }

            HObject ho_ImageOut, ho_ImageReduceFocus;
            HOperatorSet.GenEmptyObj(out ho_ImageOut);
            HOperatorSet.GenEmptyObj(out ho_ImageReduceFocus);
            try
            {
                ho_ImageOut.Dispose();
                HOperatorSet.ReduceDomain(ho_Image, ho_Region, out ho_ImageOut);
                ho_ImageReduceFocus.Dispose();
                HOperatorSet.CropDomain(ho_ImageOut, out ho_ImageReduceFocus);
                ho_ImageOut.Dispose();
                HOperatorSet.MeanImage(ho_ImageReduceFocus, out ho_ImageOut, MeanImageWidth, MeanImageHeight);

                switch (FocusType)
                {
                    case AutoFocusType.Deviation:
                        DeviationFocus(ho_ImageOut, ref FocusValue);
                        break;
                    case AutoFocusType.Laplace:
                        LaplaceFocus(ho_ImageOut, ref FocusValue);
                        break;
                    case AutoFocusType.Sobel:
                        SobelFocus(ho_ImageOut, ref FocusValue);
                        break;
                    case AutoFocusType.Energy:
                        EnergyFocus(ho_ImageOut, ref FocusValue);
                        break;
                    case AutoFocusType.Tenegrad:
                        TenegradFocus(ho_ImageOut, ref FocusValue);
                        break;
                    case AutoFocusType.Brenner:
                        BrennerFocus(ho_ImageOut, ref FocusValue);
                        break;
                    default:
                        break;
                }

            }
            catch (Exception ex)
            {

            }
            finally
            {
                ho_ImageOut.Dispose();
                ho_ImageReduceFocus.Dispose();
            }
            return FocusValue;
        }


        public static void DeviationFocus(HObject ho_Image, ref double FocusValue)
        {
            HObject ho_ImageMean = new HObject();
            HObject ho_ImageSub = new HObject(), ho_ImageResult = new HObject();
            HTuple hv_Value = new HTuple(), hv_Deviation = new HTuple();


            //1方差法
            ho_ImageMean.Dispose();
            HOperatorSet.RegionToMean(ho_Image, ho_Image, out ho_ImageMean);
            {
                HObject ExpTmpOutVar_0;
                HOperatorSet.ConvertImageType(ho_ImageMean, out ExpTmpOutVar_0, "real");
                ho_ImageMean.Dispose();
                ho_ImageMean = ExpTmpOutVar_0;
            }
            {
                HObject ExpTmpOutVar_0;
                HOperatorSet.ConvertImageType(ho_Image, out ExpTmpOutVar_0, "real");
                ho_Image.Dispose();
                ho_Image = ExpTmpOutVar_0;
            }
            ho_ImageSub.Dispose();
            HOperatorSet.SubImage(ho_Image, ho_ImageMean, out ho_ImageSub, 1, 0);
            ho_ImageResult.Dispose();
            HOperatorSet.MultImage(ho_ImageSub, ho_ImageSub, out ho_ImageResult, 1, 0);
            hv_Value.Dispose(); hv_Deviation.Dispose();
            HOperatorSet.Intensity(ho_ImageResult, ho_ImageResult, out hv_Value, out hv_Deviation);
            if (hv_Value.TupleLength() > 0)
                FocusValue = hv_Value[0].D;

            ho_ImageMean.Dispose();
            ho_ImageSub.Dispose();
            ho_ImageResult.Dispose();
            hv_Value.Dispose();
            hv_Deviation.Dispose();
        }

        public static void LaplaceFocus(HObject ho_Image, ref double FocusValue)
        {
            HObject ho_ImageResult = new HObject(), ho_ImageLaplace4 = new HObject();
            HObject ho_ImageLaplace8 = new HObject(), ho_ImageResult1 = new HObject();
            HTuple hv_Value = new HTuple(), hv_Deviation = new HTuple();


            //2Laplace
            ho_ImageLaplace4.Dispose();
            HOperatorSet.Laplace(ho_Image, out ho_ImageLaplace4, "signed", 3, "n_4");
            ho_ImageLaplace8.Dispose();
            HOperatorSet.Laplace(ho_Image, out ho_ImageLaplace8, "signed", 3, "n_8");
            ho_ImageResult1.Dispose();
            HOperatorSet.AddImage(ho_ImageLaplace4, ho_ImageLaplace4, out ho_ImageResult1, 1, 0);
            {
                HObject ExpTmpOutVar_0;
                HOperatorSet.AddImage(ho_ImageLaplace4, ho_ImageResult1, out ExpTmpOutVar_0,
                    1, 0);
                ho_ImageResult1.Dispose();
                ho_ImageResult1 = ExpTmpOutVar_0;
            }
            {
                HObject ExpTmpOutVar_0;
                HOperatorSet.AddImage(ho_ImageLaplace8, ho_ImageResult1, out ExpTmpOutVar_0,
                    1, 0);
                ho_ImageResult1.Dispose();
                ho_ImageResult1 = ExpTmpOutVar_0;
            }
            ho_ImageResult.Dispose();
            HOperatorSet.MultImage(ho_ImageResult1, ho_ImageResult1, out ho_ImageResult, 1, 0);
            hv_Value.Dispose();hv_Deviation.Dispose();
            HOperatorSet.Intensity(ho_ImageResult, ho_ImageResult, out hv_Value, out hv_Deviation);
            if (hv_Value.TupleLength() > 0)
                FocusValue = hv_Value[0].D;

            ho_ImageResult.Dispose();
            ho_ImageLaplace4.Dispose();
            ho_ImageLaplace8.Dispose();
            ho_ImageResult1.Dispose();
            hv_Value.Dispose();
            hv_Deviation.Dispose();
        }

        public static void SobelFocus(HObject ho_Image, ref double FocusValue)
        {

            HObject ho_EdgeAmplitude = new HObject();
            HTuple hv_Value = new HTuple(), hv_Deviation = new HTuple();
         
            ho_EdgeAmplitude.Dispose();
            HOperatorSet.SobelAmp(ho_Image, out ho_EdgeAmplitude, "sum_abs", 3);
            hv_Value.Dispose();hv_Deviation.Dispose();
            HOperatorSet.Intensity(ho_Image, ho_EdgeAmplitude, out hv_Value, out hv_Deviation);
            if (hv_Value.TupleLength() > 0)
                FocusValue = hv_Value[0].D;

            ho_EdgeAmplitude.Dispose();
            hv_Value.Dispose();
            hv_Deviation.Dispose();
        }

        public static void EnergyFocus(HObject ho_Image, ref double FocusValue)
        {
            HObject ho_ImageResult = new HObject();
            HObject ho_ImageResult1 = new HObject();
            HObject ho_ImagePart00 = new HObject(), ho_ImagePart01 = new HObject(), ho_ImagePart10 = new HObject();
            HObject ho_ImageSub1 = new HObject(), ho_ImageSub2 = new HObject(), ho_ImageResult2 = new HObject();
            HTuple hv_Value = new HTuple(), hv_Deviation = new HTuple();
            HTuple hv_Width = new HTuple(), hv_Height = new HTuple();
            //4能量梯度
            hv_Width.Dispose();hv_Height.Dispose();
            HOperatorSet.GetImageSize(ho_Image, out hv_Width, out hv_Height);
            ho_ImagePart00.Dispose();
            HOperatorSet.CropPart(ho_Image, out ho_ImagePart00, 0, 0, hv_Width - 1, hv_Height - 1);
            ho_ImagePart01.Dispose();
            HOperatorSet.CropPart(ho_Image, out ho_ImagePart01, 0, 1, hv_Width - 1,hv_Height - 1);
            ho_ImagePart10.Dispose();
            HOperatorSet.CropPart(ho_Image, out ho_ImagePart10, 1, 0, hv_Width - 1, hv_Height - 1);
            {
                HObject ExpTmpOutVar_0;
                HOperatorSet.ConvertImageType(ho_ImagePart00, out ExpTmpOutVar_0, "real");
                ho_ImagePart00.Dispose();
                ho_ImagePart00 = ExpTmpOutVar_0;
            }
            {
                HObject ExpTmpOutVar_0;
                HOperatorSet.ConvertImageType(ho_ImagePart10, out ExpTmpOutVar_0, "real");
                ho_ImagePart10.Dispose();
                ho_ImagePart10 = ExpTmpOutVar_0;
            }
            {
                HObject ExpTmpOutVar_0;
                HOperatorSet.ConvertImageType(ho_ImagePart01, out ExpTmpOutVar_0, "real");
                ho_ImagePart01.Dispose();
                ho_ImagePart01 = ExpTmpOutVar_0;
            }
            ho_ImageSub1.Dispose();
            HOperatorSet.SubImage(ho_ImagePart10, ho_ImagePart00, out ho_ImageSub1,1, 0);
            ho_ImageResult1.Dispose();
            HOperatorSet.MultImage(ho_ImageSub1, ho_ImageSub1, out ho_ImageResult1, 1, 0);
            ho_ImageSub2.Dispose();
            HOperatorSet.SubImage(ho_ImagePart01, ho_ImagePart00, out ho_ImageSub2,1, 0);
            ho_ImageResult2.Dispose();
            HOperatorSet.MultImage(ho_ImageSub2, ho_ImageSub2, out ho_ImageResult2, 1, 0);
            ho_ImageResult.Dispose();
            HOperatorSet.AddImage(ho_ImageResult1, ho_ImageResult2, out ho_ImageResult, 1, 0);
            hv_Value.Dispose(); hv_Deviation.Dispose();
            HOperatorSet.Intensity(ho_ImageResult, ho_ImageResult, out hv_Value, out hv_Deviation);
            if (hv_Value.TupleLength() > 0)
                FocusValue = hv_Value[0].D;

            ho_ImageResult.Dispose();
            ho_ImageResult1.Dispose();
            ho_ImagePart00.Dispose();
            ho_ImagePart01.Dispose();
            ho_ImagePart10.Dispose();
            ho_ImageSub1.Dispose();
            ho_ImageSub2.Dispose();
            ho_ImageResult2.Dispose();
            hv_Value.Dispose();
            hv_Deviation.Dispose();
            hv_Width.Dispose();
            hv_Height.Dispose();
        }

        public static void BrennerFocus(HObject ho_Image, ref double FocusValue)
        {
            HObject ho_ImageSub = new HObject(), ho_ImageResult = new HObject();
            HObject ho_ImagePart00 = new HObject();
            HObject ho_ImagePart20 = new HObject();
            HTuple hv_Value = new HTuple(), hv_Deviation = new HTuple();
            HTuple hv_Width = new HTuple(), hv_Height = new HTuple();


            hv_Width.Dispose(); hv_Height.Dispose();
            HOperatorSet.GetImageSize(ho_Image, out hv_Width, out hv_Height);
            //5Brenner
            ho_ImagePart00.Dispose();
            HOperatorSet.CropPart(ho_Image, out ho_ImagePart00, 0, 0, hv_Width, hv_Height - 2);
            {
                HObject ExpTmpOutVar_0;
                HOperatorSet.ConvertImageType(ho_ImagePart00, out ExpTmpOutVar_0, "real");
                ho_ImagePart00.Dispose();
                ho_ImagePart00 = ExpTmpOutVar_0;
            }
            ho_ImagePart20.Dispose();
            HOperatorSet.CropPart(ho_Image, out ho_ImagePart20, 2, 0, hv_Width, hv_Height - 2);
            {
                HObject ExpTmpOutVar_0;
                HOperatorSet.ConvertImageType(ho_ImagePart20, out ExpTmpOutVar_0, "real");
                ho_ImagePart20.Dispose();
                ho_ImagePart20 = ExpTmpOutVar_0;
            }
            ho_ImageSub.Dispose();
            HOperatorSet.SubImage(ho_ImagePart20, ho_ImagePart00, out ho_ImageSub, 1, 0);
            ho_ImageResult.Dispose();
            HOperatorSet.MultImage(ho_ImageSub, ho_ImageSub, out ho_ImageResult, 1, 0);
            hv_Value.Dispose();hv_Deviation.Dispose();
            HOperatorSet.Intensity(ho_ImageResult, ho_ImageResult, out hv_Value, out hv_Deviation);
            if (hv_Value.TupleLength() > 0)
                FocusValue = hv_Value[0].D;

            ho_ImageSub.Dispose();
            ho_ImageResult.Dispose();
            ho_ImagePart00.Dispose();
            ho_ImagePart20.Dispose();
            hv_Value.Dispose();
            hv_Deviation.Dispose();
            hv_Width.Dispose();
            hv_Height.Dispose();
        }

        public static void TenegradFocus(HObject ho_Image, ref double FocusValue)
        {
            HTuple hv_Method = new HTuple();
            HTuple hv_Width = new HTuple(), hv_Height = new HTuple();
            HTuple hv_Deviation = new HTuple(), hv_Min = new HTuple();
            HTuple hv_Max = new HTuple(), hv_Range = new HTuple();
            HTuple hv_Value = new HTuple();
      
            HObject ho_ImageResult = new HObject();
            HObject ho_EdgeAmplitude = new HObject();

            HObject ho_Region1 = new HObject(), ho_BinImage = new HObject();
            HObject ho_ImageResult4 = new HObject();

            hv_Width.Dispose();hv_Height.Dispose();
            HOperatorSet.GetImageSize(ho_Image, out hv_Width, out hv_Height);

            ho_EdgeAmplitude.Dispose();
            HOperatorSet.SobelAmp(ho_Image, out ho_EdgeAmplitude, "sum_sqrt", 3);
            hv_Min.Dispose(); hv_Max.Dispose(); hv_Range.Dispose();
            HOperatorSet.MinMaxGray(ho_EdgeAmplitude, ho_EdgeAmplitude, 0, out hv_Min, out hv_Max, out hv_Range);
            ho_Region1.Dispose();
            HOperatorSet.Threshold(ho_EdgeAmplitude, out ho_Region1, 11.8, 255);
            ho_BinImage.Dispose();
            HOperatorSet.RegionToBin(ho_Region1, out ho_BinImage, 1, 0, hv_Width, hv_Height);
            ho_ImageResult4.Dispose();
            HOperatorSet.MultImage(ho_EdgeAmplitude, ho_BinImage, out ho_ImageResult4,1, 0);
            ho_ImageResult.Dispose();
            HOperatorSet.MultImage(ho_ImageResult4, ho_ImageResult4, out ho_ImageResult, 1, 0);
            hv_Value.Dispose();hv_Deviation.Dispose();
            HOperatorSet.Intensity(ho_ImageResult, ho_ImageResult, out hv_Value, out hv_Deviation);
            if (hv_Value.TupleLength() > 0)
                FocusValue = hv_Value[0].D;

            hv_Method.Dispose();
            hv_Width.Dispose();
            hv_Height.Dispose();
            hv_Deviation.Dispose();
            hv_Min.Dispose();
            hv_Max.Dispose();
            hv_Range.Dispose();
            hv_Value.Dispose();

            ho_ImageResult.Dispose();
            ho_EdgeAmplitude.Dispose();

            ho_Region1.Dispose();
            ho_BinImage.Dispose();
            ho_ImageResult4.Dispose();
        }
    }


}
