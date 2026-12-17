using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using HalconDotNet;
using InspectionSystem.MatchMeths;

namespace InspectionSystem.InspectMeths
{
    public class Meth_FindLine:Re_Threshold,ICOTInspectMeth
    {
        #region 构造
        public Meth_FindLine(string regionDir, string methName, LogNetD.ILogNet logNet = null) : base(regionDir, methName, InspectMethType.寻线瑕疵检测)
        {
            try
            {
                InspectParamFilePath = regionDir + "\\" + InspectMethType.寻线瑕疵检测 + "_" + methName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = regionDir + "\\" + InspectMethType.寻线瑕疵检测 + "_" + methName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = regionDir + "\\" + InspectMethType.寻线瑕疵检测 + "_" + methName + "\\" + "BaseParam.xml";
                if (logNet != null)
                {
                    this.logNet = logNet;
                }
                if (InitParam())
                {
                    baseParam.MethType = InspectMethType.寻线瑕疵检测;
                    baseParam.MethName = methName;
                    initStatus = InitStatus.初始化完成;
                }
                else
                {
                    baseParam.MethType = InspectMethType.寻线瑕疵检测;
                    baseParam.MethName = methName;
                }
            }
            catch (Exception ex)
            {
                initStatus = InitStatus.检测方法初始化异常;
                if (this.logNet != null)
                {
                    if (this.logNet != null)
                    {
                        logNet.WriteError("方法:" + InspectMethType.寻线瑕疵检测.ToString() + "_" + methName + "初始化失败");
                        logNet.WriteException(ex);
                    }
                }
            }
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
        public FindLineBaseParam baseParam = new FindLineBaseParam();
        /// <summary>
        /// 检测参数
        /// </summary>
        public FindLineInspectParam inspectParam = new FindLineInspectParam();
        /// <summary>
        /// 判断参数
        /// </summary>
        public FindLineJudgeParam judgeParam = new FindLineJudgeParam();

        /// <summary>
        /// 日志对象
        /// </summary>
        public LogNetD.ILogNet logNet;

        /// <summary>
        /// 初始化状态
        /// </summary>
        public InitStatus initStatus;


        #endregion



        #region 接口方法
        public bool GetMethAnalyzeShowMes(out string analyzeMes, out string workMes,out string classFlag)
        {
            analyzeMes = "方法未实现定义";
            workMes = "";
            classFlag = judgeParam.ClassFlag;
            return false;

        }
        public bool UpdateInspectMethPath(string newRegionPath)
        {
            try
            {
                InspectParamFilePath = newRegionPath + "\\" + InspectMethType.寻线瑕疵检测 + "_" + baseParam.MethName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = newRegionPath + "\\" + InspectMethType.寻线瑕疵检测 + "_" + baseParam.MethName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = newRegionPath + "\\" + InspectMethType.寻线瑕疵检测 + "_" + baseParam.MethName + "\\" + "BaseParam.xml";
                return true;
            }
            catch (Exception ex)
            {
                if (this.logNet != null)
                {
                    logNet.WriteError("方法:" + InspectMethType.寻线瑕疵检测 + "_" + baseParam.MethName + "更新路径异常");
                    logNet.WriteException(ex);
                }
                return false;
            }
        }

        public InitStatus GetInitStatus()
        {
            return initStatus;
        }


        public bool StartColorInspect(List<HObject> imgs, MatchResult matchResult, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode)
        {
            //Inspect(imgs, matchResult, regionParam, ref inspectResult, ref commonDatas, runMode);
            return true;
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

                XmlSerializer xsInspect = new XmlSerializer(typeof(FindLineInspectParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(FindLineBaseParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(FindLineJudgeParam));
                if (!Directory.Exists(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\"))))
                {
                    Directory.CreateDirectory(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\")));
                }
                if (File.Exists(InspectParamFilePath))
                {
                    using (Stream stream = new FileStream(InspectParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        inspectParam = xsInspect.Deserialize(stream) as FindLineInspectParam;
                        stream.Close();
                    }
                }
                else
                {
                    initStatus = InitStatus.方法检测参数文件不存在;
                    return false;
                }
                if (File.Exists(JudgeParamFilePath))
                {
                    using (Stream stream = new FileStream(JudgeParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        judgeParam = xsJudge.Deserialize(stream) as FindLineJudgeParam;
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
                        baseParam = xsBase.Deserialize(stream) as FindLineBaseParam;
                        stream.Close();
                    }
                }
                else
                {
                    initStatus = InitStatus.方法基础参数文件不存在;
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                if (this.logNet != null)
                {
                    logNet.WriteError("方法参数初始化异常");
                    logNet.WriteException(ex);
                }
                return false;
            }

        }


        public InspectParam GetInspectParam()
        {
            return inspectParam;
        }

        public JudgeParam GetJudgeParam()
        {
            return judgeParam;
        }

        public BaseParam GetBaseParam()
        {
            return baseParam;
        }


        public bool SaveParam(InspectParam inspectParam = null, JudgeParam judgeParam = null, BaseParam baseParam = null)
        {
            try
            {
                base.SaveParam();
                if (inspectParam != null)
                {
                    if (inspectParam is FindLineInspectParam)
                    {
                        this.inspectParam = inspectParam as FindLineInspectParam;
                    }
                }
                if (judgeParam != null)
                {
                    if (judgeParam is FindLineJudgeParam)
                    {
                        this.judgeParam = judgeParam as FindLineJudgeParam;
                    }
                }
                if (baseParam != null)
                {
                    if (baseParam is FindLineBaseParam)
                    {
                        this.baseParam = baseParam as FindLineBaseParam;
                    }
                }
                XmlSerializer xsInspect = new XmlSerializer(typeof(FindLineInspectParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(FindLineJudgeParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(FindLineBaseParam));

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
                if (this.logNet != null)
                {
                    logNet.WriteError("方法参数保存异常");
                    logNet.WriteException(ex);
                }
                return false;
            }
        }
        public void DisposeData()
        {

        }
        #endregion

        private void Inspect(List<HObject> imgs, MatchMeths.MatchResult matchResult, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode)
        {
            ///// <summary>
            ///// 检测参数
            ///// </summary>
            FindLineCryInspectedInfo cryInspectedInfo;
            if ((inspectParam.FuctionMode & 0x01) != 0)
            {
                #region 变量定义
                //存储检测方法获取到的阶段瑕疵区域
                DefectMethInfo defectMethInfo;

                HObject emptyRegion;
                HObject finalThresRegion;
                HObject tranRegion;
                HObject inspectRegion;
                HObject SkeletonRegion;
                HObject selectRegion;
                HObject itemRegion;
                HObject completeRegion;

                HOperatorSet.GenEmptyRegion(out emptyRegion);
                HOperatorSet.GenEmptyObj(out finalThresRegion);
                HOperatorSet.GenEmptyObj(out tranRegion);
                HOperatorSet.GenEmptyObj(out inspectRegion);
                HOperatorSet.GenEmptyObj(out SkeletonRegion);
                HOperatorSet.GenEmptyObj(out selectRegion);
                HOperatorSet.GenEmptyObj(out itemRegion);
                HOperatorSet.GenEmptyObj(out completeRegion);

                HTuple isEqual = new HTuple();
                HTuple regionNum = new HTuple();
                HTuple regionRows = new HTuple();
                HTuple regionColumns = new HTuple();
                HTuple pointGrayValue = new HTuple();
                HTuple areaPointRows = new HTuple();
                HTuple areaPointCols = new HTuple() ;
                HTuple selectPointRows = new HTuple();
                HTuple selectPointCols = new HTuple();
                #endregion

                for (int i = 0; i < cryInspectMes.Count; i++)
                {
                    try
                    {
                        defectMethInfo = new DefectMethInfo(baseParam.MethName);//存储检测方法获取到的阶段瑕疵区域
                        DefectInfo defectInfo_Thres = new DefectInfo("目标提取结果");
                        if (inspectParam.UzeZoom && inspectParam.ZoomSize != 0)
                        {
                            if (inspectParam.ZoomSize > 0)
                            {
                                inspectRegion.Dispose();
                                HOperatorSet.DilationRectangle1(cryInspectMes[i].AffineRegion, out inspectRegion, regionParam.ZoomSize * 2 + 1, regionParam.ZoomSize * 2 + 1);
                            }
                            else if (inspectParam.ZoomSize < 0)
                            {
                                int a = Math.Abs(regionParam.ZoomSize);
                                inspectRegion.Dispose();
                                HOperatorSet.ErosionRectangle1(cryInspectMes[i].AffineRegion, out inspectRegion, a * 2 + 1, a * 2 + 1);
                            }
                            if (runMode == RunMode.单颗模式)
                            {
                                defectMethInfo.defectInfos.Add(new DefectInfo("检测区域", inspectRegion.Clone())); ;
                            }
                          
                            finalThresRegion.Dispose();
                            Thresholding(imgs, inspectRegion, defectInfo_Thres, runMode, regionParam.RegionName, out finalThresRegion);
                        }
                        else
                        {
                            finalThresRegion.Dispose();
                            //Thresholding(imgs, cryInspectMes[i].InspectRegionImg, cryInspectMes[i].AffineRegion, defectInfo_Thres, runMode, regionParam.RegionName, out finalThresRegion);
                            Thresholding(imgs, cryInspectMes[i].AffineRegion, defectInfo_Thres, runMode, regionParam.RegionName, out finalThresRegion);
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
                        isEqual.Dispose();
                        HOperatorSet.TestEqualRegion(finalThresRegion, emptyRegion, out isEqual);
                        if (isEqual.Length > 0 && isEqual != 1)
                        {
                            SkeletonRegion.Dispose();
                            HOperatorSet.Skeleton(finalThresRegion, out SkeletonRegion);
                            tranRegion.Dispose();
                            HOperatorSet.PartitionRectangle(SkeletonRegion, out tranRegion, inspectParam.ScanSize, inspectParam.ScanSize);
                            SkeletonRegion.Dispose();
                            HOperatorSet.SelectShape(tranRegion, out SkeletonRegion, "area", "and", 1, 999999999999);
                            regionNum.Dispose();
                            HOperatorSet.CountObj(SkeletonRegion, out regionNum);
                            completeRegion.Dispose();
                            completeRegion.GenEmptyObj();
                            for (int index = 0; index < regionNum; index++)
                            {
                                selectRegion.Dispose();
                                HOperatorSet.SelectObj(SkeletonRegion, out selectRegion, index + 1);
                                regionRows.Dispose();regionColumns.Dispose();
                                HOperatorSet.GetRegionPoints(selectRegion, out regionRows, out regionColumns);
                                for (int pointIndex = 0; pointIndex < regionRows.Length; pointIndex++)
                                {
                                    areaPointRows.Dispose(); areaPointCols.Dispose();
                                    GetAreaPoint(regionRows[pointIndex], regionColumns[pointIndex], inspectParam.LineWidth, out areaPointRows, out areaPointCols);
                                    pointGrayValue.Dispose();
                                    HOperatorSet.GetGrayval(imgs[(int)inspectParam.inspectImageType], areaPointRows, areaPointCols, out pointGrayValue);
                                    HTuple constTupleH, constTupleL;
                                    HOperatorSet.TupleGenConst(pointGrayValue.Length, pointGrayValue[0] + inspectParam.GrayValueArea, out constTupleH);
                                    HOperatorSet.TupleGenConst(pointGrayValue.Length, pointGrayValue[0] - inspectParam.GrayValueArea, out constTupleL);
                                    HTuple high;
                                    HOperatorSet.TupleGreaterElem(pointGrayValue, constTupleH, out high);
                                    HTuple low;
                                    HOperatorSet.TupleLessElem(pointGrayValue, constTupleL, out low);
                                    HTuple band;
                                    HOperatorSet.TupleBand(high, low, out band);
                                    HTuple bno;
                                    HOperatorSet.TupleBnot(band, out bno);
                                    selectPointRows.Dispose();
                                    HOperatorSet.TupleSelectMask(areaPointRows, band, out selectPointRows);
                                    selectPointCols.Dispose();
                                    HOperatorSet.TupleSelectMask(areaPointCols, band, out selectPointCols);
                                    itemRegion.Dispose();
                                    HOperatorSet.GenRegionPoints(out itemRegion, selectPointRows, selectPointCols);
                                    HObject tran;
                                    HOperatorSet.Union2(completeRegion, itemRegion, out tran);
                                    completeRegion.Dispose();
                                    completeRegion = tran;

                                    constTupleH.Dispose();
                                    constTupleL.Dispose();
                                    high.Dispose();
                                    low.Dispose();
                                    band.Dispose();
                                    bno.Dispose();
                                }
                            }

                        }
                    }
                    catch (Exception ex)
                    {
                        cryInspectMes[i].CryNGMes.Add(new CryNGMes(
                        commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        cryInspectMes[i].CryNGReason = CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_" + ex.ToString(),
                        999,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType));

                        if (logNet != null)
                        {
                            logNet.WriteError(CryNG.检测过程异常.ToString() + ":" + commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
                            logNet.WriteException(ex);
                        }
                    }
                }

                #region 变量释放
                emptyRegion.Dispose();
                finalThresRegion.Dispose();
                tranRegion.Dispose();

                isEqual.Dispose();
                #endregion


            }
         
        }
        private void GetAreaPoint(int centerRow,int centerCol,int areaSize, out HTuple areaRows,out HTuple areaCols)
        {
            areaRows = new HTuple();
            areaCols = new HTuple();

            areaRows.TupleConcat(centerRow);
            areaCols.TupleConcat(centerCol);
            for (int i = 0; i < areaSize; i++)
            {
                areaRows.TupleConcat(centerRow + i + 1);
                areaCols.TupleConcat(centerCol);
                areaRows.TupleConcat(centerRow - i - 1);
                areaCols.TupleConcat(centerCol);

                areaRows.TupleConcat(centerRow);
                areaCols.TupleConcat(centerCol + i + 1);
                areaRows.TupleConcat(centerRow);
                areaCols.TupleConcat(centerCol - i - 1);

                areaRows.TupleConcat(centerRow + i + 1);
                areaCols.TupleConcat(centerCol + i + 1);
                areaRows.TupleConcat(centerRow - i - 1);
                areaCols.TupleConcat(centerCol - i - 1);

                areaRows.TupleConcat(centerRow - i - 1);
                areaCols.TupleConcat(centerCol + i + 1);
                areaRows.TupleConcat(centerRow + i + 1);
                areaCols.TupleConcat(centerCol - i - 1);
            }
        }


        /// <summary>
        /// 判断检测结果
        /// </summary>
        /// <param name="defectRegion"></param>
        /// <param name="CryIndex"></param>
        /// <param name="regionIndex"></param>
        /// <param name="inspectResult"></param>
        /// <returns></returns>
        private void JudgeStatus(int CryIndex, RegionParam regionParam, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, ref ThresholdCryInspectedInfo cryInspectedInfo)
        {

            if (cryInspectMes[CryIndex].Result == false)
            {

            }
            else
            {
                int regionIndex = regionParam.RegionIndex;
                // 判断大小
                //第三位 判断大小
                if ((judgeParam.JudgeMode & 0x04) != 0)
                {
                    if (cryInspectedInfo.DefectMaxArea > judgeParam.DefectMaxSize)
                    {
                        //判为NG
                        cryInspectMes[CryIndex].Result = false;
                        cryInspectMes[CryIndex].CryNGLoca = commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName;
                        cryInspectMes[CryIndex].CryNGReason = CryNG.瑕疵过大.ToString();
                        cryInspectMes[CryIndex].Bin = baseParam.MethNGBin;
                        cryInspectMes[CryIndex].NGRegionColor = regionParam.RegionColor.ToArgb();
                        goto JudegeStatusEnd;

                    }
                    if (cryInspectedInfo.DefectMaxArea < judgeParam.DefectMinSize)
                    {
                        //判为NG
                        cryInspectMes[CryIndex].Result = false;
                        cryInspectMes[CryIndex].CryNGLoca = commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName;
                        cryInspectMes[CryIndex].CryNGReason = CryNG.瑕疵过小.ToString();
                        cryInspectMes[CryIndex].Bin = baseParam.MethNGBin;
                        cryInspectMes[CryIndex].NGRegionColor = regionParam.RegionColor.ToArgb();
                        goto JudegeStatusEnd;
                    }
                }

                //判断比例
                //第四位 判断比例
                if ((judgeParam.JudgeMode & 0x08) != 0)
                {
                    if (cryInspectedInfo.DefectAreaRation > judgeParam.DefectRatioMax)
                    {
                        //判为NG
                        cryInspectMes[CryIndex].Result = false;
                        cryInspectMes[CryIndex].CryNGLoca = commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName;
                        cryInspectMes[CryIndex].CryNGReason = CryNG.瑕疵比例过大.ToString();
                        cryInspectMes[CryIndex].Bin = baseParam.MethNGBin;
                        cryInspectMes[CryIndex].NGRegionColor = regionParam.RegionColor.ToArgb();
                        goto JudegeStatusEnd;
                    }
                    if (cryInspectedInfo.DefectAreaRation < judgeParam.DefectRatioMin)
                    {
                        //判为NG
                        cryInspectMes[CryIndex].Result = false;
                        cryInspectMes[CryIndex].CryNGLoca = commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName;
                        cryInspectMes[CryIndex].CryNGReason = CryNG.瑕疵比例过小.ToString();
                        cryInspectMes[CryIndex].Bin = baseParam.MethNGBin;
                        cryInspectMes[CryIndex].NGRegionColor = regionParam.RegionColor.ToArgb();
                        goto JudegeStatusEnd;
                    }
                }

                //判断比例
                //第五位 判断个数
                if ((judgeParam.JudgeMode & 0x10) != 0)
                {
                    if (cryInspectedInfo.DefectNum > judgeParam.DefectNumMax)
                    {
                        //判为NG
                        cryInspectMes[CryIndex].Result = false;
                        cryInspectMes[CryIndex].CryNGLoca = commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName;
                        cryInspectMes[CryIndex].CryNGReason = CryNG.瑕疵数目过多.ToString();
                        cryInspectMes[CryIndex].Bin = baseParam.MethNGBin;
                        cryInspectMes[CryIndex].NGRegionColor = regionParam.RegionColor.ToArgb();
                        goto JudegeStatusEnd;
                    }
                    if (cryInspectedInfo.DefectNum < judgeParam.DefectNumMin)
                    {
                        //判为NG
                        cryInspectMes[CryIndex].Result = false;
                        cryInspectMes[CryIndex].CryNGLoca = commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName;
                        cryInspectMes[CryIndex].CryNGReason = CryNG.瑕疵数目过少.ToString();
                        cryInspectMes[CryIndex].Bin = baseParam.MethNGBin;
                        cryInspectMes[CryIndex].NGRegionColor = regionParam.RegionColor.ToArgb();
                        goto JudegeStatusEnd;
                    }
                }

                //判断比例
                //第六位 判断长度个数
                if ((judgeParam.JudgeMode & 0x20) != 0)
                {
                    if (cryInspectedInfo.DefectLengthErrorNum > judgeParam.DefectLengthNumMax)
                    {
                        //判为NG
                        cryInspectMes[CryIndex].Result = false;
                        cryInspectMes[CryIndex].CryNGLoca = commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName;
                        cryInspectMes[CryIndex].CryNGReason = CryNG.瑕疵长度异常数目过多.ToString();
                        cryInspectMes[CryIndex].Bin = baseParam.MethNGBin;
                        cryInspectMes[CryIndex].NGRegionColor = regionParam.RegionColor.ToArgb();
                        goto JudegeStatusEnd;
                    }
                    if (cryInspectedInfo.DefectLengthErrorNum < judgeParam.DefectLengthNumMin)
                    {
                        //判为NG
                        cryInspectMes[CryIndex].Result = false;
                        cryInspectMes[CryIndex].CryNGLoca = commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName;
                        cryInspectMes[CryIndex].CryNGReason = CryNG.瑕疵长度异常数目过少.ToString();
                        cryInspectMes[CryIndex].Bin = baseParam.MethNGBin;
                        cryInspectMes[CryIndex].NGRegionColor = regionParam.RegionColor.ToArgb();
                        goto JudegeStatusEnd;
                    }
                }
                //判断比例
                //第七位 判断最长度NG
                if ((judgeParam.JudgeMode & 0x40) != 0)
                {
                    if (cryInspectedInfo.DefectLengthErrorSerious > judgeParam.DefectSeriousLengthMax)
                    {
                        //判为NG
                        cryInspectMes[CryIndex].Result = false;
                        cryInspectMes[CryIndex].CryNGLoca = commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName;
                        cryInspectMes[CryIndex].CryNGReason = CryNG.瑕疵长度异常严重.ToString();
                        cryInspectMes[CryIndex].Bin = baseParam.MethNGBin;
                        cryInspectMes[CryIndex].NGRegionColor = regionParam.RegionColor.ToArgb();
                        goto JudegeStatusEnd;
                    }
                    if (cryInspectedInfo.DefectLengthErrorSerious < judgeParam.DefectSeriousLengthMin)
                    {
                        //判为NG
                        cryInspectMes[CryIndex].Result = false;
                        cryInspectMes[CryIndex].CryNGLoca = commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName;
                        cryInspectMes[CryIndex].CryNGReason = CryNG.瑕疵长度异常严重.ToString();
                        cryInspectMes[CryIndex].Bin = baseParam.MethNGBin;
                        cryInspectMes[CryIndex].NGRegionColor = regionParam.RegionColor.ToArgb();
                        goto JudegeStatusEnd;
                    }
                }
            }


        JudegeStatusEnd:;

        }

        /// <summary>
        /// 计算用来判断的数据
        /// </summary>
        /// <returns></returns>
        private InspectRunStatus CalJudgeMes(HObject defectRegion, int CryIndex, RegionParam regionParam, ref List<CryInspectMes> cryInspectMes, ref ThresholdCryInspectedInfo cryInspectedInfo, RunMode runMode)
        {
            HObject defectJudgeRegion;
            HObject tranRegion;

            HOperatorSet.GenEmptyObj(out defectJudgeRegion);
            HOperatorSet.GenEmptyObj(out tranRegion);

            HTuple regionNum = new HTuple(), JudegeNum = new HTuple();
            HTuple hv_Area = new HTuple(), hv_MaxArea = new HTuple(), hv_SumArea = new HTuple(), hv_AreaRation = new HTuple();
            HTuple hv_ScratchWidth = new HTuple(), hv_ScratchHeight = new HTuple(), hv_MaxScratchLength = new HTuple(), ScratchLengths = new HTuple();
            HTuple width = new HTuple(), height = new HTuple();
            HTuple scratchNum = new HTuple(), judgeTuple = new HTuple(), greaterIndex = new HTuple();



            tranRegion.Dispose();
            HOperatorSet.Connection(defectRegion, out tranRegion);
            int regionIndex = regionParam.RegionIndex;


            defectJudgeRegion.Dispose();
            if ((judgeParam.JudgeMode & 0x01) != 0)
            {
                HOperatorSet.SelectShape(tranRegion, out defectJudgeRegion, "area", "and", judgeParam.DefectFilterSizeMin, judgeParam.DefectFilterSizeMax);
            }
            else
            {
                defectJudgeRegion = tranRegion;
            }
            if (runMode == RunMode.单颗模式)
            {
                DefectRegion defectRegionData = cryInspectMes[CryIndex].defectRegions.Find(s => { return s.Name.Equals(regionParam.RegionName); });
                if (defectRegionData != null)
                {
                    defectRegionData.defectRegionInfos.Add(new DefectInfo(baseParam.MethName + "_滤除", defectJudgeRegion.Clone()));
                }
            }
            regionNum.Dispose();
            HOperatorSet.CountObj(defectJudgeRegion, out regionNum);
            if (regionNum > 0)
            {
                JudegeNum.Dispose();
                HOperatorSet.CountObj(defectJudgeRegion, out JudegeNum);
                hv_Area.Dispose();
                HOperatorSet.RegionFeatures(defectJudgeRegion, "area", out hv_Area);
                hv_MaxArea.Dispose();
                HOperatorSet.TupleMax(hv_Area, out hv_MaxArea);
                hv_SumArea.Dispose();
                HOperatorSet.TupleSum(hv_Area, out hv_SumArea);
                if (regionParam.IsUseClipRegion)
                {
                    //如果使用了切割区域，该区域的 标准大小就已经变了，需要重新计算
                    hv_AreaRation.Dispose();
                    HOperatorSet.TupleDiv(hv_SumArea, regionParam.clipRegionShapeParams[CryIndex].RegionStandArea, out hv_AreaRation);
                }
                else
                {
                    hv_AreaRation.Dispose();
                    HOperatorSet.TupleDiv(hv_SumArea, regionParam.RegionStandArea, out hv_AreaRation);
                }

                hv_AreaRation = hv_AreaRation * 100;
                //缺陷的划伤相关信息

                hv_ScratchWidth.Dispose();
                HOperatorSet.RegionFeatures(defectJudgeRegion, "width", out hv_ScratchWidth);
                hv_ScratchHeight.Dispose();
                HOperatorSet.RegionFeatures(defectJudgeRegion, "height", out hv_ScratchHeight);
                width.Dispose();
                HOperatorSet.TupleMult(hv_ScratchWidth, hv_ScratchWidth, out width);
                height.Dispose();
                HOperatorSet.TupleMult(hv_ScratchHeight, hv_ScratchHeight, out height);
                ScratchLengths.Dispose();
                HOperatorSet.TupleAdd(width, height, out ScratchLengths);
                HTuple ScratchLengthsTemp;
                HOperatorSet.TupleSqrt(ScratchLengths, out ScratchLengthsTemp);
                ScratchLengths.Dispose();
                ScratchLengths = ScratchLengthsTemp;
                scratchNum.Dispose();
                HOperatorSet.TupleLength(ScratchLengths, out scratchNum);
                if (scratchNum > 0)
                {
                    //第二位，长度滤除
                    if ((judgeParam.JudgeMode & 0x02) != 0)
                    {
                        judgeTuple.Dispose();
                        HOperatorSet.TupleGenConst(scratchNum, judgeParam.DefectStandLengthMin, out judgeTuple);
                        greaterIndex.Dispose();
                        HOperatorSet.TupleGreaterElem(ScratchLengths, judgeTuple, out greaterIndex);
                        HTuple ScratchLengthsTemp2;
                        HOperatorSet.TupleSelectMask(ScratchLengths, greaterIndex, out ScratchLengthsTemp2);
                        ScratchLengths.Dispose();
                        ScratchLengths = ScratchLengthsTemp2;
                        scratchNum.Dispose();
                        HOperatorSet.TupleLength(ScratchLengths, out scratchNum);
                        if (scratchNum > 0)
                        {
                            judgeTuple.Dispose();
                            HOperatorSet.TupleGenConst(scratchNum, judgeParam.DefectStandLengthMax, out judgeTuple);
                            greaterIndex.Dispose();
                            HOperatorSet.TupleLessElem(ScratchLengths, judgeTuple, out greaterIndex);
                            HTuple ScratchLengthsTemp3;
                            HOperatorSet.TupleSelectMask(ScratchLengths, greaterIndex, out ScratchLengthsTemp3);
                            ScratchLengths.Dispose();
                            ScratchLengths = ScratchLengthsTemp3;
                            scratchNum.Dispose();
                            HOperatorSet.TupleLength(ScratchLengths, out scratchNum);
                        }
                        else
                        {
                            scratchNum = 0;
                        }
                    }
                    if (scratchNum == 0)
                    {
                        hv_MaxScratchLength = 0;
                    }
                    else
                    {
                        hv_MaxScratchLength.Dispose();
                        HOperatorSet.TupleMax(ScratchLengths, out hv_MaxScratchLength);
                    }
                }
                else
                {
                    hv_MaxScratchLength = 0;
                }


                cryInspectedInfo.DefectAreaRation = hv_AreaRation.D;
                cryInspectedInfo.DefectMaxArea = hv_MaxArea.D;
                cryInspectedInfo.DefectNum = JudegeNum;
                cryInspectedInfo.DefectLengthErrorSerious = hv_MaxScratchLength.D;
                cryInspectedInfo.DefectLengthErrorNum = scratchNum;

                cryInspectMes[CryIndex].cryInspectedInfos.Add(cryInspectedInfo);
            }
            else
            {
                cryInspectMes[CryIndex].cryInspectedInfos.Add(cryInspectedInfo);
            }

            defectJudgeRegion.Dispose();
            tranRegion.Dispose();



            regionNum.Dispose();
            JudegeNum.Dispose();
            hv_Area.Dispose();
            hv_MaxArea.Dispose();
            hv_SumArea.Dispose();
            hv_AreaRation.Dispose();
            hv_ScratchWidth.Dispose();
            hv_ScratchHeight.Dispose();
            hv_MaxScratchLength.Dispose();
            ScratchLengths.Dispose();
            width.Dispose();
            height.Dispose();
            scratchNum.Dispose();
            judgeTuple.Dispose();
            greaterIndex.Dispose();


            return InspectRunStatus.检测正常;
        }



    }

    public class FindLineBaseParam : BaseParam
    {

    }
    public class FindLineInspectParam : InspectParam
    {
        public int FuctionMode { get; set; }

        public bool UzeZoom { get; set; } = false;

        public int ZoomSize { get; set; } = 1;

        public int ScanSize { get; set; }
        public ImageType inspectImageType { get; set; }
        public int LineWidth { get; set; }
        public int GrayValueArea { get; set; }
    }

    public class FindLineJudgeParam : JudgeParam
    {
        /// <summary>
        /// 判断开启
        /// </summary>
        public int JudgeMode { get; set; }


        /// <summary>
        /// 瑕疵滤除大小
        /// </summary>
        public double DefectFilterSizeMin { get; set; } = 9;

        /// <summary>
        /// 瑕疵滤除大小
        /// </summary>
        public double DefectFilterSizeMax { get; set; } = 9999999999;

        /// <summary>
        /// 瑕疵最小面积
        /// </summary>
        public double DefectMinSize { get; set; } = 0;

        /// <summary>
        /// 瑕疵最大面积
        /// </summary>
        public double DefectMaxSize { get; set; } = 200;

        /// <summary>
        /// 瑕疵最大比例
        /// </summary>
        public double DefectRatioMax { get; set; } = 10;

        /// <summary>
        /// 瑕疵最小比例
        /// </summary>
        public double DefectRatioMin { get; set; } = 0;

        /// <summary>
        /// 瑕疵最少数目
        /// </summary>
        public double DefectNumMin { get; set; } = 5;

        /// <summary>
        /// 瑕疵最多数目
        /// </summary>
        public double DefectNumMax { get; set; } = 0;



        /// <summary>
        /// 瑕疵严重长度
        /// </summary>
        public double DefectSeriousLengthMax { get; set; }

        /// <summary>
        /// 瑕疵严重长度
        /// </summary>
        public double DefectSeriousLengthMin { get; set; }

        /// <summary>
        /// 瑕疵长度NG数目最少
        /// </summary>
        public double DefectLengthNumMin { get; set; }

        /// <summary>
        /// 瑕疵长度NG数目最多
        /// </summary>
        public double DefectLengthNumMax { get; set; }


        /// <summary>
        /// 瑕疵标准长度
        /// </summary>
        public double DefectStandLengthMin { get; set; }
        /// <summary>
        /// 瑕疵标准长度
        /// </summary>
        public double DefectStandLengthMax { get; set; }
        /// <summary>
        /// 该区域的标准大小
        /// </summary>
        public double StandardAreaSize { get; set; }
    }

    /// <summary>
    /// 存储该区域的异常信息
    /// </summary>
    public class FindLineCryInspectedInfo : CryInspectedInfo
    {
        public FindLineCryInspectedInfo(string regionName, string methsName, InspectMethType inspectMethType) : base(regionName, methsName, inspectMethType)
        {

        }

        public Color RegionColor;

        /// <summary>
        /// 瑕疵严重异常长度
        /// </summary>
        public double DefectLengthErrorSerious = 0;

        /// <summary>
        /// 瑕疵长度异常数目
        /// </summary>
        public double DefectLengthErrorNum = 0;

        /// <summary>
        /// 最大瑕疵面积
        /// </summary>
        public double DefectMaxArea = 0;

        /// <summary>
        /// 瑕疵数量
        /// </summary>
        public int DefectNum = 0;

        /// <summary>
        /// 瑕疵面积占该区域的比例
        /// </summary>
        public double DefectAreaRation = 0;


    }
}
