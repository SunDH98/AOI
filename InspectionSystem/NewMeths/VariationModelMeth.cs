using HalconDotNet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace InspectionSystem
{
    public enum VariationModeType
    {
        标准型,
        稳健型
    }
    public class VariationModelMeth
    {
       

        public VariationModelMeth(string InspectRegionPath,string name,int imageWidth,int imageHeight)
        {
            try
            {
                VaritionParamDir = InspectRegionPath + "\\VariationModelParam\\" + name;
                ModelName = name;
                if (InitParam())
                {
                    initStatus = InitStatus.初始化完成;
                }
                VaritionParam.comPareImgHeight = imageHeight;
                VaritionParam.comPareImgWidth = imageWidth;
            }
            catch
            {
                initStatus = InitStatus.检测项定位部分初始化异常;
            }

        }
        public VariationModelMeth(string InspectRegionPath,string name,bool flag,int imageWidth, int imageHeight)
        {
            try
            {
                VaritionParamDir = InspectRegionPath + "\\VariationModelParam\\" + name;
                ModelName = name;
                InitParam(flag);
                VaritionParam.comPareImgHeight = imageHeight;
                VaritionParam.comPareImgWidth = imageWidth;
            }
            catch(Exception ex)
            {
            }
        }
        public string ModelName = "";
        /// <summary>
        /// 匹配参数文件路径
        /// </summary>
        public string VaritionParamDir;

        /// <summary>
        /// 匹配参数文件名称
        /// </summary>
        public string paramFileName = "VaritionParam.xml";
        /// <summary>
        /// 主匹配参数
        /// </summary>
        public VaritionModelParam VaritionParam = new VaritionModelParam();

        /// <summary>
        /// 初始化状态
        /// </summary>
        [XmlIgnore]
        private InitStatus initStatus;

    

        public void DisposeData()
        {
            VaritionParam.Dispose();
        }
     

        public void OutlineVariationCompare(List<HObject> img, CryInspectMes cryInspectMes,string FollowMatchName, out List<HObject> resultRegions, out HObject inspectImage,out List< List<VaritionProcessResult> >ProcessResults)
        {
            ProcessResults = new List<List<VaritionProcessResult>>();
            resultRegions = new List<HObject>();
            inspectImage = new HObject();
            int imgIndex = (int)VaritionParam.comPareImgChannel;
            List<HObject> cryChannelImage = new List<HObject>();
            HObject oriImg = new HObject();
            try
            {
                for (int a = 1; a < cryChannelImage.Count; a++)
                {
                    cryChannelImage[a].Dispose();
                }
                cryChannelImage.Clear();

                CryMatchPoint cryMatchPoint = cryInspectMes.mCryInspectPoint.GetSelectMatchData(FollowMatchName);
                if (cryMatchPoint != null)
                {
                    oriImg.Dispose();
                    HOperatorSet.AffineTransImageSize(img[0], out oriImg, cryMatchPoint.Homat2D, "constant", VaritionParam.ComPareImgWidth, VaritionParam.ComPareImgHeight);

                    HTuple channel;
                    HOperatorSet.CountChannels(oriImg, out channel);
                    cryChannelImage.Add(oriImg);
                    if (channel == 3)
                    {
                        HObject red, green, blue, gray;
                        VisionInspectPlat.RgbToGray(oriImg, out red, out green, out blue, out gray);
                        cryChannelImage.Add(red);
                        cryChannelImage.Add(green);
                        cryChannelImage.Add(blue);
                        cryChannelImage.Add(gray);
                    }



                    foreach (VaritionItemParam item in VaritionParam.VaritionItemModels)
                    {
                        if (item.Use)
                        {
                            string mode = item.Mode.ToString();
                            HObject resultRegion;
                            List<VaritionProcessResult> ProcessResult;
                            if (VaritionParam.ReTrainModelWhenInspect)
                            {
                                inspectImage.Dispose();
                                VariationCompare(cryChannelImage[imgIndex], mode, cryInspectMes, VaritionParam,item, VaritionParam.TestMeanImage, VaritionParam.TestVarImage, RunMode.测试模式,out inspectImage, out resultRegion, out ProcessResult);
                            }
                            else
                            {
                                inspectImage.Dispose();
                                VariationCompare(cryChannelImage[imgIndex], mode, cryInspectMes, VaritionParam, item, VaritionParam.MeanImage, VaritionParam.VarImage, RunMode.测试模式,out inspectImage, out resultRegion, out ProcessResult);
                            }


                            ProcessResults.Add(ProcessResult);
                            resultRegions.Add(resultRegion);
                        }
                        else
                        {
                            ProcessResults.Add(new List<VaritionProcessResult>());
                            resultRegions.Add(new HObject());
                        }


                    }
                }
            }
            catch (Exception ex)
            {

            }
        
            for (int i = 1; i < cryChannelImage.Count; i++)
            {
                cryChannelImage[i].Dispose();
            }
            cryChannelImage.Clear();
        }
        public void StartVariationCompare(int itemIndex, ref InspectResult inspectResult, ref CommonDatas commonDatas, RunMode runMode)
        {
            string curInspect = commonDatas.CurrentInspectItemName;
            int imgIndex = (int)VaritionParam.comPareImgChannel;
            List<VaritionProcessResult> results = new List<VaritionProcessResult>();

            for (int i = 0; i < inspectResult.CryInspectMes.Count; i++)
            {
                try
                {
                    foreach (VaritionItemParam item in VaritionParam.VaritionItemModels)
                    {
                        if (item.Use)
                        {
                            string mode = item.Mode.ToString();

                            HObject resultRegion;
                            HObject inspectImage;
                            if (VaritionParam.ReTrainModelWhenInspect)
                            {
                                VariationCompare(inspectResult.CryInspectMes[i].CryImages[itemIndex].CryImages[imgIndex], mode, inspectResult.CryInspectMes[i], VaritionParam, item, VaritionParam.TestMeanImage, VaritionParam.TestVarImage, runMode,out inspectImage, out resultRegion, out results);
                            }
                            else
                            {
                                VariationCompare(inspectResult.CryInspectMes[i].CryImages[itemIndex].CryImages[imgIndex], mode, inspectResult.CryInspectMes[i], VaritionParam, item, VaritionParam.MeanImage, VaritionParam.VarImage, runMode,out inspectImage,out resultRegion, out results);
                            }

                            InspectItemCommonData itemCommon = commonDatas.cryCommonDatas[i].inspectItemCommonDatas.Find(s => s.InspectItemName.Equals(curInspect));
                            if (itemCommon == null)
                            {
                                itemCommon = new InspectItemCommonData(curInspect);

                                itemCommon.varitionItemResults.Add(new VaritionItemResult(item.ItemName, resultRegion));

                                commonDatas.cryCommonDatas[i].inspectItemCommonDatas.Add(itemCommon);
                            }
                            else
                            {
                                itemCommon.varitionItemResults.Add(new VaritionItemResult(item.ItemName, resultRegion));
                            }
                            inspectImage.Dispose();

                        }

                    }

                }
                catch (Exception ex)
                {

                }

            }
        }
        public void GetVariationImage(HObject img,HTuple hMat,out HObject variaImage)
        {
            variaImage = new HObject();
            variaImage.Dispose();
            HOperatorSet.AffineTransImageSize(img, out variaImage, hMat, "constant", VaritionParam.ComPareImgWidth, VaritionParam.ComPareImgHeight);
        }
      
       
        //public void VariationCompare(List<HObject> imgs,string mode, int imgIndex, CryInspectMes inspectMes, VaritionItemParam item, out HObject resultRegion,out List<VaritionProcessResult> ProcessResults)
        //{
            
        //    ProcessResults = new List<VaritionProcessResult>();
        //    HOperatorSet.GenEmptyObj(out resultRegion);

        //    HObject highTranRegion;
        //    HObject tran;
        //    HObject tran2;
        //    HObject oriRegion;
        //    HObject highDiffRegion;
        //    HObject compareRegion;
        //    HObject InspectImage;

        //    HOperatorSet.GenEmptyObj(out highTranRegion);
        //    HOperatorSet.GenEmptyObj(out tran);
        //    HOperatorSet.GenEmptyObj(out tran2);
        //    HOperatorSet.GenEmptyObj(out oriRegion);
        //    HOperatorSet.GenEmptyObj(out highDiffRegion);
        //    HOperatorSet.GenEmptyObj(out compareRegion);
        //    HOperatorSet.GenEmptyObj(out InspectImage);
         
        //    HTuple oriArea = new HTuple(), oriRow = new HTuple(), oriColumn = new HTuple();
        //    HTuple affArea = new HTuple(), affRow = new HTuple(), affColumn = new HTuple();
        //    HTuple regionPointRows = new HTuple(), regionPointColumns = new HTuple();
        //    HTuple pointGrays = new HTuple(), edgeImagePointGray = new HTuple(), meanImagePointGray = new HTuple(), varImagePointGray = new HTuple();
        //    HTuple selectRows = new HTuple(), selectCols = new HTuple(), tran_tup = new HTuple(), tran_tup2 = new HTuple(), tran_tup3 = new HTuple();
        //    HTuple tuple_edgeSelect = new HTuple();
        //    double varImageValueStep = 0;

        //    try
        //    {
        //        if (item.medianSize > 0)
        //        {
        //            InspectImage.Dispose();
        //            HOperatorSet.MedianImage(imgs[imgIndex], out InspectImage, "circle", item.medianSize + 0.5, "mirrored");
        //        }
        //        else
        //        {
        //            InspectImage = imgs[imgIndex];
        //        }

        //        compareRegion.Dispose();
        //        HOperatorSet.CompareExtVariationModel(InspectImage, out compareRegion, item.VaritionModelID, mode);
        //        ProcessResults.Add(new VaritionProcessResult("初步对比结果", compareRegion));

        //        if (item.EnableRedeal)
        //        {
        //            regionPointRows.Dispose(); regionPointColumns.Dispose();
        //            HOperatorSet.GetRegionPoints(compareRegion, out regionPointRows, out regionPointColumns);

        //            varImagePointGray.Dispose();
        //            HOperatorSet.GetGrayval(VaritionParam.VarImage, regionPointRows, regionPointColumns, out varImagePointGray);
                 


        //            oriRegion.Dispose();
        //            HOperatorSet.Difference(compareRegion, item.HightEdgeRegion, out oriRegion);
        //            ProcessResults.Add(new VaritionProcessResult("高敏感区域", item.HightEdgeRegion));

        //            highDiffRegion.Dispose();
        //            HOperatorSet.Intersection(compareRegion, item.HightEdgeRegion, out highDiffRegion);

        //            regionPointRows.Dispose(); regionPointColumns.Dispose();
        //            HOperatorSet.GetRegionPoints(highDiffRegion, out regionPointRows, out regionPointColumns);

        //            pointGrays.Dispose();
        //            HOperatorSet.GetGrayval(InspectImage, regionPointRows, regionPointColumns, out pointGrays);
        //            varImagePointGray.Dispose();
        //            HOperatorSet.GetGrayval(VaritionParam.VarImage, regionPointRows, regionPointColumns, out varImagePointGray);
        //            meanImagePointGray.Dispose();
        //            HOperatorSet.GetGrayval(VaritionParam.MeanImage, regionPointRows, regionPointColumns, out meanImagePointGray);

        //            //获取 与标准模板的灰度差
        //            tran_tup.Dispose();
        //            HOperatorSet.TupleSub(meanImagePointGray, pointGrays, out tran_tup);
        //            tran_tup2.Dispose();
        //            HOperatorSet.TupleAbs(tran_tup, out tran_tup2);

        //            tran_tup.Dispose();
        //            HOperatorSet.TupleMult(varImagePointGray, item.DeviaFactor, out tran_tup);
        //            tran_tup3.Dispose();
        //            HOperatorSet.TupleSub(tran_tup2, tran_tup, out tran_tup3);
        //            tuple_edgeSelect.Dispose();
        //            HOperatorSet.TupleGreaterElem(tran_tup3, item.AbsThreshold, out tuple_edgeSelect);
                   
        //            #region 
        //            selectRows.Dispose();
        //            HOperatorSet.TupleSelectMask(regionPointRows, tuple_edgeSelect, out selectRows);
        //            selectCols.Dispose();
        //            HOperatorSet.TupleSelectMask(regionPointColumns, tuple_edgeSelect, out selectCols);
        //            #endregion

        //            if (selectRows.Length > 0)
        //            {
        //                highTranRegion.Dispose();
        //                HOperatorSet.GenRegionPoints(out highTranRegion, selectRows, selectCols);
        //                ProcessResults.Add(new VaritionProcessResult("高敏区结果", highTranRegion));
        //            }
        //            resultRegion.Dispose();
        //            HOperatorSet.Union2(oriRegion, highTranRegion, out resultRegion);
        //        }
        //        else
        //        {
        //            resultRegion = compareRegion.Clone();
        //        }

        //        ProcessResults.Add(new VaritionProcessResult("最终对比结果", resultRegion));
        //        oriArea.Dispose(); oriRow.Dispose(); oriColumn.Dispose();
        //        HOperatorSet.AreaCenter(resultRegion, out oriArea, out oriRow, out oriColumn);
              

        //    }
        //    catch (Exception ex)
        //    {

        //    }

        //    if (item.medianSize>0)
        //    {
        //        InspectImage.Dispose();
        //    }


        //    highTranRegion.Dispose();
        //    tran.Dispose();
        //    tran2.Dispose();
        //    oriRegion.Dispose();
        //    highDiffRegion.Dispose();
        //    compareRegion.Dispose();
      

        //    oriArea.Dispose();
        //    oriRow.Dispose();
        //    oriColumn.Dispose();
        //    affArea.Dispose();
        //    affRow.Dispose();
        //    affColumn.Dispose();
        //    regionPointRows.Dispose();
        //    regionPointColumns.Dispose();
        //    pointGrays.Dispose();
        //    edgeImagePointGray.Dispose();
        //    meanImagePointGray.Dispose();
        //    varImagePointGray.Dispose();
        //    tuple_edgeSelect.Dispose();
        //    selectRows.Dispose();
        //    selectCols.Dispose();
        //    tran_tup.Dispose();
        //    tran_tup2.Dispose();
        //    tran_tup3.Dispose();
        //}


        public void VariationCompare(HObject img, string mode, CryInspectMes inspectMes,VaritionModelParam modelParam ,  VaritionItemParam item,HObject meanImage,HObject varImage, RunMode runMode,out HObject InspectImage, out HObject resultRegion, out List<VaritionProcessResult> ProcessResults)
        {

            ProcessResults = new List<VaritionProcessResult>();
            HOperatorSet.GenEmptyObj(out resultRegion);
            InspectImage = new HObject();

            HObject highTranRegion;
            HObject tran;
            HObject tran2;
            HObject oriRegion;
            HObject highDiffRegion;
            HObject compareRegion;
           
            HOperatorSet.GenEmptyObj(out highTranRegion);
            HOperatorSet.GenEmptyObj(out tran);
            HOperatorSet.GenEmptyObj(out tran2);
            HOperatorSet.GenEmptyObj(out oriRegion);
            HOperatorSet.GenEmptyObj(out highDiffRegion);
            HOperatorSet.GenEmptyObj(out compareRegion);
            HOperatorSet.GenEmptyObj(out InspectImage);
         

            HTuple regionPointRows = new HTuple(), regionPointColumns = new HTuple();
            HTuple pointGrays = new HTuple(), edgeImagePointGray = new HTuple(), meanImagePointGray = new HTuple(), varImagePointGray = new HTuple();
            HTuple selectRows = new HTuple(), selectCols = new HTuple(), tran_tup = new HTuple(), tran_tup2 = new HTuple(), tran_tup3 = new HTuple();
            HTuple tuple_edgeSelect = new HTuple();

            double fontMeanVal = 0;
            double backMeanVal = 0;
            double Mult = 0;
            double Add = 0;

            try
            {
                if (item.medianSize > 0)
                {
                    InspectImage.Dispose();
                    HOperatorSet.MedianImage(img, out InspectImage, "circle", item.medianSize + 0.5, "mirrored");
                }
                else
                {
                    InspectImage.Dispose();
                    InspectImage = img.Clone();
                }

                if (modelParam.UseScaleImage)
                {
                    GetGrayRange(InspectImage, modelParam.FontArea, modelParam.BackArea, out fontMeanVal, out backMeanVal);
                    Mult = (modelParam.BackMeanVal-modelParam.FontMeanVal) / (backMeanVal-fontMeanVal);
                    Add = modelParam.BackMeanVal - Mult * backMeanVal;
                    HObject tran1;
                    HOperatorSet.ScaleImage(InspectImage, out tran1, Mult, Add);
                    InspectImage.Dispose();
                    InspectImage = tran1;
                }


                compareRegion.Dispose();
                HOperatorSet.CompareExtVariationModel(InspectImage, out compareRegion, item.VaritionModelID, mode);


                if (runMode != RunMode.自动模式)
                {
                    ProcessResults.Add(new VaritionProcessResult("初步对比结果", compareRegion));
                }


                if (item.EnableRedeal)
                {
                    regionPointRows.Dispose(); regionPointColumns.Dispose();
                    HOperatorSet.GetRegionPoints(compareRegion, out regionPointRows, out regionPointColumns);

                    varImagePointGray.Dispose();
                    HOperatorSet.GetGrayval(varImage, regionPointRows, regionPointColumns, out varImagePointGray);

                    tran2.Dispose();
                    HOperatorSet.Union2(item.HightEdgeRegion, modelParam.DrawEdgeArea, out tran2);

                    oriRegion.Dispose();
                    HOperatorSet.Difference(compareRegion, tran2, out oriRegion);
                    if (runMode != RunMode.自动模式)
                    {
                        ProcessResults.Add(new VaritionProcessResult("高敏感区域", tran2));
                    }
                    highDiffRegion.Dispose();
                    HOperatorSet.Intersection(compareRegion, tran2, out highDiffRegion);

                    regionPointRows.Dispose(); regionPointColumns.Dispose();
                    HOperatorSet.GetRegionPoints(highDiffRegion, out regionPointRows, out regionPointColumns);

                    pointGrays.Dispose();
                    HOperatorSet.GetGrayval(InspectImage, regionPointRows, regionPointColumns, out pointGrays);
                    varImagePointGray.Dispose();
                    HOperatorSet.GetGrayval(varImage, regionPointRows, regionPointColumns, out varImagePointGray);
                    meanImagePointGray.Dispose();
                    HOperatorSet.GetGrayval(meanImage, regionPointRows, regionPointColumns, out meanImagePointGray);

                    //获取与标准模板的灰度差
                    tran_tup.Dispose();
                    HOperatorSet.TupleSub(meanImagePointGray, pointGrays, out tran_tup);
                    tran_tup2.Dispose();
                    HOperatorSet.TupleAbs(tran_tup, out tran_tup2);

                    tran_tup.Dispose();
                    HOperatorSet.TupleMult(varImagePointGray, item.DeviaFactor, out tran_tup);
                    tran_tup3.Dispose();
                    HOperatorSet.TupleSub(tran_tup2, tran_tup, out tran_tup3);
                    tuple_edgeSelect.Dispose();
                    HOperatorSet.TupleGreaterElem(tran_tup3, item.AbsThreshold, out tuple_edgeSelect);

                    #region 
                    selectRows.Dispose();
                    HOperatorSet.TupleSelectMask(regionPointRows, tuple_edgeSelect, out selectRows);
                    selectCols.Dispose();
                    HOperatorSet.TupleSelectMask(regionPointColumns, tuple_edgeSelect, out selectCols);
                    #endregion

                    if (selectRows.Length > 0)
                    {
                        highTranRegion.Dispose();
                        HOperatorSet.GenRegionPoints(out highTranRegion, selectRows, selectCols);
                        if (runMode != RunMode.自动模式)
                        {
                            ProcessResults.Add(new VaritionProcessResult("高敏区结果", highTranRegion));
                        }
                    }
                    resultRegion.Dispose();
                    HOperatorSet.Union2(oriRegion, highTranRegion, out resultRegion);
                }
                else
                {
                    resultRegion = compareRegion.Clone();
                }
                if (runMode != RunMode.自动模式)
                {
                    ProcessResults.Add(new VaritionProcessResult("最终对比结果", resultRegion));
                }
              

            }
            catch (Exception ex)
            {
                Log.Error("模型丢失");
            }
            finally
            {   
                highTranRegion.Dispose();
                tran.Dispose();
                tran2.Dispose();
                oriRegion.Dispose();
                highDiffRegion.Dispose();
                compareRegion.Dispose();


                regionPointRows.Dispose();
                regionPointColumns.Dispose();
                pointGrays.Dispose();
                edgeImagePointGray.Dispose();
                meanImagePointGray.Dispose();
                varImagePointGray.Dispose();
                tuple_edgeSelect.Dispose();
                selectRows.Dispose();
                selectCols.Dispose();
                tran_tup.Dispose();
                tran_tup2.Dispose();
                tran_tup3.Dispose();
            }
           
        }

        //public void VariationCompare(HObject img, string mode, CryInspectMes inspectMes, VaritionItemParam item, out HObject resultRegion)
        //{
         
        //    HOperatorSet.GenEmptyObj(out resultRegion);
         

        //    HObject highTranRegion;
        //    HObject tran;
        //    HObject tran2;
        //    HObject oriRegion;
        //    HObject highDiffRegion;
        //    HObject compareRegion;
        //    HObject InspectImage;

        //    HOperatorSet.GenEmptyObj(out highTranRegion);
        //    HOperatorSet.GenEmptyObj(out tran);
        //    HOperatorSet.GenEmptyObj(out tran2);
        //    HOperatorSet.GenEmptyObj(out oriRegion);
        //    HOperatorSet.GenEmptyObj(out highDiffRegion);
        //    HOperatorSet.GenEmptyObj(out compareRegion);
        //    HOperatorSet.GenEmptyObj(out InspectImage);

     
        //    HTuple regionPointRows = new HTuple(), regionPointColumns = new HTuple();
        //    HTuple pointGrays = new HTuple(), edgeImagePointGray = new HTuple(), meanImagePointGray = new HTuple(), varImagePointGray = new HTuple();
        //    HTuple selectRows = new HTuple(), selectCols = new HTuple(), tran_tup = new HTuple(), tran_tup2 = new HTuple(), tran_tup3 = new HTuple();
        //    HTuple tuple_edgeSelect = new HTuple();
         
        //    try
        //    {
        //        if (item.medianSize > 0)
        //        {
        //            InspectImage.Dispose();
        //            HOperatorSet.MedianImage(img, out InspectImage, "circle", item.medianSize + 0.5, "mirrored");
        //        }
        //        else
        //        {
        //            InspectImage = img;
        //        }
          
        //        compareRegion.Dispose();
        //        HOperatorSet.CompareExtVariationModel(InspectImage, out compareRegion, item.VaritionModelID, mode);
            
        //        if (item.EnableRedeal)
        //        {
        //            regionPointRows.Dispose(); regionPointColumns.Dispose();
        //            HOperatorSet.GetRegionPoints(compareRegion, out regionPointRows, out regionPointColumns);

        //            oriRegion.Dispose();
        //            HOperatorSet.Difference(compareRegion, item.HightEdgeRegion, out oriRegion);

        //            highDiffRegion.Dispose();
        //            HOperatorSet.Intersection(compareRegion, item.HightEdgeRegion, out highDiffRegion);

        //            varImagePointGray.Dispose();
        //            HOperatorSet.GetGrayval(VaritionParam.VarImage, regionPointRows, regionPointColumns, out varImagePointGray);

        //            regionPointRows.Dispose(); regionPointColumns.Dispose();
        //            HOperatorSet.GetRegionPoints(highDiffRegion, out regionPointRows, out regionPointColumns);

        //            pointGrays.Dispose();
        //            HOperatorSet.GetGrayval(InspectImage, regionPointRows, regionPointColumns, out pointGrays);

        //            varImagePointGray.Dispose();
        //            HOperatorSet.GetGrayval(VaritionParam.VarImage, regionPointRows, regionPointColumns, out varImagePointGray);
        //            meanImagePointGray.Dispose();
        //            HOperatorSet.GetGrayval(VaritionParam.MeanImage, regionPointRows, regionPointColumns, out meanImagePointGray);

        //            tran_tup.Dispose();
        //            HOperatorSet.TupleSub(meanImagePointGray, pointGrays, out tran_tup);
        //            tran_tup2.Dispose();
        //            HOperatorSet.TupleAbs(tran_tup, out tran_tup2);
        //            tran_tup.Dispose();
        //            HOperatorSet.TupleMult(varImagePointGray, item.DeviaFactor, out tran_tup);
        //            tran_tup3.Dispose();
        //            HOperatorSet.TupleSub(tran_tup2, tran_tup, out tran_tup3);
        //            tuple_edgeSelect.Dispose();
        //            HOperatorSet.TupleGreaterElem(tran_tup3, item.AbsThreshold, out tuple_edgeSelect);
          
        //            #region 
        //            selectRows.Dispose();
        //            HOperatorSet.TupleSelectMask(regionPointRows, tuple_edgeSelect, out selectRows);
        //            selectCols.Dispose();
        //            HOperatorSet.TupleSelectMask(regionPointColumns, tuple_edgeSelect, out selectCols);
        //            #endregion

        //            if (selectRows.Length > 0)
        //            {
        //                highTranRegion.Dispose();
        //                HOperatorSet.GenRegionPoints(out highTranRegion, selectRows, selectCols);
        //            }
        //            resultRegion.Dispose();
        //            HOperatorSet.Union2(oriRegion, highTranRegion, out resultRegion);
        //        }
        //        else
        //        {
        //            resultRegion = compareRegion.Clone();
        //        }

          

        //    }
        //    catch (Exception ex)
        //    {

        //    }
        //    if (item.medianSize > 0)
        //    {
        //        InspectImage.Dispose();
        //    }
        //    highTranRegion.Dispose();
        //    tran.Dispose();
        //    tran2.Dispose();
        //    oriRegion.Dispose();
        //    highDiffRegion.Dispose();
        //    compareRegion.Dispose();
         

       
        //    regionPointRows.Dispose();
        //    regionPointColumns.Dispose();
        //    pointGrays.Dispose();
        //    edgeImagePointGray.Dispose();
        //    meanImagePointGray.Dispose();
        //    varImagePointGray.Dispose();
        //    selectRows.Dispose();
        //    selectCols.Dispose();
        //    tran_tup.Dispose();
        //    tran_tup2.Dispose();
        //    tran_tup3.Dispose();
        //    tuple_edgeSelect.Dispose();

        //}



        public void TrainTemporaryModel(List<CryInspectMes> CryInspectMes,int inspectIndex)
        {
            if (CryInspectMes.Count > 0)
            {
                HObject TranImgDie;

                HOperatorSet.GenEmptyObj(out TranImgDie);

                foreach (CryInspectMes item in CryInspectMes)
                {
                    if (item.MatchScore>VaritionParam.AllowToTrainCryScore)
                    {
                        HObject tran;
                        HOperatorSet.ConcatObj(TranImgDie, item.CryImages[inspectIndex].CryImages[(int)VaritionParam.ComPareImgChannel], out tran);
                        TranImgDie.Dispose();
                        TranImgDie = tran;
                    }
                   
                }

                VaritionParam.TrainTemporaryVarModel(TranImgDie);

            }
        }

        /// <summary>
        /// 初始化参数
        /// </summary>
        /// <returns></returns>
        private bool InitParam(bool isEnable = true)
        {
            
            XmlSerializer xs = new XmlSerializer(typeof(VaritionModelParam));
            if (!Directory.Exists(VaritionParamDir))
            {
                Directory.CreateDirectory(VaritionParamDir);
            }
            if (File.Exists(VaritionParamDir + "\\" + paramFileName))
            {
                using (Stream stream = new FileStream(VaritionParamDir + "\\" + paramFileName, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    VaritionParam = xs.Deserialize(stream) as VaritionModelParam;
                    stream.Close();
                }
             
            }
            else
            {
                initStatus = InitStatus.检测项定位参数文件不存在;
               
            }
            if (File.Exists(VaritionParamDir + "\\" + "VariationModel.vam"))
            {
                HOperatorSet.ClearVariationModel(VaritionParam.VaritionModelID);
                VaritionParam.VaritionModelID.Dispose();
                HOperatorSet.ReadVariationModel(VaritionParamDir + "\\" + "VariationModel.vam", out VaritionParam.VaritionModelID);
                

                if (isEnable)
                {
                    PrepareModel();
                }
               
            }
            else
            {
                initStatus = InitStatus.差异模板未创建;
                return false;
            }

            if (File.Exists(VaritionParamDir + "\\" + "FontArea.hobj"))
            {
                VaritionParam.FontArea.Dispose();
                HOperatorSet.ReadRegion(out VaritionParam.FontArea, VaritionParamDir + "\\" + "FontArea.hobj");
            }
            else
            {
                VaritionParam.FontArea.Dispose();
                VaritionParam.FontArea.GenEmptyObj();

            }
            if (File.Exists(VaritionParamDir + "\\" + "BackArea.hobj"))
            {
                VaritionParam.BackArea.Dispose();
                HOperatorSet.ReadRegion(out VaritionParam.BackArea, VaritionParamDir + "\\" + "BackArea.hobj");
            }
            else
            {
                VaritionParam.BackArea.Dispose();
                VaritionParam.BackArea.GenEmptyObj();
            }
            if (File.Exists(VaritionParamDir + "\\" + "EdgeRegion.hobj"))
            {
                VaritionParam.DrawEdgeArea.Dispose();
                HOperatorSet.ReadRegion(out VaritionParam.DrawEdgeArea, VaritionParamDir + "\\" + "EdgeRegion.hobj");
            }
            else
            {
                VaritionParam.DrawEdgeArea.Dispose();
                VaritionParam.DrawEdgeArea.GenEmptyObj();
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
                XmlSerializer xs = new XmlSerializer(typeof(VaritionModelParam));

                using (Stream stream = new FileStream(VaritionParamDir + "\\" + paramFileName, FileMode.Create, FileAccess.Write, FileShare.Read))
                {
                    xs.Serialize(stream, this.VaritionParam);
                    stream.Close();
                }
                HOperatorSet.WriteRegion(VaritionParam.BackArea, VaritionParamDir + "\\" + "BackArea.hobj");



                HOperatorSet.WriteRegion(VaritionParam.FontArea, VaritionParamDir + "\\" + "FontArea.hobj");
                if (!VaritionParam.DrawEdgeArea.IsInitialized())
                {
                    VaritionParam.DrawEdgeArea.GenEmptyObj();
                }
               
                HOperatorSet.WriteRegion(VaritionParam.DrawEdgeArea, VaritionParamDir + "\\" + "EdgeRegion.hobj");
                PrepareModel();

            }
            catch (FileNotFoundException) { }
        }

        public void PrepareModel()
        {
            if (VaritionParam.VaritionModelID.Length > 0)
            {
                VaritionParam.MeanImage.Dispose(); VaritionParam.VarImage.Dispose();
                HOperatorSet.GetVariationModel(out VaritionParam.MeanImage, out VaritionParam.VarImage, VaritionParam.VaritionModelID);
                HObject tran;
                HOperatorSet.GetDomain(VaritionParam.VarImage, out tran);
                VaritionParam.VarDevia.Dispose(); VaritionParam.VarMean.Dispose();
                HOperatorSet.Intensity(tran, VaritionParam.VarImage, out VaritionParam.VarDevia, out VaritionParam.VarMean);
                if (VaritionParam.ReTrainModelWhenInspect)
                {
                    if (VaritionParam.TemporaryVaritionModelID!=null)
                    {
                        VaritionParam.SetInspectVarModel(VaritionParam.TemporaryVaritionModelID, VaritionParam.TestMeanImage, VaritionParam.TestVarImage);
                    }
                }
                else
                {
                    VaritionParam.SetInspectVarModel(VaritionParam.VaritionModelID, VaritionParam.MeanImage, VaritionParam.VarImage);
                }
               
                tran.Dispose();
            }
        }

        public static void GetGrayRange(HObject image, HObject fontArea,HObject backArea, out double FontGval,out double BackGval)
        {
            HTuple fontMean = new HTuple();
            HTuple fontVal = new HTuple();
            HTuple backMean = new HTuple();
            HTuple backVal = new HTuple();


            backMean.Dispose();backVal.Dispose();
            HOperatorSet.Intensity(backArea, image, out backMean, out backVal);
            fontMean.Dispose(); fontVal.Dispose();
            HOperatorSet.Intensity(fontArea, image, out fontMean, out fontVal);

            FontGval = fontMean;
            BackGval = backMean;

            fontMean.Dispose();
            fontVal.Dispose();
            backMean.Dispose();
            backVal.Dispose();
        }
    }
    public class VaritionModelParam
    {
        //public enum CompareMode
        //{
        //    absolute,
        //    light,
        //    dark,
        //    light_dark
        //}

        public VaritionModelParam(string name)
        {
            Name = name;
  
        }
        public VaritionModelParam()
        {

        }

        public string Name = "主定位";

        [CategoryAttribute("预训练设置"), DisplayName("开启单张检测重新训练模型")]
        public bool ReTrainModelWhenInspect { get; set; } = false;
        [CategoryAttribute("预训练设置"), DisplayName("允许训练晶粒最低定位分数")]
        public double AllowToTrainCryScore { get; set; } = 0.8;


        #region 对比图像矩形
        public int comPareImgWidth;
        public int comPareImgHeight;
        public ImageType comPareImgChannel = ImageType.原图;
        [CategoryAttribute("训练参数"), DisplayName("模型类型")]
        public VariationModeType mVariationModeType { get; set; } = VariationModeType.标准型;
       

        [CategoryAttribute("训练参数"), DisplayName("对比范围宽")]
        public int ComPareImgWidth
        {
            get { return comPareImgWidth; }
        }
        [CategoryAttribute("训练参数"), DisplayName("对比范围高")]
        public int ComPareImgHeight
        {
            get { return comPareImgHeight; }
        }
        [CategoryAttribute("训练参数"), DisplayName("图像通道")]
        public ImageType ComPareImgChannel
        {
            get { return comPareImgChannel; }
        }
        [CategoryAttribute("训练参数"), DisplayName("平滑大小")]
        public int MedianSize { get; set; } = 0;
        #endregion
            
        #region 功能参数
        [CategoryAttribute("功能设置"), DisplayName("开启灰度值缩放")]
        public bool UseScaleImage { get; set; }
        #endregion

        [CategoryAttribute("检测项"), DisplayName("差异对比子项")]
        public BindingList<VaritionItemParam> VaritionItemModels { get; set; } = new BindingList<VaritionItemParam>();

        [XmlIgnore]
        public HTuple VaritionModelID = new HTuple();
        [XmlIgnore]
        public HObject DrawEdgeArea = new HObject();


        [XmlIgnore]
        public HObject FontArea = new HObject();
        [XmlIgnore]
        public HObject BackArea = new HObject();

        [XmlIgnore]
        public HObject VarImage = new HObject();
        [XmlIgnore]
        public HObject MeanImage = new HObject();
        [XmlIgnore]
        public HTuple VarMean = new HTuple();
        [XmlIgnore]
        public HTuple VarDevia = new HTuple();

        [XmlIgnore]
        public HTuple TemporaryVaritionModelID;
        [XmlIgnore]
        public HObject TestVarImage = new HObject();
        [XmlIgnore]
        public HObject TestMeanImage = new HObject();

        public double FontMeanVal = 0;
        public double BackMeanVal = 0;

        public void Dispose()
        {
            HOperatorSet.ClearVariationModel(VaritionModelID);
            VaritionModelID.Dispose();

            if (TemporaryVaritionModelID!=null)
            {
                HOperatorSet.ClearVariationModel(TemporaryVaritionModelID);
                TemporaryVaritionModelID.Dispose();
            }
            if (TestMeanImage != null)
            {
                TestMeanImage.Dispose();
            }
            if (TestVarImage != null)
            {
                TestVarImage.Dispose();
            }

            DrawEdgeArea.Dispose();

            VarImage.Dispose();
            MeanImage.Dispose();
            
            VarMean.Dispose();
            VarDevia.Dispose();


            FontArea.Dispose();
            BackArea.Dispose();


            foreach (VaritionItemParam item in VaritionItemModels)
            {
                item.Dispose();
            }
            VaritionItemModels.Clear();
        }


        public void TrainTemporaryVarModel(HObject tranImage)
        {
            if (TemporaryVaritionModelID != null)
            {
                TemporaryVaritionModelID.Dispose();
            }
            HOperatorSet.CreateVariationModel(comPareImgWidth, comPareImgHeight, "byte", "standard", out TemporaryVaritionModelID);
            HOperatorSet.TrainVariationModel(tranImage, TemporaryVaritionModelID);

            TestMeanImage.Dispose(); TestVarImage.Dispose();
            HOperatorSet.GetVariationModel(out TestMeanImage, out TestVarImage, TemporaryVaritionModelID);

            SetInspectVarModel(TemporaryVaritionModelID, TestMeanImage, TestVarImage);
        }


        public void SetInspectVarModel(HTuple modelID,HObject meanImage,HObject varImage)
        {
            HObject tran;
            HOperatorSet.GenEmptyObj(out tran);
            foreach (VaritionItemParam item in VaritionItemModels)
            {
                item.VaritionModelID.ClearHandle();
                item.VaritionModelID.Dispose();

                item.VaritionModelID = modelID.Clone();
                HOperatorSet.PrepareVariationModel(item.VaritionModelID, item.AbsThreshold, item.VarThreshold);
               

                tran.Dispose();
                HOperatorSet.Threshold(varImage, out tran, VarDevia * item.EdgeFactor, 255);
                if (item.EdgeArea > 0)
                {
                    item.HightEdgeRegion.Dispose();
                    HOperatorSet.DilationCircle(tran, out item.HightEdgeRegion, item.EdgeArea + 0.5);
                }
                else
                {
                    item.HightEdgeRegion.Dispose();
                    item.HightEdgeRegion = tran.Clone();
                }
             
            }
            tran.Dispose();
        }
    }

    public class VaritionItemParam
    {
        public enum CompareMode
        {
            absolute,
            light,
            dark,
            light_dark
        }
        public VaritionItemParam() { }
        public VaritionItemParam(string name)
        {
            ItemName = name;
        }

        [CategoryAttribute("1.功能参数"), DisplayName("名称")]
        public string ItemName { get; set; } = "Default";

        [CategoryAttribute("1.功能参数"), DisplayName("启用")]
        public bool Use { get; set; } = false;


        [CategoryAttribute("预处理参数"), DisplayName("平滑大小")]
        public int medianSize { get; set; } = 0;


        [CategoryAttribute("2.差异提取参数"), DisplayName("灰度值绝对差异")]
        public double AbsThreshold { get; set; } = 10;
        [CategoryAttribute("2.差异提取参数"), DisplayName("图像差异因子")]
        public double VarThreshold { get; set; }


        public double deviaFactor;
        [CategoryAttribute("3.结果处理参数"), DisplayName("差异变化因子")]
        public double DeviaFactor
        {
            get
            {
                return deviaFactor;
            }
            set
            {
                if (value < 0)
                {
                    deviaFactor = Math.Abs(value);
                }
                else
                {
                    deviaFactor = value;
                }
            }
        }


        public double edgeFactor;
        [CategoryAttribute("3.结果处理参数"), DisplayName("高变区域提取阈值")]
        public double EdgeFactor
        {
            get
            {
                return edgeFactor;
            }
            set
            {
                if (value < 0)
                {
                    edgeFactor = Math.Abs(value);
                }
                else
                {
                    edgeFactor = value;
                }
            }
        }

        public double edgeArea;
        [CategoryAttribute("3.结果处理参数"), DisplayName("高变区域扩散")]
        public double EdgeArea
        {
            get
            {
                return edgeArea;
            }
            set
            {
                if (value < 0)
                {
                    edgeArea = Math.Abs(value);
                }
                else
                {
                    edgeArea = value;
                }
            }
        }

     
        [CategoryAttribute("3.结果处理参数"), DisplayName("启用")]
        public bool EnableRedeal { get; set; }


        [CategoryAttribute("2.差异提取参数"), DisplayName("提取模式")]
        public CompareMode Mode { get; set; } = CompareMode.absolute;
        [XmlIgnore]
        public HTuple VaritionModelID = new HTuple();

        [XmlIgnore]
        public HObject HightEdgeRegion = new HObject();

        public void Dispose()
        {
            VaritionModelID.ClearHandle();
            VaritionModelID.Dispose();
            HightEdgeRegion.Dispose();
        }
     
    }

    public class VaritionItemResult
    {

        public VaritionItemResult(string name,HObject result)
        {
            Name = name;
            ResultRegion = result;
        }
        public string Name { get; set; }

     

        public HObject ResultRegion;
    }

    public class VaritionProcessResult
    {
        public VaritionProcessResult(string name, HObject region)
        {
            Name = name;
            Region = region.Clone();
        }
        public string Name { get; set; }
        public HObject Region { get; set; }
    }
}
