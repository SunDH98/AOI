using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Xml.Serialization;
using CameraFactory;
using HalconDotNet;
using System.Runtime.ExceptionServices;

namespace PrescanPlat
{
    public class MatchParam
    {
      
        public MatchParam()
        {
           
        }

        #region 检测参数

        public int ImageType = 0;

        public double AngleStartRad = -2;
        public double AngleExtentRad = 4;
        public double ScoreThd = 0.5;
        public int NumMatches = 3000;
        public double MaxOverlap = 0;
        public int NumLevels = 3;
        public int NumLevelMax = 3;
        public double Greedneiss = 0.9;
        public string Subpixel = "least_squares";


        [XmlIgnore]
        public HTuple ModelID = new HTuple();
        [XmlIgnore]
        public HTuple h_AngleStartRad = -10;
        [XmlIgnore]
        public HTuple h_AngleExtentRad = 20;
        [XmlIgnore]
        public HTuple h_ScoreThd = 0.5;
        [XmlIgnore]
        public HTuple h_NumMatches = 0;
        [XmlIgnore]
        public HTuple h_MaxOverlap = 0;
        [XmlIgnore]
        public HTuple h_NumLevels = 3;
        [XmlIgnore]
        public HTuple h_Greedneiss = 0.9;
        [XmlIgnore]
        public HTuple h_Subpixel = "least_squares";
        #endregion

        #region 创建匹配模板参数
        public int CreateNumLevel = 4;
        public double CreateAngleStart = -10;
        public double CreateAngleExtent = 20;
        public double CreateAngleSteps = 0.0175;
        public double CreateMinSize = 5;
        public int CreateContrastMin = 5;
        public int CreateContrastMax = 80;
        public int CreateMinContrast = 5;
        public string CreatePolarity = "use_polarity";
        public string Create0ptimization = "auto";

        public bool useAutoAngleSteps = true;
        public bool useAutoContrast = true;
        public bool useAutoMinSize = true;
        public bool useAutoMinContrast = true;
        #endregion

        #region 目标模板定位坐标
     
        public double MatchBaseLocaRow;
 
        public double MatchBaseLocaCol;

        public double MatchBaseLocaPhi;


        #endregion
        
    }
 

    public class MatchMeth
    {
        
        public MatchMeth(string InspectRegionPath)
        {
            try
            {
                matchParamDir = InspectRegionPath;
                if (InitParam())
                {
                   
                }
            }
            catch
            {
               
            }

        }
        
        /// <summary>
        /// 匹配参数文件路径
        /// </summary>
        public string matchParamDir;

        /// <summary>
        /// 匹配参数文件名称
        /// </summary>
        public string paramFileName = "MatchParam.xml";
        
        /// <summary>
        /// 主匹配参数
        /// </summary>
        public MatchParam matchParam = new MatchParam();


        #region 公共方法
        /// <summary>
        /// 彩图转三通道，灰度图
        /// </summary>
        /// <param name="rgbImg">彩色图</param>
        /// <param name="imgRed"></param>
        /// <param name="imgGreen"></param>
        /// <param name="imgBlue"></param>
        /// <param name="imgGray"></param>
        public void RgbToGray(HObject rgbImg, out HObject imgRed, out HObject imgGreen, out HObject imgBlue, out HObject imgGray)
        {
            HOperatorSet.GenEmptyObj(out imgRed);
            HOperatorSet.GenEmptyObj(out imgGreen);
            HOperatorSet.GenEmptyObj(out imgBlue);
            HOperatorSet.GenEmptyObj(out imgGray);

            imgRed.Dispose(); imgGreen.Dispose(); imgBlue.Dispose();
            HOperatorSet.Decompose3(rgbImg, out imgRed, out imgGreen, out imgBlue);
            imgGray.Dispose();
            HOperatorSet.Rgb1ToGray(rgbImg, out imgGray);
        }

