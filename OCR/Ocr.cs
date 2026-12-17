/*******************************************************************************************************************************************************************************************************************************************************
**       Copyright (c) 2021 All Rights Reserved.
**       CLR版本： 4.0.30319.42000
**       机器名称：DESKTOP-OJ9FLG9
**       唯一标识：5e6b3182-dd48-4421-8153-cce44016ef9d
**       创建人：  DingHW
**       电子邮箱：496407151@qq.com
**       创建时间：2021/8/24 13:36:24
**       描述：
*=======================================================================================================================================================================================================================================================
*修改标记
*修改时间：time
*修改人： username
*版本号： V1.0.0.0
*描述：
*************************************************************************************************************************************************************************************************************************************************************/


using HalconDotNet;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Windows.Forms.Design;
using System.Drawing.Design;
using System.Windows.Forms;
using DTools;
using System.Xml.Serialization;
using T_Common;
namespace OcrNS
{
    public class Ocr
    {
        public class ReplaceChar
        {
            public override string ToString()
            {
                return "替换字符"+ _OldChar;
            }

            [DisplayName("老字符")]
            public string _OldChar { set; get; } = "v";
            [DisplayName("新字符")]
            public string NewChar { set; get; } = "V";
        }


        public class WordScore
        {
            public string Char1 { set; get; }
            public double Score1 { set; get; }

            public string Char2 { set; get; }
            public double Score2 { set; get; }

            public string Char3 { set; get; }
            public double Score3 { set; get; }
        }


        #region 内部变量

        public OcrMethParam MethParam = new OcrMethParam();


        [XmlIgnore]
        public BindingList<WordScore> WordScoreList = new BindingList<WordScore>();


        [XmlIgnore]
        static bool isOpen = false;

        //处理结果显示委托
        [XmlIgnore]
        public  Action<string, HObject, HObject> delActionDispResult;
        [XmlIgnore]
        HTuple hv_TextModel = new HTuple ();
        [XmlIgnore]
        private HObject Image = new HObject();  //原图图片
        [XmlIgnore]
        public HObject ImageRotate = new HObject();  //原图图片
        [XmlIgnore]
        public HObject ImageRst = new HObject();//中间结果图片
        [XmlIgnore]
        public HObject CharImage = new HObject();//字符图片
        [XmlIgnore]
        public HObject CharRegions = new HObject();//字符区域
        [XmlIgnore]
        public HTuple CharResult = new HTuple();//识别结果


        [XmlIgnore]
        static bool oldModel = false;
        #endregion
        public Ocr()
        {

            ///////*********************************深度学习环境***********************************
            Init();

            if (!isOpen)
            {
                string path = Application.StartupPath + "\\dl";
                path = path + ";" + "D:\\Environment";

                //深度学习环境设定
                HOperatorSet.SetSystem("dl_dir", path);

                isOpen = true;
                oldModel = MethParam.UseNewModel;//记录状态


                string customModelFilename = @"dl\custom.hdo";

                if (MethParam.UseNewModel && File.Exists(customModelFilename))
                {
                    DeepOcrHandle.Dispose();
                    HOperatorSet.ReadDeepOcr(customModelFilename, out DeepOcrHandle);
                }
                else
                {
                    DeepOcrHandle.Dispose();
                    HOperatorSet.CreateDeepOcr("mode", "auto", out DeepOcrHandle);

                    string BestModelFilename = @"dl\model_ocrbest.hdl";
                    if (File.Exists(BestModelFilename))
                    {
                        HOperatorSet.SetDeepOcrParam(DeepOcrHandle, "recognition_model", BestModelFilename);
                    }
                }
                device.Dispose();
                //获取设备
                HOperatorSet.QueryAvailableDlDevices("runtime", "cpu", out device);
                HOperatorSet.SetDeepOcrParam(DeepOcrHandle, "device", device);
            }
        }

    
        public int Init(string strLoadPath = null)
        {
         
            if(hv_TextModel.TupleIsHandle() == true)
                HOperatorSet.ClearTextModel(hv_TextModel);
            hv_TextModel.Dispose ();            
            HOperatorSet.CreateTextModelReader ("manual", new HTuple (), out hv_TextModel);
            //加载参数
            if (null == strLoadPath)
                return -2;
            bool isRet = Load (strLoadPath);
            if (true != isRet)
                return -1;
          
            return 0;
        }


