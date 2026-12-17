using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;
using InspectionSystem.MatchMeths;
using PublicFuctionMeth;
using System.Xml.Serialization;
using System.IO;
using System.Drawing;
using InspectionSystem.InspectMeths;
using DeepL;
using System.ComponentModel;

namespace InspectionSystem.InspectMeths
{
    public class Meth_DeepDefectCheck : Re_Threshold, ICOTInspectMeth, IGetCompareResult, IDefectRecord,IDeepDefectMeth,IUnionAnalyzeJudge
    {
        #region 构造
        public Meth_DeepDefectCheck(string regionDir, string methName):base(regionDir,methName, InspectMethType.深度AI瑕疵检测)
        {
            try
            {
                InspectParamFilePath = regionDir + "\\" + InspectMethType.深度AI瑕疵检测 + "_" + methName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = regionDir + "\\" + InspectMethType.深度AI瑕疵检测 + "_" + methName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = regionDir + "\\" + InspectMethType.深度AI瑕疵检测 + "_" + methName + "\\" + "BaseParam.xml";
               
                if (InitParam())
                {
                    baseParam.MethType = InspectMethType.深度AI瑕疵检测;
                    baseParam.MethName = methName;
                    initStatus = InitStatus.初始化完成;
                }
                else
                {
                    baseParam.MethType = InspectMethType.深度AI瑕疵检测;
                    baseParam.MethName = methName;
                }
            }
            catch (Exception ex)
            {
                initStatus = InitStatus.检测方法初始化异常;

                Log.Error("方法:" + InspectMethType.深度AI瑕疵检测.ToString() + "_" + methName + "初始化失败");
                Log.Exception(ex);

            }
        }
        #endregion

        #region 检测接口
        public void SetInspectParam(ICOTInspectMeth meth)
        {
            if (meth is Meth_DeepDefectCheck)
            {
                Meth_DeepDefectCheck Meth = meth as Meth_DeepDefectCheck;
                inspectParam = Meth.inspectParam;
                thresholdParams = Meth.thresholdParams;

                ins.Dispose();
                ins = new DInfer();
                param.ModelFilename = Meth.param.ModelFilename;
                param.DeviceRuntime = DeviceEnum.cpu;
                ins.LoadModel(param);

            }
        }
        public void SetJudgeParam(ICOTInspectMeth meth)
        {
            if (meth is Meth_DeepDefectCheck)
            {
                Meth_DeepDefectCheck Meth = meth as Meth_DeepDefectCheck;
                judgeParam = Meth.judgeParam;
            }
        }