        /// <summary>
        /// 只进行匹配功能
        /// </summary>
        /// <param name="img"></param>
        /// <param name="outlineRegion"></param>
        /// <param name="InspectName"></param>
        /// <param name="matchResult"></param>
        /// <returns></returns>
        public bool StartMatchOnly(HObject img, out HTuple rows, out HTuple cols, out HTuple angles, out HTuple scores)
        {
            rows = new HTuple();
            cols = new HTuple();
            angles = new HTuple();
            scores = new HTuple();
            try
            {
                HObject dealImage;
                HOperatorSet.GenEmptyObj(out dealImage);
                HTuple channelNum = new HTuple();
                #region 预处理

                //if (matchParam.UseMedian || matchParam.UseBinaryThreshold)
                //{
                //    if (matchParam.UseMedian)
                //    {
                //        SW_time.Start();
                //        //中值滤波确保轮廓对比度下降不明显，特别是暗场照明
                //        HObject imgTemp;
                //        HOperatorSet.MedianImage(img, out imgTemp, "square", matchParam.MedianSize, "continued");
                //        dealImage.Dispose();
                //        dealImage = imgTemp;
                //        matchResult.StageTime.Add("中值处理:" + SW_time.ElapsedMilliseconds);
                //    }
                //    else if (matchParam.UseBinaryThreshold)
                //    {
                //        SW_time.Start();
                //        HObject binaryDarkRegion = new HObject();
                //        HOperatorSet.GenEmptyObj(out binaryDarkRegion);
                //        HObject tranRegion = new HObject();
                //        HOperatorSet.GenEmptyObj(out tranRegion);
                //        HObject tranImg = new HObject();
                //        HOperatorSet.GenEmptyObj(out tranImg);
                //        HTuple thresValue = new HTuple();

                //        binaryDarkRegion.Dispose(); thresValue.Dispose();
                //        HOperatorSet.BinaryThreshold(img, out binaryDarkRegion, "smooth_histo", "dark", out thresValue);
                //        tranRegion.Dispose();
                //        HOperatorSet.Connection(binaryDarkRegion, out tranRegion);
                //        binaryDarkRegion.Dispose();
                //        HOperatorSet.OpeningRectangle1(tranRegion, out binaryDarkRegion, 40, 40);
                //        tranRegion.Dispose();
                //        HOperatorSet.Union1(binaryDarkRegion, out tranRegion);
                //        tranImg.Dispose();
                //        HOperatorSet.PaintRegion(tranRegion, img, out tranImg, 0, "fill");

                //        binaryDarkRegion.Dispose();
                //        HOperatorSet.Complement(tranRegion, out binaryDarkRegion);
                //        dealImage.Dispose();
                //        HOperatorSet.PaintRegion(binaryDarkRegion, tranImg, out dealImage, 255, "fill");

                //        binaryDarkRegion.Dispose();
                //        tranImg.Dispose();
                //        tranRegion.Dispose();

                //        thresValue.Dispose();
                //        matchResult.StageTime.Add("二值化预处理:" + SW_time.ElapsedMilliseconds);

                //    }
                  
                //}
                //else
                //{
                //    dealImage.Dispose();
                //    dealImage = img;
                //}
                #endregion
                dealImage.Dispose();
                dealImage = img;
                channelNum.Dispose();
                HOperatorSet.CountChannels(dealImage, out channelNum);
                rows.Dispose(); cols.Dispose(); angles.Dispose(); scores.Dispose();
                if (channelNum >= 3)
                {
                    if (!ColorMatch(dealImage,out rows,out cols,out angles,out scores ))
                    {
                        return false;
                    }

                }
                else
                {
                    if (!GrayMatch(dealImage, out rows, out cols, out angles, out scores))
                    {
                        return false;
                    }
                }
             
                channelNum.Dispose();
                if (rows.Length > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
              
            }
            catch (Exception)
            {
                return false;
            }
         

        }

        [HandleProcessCorruptedStateExceptions]
        private bool ColorMatch(HObject img, out HTuple rows, out HTuple cols, out HTuple angles, out HTuple scores)
        {
            rows = new HTuple();
            cols = new HTuple();
            angles = new HTuple();
            scores = new HTuple();
            try
            {
                HObject matchImg = new HObject();

                HObject imgRed, imgGreen, imgBlue, imgGray;
                RgbToGray(img, out imgRed, out imgGreen, out imgBlue, out imgGray);
                matchImg.Dispose();
                #region 主定位

                if (matchParam.ImageType == (int)ImageType.原图)
                {
                    matchImg = img;
                }
                else if (matchParam.ImageType == (int)ImageType.黑白)
                {
                    matchImg = imgGray;
                }
                else
                {
                    switch (matchParam.ImageType)
                    {
                        case (int)ImageType.红:
                            matchImg = imgRed;
                            break;
                        case (int)ImageType.绿:
                            matchImg = imgGreen;
                            break;
                        case (int)ImageType.蓝:
                            matchImg = imgBlue;
                            break;
                    }
                }
                rows.Dispose(); cols.Dispose(); angles.Dispose(); scores.Dispose();
                HOperatorSet.FindShapeModel(matchImg, matchParam.ModelID, matchParam.AngleStartRad, matchParam.AngleExtentRad, matchParam.h_ScoreThd, matchParam.NumMatches, matchParam.h_MaxOverlap, matchParam.h_Subpixel, matchParam.h_NumLevels, matchParam.h_Greedneiss, out rows, out cols, out angles, out scores);

                #endregion
                imgRed.Dispose();
                imgGreen.Dispose();
                imgBlue.Dispose();
                imgGray.Dispose();

                rows.Dispose();
                cols.Dispose();
                angles.Dispose();
                scores.Dispose();

                return true;
            }
            catch (Exception ex)
            {

                Log.Error("进行彩色定位时出现异常!!");
                Log.Exception(ex);

                return false;
            }
        }
        [HandleProcessCorruptedStateExceptions]
        private bool GrayMatch(HObject img, out HTuple rows, out HTuple cols, out HTuple angles, out HTuple scores)
        {
            rows = new HTuple();
            cols = new HTuple();
            angles = new HTuple();
            scores = new HTuple();
            try
            {
                HObject matchImg = new HObject();

          
                rows.Dispose(); cols.Dispose(); angles.Dispose(); scores.Dispose();
                matchImg.Dispose();
                matchImg = img;
                #region 主定位

                rows.Dispose(); cols.Dispose(); angles.Dispose(); scores.Dispose();
                HOperatorSet.FindShapeModel(matchImg, matchParam.ModelID, matchParam.AngleStartRad, matchParam.AngleExtentRad, matchParam.h_ScoreThd, matchParam.NumMatches, matchParam.h_MaxOverlap, matchParam.h_Subpixel, matchParam.h_NumLevels, matchParam.h_Greedneiss, out rows, out cols, out angles, out scores);
                #endregion

                rows.Dispose();
                cols.Dispose();
                angles.Dispose();
                scores.Dispose();

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
     

        public bool GetModelCountor(out HObject tran)
        {
            tran = new HObject();
            try
            {
                HOperatorSet.GetShapeModelContours(out tran, matchParam.ModelID, 1);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public void DisposeData()
        {
            matchParam.h_AngleExtentRad.Dispose();
            matchParam.h_AngleStartRad.Dispose();
            matchParam.h_Greedneiss.Dispose();
            matchParam.h_MaxOverlap.Dispose();
            matchParam.h_NumLevels.Dispose();
            matchParam.h_NumMatches.Dispose();
            matchParam.h_ScoreThd.Dispose();
            matchParam.h_Subpixel.Dispose();
            HOperatorSet.ClearShapeModel(matchParam.ModelID);
            matchParam.ModelID.Dispose();
        }
     

        #endregion

        #region 私有方法
     
        private bool InitParam()
        {

            XmlSerializer xs = new XmlSerializer(typeof(MatchParam));
            if (!Directory.Exists(matchParamDir))
            {
                Directory.CreateDirectory(matchParamDir);
            }
            if (File.Exists(matchParamDir + "\\" + paramFileName))
            {
                using (Stream stream = new FileStream(matchParamDir + "\\" + paramFileName, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    matchParam = xs.Deserialize(stream) as MatchParam;
                    stream.Close();
                }
                this.matchParam.h_AngleExtentRad.Dispose();
                this.matchParam.h_AngleExtentRad = new HTuple(matchParam.AngleExtentRad).TupleRad();

                this.matchParam.h_AngleStartRad.Dispose();
                this.matchParam.h_AngleStartRad = new HTuple(matchParam.AngleStartRad).TupleRad();

                this.matchParam.h_Greedneiss.Dispose();
                this.matchParam.h_Greedneiss = new HTuple(matchParam.Greedneiss);

                this.matchParam.h_MaxOverlap.Dispose();
                this.matchParam.h_MaxOverlap = new HTuple(matchParam.MaxOverlap);
            
                this.matchParam.h_NumLevels.Dispose();
                this.matchParam.h_NumLevels = new HTuple(matchParam.NumLevels).TupleConcat(new HTuple(matchParam.NumLevelMax));
              
                this.matchParam.h_NumMatches.Dispose();
                this.matchParam.h_NumMatches = new HTuple(matchParam.NumMatches);

                this.matchParam.h_ScoreThd.Dispose();
                this.matchParam.h_ScoreThd = new HTuple(matchParam.ScoreThd);

                this.matchParam.h_Subpixel.Dispose();
                this.matchParam.h_Subpixel = new HTuple(matchParam.Subpixel);

            }
            else
            {
                return false;
            }
            if (File.Exists(matchParamDir + "\\" + "Model.shm"))
            {
                matchParam.ModelID.Dispose();
                HOperatorSet.ReadShapeModel(matchParamDir + "\\" + "Model.shm", out matchParam.ModelID);
            }
            else
            {
                return false;
            }

            return true;

        }

        /// <summary>
        /// 保存参数
        /// </summary>
        public void SaveParam()
        {
            try
            {
                XmlSerializer xs = new XmlSerializer(typeof(MatchParam));
                if (this.matchParam.h_AngleExtentRad!=null)
                {
                    this.matchParam.h_AngleExtentRad.Dispose();
                }
                this.matchParam.h_AngleExtentRad = new HTuple(matchParam.AngleExtentRad).TupleRad();
                if (this.matchParam.h_AngleStartRad != null)
                {
                    this.matchParam.h_AngleStartRad.Dispose();
                }
                this.matchParam.h_AngleStartRad = new HTuple(matchParam.AngleStartRad).TupleRad();
                if (this.matchParam.h_Greedneiss != null)
                {
                    this.matchParam.h_Greedneiss.Dispose();
                }
                this.matchParam.h_Greedneiss = new HTuple(matchParam.Greedneiss);
                if (this.matchParam.h_MaxOverlap != null)
                {
                    this.matchParam.h_MaxOverlap.Dispose();
                }
                this.matchParam.h_MaxOverlap = new HTuple(matchParam.MaxOverlap);
                if (this.matchParam.h_NumLevels != null)
                {
                    this.matchParam.h_NumLevels.Dispose();
                }
                this.matchParam.h_NumLevels = new HTuple(matchParam.NumLevels).TupleConcat(new HTuple(matchParam.NumLevelMax));
                if (this.matchParam.h_NumMatches != null)
                {
                    this.matchParam.h_NumMatches.Dispose();
                }
                this.matchParam.h_NumMatches = new HTuple(matchParam.NumMatches);
                if (this.matchParam.h_ScoreThd != null)
                {
                    this.matchParam.h_ScoreThd.Dispose();
                }
                this.matchParam.h_ScoreThd = new HTuple(matchParam.ScoreThd);
                if (this.matchParam.h_Subpixel != null)
                {
                    this.matchParam.h_Subpixel.Dispose();
                }
                this.matchParam.h_Subpixel = new HTuple(matchParam.Subpixel);

                using (Stream stream = new FileStream(matchParamDir + "\\" + paramFileName, FileMode.Create, FileAccess.Write, FileShare.Read))
                {
                    xs.Serialize(stream, this.matchParam);
                    stream.Close();
                }
            }
            catch (FileNotFoundException) { }
        }
      
        #endregion
    }
}