        #region 预处理相关
        /// <summary>
        /// 灰度滤波
        /// </summary>
        /// <param name="ho_image"></param>
        /// <param name="ho_ImageRst"></param>
        /// <param name="hv_GrayMaskHeigh"></param>
        /// <param name="hv_GrayMaskWidht"></param>
        /// <param name="hv_IsBackNotice"></param>
        private void GrayFilter(HObject ho_image, out HObject ho_ImageRst, HTuple hv_GrayMaskHeigh,
            HTuple hv_GrayMaskWidht, HTuple hv_IsBackNotice)
        {
            // Local iconic variables 

            HObject ho_ImageIlluminate = null, ho_imageRst;
            HObject ho_ImageClosing1 = null, ho_ImageOpening = null, ho_ImageMax = null;
            HObject ho_ImageMin = null, ho_ImageMedian = null, ho_ImageEmphasize;
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_ImageRst);
            HOperatorSet.GenEmptyObj(out ho_ImageIlluminate);
            HOperatorSet.GenEmptyObj(out ho_imageRst);
            HOperatorSet.GenEmptyObj(out ho_ImageClosing1);
            HOperatorSet.GenEmptyObj(out ho_ImageOpening);
            HOperatorSet.GenEmptyObj(out ho_ImageMax);
            HOperatorSet.GenEmptyObj(out ho_ImageMin);
            HOperatorSet.GenEmptyObj(out ho_ImageMedian);
            HOperatorSet.GenEmptyObj(out ho_ImageEmphasize);
            //illuminate (image, ImageIlluminate, 21, 21, 0.7)
            ho_ImageIlluminate.Dispose();
            ho_ImageIlluminate = new HObject(ho_image);
            ho_imageRst.Dispose();
            HOperatorSet.GenEmptyObj(out ho_imageRst);

            if ((int)(new HTuple(hv_IsBackNotice.TupleEqual(1))) != 0)
            {

                ho_ImageClosing1.Dispose();
                HOperatorSet.GrayClosingShape(ho_ImageIlluminate, out ho_ImageClosing1, hv_GrayMaskHeigh,
                    hv_GrayMaskWidht, "octagon");
                ho_imageRst.Dispose();
                ho_imageRst = new HObject(ho_ImageClosing1);
            }
            else if ((int)(new HTuple(hv_IsBackNotice.TupleEqual(0))) != 0)
            {
                ho_ImageOpening.Dispose();
                HOperatorSet.GrayOpeningShape(ho_ImageIlluminate, out ho_ImageOpening, hv_GrayMaskHeigh,
                    hv_GrayMaskWidht, "octagon");

                ho_imageRst.Dispose();
                ho_imageRst = new HObject(ho_ImageOpening);
            }
            else if ((int)(new HTuple(hv_IsBackNotice.TupleEqual(2))) != 0)
            {
                ho_ImageMax.Dispose();
                HOperatorSet.GrayDilationRect(ho_ImageIlluminate, out ho_ImageMax, hv_GrayMaskHeigh,
                    hv_GrayMaskWidht);
                ho_imageRst.Dispose();
                ho_imageRst = new HObject(ho_ImageMax);
            }
            else if ((int)(new HTuple(hv_IsBackNotice.TupleEqual(3))) != 0)
            {
                ho_ImageMin.Dispose();
                HOperatorSet.GrayErosionRect(ho_ImageIlluminate, out ho_ImageMin, hv_GrayMaskHeigh,
                    hv_GrayMaskWidht);
                ho_imageRst.Dispose();
                ho_imageRst = new HObject(ho_ImageMin);
            }
            else
            {
                ho_ImageMedian.Dispose();
                HOperatorSet.MedianRect(ho_ImageIlluminate, out ho_ImageMedian, hv_GrayMaskHeigh,
                    hv_GrayMaskWidht);
                ho_imageRst.Dispose();
                ho_imageRst = new HObject(ho_ImageMedian);
            }

