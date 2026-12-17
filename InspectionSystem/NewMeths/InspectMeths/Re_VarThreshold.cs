using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;
using HalconDotNet;

namespace InspectionSystem.InspectMeths
{
    public abstract class Re_VarThreshold
    {
        public Re_VarThreshold(string regionDir, string methName,InspectMethType inspectMethType)
        {
            ThresParamFilePath = regionDir + "\\" + inspectMethType + "_" + methName + "\\" + "VarThresholdParam.xml";
            MethName = methName;
            InspectMethType = inspectMethType;
        }

        /// <summary>
        /// 参数
        /// </summary>
        public List<VarThresholdParam> thresholdParams = new List<VarThresholdParam>();
        /// <summary>
        /// 检测参数文件路径
        /// </summary>
        public string ThresParamFilePath;
        /// <summary>
        /// 检测方法名
        /// </summary>
        public string MethName;
        /// <summary>
        /// 检测方法名
        /// </summary>
        public InspectMethType InspectMethType;

        public List<VarThresholdParam> GetThresholdParams()
        {
            return thresholdParams;
        }

        public  virtual bool InitParam()
        {
            XmlSerializer xsInspect = new XmlSerializer(typeof(List<VarThresholdParam>));
            if (!Directory.Exists(ThresParamFilePath.Substring(0, ThresParamFilePath.LastIndexOf("\\"))))
            {
                Directory.CreateDirectory(ThresParamFilePath.Substring(0, ThresParamFilePath.LastIndexOf("\\")));
            }
            if (File.Exists(ThresParamFilePath))
            {
                using (Stream stream = new FileStream(ThresParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    thresholdParams = xsInspect.Deserialize(stream) as List<VarThresholdParam>;
                    stream.Close();
                }
                return true;
            }
            else
            {
                return false;
            }

        }

        public  virtual bool SaveParam()
        {
            XmlSerializer xsInspect = new XmlSerializer(typeof(List<VarThresholdParam>));
            using (Stream stream = new FileStream(ThresParamFilePath, FileMode.Create, FileAccess.Write, FileShare.Read))
            {
                xsInspect.Serialize(stream, this.thresholdParams);
                stream.Close();
            }
            return true;
        }
        public bool ImgPreProcess(List<HObject> Imgs, HObject affineRegions, out List<CProcessImageData> preImgs)
        {
            bool ret = true;
            preImgs = new List<CProcessImageData>();
            try
            {
                foreach (VarThresholdParam item in thresholdParams)
                {
                    foreach (VarThresGroupParam param in item.thresGroupParams)
                    {
                        ImageType imageType = param.ImgType;
                        PolarityType polarityType = param.Polarity;
                        CProcessImageData processImageData = preImgs.Find(s => s.m_ImageType == imageType && s.m_ProcessImageType == polarityType);
                        if(processImageData == null)
                        {
                            CProcessImageData ImageData = new CProcessImageData();
                            ImageData.m_ProcessImageType = polarityType;
                            ImageData.m_ImageType = imageType;
                            HObject img = Imgs[(int)imageType];
                            if(img!=null)
                            {
                                HObject diffRegion_Tmp_1, paintImg_T1;
                                HOperatorSet.Difference(img, affineRegions, out diffRegion_Tmp_1);
                                if(polarityType == PolarityType.暗)
                                {
                                    HOperatorSet.PaintRegion(diffRegion_Tmp_1, img, out paintImg_T1, 0, "fill");
                                }
                                else
                                {
                                    HOperatorSet.PaintRegion(diffRegion_Tmp_1, img, out paintImg_T1, 255, "fill");
                                }
                                if(paintImg_T1 != null)
                                    ImageData.m_Img = paintImg_T1.Clone();
                                if (diffRegion_Tmp_1 != null) diffRegion_Tmp_1.Dispose();
                                if (paintImg_T1 != null) paintImg_T1.Dispose();
                            }
                            preImgs.Add(ImageData);
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                ret = false;
            }
            return ret;
        }












        public void Thresholding(List<HObject> Imgs, List<CProcessImageData> preImgs, HObject affineRegion, DefectInfo defectInfo, RunMode runMode, string regionName, out HObject ho_ThresholdRegion)
        {
            HOperatorSet.GenEmptyObj(out ho_ThresholdRegion);
            HTuple hvImageWidth = 512, hvImageHeight = 512;
            if (Imgs.Count > 0)
            {
                hvImageWidth.Dispose(); hvImageHeight.Dispose();
                HOperatorSet.GetImageSize(Imgs[0], out hvImageWidth, out hvImageHeight);
            }
            HObject inspectRegion;
            HOperatorSet.GenEmptyObj(out inspectRegion);

            HObject tran;
            HOperatorSet.Union2(inspectRegion, affineRegion, out tran);//affineRegion在这里不可以释放
            inspectRegion.Dispose();
            inspectRegion = tran;

            HObject emptyRegion, emptyObj;
            HOperatorSet.GenEmptyRegion(out emptyRegion);
            HOperatorSet.GenEmptyObj(out emptyObj);
            HTuple isEqual = new HTuple();


            //是否是第一次卡控
            bool firstThres = true;
            int ThresholdParamsNum = 0;
            foreach (VarThresholdParam item in thresholdParams)
            {
                ThresholdParamsNum++;
                HObject itemThreshold;
                HOperatorSet.GenEmptyObj(out itemThreshold);
                isEqual.Dispose();
                HOperatorSet.TestEqualRegion(inspectRegion, emptyRegion, out isEqual);

                int groupParamCnt = 0;
                if (isEqual != 1)
                {
                    #region 不进行切割直接阈值
                    foreach (VarThresGroupParam param in item.thresGroupParams)
                    {
                        HObject cropImage, cropRegion, cropRectImg;
                        HTuple cropRectRow1, cropRectCol1, cropRestRow2, cropRestCol2;
                        int rectExpandDist = 100;
                        uint clipWidthHeight = param.ClipWidthHeight >= 1 ? param.ClipWidthHeight : 1;
                        uint markWidthHeight = (param.MarkWidthHeight >= 1 && param.MarkWidthHeight < hvImageWidth.I) ? param.MarkWidthHeight : (uint)Math.Min(hvImageWidth.I, hvImageHeight);
                        #region 单组卡控
                        groupParamCnt++;
                        if (!firstThres)
                        {
                            HOperatorSet.ReduceDomain(Imgs[(int)param.ImgType], affineRegion, out cropImage);
                        }
                        else
                        {
                            HOperatorSet.ReduceDomain(Imgs[(int)param.ImgType], affineRegion, out cropImage);
                        }
                        //检测区域外扩
                        HOperatorSet.SmallestRectangle1(affineRegion, out cropRectRow1, out cropRectCol1, out cropRestRow2, out cropRestCol2);
                        HOperatorSet.GenRectangle1(out cropRegion, cropRectRow1 - rectExpandDist, cropRectCol1 - rectExpandDist, cropRestRow2 + rectExpandDist, cropRestCol2 + rectExpandDist);
                        //当前位置的
                        HOperatorSet.ReduceDomain(Imgs[(int)param.ImgType], cropRegion, out cropRectImg);
                        cropRectRow1.Dispose(); cropRectCol1.Dispose(); cropRestRow2.Dispose(); cropRestCol2.Dispose();

                 

                        HObject AffineopeningRegion, AffineConnectionOpenRegion, AffineConnectionDiffRegion, thresholdRegionTrans;
                        HObject AffineopeningRegion_H, AffineConnectionRegion_H, AffineOpeningDiffRegion, OpeningRegion_Tmp;

                        HObject AffineOpeningRegion_All;

                        HOperatorSet.OpeningRectangle1(affineRegion, out AffineopeningRegion, 1, clipWidthHeight);
                        HOperatorSet.OpeningRectangle1(affineRegion, out AffineopeningRegion_H, clipWidthHeight, 1);

                        HOperatorSet.Union2(AffineopeningRegion, AffineopeningRegion_H, out OpeningRegion_Tmp);
                        HOperatorSet.Difference(affineRegion, OpeningRegion_Tmp, out AffineOpeningDiffRegion);
                        OpeningRegion_Tmp.Dispose();
                        HOperatorSet.OpeningCircle(AffineOpeningDiffRegion, out OpeningRegion_Tmp, 1);
                        //AffineOpeningDiffRegion.Dispose();
                        //AffineOpeningDiffRegion = OpeningRegion_Tmp;



                        HOperatorSet.Connection(AffineopeningRegion, out AffineConnectionOpenRegion);
                        HOperatorSet.Connection(AffineopeningRegion_H, out AffineConnectionRegion_H);
                        HOperatorSet.Connection(AffineOpeningDiffRegion, out AffineConnectionDiffRegion);

                        HOperatorSet.GenEmptyObj(out AffineOpeningRegion_All);
                        HObject concatRegionTmp;
                        HOperatorSet.ConcatObj(AffineOpeningRegion_All, AffineConnectionOpenRegion, out concatRegionTmp);
                        AffineOpeningRegion_All.Dispose();
                        AffineOpeningRegion_All = concatRegionTmp.Clone();
                        concatRegionTmp.Dispose();
                        HOperatorSet.ConcatObj(AffineOpeningRegion_All, AffineConnectionRegion_H, out concatRegionTmp);
                        AffineOpeningRegion_All.Dispose();
                        AffineOpeningRegion_All = concatRegionTmp.Clone();
                        concatRegionTmp.Dispose();
                        HOperatorSet.ConcatObj(AffineOpeningRegion_All, AffineConnectionDiffRegion, out concatRegionTmp);
                        AffineOpeningRegion_All.Dispose();
                        AffineOpeningRegion_All = concatRegionTmp.Clone();
                        concatRegionTmp.Dispose();

                        if (AffineopeningRegion != null) AffineopeningRegion.Dispose(); if (AffineopeningRegion_H != null) AffineopeningRegion_H.Dispose();
                        if (AffineOpeningDiffRegion != null) AffineOpeningDiffRegion.Dispose();

                        HTuple AffineConnectionOpenRegionCount, AffineConnectionDiffRegionCount, AffineConnection_H_OpenRegionCount, AffineConnectionOpeningRegionCount;
                        HOperatorSet.CountObj(AffineConnectionOpenRegion, out AffineConnectionOpenRegionCount);
                        HOperatorSet.CountObj(AffineConnectionRegion_H, out AffineConnection_H_OpenRegionCount);
                        HOperatorSet.CountObj(AffineConnectionDiffRegion, out AffineConnectionDiffRegionCount);

                        HOperatorSet.CountObj(AffineOpeningRegion_All, out AffineConnectionOpeningRegionCount);

                        HOperatorSet.GenEmptyRegion(out thresholdRegionTrans);
                        HTuple lightDark;
                        if (param.Polarity == PolarityType.亮)
                        {
                            lightDark = "light";
                        }
                        else
                        {
                            lightDark = "dark";
                        }
                        int len = 1;
                        #region 独立区域的阈值
                        HObject diffRegion_T1 = null, paintImage_T1 = null;
                        bool isPreImg = false;
                        CProcessImageData processImageData = preImgs.Find(s => s.m_ImageType == param.ImgType && s.m_ProcessImageType == param.Polarity);
                        if(processImageData != null)
                        {
                            if(processImageData.m_Img != null)
                            {
                                isPreImg = true;
                                paintImage_T1 = processImageData.m_Img;
                            }
                        }
                        
                        if(!isPreImg)
                        {
                            HOperatorSet.Difference(cropRegion, affineRegion, out diffRegion_T1);
                            if (param.Polarity == PolarityType.亮)
                            {
                                HOperatorSet.PaintRegion(diffRegion_T1, cropRectImg, out paintImage_T1, 255, "fill");
                            }
                            else
                            {
                                HOperatorSet.PaintRegion(diffRegion_T1, cropRectImg, out paintImage_T1, 0, "fill");
                            }
                        }
                        for (int i = 0; i < AffineConnectionOpenRegionCount.I; i++)
                        {
                            HObject selectObj, reduceRegion, varRegion, thresholdRegionTran /*,RectRegion, IntersectionRegion,*//* diffRegion_T1, paintImage_T1*/;
                            HTuple row, col, phi, length1, length2;
                            HTuple maskWidth, maskHeight;
                            HOperatorSet.SelectObj(AffineConnectionOpenRegion, out selectObj, i + 1);

                            double save = 0;
                            if (param.SafeValue > 0)
                            {
                                save = param.SafeValue / 2;
                            }
                            HOperatorSet.SmallestRectangle2(selectObj, out row, out col, out phi, out length1, out length2);
                            //HOperatorSet.GenRectangle2(out RectRegion, row, col, phi, (length1 - save) <= 0 ? new HTuple(1): (length1 - save), length2);
                            //HOperatorSet.Intersection(RectRegion, selectObj, out IntersectionRegion);
                            if (phi >= new HTuple(45).TupleRad() || phi <= new HTuple(-45).TupleRad())
                            {
                                maskWidth = len;
                                maskHeight = markWidthHeight;
                            }
                            else
                            {
                                maskWidth = markWidthHeight;
                                maskHeight = len;
                            }

                            HOperatorSet.ReduceDomain(paintImage_T1, selectObj, out reduceRegion);
                            HOperatorSet.VarThreshold(reduceRegion, out varRegion, maskWidth, maskHeight, param.Gain, param.AbsThresholdDif, lightDark);
                            HOperatorSet.Union2(thresholdRegionTrans, varRegion, out thresholdRegionTran);
                            thresholdRegionTrans.Dispose();
                            thresholdRegionTrans = thresholdRegionTran;
                            if (varRegion != null)
                                varRegion.Dispose();
                            if (selectObj != null)
                                selectObj.Dispose();
                            if (reduceRegion != null)
                                reduceRegion.Dispose();
                            //if (IntersectionRegion != null)
                            //    IntersectionRegion.Dispose();
                            //if (RectRegion != null) RectRegion.Dispose();
                            //if (diffRegion_T1 != null) diffRegion_T1.Dispose();
                            //if (paintImage_T1 != null) paintImage_T1.Dispose();
                            row.Dispose(); col.Dispose(); phi.Dispose(); length1.Dispose(); length2.Dispose();
                            maskWidth.Dispose(); maskHeight.Dispose();
                        }

                        for (int i = 0; i < AffineConnection_H_OpenRegionCount.I; i++)
                        {
                            HObject selectObj, reduceRegion, varRegion, thresholdRegionTran/*, RectRegion, IntersectionRegion,*//* diffRegion_T1, paintImage_T1*/;
                            HTuple row, col, phi, length1, length2;
                            HTuple maskWidth, maskHeight;

                            HOperatorSet.SelectObj(AffineConnectionRegion_H, out selectObj, i + 1);

                            double save = 0;
                            if (param.SafeValue > 0)
                            {
                                save = param.SafeValue / 2;
                            }
                            HOperatorSet.SmallestRectangle2(selectObj, out row, out col, out phi, out length1, out length2);
                            //HOperatorSet.GenRectangle2(out RectRegion, row, col, phi, (length1 - save) <= 0 ? new HTuple(1) : (length1 - save), length2);
                            //HOperatorSet.Intersection(RectRegion, selectObj, out IntersectionRegion);
                            if (phi >= new HTuple(45).TupleRad() || phi <= new HTuple(-45).TupleRad())
                            {
                                maskWidth = len;
                                maskHeight = markWidthHeight;
                            }
                            else
                            {
                                maskWidth = markWidthHeight;
                                maskHeight = len;
                            }

                            HOperatorSet.ReduceDomain(paintImage_T1, selectObj, out reduceRegion);
                            HOperatorSet.VarThreshold(reduceRegion, out varRegion, maskWidth, maskHeight, param.Gain, param.AbsThresholdDif, lightDark);
                            //HOperatorSet.ConcatObj(thresholdRegionTrans, varRegion, out thresholdRegionTran);
                            HOperatorSet.Union2(thresholdRegionTrans, varRegion, out thresholdRegionTran);
                            thresholdRegionTrans.Dispose();
                            thresholdRegionTrans = thresholdRegionTran;
                            if (varRegion != null)
                                varRegion.Dispose();
                            if (selectObj != null)
                                selectObj.Dispose();
                            if (reduceRegion != null)
                                reduceRegion.Dispose();
                            //if (IntersectionRegion != null)
                            //    IntersectionRegion.Dispose();
                            //if (RectRegion != null) RectRegion.Dispose();

                            row.Dispose(); col.Dispose(); phi.Dispose(); length1.Dispose(); length2.Dispose();
                            maskWidth.Dispose(); maskHeight.Dispose();
                        }

                        for (int i = 0; i < AffineConnectionDiffRegionCount.I; i++)
                        {
                            HObject selectObj, reduceRegion, varRegion, thresholdRegionTran, RegionIntersectionTmp/*, diffRegion_T1, paintImage_T1*/;
                            HTuple row, col, phi, length1, length2;
                            HTuple maskWidth, maskHeight;

                            HOperatorSet.SelectObj(AffineConnectionDiffRegion, out selectObj, i + 1);
                            HOperatorSet.Intersection(selectObj, OpeningRegion_Tmp, out RegionIntersectionTmp);

                            HOperatorSet.TestEqualRegion(RegionIntersectionTmp, emptyRegion, out isEqual);
                            if (isEqual.Length > 0 && isEqual == 1)
                            {
                                if (selectObj != null) selectObj.Dispose();
                                if (RegionIntersectionTmp != null) RegionIntersectionTmp.Dispose();
                                continue;
                            }

                            HOperatorSet.SmallestRectangle2(selectObj, out row, out col, out phi, out length1, out length2);
                            if (phi >= new HTuple(45).TupleRad() || phi <= new HTuple(-45).TupleRad())
                            {
                                maskWidth = len;
                                maskHeight = markWidthHeight / 3 > 3 ? markWidthHeight / 3 : 3;
                            }
                            else
                            {
                                maskWidth = markWidthHeight / 3 > 3 ? markWidthHeight / 3 : 3;
                                maskHeight = len;
                            }

                            HOperatorSet.ReduceDomain(paintImage_T1, selectObj, out reduceRegion);
                            HOperatorSet.VarThreshold(reduceRegion, out varRegion, maskWidth, maskHeight, param.Gain, param.AbsThresholdDif, lightDark);
                            //HOperatorSet.ConcatObj(thresholdRegionTrans, varRegion, out thresholdRegionTran);
                            HOperatorSet.Union2(thresholdRegionTrans, varRegion, out thresholdRegionTran);
                            thresholdRegionTrans.Dispose();
                            thresholdRegionTrans = thresholdRegionTran;
                            if (varRegion != null)
                                varRegion.Dispose();
                            if (selectObj != null)
                                selectObj.Dispose();
                            if (reduceRegion != null)
                                reduceRegion.Dispose();
                            if (RegionIntersectionTmp != null) RegionIntersectionTmp.Dispose();

                            row.Dispose(); col.Dispose(); phi.Dispose(); length1.Dispose(); length2.Dispose();
                            maskWidth.Dispose(); maskHeight.Dispose();
                        }
                        if (diffRegion_T1 != null) diffRegion_T1.Dispose();
                        if( !isPreImg)
                        {
                            if (paintImage_T1 != null) paintImage_T1.Dispose();
                        }
                        

                        #endregion

                        if (AffineConnectionOpenRegion != null) AffineConnectionOpenRegion.Dispose(); if (AffineConnectionDiffRegion != null) AffineConnectionDiffRegion.Dispose();
                        if (AffineConnectionRegion_H != null) AffineConnectionRegion_H.Dispose(); if (AffineOpeningRegion_All != null) AffineOpeningRegion_All.Dispose();


                        HObject inspectResultRegionTran, inspectResultRegionConnectionTran, inspectResultRegion;

                        HTuple resultRegionTranCount;
                        HOperatorSet.GenEmptyRegion(out inspectResultRegion);
                        HOperatorSet.Union1(thresholdRegionTrans, out inspectResultRegionTran);
                        if (param.SafeValue > 0)
                        {
                            thresholdRegionTrans.Dispose();
                            HOperatorSet.ClosingCircle(inspectResultRegionTran, out thresholdRegionTrans, param.SafeValue / 2);
                            inspectResultRegionTran.Dispose();
                            inspectResultRegionTran = thresholdRegionTrans.Clone();
                        }
                        if (runMode == RunMode.单颗模式)
                        {
                            isEqual.Dispose();
                            HOperatorSet.TestEqualRegion(inspectResultRegionTran, emptyRegion, out isEqual);
                            if (isEqual.Length > 0 && isEqual != 1)
                            {
                                defectInfo.AddNodeDefect(item.Name + "_初步提取_" + param.ImgType.ToString() + "组:" + groupParamCnt, inspectResultRegionTran.Clone());
                            }
                        }
                        #region 过滤
                        inspectResultRegion = inspectResultRegionTran.Clone();//取消过滤
                        //HObject RegionDiff_1, RegionDiff_2, RegionDiff_3, RegionDiffTran, RegionTranTmp;

                        //HOperatorSet.ErosionCircle(inspectResultRegionTran, out RegionDiffTran, 1.5);
                        //HOperatorSet.Difference(inspectResultRegionTran, RegionDiffTran, out RegionDiff_1);

                        //if (RegionDiffTran != null) RegionDiffTran.Dispose();
                        //HOperatorSet.ErosionCircle(RegionDiff_1, out RegionDiffTran, 1);
                        //HOperatorSet.DilationCircle(RegionDiffTran, out RegionTranTmp, 1.5);
                        //if (RegionDiffTran != null) RegionDiffTran.Dispose();
                        //HOperatorSet.Difference(RegionDiff_1, RegionTranTmp, out RegionDiffTran);
                        //if (RegionTranTmp != null) RegionTranTmp.Dispose();
                        //HOperatorSet.Difference(RegionDiff_1, RegionDiffTran, out RegionTranTmp);

                        //HOperatorSet.ErosionCircle(RegionTranTmp, out RegionDiff_2, 1);
                        //HOperatorSet.Difference(RegionTranTmp, RegionDiff_2, out RegionDiff_3);
                        //if (RegionTranTmp != null) RegionTranTmp.Dispose();
                        //HOperatorSet.Connection(inspectResultRegionTran, out RegionTranTmp);
                        //HOperatorSet.CountObj(RegionTranTmp, out resultRegionTranCount);
                        //for (int i = 0; i < resultRegionTranCount.I; i++)
                        //{
                        //    HObject selectObj;
                        //    HOperatorSet.SelectObj(RegionTranTmp, out selectObj, i + 1);
                        //    if (RegionDiffTran != null) RegionDiffTran.Dispose();
                        //    if (isEqual != null) isEqual.Dispose();
                        //    HOperatorSet.Difference(selectObj, RegionDiff_1, out RegionDiffTran);
                        //    HOperatorSet.TestEqualRegion(RegionDiffTran, emptyRegion, out isEqual);
                        //    if (isEqual.Length <= 0 || isEqual == 1)
                        //        continue;
                        //    if (RegionDiffTran != null) RegionDiffTran.Dispose();
                        //    if (isEqual != null) isEqual.Dispose();
                        //    HOperatorSet.Difference(selectObj, RegionDiff_2, out RegionDiffTran);
                        //    HOperatorSet.TestEqualRegion(RegionDiffTran, emptyRegion, out isEqual);
                        //    if (isEqual.Length <= 0 || isEqual == 1)
                        //        continue;
                        //    if (RegionDiffTran != null) RegionDiffTran.Dispose();
                        //    if (isEqual != null) isEqual.Dispose();
                        //    HOperatorSet.Difference(selectObj, RegionDiff_3, out RegionDiffTran);
                        //    HOperatorSet.TestEqualRegion(RegionDiffTran, emptyRegion, out isEqual);
                        //    if (isEqual.Length <= 0 || isEqual == 1)
                        //        continue;
                        //    if (RegionDiffTran != null) RegionDiffTran.Dispose();
                        //    HOperatorSet.Union2(inspectResultRegion, selectObj, out RegionDiffTran);
                        //    if (RegionDiffTran != null)
                        //    {
                        //        if (inspectResultRegion != null) inspectResultRegion.Dispose();
                        //        inspectResultRegion = RegionDiffTran.Clone();
                        //    }
                        //    if (selectObj != null) selectObj.Dispose();
                        //}
                        //if (RegionDiff_1 != null) RegionDiff_1.Dispose(); if (RegionDiff_2 != null) RegionDiff_2.Dispose();
                        //if (RegionDiff_3 != null) RegionDiff_3.Dispose(); if (RegionDiffTran != null) RegionDiffTran.Dispose(); if (RegionTranTmp != null) RegionTranTmp.Dispose();
                        #endregion

                        HOperatorSet.Connection(inspectResultRegion, out inspectResultRegionConnectionTran);
                        HOperatorSet.CountObj(inspectResultRegionConnectionTran, out resultRegionTranCount);
                        if (inspectResultRegion != null) inspectResultRegion.Dispose();
                        HOperatorSet.GenEmptyRegion(out inspectResultRegion);

                        for (int i = 0; i < resultRegionTranCount.I; i++)
                        {
                            HObject selectObj, reduceRegion, thresholdRegionTran;
                            HTuple meanGray, deviationGray, surroundMeanGray, surroundDeviationGray, meanGrayDiff;

                            HOperatorSet.SelectObj(inspectResultRegionConnectionTran, out selectObj, i + 1);
                            HOperatorSet.ReduceDomain(cropImage, selectObj, out reduceRegion);

                            HOperatorSet.Intensity(selectObj, cropImage, out meanGray, out deviationGray);

                            if (meanGray.D >= param.ThresholdMin && meanGray.D <= param.ThresholdMax)//NG
                            {
                                //HOperatorSet.ConcatObj(inspectResultRegion, selectObj, out thresholdRegionTran);
                                HOperatorSet.Union2(inspectResultRegion, selectObj, out thresholdRegionTran);
                                inspectResultRegion.Dispose();
                                inspectResultRegion = thresholdRegionTran;
                            }

                            if (selectObj != null) selectObj.Dispose();
                            if (reduceRegion != null) reduceRegion.Dispose();
                            //if (thresholdRegionTran != null) thresholdRegionTran.Dispose(); 
                        }


                        HObject resultUnionRegion;
                        HOperatorSet.Union1(inspectResultRegion, out resultUnionRegion);
                        if (runMode == RunMode.单颗模式)
                        {
                            isEqual.Dispose();
                            HOperatorSet.TestEqualRegion(resultUnionRegion, emptyRegion, out isEqual);
                            if (isEqual.Length > 0 && isEqual != 1)
                            {
                                defectInfo.AddNodeDefect(item.Name + "_结果提取_" + param.ImgType.ToString() + "组:" + groupParamCnt, resultUnionRegion.Clone());
                            }
                        }
                        HObject tranRegion;
                        HOperatorSet.Union2(itemThreshold, resultUnionRegion, out tranRegion);
                        itemThreshold.Dispose();
                        itemThreshold = tranRegion;

                        if (inspectResultRegionTran != null) inspectResultRegionTran.Dispose();
                        if (inspectResultRegionConnectionTran != null) inspectResultRegionConnectionTran.Dispose();
                        if (inspectResultRegion != null) inspectResultRegion.Dispose();
                        if (resultUnionRegion != null) resultUnionRegion.Dispose();
                        if (AffineopeningRegion != null) AffineopeningRegion.Dispose();
                        if (AffineConnectionOpenRegion != null) AffineConnectionOpenRegion.Dispose();
                        if (AffineConnectionDiffRegion != null) AffineConnectionDiffRegion.Dispose();
                        if (thresholdRegionTrans != null) thresholdRegionTrans.Dispose();
                        if (AffineopeningRegion_H != null) AffineopeningRegion_H.Dispose();
                        if (AffineConnectionRegion_H != null) AffineConnectionRegion_H.Dispose();
                        if (AffineOpeningDiffRegion != null) AffineOpeningDiffRegion.Dispose();
                        if (OpeningRegion_Tmp != null) OpeningRegion_Tmp.Dispose();
                        if (AffineOpeningRegion_All != null) AffineOpeningRegion_All.Dispose();
                        if (concatRegionTmp != null) concatRegionTmp.Dispose();
                        if (diffRegion_T1 != null) diffRegion_T1.Dispose();
                        if(!isPreImg)
                        {
                            if (paintImage_T1 != null) paintImage_T1.Dispose();
                        }
                        
                        #endregion
                        if (cropRegion != null) cropRegion.Dispose();
                        if (cropRectImg != null) cropRectImg.Dispose();
                        cropImage.Dispose();
                    }
                    #endregion

                    ho_ThresholdRegion.Dispose();
                    ho_ThresholdRegion = itemThreshold;


                    if (runMode == RunMode.单颗模式)
                    {
                        isEqual.Dispose();
                        HOperatorSet.TestEqualRegion(inspectRegion, emptyRegion, out isEqual);
                        if (isEqual.Length > 0 && isEqual != 1)
                        {
                            defectInfo.AddNodeDefect(item.Name + "_ThresRegion", ho_ThresholdRegion.Clone());
                        }
                    }

                    if (ThresholdParamsNum < thresholdParams.Count)
                    {
                        inspectRegion.Dispose();
                        HOperatorSet.GenEmptyObj(out inspectRegion);
                        HObject trans1;
                        HOperatorSet.Union2(ho_ThresholdRegion, inspectRegion, out trans1);
                        inspectRegion.Dispose();
                        inspectRegion = trans1;
                    }
                    firstThres = false;
                }
                else
                {
                    break;
                }
            }
            inspectRegion.Dispose();
            emptyRegion.Dispose();
            emptyObj.Dispose();
            isEqual.Dispose();

        }
        public void Thresholding(List<HObject> Imgs, HObject affineRegion, DefectInfo defectInfo, RunMode runMode, string regionName, out HObject ho_ThresholdRegion)
        {
            HOperatorSet.GenEmptyObj(out ho_ThresholdRegion);
            HTuple hvImageWidth = 512, hvImageHeight =512;
            if(Imgs.Count > 0)
            {
                HOperatorSet.GetImageSize(Imgs[0], out hvImageWidth, out hvImageHeight);
            }
            HObject inspectRegion;
            HOperatorSet.GenEmptyObj(out inspectRegion);

            HObject tran;
            HOperatorSet.Union2(inspectRegion, affineRegion, out tran);//affineRegion在这里不可以释放
            inspectRegion.Dispose();
            inspectRegion = tran;

            HObject emptyRegion, emptyObj;
            HOperatorSet.GenEmptyRegion(out emptyRegion);
            HOperatorSet.GenEmptyObj(out emptyObj);
            HTuple isEqual = new HTuple();

           
            //是否是第一次卡控
            bool firstThres = true;
            int ThresholdParamsNum = 0;
            foreach (VarThresholdParam item in thresholdParams)
            {
                ThresholdParamsNum++;
                HObject itemThreshold;
                HOperatorSet.GenEmptyObj(out itemThreshold);
                isEqual.Dispose();
                HOperatorSet.TestEqualRegion(inspectRegion, emptyRegion, out isEqual);
    
                int groupParamCnt = 0;
                if (isEqual != 1)
                {           
                    #region 不进行切割直接阈值
                    foreach (VarThresGroupParam param in item.thresGroupParams)
                    {
                        HObject cropImage, cropRegion, cropRectImg;
                        HTuple cropRectRow1, cropRectCol1, cropRestRow2, cropRestCol2;
                        int rectExpandDist = 100;
                        uint clipWidthHeight = param.ClipWidthHeight >= 1 ? param.ClipWidthHeight : 1;
                        uint markWidthHeight = (param.MarkWidthHeight >= 1 && param.MarkWidthHeight < hvImageWidth.I) ? param.MarkWidthHeight :(uint)Math.Min(hvImageWidth.I,hvImageHeight);
                        #region 单组卡控
                        groupParamCnt++;
                        if (!firstThres)
                        {
                            HOperatorSet.ReduceDomain(Imgs[(int)param.ImgType], affineRegion, out cropImage);
                        }
                        else
                        {
                            HOperatorSet.ReduceDomain(Imgs[(int)param.ImgType], affineRegion, out cropImage);
                        }
                        HOperatorSet.SmallestRectangle1(affineRegion, out cropRectRow1, out cropRectCol1, out cropRestRow2, out cropRestCol2);
                        HOperatorSet.GenRectangle1(out cropRegion, cropRectRow1 - rectExpandDist, cropRectCol1 - rectExpandDist, cropRestRow2 + rectExpandDist, cropRestCol2 + rectExpandDist);
                        HOperatorSet.ReduceDomain(Imgs[(int)param.ImgType], cropRegion, out cropRectImg);
                        cropRectRow1.Dispose(); cropRectCol1.Dispose(); cropRestRow2.Dispose(); cropRestCol2.Dispose();

                        HTuple globalMeanGray = new HTuple(), globalDeviation = new HTuple();
                        
                        HOperatorSet.Intensity(affineRegion, cropImage, out globalMeanGray, out globalDeviation);
                        HObject AffineopeningRegion, AffineConnectionOpenRegion, AffineConnectionDiffRegion, thresholdRegionTrans;
                        HObject AffineopeningRegion_H, AffineConnectionRegion_H, AffineOpeningDiffRegion, OpeningRegion_Tmp;

                        HObject AffineOpeningRegion_All;

                        HOperatorSet.OpeningRectangle1(affineRegion, out AffineopeningRegion, 1, clipWidthHeight);
                        HOperatorSet.OpeningRectangle1(affineRegion, out AffineopeningRegion_H, clipWidthHeight, 1);

                        HOperatorSet.Union2(AffineopeningRegion, AffineopeningRegion_H, out OpeningRegion_Tmp);
                        HOperatorSet.Difference(affineRegion, OpeningRegion_Tmp, out AffineOpeningDiffRegion);
                        OpeningRegion_Tmp.Dispose();
                        HOperatorSet.OpeningCircle(AffineOpeningDiffRegion, out OpeningRegion_Tmp, 1);
                        //AffineOpeningDiffRegion.Dispose();
                        //AffineOpeningDiffRegion = OpeningRegion_Tmp;


    
                        HOperatorSet.Connection(AffineopeningRegion, out AffineConnectionOpenRegion);
                        HOperatorSet.Connection(AffineopeningRegion_H, out AffineConnectionRegion_H);
                        HOperatorSet.Connection(AffineOpeningDiffRegion, out AffineConnectionDiffRegion);

                        HOperatorSet.GenEmptyObj(out AffineOpeningRegion_All);
                        HObject concatRegionTmp;
                        HOperatorSet.ConcatObj(AffineOpeningRegion_All, AffineConnectionOpenRegion, out concatRegionTmp);
                        AffineOpeningRegion_All.Dispose();
                        AffineOpeningRegion_All = concatRegionTmp.Clone();
                        concatRegionTmp.Dispose();
                        HOperatorSet.ConcatObj(AffineOpeningRegion_All, AffineConnectionRegion_H, out concatRegionTmp);
                        AffineOpeningRegion_All.Dispose();
                        AffineOpeningRegion_All = concatRegionTmp.Clone();
                        concatRegionTmp.Dispose();
                        HOperatorSet.ConcatObj(AffineOpeningRegion_All, AffineConnectionDiffRegion, out concatRegionTmp);
                        AffineOpeningRegion_All.Dispose();
                        AffineOpeningRegion_All = concatRegionTmp.Clone();
                        concatRegionTmp.Dispose();

                        if (AffineopeningRegion != null) AffineopeningRegion.Dispose(); if(AffineopeningRegion_H != null) AffineopeningRegion_H.Dispose();
                        if (AffineOpeningDiffRegion != null) AffineOpeningDiffRegion.Dispose();

                        HTuple AffineConnectionOpenRegionCount, AffineConnectionDiffRegionCount, AffineConnection_H_OpenRegionCount, AffineConnectionOpeningRegionCount;
                        HOperatorSet.CountObj(AffineConnectionOpenRegion, out AffineConnectionOpenRegionCount);
                        HOperatorSet.CountObj(AffineConnectionRegion_H, out AffineConnection_H_OpenRegionCount);
                        HOperatorSet.CountObj(AffineConnectionDiffRegion, out AffineConnectionDiffRegionCount);

                        HOperatorSet.CountObj(AffineOpeningRegion_All, out AffineConnectionOpeningRegionCount);

                        HOperatorSet.GenEmptyRegion(out thresholdRegionTrans);
                        HTuple lightDark;
                        if (param.Polarity == PolarityType.亮)
                        {
                            lightDark = "light";
                        }
                        else
                        {
                            lightDark = "dark";
                        }
                        int len = 1;
                        #region 独立区域的阈值
                        HObject diffRegion_T1, paintImage_T1;
                        HOperatorSet.Difference(cropRegion, affineRegion, out diffRegion_T1);
                        if (param.Polarity == PolarityType.亮)
                        {
                            HOperatorSet.PaintRegion(diffRegion_T1, cropRectImg, out paintImage_T1, 255, "fill");
                        }
                        else
                        {
                            HOperatorSet.PaintRegion(diffRegion_T1, cropRectImg, out paintImage_T1, 0, "fill");
                        }
                        for (int i = 0; i < AffineConnectionOpenRegionCount.I; i++)
                        {
                            HObject selectObj, reduceRegion, varRegion, thresholdRegionTran /*,RectRegion, IntersectionRegion,*//* diffRegion_T1, paintImage_T1*/;
                            HTuple row, col, phi, length1, length2;
                            HTuple maskWidth, maskHeight;
                            HOperatorSet.SelectObj(AffineConnectionOpenRegion, out selectObj, i + 1);

                            double save = 0;
                            if(param.SafeValue > 0)
                            {
                                save = param.SafeValue / 2;
                            }
                            HOperatorSet.SmallestRectangle2(selectObj, out row, out col, out phi, out length1, out length2);       
                            //HOperatorSet.GenRectangle2(out RectRegion, row, col, phi, (length1 - save) <= 0 ? new HTuple(1): (length1 - save), length2);
                            //HOperatorSet.Intersection(RectRegion, selectObj, out IntersectionRegion);
                            if (phi >= new HTuple(45).TupleRad() || phi <= new HTuple(-45).TupleRad())
                            {
                                maskWidth = len;
                                maskHeight = markWidthHeight;
                            }
                            else
                            {
                                maskWidth = markWidthHeight;
                                maskHeight = len;
                            }
        
                            HOperatorSet.ReduceDomain(paintImage_T1, selectObj, out reduceRegion);
                            HOperatorSet.VarThreshold(reduceRegion, out varRegion, maskWidth, maskHeight, param.Gain, param.AbsThresholdDif, lightDark);        
                            HOperatorSet.Union2(thresholdRegionTrans, varRegion, out thresholdRegionTran);
                            thresholdRegionTrans.Dispose();
                            thresholdRegionTrans = thresholdRegionTran;
                            if (varRegion != null)
                                varRegion.Dispose();
                            if (selectObj != null)
                                selectObj.Dispose();
                            if (reduceRegion != null)
                                reduceRegion.Dispose();
                            //if (IntersectionRegion != null)
                            //    IntersectionRegion.Dispose();
                            //if (RectRegion != null) RectRegion.Dispose();
                            //if (diffRegion_T1 != null) diffRegion_T1.Dispose();
                            //if (paintImage_T1 != null) paintImage_T1.Dispose();
                            row.Dispose(); col.Dispose(); phi.Dispose(); length1.Dispose(); length2.Dispose();
                            maskWidth.Dispose(); maskHeight.Dispose();
                        }

                        //if (diffRegion_T1 != null) diffRegion_T1.Dispose();
                        //if (paintImage_T1 != null) paintImage_T1.Dispose();
                        //HOperatorSet.Difference(cropRegion, AffineConnectionRegion_H, out diffRegion_T1);
                        //if (param.Polarity == PolarityType.亮)
                        //{
                        //    HOperatorSet.PaintRegion(diffRegion_T1, cropRectImg, out paintImage_T1, 255, "fill");
                        //}
                        //else
                        //{
                        //    HOperatorSet.PaintRegion(diffRegion_T1, cropRectImg, out paintImage_T1, 0, "fill");
                        //}
                        for (int i = 0; i < AffineConnection_H_OpenRegionCount.I; i++)
                        {
                            HObject selectObj, reduceRegion, varRegion, thresholdRegionTran/*, RectRegion, IntersectionRegion,*//* diffRegion_T1, paintImage_T1*/;
                            HTuple row, col, phi, length1, length2;
                            HTuple maskWidth, maskHeight;

                            HOperatorSet.SelectObj(AffineConnectionRegion_H, out selectObj, i + 1);
      
                            double save = 0;
                            if (param.SafeValue > 0)
                            {
                                save = param.SafeValue / 2;
                            }
                            HOperatorSet.SmallestRectangle2(selectObj, out row, out col, out phi, out length1, out length2);
                            //HOperatorSet.GenRectangle2(out RectRegion, row, col, phi, (length1 - save) <= 0 ? new HTuple(1) : (length1 - save), length2);
                            //HOperatorSet.Intersection(RectRegion, selectObj, out IntersectionRegion);
                            if (phi >= new HTuple(45).TupleRad() || phi <= new HTuple(-45).TupleRad())
                            {
                                maskWidth = len;
                                maskHeight = markWidthHeight;
                            }
                            else
                            {
                                maskWidth = markWidthHeight;
                                maskHeight = len;
                            }
    
                            HOperatorSet.ReduceDomain(paintImage_T1, selectObj, out reduceRegion);
                            HOperatorSet.VarThreshold(reduceRegion, out varRegion, maskWidth, maskHeight, param.Gain, param.AbsThresholdDif, lightDark);
                            //HOperatorSet.ConcatObj(thresholdRegionTrans, varRegion, out thresholdRegionTran);
                            HOperatorSet.Union2(thresholdRegionTrans, varRegion, out thresholdRegionTran);
                            thresholdRegionTrans.Dispose();
                            thresholdRegionTrans = thresholdRegionTran;
                            if (varRegion != null)
                                varRegion.Dispose();
                            if (selectObj != null)
                                selectObj.Dispose();
                            if (reduceRegion != null)
                                reduceRegion.Dispose();
                            //if (IntersectionRegion != null)
                            //    IntersectionRegion.Dispose();
                            //if (RectRegion != null) RectRegion.Dispose();
 
                            row.Dispose(); col.Dispose(); phi.Dispose(); length1.Dispose(); length2.Dispose();
                            maskWidth.Dispose(); maskHeight.Dispose();
                        }

                        //if (diffRegion_T1 != null) diffRegion_T1.Dispose();
                        //if (paintImage_T1 != null) paintImage_T1.Dispose();
                        //HOperatorSet.Difference(cropRegion, AffineConnectionDiffRegion, out diffRegion_T1);
                        //if (param.Polarity == PolarityType.亮)
                        //{
                        //    HOperatorSet.PaintRegion(diffRegion_T1, cropRectImg, out paintImage_T1, 255, "fill");
                        //}
                        //else
                        //{
                        //    HOperatorSet.PaintRegion(diffRegion_T1, cropRectImg, out paintImage_T1, 0, "fill");
                        //}
                        for (int i = 0; i < AffineConnectionDiffRegionCount.I; i++)
                        {
                            HObject selectObj, reduceRegion, varRegion, thresholdRegionTran, RegionIntersectionTmp/*, diffRegion_T1, paintImage_T1*/;
                            HTuple row, col, phi, length1, length2;
                            HTuple maskWidth, maskHeight;

                            HOperatorSet.SelectObj(AffineConnectionDiffRegion, out selectObj, i + 1);
                            HOperatorSet.Intersection(selectObj, OpeningRegion_Tmp, out RegionIntersectionTmp);

                            HOperatorSet.TestEqualRegion(RegionIntersectionTmp, emptyRegion, out isEqual);
                            if (isEqual.Length > 0 && isEqual == 1)
                            {
                                if (selectObj != null) selectObj.Dispose();
                                if (RegionIntersectionTmp != null) RegionIntersectionTmp.Dispose();
                                continue;
                            }

                            HOperatorSet.SmallestRectangle2(selectObj, out row, out col, out phi, out length1, out length2);
                            if (phi >= new HTuple(45).TupleRad() || phi <= new HTuple(-45).TupleRad())
                            {
                                maskWidth = len ;
                                maskHeight = markWidthHeight / 3 > 3 ? markWidthHeight / 3 : 3;
                            }
                            else
                            {
                                maskWidth = markWidthHeight / 3 > 3 ? markWidthHeight / 3: 3;
                                maskHeight = len ;
                            }
    
                            HOperatorSet.ReduceDomain(paintImage_T1, selectObj, out reduceRegion);
                            HOperatorSet.VarThreshold(reduceRegion, out varRegion, maskWidth, maskHeight, param.Gain, param.AbsThresholdDif, lightDark);
                            //HOperatorSet.ConcatObj(thresholdRegionTrans, varRegion, out thresholdRegionTran);
                            HOperatorSet.Union2(thresholdRegionTrans, varRegion, out thresholdRegionTran);
                            thresholdRegionTrans.Dispose();
                            thresholdRegionTrans = thresholdRegionTran;
                            if (varRegion != null)
                                varRegion.Dispose();
                            if (selectObj != null)
                                selectObj.Dispose();
                            if (reduceRegion != null)
                                reduceRegion.Dispose();
                            if (RegionIntersectionTmp != null) RegionIntersectionTmp.Dispose();
   
                            row.Dispose(); col.Dispose(); phi.Dispose(); length1.Dispose(); length2.Dispose();
                            maskWidth.Dispose(); maskHeight.Dispose();
                        }
                        if (diffRegion_T1 != null) diffRegion_T1.Dispose();
                        if (paintImage_T1 != null) paintImage_T1.Dispose();

                        #endregion
                        #region all
                        //for (int i = 0; i < AffineConnectionOpeningRegionCount.I; i++)
                        //{
                        //    HObject selectObj, reduceRegion, varRegion, thresholdRegionTran;
                        //    HTuple row, col, phi, length1, length2;
                        //    HTuple maskWidth, maskHeight;

                        //    HOperatorSet.SelectObj(AffineOpeningRegion_All, out selectObj, i + 1);

                        //    HOperatorSet.SmallestRectangle2(selectObj, out row, out col, out phi, out length1, out length2);
                        //    if (phi >= new HTuple(45).TupleRad() || phi <= new HTuple(-45).TupleRad())
                        //    {
                        //        maskWidth = len;
                        //        maskHeight = param.MarkWidthHeight;
                        //    }
                        //    else
                        //    {
                        //        maskWidth = param.MarkWidthHeight;
                        //        maskHeight = len;
                        //    }
                        //    HOperatorSet.ReduceDomain(cropImage, selectObj, out reduceRegion);
                        //    HOperatorSet.VarThreshold(reduceRegion, out varRegion, maskWidth, maskHeight, param.Gain, param.AbsThresholdDif, lightDark);
                        //    //HOperatorSet.ConcatObj(thresholdRegionTrans, varRegion, out thresholdRegionTran);
                        //    HOperatorSet.Union2(thresholdRegionTrans, varRegion, out thresholdRegionTran);
                        //    thresholdRegionTrans.Dispose();
                        //    thresholdRegionTrans = thresholdRegionTran;
                        //    if (varRegion != null)
                        //        varRegion.Dispose();
                        //    if (selectObj != null)
                        //        selectObj.Dispose();
                        //    if (reduceRegion != null)
                        //        reduceRegion.Dispose();
                        //    row.Dispose(); col.Dispose(); phi.Dispose(); length1.Dispose(); length2.Dispose();
                        //    maskWidth.Dispose(); maskHeight.Dispose();
                        //}
                        #endregion
                        if (AffineConnectionOpenRegion != null) AffineConnectionOpenRegion.Dispose(); if (AffineConnectionDiffRegion != null) AffineConnectionDiffRegion.Dispose();
                        if (AffineConnectionRegion_H != null) AffineConnectionRegion_H.Dispose(); if (AffineOpeningRegion_All != null) AffineOpeningRegion_All.Dispose();


                        HObject inspectResultRegionTran, inspectResultRegionConnectionTran, inspectResultRegion;
                      
                        HTuple resultRegionTranCount;
                        HOperatorSet.GenEmptyRegion(out inspectResultRegion);
                        HOperatorSet.Union1(thresholdRegionTrans, out inspectResultRegionTran);
                        if(param.SafeValue > 0)
                        {
                            thresholdRegionTrans.Dispose();
                            HOperatorSet.ClosingCircle(inspectResultRegionTran, out thresholdRegionTrans, param.SafeValue / 2);
                            inspectResultRegionTran.Dispose();
                            inspectResultRegionTran = thresholdRegionTrans.Clone();
                        }
                        if (runMode == RunMode.单颗模式)
                        {
                            isEqual.Dispose();
                            HOperatorSet.TestEqualRegion(inspectResultRegionTran, emptyRegion, out isEqual);
                            if (isEqual.Length > 0 && isEqual != 1)
                            {
                                defectInfo.AddNodeDefect(item.Name + "_初步提取_" + param.ImgType.ToString() + "组:" + groupParamCnt, inspectResultRegionTran.Clone());
                            }
                        }
                        #region 过滤
                        inspectResultRegion = inspectResultRegionTran.Clone();//取消过滤
                        //HObject RegionDiff_1, RegionDiff_2, RegionDiff_3, RegionDiffTran, RegionTranTmp;

                        //HOperatorSet.ErosionCircle(inspectResultRegionTran, out RegionDiffTran, 1.5);
                        //HOperatorSet.Difference(inspectResultRegionTran, RegionDiffTran, out RegionDiff_1);

                        //if (RegionDiffTran != null) RegionDiffTran.Dispose();
                        //HOperatorSet.ErosionCircle(RegionDiff_1, out RegionDiffTran, 1);
                        //HOperatorSet.DilationCircle(RegionDiffTran, out RegionTranTmp, 1.5);
                        //if (RegionDiffTran != null) RegionDiffTran.Dispose();
                        //HOperatorSet.Difference(RegionDiff_1, RegionTranTmp, out RegionDiffTran);
                        //if (RegionTranTmp != null) RegionTranTmp.Dispose();
                        //HOperatorSet.Difference(RegionDiff_1, RegionDiffTran, out RegionTranTmp);

                        //HOperatorSet.ErosionCircle(RegionTranTmp, out RegionDiff_2, 1);
                        //HOperatorSet.Difference(RegionTranTmp, RegionDiff_2, out RegionDiff_3);
                        //if (RegionTranTmp != null) RegionTranTmp.Dispose();
                        //HOperatorSet.Connection(inspectResultRegionTran, out RegionTranTmp);
                        //HOperatorSet.CountObj(RegionTranTmp, out resultRegionTranCount);
                        //for (int i = 0; i < resultRegionTranCount.I; i++)
                        //{
                        //    HObject selectObj;
                        //    HOperatorSet.SelectObj(RegionTranTmp, out selectObj, i + 1);
                        //    if (RegionDiffTran != null) RegionDiffTran.Dispose();
                        //    if (isEqual != null) isEqual.Dispose();
                        //    HOperatorSet.Difference(selectObj, RegionDiff_1, out RegionDiffTran);
                        //    HOperatorSet.TestEqualRegion(RegionDiffTran, emptyRegion, out isEqual);
                        //    if (isEqual.Length <= 0 || isEqual == 1)
                        //        continue;
                        //    if (RegionDiffTran != null) RegionDiffTran.Dispose();
                        //    if (isEqual != null) isEqual.Dispose();
                        //    HOperatorSet.Difference(selectObj, RegionDiff_2, out RegionDiffTran);
                        //    HOperatorSet.TestEqualRegion(RegionDiffTran, emptyRegion, out isEqual);
                        //    if (isEqual.Length <= 0 || isEqual == 1)
                        //        continue;
                        //    if (RegionDiffTran != null) RegionDiffTran.Dispose();
                        //    if (isEqual != null) isEqual.Dispose();
                        //    HOperatorSet.Difference(selectObj, RegionDiff_3, out RegionDiffTran);
                        //    HOperatorSet.TestEqualRegion(RegionDiffTran, emptyRegion, out isEqual);
                        //    if (isEqual.Length <= 0 || isEqual == 1)
                        //        continue;
                        //    if (RegionDiffTran != null) RegionDiffTran.Dispose();
                        //    HOperatorSet.Union2(inspectResultRegion, selectObj, out RegionDiffTran);
                        //    if (RegionDiffTran != null)
                        //    {
                        //        if (inspectResultRegion != null) inspectResultRegion.Dispose();
                        //        inspectResultRegion = RegionDiffTran.Clone();
                        //    }
                        //    if (selectObj != null) selectObj.Dispose();
                        //}
                        //if (RegionDiff_1 != null) RegionDiff_1.Dispose(); if (RegionDiff_2 != null) RegionDiff_2.Dispose();
                        //if (RegionDiff_3 != null) RegionDiff_3.Dispose(); if (RegionDiffTran != null) RegionDiffTran.Dispose(); if (RegionTranTmp != null) RegionTranTmp.Dispose();
                        #endregion

                        HOperatorSet.Connection(inspectResultRegion, out inspectResultRegionConnectionTran);
                        HOperatorSet.CountObj(inspectResultRegionConnectionTran, out resultRegionTranCount);
                        if (inspectResultRegion != null) inspectResultRegion.Dispose();
                        HOperatorSet.GenEmptyRegion(out inspectResultRegion);

                        for (int i = 0; i< resultRegionTranCount.I; i++)
                        {
                            HObject selectObj, reduceRegion, thresholdRegionTran;
                            HTuple meanGray, deviationGray,surroundMeanGray, surroundDeviationGray, meanGrayDiff;

                            HOperatorSet.SelectObj(inspectResultRegionConnectionTran, out selectObj, i + 1);
                            HOperatorSet.ReduceDomain(cropImage, selectObj, out reduceRegion);

                            HOperatorSet.Intensity(selectObj, cropImage, out meanGray, out deviationGray);
     
                            if(meanGray.D >= param.ThresholdMin && meanGray.D <= param.ThresholdMax)//NG
                            {                
                                //HOperatorSet.ConcatObj(inspectResultRegion, selectObj, out thresholdRegionTran);
                                HOperatorSet.Union2(inspectResultRegion, selectObj, out thresholdRegionTran);
                                inspectResultRegion.Dispose();
                                inspectResultRegion = thresholdRegionTran;                                
                            }
                            
                            if (selectObj != null) selectObj.Dispose();
                            if (reduceRegion != null) reduceRegion.Dispose();
                            //if (thresholdRegionTran != null) thresholdRegionTran.Dispose(); 
                        }


                        HObject resultUnionRegion;
                        HOperatorSet.Union1(inspectResultRegion, out resultUnionRegion);
                        if (runMode == RunMode.单颗模式)
                        {
                            isEqual.Dispose();
                            HOperatorSet.TestEqualRegion(resultUnionRegion, emptyRegion, out isEqual);
                            if (isEqual.Length > 0 && isEqual != 1)
                            {
                                defectInfo.AddNodeDefect(item.Name + "_结果提取_" + param.ImgType.ToString() + "组:" + groupParamCnt, resultUnionRegion.Clone());
                            }
                        }
                        HObject tranRegion;
                        HOperatorSet.Union2(itemThreshold, resultUnionRegion, out tranRegion);
                        itemThreshold.Dispose();
                        itemThreshold = tranRegion;
             
                        if (inspectResultRegionTran != null) inspectResultRegionTran.Dispose();
                        if (inspectResultRegionConnectionTran != null) inspectResultRegionConnectionTran.Dispose();
                        if (inspectResultRegion != null) inspectResultRegion.Dispose();
                        if (resultUnionRegion != null) resultUnionRegion.Dispose();
                        if (AffineopeningRegion != null) AffineopeningRegion.Dispose();
                        if (AffineConnectionOpenRegion != null) AffineConnectionOpenRegion.Dispose();
                        if (AffineConnectionDiffRegion != null) AffineConnectionDiffRegion.Dispose();
                        if (thresholdRegionTrans != null) thresholdRegionTrans.Dispose();
                        if (AffineopeningRegion_H != null) AffineopeningRegion_H.Dispose();
                        if (AffineConnectionRegion_H != null) AffineConnectionRegion_H.Dispose();
                        if (AffineOpeningDiffRegion != null) AffineOpeningDiffRegion.Dispose();
                        if (OpeningRegion_Tmp != null) OpeningRegion_Tmp.Dispose();
                        if (AffineOpeningRegion_All != null) AffineOpeningRegion_All.Dispose();
                        if (concatRegionTmp != null) concatRegionTmp.Dispose();
                        if (diffRegion_T1 != null) diffRegion_T1.Dispose();
                        if (paintImage_T1 != null) paintImage_T1.Dispose();
                        #endregion
                        if (cropRegion != null) cropRegion.Dispose();
                        if (cropRectImg != null) cropRectImg.Dispose();
                        cropImage.Dispose();
                    }
                    #endregion
                    
                    ho_ThresholdRegion.Dispose();
                    ho_ThresholdRegion = itemThreshold;


                    if (runMode == RunMode.单颗模式)
                    {
                        isEqual.Dispose();
                        HOperatorSet.TestEqualRegion(inspectRegion, emptyRegion, out isEqual);
                        if (isEqual.Length > 0 && isEqual != 1)
                        {
                            defectInfo.AddNodeDefect(item.Name + "_ThresRegion", ho_ThresholdRegion.Clone());
                        }
                    }

                    if (ThresholdParamsNum < thresholdParams.Count)
                    {
                        inspectRegion.Dispose();
                        HOperatorSet.GenEmptyObj(out inspectRegion);
                        HObject trans1;
                        HOperatorSet.Union2(ho_ThresholdRegion, inspectRegion, out trans1);
                        inspectRegion.Dispose();
                        inspectRegion = trans1;
                    }
                    firstThres = false;
                }
                else
                {
                    break;
                }
            }
            inspectRegion.Dispose();
            emptyRegion.Dispose();
            emptyObj.Dispose();
            isEqual.Dispose();

        }

        public void GlobalAverageGrayCal(List<HObject> Imgs, List<CryInspectMes> cryInspectMes, List<VarThresholdParam> param, RunMode runMode, string regionName)
        {
            HObject area = new HObject();

            HOperatorSet.GenEmptyObj(out area);
            foreach (CryInspectMes item in cryInspectMes)
            {
                HObject tran;
                HOperatorSet.Union2(area, item.AffineRegion, out tran);
                area.Dispose();
                area = tran;
            }
            HTuple hv_Mean = new HTuple(), hv_Deviation = new HTuple();
            foreach (VarThresholdParam item in param)
            {
                item.ResetGlobalAverageValue();
                foreach (VarThresGroupParam groups in item.thresGroupParams)
                {
                    hv_Mean.Dispose(); hv_Deviation.Dispose();
                    HOperatorSet.Intensity(area, Imgs[(int)groups.ImgType], out hv_Mean, out hv_Deviation);
                    groups.globalAverageGray = (int)hv_Mean.D;
                }
            }

            area.Dispose();
            hv_Mean.Dispose();
            hv_Deviation.Dispose();
        }

    }
    public enum EProcessImageType
    {
        Dark,
        Light,
    }
    public class CProcessImageData
    {
        public HObject m_Img = null;
        public ImageType m_ImageType = ImageType.黑白;
        public PolarityType m_ProcessImageType = PolarityType.暗;

        public void DisposeData()
        {
            try
            {
                if (m_Img != null)
                    m_Img.Dispose();
            }
            catch(Exception ex)
            {

            }
        }
    }

    public class VarThresholdParam
    {
        public VarThresholdParam()
        {

        }

        public VarThresholdParam(string name)
        {
            Name = name;
        }

        public string Name;

        public BindingList<VarThresGroupParam> thresGroupParams = new BindingList<VarThresGroupParam>();

        public bool UseClip { get; set; } = false;
        public int ClipWidth { get; set; } = 100;
        public int ClipHeight { get; set; } = 100;

        public bool Classic;
        public int ClassicSize;

        public bool UseGlobalAverageGray { get; set; }
        public void ResetGlobalAverageValue()
        {
            foreach (VarThresGroupParam item in thresGroupParams)
            {
                item.globalAverageGray = -1;
            }
        }
    }
    public class VarThresGroupParam
    {
        //public bool UseLimit { get; set; }
        //public int Min { get; set; } = 0;
        //public int Max { get; set; } = 255;
        //public bool UseGain { get; set; }
        //public double GainRatio { get; set; } = 0;
        //public int GainValue { get; set; } = 0;
        //public int AverageValue { get; set; } = 10;


        public uint ClipWidthHeight { get; set; } = 25;//对应断开宽高
        public uint MarkWidthHeight { get; set; } = 75;//对应分割宽高
        public double Gain { get; set; } = 0.7;
        public int SafeValue { get; set; } = 8;//对应安全值
        public int AbsThresholdDif { get; set; } = 20;//灰阶差
        public int ThresholdMin { get; set; } = 0;//缺陷灰阶最小值
        public int ThresholdMax { get; set; } = 255;//缺陷灰阶最大值
        public int ThresholdGlobalMeanDiff { get; set; } = 0;//平均灰阶差


        public int mPolarityType = 1;
        [XmlIgnore]
        public PolarityType Polarity
        {
            get { return (PolarityType)mPolarityType; }
            set { mPolarityType = (int)value; }
        }
        public int mImgType = 4;
        [XmlIgnore]
        public ImageType ImgType
        {
            get { return (ImageType)mImgType; }
            set { mImgType = (int)value; }
        }
        /// <summary>
        /// 全局的灰度均值
        /// </summary>
        [XmlIgnore]
        public int globalAverageGray = -1;
    }
    
}
