
using HalconDotNet;
using PublicFuctionMeth;
using RecipeLibrary;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace D_AOISystem
{
    public class ImageAutoFocus
    {

        public static double GetFocusValue(HObject ho_Image, HObject ho_Region, AutoFocusType FocusType, int MeanImageWidth, int MeanImageHeight, ref double FocusValue)
        {
            if (ho_Image == null || ho_Image.IsInitialized() == false)
                return FocusValue;
            if (ho_Region == null || ho_Image.IsInitialized() == false)
                return FocusValue;

            HObject ho_ImageOut, ho_ImageReduceFocus;
            HOperatorSet.GenEmptyObj(out ho_ImageOut);
            HOperatorSet.GenEmptyObj(out ho_ImageReduceFocus);
            try
            {
                HOperatorSet.ReduceDomain(ho_Image, ho_Region, out ho_ImageReduceFocus);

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

        public static double GetFocusValue(HObject ho_Image, AutoFocusType FocusType, int MeanImageWidth, int MeanImageHeight,ref double FocusValue,  PointF PositionValue, HWindow hwindow)
        {
            // Local iconic variables 
           
            HObject ho_FocusRoi, ho_ImageReduceFocus;
            HObject MeanImage = null;
         
            HTuple  hv_Width = null, hv_Height = null;

            HOperatorSet.GenEmptyObj(out ho_FocusRoi);
            HOperatorSet.GenEmptyObj(out ho_ImageReduceFocus);
            HOperatorSet.GenEmptyObj(out MeanImage);

            try
            {
                HOperatorSet.GetImageSize(ho_Image, out hv_Width, out hv_Height);

                ho_FocusRoi.Dispose();
                win_focusing_camera(ho_Image, out ho_FocusRoi);
                ho_ImageReduceFocus.Dispose();
                HOperatorSet.SetDraw(hwindow, "margin");
                HOperatorSet.DispObj(ho_FocusRoi, hwindow);
                HOperatorSet.ReduceDomain(ho_Image, ho_FocusRoi, out ho_ImageReduceFocus);
                MeanImage.Dispose();
                HOperatorSet.MeanImage(ho_ImageReduceFocus, out MeanImage, MeanImageWidth, MeanImageHeight);
                evalute_definition_fun(ho_Image, FocusType, ref FocusValue);
            }
            catch(Exception ex)
            {
                //LogRegister.RegisterLogMessage(ex.Message, RegisterMessageType.Error, "");
            }
            if (ho_FocusRoi != null) ho_FocusRoi.Dispose();
            if (ho_ImageReduceFocus != null) ho_ImageReduceFocus.Dispose();
            if (MeanImage != null) MeanImage.Dispose();
            return FocusValue;
        }


        public static double GetFocusValue(HObject ho_Image, AutoFocusType FocusType, int MeanImageWidth, int MeanImageHeight, ref double FocusValue)
        {
            // Local iconic variables 

            HObject ho_FocusRoi, ho_ImageReduceFocus;
            HObject MeanImage = null;

            HTuple hv_Width = null, hv_Height = null;

            HOperatorSet.GenEmptyObj(out ho_FocusRoi);
            HOperatorSet.GenEmptyObj(out ho_ImageReduceFocus);
            HOperatorSet.GenEmptyObj(out MeanImage);

            try
            {
                HOperatorSet.GetImageSize(ho_Image, out hv_Width, out hv_Height);

                ho_FocusRoi.Dispose();
                win_focusing_camera(ho_Image, out ho_FocusRoi);
                ho_ImageReduceFocus.Dispose();
         
                HOperatorSet.ReduceDomain(ho_Image, ho_FocusRoi, out ho_ImageReduceFocus);
                MeanImage.Dispose();
                HOperatorSet.MeanImage(ho_ImageReduceFocus, out MeanImage, MeanImageWidth, MeanImageHeight);
                evalute_definition_fun(ho_Image, FocusType, ref FocusValue);
            }
            catch (Exception ex)
            {
                //LogRegister.RegisterLogMessage(ex.Message, RegisterMessageType.Error, "");
            }
            if (ho_FocusRoi != null) ho_FocusRoi.Dispose();
            if (ho_ImageReduceFocus != null) ho_ImageReduceFocus.Dispose();
            if (MeanImage != null) MeanImage.Dispose();
            return FocusValue;
        }
        // Local procedures 
        public static void win_focusing_camera(HObject ho_Image, out HObject ho_FocusRoi)
        {




            // Stack for temporary objects 
            HObject[] OTemp = new HObject[20];

            // Local iconic variables 

            HObject ho_Rectangle1 = null, ho_Rectangle2 = null;
            HObject ho_Rectangle3 = null, ho_Rectangle4 = null, ho_Rectangle5 = null;
            HObject ho_Rectangle6 = null, ho_Rectangle7 = null, ho_Rectangle8 = null;
            HObject ho_Rectangle9 = null, ho_Rectangle10 = null, ho_Rectangle11 = null;
            HObject ho_Rectangle12 = null, ho_Rectangle13 = null, ho_RectangleROI = null;

            // Local control variables 

            HTuple hv_FausingWin = new HTuple(), hv_Exception = null;
            HTuple hv_Width = null, hv_Height = null, hv_Row1 = new HTuple();
            HTuple hv_Column1 = new HTuple(), hv_Row2 = new HTuple();
            HTuple hv_Column2 = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_FocusRoi);
            HOperatorSet.GenEmptyObj(out ho_Rectangle1);
            HOperatorSet.GenEmptyObj(out ho_Rectangle2);
            HOperatorSet.GenEmptyObj(out ho_Rectangle3);
            HOperatorSet.GenEmptyObj(out ho_Rectangle4);
            HOperatorSet.GenEmptyObj(out ho_Rectangle5);
            HOperatorSet.GenEmptyObj(out ho_Rectangle6);
            HOperatorSet.GenEmptyObj(out ho_Rectangle7);
            HOperatorSet.GenEmptyObj(out ho_Rectangle8);
            HOperatorSet.GenEmptyObj(out ho_Rectangle9);
            HOperatorSet.GenEmptyObj(out ho_Rectangle10);
            HOperatorSet.GenEmptyObj(out ho_Rectangle11);
            HOperatorSet.GenEmptyObj(out ho_Rectangle12);
            HOperatorSet.GenEmptyObj(out ho_Rectangle13);
            HOperatorSet.GenEmptyObj(out ho_RectangleROI);

            try
            {

                HOperatorSet.GetImageSize(ho_Image, out hv_Width, out hv_Height);

                try
                {
                    //选取九个区域
                    ho_Rectangle1.Dispose();
                    HOperatorSet.GenRectangle1(out ho_Rectangle1, (hv_Height * 3) / 15, (hv_Width * 3) / 15,
                        (hv_Height * 5) / 15, (hv_Width * 5) / 15);
                    ho_Rectangle2.Dispose();
                    HOperatorSet.GenRectangle1(out ho_Rectangle2, (hv_Height * 7) / 15, (hv_Width * 3) / 15,
                        (hv_Height * 9) / 15, (hv_Width * 5) / 15);
                    ho_Rectangle3.Dispose();
                    HOperatorSet.GenRectangle1(out ho_Rectangle3, (hv_Height * 11) / 15, (hv_Width * 3) / 15,
                        (hv_Height * 13) / 15, (hv_Width * 5) / 15);
                    ho_Rectangle4.Dispose();
                    HOperatorSet.GenRectangle1(out ho_Rectangle4, (hv_Height * 3) / 15, (hv_Width * 7) / 15,
                        (hv_Height * 5) / 15, (hv_Width * 9) / 15);
                    ho_Rectangle5.Dispose();
                    HOperatorSet.GenRectangle1(out ho_Rectangle5, (hv_Height * 7) / 15, (hv_Width * 7) / 15,
                        (hv_Height * 9) / 15, (hv_Width * 9) / 15);
                    ho_Rectangle6.Dispose();
                    HOperatorSet.GenRectangle1(out ho_Rectangle6, (hv_Height * 11) / 15, (hv_Width * 7) / 15,
                        (hv_Height * 13) / 15, (hv_Width * 9) / 15);
                    ho_Rectangle7.Dispose();
                    HOperatorSet.GenRectangle1(out ho_Rectangle7, (hv_Height * 3) / 15, (hv_Width * 11) / 15,
                        (hv_Height * 5) / 15, (hv_Width * 13) / 15);
                    ho_Rectangle8.Dispose();
                    HOperatorSet.GenRectangle1(out ho_Rectangle8, (hv_Height * 7) / 15, (hv_Width * 11) / 15,
                        (hv_Height * 9) / 15, (hv_Width * 13) / 15);
                    ho_Rectangle9.Dispose();
                    HOperatorSet.GenRectangle1(out ho_Rectangle9, (hv_Height * 11) / 15, (hv_Width * 11) / 15,
                        (hv_Height * 13) / 15, (hv_Width * 13) / 15);
                    //针对Wafer扫描边缘，添加四个区域
                    ho_Rectangle10.Dispose();
                    HOperatorSet.GenRectangle1(out ho_Rectangle10, 0, 0, hv_Height, hv_Width / 50);
                    ho_Rectangle11.Dispose();
                    HOperatorSet.GenRectangle1(out ho_Rectangle11, 0, 0, hv_Height / 50, hv_Width);
                    ho_Rectangle12.Dispose();
                    HOperatorSet.GenRectangle1(out ho_Rectangle12, hv_Height - (hv_Height / 50),
                        0, hv_Height, hv_Width);
                    ho_Rectangle13.Dispose();
                    HOperatorSet.GenRectangle1(out ho_Rectangle13, hv_Height / 50, hv_Width - (hv_Width / 50),
                        hv_Height, hv_Width);

                    ho_RectangleROI.Dispose();
                    HOperatorSet.Union2(ho_Rectangle1, ho_Rectangle2, out ho_RectangleROI);
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.Union2(ho_RectangleROI, ho_Rectangle3, out ExpTmpOutVar_0);
                        ho_RectangleROI.Dispose();
                        ho_RectangleROI = ExpTmpOutVar_0;
                    }
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.Union2(ho_RectangleROI, ho_Rectangle4, out ExpTmpOutVar_0);
                        ho_RectangleROI.Dispose();
                        ho_RectangleROI = ExpTmpOutVar_0;
                    }
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.Union2(ho_RectangleROI, ho_Rectangle5, out ExpTmpOutVar_0);
                        ho_RectangleROI.Dispose();
                        ho_RectangleROI = ExpTmpOutVar_0;
                    }
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.Union2(ho_RectangleROI, ho_Rectangle6, out ExpTmpOutVar_0);
                        ho_RectangleROI.Dispose();
                        ho_RectangleROI = ExpTmpOutVar_0;
                    }
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.Union2(ho_RectangleROI, ho_Rectangle7, out ExpTmpOutVar_0);
                        ho_RectangleROI.Dispose();
                        ho_RectangleROI = ExpTmpOutVar_0;
                    }
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.Union2(ho_RectangleROI, ho_Rectangle8, out ExpTmpOutVar_0);
                        ho_RectangleROI.Dispose();
                        ho_RectangleROI = ExpTmpOutVar_0;
                    }


                    ho_FocusRoi.Dispose();
                    HOperatorSet.Union2(ho_RectangleROI, ho_Rectangle9, out ho_FocusRoi);


                }
                // catch (Exception1) 
                catch (Exception ex)
                {

                    //LogRegister.RegisterLogMessage("自动对焦异常:" + ex.Message, RegisterMessageType.Error, "");

                }
                ho_Rectangle1.Dispose();
                ho_Rectangle2.Dispose();
                ho_Rectangle3.Dispose();
                ho_Rectangle4.Dispose();
                ho_Rectangle5.Dispose();
                ho_Rectangle6.Dispose();
                ho_Rectangle7.Dispose();
                ho_Rectangle8.Dispose();
                ho_Rectangle9.Dispose();
                ho_Rectangle10.Dispose();
                ho_Rectangle11.Dispose();
                ho_Rectangle12.Dispose();
                ho_Rectangle13.Dispose();
                ho_RectangleROI.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_Rectangle1.Dispose();
                ho_Rectangle2.Dispose();
                ho_Rectangle3.Dispose();
                ho_Rectangle4.Dispose();
                ho_Rectangle5.Dispose();
                ho_Rectangle6.Dispose();
                ho_Rectangle7.Dispose();
                ho_Rectangle8.Dispose();
                ho_Rectangle9.Dispose();
                ho_Rectangle10.Dispose();
                ho_Rectangle11.Dispose();
                ho_Rectangle12.Dispose();
                ho_Rectangle13.Dispose();
                ho_RectangleROI.Dispose();

                throw HDevExpDefaultException;
            }
        }

        public static void evalute_definition_fun(HObject ho_Image, AutoFocusType FocusType, ref double FocusValue)
        {

            // Stack for temporary objects 
            HObject[] OTemp = new HObject[20];

            // Local iconic variables 

            HObject ho_ImageOut = null;

            // Local control variables 

            HTuple hv_WindowHandle = null, hv_Method = new HTuple();
            HTuple hv_Exception = null, hv_Width = null, hv_Height = null;
            HTuple hv_Deviation = new HTuple(), hv_Min = new HTuple();
            HTuple hv_Max = new HTuple(), hv_Range = new HTuple();
            HTuple hv_Exception1 = null;

            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_ImageOut);
           
            hv_Method = FocusType.ToString();

            ho_ImageOut.Dispose();
            ho_ImageOut = ho_Image.CopyObj(1, -1);
            {
                HObject ExpTmpOutVar_0;
                HOperatorSet.ScaleImageMax(ho_ImageOut, out ExpTmpOutVar_0);
                ho_ImageOut.Dispose();
                ho_ImageOut = ExpTmpOutVar_0;
            }
          
            try
            {
                switch(FocusType)
                {
                    case AutoFocusType.Deviation:
                    DeviationFocus(ho_ImageOut,ref FocusValue);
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
                Log.Error("自动对焦异常：" + ex.Message);
            }


            if (ho_ImageOut != null) ho_ImageOut.Dispose();
          

        }

        public static void DeviationFocus(HObject ho_Image, ref double FocusValue)
        {

            HObject ho_ImageOut = ho_Image;
            HObject ho_ImageMean = new HObject();
            HObject ho_ImageSub = new HObject(), ho_ImageResult = new HObject();
          
            HTuple hv_Value = new HTuple(), hv_Deviation = new HTuple();

            //1方差法
            ho_ImageMean.Dispose();
            HOperatorSet.RegionToMean(ho_ImageOut, ho_ImageOut, out ho_ImageMean);
            {
                HObject ExpTmpOutVar_0;
                HOperatorSet.ConvertImageType(ho_ImageMean, out ExpTmpOutVar_0, "real");
                ho_ImageMean.Dispose();
                ho_ImageMean = ExpTmpOutVar_0;
            }
            {
                HObject ExpTmpOutVar_0;
                HOperatorSet.ConvertImageType(ho_ImageOut, out ExpTmpOutVar_0, "real");
                ho_ImageOut.Dispose();
                ho_ImageOut = ExpTmpOutVar_0;
            }
            ho_ImageSub.Dispose();
            HOperatorSet.SubImage(ho_ImageOut, ho_ImageMean, out ho_ImageSub, 1, 0);
            ho_ImageResult.Dispose();
            HOperatorSet.MultImage(ho_ImageSub, ho_ImageSub, out ho_ImageResult, 1, 0);
            hv_Value.Dispose();hv_Deviation.Dispose();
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

            HOperatorSet.GenEmptyObj(out ho_ImageResult);
            HOperatorSet.GenEmptyObj(out ho_ImageLaplace4);
            HOperatorSet.GenEmptyObj(out ho_ImageLaplace8);
            HOperatorSet.GenEmptyObj(out ho_ImageResult1);

            //2Laplace
            ho_ImageLaplace4.Dispose();
            HOperatorSet.Laplace(ho_Image, out ho_ImageLaplace4, "signed", 3, "n_4");
            ho_ImageLaplace8.Dispose();
            HOperatorSet.Laplace(ho_Image, out ho_ImageLaplace8, "signed", 3, "n_8");
            ho_ImageResult1.Dispose();
            HOperatorSet.AddImage(ho_ImageLaplace4, ho_ImageLaplace4, out ho_ImageResult1, 1, 0);
            {
                HObject ExpTmpOutVar_0;
                HOperatorSet.AddImage(ho_ImageLaplace4, ho_ImageResult1, out ExpTmpOutVar_0, 1, 0);
                ho_ImageResult1.Dispose();
                ho_ImageResult1 = ExpTmpOutVar_0;
            }
            {
                HObject ExpTmpOutVar_0;
                HOperatorSet.AddImage(ho_ImageLaplace8, ho_ImageResult1, out ExpTmpOutVar_0, 1, 0);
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
        
        
            HObject  ho_EdgeAmplitude = new HObject();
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
           
            HObject  ho_ImageResult = new HObject();
            HObject  ho_ImageResult1 = new HObject();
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
            HOperatorSet.CropPart(ho_Image, out ho_ImagePart01, 0, 1, hv_Width - 1, hv_Height - 1);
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
            hv_Value.Dispose();hv_Deviation.Dispose();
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
            HObject ho_ImageSub = new HObject(), ho_ImageResult = new HObject() ;
           
            HObject ho_ImagePart00 = new HObject();
     
            HObject ho_ImagePart20 = new HObject();
            HTuple hv_Value = new HTuple(), hv_Deviation = new HTuple();
            HTuple hv_Width = new HTuple(), hv_Height = new HTuple();


            hv_Width.Dispose();hv_Height.Dispose();
            HOperatorSet.GetImageSize(ho_Image, out hv_Width, out hv_Height);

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
            hv_Value.Dispose(); hv_Deviation.Dispose();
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
            HOperatorSet.MultImage(ho_EdgeAmplitude, ho_BinImage, out ho_ImageResult4, 1, 0);
            ho_ImageResult.Dispose();
            HOperatorSet.MultImage(ho_ImageResult4, ho_ImageResult4, out ho_ImageResult, 1, 0);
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