            ho_ImageEmphasize.Dispose();
            HOperatorSet.Emphasize(ho_imageRst, out ho_ImageEmphasize, 5, 5, 3);
            ho_ImageRst.Dispose();
            HOperatorSet.MeanImage(ho_ImageEmphasize, out ho_ImageRst, 3, 3);
            ho_ImageIlluminate.Dispose();
            ho_imageRst.Dispose();
            ho_ImageClosing1.Dispose();
            ho_ImageOpening.Dispose();
            ho_ImageMax.Dispose();
            ho_ImageMin.Dispose();
            ho_ImageMedian.Dispose();
            ho_ImageEmphasize.Dispose();


            return;
        }
        private void NoiseFilter(HObject ho_imageF, out HObject ho_ImageRst, HTuple hv_isTextureFilter,
       HTuple hv_MinFactor, HTuple hv_SFactor, HTuple hv_ReserveFactor)
        {

            // Local iconic variables 

            HObject ho_image, ho_ImageEmphasize, ho_ImageIlluminate = null;
            HObject ho_ImageFFT, ho_PowerSpectrum, ho_ImageSmooth, ho_Regions;
            HObject ho_RegionClosing = null, ho_ConnectedRegions = null;
            HObject ho_SelectedRegions = null, ho_RegionUnion = null, ho_RegionDilation = null;
            HObject ho_ImageReduced = null, ho_LocalMaxima = null, ho_RegionDilation2 = null;
            HObject ho_ImageResult2 = null, ho_ImageFFTInv1 = null, ho_Circle = null;
            HObject ho_RegionDifference = null, ho_ImageResult = null, ho_ImageFFTInv = null;

            // Local control variables 

            HTuple hv_Width = new HTuple(), hv_Height = new HTuple();
            HTuple hv_Channels = new HTuple(), hv_Number = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_ImageRst);
            HOperatorSet.GenEmptyObj(out ho_image);
            HOperatorSet.GenEmptyObj(out ho_ImageEmphasize);
            HOperatorSet.GenEmptyObj(out ho_ImageIlluminate);
            HOperatorSet.GenEmptyObj(out ho_ImageFFT);
            HOperatorSet.GenEmptyObj(out ho_PowerSpectrum);
            HOperatorSet.GenEmptyObj(out ho_ImageSmooth);
            HOperatorSet.GenEmptyObj(out ho_Regions);
            HOperatorSet.GenEmptyObj(out ho_RegionClosing);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions);
            HOperatorSet.GenEmptyObj(out ho_RegionUnion);
            HOperatorSet.GenEmptyObj(out ho_RegionDilation);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced);
            HOperatorSet.GenEmptyObj(out ho_LocalMaxima);
            HOperatorSet.GenEmptyObj(out ho_RegionDilation2);
            HOperatorSet.GenEmptyObj(out ho_ImageResult2);
            HOperatorSet.GenEmptyObj(out ho_ImageFFTInv1);
            HOperatorSet.GenEmptyObj(out ho_Circle);
            HOperatorSet.GenEmptyObj(out ho_RegionDifference);
            HOperatorSet.GenEmptyObj(out ho_ImageResult);
            HOperatorSet.GenEmptyObj(out ho_ImageFFTInv);
            hv_Width.Dispose(); hv_Height.Dispose();
            HOperatorSet.GetImageSize(ho_imageF, out hv_Width, out hv_Height);

            hv_Channels.Dispose();
            HOperatorSet.CountChannels(ho_imageF, out hv_Channels);

            ho_image.Dispose();
            HOperatorSet.GenEmptyObj(out ho_image);

            if ((int)(new HTuple(hv_Channels.TupleGreater(1))) != 0)
            {
                ho_image.Dispose();
                HOperatorSet.AccessChannel(ho_imageF, out ho_image, 1);
            }
            else
            {
                ho_image.Dispose();
                ho_image = new HObject(ho_imageF);

            }


            ho_ImageEmphasize.Dispose();
            HOperatorSet.Emphasize(ho_image, out ho_ImageEmphasize, 3, 3, 2);
            //illuminate (image, ImageIlluminate, 20, 20, 0.7)
            ho_ImageIlluminate.Dispose();
            ho_ImageIlluminate = new HObject(ho_ImageEmphasize);

            ho_ImageFFT.Dispose();
            HOperatorSet.FftImage(ho_ImageIlluminate, out ho_ImageFFT);

            ho_PowerSpectrum.Dispose();
            HOperatorSet.PowerReal(ho_ImageFFT, out ho_PowerSpectrum);
            //MinFactor := 100
            ho_ImageSmooth.Dispose();
            HOperatorSet.BinomialFilter(ho_PowerSpectrum, out ho_ImageSmooth, 9, 9);
            ho_Regions.Dispose();
            HOperatorSet.Threshold(ho_ImageSmooth, out ho_Regions, hv_MinFactor, 900000);
            if ((int)(new HTuple(hv_isTextureFilter.TupleEqual(1))) != 0)
            {
                //***
                ho_RegionClosing.Dispose();
                HOperatorSet.ClosingCircle(ho_Regions, out ho_RegionClosing, hv_SFactor);
                ho_ConnectedRegions.Dispose();
                HOperatorSet.Connection(ho_RegionClosing, out ho_ConnectedRegions);
                ho_SelectedRegions.Dispose();
                HOperatorSet.SelectShape(ho_ConnectedRegions, out ho_SelectedRegions, "area",
                    "and", 2, 200);
                ho_RegionUnion.Dispose();
                HOperatorSet.Union1(ho_SelectedRegions, out ho_RegionUnion);
                ho_RegionDilation.Dispose();
                HOperatorSet.DilationCircle(ho_RegionUnion, out ho_RegionDilation, 3.5);

                ho_ImageReduced.Dispose();
                HOperatorSet.ReduceDomain(ho_ImageSmooth, ho_RegionDilation, out ho_ImageReduced
                    );
                HOperatorSet.SetSystem("neighborhood", 4);
                ho_LocalMaxima.Dispose();
                HOperatorSet.LocalMax(ho_ImageReduced, out ho_LocalMaxima);
                ho_RegionDilation2.Dispose();
                HOperatorSet.DilationCircle(ho_LocalMaxima, out ho_RegionDilation2, hv_ReserveFactor);
                hv_Number.Dispose();
                HOperatorSet.CountObj(ho_RegionDilation2, out hv_Number);
                if ((int)(new HTuple(hv_Number.TupleGreater(0))) != 0)
                {
                    ho_ImageResult2.Dispose();
                    HOperatorSet.PaintRegion(ho_RegionDilation2, ho_ImageFFT, out ho_ImageResult2,
                        0, "fill");
                }
                else
                {
                    ho_ImageResult2.Dispose();
                    ho_ImageResult2 = new HObject(ho_ImageFFT);
                }

                ho_ImageFFTInv1.Dispose();
                HOperatorSet.FftImageInv(ho_ImageResult2, out ho_ImageFFTInv1);

                ho_ImageRst.Dispose();
                ho_ImageRst = new HObject(ho_ImageFFTInv1);

                //***

            }
            else
            {
                //***ding****
                ho_RegionDilation.Dispose();
                HOperatorSet.DilationCircle(ho_Regions, out ho_RegionDilation, hv_SFactor);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_Circle.Dispose();
                    HOperatorSet.GenCircle(out ho_Circle, hv_Height / 2, hv_Width / 2, hv_ReserveFactor);
                }
                ho_RegionDifference.Dispose();
                HOperatorSet.Difference(ho_RegionDilation, ho_Circle, out ho_RegionDifference
                    );
                ho_ImageResult.Dispose();
                HOperatorSet.PaintRegion(ho_RegionDifference, ho_ImageFFT, out ho_ImageResult,
                    0, "fill");
                ho_ImageFFTInv.Dispose();
                HOperatorSet.FftImageInv(ho_ImageResult, out ho_ImageFFTInv);

                ho_ImageRst.Dispose();
                HOperatorSet.MeanImage(ho_ImageFFTInv, out ho_ImageRst, 2, 2);
            }
            ho_image.Dispose();
            ho_ImageEmphasize.Dispose();
            ho_ImageIlluminate.Dispose();
            ho_ImageFFT.Dispose();
            ho_PowerSpectrum.Dispose();
            ho_ImageSmooth.Dispose();
            ho_Regions.Dispose();
            ho_RegionClosing.Dispose();
            ho_ConnectedRegions.Dispose();
            ho_SelectedRegions.Dispose();
            ho_RegionUnion.Dispose();
            ho_RegionDilation.Dispose();
            ho_ImageReduced.Dispose();
            ho_LocalMaxima.Dispose();
            ho_RegionDilation2.Dispose();
            ho_ImageResult2.Dispose();
            ho_ImageFFTInv1.Dispose();
            ho_Circle.Dispose();
            ho_RegionDifference.Dispose();
            ho_ImageResult.Dispose();
            ho_ImageFFTInv.Dispose();

            hv_Width.Dispose();
            hv_Height.Dispose();
            hv_Channels.Dispose();
            hv_Number.Dispose();

            return;
        }

        public HObject GrayFilter(HObject ho_image, OcrMethParam methParam)
        {
            try
            {
                if (methParam.GrayFilterNum < 1)
                {
                    ImageRst.Clone();
                }
                //ImageRst.Dispose ();
                HObject img = ho_image.Clone();
                for (int i = 0; i < methParam.GrayFilterNum; i++)
                {
                    if (ImageRst != null)
                    {
                        ImageRst.Dispose();
                    }
                    GrayFilter(img, out ImageRst, methParam.GrayMaskHeight, methParam.GrayMaskWidth, methParam.IsBackNoticeType);
                    img.Dispose();
                    img = ImageRst.Clone();
                }
                if (img != null)
                {
                    img.Dispose();
                }
                //ImageRst.Dispose ();               
            }
            catch (Exception ex)
            {
                MessageBox.Show("灰度处理异常::" + ex.ToString());
            }
            return ImageRst;
        }
        #endregion



        public void DispResult( HTuple WindowsHandle)
        {
            if (WindowsHandle == null) return;
            
            try
            {
                HOperatorSet.ClearWindow (WindowsHandle);
                if(ImageRotate != null)
                    if(ImageRotate.IsInitialized() == true)
                        HOperatorSet.DispObj (ImageRotate, WindowsHandle);
                HObject rect = null;
                HOperatorSet.GenRectangle1(out rect, MethParam.rectRow1, MethParam.rectCol1, MethParam.rectRow2, MethParam.rectCol2);
                HOperatorSet.SetDraw (WindowsHandle, "margin");
                if (rect != null)
                {
                    HOperatorSet.DispObj (rect, WindowsHandle);
                    rect.Dispose ();
                }
                if(CharRegions != null)
                { 
                    if(CharRegions.IsInitialized() == true)
                    {
                        //HOperatorSet.DispObj (CharRegions, WindowsHandle);
                        HTuple regionNum = 0;
                        HOperatorSet.CountObj (CharRegions, out regionNum);
                        if(regionNum == CharResult.Length && regionNum > 0)
                        {
                            HTuple area, row, col;
                            HOperatorSet.AreaCenter (CharRegions, out area, out row, out col);
                            for(int i = 0; i < CharResult.Length; i++)
                            {
                                if(row.Length > i)
                                {
                                    HOperatorSet.DispText (WindowsHandle, CharResult[i], "image", row[i]+100, col[i], "red", new HTuple (), new HTuple ());
                                }
                                else
                                {
                                    HOperatorSet.DispText (WindowsHandle, CharResult[i], "image", row[row.Length-1]+100, col[col.Length -1]+100, "red", new HTuple (), new HTuple ());
                                }
                            }
                        }
                    }
                }    
                
            }
            catch(Exception ex)
            {
                return;
            }
            return;
        }
   

  
        public HObject PreProcess(HObject image,OcrMethParam methParam)
        {
            ImageRotate.Dispose();
            HOperatorSet.RotateImage(image, out ImageRotate, methParam.ImageRotateAngle, "constant");

            HObject imageMdi = ImageRotate.Clone();


            if (methParam.XMirror)
            {
                HObject tran;
                HOperatorSet.MirrorImage(imageMdi, out tran, "column");
                imageMdi.Dispose();
                imageMdi = tran;
            }

            if (methParam.YMirror)
            {
                HObject tran;
                HOperatorSet.MirrorImage(imageMdi, out tran, "row");
                imageMdi.Dispose();
                imageMdi = tran;
            }

            if (methParam.Isinverse)
            {
                HObject tran;
                HOperatorSet.InvertImage(imageMdi, out tran);
                imageMdi.Dispose();
                imageMdi = tran;
            }
            HObject tran1;
            HOperatorSet.ZoomImageFactor(imageMdi, out tran1, new HTuple(methParam.ScaleNo), new HTuple(methParam.ScaleNo), "constant");
            imageMdi.Dispose();
            imageMdi = tran1;

            if (methParam.DilationNo > 0)
            {
                HObject tran;
                //黑色字符膨胀
                HOperatorSet.GrayErosionRect(imageMdi, out tran, methParam.DilationNo, methParam.DilationNo);
                imageMdi.Dispose();
                imageMdi = tran;
            }

            if (methParam.ErosionNo > 0)
            {
                HObject tran;
                //黑色字符腐蚀
                HOperatorSet.GrayDilationRect(imageMdi, out tran, methParam.ErosionNo, methParam.ErosionNo);
                imageMdi.Dispose();
                imageMdi = tran;
            }




            if (methParam.IsGrayFilter)
            {
                HObject tran = GrayFilter(imageMdi, methParam);
                imageMdi.Dispose();
                imageMdi = tran;
            }

            if (methParam.IsNoiseFilter)
            {
                HObject tran;
                NoiseFilter(imageMdi, out tran, methParam. nIsTextureFilter, methParam.MinFactor, methParam.SFactor, methParam.ReserveFactor);
                imageMdi.Dispose();
                imageMdi = tran;
            }
         
            return imageMdi;
        }


        public string AllRun(HObject hoImg,OcrMethParam methParam)
        {
            string id = "";
            try
            {
                //预处理
                ImageRst = PreProcess(hoImg, methParam);
            
                //深度学习
                if (methParam.IsDeepOcr)
                {
                    LogFrame.Info("开始用用深度学习进行ocr识别。");

                    string words;

                    List<string> results = new List<string>();

                    //重复识别
                    for (int i = 0; i < methParam.RepeatTime; i++)
                    {
                        words = DeepOcrM(ImageRst, methParam);
                        results.Add(words);
                    }

                    var KeyCount = results.GroupBy(g => g).Select(s => new { key = s.Key, count = s.Count(), }).OrderByDescending(o => o.count).FirstOrDefault();

                    words = KeyCount.key;


                    LogFrame.Info($"识别结果为{words}");

                    return words;
                }

            }
            catch (Exception ex)
            {
                return id;
            }

            LogFrame.Info($"识别结果为{id}");

            return id;

        }


        //************************************深度学习*********************************************
        #region 深度学习参数

        [XmlIgnore]
        static HTuple DeepOcrHandle = new HTuple();
        [XmlIgnore]
        static HTuple device = new HTuple();


        public enum DeepOcrMode
        {
            //[Description("检测")]
            //Detection,
            [Description("识别")]
            Recognition = 1,
            [Description("全部")]
            All = 2
        }

     

        #endregion

        [XmlIgnore]
        public HTuple DeepOcrResult;
     
        public string DeepOcrM(HObject image,OcrMethParam methParam)
        {

            //确定ocr模式
            if (methParam.OcrMode != methParam.OcrModeOld)
            {
                if (methParam.OcrMode == DeepOcrMode.All)
                {
                    HOperatorSet.CreateDeepOcr("mode", "auto", out DeepOcrHandle);
                }
                else
                {
                    HOperatorSet.CreateDeepOcr("mode", "recognition", out DeepOcrHandle);
                }

                HOperatorSet.SetDeepOcrParam(DeepOcrHandle, "device", device);

                methParam.OcrModeOld = methParam.OcrMode;
            }


            //确定是否使用自有模型
            if (methParam.UseNewModel != oldModel)
            {
                //清空老句柄
                HOperatorSet.ClearHandle(DeepOcrHandle);


                oldModel = methParam.UseNewModel;//状态传递

                //如果状态有变
                string customModelFilename = @"dl\custom.hdo";

                if (methParam.UseNewModel && File.Exists(customModelFilename))
                {
                    HOperatorSet.ReadDeepOcr(customModelFilename, out DeepOcrHandle);
                }
                else
                {
                    HOperatorSet.CreateDeepOcr("mode", "auto", out DeepOcrHandle);


                    string BestModelFilename = @"dl\model_ocrbest.hdl";
                    if (File.Exists(BestModelFilename))
                    {
                        HOperatorSet.SetDeepOcrParam(DeepOcrHandle, "recognition_model", BestModelFilename);
                    }
                }

                //获取设备
                HOperatorSet.QueryAvailableDlDevices("runtime", "cpu", out device);
                HOperatorSet.SetDeepOcrParam(DeepOcrHandle, "device", device);

            }


            HObject imagePart;
            //先截取检测区域
            HOperatorSet.CropRectangle1(image, out imagePart, methParam.rectRow1, methParam.rectCol1, methParam.rectRow2, methParam.rectCol2);

            HTuple wordsTuple = "";

            switch (methParam.OcrMode)
            {
                case DeepOcrMode.Recognition:

                    HOperatorSet.SetDeepOcrParam(DeepOcrHandle, "recognition_batch_size", methParam.BatchSize);
                    HOperatorSet.SetDeepOcrParam(DeepOcrHandle, "recognition_image_width", methParam.RecogntionImageWidth);
                    HOperatorSet.SetDeepOcrParam(DeepOcrHandle, "recognition_num_char_candidates", methParam.CharNum);

                    HOperatorSet.ApplyDeepOcr(imagePart, DeepOcrHandle, "recognition", out DeepOcrResult);

                    HOperatorSet.GetDictTuple(DeepOcrResult, "word", out wordsTuple);

                    break;
                case DeepOcrMode.All:
                    HOperatorSet.SetDeepOcrParam(DeepOcrHandle, "detection_image_width", methParam.DetectImageWidth);
                    HOperatorSet.SetDeepOcrParam(DeepOcrHandle, "detection_image_height", methParam.DetectImageHeight);
                    HOperatorSet.SetDeepOcrParam(DeepOcrHandle, "detection_min_character_score", methParam.MinCharScore);
                    HOperatorSet.SetDeepOcrParam(DeepOcrHandle, "detection_min_link_score", methParam.MinLinkScore);
                    HOperatorSet.SetDeepOcrParam(DeepOcrHandle, "detection_min_word_area", methParam.MinWordArea);
                    HOperatorSet.SetDeepOcrParam(DeepOcrHandle, "detection_min_word_score", methParam.MinWordScore);


                    HOperatorSet.SetDeepOcrParam(DeepOcrHandle, "detection_orientation", 0);
                    HOperatorSet.SetDeepOcrParam(DeepOcrHandle, "detection_sort_by_line", "true");

                    HOperatorSet.SetDeepOcrParam(DeepOcrHandle, "recognition_batch_size", methParam.BatchSize);
                    HOperatorSet.SetDeepOcrParam(DeepOcrHandle, "recognition_image_width", methParam.RecogntionImageWidth);
                    HOperatorSet.SetDeepOcrParam(DeepOcrHandle, "recognition_num_char_candidates", methParam.CharNum);

                    HOperatorSet.ApplyDeepOcr(imagePart, DeepOcrHandle, "auto", out DeepOcrResult);

                    HTuple WordsReg;
                    HOperatorSet.GetDictTuple(DeepOcrResult, "words", out WordsReg);

                    HOperatorSet.GetDictTuple(WordsReg, "word", out wordsTuple);

                    break;
                default:
                    break;
            }

            if (wordsTuple.Length == 0)
            {
                return "0";
            }


            string rst = "0";
            int num = 0;

            for (int i = 0; i < wordsTuple.Length; i++)
            {

                //如果发现是目标长度，则直接跳出
                if (wordsTuple[i].S.Length == methParam.CharNum)
                {
                    rst = wordsTuple[i].S;
                    break;
                }

                //否则就找最长的字符串
                if (wordsTuple[i].S.Length > num)
                {
                    num = wordsTuple[i].S.Length;
                    rst = wordsTuple[i].S;
                }
            }

            if (methParam.IsAllBig)
            {
                rst = rst.ToUpper();
            }


            //进行字符替换
            foreach (ReplaceChar item in methParam.ReplaceCharList)
            {
                rst = rst.Replace(item._OldChar, item.NewChar);
            }


            //仅识别字母和数字
            if (methParam.IsDigOrLetter)
            {
                string newRst = "";

                for (int i = 0; i < rst.Length; i++)
                {
                    if (char.IsLetterOrDigit(rst[i]))
                    {
                        newRst += rst[i];
                    }
                }

                rst = newRst;
            }
            return rst;
        }

        public void ShowDeepRst(HTuple hv_WinHandle,HObject image)
        {
            HalconTool.dev_display_deep_ocr_results(image, hv_WinHandle, DeepOcrResult, new HTuple(), new HTuple(), MethParam.rectRow1, MethParam.rectCol1);
        }


        
        public BindingList<WordScore> GetWordScore()
        {
            WordScoreList.Clear();

            BindingList<WordScore> Rst = new BindingList<WordScore>();

            HTuple WordsReg;
            HTuple wordsTuple = "";
            HOperatorSet.GetDictTuple(DeepOcrResult, "words", out WordsReg);

            HOperatorSet.GetDictTuple(WordsReg, "word", out wordsTuple);


            if(wordsTuple.Length==0)
            {
                return Rst;
            }

            HTuple charScore;
            HOperatorSet.GetDictTuple(WordsReg, "char_candidates", out charScore);

            HTuple charScore0;
            HOperatorSet.GetDictTuple(charScore, 0, out charScore0);

            for (int i = 0; i < charScore0.Length; i++)
            {
                HTuple select = charScore0[i];
                HTuple chars;
                HOperatorSet.GetDictTuple(select, "candidate", out chars);
                HTuple scores;
                HOperatorSet.GetDictTuple(select, "confidence", out scores);

                WordScore ws = new WordScore();

                ws.Char1 = chars[0].S;
                ws.Score1 = scores[0].D;

                ws.Char2= chars[1].S;
                ws.Score2 = scores[1].D;

                ws.Char3 = chars[2].S;
                ws.Score3 = scores[2].D;

                WordScoreList.Add(ws);
            }

            Rst = WordScoreList;

            return Rst;
        }


        //**********拷贝保存，加载********
        public Ocr Clone()
        {
            Ocr newMParam = null;
            try
            {
                MemoryStream ms = new MemoryStream ();
                XmlSerializer xml = new XmlSerializer (typeof (Ocr));
                xml.Serialize (ms, this);
                ms.Seek (0, SeekOrigin.Begin);
                newMParam = (Ocr)xml.Deserialize (ms);
            }
            catch (Exception e)
            {
                MessageBox.Show ("MeasureParamSet::参数拷贝失败!!!" + e.Message);
                return newMParam;
            }
            return newMParam;
        }
        public bool Save(string filePath)
        {
            try
            {
                //保存时，考虑把训练字体库，拷贝到配方中
                XmlSerializer xs = new XmlSerializer (typeof (OcrMethParam));
                //filePath = filePath";
                if (!Directory.Exists (filePath))
                {
                    Directory.CreateDirectory (filePath);
                }
                string strFileFullName = filePath + "//OCRParam.Xml";
                //if(true != File.Exists(strFileFullName))
                //{
                //    File.Create (strFileFullName);
                //}
                using (Stream stream = new FileStream (strFileFullName, FileMode.Create, FileAccess.Write, FileShare.Read))
                {
                    xs.Serialize (stream, MethParam);
                    stream.Close ();
                }          
            }
            catch (Exception ex)
            {
                MessageBox.Show ("OCR保存异常::" + ex.Message);
                return false;
            }
            return true;
        }
        public bool Load(string filePath)
        {
            //反序列化会返回一个新的对象
            OcrMethParam mOcr = null;
            try
            {
                XmlSerializer xs = new XmlSerializer(typeof(OcrMethParam));
                //filePath = filePath + "//OCR";
                string strFileFullName = filePath + "//OCRParam.Xml";
                if (!Directory.Exists(filePath))
                {
                    return false;
                }
                if (File.Exists(strFileFullName))
                {
                    using (Stream stream = new FileStream(strFileFullName, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        mOcr = xs.Deserialize(stream) as OcrMethParam;
                        stream.Close();
                    }
                    MethParam = mOcr;
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("OCR加载异常::" + e.Message);
                return false;
            }
            return true;
        }

    }
}
