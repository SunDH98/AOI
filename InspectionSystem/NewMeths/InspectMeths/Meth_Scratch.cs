using HalconDotNet;
using InspectionSystem.InspectMeths;
using InspectionSystem.MatchMeths;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace InspectionSystem.InspectMeths
{
    //划痕算法
    class Meth_Scratch : Re_Threshold, ICOTInspectMeth
    {
        public Meth_Scratch(string regionDir, string methName) : base(regionDir, methName, InspectMethType.阈值划痕检测)
        {
            try
            {
                InspectParamFilePath = regionDir + "\\" + InspectMethType.阈值划痕检测 + "_" + methName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = regionDir + "\\" + InspectMethType.阈值划痕检测 + "_" + methName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = regionDir + "\\" + InspectMethType.阈值划痕检测 + "_" + methName + "\\" + "BaseParam.xml";
            
                if (InitParam())
                {
                    baseParam.MethType = InspectMethType.阈值划痕检测;
                    baseParam.MethName = methName;
                    initStatus = InitStatus.初始化完成;
                }
                else
                {
                    baseParam.MethType = InspectMethType.阈值划痕检测;
                    baseParam.MethName = methName;
                }

            }
            catch (Exception ex)
            {
                initStatus = InitStatus.检测方法初始化异常;

                Log.Error("方法:" + InspectMethType.断线检测.ToString() + "_" + methName + "初始化失败");
                Log.Exception(ex);

            }

        }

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

        public ScratchBaseParam baseParam = new ScratchBaseParam();
        public ScratchInspectParam inspectParam = new ScratchInspectParam();
        public ScratchJudgeParam judgeParam = new ScratchJudgeParam();

 

        public InitStatus initStatus;
        public void DisposeData()
        {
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
        public override bool InitParam()
        {
            try
            {
                if (!base.InitParam())
                {
                    initStatus = InitStatus.方法检测参数文件不存在;
                    return false;
                }

                XmlSerializer xsInspect = new XmlSerializer(typeof(ScratchInspectParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(ScratchBaseParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(ScratchJudgeParam));
                if (!Directory.Exists(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\"))))
                {
                    Directory.CreateDirectory(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\")));
                }
                if (File.Exists(InspectParamFilePath))
                {
                    using (Stream stream = new FileStream(InspectParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        inspectParam = xsInspect.Deserialize(stream) as ScratchInspectParam;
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
                        judgeParam = xsJudge.Deserialize(stream) as ScratchJudgeParam;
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
                        baseParam = xsBase.Deserialize(stream) as ScratchBaseParam;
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
                Log.Error("方法参数初始化异常");
                Log.Exception(ex);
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
                    if (inspectParam is ScratchInspectParam)
                    {
                        this.inspectParam = inspectParam as ScratchInspectParam;
                    }
                }
                if (judgeParam != null)
                {
                    if (judgeParam is ScratchJudgeParam)
                    {
                        this.judgeParam = judgeParam as ScratchJudgeParam;
                    }
                }
                if (baseParam != null)
                {
                    if (baseParam is BreakLineBaseParam)
                    {
                        this.baseParam = baseParam as ScratchBaseParam;
                    }
                }

                XmlSerializer xsInspect = new XmlSerializer(typeof(ScratchInspectParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(ScratchJudgeParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(ScratchBaseParam));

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


        public bool StartColorInspect(List<HObject> img, MatchResult matchResult, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode)
        {
            Inspect(img, matchResult, regionParam, ref inspectResult, ref cryInspectMes, ref commonDatas, runMode);
            return true;
        }
        public bool UpdateInspectMethPath(string newRegionPath)
        {
            try
            {
                InspectParamFilePath = newRegionPath + "\\" + InspectMethType.阈值划痕检测 + "_" + baseParam.MethName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = newRegionPath + "\\" + InspectMethType.阈值划痕检测 + "_" + baseParam.MethName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = newRegionPath + "\\" + InspectMethType.阈值划痕检测 + "_" + baseParam.MethName + "\\" + "BaseParam.xml";
                return true;
            }
            catch (Exception ex)
            {

                Log.Error("方法:" + InspectMethType.阈值划痕检测 + "_" + baseParam.MethName + "更新路径异常");
                Log.Exception(ex);

                return false;
            }
        }
        /// <summary>
        /// 运行
        /// </summary>
        /// <param name="img"></param>
        /// <param name="regionParam"></param>
        /// <param name="inspectResult"></param>
        /// <param name="runMode"></param>
        private void Inspect(List<HObject> imgs, MatchResult matchResult, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode)//待编写算法
        {
          
            //有没有开启划痕检测
            if ((inspectParam.FuctionMode & 0x01) != 0)
            {
                DateTime dateTime1 = DateTime.Now;
                ScratchInspectedInfo InspectedInfo;
                //存储检测方法获取到的阶段瑕疵区域
                DefectMethInfo defectMethInfo;

                HObject LineRegionXLD;
                HObject unionLineRegionXLD;
                HObject selectRegion;
                HObject lineRegion;
                HObject tranRegion;
                HObject tranRegion2;

                HTuple xldNum = new HTuple();
                HTuple row = new HTuple();
                HTuple col = new HTuple();
                HTuple area = new HTuple();
                HTuple maxArea = new HTuple();

                HOperatorSet.GenEmptyObj(out LineRegionXLD);
                HOperatorSet.GenEmptyObj(out unionLineRegionXLD);
                HOperatorSet.GenEmptyObj(out selectRegion);
                HOperatorSet.GenEmptyObj(out lineRegion);
                HOperatorSet.GenEmptyObj(out tranRegion);
                HOperatorSet.GenEmptyObj(out tranRegion2);

                try
                {
                    LineRegionXLD.Dispose();
                    HOperatorSet.LinesGauss(imgs[inspectParam.mImgType], out LineRegionXLD, inspectParam.Sigma, inspectParam.Low, inspectParam.High, inspectParam.GetLinePolarity, "false", "bar-shaped", "false");

                    unionLineRegionXLD.Dispose();
                    HOperatorSet.SelectShapeXld(LineRegionXLD, out unionLineRegionXLD, "contlength", "and", inspectParam.Minlength, 99999999999999);
                    tranRegion2.Dispose();
                    HOperatorSet.UnionAdjacentContoursXld(unionLineRegionXLD, out tranRegion2, 10, 1, "attr_keep");

                    xldNum.Dispose();
                    HOperatorSet.CountObj(tranRegion2, out xldNum);
                    for (int i = 0; i < xldNum; i++)
                    {
                        selectRegion.Dispose();
                        HOperatorSet.SelectObj(tranRegion2, out selectRegion, i + 1);
                        row.Dispose(); col.Dispose();
                        HOperatorSet.GetContourXld(selectRegion, out row, out col);
                        tranRegion.Dispose();
                        HOperatorSet.GenRegionPolygon(out tranRegion, row, col);
                        HObject tran;
                        HOperatorSet.Union2(lineRegion, tranRegion, out tran);
                        lineRegion.Dispose();
                        lineRegion = tran;
                    }

                }
                catch (Exception ex)
                {
                    for (int i = 0; i < cryInspectMes.Count; i++)
                    {
                        cryInspectMes[i].CryNGMes.Add(new CryNGMes(
                        commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_" + ex.ToString(),
                        "999",
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType));

                        Log.Error(CryNG.检测过程异常.ToString() + ":" + commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
                        Log.Exception(ex);
                    }
                }


                for (int i = 0; i < cryInspectMes.Count; i++)
                {
                    InspectedInfo = new ScratchInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType);
                    defectMethInfo = new DefectMethInfo(baseParam.MethName);//存储检测方法获取到的阶段瑕疵区域
                    if (runMode==RunMode.单颗模式)
                    {
                        defectMethInfo.defectInfos.Add(new DefectInfo("提取出划痕", LineRegionXLD.Clone()));
                        defectMethInfo.defectInfos.Add(new DefectInfo("划痕连接", unionLineRegionXLD.Clone()));
                    }
                    selectRegion.Dispose();
                    HOperatorSet.Intersection(lineRegion, cryInspectMes[i].AffineRegion, out selectRegion);
                    if (runMode == RunMode.单颗模式)
                    {
                        defectMethInfo.defectInfos.Add(new DefectInfo("晶粒划痕", selectRegion.Clone()));
                    }
                    tranRegion.Dispose();
                    HOperatorSet.Connection(selectRegion, out tranRegion);
                    tranRegion2.Dispose();
                    HOperatorSet.SelectShape(tranRegion, out tranRegion2, "area", "and", inspectParam.minScratchLength, 999999999999);
                    if (runMode == RunMode.单颗模式)
                    {
                        defectMethInfo.defectInfos.Add(new DefectInfo("划痕", tranRegion2.Clone()));
                    }
                    xldNum.Dispose();
                    HOperatorSet.CountObj(tranRegion2, out xldNum);
                    InspectedInfo.ScratchNum = xldNum;
                    area.Dispose();row.Dispose();col.Dispose();
                    HOperatorSet.AreaCenter(tranRegion2, out area, out row, out col);
                    if (area.Length>0)
                    {
                        maxArea.Dispose();
                        HOperatorSet.TupleMax(area, out maxArea);
                        InspectedInfo.ScratchLength = maxArea;
                    }
                    else
                    {
                        InspectedInfo.ScratchLength = 0;
                    }
                    cryInspectMes[i].cryInspectedInfos.Add(InspectedInfo);
                    if (runMode == RunMode.单颗模式)
                    {
                        DefectRegion defectRegion = cryInspectMes[i].defectRegions.Find(s => { return s.Name.Equals(regionParam.RegionName); });
                        if (defectRegion != null)
                        {
                            defectRegion.methInspectInfos.Add(defectMethInfo);
                        }
                    }
                    #region 瑕疵判断
                    //长度判断
                    if ((judgeParam.JudgeMode & 0x01) != 0)
                    {
                        if (judgeParam.JudgeDefectArea)
                        {
                            if (InspectedInfo.ScratchLength > judgeParam.LineLengthMin && InspectedInfo.ScratchLength < judgeParam.LineLengthMax)
                            {
                                cryInspectMes[i].CryNGMes.Add(new CryNGMes(
                                commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                CryNG.划痕长度在设定范围内.ToString(),
                                baseParam.MethNGBin,
                                regionParam.RegionColor.ToArgb(),
                                commonDatas.CurrentResultDataType));
                                goto JudegeStatusEnd;
                            }
                        }
                        else
                        {
                            if (InspectedInfo.ScratchLength > judgeParam.LineLengthMax)
                            {
                                cryInspectMes[i].CryNGMes.Add(new CryNGMes(
                                commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                CryNG.划痕长度过长.ToString(),
                                baseParam.MethNGBin,
                                regionParam.RegionColor.ToArgb(),
                                commonDatas.CurrentResultDataType));
                                goto JudegeStatusEnd;
                            }
                            if (InspectedInfo.ScratchLength < judgeParam.LineLengthMin)
                            {
                                cryInspectMes[i].CryNGMes.Add(new CryNGMes(
                                commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                CryNG.划痕长度过短.ToString(),
                                baseParam.MethNGBin,
                                regionParam.RegionColor.ToArgb(),
                                commonDatas.CurrentResultDataType));
                                goto JudegeStatusEnd;
                            }
                        }
                      
                    }
                    //数目判断
                    if ((judgeParam.JudgeMode & 0x02) != 0)
                    {
                        if (judgeParam.JudgeDefectArea)
                        {
                            if (InspectedInfo.ScratchNum > judgeParam.LineScratchPointNumMin && InspectedInfo.ScratchNum < judgeParam.LineScratchPointNumMax)
                            {
                                cryInspectMes[i].CryNGMes.Add(new CryNGMes(
                                commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                CryNG.划痕数目在设定范围内.ToString(),
                                baseParam.MethNGBin,
                                regionParam.RegionColor.ToArgb(),
                                commonDatas.CurrentResultDataType));
                                goto JudegeStatusEnd;
                            }
                        }
                        else
                        {
                            if (InspectedInfo.ScratchNum > judgeParam.LineScratchPointNumMax)
                            {
                                cryInspectMes[i].CryNGMes.Add(new CryNGMes(
                                commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                CryNG.划痕数目过多.ToString(),
                                baseParam.MethNGBin,
                                regionParam.RegionColor.ToArgb(),
                                commonDatas.CurrentResultDataType));
                                goto JudegeStatusEnd;
                            }
                            if (InspectedInfo.ScratchNum < judgeParam.LineScratchPointNumMin)
                            {
                                cryInspectMes[i].CryNGMes.Add(new CryNGMes(
                                commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                CryNG.划痕数目过少.ToString(),
                                baseParam.MethNGBin,
                                regionParam.RegionColor.ToArgb(),
                                commonDatas.CurrentResultDataType));
                                goto JudegeStatusEnd;
                            }
                        }
                    }
                JudegeStatusEnd:;
                    #endregion
                }

                LineRegionXLD.Dispose();
                unionLineRegionXLD.Dispose();
                selectRegion.Dispose();
                lineRegion.Dispose();
                tranRegion.Dispose();
                tranRegion2.Dispose();

                xldNum.Dispose();
                row.Dispose();
                col.Dispose();
                area.Dispose();
                maxArea.Dispose();

                inspectResult.StageTime.Add(baseParam.MethName + ":" + (DateTime.Now - dateTime1).TotalMilliseconds.ToString("f3"));
            }
        }

        

        public bool GetMethAnalyzeShowMes(out string analyzeMes, out string workMes, out string classFlag)
        {
            analyzeMes = "";
            workMes = "";
            classFlag = judgeParam.ClassFlag;
            try
            {
                switch ((ScratchAnalyzeType)judgeParam.AnalyzeType)
                {
                    case ScratchAnalyzeType.划痕数目:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.LineScratchPointNumMin, judgeParam.LineScratchPointNumMax);
                        break;
                    case ScratchAnalyzeType.划痕长度:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.LineLengthMin, judgeParam.LineLengthMax);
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

        public void StartDieInspect(HObject region, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode, List<HObject> imgs = null)
        {
            throw new NotImplementedException();
        }
    }
    public class ScratchBaseParam : BaseParam
    {

    }

    public class ScratchInspectParam : InspectParam
    {
        public int FuctionMode = 0;

        public int mImgType = 0;
        [XmlIgnore]
        [CategoryAttribute("检测参数"), DisplayName("图像通道")]
        public ImageType ImgType
        {
            get { return (ImageType)mImgType; }
            set { mImgType = (int)value; }
        }
        [CategoryAttribute("1.划痕提取参数"), DisplayName("图像通道")]
        public double Sigma { get; set; } = 0;
        [CategoryAttribute("1.划痕提取参数"), DisplayName("Low")]
        public double Low { get; set; } = 0;
        [CategoryAttribute("1.划痕提取参数"), DisplayName("High")]
        public double High { get; set; } = 0;
        [CategoryAttribute("1.划痕提取参数"), DisplayName("极性")]
        public string GetLinePolarity { get; set; } = "dark";
        [CategoryAttribute("1.划痕提取参数"), DisplayName("提取线条长度过滤")]
        public double Minlength { get; set; } = 0;



        [CategoryAttribute("划痕过滤参数"), DisplayName("最小划痕长度")]
        public double minScratchLength { get; set; } = 0;


    }

    public class ScratchJudgeParam : JudgeParam
    {
        public int JudgeMode { get; set; }


        public double LineLengthMax = 110;

        public double LineLengthMin = 99;

        public double LineScratchPointNumMax = 5;

        public double LineScratchPointNumMin = 0;
    
    }

    public class ScratchInspectedInfo : CryInspectedInfo
    {
        public ScratchInspectedInfo(string dieTypeName,string dieName,string regionName, string methName, InspectMethType inspectMethType) : base(dieTypeName,dieName, regionName, methName, inspectMethType)
        {

        }


        /// <summary>
        /// 划痕的长度
        /// </summary>
        [DisplayName("划痕长度")]
        public double ScratchLength { get; set; } = 0;

        /// <summary>
        /// 划痕的个数
        /// </summary>
        [DisplayName("划痕个数")]
        public double ScratchNum { get; set; } = 0;


    }
}