        public override bool InitParam()
        {
            try
            {
      
                if (!base.InitParam())
                {
                    initStatus = InitStatus.方法检测参数文件不存在;
                    return false;
                }

                XmlSerializer xsInspect = new XmlSerializer(typeof(DeepDefectCheckInspectParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(DeepDefectCheckBaseParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(DeepDefectCheckJudgeParam));
                if (!Directory.Exists(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\"))))
                {
                    Directory.CreateDirectory(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\")));
                }
                if (File.Exists(InspectParamFilePath))
                {
                    using (Stream stream = new FileStream(InspectParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        inspectParam = xsInspect.Deserialize(stream) as DeepDefectCheckInspectParam;
                        stream.Close();
                    }
                    inspectParam.mModelBasePath = InspectParamFilePath.Split(new string[] { "Products" }, StringSplitOptions.RemoveEmptyEntries).First() + "DeepModel";
                    param.ModelFilename = inspectParam.mModelBasePath + "\\" + inspectParam.ModelName;
                    if (!File.Exists(param.ModelFilename))
                    {
                        initStatus = InitStatus. AI模型参数文件不存在;
                        return false;
                    }
                    else
                    {
                        param.DeviceRuntime = DeviceEnum.openvino;
                        param.BatchSize = inspectParam.BatchSize;
                        ins.LoadModel(param);
                    }
                }
                else
                {
                    inspectParam.mModelBasePath = InspectParamFilePath.Split(new string[] { "Products" }, StringSplitOptions.RemoveEmptyEntries).First() + "DeepModel";

                    initStatus = InitStatus.方法检测参数文件不存在;
                    return false;
                }
                if (File.Exists(JudgeParamFilePath))
                {
                    using (Stream stream = new FileStream(JudgeParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        judgeParam = xsJudge.Deserialize(stream) as DeepDefectCheckJudgeParam;
                        stream.Close();
                    }
                }
                else
                {
                    initStatus = InitStatus.方法判断参数文件不存在;
                    return false;
                }
                if (File.Exists(BaseParamFilePath))
                {
                    using (Stream stream = new FileStream(BaseParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        baseParam = xsBase.Deserialize(stream) as DeepDefectCheckBaseParam;
                        stream.Close();
                    }
                }
                else
                {
                    initStatus = InitStatus.方法基础参数文件不存在;
                    return false;
                }
                //正常情况下除了第一次
                if (judgeParam.AnalyzeItems.Count != Enum.GetNames(typeof(MethDeepDefectCheckAnalyzeType)).Length)
                {
                    string[] judgeItems = Enum.GetNames(typeof(MethDeepDefectCheckAnalyzeType));
                    if (judgeParam.AnalyzeItems.Count == 0)
                    {
                        for (int i = 0; i < judgeItems.Length; i++)
                        {
                            AnalyzeItem analyzeItem = judgeParam.AnalyzeItems.FirstOrDefault(s => s.AnalyzeName == judgeItems[i]);
                            if (analyzeItem == null)
                            {
                                judgeParam.AnalyzeItems.Add(new AnalyzeItem(judgeItems[i], i));
                            }
                        }

                        Log.Debug("出现判断参数不一致，进行参数纠正");
                        ChangeOldJudgeParamToNew();

                    }
                    else
                    {
                        for (int i = 0; i < judgeItems.Count(); i++)
                        {
                            if (judgeParam.AnalyzeItems.FirstOrDefault(s => s.AnalyzeName == judgeItems[i]) == null)
                            {
                                judgeParam.AnalyzeItems.Add(new AnalyzeItem(judgeItems[i], i));
                                continue;
                            }
                        }
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                Log.Error("方法参数初始化异常");
                Log.Exception(ex);
                return false;
            }

        }
        public void DisposeData()
        {
            if (ins.DLModelHandleInfer.IsInitialized())
            {
                ins.Dispose();
            }
            return;
        }

        public BaseParam GetBaseParam()
        {
            return baseParam;
        }

        public InitStatus GetInitStatus()
        {
            return initStatus;
        }

        public InspectParam GetInspectParam()
        {
            return inspectParam;
        }

        public JudgeParam GetJudgeParam()
        {
            return judgeParam;
        }

        public bool GetMethAnalyzeShowMes(out string analyzeMes, out string workMes, out string classFlag)
        {
            analyzeMes = "";
            workMes = "";
            classFlag = judgeParam.ClassFlag;
            try
            {
                switch ((MethDeepDefectCheckAnalyzeType)judgeParam.AnalyzeType)
                {
                    case MethDeepDefectCheckAnalyzeType.检测瑕疵数目:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.DeepFindNumMin, judgeParam.DeepFindNumMax);
                        break;
                    default:
                        analyzeMes += "未定义数据类型";
                        break;
                }
                return true;
            }
            catch (Exception ex)
            {
                workMes += ex.Message;
                return false;
            }


        }

        public bool SaveParam(InspectParam inspectParam = null, JudgeParam judgeParam = null, BaseParam baseParam = null)
        {
            try
            {
                base.SaveParam();
                if (inspectParam != null)
                {
                    if (inspectParam is ThresholdInspectParam)
                    {
                        this.inspectParam = inspectParam as DeepDefectCheckInspectParam;
                    }
                }
                if (judgeParam != null)
                {
                    if (judgeParam is ThresholdJudgeParam)
                    {
                        this.judgeParam = judgeParam as DeepDefectCheckJudgeParam;
                    }
                }
                if (baseParam != null)
                {
                    if (baseParam is ThresholdBaseParam)
                    {
                        this.baseParam = baseParam as DeepDefectCheckBaseParam;
                    }
                }
                XmlSerializer xsInspect = new XmlSerializer(typeof(DeepDefectCheckInspectParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(DeepDefectCheckJudgeParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(DeepDefectCheckBaseParam));

                using (Stream stream = new FileStream(InspectParamFilePath, FileMode.Create, FileAccess.Write, FileShare.Read))
                {
                    xsInspect.Serialize(stream, this.inspectParam);
                    stream.Close();
                }
                using (Stream stream = new FileStream(JudgeParamFilePath, FileMode.Create, FileAccess.Write, FileShare.Read))
                {
                    xsJudge.Serialize(stream, this.judgeParam);
                    stream.Close();
                }
                using (Stream stream = new FileStream(BaseParamFilePath, FileMode.Create, FileAccess.Write, FileShare.Read))
                {
                    xsBase.Serialize(stream, this.baseParam);
                    stream.Close();
                }
                return true;

            }
            catch (Exception ex)
            {

                Log.Error("方法参数保存异常");
                Log.Exception(ex);

                return false;
            }
        }

       

        public bool UpdateInspectMethPath(string newRegionPath)
        {
            try
            {
                InspectParamFilePath = newRegionPath + "\\" + InspectMethType.深度AI瑕疵检测 + "_" + baseParam.MethName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = newRegionPath + "\\" + InspectMethType.深度AI瑕疵检测 + "_" + baseParam.MethName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = newRegionPath + "\\" + InspectMethType.深度AI瑕疵检测 + "_" + baseParam.MethName + "\\" + "BaseParam.xml";
                ThresParamFilePath = newRegionPath + "\\" + InspectMethType.深度AI瑕疵检测 + "_" + baseParam.MethName + "\\" + "ThresholdParam.xml";
                return true;
            }
            catch (Exception ex)
            {
                Log.Error("方法:" + InspectMethType.深度AI瑕疵检测 + "_" + baseParam.MethName + "更新路径异常");
                Log.Exception(ex);
                return false;
            }
        }
        #endregion
        #region compare接口
        public bool GetCompareRegion(HObject area, out HObject compareRegion,out string mes, int cryIndex, CommonDatas commonDatas, DefectMethInfo methInfo, RunMode runMode)
        {

            HOperatorSet.GenEmptyObj(out compareRegion);
            string curinspect = commonDatas.CurrentInspectItemName;
        
            mes = "";
            try
            {
                InspectItemCommonData itemCommon = commonDatas.cryCommonDatas[cryIndex].inspectItemCommonDatas.Find(s => s.InspectItemName.Equals(curinspect));
                if (itemCommon != null)
                {
                    VaritionItemResult result = itemCommon.varitionItemResults.Find(s => s.Name == inspectParam.UseVaritionItemName);
                    if (result != null)
                    {
                        compareRegion.Dispose();
                        HOperatorSet.Intersection(area, result.ResultRegion, out compareRegion);

                        if (runMode == RunMode.单颗模式)
                        {
                            methInfo.defectInfos.Add(new DefectInfo("区域差异", compareRegion.Clone()));
                        }
                    }
                    else
                    {
                        mes += "未找到差异子项的结果:" + curinspect + "_" + inspectParam.UseVaritionItemName;
                        return false;
                    }

                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                return false;
            }

        }

        public bool GetCompareFuction()
        {
            return inspectParam.UseCompareReust;
        }

        #endregion
        #region 变量
        /// <summary>
        /// 检测参数文件路径
        /// </summary>
        public string InspectParamFilePath;
        /// <summary>
        /// 判断参数文件路径
        /// </summary>
        public string JudgeParamFilePath;
        /// <summary>
        /// 基础参数文件路径
        /// </summary>
        public string BaseParamFilePath;

        /// <summary>
        /// 基础参数
        /// </summary>
        public DeepDefectCheckBaseParam baseParam = new DeepDefectCheckBaseParam();
        /// <summary>
        /// 检测参数
        /// </summary>
        public DeepDefectCheckInspectParam inspectParam = new DeepDefectCheckInspectParam();
        /// <summary>
        /// 判断参数
        /// </summary>
        public DeepDefectCheckJudgeParam judgeParam = new DeepDefectCheckJudgeParam();

        //推断参数
        [XmlIgnore]
        public DInferParam param = new DInferParam();
        //模型推断对象
        [XmlIgnore]
        public DInfer ins = new DInfer();

        /// <summary>
        /// 初始化状态
        /// </summary>
        public InitStatus initStatus;


        #endregion

        #region old
        //public bool StartColorInspect(List<HObject> imgs, MatchResult matchResult, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode)
        //{
        //    Inspect(imgs, matchResult, regionParam, ref inspectResult, ref cryInspectMes, ref commonDatas, runMode);
        //    return true;
        //}
        //private void Inspect(List<HObject> imgs, MatchMeths.MatchResult matchResult, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode)
        //{
        //    if ((inspectParam.FuctionMode & 0x01) != 0)
        //    {
        //        #region 变量定义
        //        DateTime dateTime1 = DateTime.Now;
        //        ///// <summary>
        //        ///// 检测参数
        //        ///// </summary>
        //        DeepDefectCheckInspectedInfo cryInspectedInfo;
        //        //存储检测方法获取到的阶段瑕疵区域
        //        DefectMethInfo defectMethInfo;

        //        HObject emptyRegion;
        //        HObject finalThresRegion;
        //        HObject tranRegion;
        //        HObject cartRegion;
        //        HObject affineCardRegion;
        //        HObject cardImage;

        //        HOperatorSet.GenEmptyRegion(out emptyRegion);
        //        HOperatorSet.GenEmptyObj(out finalThresRegion);
        //        HOperatorSet.GenEmptyObj(out tranRegion);
        //        HOperatorSet.GenEmptyObj(out cartRegion);
        //        HOperatorSet.GenEmptyObj(out affineCardRegion);
        //        HOperatorSet.GenEmptyObj(out cardImage);


        //        cartRegion.Dispose();
        //        HOperatorSet.GenRectangle1(out cartRegion, 0, 0, regionParam.ImgHeight - 1, regionParam.ImgWidth - 1);


        //        HTuple isEqual = new HTuple();
        //        bool GoDeep = false;
        //        #endregion

        //        for (int i = 0; i < cryInspectMes.Count; i++)
        //        {
        //            try
        //            {
        //                defectMethInfo = new DefectMethInfo(baseParam.MethName);//存储检测方法获取到的阶段瑕疵区域
        //                cryInspectedInfo = new DeepDefectCheckInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType);
        //                cryInspectedInfo.RegionColor = regionParam.RegionColor;
        //                GoDeep = true;
        //                if (inspectParam.DefectCheck)
        //                {
        //                    DefectInfo defectInfo_Thres = new DefectInfo("瑕疵提取结果");
        //                    finalThresRegion.Dispose();
        //                    if (inspectParam.ZoomRegion && inspectParam.ZoomSize != 0)
        //                    {
        //                        if (inspectParam.ZoomSize > 0)
        //                        {
        //                            tranRegion.Dispose();
        //                            HOperatorSet.DilationRectangle1(cryInspectMes[i].AffineRegion, out tranRegion, inspectParam.ZoomSize * 2 + 1, inspectParam.ZoomSize * 2 + 1);
        //                        }
        //                        else if (inspectParam.ZoomSize < 0)
        //                        {
        //                            int a = Math.Abs(inspectParam.ZoomSize);
        //                            tranRegion.Dispose();
        //                            HOperatorSet.ErosionRectangle1(cryInspectMes[i].AffineRegion, out tranRegion, a * 2 + 1, a * 2 + 1);
        //                        }
        //                        if (inspectParam.UseCompareReust)
        //                        {
        //                            string mes;
        //                            if (!GetCompareRegion(tranRegion, out finalThresRegion, out cryInspectMes[i].VariaRowDif,out cryInspectMes[i].VariaColDif,out mes, i, commonDatas, defectMethInfo, runMode))
        //                            {
        //                                cryInspectMes[i].CryNGMes.Add(new CryNGMes(
        //                                commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                                CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_获取差异区域失败",
        //                                "999",
        //                                regionParam.RegionColor.ToArgb(),
        //                                commonDatas.CurrentResultDataType));
        //                            }

        //                        }
        //                        else
        //                        {
        //                            Thresholding(imgs, tranRegion, defectInfo_Thres, runMode, regionParam.RegionName, out finalThresRegion);
        //                        }
        //                    }
        //                    else
        //                    {
        //                        if (inspectParam.UseCompareReust)
        //                        {
        //                            string mes;
        //                            if (!GetCompareRegion(cryInspectMes[i].AffineRegion, out finalThresRegion, out cryInspectMes[i].VariaRowDif, out cryInspectMes[i].VariaColDif,out mes, i, commonDatas, defectMethInfo, runMode))
        //                            {
        //                                cryInspectMes[i].CryNGMes.Add(new CryNGMes(
        //                                commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                                CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_获取差异区域失败",
        //                                "999",
        //                                regionParam.RegionColor.ToArgb(),
        //                                commonDatas.CurrentResultDataType));
        //                            }
        //                        }
        //                        else
        //                        {
        //                            Thresholding(imgs, cryInspectMes[i].AffineRegion, defectInfo_Thres, runMode, regionParam.RegionName, out finalThresRegion);
        //                        }
        //                    }

        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        isEqual.Dispose();
        //                        HOperatorSet.TestEqualRegion(finalThresRegion, emptyRegion, out isEqual);
        //                        if (isEqual.Length > 0 && isEqual != 1)
        //                        {
        //                            defectInfo_Thres.AddDefectRegion(finalThresRegion);
        //                            defectMethInfo.defectInfos.Add(defectInfo_Thres);
        //                        }
        //                        else
        //                        {
        //                            defectMethInfo.defectInfos.Add(defectInfo_Thres);
        //                        }
        //                    }

        //                    isEqual.Dispose();
        //                    HOperatorSet.TestEqualRegion(finalThresRegion, emptyRegion, out isEqual);
                        
        //                    if (isEqual.Length > 0 && isEqual != 1)
        //                    {
        //                        GoDeep = true;
        //                    }
        //                    else
        //                    {
        //                        GoDeep = false;
        //                        cryInspectMes[i].cryInspectedInfos.Add(cryInspectedInfo);
        //                    }
        //                }
        //                if (GoDeep)
        //                {
        //                    affineCardRegion.Dispose();
        //                    HOperatorSet.AffineTransRegion(cartRegion, out affineCardRegion, cryInspectMes[i].Homat2D, "nearest_neighbor");
        //                    tranRegion.Dispose();
        //                    HOperatorSet.ReduceDomain(imgs[inspectParam.mImgType], affineCardRegion, out tranRegion);
        //                    cardImage.Dispose();
        //                    HOperatorSet.CropDomain(tranRegion, out cardImage);
        //                    //HOperatorSet.WriteImage(cardImage, "bmp", 0, "C:\\321.bmp");
        //                    HTuple result = inspectParam.ins.Infer(cardImage, inspectParam.param);

        //                    HDict resultDict = new HDict(result.H);
        //                    if (inspectParam.ins.dlType == DLTypeEnum.Detection || inspectParam.ins.dlType == DLTypeEnum.DetectionWithAngle)
        //                    {
        //                        //解析对象
        //                        SEResult sample = (SEResult)DTools.HDictHelperD.ConverToObjectProperty(typeof(SEResult), resultDict);
        //                        cryInspectedInfo.DeepFindNum = sample.bbox_class_id.Count;
        //                        if (runMode == RunMode.单颗模式)
        //                        {
        //                            HObject area = new HObject();
        //                            HObject tran = new HObject();
        //                            double row, col, length1, length2, phi;

        //                            for (int a = 0; a < sample.bbox_class_id.Count; a++)
        //                            {
        //                                if (sample.bbox_row.Count>0)
        //                                {
        //                                    row = sample.bbox_row[a];
        //                                    col = sample.bbox_col[a];
        //                                    length1 = sample.bbox_length1[a];
        //                                    length2 = sample.bbox_length2[a];
        //                                    phi = sample.bbox_phi[a];
        //                                    tran.Dispose();
        //                                    HOperatorSet.GenRectangle2(out tran, row, col, phi, length1, length2);
        //                                    area.Dispose();
        //                                    HOperatorSet.AffineTransRegion(tran, out area, cryInspectMes[i].Homat2D, "nearest_neighbor");
        //                                }
        //                                else
        //                                {
        //                                    area.Dispose();
        //                                    HOperatorSet.AffineTransRegion(sample.mask[a], out area, cryInspectMes[i].Homat2D, "nearest_neighbor");
        //                                }
        //                                defectMethInfo.defectInfos.Add(new DefectInfo("AI检出瑕疵:id_" + sample.bbox_class_id[a] + "_" + a + "|name:" + sample.bbox_class_name[a], area.Clone()));

        //                            }
        //                            area.Dispose();
        //                            tran.Dispose();
        //                        }
        //                    }
        //                }
        //                JudgeStatus(i, regionParam, ref cryInspectMes, ref commonDatas, ref cryInspectedInfo);
        //                if (runMode == RunMode.单颗模式)
        //                {
        //                    DefectRegion defectRegion = cryInspectMes[i].defectRegions.Find(s => { return s.Name.Equals(regionParam.RegionName); });
        //                    if (defectRegion != null)
        //                    {
        //                        defectRegion.methInspectInfos.Add(defectMethInfo);
        //                    }
        //                }
        //            }
        //            catch (Exception ex)
        //            {
        //                cryInspectMes[i].CryNGMes.Add(new CryNGMes(
        //                commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_" + ex.ToString(),
        //                "999",
        //                regionParam.RegionColor.ToArgb(),
        //                commonDatas.CurrentResultDataType));


        //                Log.Error(CryNG.检测过程异常.ToString() + ":" + commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
        //                Log.Exception(ex);

        //            }
        //        }
        //        #region 变量释放
        //        emptyRegion.Dispose();
        //        finalThresRegion.Dispose();
        //        tranRegion.Dispose();
        //        cartRegion.Dispose();
        //        affineCardRegion.Dispose();
        //        cardImage.Dispose();

        //        isEqual.Dispose();
        //        #endregion
        //        inspectResult.StageTime.Add(baseParam.MethName + ":" + (DateTime.Now - dateTime1).TotalMilliseconds.ToString("f3"));
        //    }

        //}
        #endregion
        /// <summary>
        /// 判断检测结果
        /// </summary>
        /// <param name="defectRegion"></param>
        /// <param name="CryIndex"></param>
        /// <param name="regionIndex"></param>
        /// <param name="inspectResult"></param>
        /// <returns></returns>
        private void JudgeStatus(int CryIndex, RegionParam regionParam, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, ref DeepDefectCheckInspectedInfo cryInspectedInfo)
        {
            int regionIndex = regionParam.RegionIndex;
            // 判断大小
            //第三位 判断大小
            if ((judgeParam.JudgeMode & 0x01) != 0)
            {
                if (judgeParam.JudgeDefectArea)
                {
                    if (cryInspectedInfo.DeepFindNum < judgeParam.DeepFindNumMax && cryInspectedInfo.DeepFindNum > judgeParam.DeepFindNumMin)
                    {
                        cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.AI检测目标数目在设定范围内.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType);
                        goto JudegeStatusEnd;
                    }
                }
                else
                {
                    if (cryInspectedInfo.DeepFindNum > judgeParam.DeepFindNumMax)
                    {
                        //判为NG
                        cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.AI检测目标数目过多.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType);
                        goto JudegeStatusEnd;

                    }
                    if (cryInspectedInfo.DeepFindNum < judgeParam.DeepFindNumMin)
                    {
                        //判为NG
                        cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.AI检测目标数目过少.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType);
                        goto JudegeStatusEnd;
                    }
                }
            

            }
        JudegeStatusEnd:;

        }

      

        public void StartDieInspect(List<HObject> globalImgs,HObject region, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode, bool useTranImg = false)
        {
            if ((inspectParam.FuctionMode & 0x01) != 0)
            {
                #region 变量定义
                DateTime dateTime1 = DateTime.Now;
                ///// <summary>
                ///// 检测参数
                ///// </summary>
                DeepDefectCheckInspectedInfo cryInspectedInfo;
                //存储检测方法获取到的阶段瑕疵区域
                DefectMethInfo defectMethInfo;

                HObject InspectImageRegion;
                HObject emptyRegion;
                HObject finalThresRegion;
                HObject tranRegion;
                HObject tranRegion1;
                HObject tranRegion2;
                HObject affineCardRegion;
                HObject cardImage;
                HObject InferImage;


                HOperatorSet.GenEmptyRegion(out emptyRegion);
                HOperatorSet.GenEmptyObj(out InspectImageRegion);
                HOperatorSet.GenEmptyObj(out finalThresRegion);
                HOperatorSet.GenEmptyObj(out tranRegion);
                HOperatorSet.GenEmptyObj(out tranRegion1);
                HOperatorSet.GenEmptyObj(out tranRegion2);
                HOperatorSet.GenEmptyObj(out affineCardRegion);
                HOperatorSet.GenEmptyObj(out cardImage);
                HOperatorSet.GenEmptyObj(out InferImage);


                int inspectItemIndex = commonDatas.CurrentInspectItemIndex;
                string ErrorLocal = commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName;

                List<HObject> inspectImg;
           
                HTuple isEqual = new HTuple();
                HTuple regionNum = new HTuple();
                HTuple regionArea = new HTuple();
                HTuple row1 = new HTuple();
                HTuple col1 = new HTuple();
                HTuple row2 = new HTuple();
                HTuple col2 = new HTuple();
                int inspectCount = 0;
            
                List<DefectClassifyType> CheckDefectClassifyType = new List<DefectClassifyType>();
                #endregion
                if (!inspectParam.DefectCheck)
                {
                    #region 多批次大小
                  
                    for (int i = 0; i < cryInspectMes.Count; i++)
                    {
                     
                        int forNum = 0;
                        if (i + inspectParam.BatchSize < cryInspectMes.Count)
                        {
                            forNum = i + inspectParam.BatchSize;
                            inspectCount = inspectParam.BatchSize;
                        }
                        else
                        {
                            forNum = cryInspectMes.Count;
                            inspectCount = cryInspectMes.Count - i;
                        }
                        InferImage.Dispose();
                        InferImage.GenEmptyObj();
                        for (int item = i; item < forNum; item++)
                        {
                            try
                            {
                                CheckDefectClassifyType.Clear();

                                
                                if (!inspectParam.CompleteCheck)
                                {
                                    affineCardRegion.Dispose();
                                    HOperatorSet.ReduceDomain(cryInspectMes[item].CryImages[inspectItemIndex].RealImage, region, out affineCardRegion);
                                    HObject tran;
                                    HOperatorSet.CropDomain(affineCardRegion, out tran);
                                    HObject tran2;
                                    HOperatorSet.ConcatObj(InferImage, tran, out tran2);
                                    InferImage.Dispose();
                                    InferImage = tran2;
                                    tran.Dispose();
                                }
                                else
                                {
                                    HObject tran2;
                                    HOperatorSet.ConcatObj(InferImage, cryInspectMes[item].CryImages[inspectItemIndex].RealImage, out tran2);
                                    InferImage.Dispose();
                                    InferImage = tran2;
                                }
                          
                            }
                            catch (Exception ex)
                            {
                                cryInspectedInfo = new DeepDefectCheckInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType, regionParam.RegionColor);
                                cryInspectMes[i].cryInspectedInfos.Add(cryInspectedInfo);
                                cryInspectMes[i].AddNGMes(commonDatas,
                                                 ErrorLocal,
                                                 CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_AI检测批次图片分配异常"+ex.Message,
                                                 999,
                                                 regionParam.RegionColor.ToArgb(),
                                                 commonDatas.CurrentResultDataType);
                            }
                
                        }
                    
                        HTuple result = ins.InferOnlys(InferImage);
                    
                        if (result.Length != inspectCount)
                        {
                            cryInspectedInfo = new DeepDefectCheckInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType, regionParam.RegionColor);
                            cryInspectMes[i].cryInspectedInfos.Add(cryInspectedInfo);
                            cryInspectMes[i].AddNGMes(commonDatas,
                                             ErrorLocal,
                                             CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_AI检测批次图片分配后检测返回数目不一致",
                                             999,
                                             regionParam.RegionColor.ToArgb(),
                                             commonDatas.CurrentResultDataType);
                        }
                        else
                        {
                            int index = 0;
                            for (int item = 0; item < inspectCount; item++)
                            {
                                index = item + forNum - inspectCount;
                              
                                try
                                {
                                    HDict resultDict = new HDict(result[item].H);

                                    defectMethInfo = new DefectMethInfo(baseParam.MethName);//存储检测方法获取到的阶段瑕疵区域
                                    cryInspectedInfo = new DeepDefectCheckInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType, regionParam.RegionColor);
                                    cryInspectMes[index].cryInspectedInfos.Add(cryInspectedInfo);

                                    if (ins.dlType == DLTypeEnum.Detection || ins.dlType == DLTypeEnum.DetectionWithAngle)
                                    {
                                        //解析对象
                                        SEResult sample = (SEResult)DTools.HDictHelperD.ConverToObjectProperty(typeof(SEResult), resultDict);
                                        cryInspectedInfo.DeepFindNum = sample.bbox_class_id.Count;

                                        foreach (double item1 in sample.bbox_confidence)
                                        {
                                            if (item1 < inspectParam.PassRate)
                                            {
                                                cryInspectedInfo.DeepFindNum--;
                                            }
                                        }

                                        if (runMode == RunMode.单颗模式)
                                        {
                                            HObject area = new HObject();
                                            double row11, row12, column1, column2;

                                            for (int a = 0; a < sample.bbox_class_id.Count; a++)
                                            {
                                                if (sample.bbox_confidence[a] > inspectParam.PassRate)
                                                {
                                                    if (sample.bbox_row1.Count > 0)
                                                    {
                                                        row11 = sample.bbox_row1[a];
                                                        row12 = sample.bbox_row2[a];
                                                        column1 = sample.bbox_col1[a];
                                                        column2 = sample.bbox_col2[a];
                                                        area.Dispose();
                                                        HOperatorSet.GenRectangle1(out area, row11, column1, row12, column2);
                                                        defectMethInfo.defectInfos.Add(new DefectInfo("AI检出瑕疵:id_" + sample.bbox_class_id[a] + "_" + a + "|name:" + sample.bbox_class_name[a] + "|||" + sample.bbox_confidence[a], area.Clone()));

                                                    }
                                                    else
                                                    {
                                                        defectMethInfo.defectInfos.Add(new DefectInfo("AI检出瑕疵:id_" + sample.bbox_class_id[a] + "_" + a + "|name:" + sample.bbox_class_name[a] + "|||" + sample.bbox_confidence[a], sample.mask[a]));
                                                    }
                                                }


                                            }
                                            area.Dispose();
                                        }
                                    }
                                    else if (ins.dlType == DLTypeEnum.Classify)
                                    {
                                        ClassifyResult sample = (ClassifyResult)DTools.HDictHelperD.ConverToObjectProperty(typeof(ClassifyResult), resultDict);
                                        if (sample.classification_class_names[0] != "OK")
                                        {
                                            if (sample.classification_confidences[0] > inspectParam.PassRate)
                                            {
                                                cryInspectedInfo.DeepFindNum++;
                                                if (commonDatas.CryDefectRecord)
                                                {
                                                    HObject tran;
                                                    CryMatchPoint cryMatchPoint = cryInspectMes[index].mCryInspectPoint.GetSelectMatchData(commonDatas.FollowMatchName);
                                                    HOperatorSet.GenRectangle2(out tran, cryMatchPoint.Row, cryMatchPoint.Col, 0, regionParam.ImgWidth / 2, regionParam.ImgHeight / 2);
                                                    AnalyzeDefect(cryInspectMes[index], 1, tran, commonDatas, inspectResult);
                                                    tran.Dispose();
                                                }

                                                DefectClassifyType defectClassifyType = inspectParam.defectClassifyTypes.FirstOrDefault(s => s.DefectType == sample.classification_class_names[0]);
                                                if (defectClassifyType != null)
                                                {
                                                    cryInspectMes[index].AddNGMes(commonDatas,
                                                    ErrorLocal + "^" + defectClassifyType.DefectType,
                                                    "AI检测出现特定瑕疵|||" + defectClassifyType.DefectType,
                                                    defectClassifyType.DefectOutBin,
                                                    regionParam.RegionColor.ToArgb(),
                                                    commonDatas.CurrentResultDataType);
                                                }
                                                if (runMode == RunMode.单颗模式)
                                                {
                                                    defectMethInfo.defectInfos.Add(new DefectInfo("AI检出瑕疵:id_" + sample.classification_class_ids[0] + "_|name:" + sample.classification_class_names[0] + "|||" + sample.classification_confidences[0], region.Clone()));
                                                }

                                            }
                                        }
                                        else
                                        {
                                            if (runMode == RunMode.单颗模式)
                                            {
                                                defectMethInfo.defectInfos.Add(new DefectInfo("AI检出瑕疵:id_" + sample.classification_class_ids[0] + "_|name:" + sample.classification_class_names[0] + "|||" + sample.classification_confidences[0], region.Clone()));
                                            }
                                        }
                                        if (inspectParam.SaveDefectImage)
                                        {
                                            if (runMode == RunMode.自动模式)
                                            {
                                                SaveDeepImage(InferImage[item], sample.classification_class_names[0], index,0, commonDatas);
                                            }
                                        }
                                    }
                                    else if (ins.dlType == DLTypeEnum.Anomaly)
                                    {

                                        AnomalyResult sample = (AnomalyResult)DTools.HDictHelperD.ConverToObjectProperty(typeof(AnomalyResult), resultDict);
                                        HObject tran;
                                        HOperatorSet.Connection(sample.anomaly_region, out tran);
                                        HObject tran1;
                                        HOperatorSet.SelectShape(tran, out tran1, "area", "and", 1, 9999999);
                                        HTuple num;
                                        HOperatorSet.CountObj(tran1, out num);
                                        AnalyzeDefect(cryInspectMes[index], num, sample.anomaly_region, commonDatas, inspectResult);
                                        if (runMode == RunMode.单颗模式)
                                        {
                                            //显示分类和分数
                                            string text = $"分类:{sample.anomaly_class} \r\n异常分数:{sample.anomaly_score} \r\n分类阈值:{sample.anomaly_Classification_threashold} \r\n分割阈值:{sample.anomaly_segmentation_threshold}";
                                            defectMethInfo.defectInfos.Add(new DefectInfo("AI检出瑕疵区域:id_" + text, sample.anomaly_region));
                                        }
                                        sample.anomaly_image.Dispose();
                                        sample.anomaly_region.Dispose();

                                    }

                                    resultDict.Dispose();


                                    if (runMode == RunMode.单颗模式)
                                    {
                                        string dieTypeName = commonDatas.CurrentInspectDieTypeName;
                                        string dieName = commonDatas.CurrentInspectDieName;
                                        DefectDieTypeInfo dieType = cryInspectMes[index].defectDieTypeInfos.Find(s => s.Name.Equals(dieTypeName));
                                        if (dieType != null)
                                        {
                                            DefectDieInfo die = dieType.DieInspectInfos.FirstOrDefault(s => s.Name.Equals(dieName));
                                            if (die != null)
                                            {
                                                DefectRegion defectRegion = die.RegionInspectInfos.Find(s => { return s.Name.Equals(regionParam.RegionName); });
                                                if (defectRegion != null)
                                                {
                                                    defectRegion.methInspectInfos.Add(defectMethInfo);
                                                }
                                            }
                                        }
                                    }
                                }
                                catch (Exception ex)
                                {
                                     cryInspectMes[index].AddNGMes(commonDatas,
                                     commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                     CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_" + ex.Message,
                                     999,
                                     regionParam.RegionColor.ToArgb(),
                                     commonDatas.CurrentResultDataType);
                                }
                           
                            }
                        }
                        InferImage.Dispose();
                        result.Dispose();
                   

                        i = forNum-1;
                    }
                    #endregion
                }
                else
                {
                    #region 单点检测
                    for (int i = 0; i < cryInspectMes.Count; i++)
                    {
                        try
                        {
                            CheckDefectClassifyType.Clear();
                            if (useTranImg)
                            {
                                inspectImg = cryInspectMes[i].TranCryImages;
                            }
                            else
                            {
                                inspectImg = cryInspectMes[i].CryImages[inspectItemIndex].CryImages;
                            }
                            defectMethInfo = new DefectMethInfo(baseParam.MethName);//存储检测方法获取到的阶段瑕疵区域
                            cryInspectedInfo = new DeepDefectCheckInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType, regionParam.RegionColor);
                            cryInspectMes[i].cryInspectedInfos.Add(cryInspectedInfo);

                            if (inspectParam.DefectCheck)
                            {
                                DefectInfo defectInfo_Thres = new DefectInfo("瑕疵提取结果");
                                finalThresRegion.Dispose();
                                if (inspectParam.ZoomRegion && inspectParam.ZoomSize != 0)
                                {
                                    if (inspectParam.ZoomSize > 0)
                                    {
                                        tranRegion.Dispose();
                                        HOperatorSet.DilationRectangle1(region, out tranRegion, inspectParam.ZoomSize * 2 + 1, inspectParam.ZoomSize * 2 + 1);
                                    }
                                    else if (inspectParam.ZoomSize < 0)
                                    {
                                        int a = Math.Abs(inspectParam.ZoomSize);
                                        tranRegion.Dispose();
                                        HOperatorSet.ErosionRectangle1(region, out tranRegion, a * 2 + 1, a * 2 + 1);
                                    }
                                    if (runMode == RunMode.单颗模式)
                                    {
                                        defectMethInfo.defectInfos.Add(new DefectInfo("检测区域", tranRegion.Clone()));
                                    }
                                    if (inspectParam.UseCompareReust)
                                    {
                                        string mes;
                                        if (!GetCompareRegion(tranRegion, out finalThresRegion, out mes, i, commonDatas, defectMethInfo, runMode))
                                        {
                                            cryInspectMes[i].AddNGMes(commonDatas,
                                            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                            CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_获取差异区域失败",
                                            999,
                                            regionParam.RegionColor.ToArgb(),
                                            commonDatas.CurrentResultDataType);
                                        }

                                    }
                                    else
                                    {
                                        Thresholding(inspectImg, tranRegion, defectInfo_Thres, runMode, regionParam.RegionName, out finalThresRegion);
                                    }
                                    InspectImageRegion.Dispose();
                                    HOperatorSet.ReduceDomain(inspectImg[inspectParam.mImgType], tranRegion, out InspectImageRegion);

                                }
                                else
                                {
                                    if (inspectParam.UseCompareReust)
                                    {
                                        string mes;
                                        if (!GetCompareRegion(region, out finalThresRegion, out mes, i, commonDatas, defectMethInfo, runMode))
                                        {
                                            cryInspectMes[i].AddNGMes(commonDatas,
                                            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                            CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_获取差异区域失败",
                                            999,
                                            regionParam.RegionColor.ToArgb(),
                                            commonDatas.CurrentResultDataType);
                                        }
                                    }
                                    else
                                    {
                                        Thresholding(inspectImg, region, defectInfo_Thres, runMode, regionParam.RegionName, out finalThresRegion);
                                    }
                                    if (runMode == RunMode.单颗模式)
                                    {
                                        defectMethInfo.defectInfos.Add(new DefectInfo("检测区域", region.Clone()));
                                    }

                                    InspectImageRegion.Dispose();
                                    HOperatorSet.ReduceDomain(inspectImg[inspectParam.mImgType], region, out InspectImageRegion);

                                }
                                if (runMode == RunMode.单颗模式)
                                {
                                    isEqual.Dispose();
                                    HOperatorSet.TestEqualRegion(finalThresRegion, emptyRegion, out isEqual);
                                    if (isEqual.Length > 0 && isEqual != 1)
                                    {
                                        defectInfo_Thres.AddDefectRegion(finalThresRegion);
                                        defectMethInfo.defectInfos.Add(defectInfo_Thres);
                                    }
                                    else
                                    {
                                        defectMethInfo.defectInfos.Add(defectInfo_Thres);
                                    }
                                }




                                if (inspectParam.UnionDefect)
                                {
                                    tranRegion2.Dispose();
                                    HOperatorSet.Connection(finalThresRegion, out tranRegion2);


                                    HOperatorSet.SelectShape(tranRegion2, out tranRegion,
                                   (new HTuple("rect2_len1")).TupleConcat("rect2_len2").TupleConcat("area"), "and",
                                   (new HTuple(inspectParam.DefectFilterWidthMin / 2 - 1)).TupleConcat(inspectParam.DefectFilterHeightMin / 2 - 1).TupleConcat(inspectParam.DefectFilterAreaMin),
                                   (new HTuple(inspectParam.DefectFilterWidthMax / 2 - 1)).TupleConcat(inspectParam.DefectFilterHeightMax / 2 - 1).TupleConcat(inspectParam.DefectFilterAreaMax));


                                    tranRegion1.Dispose();
                                    HOperatorSet.DilationCircle(tranRegion, out tranRegion1, inspectParam.DefectConnectSize + 0.5);
                                    tranRegion2.Dispose();
                                    HOperatorSet.Union1(tranRegion1, out tranRegion2);
                                    tranRegion1.Dispose();
                                    HOperatorSet.Connection(tranRegion2, out tranRegion1);
                                    finalThresRegion.Dispose();
                                    HOperatorSet.Intersection(tranRegion1, tranRegion, out finalThresRegion);
                                    if (runMode == RunMode.单颗模式)
                                    {
                                        defectMethInfo.defectInfos.Add(new DefectInfo("过滤处理后区域", finalThresRegion.Clone()));
                                    }
                                }


                                isEqual.Dispose();
                                HOperatorSet.TestEqualRegion(finalThresRegion, emptyRegion, out isEqual);

                                if (isEqual.Length > 0 && isEqual != 1)
                                {
                                    regionNum.Dispose();
                                    HOperatorSet.CountObj(finalThresRegion, out regionNum);
                                    for (int e = 0; e < regionNum; e++)
                                    {
                                        tranRegion.Dispose();
                                        HOperatorSet.SelectObj(finalThresRegion, out tranRegion, e + 1);
                                        row1.Dispose(); col1.Dispose(); row2.Dispose(); col2.Dispose();
                                        HOperatorSet.SmallestRectangle1(tranRegion, out row1, out col1, out row2, out col2);

                                        tranRegion1.Dispose();
                                        HOperatorSet.GenRectangle1(out tranRegion1, row1 - inspectParam.DefectWH, col1 - inspectParam.DefectWH, row2 + inspectParam.DefectWH, col2 + inspectParam.DefectWH);
                                        tranRegion.Dispose();
                                        HOperatorSet.ReduceDomain(InspectImageRegion, tranRegion1, out tranRegion);
                                        cardImage.Dispose();
                                        HOperatorSet.CropDomain(tranRegion, out cardImage);


                                        HTuple result = ins.Infer(cardImage, param);

                                        HDict resultDict = new HDict(result.H);
                                        if (ins.dlType == DLTypeEnum.Detection || ins.dlType == DLTypeEnum.DetectionWithAngle)
                                        {
                                            //解析对象
                                            SEResult sample = (SEResult)DTools.HDictHelperD.ConverToObjectProperty(typeof(SEResult), resultDict);
                                            cryInspectedInfo.DeepFindNum = sample.bbox_class_id.Count;

                                            foreach (double item in sample.bbox_confidence)
                                            {
                                                if (item < inspectParam.PassRate)
                                                {
                                                    cryInspectedInfo.DeepFindNum--;
                                                }
                                            }

                                            if (runMode == RunMode.单颗模式)
                                            {
                                                HObject area = new HObject();
                                                double row11, row12, column1, column2;

                                                for (int a = 0; a < sample.bbox_class_id.Count; a++)
                                                {
                                                    if (sample.bbox_confidence[a] > inspectParam.PassRate)
                                                    {
                                                        if (sample.bbox_row1.Count > 0)
                                                        {
                                                            row11 = sample.bbox_row1[a];
                                                            row12 = sample.bbox_row2[a];
                                                            column1 = sample.bbox_col1[a];
                                                            column2 = sample.bbox_col2[a];
                                                            area.Dispose();
                                                            HOperatorSet.GenRectangle1(out area, row11, column1, row12, column2);
                                                            defectMethInfo.defectInfos.Add(new DefectInfo("AI检出瑕疵:id_" + sample.bbox_class_id[a] + "_" + a + "|name:" + sample.bbox_class_name[a] + "|||" + sample.bbox_confidence[a], area.Clone()));

                                                        }
                                                        else
                                                        {
                                                            defectMethInfo.defectInfos.Add(new DefectInfo("AI检出瑕疵:id_" + sample.bbox_class_id[a] + "_" + a + "|name:" + sample.bbox_class_name[a] + "|||" + sample.bbox_confidence[a], sample.mask[a]));
                                                        }
                                                    }


                                                }
                                                area.Dispose();
                                            }
                                        }
                                        else if (ins.dlType == DLTypeEnum.Classify)
                                        {
                                            ClassifyResult sample = (ClassifyResult)DTools.HDictHelperD.ConverToObjectProperty(typeof(ClassifyResult), resultDict);
                                            if (sample.classification_class_names[0] != "OK")
                                            {
                                                if (sample.classification_confidences[0] > inspectParam.PassRate)
                                                {
                                                    cryInspectedInfo.DeepFindNum++;
                                                    if (commonDatas.CryDefectRecord)
                                                    {
                                                        HObject tran;
                                                        CryMatchPoint cryMatchPoint = cryInspectMes[i].mCryInspectPoint.GetSelectMatchData(commonDatas.FollowMatchName);
                                                        HOperatorSet.GenRectangle2(out tran, cryMatchPoint.Row, cryMatchPoint.Col, 0, regionParam.ImgWidth / 2, regionParam.ImgHeight / 2);
                                                        AnalyzeDefect(cryInspectMes[i], 1, tran, commonDatas, inspectResult);
                                                        tran.Dispose();
                                                    }

                                                    DefectClassifyType defectClassifyType = inspectParam.defectClassifyTypes.FirstOrDefault(s => s.DefectType == sample.classification_class_names[0]);
                                                    if (defectClassifyType != null)
                                                    {
                                                        if (runMode != RunMode.自动模式)
                                                        {
                                                            HObject tran;
                                                            HOperatorSet.Union2(cryInspectMes[i].CryDefectArea, tranRegion1, out tran);
                                                            cryInspectMes[i].CryDefectArea.Dispose();
                                                            cryInspectMes[i].CryDefectArea = tran;
                                                        }


                                                        if (!CheckDefectClassifyType.Contains(defectClassifyType))
                                                        {
                                                            CheckDefectClassifyType.Add(defectClassifyType);
                                                        }

                                                    }
                                                    if (runMode == RunMode.单颗模式)
                                                    {
                                                        defectMethInfo.defectInfos.Add(new DefectInfo("AI检出瑕疵:id_" + sample.classification_class_ids[0] + "_|name:" + sample.classification_class_names[0] + "|||" + sample.classification_confidences[0] + "|||Index:" + e, tranRegion1.Clone()));
                                                    }

                                                }
                                            }
                                            else
                                            {
                                                if (runMode == RunMode.单颗模式)
                                                {
                                                    defectMethInfo.defectInfos.Add(new DefectInfo("AI检出瑕疵:id_" + sample.classification_class_ids[0] + "_|name:" + sample.classification_class_names[0] + "|||" + sample.classification_confidences[0] + "|||Index:" + e, tranRegion1.Clone()));
                                                }
                                            }


                                            if (inspectParam.SaveDefectImage)
                                            {
                                                if (runMode != RunMode.自动模式)
                                                {
                                                    string dir = inspectParam.SaveDefectPath + "\\" + commonDatas.CurPlatRecipeName + "\\" + commonDatas.CurrentInspectItemName + "\\" + commonDatas.CurrentInspectDieTypeName + "\\" + commonDatas.CurrentInspectDieName + "\\" + commonDatas.CurrentInspectRegionName + "\\" + commonDatas.CurrentInspectMethName + "\\" + sample.classification_class_names[0];
                                                    if (!Directory.Exists(dir))
                                                    {
                                                        Directory.CreateDirectory(dir);

                                                    }
                                                    HOperatorSet.WriteImage(cardImage, "bmp", 0, dir + "\\" + commonDatas.SnapRow + "_" + commonDatas.SnapCol + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + i + e + ".bmp");
                                                }
                                                else if (runMode == RunMode.自动模式)
                                                {
                                                    string dir = inspectParam.SaveDefectPath + "\\" + commonDatas.CurPlatRecipeName + "\\" + commonDatas.CurrentInspectItemName + "\\" + commonDatas.CurrentInspectDieTypeName + "\\" + commonDatas.CurrentInspectDieName + "\\" + commonDatas.CurrentInspectRegionName + "\\" + commonDatas.CurrentInspectMethName + "\\" + sample.classification_class_names[0];
                                                    if (!Directory.Exists(dir))
                                                    {
                                                        Directory.CreateDirectory(dir);

                                                    }
                                                    HOperatorSet.WriteImage(cardImage, "bmp", 0, dir + "\\" + commonDatas.SnapRow + "_" + commonDatas.SnapCol + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + i + e + ".bmp");
                                                }
                                            }

                                        }
                                        else if (ins.dlType == DLTypeEnum.Anomaly)
                                        {

                                            AnomalyResult sample = (AnomalyResult)DTools.HDictHelperD.ConverToObjectProperty(typeof(AnomalyResult), resultDict);
                                            HObject tran;
                                            HOperatorSet.Connection(sample.anomaly_region, out tran);
                                            HObject tran1;
                                            HOperatorSet.SelectShape(tran, out tran1, "area", "and", 1, 9999999);
                                            HTuple num;
                                            HOperatorSet.CountObj(tran1, out num);
                                            AnalyzeDefect(cryInspectMes[i], num, sample.anomaly_region, commonDatas, inspectResult);
                                            if (runMode == RunMode.单颗模式)
                                            {
                                                //显示分类和分数
                                                string text = $"分类:{sample.anomaly_class} \r\n异常分数:{sample.anomaly_score} \r\n分类阈值:{sample.anomaly_Classification_threashold} \r\n分割阈值:{sample.anomaly_segmentation_threshold}";
                                                defectMethInfo.defectInfos.Add(new DefectInfo("AI检出瑕疵区域:id_" + text, sample.anomaly_region));
                                            }
                                            sample.anomaly_image.Dispose();
                                            sample.anomaly_region.Dispose();

                                        }
                                        result.Dispose();
                                        resultDict.Dispose();


                                    }

                                    foreach (DefectClassifyType item in CheckDefectClassifyType)
                                    {

                                        if (item.DefectType == "OK")
                                        {
                                            continue;
                                        }
                                        else
                                        {
                                            cryInspectMes[i].AddNGMes(commonDatas,
                                            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName + "^" + item.DefectType,
                                            CryNG.AI检测出现特定瑕疵.ToString() + "|||" + item.DefectType,
                                            item.DefectOutBin,
                                            regionParam.RegionColor.ToArgb(),
                                            commonDatas.CurrentResultDataType);
                                        }

                                    }
                                    goto TakeJudge;
                                }

                            }

                        //JudgeStatus(i, regionParam, ref cryInspectMes, ref commonDatas, ref cryInspectedInfo);
                        TakeJudge:

                            if (runMode == RunMode.单颗模式)
                            {
                                string dieTypeName = commonDatas.CurrentInspectDieTypeName;
                                string dieName = commonDatas.CurrentInspectDieName;
                                DefectDieTypeInfo dieType = cryInspectMes[i].defectDieTypeInfos.Find(s => s.Name.Equals(dieTypeName));
                                if (dieType != null)
                                {
                                    DefectDieInfo die = dieType.DieInspectInfos.FirstOrDefault(s => s.Name.Equals(dieName));
                                    if (die != null)
                                    {
                                        DefectRegion defectRegion = die.RegionInspectInfos.Find(s => { return s.Name.Equals(regionParam.RegionName); });
                                        if (defectRegion != null)
                                        {
                                            defectRegion.methInspectInfos.Add(defectMethInfo);
                                        }
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            cryInspectMes[i].AddNGMes(commonDatas,
                            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                            CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_" + ex.ToString(),
                            999,
                            regionParam.RegionColor.ToArgb(),
                            commonDatas.CurrentResultDataType);


                            Log.Error(CryNG.检测过程异常.ToString() + ":" + commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
                            Log.Exception(ex);

                        }
                    }
                    #endregion
                }
                #region 变量释放
                emptyRegion.Dispose();
                finalThresRegion.Dispose();
                tranRegion.Dispose();
                tranRegion1.Dispose();
                tranRegion2.Dispose();
                affineCardRegion.Dispose();
                cardImage.Dispose();
                InspectImageRegion.Dispose();
                InferImage.Dispose();

                isEqual.Dispose();

                row1.Dispose();
                col1.Dispose();
                row2.Dispose();
                col2.Dispose();
                regionNum.Dispose();
                regionArea.Dispose();
                CheckDefectClassifyType.Clear();
             
                #endregion
                inspectResult.StageTime.Add(baseParam.MethName + ":" + (DateTime.Now - dateTime1).TotalMilliseconds.ToString("f3"));
            }
        }
        public void SaveDeepImage(HObject image, string defectName, int cryIndex, int countNum, CommonDatas commonDatas)
        {
            string dir = inspectParam.SaveDefectPath + "\\" + commonDatas.CurPlatRecipeName + "\\" + commonDatas.CurrentInspectItemName + "\\" + commonDatas.CurrentInspectDieTypeName + "\\" + commonDatas.CurrentInspectDieName + "\\" + commonDatas.CurrentInspectRegionName + "\\" + commonDatas.CurrentInspectMethName + "\\" + defectName;
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }
            HOperatorSet.WriteImage(image, "bmp", 0, dir + "\\" + commonDatas.SnapRow + "_" + commonDatas.SnapCol + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + cryIndex + countNum + ".bmp");
        }

        public void AnalyzeDefect(CryInspectMes cryInspectMes, int regionNum, HObject defectJudgeRegion, CommonDatas commonDatas, InspectResult inspectResult)
        {
            HObject selectobj = new HObject();
            HTuple defectArea = new HTuple();
            HTuple defectRow = new HTuple();
            HTuple defectColumn = new HTuple();
            HTuple defectWidth = new HTuple();
            HTuple defectHeigth = new HTuple();
            HTuple defectRatio = new HTuple();
            if (cryInspectMes.CryDefectRecord == null)
            {
                cryInspectMes.CryDefectRecord = new CryRecordData(cryInspectMes.MatchRow, cryInspectMes.MatchColumn, cryInspectMes.MatchPhi);
            }
            for (int i = 0; i < regionNum; i++)
            {
                selectobj.Dispose();
                HOperatorSet.SelectObj(defectJudgeRegion, out selectobj, i + 1);
                defectArea.Dispose(); defectRow.Dispose(); defectColumn.Dispose();
                HOperatorSet.AreaCenter(selectobj, out defectArea, out defectRow, out defectColumn);
                defectWidth.Dispose(); defectHeigth.Dispose(); defectRatio.Dispose();
                HOperatorSet.HeightWidthRatio(selectobj, out defectHeigth, out defectWidth, out defectRatio);

                CryDefectData defect = new CryDefectData(defectRow, defectColumn, commonDatas.CurrentInspectItemName);
                defect.SetDefectData(defectWidth, defectHeigth, defectArea, commonDatas.CurrentInspectItemIndex);
                defect.SetDefectCryPostion(defectRow, defectColumn);
                cryInspectMes.CryDefectRecord.DefectDatas.Add(defect);

            }
            selectobj.Dispose();
            defectArea.Dispose();
            defectRow.Dispose();
            defectColumn.Dispose();
            defectWidth.Dispose();
            defectHeigth.Dispose();
            defectRatio.Dispose();
        }

        public List<DefectClassifyType> GetDefectType()
        {
            return inspectParam.defectClassifyTypes;
        }

        public BindingList<AnalyzeItem> GetUnionAnalyzeItem()
        {
            return judgeParam.unionAnalyzeItems;
        }

        public BindingList<AnalyzeItem> GetAnalyzeItem()
        {
            return judgeParam.AnalyzeItems;
        }

        public void JudgeAnalyzeCol(string errorLocal, RegionParam regionParam, CryInspectMes cryInspectMes, CommonDatas commonDatas, CryInspectedInfo cryInspectedInfo, out bool isMethError)
        {
            isMethError = false;
            if (cryInspectedInfo is DeepDefectCheckInspectedInfo)
            {
                DeepDefectCheckInspectedInfo info = cryInspectedInfo as DeepDefectCheckInspectedInfo;
                double judgeValue = 0;
                foreach (AnalyzeItem item in judgeParam.AnalyzeItems)
                {
                    if (item.Enable)
                    {
                        judgeValue = GetJudgeValue(item.AnalyzeIndex, info);

                        if (!item.JudgeItemReuslt(judgeValue, (JudgeAndOrType)judgeParam.mJudgeAndOrType))
                        {
                            cryInspectMes.AddNGMes(commonDatas,
                            errorLocal,
                            item.ErrorDescrible,
                            baseParam.MethNGBin,
                            regionParam.RegionColor.ToArgb(),
                            commonDatas.CurrentResultDataType);
                            isMethError = true;
                            break;
                        }
                    }
                }
                bool isUnionOK = false;
                if (judgeParam.unionAnalyzeItems.Where(s => s.Enable).Count() == 0)
                {
                    isUnionOK = true;
                }
                foreach (AnalyzeItem item in judgeParam.unionAnalyzeItems)
                {
                    if (item.Enable)
                    {
                        judgeValue = GetJudgeValue(item.AnalyzeIndex, info);
                        if (item.JudgeItemReuslt(judgeValue, (JudgeAndOrType)judgeParam.mJudgeAndOrType))
                        {
                            isUnionOK = true;
                            break;
                        }
                    }
                }
                if (!isUnionOK)
                {
                    cryInspectMes.AddNGMes(commonDatas,
                          errorLocal,
                          "多判定条件NG",
                          baseParam.MethNGBin,
                          regionParam.RegionColor.ToArgb(),
                          commonDatas.CurrentResultDataType);
                    isMethError = true;
                }
            }
        }
        double GetJudgeValue(int methTypeIndex, DeepDefectCheckInspectedInfo cryInspectedInfo)
        {

            switch ((MethDeepDefectCheckAnalyzeType)methTypeIndex)
            {
                case MethDeepDefectCheckAnalyzeType.检测瑕疵数目:
                    {
                        return cryInspectedInfo.DeepFindNum;
                    }
                default:
                    return 0;
            }
        }

        void ChangeOldJudgeParamToNew()
        {
            foreach (var item in judgeParam.AnalyzeItems)
            {
                if (item.AnalyzeName == MethDeepDefectCheckAnalyzeType.检测瑕疵数目.ToString())
                {
                    item.JudgeMin = judgeParam.DeepFindNumMin;
                    item.JudgeMax = judgeParam.DeepFindNumMax;
                    if ((judgeParam.JudgeMode & 0x01) != 0)
                    {
                        item.Enable = true;
                    }
                    else
                    {
                        item.Enable = false;
                    }
                }

            }
        }
    }


    public class DeepDefectCheckBaseParam : BaseParam
    {

    }
    public class DeepDefectCheckInspectParam : InspectParam
    {
        public bool ZoomRegion = false;
        public int ZoomSize = -1;
        public bool UseCompareReust = false;
        public string UseVaritionItemName = "Null";


        [CategoryAttribute("3.瑕疵处理设置-过滤设置"), DisplayName("1.启用瑕疵连接")]
        public bool UnionDefect { get; set; } = false;
        [CategoryAttribute("3.瑕疵处理设置-过滤设置"), DisplayName("2.瑕疵连接大小")]
        public int DefectConnectSize { get; set; } = 5;
        [CategoryAttribute("3.瑕疵处理设置-过滤设置"), DisplayName("3.瑕疵面积Min")]
        public int DefectFilterAreaMin { get; set; } = 50;
        [CategoryAttribute("3.瑕疵处理设置-过滤设置"), DisplayName("4.瑕疵面积Max")]
        public int DefectFilterAreaMax { get; set; } = 999999;
        [CategoryAttribute("3.瑕疵处理设置-过滤设置"), DisplayName("5.瑕疵宽度Min")]
        public int DefectFilterWidthMin { get; set; } = 2;
        [CategoryAttribute("3.瑕疵处理设置-过滤设置"), DisplayName("6.瑕疵宽度Max")]
        public int DefectFilterWidthMax { get; set; } = 999999;
        [CategoryAttribute("3.瑕疵处理设置-过滤设置"), DisplayName("7.瑕疵高度Min")]
        public int DefectFilterHeightMin { get; set; } = 2;
        [CategoryAttribute("3.瑕疵处理设置-过滤设置"), DisplayName("8.瑕疵高度Max")]
        public int DefectFilterHeightMax { get; set; } = 999999;
        [CategoryAttribute("3.瑕疵处理设置"), DisplayName("瑕疵区域外扩范围")]
        public int DefectWH { get; set; } = 20;


        [CategoryAttribute("4.晶粒检测图设置"), DisplayName("启动自动模式时保存检测图")]
        public bool SaveDefectImage { get; set; } = false;
        [CategoryAttribute("4.晶粒检测图设置"), DisplayName("检测图路径")]
        public string SaveDefectPath { get; set; } = "D:\\DefectImage";

    
        
        [CategoryAttribute("1.基础设置"), DisplayName("启用瑕疵处理后检测")]
        public bool DefectCheck { get; set; } = false;

        [CategoryAttribute("1.基础设置"), DisplayName("整体检测")]
        public bool CompleteCheck { get; set; } = false;

        public int mImgType = 0;
        [XmlIgnore]
        [CategoryAttribute("1.基础设置"), DisplayName("检测图像通道")]
        public ImageType ImgType
        {
            get { return (ImageType)mImgType; }
            set { mImgType = (int)value; }
        }





        public string mModelBasePath = "";
        public string mModelName = "";
        [CategoryAttribute("2.AI检测设置"), DisplayName("模型名称")]
        public string ModelName
        {
            get { return mModelName; }
        }

        [CategoryAttribute("2.AI检测设置"), DisplayName("分数过滤")]
        public double PassRate { get; set; } = 0.8;
        public int mBatchSize = 1;
        [CategoryAttribute("2.AI检测设置"), DisplayName("批次大小,(设置后需重新加载模型)")]
        public int BatchSize
        {
            get
            {
                return mBatchSize;
            }
            set
            {
                if (value > 0)
                {
                    mBatchSize = value;
                }
                else
                {
                    mBatchSize = 1;
                }
            }
        } 

        [CategoryAttribute("2.AI检测设置"), DisplayName("瑕疵检出类型")]
        public List<DefectClassifyType> defectClassifyTypes { get; set; } = new List<DefectClassifyType>();

     
    }




    public class DeepDefectCheckJudgeParam : JudgeParam
    {
        /// <summary>
        /// 判断开启
        /// </summary>
        public int JudgeMode { get; set; }


        /// <summary>
        /// 目标检测最小数目
        /// </summary>
        public double DeepFindNumMin { get; set; } = 0;

        /// <summary>
        /// 目标检测最大数目
        /// </summary>
        public double DeepFindNumMax { get; set; } = 0;

        public BindingList<AnalyzeItem> AnalyzeItems = new BindingList<AnalyzeItem>();

        public BindingList<AnalyzeItem> unionAnalyzeItems = new BindingList<AnalyzeItem>();



    }

    public class DeepDefectCheckInspectedInfo : CryInspectedInfo
    {
        public DeepDefectCheckInspectedInfo(string dieTypeName,string dieName, string regionName, string methsName, InspectMethType inspectMethType,Color color) : base(dieTypeName,dieName, regionName, methsName, inspectMethType,color)
        {

        }

        [System.ComponentModel.DisplayName("寻找数目")]
        public double DeepFindNum { get; set; } = 0;
    }
    public enum MethDeepDefectCheckAnalyzeType
    {
        检测瑕疵数目,
    }

    /// <summary>
    /// 一张图对应的样本对象
    /// </summary>
    public class SEResult : IDisposable
    {
        public List<Color> colors = new List<Color>() {Color.Yellow,Color.Aqua,Color.Magenta,Color.OrangeRed,Color.LimeGreen,
        Color.SteelBlue,Color.Purple,Color.Violet,Color.DarkGoldenrod,Color.Blue,Color.Red,Color.Firebrick,Color.Cyan,Color.Navy};
      
        public List<double> bbox_row1 { set; get; } = new List<double>();
        public List<double> bbox_col1 { set; get; } = new List<double>();
        public List<double> bbox_row2 { set; get; } = new List<double>();
        public List<double> bbox_col2 { set; get; } = new List<double>();
        public List<int> bbox_label_id { set; get; } = new List<int>();

        //有可能是实例分割
   
        public List<HObject> mask { set; get; } = new List<HObject>();


        //也可能是带角度矩形
        public List<double> bbox_row { set; get; } = new List<double>();
        public List<double> bbox_col { set; get; } = new List<double>();
        public List<double> bbox_length1 { set; get; } = new List<double>();
        public List<double> bbox_length2 { set; get; } = new List<double>();
        public List<double> bbox_phi { set; get; } = new List<double>();



        //为了解析深度学习结果用的***********************************************
        
        public List<int> bbox_class_id { set; get; } = new List<int>();
        public List<string> bbox_class_name { set; get; } = new List<string>();
        public List<double> bbox_confidence { set; get; } = new List<double>();


        public void Dispose()
        {
            foreach (var item in mask)
            {
                item.Dispose();
            }
        }
    }


    public class ClassifyResult
    {
        public List<double> classification_confidences { set; get; } = new List<double>();

        public List<int> classification_class_ids { set; get; } = new List<int>();

        public List<string> classification_class_names { set; get; } = new List<string>();
    }
}
