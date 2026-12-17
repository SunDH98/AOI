using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using HalconDotNet;
using System.Diagnostics;
using System.Collections;
using System.Drawing;
using System.ComponentModel;
using System.Reflection;

namespace InspectionSystem
{
    // 获取自定义属性的扩展方法
    public static class EnumExtensions
    {
        public static string GetDescription(this Enum value)
        {
            var field = value.GetType().GetField(value.ToString());
            var attribute = field?.GetCustomAttribute<DescriptionAttribute>();
            return attribute?.Description ?? value.ToString();
        }
    }

  
    #region 枚举定义
    public enum JudgeAndOrType
    {
        范围外异常,
        范围内异常,

    }
    public enum InspectPlatType
    {
        正检,
    }
    public enum InspectMode
    {
        单晶元,
        复合晶元
    }
    public enum RunMode
    {
        自动模式,
        手动模式,
        测试模式,
        单颗模式,
    }
    public enum InspectRunStatus
    {
        检测正常,
        手动测试异常,
        检测图像为空,
        未设定定位项,
        定位项名称不存在,
        定位失败,
        中值滤波异常,
        图像切除异常,
        卡通图内缩异常,
        Gain值计算异常,
        阈值瑕疵判定异常,
        阈值瑕疵数据计算异常,
        瑕疵优先级分配失败
    }
    public enum PolarityType
    {
        亮=1,
        暗=2
    }

    public enum CryNG
    {
        晶粒正常,
        瑕疵过小,
        瑕疵过大,
        瑕疵比例过小,
        瑕疵比例过大,
        瑕疵数目过少,
        瑕疵数目过多,
        瑕疵长度异常严重,
        瑕疵长度异常数目过少,
        瑕疵长度异常数目过多,
        瑕疵最小圆度值过小,
        瑕疵最小圆度值过大,
        瑕疵空洞数过少,
        瑕疵空洞数过多,
        瑕疵密集占比值过少,
        瑕疵密集占比值过多,
        断开数目过少,
        断开数目过多,
        断开数目在设定范围内,
        断线百分比长度过短,
        断线百分比长度过长,
        断线百分比长度在设定范围内,
        瑕疵总断开长度过短,
        瑕疵总断开长度过长,
        瑕疵总断开长度在设定范围内,
        瑕疵最大断开长度过短,
        瑕疵最大断开长度过长,
        瑕疵最大断开长度在设定范围内,
        磊缺面积过小,
        磊缺面积过大,
        磊缺面积在设定范围内,
        磊缺数量过少,
        磊缺数量过多,
        磊缺数量在设定范围内,
        多晶高度异常,
        多晶高度在设定范围内,
        多晶宽度异常,
        多晶宽度在设定范围内,
        完整性检测数目过多,
        完整性检测数目过少,
        完整性检测数目在设定范围内,
        完整性检测面积过多,
        完整性检测面积过少,
        完整性检测面积在设定范围内,
        完整性检测面积比例过多,
        完整性检测面积比例过少,
        完整性检测面积比例在设定范围内,
        区域阶段异常,
        检测过程异常,
        二次区域比例过大,
        二次区域比例过小,
        边缘距离比例过大,
        边缘距离比例过小,
        边缘距离比例在设定范围内,
        环半径过大,
        环半径过小,
        环半径在设定范围内,
        环不存在,
        环长度过大,
        环长度过小,
        环长度在设定范围内,
        环断开数目过多,
        环断开数目过少,
        环断开数目在设定范围内,
        崩边严重,
        最大崩边面积过大,
        最大崩边面积过小,
        最大崩边面积在设定范围内,
        崩边数目过多,
        崩边数目过少,
        崩边数目在设定范围内,
        区域切割提取不到区域,
        测量距离过长,
        测量距离过短,
        测量距离在设定范围内,
        拟合距离过长,
        拟合距离过短,
        拟合距离在设定范围内,
        划痕长度,
        划痕数目,
        划痕有瑕疵,
        行偏移过大,
        行偏移过小,
        行偏移在设定范围内,
        列偏移过大,
        列偏移过小,
        列偏移在设定范围内,
        角度相对于模板偏移过大,
        角度相对于模板偏移在设定范围内,
        角度相对于图片晶体均值偏移过大,
        角度相对于图片晶体均值偏移在设定范围内,
        AI检测目标数目过少,
        AI检测目标数目过多,
        AI检测目标数目在设定范围内,
        AI检测出现特定瑕疵,
        缺陷外接矩形长过低,
        缺陷外接矩形长过高,
        缺陷外接矩形宽过低,
        缺陷外接矩形宽过高,
        缺陷长宽比过低,
        缺陷长宽比过高,
        边缘重合比例过大,
        边缘重合比例过小,
        边缘重合比例在设定范围内,
        边缘线角度比例过大,
        边缘线角度比例过小,
        边缘线角度比例在设定范围内,
        缺陷外接矩形长和宽异常,
        缺陷外接矩形长异常,
        缺陷外接矩形宽异常,
        瑕疵密集度过小,
        瑕疵密集度过大,
        瑕疵大小在设定范围内,
        瑕疵比例在设定范围内,
        瑕疵数目在设定范围内,
        瑕疵长度异常数目在设定范围内,
        瑕疵长度异常严重在设定范围内,
        瑕疵圆度值在设定范围内,
        瑕疵空洞数在设定范围内,
        瑕疵密集度在设定范围内,
        缺陷外接矩形长在设定范围内,
        缺陷外接矩形宽在设定范围内,
        缺陷长宽比在设定范围内,
        划痕长度在设定范围内,
        划痕长度过长,
        划痕长度过短,
        划痕数目在设定范围内,
        划痕数目过多,
        划痕数目过少,
        区域断开数目过少,
        区域断开数目过多,
        断线总断开长度过长,
        断线总断开长度过短,
        最大断开长度过长,
        最大断开长度过短,
        边缘转折点数目过多,
        边缘转折点数目过少,
        边缘波动区域数目过多,
        边缘波动区域数目过少,
        边缘最大异常幅度过大,
        边缘最大异常幅度过小,
        边缘波动区域长度过长,
        边缘波动区域长度过短,


    }
    public enum InspectMethType
    {
        [Description("基础方法")]
        断线检测,
        [Description("基础方法")]
        区域闭合检测,
        [Description("基础方法")]
        阈值瑕疵检测,
        [Description("基础方法")]
        阈值磊缺检测,
        [Description("基础方法")]
        多晶检测,
        [Description("基础方法")]
        色差检测,
        [Description("基础方法")]
        深度AI瑕疵检测,

        [Description("特殊方法")]
        测量检测,
        [Description("特殊方法")]
        拟合线圆环检测,
        [Description("特殊方法")]
        检测区域分割,

        [Description("验证方法")]
        完整性检测,
        [Description("验证方法")]
        大小边检测,
        [Description("验证方法")]
        崩边检测,
        [Description("验证方法")]
        晶粒偏移检测,
        [Description("验证方法")]
        边缘检测,
        [Description("验证方法")]
        瑕疵断开检测,
     

    }
    public enum InitStatus
    {
        初始化完成,

        检测台目标文件不存在,
        检测项未进行匹配参数设置,
        检测项定位参数文件不存在,
        检测项定位部分未创建,
        检测区域未进行定义,
        
        检测项参数文件不存在,
        检测项卡通图区域文件不存在,
        检测区域参数文件不存在,

        检测台初始化异常,
        检测项初始化异常,
        检测区域初始化异常,
        检测类型Die初始化异常,
        检测方法初始化异常,
        检测项定位部分初始化异常,

        差异模板参数文件不存在,
        差异模板初始化异常,
        差异模板未创建,
        AI模型参数文件不存在,

        方法检测参数文件不存在,
        方法基础参数文件不存在,
        方法判断参数文件不存在,
        区域切割方法所需区域未定义或文件不存在
    }
    public enum ImageType
    {
        原图 = 0,
        红 = 1,
        绿 = 2,
        蓝 = 3,
        黑白 = 4,
    }
    public enum ResultDataType
    {
        正面,
        背面,
    }
    #region 检测方法分析类枚举
 
    
 
 
    public enum ChipOffsetAnalyzeType
    {
        行偏移,
        列偏移,
        角度偏移_相对于模板,
        角度偏移值_相对于图片晶体均值,
    }
   
  
    public enum LineThresholdAnalyzeType
    {
        瑕疵滤除大小,
        长度滤除大小,
        瑕疵大小,
        瑕疵比例大小,
        瑕疵数目,
        瑕疵长度异常数目,
        瑕疵长度严重异常,
        瑕疵最小圆度范围,
        瑕疵最多空洞数范围,
        瑕疵密集占比范围,
    }
   
    public enum CircleRingAnalyzeType
    {
        环大小,
        环长度,
        环断开数,
    }
 
    public enum ThinkLineAnalyzeType
    {
        瑕疵滤除大小,
        长度滤除大小,
        瑕疵大小,
        瑕疵比例大小,
        瑕疵数目,
        瑕疵长度异常数目,
        瑕疵长度严重异常,
    }
  
   
    public enum ScratchAnalyzeType
    {
        划痕长度,
        划痕数目,
    }

    
    public enum Grainoutburst
    {
        瑕疵滤除大小,
        瑕疵面积,
        瑕疵外接矩形长,
        瑕疵外接矩形宽,

    }
 
    #endregion
    #endregion

    public class VisionInspectPlat
    {
        public static bool MuiltFuction = false;

        /// <summary>
        /// 创建一个检测台
        /// </summary>
        /// <param name="inspectPlatPath">参数档主路径</param>
        /// <param name="inspectPlatName">配方名称</param>
        /// <param name="inspectPlatType">检测台类型</param>
        /// <param name="InspectNum">有几道检测项，对应有几道光控，检测项数量应小于等于光控数量</param>
        public VisionInspectPlat(string inspectPlatPath, string inspectPlatName, InspectPlatType inspectPlatType)
        {
            try
            {
                InspectPlatBasePath = inspectPlatPath;
                InspectPlatPath = inspectPlatPath + "\\" + inspectPlatName + "\\Products\\" + inspectPlatType.ToString() + "\\";
                InspectPlatName = inspectPlatName;
                HOperatorSet.SetSystem("clip_region", "false");
                InitParam();
                inspectPlatParam.InspectPlatType = inspectPlatType;
          
                platConfig = InspectPlatConfig.Load();
            }
            catch (Exception ex)
            {
                initStatus = InitStatus.检测台初始化异常;
                Log.Error(inspectPlatType + InspectPlatName + "初始化失败");
                Log.Exception(ex);
            }

        }


        /// <summary>
        /// 检测时间
        /// </summary>
        public Stopwatch SW_time = new Stopwatch();
        /// <summary>
        /// 检测时间
        /// </summary>
        public Stopwatch SW_timeFuction = new Stopwatch();

        /// <summary>
        /// 一个COTInspect对象负责一道光检测,检测方法都放里面//默认三道光
        /// </summary>
        public List<VisionInspectItem> InspectItems = new List<VisionInspectItem>();


        /// <summary>
        /// 档案基础路径
        /// </summary>
        public string InspectPlatBasePath = "C:\\Products";
        /// <summary>
        /// 检测台路径         确认检测台路径，应该先传入 基本路径+产品档案名 的路径
        /// </summary>
        public string InspectPlatPath = "C:\\Products";

        /// <summary>
        /// 检测台名称,对应产品档
        /// </summary>
        public string InspectPlatName = "1031X";

        /// <summary>
        /// 检测台参数文件名称
        /// </summary>
        public string PlatParamName = "PlatParam.xml";

        /// <summary>
        /// 检测台参数
        /// </summary>
        public InspectPlatParam inspectPlatParam = new InspectPlatParam();


        /// <summary>
        /// 总匹配方法对象
        /// </summary>
        [XmlIgnore]
        public List<MatchMeths.MatchItem> globalMatchMeths = new List<MatchMeths.MatchItem>();




        /// <summary>
        /// 检测台参数
        /// </summary>
        public InspectPlatConfig platConfig = new InspectPlatConfig();

        /// <summary>
        /// 初始化时状态
        /// </summary>
        public InitStatus initStatus;

        /// <summary>
        /// 整个初始化是否成功，能否进行正常检测使用
        /// </summary>
        public bool isInitSuccessful;

        #region 检测方法
    
        /// <summary>
        /// 进行手动测试，即不共用一个inspectResult检测结果，并且手动测试返回每一道光的检测数据
        /// </summary>
        /// <param name="imgs"></param>
        /// <param name="matchResult"></param>
        /// <param name="inspectResult">返回每一道光的检测结果集合，根据检测项名称进行获取</param>
        /// <returns></returns>
        public InspectRunStatus StartManualInspect(List<HObject> imgs, out MatchMeths.MatchResultCol matchResultCol, out List<InspectResult> inspectResults)
        {
            inspectResults = new List<InspectResult>();
            matchResultCol = new MatchMeths.MatchResultCol();
            try
            {
                string mathchMes;
                DateTime dateTime = DateTime.Now;

                CommonDatas commonDatas = new CommonDatas();
                commonDatas.PixelSize = platConfig.PixelSize;
                commonDatas.mAnalyzeUnit = (InspectPlatConfig.AnalyzeUnit)platConfig.mAnalyzeUnit;
                commonDatas.CurrentInspectPlatType = inspectPlatParam.InspectPlatType.ToString();
                commonDatas.CurPlatRecipeName = InspectPlatName;
                InspectRunStatus status = StartMatch(imgs, out matchResultCol, out mathchMes);
                //检测过程里的公共数据
                if (status == InspectRunStatus.检测正常)
                {
                    //根据匹配的个数生成对应个数
                    for (int i = 0; i < matchResultCol.CryInspectPoints.Count; i++)
                    {
                        commonDatas.cryCommonDatas.Add(new CryCommonData());
                    }


                    for (int index = 0; index < InspectItems.Count; index++)
                    {
                        //该检测项有没有进行检测
                        if (InspectItems[index].inspectItemParam.UseToInspect)
                        {
                            InspectResult inspectResult = new InspectResult();
                            inspectResult.InspectItemName = InspectItems[index].InspectItemName;
                            //根据匹配晶粒生成对应单个晶粒的信息采集
                            CryInspectMes cryInspectMes;
                            int okCryColor = platConfig.OKCryColor.ToArgb();
                            for (int i = 0; i < matchResultCol.CryInspectPoints.Count; i++)
                            {
                                cryInspectMes = new CryInspectMes();
                                cryInspectMes.SetCryInspectPoint(matchResultCol.CryInspectPoints[i]);
                                cryInspectMes.NGRegionColor = okCryColor;//设置默认OK的颜色
                              
                                inspectResult.CryInspectMes.Add(cryInspectMes);
                            }
                            InspectItemTime itemTime = new InspectItemTime(InspectItems[index].InspectItemName);
                            inspectResult.InspectItemTimes.Add(itemTime);
                            dateTime = DateTime.Now;
                            //设置当前运行检测项
                            commonDatas.CurrentInspectItemName = InspectItems[index].InspectItemName;
                            commonDatas.CurrentLightIndex = index;
                            commonDatas.CurrentInspectItemIndex = 0;
                            //输入的图像应该是对应光的图像
                            InspectItems[index].StartDieItemInspect(imgs[index], ref inspectResult, ref commonDatas, RunMode.测试模式);

                            itemTime.SetTime();
                      
                            
                            inspectResult.InspectItemTime = (DateTime.Now - dateTime).TotalMilliseconds.ToString("f3");
                            inspectResults.Add(inspectResult);
                        }
                    }
               
                    InspectResult result = inspectResults.First();
                    for (int a = 0; a < result.CryInspectMes.Count; a++)
                    {
                        try
                        {
                            for (int i = 1; i < inspectResults.Count; i++)
                            {
                                result.CryInspectMes[a].AppendNGMes(inspectResults[i].CryInspectMes[a].CryNGItemResults);
                            }
                            if (result.CryInspectMes[a].CryNGItemResults.Count > 0)
                            {
                                inspectPlatParam.methPriorityManager.JudegCryResult(result.CryInspectMes[a]);
                            }
                        }
                        catch (Exception ex)
                        {
                            status = InspectRunStatus.瑕疵优先级分配失败;
                        }
                        if (status== InspectRunStatus.检测正常)
                        {
                            for (int b = 1; b < inspectResults.Count; b++)
                            {
                                inspectResults[b].CryInspectMes[a].CryNGMes = result.CryInspectMes[a].CryNGMes;
                                inspectResults[b].CryInspectMes[a].SortCryNGMes = result.CryInspectMes[a].SortCryNGMes;
                                inspectResults[b].CryInspectMes[a].Result = result.CryInspectMes[a].Result;
                                inspectResults[b].CryInspectMes[a].Bin = result.CryInspectMes[a].Bin;
                                inspectResults[b].CryInspectMes[a].NGRegionColor = result.CryInspectMes[a].NGRegionColor;
                                inspectResults[b].CryInspectMes[a].CryNGLoca = result.CryInspectMes[a].CryNGLoca;
                                inspectResults[b].CryInspectMes[a].CryNGReason = result.CryInspectMes[a].CryNGReason;
                            }
                        }
                    }
                }
                commonDatas.DisposeData();
                return status;
            }
            catch (Exception ex)
            {
                Log.Error(InspectRunStatus.手动测试异常.ToString());
                Log.Exception(ex);

                return InspectRunStatus.手动测试异常;
            }
        }

        /// <summary>
        /// 单晶粒检测,不进行匹配，用传过来的单颗晶粒匹配信息使用
        /// </summary>
        /// <param name="imgs">对应组光的检测图像</param>
        /// <param name="matchResult">单颗晶粒的匹配结果，注意处理成单颗</param>
        /// <param name="inspectResults">返回检测结果</param>
        /// <returns></returns>
        public InspectRunStatus StartSingleInspect(List<HObject> imgs,  CryInspectPoint cryInspectPoint, out List<InspectResult> inspectResults)
        {
            inspectResults = new List<InspectResult>();
            try
            {
                //检测过程里的公共数据
                CommonDatas commonDatas = new CommonDatas();
                commonDatas.CurPlatRecipeName = InspectPlatName;
                commonDatas.PixelSize = platConfig.PixelSize;
                commonDatas.mAnalyzeUnit = (InspectPlatConfig.AnalyzeUnit)platConfig.mAnalyzeUnit;
                //根据匹配的个数生成对应个数
                commonDatas.cryCommonDatas.Add(new CryCommonData());
                commonDatas.CurrentInspectPlatType = inspectPlatParam.InspectPlatType.ToString();
                for (int index = 0; index < InspectItems.Count; index++)
                {
                    if (InspectItems[index].inspectItemParam.UseToInspect)
                    {
                        InspectResult inspectResult = new InspectResult(InspectItems[index].InspectItemName);

                        //设置当前运行检测项
                        commonDatas.CurrentInspectItemName = InspectItems[index].InspectItemName;
                        commonDatas.CurrentLightIndex = index;
                      
                        int okCryColor = platConfig.OKCryColor.ToArgb();

                        CryInspectMes cryInspectMes = new CryInspectMes();
                    
                        cryInspectMes.NGRegionColor = okCryColor;//设置默认OK的颜色
                        cryInspectMes.SetCryInspectPoint(cryInspectPoint.Clone());
                        inspectResult.CryInspectMes.Add(cryInspectMes);


                        commonDatas.CurrentInspectItemIndex = 0;
                        //输入的图像应该是对应光的图像
                        InspectItems[index].StartDieItemInspect(imgs[index], ref inspectResult, ref commonDatas, RunMode.单颗模式);

                        inspectResults.Add(inspectResult);
                    }
                 
                }
                InspectResult result = inspectResults.First();
                for (int a = 0; a < result.CryInspectMes.Count; a++)
                {
                    try
                    {
                        for (int i = 1; i < inspectResults.Count; i++)
                        {
                            result.CryInspectMes[a].AppendNGMes(inspectResults[i].CryInspectMes[a].CryNGItemResults);
                        }
                        if (result.CryInspectMes[a].CryNGItemResults.Count > 0)
                        {
                            inspectPlatParam.methPriorityManager.JudegCryResult(result.CryInspectMes[a]);
                        }
                    }
                    catch (Exception)
                    {
                        return InspectRunStatus.瑕疵优先级分配失败;
                    }

                    for (int b = 1; b < inspectResults.Count; b++)
                    {
                        inspectResults[b].CryInspectMes[a].CryNGMes = result.CryInspectMes[a].CryNGMes;
                        inspectResults[b].CryInspectMes[a].SortCryNGMes = result.CryInspectMes[a].SortCryNGMes;
                        inspectResults[b].CryInspectMes[a].Result = result.CryInspectMes[a].Result;
                        inspectResults[b].CryInspectMes[a].Bin = result.CryInspectMes[a].Bin;
                        inspectResults[b].CryInspectMes[a].NGRegionColor = result.CryInspectMes[a].NGRegionColor;
                        inspectResults[b].CryInspectMes[a].CryNGLoca = result.CryInspectMes[a].CryNGLoca;
                        inspectResults[b].CryInspectMes[a].CryNGReason = result.CryInspectMes[a].CryNGReason;
                    }
                }
    

                return InspectRunStatus.检测正常;

            }
            catch (Exception ex)
            {
                Log.Error(InspectRunStatus.手动测试异常.ToString());
                Log.Exception(ex);
                return InspectRunStatus.手动测试异常;
            }
        }
    


   
        /// <summary>
        /// 自动运行使用
        /// </summary>
        /// <param name="imgs">图像集合</param>
        /// <param name="gradRow">行坐标</param>
        /// <param name="gradCol">列坐标</param>
        /// <param name="inspectResult">检测结果</param>
        public InspectResult StartAutoInspect(List<HObject> imgs, int gradRow, int gradCol, string NGimgPath)
        {
            InspectResult inspectResult = new InspectResult();
            MatchMeths.MatchResultCol matchResultCol = new MatchMeths.MatchResultCol();
            inspectResult = new InspectResult();
            inspectResult.GrabRow = gradRow;
            inspectResult.GrabColumn = gradCol;

            CommonDatas commonDatas = new CommonDatas();
            commonDatas.BaseWaferPath = NGimgPath;
            commonDatas.CurPlatRecipeName = InspectPlatName;
            commonDatas.CurrentInspectPlatType = inspectPlatParam.InspectPlatType.ToString();
            commonDatas.SnapRow = gradRow;
            commonDatas.SnapCol = gradCol;
          
            commonDatas.PixelSize = platConfig.PixelSize;
            commonDatas.mAnalyzeUnit = (InspectPlatConfig.AnalyzeUnit)platConfig.mAnalyzeUnit;
            commonDatas.CryDefectRecord = inspectPlatParam.CryDefectRecord;
            string matchMes;
            SW_time.Restart();
            InspectRunStatus status = StartMatch(imgs, out matchResultCol, out matchMes);
            inspectResult.StageTime.Insert(0, "总匹配:" + SW_time.ElapsedMilliseconds.ToString("f0"));

            if (status == InspectRunStatus.检测正常)
            {
                int okCryColor = platConfig.OKCryColor.ToArgb();
         
             
                foreach (CryInspectPoint item in matchResultCol.CryInspectPoints)
                {     
                    CryInspectMes cryInspectMes = new CryInspectMes();
                    cryInspectMes.NGRegionColor = okCryColor;//设置默认OK的颜色
                    cryInspectMes.SetCryInspectPoint(item);
                    inspectResult.CryInspectMes.Add(cryInspectMes);
                    //根据匹配的个数生成对应个数的晶粒公共数据对象和晶粒检测信息对象

                    commonDatas.cryCommonDatas.Add(new CryCommonData());
                }
           

                SW_time.Restart();
                try
                {
                    //返回的inspectResult中有匹配的结果在
                    for (int i = 0; i < InspectItems.Count; i++)
                    {
                        //设置当前运行检测项
                        commonDatas.CurrentInspectItemName = InspectItems[i].InspectItemName;
                        commonDatas.CurrentInspectItemIndex = i;
                        if (InspectItems[i].inspectItemParam.UseToInspect && imgs.Count > i)
                        {
                            //输入的图像应该是对应光的图像，返回当前
                            InspectItems[i].StartDieItemInspect(imgs[i], ref inspectResult, ref commonDatas, RunMode.自动模式);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log.Error("检测出现异常!!检测图像数:" + imgs.Count + "||" + ex.Message);
                }
              

                inspectResult.StageTime.Insert(0, "检测耗时:" + SW_time.ElapsedMilliseconds.ToString("f0"));
                foreach (MatchMeths.MatchResult item in matchResultCol.MatchResults)
                {
                    inspectResult.StageTime.AddRange(item.StageTime);
                }
             
                SW_time.Restart();
                try
                {
                    foreach (CryInspectMes item in inspectResult.CryInspectMes)
                    {
                        if (item.CryNGItemResults.Count > 0)
                        {
                            inspectPlatParam.methPriorityManager.JudegCryResult(item);

                            item.AnalyzeCryResult();
                        }
                    }
                }
                catch (Exception ex)
                {
                    foreach (CryInspectMes item in inspectResult.CryInspectMes)
                    {
                        item.Bin = 1999;
                        item.CryNGLoca = "优先级分配异常:" + ex.Message;
                        item.NGRegionColor = Color.IndianRed.ToArgb();
                    }
                }

                #region NG小图保存
                //根据检测结果保存晶粒小图
                if (inspectPlatParam.isSaveNGCryImg)
                {
                    inspectResult.IsSaveNGCryImage = true;
                    try
                    {
                        if (inspectResult.CryInspectMes.Count > 0)
                        {
                            string basePath = NGimgPath + "\\CryNGImg";
                            if (!Directory.Exists(basePath))
                            {
                                Directory.CreateDirectory(basePath);
                            }

                            #region 异步存图

                            Task.Factory.StartNew(() =>
                            {
                                HObject cryNGRec;
                                HOperatorSet.GenEmptyObj(out cryNGRec);
                                HObject imgReduced;
                                HOperatorSet.GenEmptyObj(out imgReduced);
                                int saveNum = 0;
                                string ID = NGimgPath.Substring(NGimgPath.LastIndexOf('\\') + 1);
                                string LocalPath = "C:\\WaferNGImg\\" + ID + "\\";
                                string fileName = "";
                                if (!Directory.Exists(LocalPath))
                                {
                                    Directory.CreateDirectory(LocalPath);
                                }

                                foreach (CryInspectMes item in inspectResult.CryInspectMes)
                                {
                                    try
                                    {
                                        string[] mes = item.CryNGLoca.Split('&');
                                        if (!item.Result)
                                        {
                                            VisionInspectItem inspectItem = InspectItems.Find(s => s.InspectItemName.Equals(mes[0]));//寻找相同的匹配
                                            int index = InspectItems.IndexOf(inspectItem);
                                            for (int i = 0; i < InspectItems.Count; i++)
                                            {
                                                if (!InspectItems[i].inspectItemParam.UseToInspect)
                                                {
                                                    continue;
                                                }
                                                if (inspectPlatParam.SaveAllItemImg || i == index)
                                                {
                                                    if (inspectPlatParam.MuiltDie)
                                                    {
                                                        fileName = gradRow + "_" + gradCol + "_" + (int)item.MatchRow + "_" + (int)item.MatchColumn + "_" + i + "_" + mes[0] + mes[1] + mes[2] + mes[3] + mes[4] + ".jpg";
                                                    }
                                                    else
                                                    {
                                                        fileName = gradRow + "_" + gradCol + "_" + (int)item.MatchRow + "_" + (int)item.MatchColumn + "_" + i + "_" + mes[0] + mes[3] + mes[4] + ".jpg";
                                                    }
                                                    if (inspectPlatParam.SaveNGImgInLocal)
                                                    {
                                                        HOperatorSet.WriteImage(item.CryImages[i].CryImages[0], "jpg", 0, LocalPath + "\\" + fileName);
                                                        if (File.Exists(LocalPath + "\\" + fileName))
                                                        {
                                                            File.Copy(LocalPath + "\\" + fileName, basePath + "\\" + fileName, true);
                                                            File.Delete(LocalPath + "\\" + fileName);
                                                        }
                                                    }
                                                    else
                                                    {
                                                        HOperatorSet.WriteImage(item.CryImages[index].CryImages[0], "jpg", 0, basePath + "\\" + fileName);
                                                    }
                                                }

                                            }
                                            saveNum++;
                                        }

                                        if (saveNum != 0 && saveNum == inspectPlatParam.SaveNgCryNum)
                                        {
                                            break;
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        Log.Error("保存NG图片异常::" + ex.Message + "::" + ex.ToString());
                                    }
                                }

                                cryNGRec.Dispose();
                                imgReduced.Dispose();

                                inspectResult.IsSaveNGCryImage = false;
                            });
                            #endregion

                        }
                        else
                        {
                            inspectResult.IsSaveNGCryImage = false;
                        }
                    }
                    catch (Exception ex)
                    {
                        Log.Error("保存NG图片异常::" + ex.Message + "::" + ex.ToString());
                        inspectResult.IsSaveNGCryImage = false;
                    }
                 
                }
                #endregion
                commonDatas.DisposeData();
                matchResultCol.DisposeData();
                SW_time.Stop();
            }
            return inspectResult;
        }

    

        #region 误差计算
        ///// <summary>
        ///// 各检测项定位误差计算
        ///// </summary>
        ///// <param name="imgs">定位图像集合</param>
        ///// <param name="width">宽度param>
        ///// <param name="height">高</param>
        ///// <param name="matchResult">检测结果</param>
        ///// <param name="mes">信息</param>
        //private void CalLocaDiff(List<HObject> imgs, int width, int height, ref MatchMeths.MatchResult matchResult, out string mes)
        //{

        //    mes = "";
        //    //HObject aimRegion;
        //    //HOperatorSet.GenEmptyObj(out aimRegion);
        //    HObject PointRegion;
        //    HOperatorSet.GenEmptyObj(out PointRegion);
        //    HObject aimImg;
        //    HOperatorSet.GenEmptyObj(out aimImg);

        //    StringBuilder stringBuilder;
        //    try
        //    {
        //        for (int index = 0; index < InspectItems.Count; index++)
        //        {
        //            stringBuilder = new StringBuilder();
        //            stringBuilder.Append(InspectItems[index].InspectItemName + ":\r\n");
        //            int iteraNum = 0;
        //            if (InspectItems[index].inspectItemParam.UseToMatch == false)
        //            {
        //                if (InspectItems[index].inspectItemParam.UseToInspect == true)
        //                {

        //                    MatchMeths.MatchLocation matchLocation = new MatchMeths.MatchLocation();
        //                    foreach (var matchLoca in matchResult.matchLocations)
        //                    {
        //                        if (matchLoca.InspectItemName == InspectItems[index].InspectItemName)
        //                        {
        //                            matchLocation = matchLoca;
        //                            break;
        //                        }
        //                    }
        //                    MatchMeths.ImageOffset imageOffset;

        //                CalLocaDiff:

        //                    iteraNum++;
        //                    imageOffset = new MatchMeths.ImageOffset(matchLocation.InspectItemName);

        //                    int[] num = new int[inspectPlatParam.LocationMakeUpParam.MakeUpInspectNum];

        //                    #region 随机
        //                    //Random random = new Random();
        //                    //if (matchResult.DRows.Count > 1)
        //                    //{
        //                    //    for (int i = 0; i < inspectPlatParam.LocationMakeUpParam.MakeUpInspectNum; i++)
        //                    //    {
        //                    //        num[i] = random.Next(matchResult.DRows.Count - 1);
        //                    //    }
        //                    //}
        //                    //else
        //                    //{
        //                    //    for (int i = 0; i < inspectPlatParam.LocationMakeUpParam.MakeUpInspectNum; i++)
        //                    //    {
        //                    //        num[i] = 0;
        //                    //    }
        //                    //}
        //                    #endregion

        //                    #region 固定 

        //                    if (matchResult.DRows.Count > 1)
        //                    {
        //                        for (int i = 1; i < num.Length + 1; i++)
        //                        {
        //                            num[i - 1] = (matchResult.DRows.Count / (inspectPlatParam.LocationMakeUpParam.MakeUpInspectNum + 1)) * i;
        //                            if (num[i - 1] == matchResult.DRows.Count - 1 && num[i - 1] != 0)
        //                            {
        //                                num[i - 1]--;
        //                            }
        //                        }
        //                    }

        //                    #endregion

        //                    List<double> rowDiffs = new List<double>();
        //                    List<double> colDiffs = new List<double>();

        //                    double matchLocaRowDiff = matchLocation.MatchLocaRow - InspectItems[index].matchMeth.GetMatchParam().MatchBaseLocaRow + matchLocation.MatchLocaRowDiff;
        //                    double matchLocaColDiff = matchLocation.MatchLocaCol - InspectItems[index].matchMeth.GetMatchParam().MatchBaseLocaCol + matchLocation.MatchLocaColDiff;

        //                    imageOffset.BaseModelCenterOffsetRow = matchLocaRowDiff;
        //                    imageOffset.BaseModelCenterOffsetCol = matchLocaColDiff;

        //                    MatchMeths.MatchResult matchResultDiffTest = new MatchMeths.MatchResult();

        //                    double rowDiff, colDiff;


        //                    for (int i = 0; i < inspectPlatParam.LocationMakeUpParam.MakeUpInspectNum; i++)
        //                    {
        //                        PointRegion.Dispose();
        //                        HOperatorSet.GenRectangle2(out PointRegion, matchResult.DRows[num[i]], matchResult.DColumns[num[i]], matchResult.DPhis[num[i]], (width / 2) + inspectPlatParam.LocationMakeUpParam.DilaSize, (height / 2) + inspectPlatParam.LocationMakeUpParam.DilaSize);

        //                        imageOffset.OffsetCryRows.Add(matchResult.DRows[num[i]]);
        //                        imageOffset.OffsetCryColumns.Add(matchResult.DColumns[num[i]]);
        //                        imageOffset.OffsetCryPhis.Add(matchResult.DPhis[num[i]]);

        //                        aimImg.Dispose();

        //                        HOperatorSet.ReduceDomain(imgs[index], PointRegion, out aimImg);
        //                        InspectItems[index].StartMatchOnly(aimImg, ref matchResultDiffTest, 0, 0, 1);
        //                        //获取两个匹配点的行列偏差

        //                        if (matchResultDiffTest.Rows.Length > 0 && matchResultDiffTest.Scores[0] > 0.6)
        //                        {

        //                            rowDiff = matchResultDiffTest.Rows[0] - matchResult.DRows[num[i]];
        //                            colDiff = matchResultDiffTest.Columns[0] - matchResult.DColumns[num[i]];

        //                            imageOffset.MatchOffsetCryRows.Add(matchResultDiffTest.Rows[0]);
        //                            imageOffset.MatchOffsetCryColumns.Add(matchResultDiffTest.Columns[0]);
        //                            imageOffset.MatchOffsetCryPhis.Add(matchResultDiffTest.Phis[0]);

        //                            rowDiffs.Add(rowDiff + matchLocaRowDiff);
        //                            colDiffs.Add(colDiff + matchLocaColDiff);
        //                        }
        //                    }

        //                    //偏移一般只有一个方向

        //                    if (rowDiffs.Count > 0)
        //                    {
        //                        rowDiffs.Sort(); colDiffs.Sort();
        //                        //从高到低排序，
        //                        if (rowDiffs.Count > 2)
        //                        {
        //                            rowDiffs.Remove(rowDiffs.Max()); rowDiffs.Remove(rowDiffs.Min());
        //                            colDiffs.Remove(colDiffs.Max()); colDiffs.Remove(colDiffs.Min());
        //                        }


        //                    AdjoinCal:
        //                        List<double> rowDiffTwo = new List<double>();
        //                        List<double> colDiffTwo = new List<double>();

        //                        if (rowDiffs.Count > 0)
        //                        {
        //                            //计算相邻间的值差
        //                            for (int i = 0; i < rowDiffs.Count - 1; i++)
        //                            {
        //                                rowDiffTwo.Add(rowDiffs[i + 1] - rowDiffs[i]);
        //                            }
        //                            //计算相邻间的值差
        //                            for (int i = 0; i < colDiffs.Count - 1; i++)
        //                            {
        //                                colDiffTwo.Add(colDiffs[i + 1] - colDiffs[i]);
        //                            }

        //                            double RowAllowDiifRange = inspectPlatParam.LocationMakeUpParam.RowAllowDiifRange;
        //                            double ColAllowDiifRange = inspectPlatParam.LocationMakeUpParam.ColAllowDiifRange;

        //                            if (-RowAllowDiifRange < rowDiffTwo.Sum() && rowDiffTwo.Sum() < RowAllowDiifRange)
        //                            {
        //                                if (-ColAllowDiifRange < colDiffTwo.Sum() && colDiffTwo.Sum() < ColAllowDiifRange)
        //                                {
        //                                    imageOffset.OffsetRowValue = rowDiffs.Average();
        //                                    imageOffset.OffsetColValue = colDiffs.Average();
        //                                    imageOffset.IteraNum = iteraNum;

        //                                    matchResult.ImageOffsets.Add(imageOffset);

        //                                    matchLocation.MatchLocaRow += rowDiffs.Average();
        //                                    matchLocation.MatchLocaCol += colDiffs.Average();

        //                                    matchLocation.MatchColMakeUpValue = colDiffs.Average();
        //                                    matchLocation.MatchRowMakeUpValue = rowDiffs.Average();


        //                                    stringBuilder.Append("第" + iteraNum + "次迭代计算成功:\r\n" + "行补偿:" + rowDiffs.Average() + "\r\n" + "列补偿:" + colDiffs.Average() + "\r\n");
        //                                }
        //                                else
        //                                {
        //                                    int pointindex = colDiffTwo.IndexOf(colDiffTwo.Max());
        //                                    rowDiffs.RemoveAt(pointindex + 1);
        //                                    colDiffs.RemoveAt(pointindex + 1);
        //                                    goto AdjoinCal;
        //                                }
        //                            }
        //                            else
        //                            {
        //                                int pointindex = rowDiffTwo.IndexOf(rowDiffTwo.Max());
        //                                rowDiffs.RemoveAt(pointindex + 1);
        //                                colDiffs.RemoveAt(pointindex + 1);
        //                                goto AdjoinCal;
        //                            }

        //                        }
        //                        else
        //                        {
        //                            stringBuilder.Append("第" + iteraNum + "次迭代,未匹配到合适晶粒\r\n");
        //                            if (iteraNum <= inspectPlatParam.LocationMakeUpParam.IteraCount)
        //                            {
        //                                goto CalLocaDiff;
        //                            }
        //                        }






        //                        //DiffMin = colDiffs.Min();
        //                        //DiffMax = colDiffs.Max();
        //                        //double colDiffrange = DiffMax - DiffMin;


        //                        //if (-inspectPlatParam.LocationMakeUpParam.RowAllowDiifRange < rowDiffrange && rowDiffrange < inspectPlatParam.LocationMakeUpParam.RowAllowDiifRange)
        //                        //{
        //                        //    if (-inspectPlatParam.LocationMakeUpParam.ColAllowDiifRange < colDiffrange && colDiffrange < inspectPlatParam.LocationMakeUpParam.ColAllowDiifRange)
        //                        //    {

        //                        //        matchLocation.MatchLocaRow += rowDiffs.Average();
        //                        //        matchLocation.MatchLocaCol += colDiffs.Average();

        //                        //        matchLocation.MatchColMakeUpValue = colDiffs.Average();
        //                        //        matchLocation.MatchRowMakeUpValue = rowDiffs.Average();
        //                        //        stringBuilder.Append("第" + iteraNum + "次迭代计算成功:\r\n" + "行补偿:" + rowDiffs.Average() + "\r\n" + "列补偿:" + colDiffs.Average() + "\r\n");
        //                        //    }
        //                        //    else
        //                        //    {
        //                        //        if (iteraNum <= inspectPlatParam.LocationMakeUpParam.IteraCount)
        //                        //        {
        //                        //            stringBuilder.Append("第" + iteraNum + "次迭代,列偏差超范围:\r\n" + "行偏差:" + rowDiffrange + "\r\n" + "列偏差:" + colDiffrange + "\r\n");
        //                        //            goto CalLocaDiff;
        //                        //        }
        //                        //    }
        //                        //}
        //                        //else
        //                        //{
        //                        //    if (iteraNum <= inspectPlatParam.LocationMakeUpParam.IteraCount)
        //                        //    {
        //                        //        stringBuilder.Append("第" + iteraNum + "次迭代,行偏差超范围:\r\n" + "行偏差:" + rowDiffrange + "\r\n" + "列偏差:" + colDiffrange + "\r\n");
        //                        //        goto CalLocaDiff;
        //                        //    }
        //                        //}
        //                    }
        //                    else
        //                    {
        //                        stringBuilder.Append("第" + iteraNum + "次迭代,未匹配到晶粒\r\n");
        //                        if (iteraNum <= inspectPlatParam.LocationMakeUpParam.IteraCount)
        //                        {
        //                            goto CalLocaDiff;
        //                        }
        //                    }
        //                    mes += stringBuilder.ToString();
        //                }
        //            }
        //        }

        //        #region MyRegion
        //        //foreach (VisionInspectItem item in InspectItems)
        //        //{
        //        //    stringBuilder = new StringBuilder();
        //        //    stringBuilder.Append(item.InspectItemName + ":\r\n");
        //        //    int iteraNum = 0;
        //        //    if (item.inspectItemParam.UseToMatch == false)
        //        //    {
        //        //        if (item.inspectItemParam.UseToInspect == true)
        //        //        {

        //        //            MatchMeths.MatchLocation matchLocation = new MatchMeths.MatchLocation();
        //        //            foreach (var matchLoca in matchResult.matchLocations)
        //        //            {
        //        //                if (matchLoca.InspectItemName == item.InspectItemName)
        //        //                {
        //        //                    matchLocation = matchLoca;
        //        //                    break;
        //        //                }
        //        //            }
        //        //            MatchMeths.ImageOffset imageOffset;

        //        //        CalLocaDiff:

        //        //            iteraNum++;
        //        //            imageOffset = new MatchMeths.ImageOffset(matchLocation.InspectItemName);

        //        //            int[] num = new int[inspectPlatParam.LocationMakeUpParam.MakeUpInspectNum];

        //        //            #region 随机
        //        //            //Random random = new Random();
        //        //            //if (matchResult.DRows.Count > 1)
        //        //            //{
        //        //            //    for (int i = 0; i < inspectPlatParam.LocationMakeUpParam.MakeUpInspectNum; i++)
        //        //            //    {
        //        //            //        num[i] = random.Next(matchResult.DRows.Count - 1);
        //        //            //    }
        //        //            //}
        //        //            //else
        //        //            //{
        //        //            //    for (int i = 0; i < inspectPlatParam.LocationMakeUpParam.MakeUpInspectNum; i++)
        //        //            //    {
        //        //            //        num[i] = 0;
        //        //            //    }
        //        //            //}
        //        //            #endregion

        //        //            #region 固定 

        //        //            if (matchResult.DRows.Count > 1)
        //        //            {
        //        //                for (int i = 1; i < num.Length + 1; i++)
        //        //                {
        //        //                    num[i - 1] = (matchResult.DRows.Count / (inspectPlatParam.LocationMakeUpParam.MakeUpInspectNum + 1)) * i;
        //        //                    if (num[i - 1] == matchResult.DRows.Count - 1 && num[i - 1] != 0)
        //        //                    {
        //        //                        num[i - 1]--;
        //        //                    }
        //        //                }
        //        //            }

        //        //            #endregion

        //        //            List<double> rowDiffs = new List<double>();
        //        //            List<double> colDiffs = new List<double>();

        //        //            double matchLocaRowDiff = matchLocation.MatchLocaRow - item.matchMeth.matchParam.MatchBaseLocaRow + matchLocation.MatchLocaRowDiff;
        //        //            double matchLocaColDiff = matchLocation.MatchLocaCol - item.matchMeth.matchParam.MatchBaseLocaCol + matchLocation.MatchLocaColDiff;

        //        //            imageOffset.BaseModelCenterOffsetRow = matchLocaRowDiff;
        //        //            imageOffset.BaseModelCenterOffsetCol = matchLocaColDiff;

        //        //            MatchMeths.MatchResult matchResultDiffTest = new MatchMeths.MatchResult();

        //        //            double rowDiff, colDiff;


        //        //            for (int i = 0; i < inspectPlatParam.LocationMakeUpParam.MakeUpInspectNum; i++)
        //        //            {
        //        //                PointRegion.Dispose();
        //        //                HOperatorSet.GenRectangle2(out PointRegion, matchResult.DRows[num[i]], matchResult.DColumns[num[i]], matchResult.DPhis[num[i]], (width / 2) + inspectPlatParam.LocationMakeUpParam.DilaSize, (height / 2) + inspectPlatParam.LocationMakeUpParam.DilaSize);

        //        //                imageOffset.OffsetCryRows.Add(matchResult.DRows[num[i]]);
        //        //                imageOffset.OffsetCryColumns.Add(matchResult.DColumns[num[i]]);
        //        //                imageOffset.OffsetCryPhis.Add(matchResult.DPhis[num[i]]);

        //        //                aimImg.Dispose();

        //        //                HOperatorSet.ReduceDomain(imgs[item.inspectItemParam.ImageIndex], PointRegion, out aimImg);
        //        //                item.StartMatchOnly(aimImg, ref matchResultDiffTest, 0, 0, 1);
        //        //                //获取两个匹配点的行列偏差

        //        //                if (matchResultDiffTest.Rows.Length > 0 && matchResultDiffTest.Scores[0] > 0.6)
        //        //                {

        //        //                    rowDiff = matchResultDiffTest.Rows[0] - matchResult.DRows[num[i]];
        //        //                    colDiff = matchResultDiffTest.Columns[0] - matchResult.DColumns[num[i]];

        //        //                    imageOffset.MatchOffsetCryRows.Add(matchResultDiffTest.Rows[0]);
        //        //                    imageOffset.MatchOffsetCryColumns.Add(matchResultDiffTest.Columns[0]);
        //        //                    imageOffset.MatchOffsetCryPhis.Add(matchResultDiffTest.Phis[0]);

        //        //                    rowDiffs.Add(rowDiff + matchLocaRowDiff);
        //        //                    colDiffs.Add(colDiff + matchLocaColDiff);
        //        //                }
        //        //            }

        //        //            //偏移一般只有一个方向

        //        //            if (rowDiffs.Count > 0)
        //        //            {
        //        //                rowDiffs.Sort(); colDiffs.Sort();
        //        //                //从高到低排序，
        //        //                if (rowDiffs.Count > 2)
        //        //                {
        //        //                    rowDiffs.Remove(rowDiffs.Max()); rowDiffs.Remove(rowDiffs.Min());
        //        //                    colDiffs.Remove(colDiffs.Max()); colDiffs.Remove(colDiffs.Min());
        //        //                }


        //        //            AdjoinCal:
        //        //                List<double> rowDiffTwo = new List<double>();
        //        //                List<double> colDiffTwo = new List<double>();

        //        //                if (rowDiffs.Count > 0)
        //        //                {
        //        //                    //计算相邻间的值差
        //        //                    for (int i = 0; i < rowDiffs.Count - 1; i++)
        //        //                    {
        //        //                        rowDiffTwo.Add(rowDiffs[i + 1] - rowDiffs[i]);
        //        //                    }
        //        //                    //计算相邻间的值差
        //        //                    for (int i = 0; i < colDiffs.Count - 1; i++)
        //        //                    {
        //        //                        colDiffTwo.Add(colDiffs[i + 1] - colDiffs[i]);
        //        //                    }

        //        //                    double RowAllowDiifRange = inspectPlatParam.LocationMakeUpParam.RowAllowDiifRange;
        //        //                    double ColAllowDiifRange = inspectPlatParam.LocationMakeUpParam.ColAllowDiifRange;

        //        //                    if (-RowAllowDiifRange < rowDiffTwo.Sum() && rowDiffTwo.Sum() < RowAllowDiifRange)
        //        //                    {
        //        //                        if (-ColAllowDiifRange < colDiffTwo.Sum() && colDiffTwo.Sum() < ColAllowDiifRange)
        //        //                        {
        //        //                            imageOffset.OffsetRowValue = rowDiffs.Average();
        //        //                            imageOffset.OffsetColValue = colDiffs.Average();
        //        //                            imageOffset.IteraNum = iteraNum;

        //        //                            matchResult.ImageOffsets.Add(imageOffset);

        //        //                            matchLocation.MatchLocaRow += rowDiffs.Average();
        //        //                            matchLocation.MatchLocaCol += colDiffs.Average();

        //        //                            matchLocation.MatchColMakeUpValue = colDiffs.Average();
        //        //                            matchLocation.MatchRowMakeUpValue = rowDiffs.Average();


        //        //                            stringBuilder.Append("第" + iteraNum + "次迭代计算成功:\r\n" + "行补偿:" + rowDiffs.Average() + "\r\n" + "列补偿:" + colDiffs.Average() + "\r\n");
        //        //                        }
        //        //                        else
        //        //                        {
        //        //                            int index = colDiffTwo.IndexOf(colDiffTwo.Max());
        //        //                            rowDiffs.RemoveAt(index + 1);
        //        //                            colDiffs.RemoveAt(index + 1);
        //        //                            goto AdjoinCal;
        //        //                        }
        //        //                    }
        //        //                    else
        //        //                    {
        //        //                        int index = rowDiffTwo.IndexOf(rowDiffTwo.Max());
        //        //                        rowDiffs.RemoveAt(index + 1);
        //        //                        colDiffs.RemoveAt(index + 1);
        //        //                        goto AdjoinCal;
        //        //                    }

        //        //                }
        //        //                else
        //        //                {
        //        //                    stringBuilder.Append("第" + iteraNum + "次迭代,未匹配到合适晶粒\r\n");
        //        //                    if (iteraNum <= inspectPlatParam.LocationMakeUpParam.IteraCount)
        //        //                    {
        //        //                        goto CalLocaDiff;
        //        //                    }
        //        //                }






        //        //                //DiffMin = colDiffs.Min();
        //        //                //DiffMax = colDiffs.Max();
        //        //                //double colDiffrange = DiffMax - DiffMin;


        //        //                //if (-inspectPlatParam.LocationMakeUpParam.RowAllowDiifRange < rowDiffrange && rowDiffrange < inspectPlatParam.LocationMakeUpParam.RowAllowDiifRange)
        //        //                //{
        //        //                //    if (-inspectPlatParam.LocationMakeUpParam.ColAllowDiifRange < colDiffrange && colDiffrange < inspectPlatParam.LocationMakeUpParam.ColAllowDiifRange)
        //        //                //    {

        //        //                //        matchLocation.MatchLocaRow += rowDiffs.Average();
        //        //                //        matchLocation.MatchLocaCol += colDiffs.Average();

        //        //                //        matchLocation.MatchColMakeUpValue = colDiffs.Average();
        //        //                //        matchLocation.MatchRowMakeUpValue = rowDiffs.Average();
        //        //                //        stringBuilder.Append("第" + iteraNum + "次迭代计算成功:\r\n" + "行补偿:" + rowDiffs.Average() + "\r\n" + "列补偿:" + colDiffs.Average() + "\r\n");
        //        //                //    }
        //        //                //    else
        //        //                //    {
        //        //                //        if (iteraNum <= inspectPlatParam.LocationMakeUpParam.IteraCount)
        //        //                //        {
        //        //                //            stringBuilder.Append("第" + iteraNum + "次迭代,列偏差超范围:\r\n" + "行偏差:" + rowDiffrange + "\r\n" + "列偏差:" + colDiffrange + "\r\n");
        //        //                //            goto CalLocaDiff;
        //        //                //        }
        //        //                //    }
        //        //                //}
        //        //                //else
        //        //                //{
        //        //                //    if (iteraNum <= inspectPlatParam.LocationMakeUpParam.IteraCount)
        //        //                //    {
        //        //                //        stringBuilder.Append("第" + iteraNum + "次迭代,行偏差超范围:\r\n" + "行偏差:" + rowDiffrange + "\r\n" + "列偏差:" + colDiffrange + "\r\n");
        //        //                //        goto CalLocaDiff;
        //        //                //    }
        //        //                //}
        //        //            }
        //        //            else
        //        //            {
        //        //                stringBuilder.Append("第" + iteraNum + "次迭代,未匹配到晶粒\r\n");
        //        //                if (iteraNum <= inspectPlatParam.LocationMakeUpParam.IteraCount)
        //        //                {
        //        //                    goto CalLocaDiff;
        //        //                }
        //        //            }
        //        //            mes += stringBuilder.ToString();
        //        //        }
        //        //    }
        //        //}
        //        #endregion

        //        //aimRegion.Dispose();
        //        aimImg.Dispose();
        //        PointRegion.Dispose();
        //    }
        //    catch (Exception ex)
        //    {
        //        Log.Error("定位补偿功能异常" + ex.ToString());
        //        System.Windows.Forms.MessageBox.Show("定位补偿功能异常" + ex.ToString());
        //    }


        //}

        ///// <summary>
        ///// 各检测项定位误差计算
        ///// </summary>
        ///// <param name="imgs">定位图像集合</param>
        ///// <param name="width">宽度param>
        ///// <param name="height">高</param>
        ///// <param name="matchResult">检测结果</param>
        ///// <param name="mes">信息</param>
        //private void CalLocaDiff1(List<HObject> imgs, int width, int height, ref MatchMeths.MatchResult matchResult, out string mes)
        //{

        //    mes = "";

        //    HObject PointRegion;
        //    HObject aimRegion;
        //    HObject aimImg;

        //    HOperatorSet.GenEmptyObj(out PointRegion);
        //    HOperatorSet.GenEmptyObj(out aimRegion);
        //    HOperatorSet.GenEmptyObj(out aimImg);

        //    StringBuilder stringBuilder;
        //    try
        //    {

        //        int[] num;

        //        #region 随机
        //        //Random random = new Random();
        //        //if (matchResult.DRows.Count > 1)
        //        //{
        //        //    for (int i = 0; i < inspectPlatParam.LocationMakeUpParam.MakeUpInspectNum; i++)
        //        //    {
        //        //        num[i] = random.Next(matchResult.DRows.Count - 1);
        //        //    }
        //        //}
        //        //else
        //        //{
        //        //    for (int i = 0; i < inspectPlatParam.LocationMakeUpParam.MakeUpInspectNum; i++)
        //        //    {
        //        //        num[i] = 0;
        //        //    }
        //        //}
        //        #endregion

        //        #region 固定 

        //        if (matchResult.DRows.Count > inspectPlatParam.LocationMakeUpParam.MakeUpInspectNum)
        //        {
        //            num = new int[inspectPlatParam.LocationMakeUpParam.MakeUpInspectNum];
        //            for (int i = 1; i < num.Length + 1; i++)
        //            {
        //                num[i - 1] = (matchResult.DRows.Count / (inspectPlatParam.LocationMakeUpParam.MakeUpInspectNum + 1)) * i;
        //                if (num[i - 1] == matchResult.DRows.Count - 1 && num[i - 1] != 0)
        //                {
        //                    num[i - 1]--;
        //                }
        //            }
        //        }
        //        else
        //        {
        //            num = new int[matchResult.DRows.Count];
        //            for (int i = 0; i < matchResult.DRows.Count; i++)
        //            {
        //                num[i] = i;
        //            }
        //        }
        //        #endregion


        //        //匹配的范围
        //        foreach (int item in num)
        //        {
        //            PointRegion.Dispose();
        //            HOperatorSet.GenRectangle2(out PointRegion, matchResult.DRows[item], matchResult.DColumns[item], matchResult.DPhis[item], (width / 2) + inspectPlatParam.LocationMakeUpParam.DilaSize, (height / 2) + inspectPlatParam.LocationMakeUpParam.DilaSize);
        //            HObject regionUnion;
        //            HOperatorSet.Union2(aimRegion, PointRegion, out regionUnion);
        //            aimRegion.Dispose();
        //            aimRegion = regionUnion;
        //        }
        //        PointRegion.Dispose();
        //        HObject trans;
        //        HOperatorSet.Union1(aimRegion, out trans);
        //        aimRegion.Dispose();
        //        aimRegion = trans;

        //        for (int index = 0; index < InspectItems.Count; index++)
        //        {
        //            stringBuilder = new StringBuilder();
        //            stringBuilder.Append(InspectItems[index].InspectItemName + ":\r\n");
        //            int iteraNum = 0;
        //            if (InspectItems[index].inspectItemParam.UseToMatch == false)
        //            {
        //                if (InspectItems[index].inspectItemParam.UseToInspect == true)
        //                {

        //                    MatchMeths.MatchLocation matchLocation = new MatchMeths.MatchLocation();
        //                    foreach (var matchLoca in matchResult.matchLocations)
        //                    {
        //                        if (matchLoca.InspectItemName == InspectItems[index].InspectItemName)
        //                        {
        //                            matchLocation = matchLoca;
        //                            break;
        //                        }
        //                    }
        //                    MatchMeths.ImageOffset imageOffset;

        //                CalLocaDiff:

        //                    iteraNum++;

        //                    imageOffset = new MatchMeths.ImageOffset(matchLocation.InspectItemName);
        //                    for (int i = 0; i < num.Length; i++)
        //                    {
        //                        imageOffset.OffsetCryRows.Add(matchResult.DRows[num[i]]);
        //                        imageOffset.OffsetCryColumns.Add(matchResult.DColumns[num[i]]);
        //                        imageOffset.OffsetCryPhis.Add(matchResult.DPhis[num[i]]);
        //                    }

        //                    List<double> rowDiffs = new List<double>();
        //                    List<double> colDiffs = new List<double>();

        //                    double matchLocaRowDiff = matchLocation.MatchLocaRow - InspectItems[index].matchMeth.GetMatchParam().MatchBaseLocaRow + matchLocation.MatchLocaRowDiff;
        //                    double matchLocaColDiff = matchLocation.MatchLocaCol - InspectItems[index].matchMeth.GetMatchParam().MatchBaseLocaCol + matchLocation.MatchLocaColDiff;
        //                    imageOffset.BaseModelCenterOffsetRow = matchLocaRowDiff;
        //                    imageOffset.BaseModelCenterOffsetCol = matchLocaColDiff;

        //                    MatchMeths.MatchResult matchResultDiffTest = new MatchMeths.MatchResult();

        //                    double rowDiff, colDiff;

        //                    aimImg.Dispose();
        //                    HOperatorSet.ReduceDomain(imgs[index], aimRegion, out aimImg);
        //                    //HOperatorSet.WriteImage(aimImg, "bmp", 0, "C:\\1.bmp");
        //                    InspectItems[index].StartMatchOnly(aimImg, ref matchResultDiffTest, 0, 0, inspectPlatParam.LocationMakeUpParam.MakeUpInspectNum);

        //                    //获取两个匹配点的行列偏差
        //                    if (matchResultDiffTest.Rows.Length > 0)
        //                    {
        //                        for (int i = 0; i < num.Length; i++)
        //                        {
        //                            for (int a = 0; a < matchResultDiffTest.Rows.Length; a++)
        //                            {
        //                                double dist = GetDistance(matchResult.DColumns[num[i]], matchResult.DRows[num[i]], matchResultDiffTest.Columns[a], matchResultDiffTest.Rows[a]);
        //                                if (dist < inspectPlatParam.LocationMakeUpParam.DilaSize * 2)
        //                                {
        //                                    rowDiff = matchResultDiffTest.Rows[a] - matchResult.DRows[num[i]];
        //                                    colDiff = matchResultDiffTest.Columns[a] - matchResult.DColumns[num[i]];

        //                                    imageOffset.MatchOffsetCryRows.Add(matchResultDiffTest.Rows[a]);
        //                                    imageOffset.MatchOffsetCryColumns.Add(matchResultDiffTest.Columns[a]);
        //                                    imageOffset.MatchOffsetCryPhis.Add(matchResultDiffTest.Phis[a]);

        //                                    rowDiffs.Add(rowDiff + matchLocaRowDiff);
        //                                    colDiffs.Add(colDiff + matchLocaColDiff);
        //                                    break;
        //                                }
        //                            }

        //                        }
        //                    }
        //                    if (rowDiffs.Count > 0)
        //                    {
        //                        rowDiffs.Sort(); colDiffs.Sort();
        //                        //从高到低排序，
        //                        if (rowDiffs.Count > 2)
        //                        {
        //                            rowDiffs.Remove(rowDiffs.Max()); rowDiffs.Remove(rowDiffs.Min());
        //                            colDiffs.Remove(colDiffs.Max()); colDiffs.Remove(colDiffs.Min());
        //                        }

        //                    AdjoinCal:
        //                        //List<double> rowDiffTwo = new List<double>();
        //                        //List<double> colDiffTwo = new List<double>();

        //                        if (rowDiffs.Count > 0)
        //                        {
        //                            double RowAllowDiifRange = inspectPlatParam.LocationMakeUpParam.RowAllowDiifRange;
        //                            double ColAllowDiifRange = inspectPlatParam.LocationMakeUpParam.ColAllowDiifRange;
        //                            #region 判断偏移值得差
        //                            //if (rowDiffs.Count < 2)
        //                            //{
        //                            //    rowDiffTwo.Add(rowDiffs[0]);
        //                            //    colDiffTwo.Add(colDiffs[0]);
        //                            //}
        //                            //else
        //                            //{
        //                            //    //计算相邻间的值差
        //                            //    for (int i = 0; i < rowDiffs.Count - 1; i++)
        //                            //    {
        //                            //        rowDiffTwo.Add(rowDiffs[i + 1] - rowDiffs[i]);
        //                            //    }
        //                            //    //计算相邻间的值差
        //                            //    for (int i = 0; i < colDiffs.Count - 1; i++)
        //                            //    {
        //                            //        colDiffTwo.Add(colDiffs[i + 1] - colDiffs[i]);
        //                            //    }
        //                            //}

        //                            //if (-RowAllowDiifRange < rowDiffTwo.Sum() && rowDiffTwo.Sum() < RowAllowDiifRange)
        //                            //{
        //                            //    if (-ColAllowDiifRange < colDiffTwo.Sum() && colDiffTwo.Sum() < ColAllowDiifRange)
        //                            //    {
        //                            //        imageOffset.OffsetRowValue = rowDiffs.Average();
        //                            //        imageOffset.OffsetColValue = colDiffs.Average();
        //                            //        imageOffset.IteraNum = iteraNum;

        //                            //        matchResult.ImageOffsets.Add(imageOffset);

        //                            //        matchLocation.MatchLocaRow += rowDiffs.Average();
        //                            //        matchLocation.MatchLocaCol += colDiffs.Average();

        //                            //        matchLocation.MatchColMakeUpValue = colDiffs.Average();
        //                            //        matchLocation.MatchRowMakeUpValue = rowDiffs.Average();


        //                            //        stringBuilder.Append("第" + iteraNum + "次迭代计算成功:\r\n" + "行补偿:" + rowDiffs.Average() + "\r\n" + "列补偿:" + colDiffs.Average() + "\r\n");

        //                            //    }
        //                            //    else
        //                            //    {
        //                            //        if (rowDiffs.Count > 2)
        //                            //        {
        //                            //            rowDiffs.Remove(rowDiffs.Max()); rowDiffs.Remove(rowDiffs.Min());
        //                            //            colDiffs.Remove(colDiffs.Max()); colDiffs.Remove(colDiffs.Min());
        //                            //            goto AdjoinCal;
        //                            //        }
        //                            //        else
        //                            //        {
        //                            //            if (iteraNum <= inspectPlatParam.LocationMakeUpParam.IteraCount)
        //                            //            {
        //                            //                goto CalLocaDiff;
        //                            //            }
        //                            //        }
        //                            //    }
        //                            //}
        //                            //else
        //                            //{
        //                            //    //从高到低排序，
        //                            //    if (rowDiffs.Count > 2)
        //                            //    {
        //                            //        rowDiffs.Remove(rowDiffs.Max()); rowDiffs.Remove(rowDiffs.Min());
        //                            //        colDiffs.Remove(colDiffs.Max()); colDiffs.Remove(colDiffs.Min());
        //                            //        goto AdjoinCal;
        //                            //    }
        //                            //    else
        //                            //    {
        //                            //        if (iteraNum <= inspectPlatParam.LocationMakeUpParam.IteraCount)
        //                            //        {
        //                            //            goto CalLocaDiff;
        //                            //        }
        //                            //    }
        //                            //}
        //                            #endregion

        //                            double rowAverage = rowDiffs.Average();
        //                            if (-RowAllowDiifRange < rowAverage && rowAverage < RowAllowDiifRange)
        //                            {
        //                                double colAverage = colDiffs.Average();
        //                                if (-ColAllowDiifRange < colAverage && colAverage < ColAllowDiifRange)
        //                                {
        //                                    imageOffset.OffsetRowValue = rowAverage;
        //                                    imageOffset.OffsetColValue = colAverage;
        //                                    imageOffset.IteraNum = iteraNum;

        //                                    matchResult.ImageOffsets.Add(imageOffset);

        //                                    matchLocation.MatchLocaRow += rowAverage;
        //                                    matchLocation.MatchLocaCol += colAverage;

        //                                    matchLocation.MatchColMakeUpValue = colAverage;
        //                                    matchLocation.MatchRowMakeUpValue = rowAverage;


        //                                    stringBuilder.Append("第" + iteraNum + "次迭代计算成功:\r\n" + "行补偿:" + rowDiffs.Average() + "\r\n" + "列补偿:" + colDiffs.Average() + "\r\n");

        //                                }
        //                                else
        //                                {
        //                                    if (rowDiffs.Count > 2)
        //                                    {
        //                                        rowDiffs.Remove(rowDiffs.Max()); rowDiffs.Remove(rowDiffs.Min());
        //                                        colDiffs.Remove(colDiffs.Max()); colDiffs.Remove(colDiffs.Min());
        //                                        goto AdjoinCal;
        //                                    }
        //                                    else
        //                                    {
        //                                        if (iteraNum <= inspectPlatParam.LocationMakeUpParam.IteraCount)
        //                                        {
        //                                            goto CalLocaDiff;
        //                                        }
        //                                    }
        //                                }
        //                            }
        //                            else
        //                            {
        //                                //从高到低排序，
        //                                if (rowDiffs.Count > 2)
        //                                {
        //                                    rowDiffs.Remove(rowDiffs.Max()); rowDiffs.Remove(rowDiffs.Min());
        //                                    colDiffs.Remove(colDiffs.Max()); colDiffs.Remove(colDiffs.Min());
        //                                    goto AdjoinCal;
        //                                }
        //                                else
        //                                {
        //                                    if (iteraNum <= inspectPlatParam.LocationMakeUpParam.IteraCount)
        //                                    {
        //                                        goto CalLocaDiff;
        //                                    }
        //                                }
        //                            }

        //                        }
        //                        else
        //                        {
        //                            stringBuilder.Append("第" + iteraNum + "次迭代,未匹配到合适晶粒\r\n");
        //                            if (iteraNum <= inspectPlatParam.LocationMakeUpParam.IteraCount)
        //                            {
        //                                goto CalLocaDiff;
        //                            }
        //                        }

        //                    }
        //                    else
        //                    {
        //                        stringBuilder.Append("第" + iteraNum + "次迭代,未匹配到晶粒\r\n");
        //                        if (iteraNum <= inspectPlatParam.LocationMakeUpParam.IteraCount)
        //                        {
        //                            goto CalLocaDiff;
        //                        }
        //                    }
        //                    mes += stringBuilder.ToString();
        //                }
        //            }
        //        }
        //        #region old
        //        //foreach (VisionInspectItem item in InspectItems)
        //        //{
        //        //    stringBuilder = new StringBuilder();
        //        //    stringBuilder.Append(item.InspectItemName + ":\r\n");
        //        //    int iteraNum = 0;
        //        //    if (item.inspectItemParam.UseToMatch == false)
        //        //    {
        //        //        if (item.inspectItemParam.UseToInspect == true)
        //        //        {

        //        //            MatchMeths.MatchLocation matchLocation = new MatchMeths.MatchLocation();
        //        //            foreach (var matchLoca in matchResult.matchLocations)
        //        //            {
        //        //                if (matchLoca.InspectItemName == item.InspectItemName)
        //        //                {
        //        //                    matchLocation = matchLoca;
        //        //                    break;
        //        //                }
        //        //            }
        //        //            MatchMeths.ImageOffset imageOffset;

        //        //        CalLocaDiff:

        //        //            iteraNum++;

        //        //            imageOffset = new MatchMeths.ImageOffset(matchLocation.InspectItemName);
        //        //            for (int i = 0; i < num.Length; i++)
        //        //            {
        //        //                imageOffset.OffsetCryRows.Add(matchResult.DRows[num[i]]);
        //        //                imageOffset.OffsetCryColumns.Add(matchResult.DColumns[num[i]]);
        //        //                imageOffset.OffsetCryPhis.Add(matchResult.DPhis[num[i]]);
        //        //            }

        //        //            List<double> rowDiffs = new List<double>();
        //        //            List<double> colDiffs = new List<double>();

        //        //            double matchLocaRowDiff = matchLocation.MatchLocaRow - item.matchMeth.matchParam.MatchBaseLocaRow + matchLocation.MatchLocaRowDiff;
        //        //            double matchLocaColDiff = matchLocation.MatchLocaCol - item.matchMeth.matchParam.MatchBaseLocaCol + matchLocation.MatchLocaColDiff;

        //        //            imageOffset.BaseModelCenterOffsetRow = matchLocaRowDiff;
        //        //            imageOffset.BaseModelCenterOffsetCol = matchLocaColDiff;

        //        //            MatchMeths.MatchResult matchResultDiffTest = new MatchMeths.MatchResult();

        //        //            double rowDiff, colDiff;

        //        //            aimImg.Dispose();
        //        //            HOperatorSet.ReduceDomain(imgs[item.inspectItemParam.ImageIndex], aimRegion, out aimImg);
        //        //            //HOperatorSet.WriteImage(aimImg, "bmp", 0, "C:\\1.bmp");
        //        //            item.StartMatchOnly(aimImg, ref matchResultDiffTest, 0, 0, inspectPlatParam.LocationMakeUpParam.MakeUpInspectNum);

        //        //            //获取两个匹配点的行列偏差
        //        //            if (matchResultDiffTest.Rows.Length > 0)
        //        //            {
        //        //                for (int i = 0; i < num.Length; i++)
        //        //                {
        //        //                    for (int a = 0; a < matchResultDiffTest.Rows.Length; a++)
        //        //                    {
        //        //                        double dist = GetDistance(matchResult.DColumns[num[i]], matchResult.DRows[num[i]], matchResultDiffTest.Columns[a], matchResultDiffTest.Rows[a]);
        //        //                        if (dist < inspectPlatParam.LocationMakeUpParam.DilaSize*2)
        //        //                        {
        //        //                            rowDiff = matchResultDiffTest.Rows[a] - matchResult.DRows[num[i]];
        //        //                            colDiff = matchResultDiffTest.Columns[a] - matchResult.DColumns[num[i]];

        //        //                            imageOffset.MatchOffsetCryRows.Add(matchResultDiffTest.Rows[a]);
        //        //                            imageOffset.MatchOffsetCryColumns.Add(matchResultDiffTest.Columns[a]);
        //        //                            imageOffset.MatchOffsetCryPhis.Add(matchResultDiffTest.Phis[a]);

        //        //                            rowDiffs.Add(rowDiff + matchLocaRowDiff);
        //        //                            colDiffs.Add(colDiff + matchLocaColDiff);
        //        //                            break;
        //        //                        }
        //        //                    }

        //        //                }
        //        //            }
        //        //            if (rowDiffs.Count > 0)
        //        //            {
        //        //                rowDiffs.Sort(); colDiffs.Sort();
        //        //                //从高到低排序，
        //        //                if (rowDiffs.Count > 2)
        //        //                {
        //        //                    rowDiffs.Remove(rowDiffs.Max()); rowDiffs.Remove(rowDiffs.Min());
        //        //                    colDiffs.Remove(colDiffs.Max()); colDiffs.Remove(colDiffs.Min());
        //        //                }

        //        //            AdjoinCal:
        //        //                //List<double> rowDiffTwo = new List<double>();
        //        //                //List<double> colDiffTwo = new List<double>();

        //        //                if (rowDiffs.Count > 0)
        //        //                {
        //        //                    double RowAllowDiifRange = inspectPlatParam.LocationMakeUpParam.RowAllowDiifRange;
        //        //                    double ColAllowDiifRange = inspectPlatParam.LocationMakeUpParam.ColAllowDiifRange;
        //        //                    #region 判断偏移值得差
        //        //                    //if (rowDiffs.Count < 2)
        //        //                    //{
        //        //                    //    rowDiffTwo.Add(rowDiffs[0]);
        //        //                    //    colDiffTwo.Add(colDiffs[0]);
        //        //                    //}
        //        //                    //else
        //        //                    //{
        //        //                    //    //计算相邻间的值差
        //        //                    //    for (int i = 0; i < rowDiffs.Count - 1; i++)
        //        //                    //    {
        //        //                    //        rowDiffTwo.Add(rowDiffs[i + 1] - rowDiffs[i]);
        //        //                    //    }
        //        //                    //    //计算相邻间的值差
        //        //                    //    for (int i = 0; i < colDiffs.Count - 1; i++)
        //        //                    //    {
        //        //                    //        colDiffTwo.Add(colDiffs[i + 1] - colDiffs[i]);
        //        //                    //    }
        //        //                    //}

        //        //                    //if (-RowAllowDiifRange < rowDiffTwo.Sum() && rowDiffTwo.Sum() < RowAllowDiifRange)
        //        //                    //{
        //        //                    //    if (-ColAllowDiifRange < colDiffTwo.Sum() && colDiffTwo.Sum() < ColAllowDiifRange)
        //        //                    //    {
        //        //                    //        imageOffset.OffsetRowValue = rowDiffs.Average();
        //        //                    //        imageOffset.OffsetColValue = colDiffs.Average();
        //        //                    //        imageOffset.IteraNum = iteraNum;

        //        //                    //        matchResult.ImageOffsets.Add(imageOffset);

        //        //                    //        matchLocation.MatchLocaRow += rowDiffs.Average();
        //        //                    //        matchLocation.MatchLocaCol += colDiffs.Average();

        //        //                    //        matchLocation.MatchColMakeUpValue = colDiffs.Average();
        //        //                    //        matchLocation.MatchRowMakeUpValue = rowDiffs.Average();


        //        //                    //        stringBuilder.Append("第" + iteraNum + "次迭代计算成功:\r\n" + "行补偿:" + rowDiffs.Average() + "\r\n" + "列补偿:" + colDiffs.Average() + "\r\n");

        //        //                    //    }
        //        //                    //    else
        //        //                    //    {
        //        //                    //        if (rowDiffs.Count > 2)
        //        //                    //        {
        //        //                    //            rowDiffs.Remove(rowDiffs.Max()); rowDiffs.Remove(rowDiffs.Min());
        //        //                    //            colDiffs.Remove(colDiffs.Max()); colDiffs.Remove(colDiffs.Min());
        //        //                    //            goto AdjoinCal;
        //        //                    //        }
        //        //                    //        else
        //        //                    //        {
        //        //                    //            if (iteraNum <= inspectPlatParam.LocationMakeUpParam.IteraCount)
        //        //                    //            {
        //        //                    //                goto CalLocaDiff;
        //        //                    //            }
        //        //                    //        }
        //        //                    //    }
        //        //                    //}
        //        //                    //else
        //        //                    //{
        //        //                    //    //从高到低排序，
        //        //                    //    if (rowDiffs.Count > 2)
        //        //                    //    {
        //        //                    //        rowDiffs.Remove(rowDiffs.Max()); rowDiffs.Remove(rowDiffs.Min());
        //        //                    //        colDiffs.Remove(colDiffs.Max()); colDiffs.Remove(colDiffs.Min());
        //        //                    //        goto AdjoinCal;
        //        //                    //    }
        //        //                    //    else
        //        //                    //    {
        //        //                    //        if (iteraNum <= inspectPlatParam.LocationMakeUpParam.IteraCount)
        //        //                    //        {
        //        //                    //            goto CalLocaDiff;
        //        //                    //        }
        //        //                    //    }
        //        //                    //}
        //        //                    #endregion

        //        //                    double rowAverage = rowDiffs.Average();
        //        //                    if (-RowAllowDiifRange < rowAverage && rowAverage < RowAllowDiifRange)
        //        //                    {
        //        //                        double colAverage = colDiffs.Average();
        //        //                        if (-ColAllowDiifRange < colAverage && colAverage < ColAllowDiifRange)
        //        //                        {
        //        //                            imageOffset.OffsetRowValue = rowAverage;
        //        //                            imageOffset.OffsetColValue = colAverage;
        //        //                            imageOffset.IteraNum = iteraNum;

        //        //                            matchResult.ImageOffsets.Add(imageOffset);

        //        //                            matchLocation.MatchLocaRow += rowAverage;
        //        //                            matchLocation.MatchLocaCol += colAverage;

        //        //                            matchLocation.MatchColMakeUpValue = colAverage;
        //        //                            matchLocation.MatchRowMakeUpValue = rowAverage;


        //        //                            stringBuilder.Append("第" + iteraNum + "次迭代计算成功:\r\n" + "行补偿:" + rowDiffs.Average() + "\r\n" + "列补偿:" + colDiffs.Average() + "\r\n");

        //        //                        }
        //        //                        else
        //        //                        {
        //        //                            if (rowDiffs.Count > 2)
        //        //                            {
        //        //                                rowDiffs.Remove(rowDiffs.Max()); rowDiffs.Remove(rowDiffs.Min());
        //        //                                colDiffs.Remove(colDiffs.Max()); colDiffs.Remove(colDiffs.Min());
        //        //                                goto AdjoinCal;
        //        //                            }
        //        //                            else
        //        //                            {
        //        //                                if (iteraNum <= inspectPlatParam.LocationMakeUpParam.IteraCount)
        //        //                                {
        //        //                                    goto CalLocaDiff;
        //        //                                }
        //        //                            }
        //        //                        }
        //        //                    }
        //        //                    else
        //        //                    {
        //        //                        //从高到低排序，
        //        //                        if (rowDiffs.Count > 2)
        //        //                        {
        //        //                            rowDiffs.Remove(rowDiffs.Max()); rowDiffs.Remove(rowDiffs.Min());
        //        //                            colDiffs.Remove(colDiffs.Max()); colDiffs.Remove(colDiffs.Min());
        //        //                            goto AdjoinCal;
        //        //                        }
        //        //                        else
        //        //                        {
        //        //                            if (iteraNum <= inspectPlatParam.LocationMakeUpParam.IteraCount)
        //        //                            {
        //        //                                goto CalLocaDiff;
        //        //                            }
        //        //                        }
        //        //                    }

        //        //                }
        //        //                else
        //        //                {
        //        //                    stringBuilder.Append("第" + iteraNum + "次迭代,未匹配到合适晶粒\r\n");
        //        //                    if (iteraNum <= inspectPlatParam.LocationMakeUpParam.IteraCount)
        //        //                    {
        //        //                        goto CalLocaDiff;
        //        //                    }
        //        //                }

        //        //            }
        //        //            else
        //        //            {
        //        //                stringBuilder.Append("第" + iteraNum + "次迭代,未匹配到晶粒\r\n");
        //        //                if (iteraNum <= inspectPlatParam.LocationMakeUpParam.IteraCount)
        //        //                {
        //        //                    goto CalLocaDiff;
        //        //                }
        //        //            }
        //        //            mes += stringBuilder.ToString();
        //        //        }
        //        //    }
        //        //}
        //        #endregion
        //        aimRegion.Dispose();
        //        aimImg.Dispose();
        //        PointRegion.Dispose();

        //    }
        //    catch (Exception ex)
        //    {
        //        Log.Error("定位补偿功能异常" + ex.ToString());
        //    }
        //}
        #endregion


        /// <summary>
        /// 获取两点距离
        /// </summary>
        /// <param name="A_x"></param>
        /// <param name="A_y"></param>
        /// <param name="B_x"></param>
        /// <param name="B_y"></param>
        /// <returns></returns>
        private double GetDistance(double A_x, double A_y, double B_x, double B_y)
        {
            double x = Math.Abs(B_x - A_x);
            double y = Math.Abs(B_y - A_y);
            return Math.Sqrt(x * x + y * y);
        }

        /// <summary>
        /// 进行匹配，并且获得匹配时进行过处理的图像
        /// </summary>
        /// <param name="imgs">图像</param>
        /// <param name="dealImages">预处理图像</param>
        /// <param name="matchResult">匹配结果</param>
        /// <param name="mes">消息</param>
        /// <returns></returns>
        public bool GetMatchDealImage(List<HObject> imgs,string matchName, out HObject dealImages, out string mes)
        {
            mes = "";
            dealImages = new HObject();
            MatchMeths.MatchItem matchItem = globalMatchMeths.FirstOrDefault(s => s.Name == matchName);
            if (matchItem != null)
            {
                if (imgs.Count> matchItem.GetMatchParam().ImageIndex)
                {
                    if (!matchItem.DealImage(imgs[matchItem.GetMatchParam().ImageIndex], matchItem.GetMatchParam(), out dealImages))
                    {
                        return false;
                    }
                    else
                    {
                        return true;
                    }
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }
        #endregion

        #region 定位方法
        /// <summary>
        /// 传入一组图像，再根据选中的检测项进行匹配
        /// </summary>
        /// <param name="imgs"></param>
        /// <param name="matchResult"></param>
        /// <returns></returns>
        public InspectRunStatus StartMatch(List<HObject> imgs, out MatchMeths.MatchResultCol matchResultCol, out string mes, string matchReusltType = "All")
        {
            mes = "";
            InspectRunStatus status = InspectRunStatus.未设定定位项;
            matchResultCol = new MatchMeths.MatchResultCol();
            matchResultCol.CryWidth = inspectPlatParam.CryImgWidth;
            matchResultCol.CryHeight = inspectPlatParam.CryImgHeight;

            try
            {
                foreach (MatchMeths.MatchItem item in globalMatchMeths)
                {
                    if (matchReusltType!="All")
                    {
                        if (matchReusltType == item.Name)
                        {
                            if (item.GetMatchParam().IsUse)
                            {
                                MatchMeths.MatchResult matchResultItem = new MatchMeths.MatchResult(item.Name);

                                item.StartMatch(imgs, ref matchResultItem);
                                matchResultCol.AddMatchResult(matchResultItem);
                            }
                        }

                    }
                    else
                    {
                        if (item.GetMatchParam().IsUse)
                        {
                            MatchMeths.MatchResult matchResultItem = new MatchMeths.MatchResult(item.Name);

                            item.StartMatch(imgs, ref matchResultItem);
                            matchResultCol.AddMatchResult(matchResultItem);
                        }

                    }
                }

                matchResultCol.GetCryInspectPoints();
                //if (status == InspectRunStatus.检测正常)
                //{
                //    //启用定位补偿,启用时需保证每道光都做过定位模板
                //    if (inspectPlatParam.LocationMakeUpParam.UseLocationMakeUp)
                //    {
                //        SW_timeFuction.Restart();
                //        if (matchResult.DRows.Count > 0)
                //        {
                //            CalLocaDiff1(imgs, width, height, ref matchResult, out mes);
                //        }
                //        matchResult.StageTime.Add("定位补偿:" + SW_timeFuction.ElapsedMilliseconds);
                //        SW_timeFuction.Stop();
                //    }
                //}
                status = InspectRunStatus.检测正常;


                return status;
            }
            catch (Exception ex)
            {
                Log.Error("进行定位出现异常");
                Log.Exception(ex);
                return InspectRunStatus.定位失败;
            }
        }

        /// <summary>
        /// 传入一组图像，再根据选中的检测项进行匹配
        /// </summary>
        /// <param name="imgs"></param>
        /// <param name="matchResult"></param>
        /// <returns></returns>
        public InspectRunStatus StartSingleImgMatch(HObject img, out MatchMeths.MatchResultCol matchResultCol, out string mes,string matchName= "", double AngleStartRad = 0, double AngleExtentRad = 0, double numMatches = 0, double score =0 )
        {
            mes = "";
            InspectRunStatus status = InspectRunStatus.未设定定位项;
            matchResultCol = new MatchMeths.MatchResultCol();
            try
            {
                MatchMeths.MatchItem item = null;
                if (matchName == string.Empty)
                {
                    item = globalMatchMeths[0];
                }
                else
                {
                    item = globalMatchMeths.FirstOrDefault(s => s.Name == matchName);
                }

                if (item != null)
                {
                    if (item.GetMatchParam().IsUse)
                    {
                        MatchMeths.MatchResult matchResultItem = new MatchMeths.MatchResult(item.Name);

                        item.StartSingleImageMatch(img, ref matchResultItem);
                        matchResultCol.AddMatchResult(matchResultItem);
                        matchResultCol.GetCryInspectPoints();
                    }
                }
                else
                {
                    status = InspectRunStatus.定位项名称不存在;
                }
              
                status = InspectRunStatus.检测正常;


                return status;
            }
            catch (Exception ex)
            {
                Log.Error("StartMatch()异常");
                Log.Exception(ex);
                return InspectRunStatus.定位失败;
            }
        }


        /// <summary>
        /// 传入一组图像，再根据选中的检测项进行匹配
        /// </summary>
        /// <param name="imgs"></param>
        /// <param name="matchResult"></param>
        /// <returns></returns>
        public InspectRunStatus StartSingleImgMatch(HObject img, out MatchMeths.MatchResult matchResult, out string mes, string matchName = "", double AngleStartRad = 0, double AngleExtentRad = 0, double numMatches = 0, double score = 0)
        {
            mes = "";
            InspectRunStatus status = InspectRunStatus.未设定定位项;
            matchResult = null;
            try
            {
                MatchMeths.MatchItem item = null;
                if (matchName == string.Empty)
                {
                    item = globalMatchMeths[0];
                }
                else
                {
                    item = globalMatchMeths.FirstOrDefault(s => s.Name == matchName);
                }

                if (item != null)
                {
                    if (item.GetMatchParam().IsUse)
                    {
                        matchResult = new MatchMeths.MatchResult(item.Name);

                        item.StartSingleImageMatch(img, ref matchResult);
                      
                    }
                }
                else
                {
                    status = InspectRunStatus.定位项名称不存在;
                }

                status = InspectRunStatus.检测正常;


                return status;
            }
            catch (Exception ex)
            {
                Log.Error("StartMatch()异常");
                Log.Exception(ex);
                return InspectRunStatus.定位失败;
            }
        }

        public MatchMeths.MatchRunStatus StartMatchOnly(List<HObject> imgs, out MatchMeths.MatchResult matchResult, string matchReultType, double AngleStartRad = 0, double AngleExtentRad = 0, int numMatches = 0, double score = 0)
        {

            MatchMeths.MatchRunStatus status = MatchMeths.MatchRunStatus.定位正常;
            matchResult = new MatchMeths.MatchResult();



            try
            {

                MatchMeths.MatchItem matchItem = globalMatchMeths.FirstOrDefault(s => s.GetMatchParam().IsUse);
                if (matchItem != null)
                {
                    status = matchItem.StartMatchOnly(imgs[matchItem.GetMatchParam().ImageIndex], ref matchResult, matchReultType, AngleStartRad, AngleExtentRad, numMatches, score);
                }
                else
                {
                    status = MatchMeths.MatchRunStatus.未设定定位项;
                }

                //if (status == InspectRunStatus.检测正常)
                //{
                //    //启用定位补偿,启用时需保证每道光都做过定位模板
                //    if (inspectPlatParam.LocationMakeUpParam.UseLocationMakeUp)
                //    {
                //        SW_timeFuction.Restart();
                //        if (matchResult.DRows.Count > 0)
                //        {
                //            CalLocaDiff1(imgs, width, height, ref matchResult, out mes);
                //        }
                //        matchResult.StageTime.Add("定位补偿:" + SW_timeFuction.ElapsedMilliseconds);
                //        SW_timeFuction.Stop();
                //    }
                //}


                return status;
            }
            catch (Exception ex)
            {
                Log.Error("StartMatchOnly()异常");
                Log.Exception(ex);
                return MatchMeths.MatchRunStatus.定位异常;
            }
        }


        public HObject GetMatchShapeModelContour(string name,out int color)
        {
            MatchMeths.MatchItem matchItem = globalMatchMeths.FirstOrDefault(s => s.Name == name);
            if(matchItem!=null)
            {
                color = matchItem.GetMatchParam().Color;
                return matchItem.GetShapeModelContour();
            }
            else 
            {
                color = Color.DarkRed.ToArgb();
                return null;
            }
        }

        public bool GetMatchModelImageIndex(out int imageIndex,string matchName="")
        {
            imageIndex = -1;
            if (globalMatchMeths.Count == 0)
            {
                return false;
            }
            if (matchName=="")
            {
                imageIndex = globalMatchMeths[0].GetMatchParam().ImageIndex;
                return true;
            }
            else
            {
                MatchMeths.MatchItem matchItem = globalMatchMeths.FirstOrDefault(s => s.Name == matchName);
                if (matchItem!=null)
                {
                    imageIndex = matchItem.GetMatchParam().ImageIndex;
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }
     
        #endregion

        #region 检测台数据获取方法
        
        ///<summary>
        /// 获取用于检测得道次数目 
        /// </summary>
        /// <returns></returns>
        public int GetInspectItemCount()
        {
            int count = 0;
            foreach (VisionInspectItem item in InspectItems)
            {
                if (item.inspectItemParam.UseToInspect)
                {
                    count++;
                }
            }
            return count;
        }
        public bool GetMatchModelLoca(string matchName, out double row,out double col,out double angle)
        {
            row = 0;
            col = 0;
            angle = 0;
            if (globalMatchMeths.Count>0)
            {
                MatchMeths.MatchItem matchItem = globalMatchMeths.FirstOrDefault(s => s.Name == matchName);

                if (matchItem!=null)
                {
                    row = matchItem.GetMatchParam().MatchBaseLocaRow;
                    col = matchItem.GetMatchParam().MatchBaseLocaCol;
                    angle = matchItem.GetMatchParam().MatchBaseLocaPhi;
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                row = 0;
                col = 0;
                angle = 0;
                return false;
            }
        
        }


        /// <summary>
        /// 获取定位的提取范围
        /// </summary>
        public void ShowMatchArea(List<HObject> imgs,string matchName ,out HObject matchArea)
        {
            matchArea = new HObject();
            MatchMeths.MatchItem matchItem = globalMatchMeths.FirstOrDefault(s => s.Name == matchName);
            if (matchItem!=null)
            {
                if (imgs.Count> matchItem.GetMatchParam().ImageIndex)
                {
                    matchArea.Dispose();
                    matchItem.ShowMatchArea(imgs[matchItem.GetMatchParam().ImageIndex], out matchArea);
                }
              
            }
        }

        /// <summary>
        /// 获取定位的提取范围
        /// </summary>
        public void ShowMatchSearchArea(string matchName,out HObject matchArea)
        {
            matchArea = new HObject();
            MatchMeths.MatchItem matchItem = globalMatchMeths.FirstOrDefault(s => s.Name == matchName);
            if (matchItem != null)
            {
                matchArea.Dispose();
                matchItem.ShowMatchSearchArea(out matchArea);
            }
        }

        /// <summary>
        /// 根据传入名称返回与名称一致的检测项
        /// </summary>
        /// <param name="Name"></param>
        /// <returns></returns>
        public bool GetInspectItem(string Name, out VisionInspectItem Inspect)
        {
            Inspect = null;
            foreach (var item in InspectItems)
            {
                if (item.InspectItemName == Name)
                {
                    Inspect = item;
                    return true;
                }
            }
            return false;
        }
    

        public InspectMeths.ICOTInspectMeth GetMethByBin(string value)
        {

            try
            {
                foreach (VisionInspectItem item in InspectItems)
                {
                    foreach (VisionInspectDieType dieType in item.dieTypes)
                    {

                        foreach (VisionInspectDie die in dieType.Dies)
                        {
                            foreach (CartoonRegion region in die.regions)
                            {
                                InspectMeths.ICOTInspectMeth meth = region.InspectMeths.Find(s => s.GetBaseParam().MethNGBin.Equals(value));
                                if (meth != null)
                                {
                                    return meth;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {

            }


            return null;
        }

        /// <summary>
        /// 获取该检测台有的检测方法名称列表。
        /// </summary>
        /// <returns></returns>
        public List<MethPriorityManager.Priority> GetInspectMethPriority()
        {
            return inspectPlatParam.methPriorityManager.meths;
        }
        /// <summary>
        /// 获取该检测台有的检测方法名称列表。
        /// </summary>
        /// <returns></returns>
        public List<string> GetInspectMethList()
        {
            List<string> InspectMeths = new List<string>();
            foreach (var inspectItem in InspectItems)
            {
                foreach (var dietype in inspectItem.dieTypes)
                {
                    foreach (var die in dietype.Dies)
                    {
                        foreach (var region in die.regions)
                        {
                            if (region is CartoonRegion)
                            {
                                CartoonRegion cartoonRegion = region as CartoonRegion;
                                foreach (var meth in cartoonRegion.InspectMeths)
                                {
                                    if (meth is InspectMeths.IDeepDefectMeth)
                                    {
                                        InspectMeths.IDeepDefectMeth deepDefectMeth = meth as InspectMeths.IDeepDefectMeth;
                                        List<InspectMeths.DefectClassifyType> defectClassifyTypes = deepDefectMeth.GetDefectType();
                                        if (defectClassifyTypes.Count>0)
                                        {
                                            foreach (var item in defectClassifyTypes)
                                            {
                                                InspectMeths.Add(inspectItem.InspectItemName + "&" + dietype.DieTypeName + "&" + die.DieName + "&" + region.RegionName + "&" + meth.GetBaseParam().MethName + "^" + item.DefectType);
                                            }
                                        }
                                        else
                                        {
                                            InspectMeths.Add(inspectItem.InspectItemName + "&" + dietype.DieTypeName + "&" + die.DieName + "&" + region.RegionName + "&" + meth.GetBaseParam().MethName + "^DefaultType");
                                        }
                                    }
                                    else
                                    {
                                        InspectMeths.Add(inspectItem.InspectItemName + "&" + dietype.DieTypeName + "&" + die.DieName + "&" + region.RegionName + "&" + meth.GetBaseParam().MethName);
                                    }
                                   
                                }
                            }
                        }
                    }
                }
            }
            return InspectMeths;
        }

        /// <summary>
        /// 获取该检测台有的检测方法名称列表。
        /// </summary>
        /// <returns></returns>
        public List<string> GetInspectMethBinList()
        {
            List<string> Bins = new List<string>();
            foreach (var inspectItem in InspectItems)
            {
                foreach (var dietype in inspectItem.dieTypes)
                {
                    foreach (var die in dietype.Dies)
                    {
                        foreach (var region in die.regions)
                        {
                            if (region is CartoonRegion)
                            {
                                CartoonRegion cartoonRegion = region as CartoonRegion;
                                foreach (var meth in cartoonRegion.InspectMeths)
                                {
                                    if (meth is InspectMeths.IDeepDefectMeth)
                                    {
                                        InspectMeths.IDeepDefectMeth deepDefectMeth = meth as InspectMeths.IDeepDefectMeth;
                                        List<InspectMeths.DefectClassifyType> defectClassifyTypes = deepDefectMeth.GetDefectType();
                                        if (defectClassifyTypes.Count > 0)
                                        {
                                            foreach (var item in defectClassifyTypes)
                                            {
                                                Bins.Add(item.DefectOutBin.ToString());
                                            }
                                        }
                                        else
                                        {
                                            Bins.Add(meth.GetBaseParam().MethNGBin.ToString());
                                        }
                                    }
                                    else
                                    {
                                        Bins.Add(meth.GetBaseParam().MethNGBin.ToString());
                                    }

                                    
                                }
                            }
                        }
                    }
                }
            }

            return Bins;
        }
        public void GetPlatRegionList(out List<string> regionList,out List<Color> colorList)
        {
            regionList = new List<string>();
            colorList = new List<Color>();
            foreach (var item in InspectItems)
            {
                foreach (var dieType in item.dieTypes)
                {
                    foreach (var die in dieType.Dies)
                    {
                        foreach (var itemRegion in die.regions)
                        {
                            if (!regionList.Contains(itemRegion.RegionName))
                            {
                                regionList.Add(itemRegion.RegionName);
                                colorList.Add(itemRegion.regionParam.RegionColor);
                            }
                        }
                    }
                }
            }
            return;
        }
        #endregion

        /// <summary>
        /// 初始化检测台的参数
        /// </summary>
        /// <returns></returns>
        private void InitParam()
        {
            try
            {
                XmlSerializer xs = new XmlSerializer(typeof(InspectPlatParam));
              
                if (File.Exists(InspectPlatPath + "\\" + PlatParamName))
                {
                    Stream stream = new FileStream(InspectPlatPath + "\\" + PlatParamName, FileMode.Open, FileAccess.Read, FileShare.Read);
                    inspectPlatParam = xs.Deserialize(stream) as InspectPlatParam;
                    stream.Close();
                }
                else
                {
                    initStatus = InitStatus.检测台目标文件不存在;
                    return;
                }
             
                if (inspectPlatParam != null)
                {
                    MuiltFuction = inspectPlatParam.MuiltDie;
                    foreach (string item in inspectPlatParam.InspectItems)
                    {
                        VisionInspectItem inspect = new VisionInspectItem(InspectPlatPath, item);
                        InspectItems.Add(inspect);
                    }
                    if (inspectPlatParam.GlobalMatchs.Count > 0)
                    {
                        for (int i = 0; i < inspectPlatParam.GlobalMatchs.Count; i++)
                        {
                            MatchMeths.MatchItem matchItem = null;
                            switch (inspectPlatParam.GlobalMatchTypes[i])
                            {
                                case MatchMeths.MatchClassType.常规定位:
                                    matchItem = new MatchMeths.MatchMeth(InspectPlatPath, inspectPlatParam.GlobalMatchs[i]);
                                    break;
                                case MatchMeths.MatchClassType.模糊定位:
                                    matchItem = new MatchMeths.NCCMatchMeth(InspectPlatPath, inspectPlatParam.GlobalMatchs[i]);
                                    break;
                                default:
                                    break;
                            }
                            globalMatchMeths.Add(matchItem);
                        }
                    }
                    else
                    {
                        MatchMeths.MatchItem matchItem = new MatchMeths.MatchMeth(InspectPlatPath, "主定位");
                        matchItem.GetMatchParam().Color = Color.Red.ToArgb();
                        inspectPlatParam.GlobalMatchs.Add("主定位");
                        inspectPlatParam.GlobalMatchTypes.Add(MatchMeths.MatchClassType.常规定位);
                        globalMatchMeths.Add(matchItem);
                    }
               
                }
                if (inspectPlatParam.methPriorityManager.GetMethPriority().Count == 0)
                {
                    inspectPlatParam.methPriorityManager.UpdateDefaultMeth(this);
                    System.Windows.Forms.MessageBox.Show("未检测到优先级设定,已分配默认优先级" + this.InspectPlatName);
                    this.SaveParam(true);
                }
            }
            catch (Exception ex)
            {
                Log.Error(inspectPlatParam.InspectPlatType.ToString() + "保存参数失败");
                Log.Exception(ex);
                initStatus = InitStatus.检测台初始化异常;
            }
        }
        /// <summary>
        /// 保存参数
        /// </summary>
        /// <returns></returns>
        public bool SaveParam(bool onlySaveSelf = false)
        {
            try
            {
                XmlSerializer xs = new XmlSerializer(typeof(InspectPlatParam));
                if (!Directory.Exists(InspectPlatPath))
                {
                    Directory.CreateDirectory(InspectPlatPath);
                }
                using (Stream stream = new FileStream(InspectPlatPath + "\\" + PlatParamName, FileMode.Create, FileAccess.Write, FileShare.Read))
                {
                    xs.Serialize(stream, inspectPlatParam);
                    stream.Close();
                }
                if (!onlySaveSelf)
                {
                    foreach (var item in InspectItems)
                    {
                        item.SaveParam();
                    }
                }
                foreach (MatchMeths.MatchItem item in globalMatchMeths)
                {
                    item.SaveParam();
                }
                InspectPlatConfig.SaveParam(platConfig);

                return true;

            }
            catch (Exception ex)
            {
                Log.Error(inspectPlatParam.InspectPlatType.ToString() + "保存参数失败");
                Log.Exception(ex);

                return false;
            }

        }

        
        /// <summary>
        /// 判断是否初始化完成
        /// </summary>
        /// <returns></returns>
        public bool IsInitFinish(out string InitMes)
        {
            bool isInitOK = true;
            InitMes = "";
            StringBuilder strb_initMes = new StringBuilder();
            try
            {
                if (initStatus!=InitStatus.初始化完成)
                {
                    strb_initMes.Append(InspectPlatName + ":" + initStatus.ToString()+"\r\n");
                    isInitOK = false;
                }
                else
                {
                    #region 判断各检测是否初始化完成
                    foreach (var inspectItem in InspectItems)
                    {
                        if (inspectItem.GetInitStatus() != InitStatus.初始化完成)
                        {
                            strb_initMes.Append(inspectItem.InspectItemName + ":" + inspectItem.GetInitStatus().ToString() + "\r\n");
                            isInitOK = false;
                        }
                        else
                        {
                            foreach (var dietype in inspectItem.dieTypes)
                            {
                                if (dietype.GetInitStatus() != InitStatus.初始化完成)
                                {
                                    strb_initMes.Append(dietype.DieTypeName + ":" + inspectItem.GetInitStatus().ToString() + "\r\n");
                                    isInitOK = false;
                                }
                                else
                                {

                                    foreach (var die in dietype.Dies)
                                    {
                                        if (die.GetInitStatus() != InitStatus.初始化完成)
                                        {
                                            strb_initMes.Append(die.DieName + ":" + die.GetInitStatus().ToString() + "\r\n");
                                            isInitOK = false;
                                        }
                                        else
                                        {
                                            #region 判断各检测项的各个区域是否初始化完成
                                            foreach (var region in die.regions)
                                            {
                                                if (region.GetInitStatus() != InitStatus.初始化完成)
                                                {
                                                    strb_initMes.Append(inspectItem.InspectItemPath + "_" + region.RegionName + ":" + region.GetInitStatus().ToString() + "\r\n");
                                                    isInitOK = false;
                                                }
                                                else
                                                {
                                                    #region 判断各区域里检测方法是否初始化完成
                                                    if (region is CartoonRegion)
                                                    {
                                                        CartoonRegion cartoonRegion = region as CartoonRegion;
                                                        foreach (var meth in cartoonRegion.InspectMeths)
                                                        {
                                                            if (meth.GetInitStatus() != InitStatus.初始化完成)
                                                            {
                                                                strb_initMes.Append(inspectItem.InspectItemPath + "_" + region.RegionName + "_" + meth.GetBaseParam().MethName + ":" + meth.GetInitStatus().ToString() + "\r\n");
                                                                isInitOK = false;
                                                            }
                                                        }
                                                    }
                                                    #endregion
                                                }
                                            }
                                            #endregion
                                        }
                                    }
                                }
                            }
                        }
                    }
                    #endregion
                }

                InitMes = strb_initMes.ToString();
                if (isInitOK)
                {
                    isInitSuccessful = true;
                }
                else
                {
                    isInitSuccessful = false;
                }
                return isInitOK;
            }
            catch (Exception ex)
            {
                InitMes = ex.ToString();
                return false;
            }
        }
  

        public void DisposeData()
        {
            foreach (VisionInspectItem item in InspectItems)
            {
                item.DisposeData();
            }
        }

        /// <summary>
        /// 彩图转三通道，灰度图
        /// </summary>
        /// <param name="rgbImg">彩色图</param>
        /// <param name="imgRed"></param>
        /// <param name="imgGreen"></param>
        /// <param name="imgBlue"></param>
        /// <param name="imgGray"></param>
        public static void RgbToGray(HObject rgbImg, out HObject imgRed, out HObject imgGreen, out HObject imgBlue, out HObject imgGray)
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

    }
    public class InspectPlatParam
    {
        /// <summary>
        /// 存取着所有检测项的名称，用来检索
        /// </summary>
        public List<string> InspectItems=new List<string>();

        /// <summary>
        /// 存取着所有定位的名称，用来检索
        /// </summary>
        public List<string> GlobalMatchs= new List<string>();
        /// <summary>
        /// 存取着所有定位的名称，用来检索
        /// </summary>
        public List<MatchMeths.MatchClassType> GlobalMatchTypes = new List<MatchMeths.MatchClassType>();

        /// <summary>
        /// 用于检测的数量
        /// </summary>
        public int InspectItemNum = 3;

        /// <summary>
        /// 检测台类型
        /// </summary>
        public InspectPlatType InspectPlatType = InspectPlatType.正检;

        /// <summary>
        /// 晶粒宽度
        /// </summary>
        public int CryImgWidth = 0;
        
        /// <summary>
        /// 晶粒高度
        /// </summary>
        public int CryImgHeight = 0;

        /// <summary>
        /// 保存NG图在本地
        /// </summary>
        [CategoryAttribute("NG图存储设置"), DisplayName("NG图存于本地过渡")]
        public bool SaveNGImgInLocal { get; set; } = false;
        /// <summary>
        /// 保存NG图在本地
        /// </summary>
        [CategoryAttribute("NG图存储设置"), DisplayName("保存所有道次图片")]
        public bool SaveAllItemImg { get; set; } = false;
        /// <summary>
        /// 保存晶粒NG图
        /// </summary>
        [CategoryAttribute("NG图存储设置"), DisplayName("启用NG图保存")]
        public bool isSaveNGCryImg { get; set; } = false;
        [CategoryAttribute("NG图存储设置"), DisplayName("NG图保存数目,0为所有")]
        public long SaveNgCryNum { get; set; } = 0;
        [CategoryAttribute("功能参数"), DisplayName("记录瑕疵数据")]
        public bool CryDefectRecord { get; set; } = false;

        [CategoryAttribute("功能参数"), DisplayName("MuiltDie")]
        public bool MuiltDie { get; set; } = false;

        /// <summary>
        /// 定位误差计算设置
        /// </summary>
        public LocationMakeUpParam LocationMakeUpParam = new LocationMakeUpParam();

        /// <summary>
        /// 检测NG优先级记录
        /// </summary>
        public MethPriorityManager methPriorityManager = new MethPriorityManager();

    }
    public class LocationMakeUpParam
    {
        /// <summary>
        /// 启用定位补偿
        /// </summary>
        public bool UseLocationMakeUp = false;
        /// <summary>
        /// 补偿检测数目
        /// </summary>
        public int MakeUpInspectNum = 5;
        /// <summary>
        /// 扩大范围
        /// </summary>
        public int DilaSize = 15;
        /// <summary>
        /// 行偏差范围
        /// </summary>
        public double RowAllowDiifRange = 10;
        /// <summary>
        /// 列偏差范围
        /// </summary>
        public double ColAllowDiifRange = 10;
        /// <summary>
        /// 忽略数目
        /// </summary>
        public int ErrorIgnoreNum = 2;
        /// <summary>
        /// 迭代数目
        /// </summary>
        public int IteraCount = 3;

        /// <summary>
        /// 相邻行偏差范围
        /// </summary>
        public double RowAdjoinRange = 10;
        /// <summary>
        /// 相邻列偏差范围
        /// </summary>
        public double ColAdjoinRange = 10;
    }
    public class CryNGImgReduced
    {
        public CryNGImgReduced(int matchRow,int matchColumn,double matchPhi,int grabRow,int grabColumn,string ngLocal)
        {
            this.MatchRow = matchRow;
            this.MatchColumn = matchColumn;
            this.MatchPhi = matchPhi;
            this.GrabRow = grabRow;
            this.GrabColumn = grabColumn;
            this.NGLocal = ngLocal;
        }

        public int MatchRow;
        public int MatchColumn;
        public double MatchPhi;
        public int GrabRow;
        public int GrabColumn;
        public string NGLocal;
     }
    public class MethPriorityManager
    {
        /// <summary>
        /// 当前保存的瑕疵优先级顺序表
        /// </summary>
        public List<Priority> meths = new List<Priority>();


        public class Priority
        {
            public Priority()
            {
            }
            public Priority(string main)
            {
                this.MainMeth = main;
            }
            public Priority(string main,string bin)
            {
                this.MainMeth = main;
                this.Bin = bin;
            }
            public string MainMeth;
            public List<string> SubMeth=new List<string>();
            public int levelIndex = 0;
            public string Bin = "";
        }

        public List<Priority> GetMethPriority()
        {
            return meths;
        }
        public bool UpdateDefaultMeth(VisionInspectPlat plat)
        {
            meths.Clear();
            List<string> dmeths = plat.GetInspectMethList();
            List<string> bin = plat.GetInspectMethBinList();
            for (int i = 0; i < dmeths.Count; i++)
            {
                meths.Add(new MethPriorityManager.Priority(dmeths[i], bin[i]));
            }
            return true;
        }

        public void JudegCryResult(CryInspectMes cryInspectMes)
        {
            List<Priority> methsP = new List<Priority>();
            List<Priority> FontmethsP = new List<Priority>();
            List<Priority> BackmethsP = new List<Priority>();
            List<CryNGMes> NGMes = cryInspectMes.GetCryNGMes();
            #region 正常获取检测优先级
            foreach (CryNGMes item in NGMes)
            {
                Priority itemData = meths.Find(s => s.MainMeth.Equals(item.CryNGLoca)||s.SubMeth.Equals(item.CryNGLoca));
                
                if (itemData != null)
                {
                    methsP.Add(itemData);
                }
                else
                {
                    cryInspectMes.Result = false;
                    cryInspectMes.NGRegionColor = Color.BlanchedAlmond.ToArgb();
                    cryInspectMes.CryNGLoca = "Error&优先级无法分配瑕疵类型:" + item.CryNGLoca;
                    cryInspectMes.CryNGReason = "优先级无法分配瑕疵类型";
                    cryInspectMes.Bin = 1999;
                    methsP.Add(new Priority("优先级无法分配:" + item.CryNGLoca));
                }
             
            }
            if (methsP.Count == 0)
            {
                cryInspectMes.Result = false;
                cryInspectMes.NGRegionColor = Color.BlanchedAlmond.ToArgb();
                cryInspectMes.CryNGLoca = "Error&优先级无法分配瑕疵类型";
                cryInspectMes.CryNGReason = "优先级无法分配瑕疵类型";
                cryInspectMes.Bin = 1999;
            }
            else
            {
                if (methsP.Count > 1)
                {
                    methsP.Sort((x, y) =>
                    {
                        if (x.levelIndex < y.levelIndex)
                        {
                            return -1;
                        }
                        else
                        {
                            return 1;
                        }
                    });
                }

                Priority priority = null;
                bool findSub = false;
                foreach (Priority item1 in methsP)
                {
                    priority = item1;
                    if (item1.SubMeth.Count > 0)
                    {
                        findSub = true;
                        foreach (string subItem in item1.SubMeth)
                        {
                            if (NGMes.Find(s => s.CryNGLoca.Contains(subItem)) == null)
                            {
                                findSub = false;
                                break;
                            }
                        }
                        if (findSub)
                        {
                            break;
                        }
                    }
                    else
                    {
                        break;
                    }
                }


                CryNGMes item = NGMes.Find(s => s.CryNGLoca.Equals(priority.MainMeth));
                if (item != null)
                {
                    cryInspectMes.Result = false;
                    cryInspectMes.NGRegionColor = item.NGRegionColor;
                    cryInspectMes.CryNGLoca = item.CryNGLoca;
                    cryInspectMes.CryNGReason = item.CryNGReason;
                    cryInspectMes.Bin = item.Bin;
                }



                //}
                //else
                //{

                //    Priority priority = methsP.First();
                //    if (priority.SubMeth.Count > 0)
                //    {
                //        foreach (string subItem in priority.SubMeth)
                //        {
                //            if (NGMes.Find(s => s.CryNGLoca.Contains(subItem)) == null)
                //            {
                //                return;
                //            }

                //        }

                //    }

                //    CryNGMes item = NGMes.Find(s => s.CryNGLoca.Contains(priority.MainMeth));
                //    if (item!=null)
                //    {
                //        cryInspectMes.Result = false;
                //        cryInspectMes.NGRegionColor = item.NGRegionColor;
                //        cryInspectMes.CryNGLoca = item.CryNGLoca;
                //        cryInspectMes.CryNGReason = item.CryNGReason;
                //        cryInspectMes.Bin = item.Bin;
                //    }

                //}
            }
            cryInspectMes.CryNGMes = NGMes;
            cryInspectMes.SortCryNGMes = methsP;
            #endregion
            #region 仅正面结果优先级
            List<CryNGMes> fontCryMes = NGMes.FindAll(s => s.ResultDataType == ResultDataType.正面);
            if (fontCryMes != null)
            {
                foreach (CryNGMes item in fontCryMes)
                {
                 
                    Priority itemData = meths.Find(s => s.MainMeth.Contains(item.CryNGLoca));
                    if (itemData != null)
                    {
                        FontmethsP.Add(itemData);
                    }
                    else
                    {
                        cryInspectMes.FontResult = false;
                        cryInspectMes.FontNGRegionColor = Color.BlanchedAlmond.ToArgb();
                        cryInspectMes.FontCryNGLoca = "Error&优先级无法分配瑕疵类型:" + item.CryNGLoca;
                        cryInspectMes.FontCryNGReason = "优先级无法分配瑕疵类型";
                        cryInspectMes.FontBin = 1999;
                        FontmethsP.Add(new Priority("优先级无法分配:" + item.CryNGLoca));
                    }
                  
                }
                if (FontmethsP.Count == 0)
                {
                
                }
                else
                {
                    if (FontmethsP.Count > 1)
                    {
                        FontmethsP.Sort((x, y) =>
                        {
                            if (x.levelIndex < y.levelIndex)
                            {
                                return -1;
                            }
                            else
                            {
                                return 1;
                            }
                        });

                        Priority priority = FontmethsP.First();
                        if (priority.SubMeth.Count > 0)
                        {
                            foreach (string subItem in priority.SubMeth)
                            {
                                if (fontCryMes.Find(s => s.CryNGLoca.Contains(subItem)) == null)
                                {
                                    return;
                                }

                            }

                        }

                        CryNGMes item = fontCryMes.Find(s => s.CryNGLoca.Contains(priority.MainMeth));
                        if (item != null)
                        {
                            cryInspectMes.FontResult = false;
                            cryInspectMes.FontNGRegionColor = item.NGRegionColor;
                            cryInspectMes.FontCryNGLoca = item.CryNGLoca;
                            cryInspectMes.FontCryNGReason = item.CryNGReason;
                            cryInspectMes.FontBin = item.Bin;
                        }

                    }
                    else
                    {

                        Priority priority = FontmethsP.First();
                        if (priority.SubMeth.Count > 0)
                        {
                            foreach (string subItem in priority.SubMeth)
                            {
                                if (fontCryMes.Find(s => s.CryNGLoca.Contains(subItem)) == null)
                                {
                                    return;
                                }

                            }

                        }

                        CryNGMes item = fontCryMes.Find(s => s.CryNGLoca.Contains(priority.MainMeth));
                        if (item != null)
                        {
                            cryInspectMes.FontResult = false;
                            cryInspectMes.FontNGRegionColor = item.NGRegionColor;
                            cryInspectMes.FontCryNGLoca = item.CryNGLoca;
                            cryInspectMes.FontCryNGReason = item.CryNGReason;
                            cryInspectMes.FontBin = item.Bin;
                        }

                    }
                }
                cryInspectMes.FontSortCryNGMes = FontmethsP;
            }
          
            #endregion
            #region 仅背面结果优先级
            List<CryNGMes> backCryMes = NGMes.FindAll(s => s.ResultDataType == ResultDataType.背面);
            if (backCryMes != null)
            {
                foreach (CryNGMes item in backCryMes)
                {

                    Priority itemData = meths.Find(s => s.MainMeth.Contains(item.CryNGLoca));
                    if (itemData != null)
                    {
                        BackmethsP.Add(itemData);
                    }
                    else
                    {
                        cryInspectMes.BackResult = false;
                        cryInspectMes.BackNGRegionColor = Color.BlanchedAlmond.ToArgb();
                        cryInspectMes.BackCryNGLoca = "Error&优先级无法分配瑕疵类型:" + item.CryNGLoca;
                        cryInspectMes.BackCryNGReason = "优先级无法分配瑕疵类型";
                        cryInspectMes.BackBin = 1999;
                        BackmethsP.Add(new Priority("优先级无法分配:" + item.CryNGLoca));
                    }

                }
                if (BackmethsP.Count == 0)
                {
                   
                }
                else
                {
                    if (BackmethsP.Count > 1)
                    {
                        BackmethsP.Sort((x, y) =>
                        {
                            if (x.levelIndex < y.levelIndex)
                            {
                                return -1;
                            }
                            else
                            {
                                return 1;
                            }
                        });

                        Priority priority = BackmethsP.First();
                        if (priority.SubMeth.Count > 0)
                        {
                            foreach (string subItem in priority.SubMeth)
                            {
                                if (backCryMes.Find(s => s.CryNGLoca.Contains(subItem)) == null)
                                {
                                    return;
                                }

                            }

                        }

                        CryNGMes item = backCryMes.Find(s => s.CryNGLoca.Contains(priority.MainMeth));
                        if (item != null)
                        {
                            cryInspectMes.BackResult = false;
                            cryInspectMes.BackNGRegionColor = item.NGRegionColor;
                            cryInspectMes.BackCryNGLoca = item.CryNGLoca;
                            cryInspectMes.BackCryNGReason = item.CryNGReason;
                            cryInspectMes.BackBin = item.Bin;
                        }

                    }
                    else
                    {

                        Priority priority = BackmethsP.First();
                        if (priority.SubMeth.Count > 0)
                        {
                            foreach (string subItem in priority.SubMeth)
                            {
                                if (backCryMes.Find(s => s.CryNGLoca.Contains(subItem)) == null)
                                {
                                    return;
                                }

                            }

                        }

                        CryNGMes item = backCryMes.Find(s => s.CryNGLoca.Contains(priority.MainMeth));
                        if (item!=null)
                        {
                            cryInspectMes.BackResult = false;
                            cryInspectMes.BackNGRegionColor = item.NGRegionColor;
                            cryInspectMes.BackCryNGLoca = item.CryNGLoca;
                            cryInspectMes.BackCryNGReason = item.CryNGReason;
                            cryInspectMes.BackBin = item.Bin;
                        }
                     
                    }
                }
                cryInspectMes.BackSortCryNGMes = BackmethsP;
            }
            #endregion
        }

        public void AddPriorityMeth(string methName,string bin)
        {
            meths.Add(new Priority(methName,bin));
        }
        public bool Contain(string methName)
        {
            if (meths.Find(s => s.MainMeth.Equals(methName))!=null)
            {
                return true;
            } 
            else
            {
                return false;
            }
        }
        public void DeletePriorityMeth(string itenName, string regionName, string methName)
        {
            string mes = itenName + "&" + regionName + "&" + methName;
            Priority item = meths.Find(s => s.MainMeth.Contains(mes));
            if (item != null)
            {
                meths.Remove(item);
            }
        }
    }

    public class InspectConfigModel
    {

        public List<ItemModel> ItemModels = new List<ItemModel>();

        public class ItemModel
        {
            public ItemModel(string name)
            {
                Name = name;
            }

            public string Name = "";
            //public List<RegionModel> RegionModels = new List<RegionModel>();
            public List<DieTypeModel> DieTypeModels = new List<DieTypeModel>();

        }

        public class DieTypeModel
        {
            public  DieTypeModel(string name,int color)
            {
                Name = name;
                Color = color;
            }

            public string Name = "";
            public int Color = 0;
            public List<DieModel> DieModels = new List<DieModel>();
        }

        public class DieModel
        {
            public DieModel(string name)
            {
                Name = name;
            }

            public string Name = "";
            public List<RegionModel> RegionModels = new List<RegionModel>();

        }
        public class RegionModel
        {
            public RegionModel(string name, int color)
            {
                Name = name;
                Color = color;
            }
            public string Name = "";
            public int Color = 0;
            public List<string> MethName = new List<string>();
            public List<InspectMethType> MethType = new List<InspectMethType>();
        }

    }


    public class InspectPlatConfig
    {
        public enum SystemLevel
        {
            基础方式,
            进阶方式,
            全开放式,
        }
        public enum  AnalyzeUnit
        {
            pixel,
            um,
        }

        [XmlIgnore]
        static string paramFilePath = AppDomain.CurrentDomain.BaseDirectory + "\\Param\\InspectPlatConfig.xml";
       


        /// <summary>
        /// 像素大小
        /// </summary>
        public double PixelSize { get; set; } = -1.111;

        /// <summary>
        /// 该检测区域的颜色
        /// </summary>
        [XmlIgnore]
        public Color OKCryColor
        {
            get { return Color.FromArgb(_okCryColor); }
            set { _okCryColor = value.ToArgb(); }
        }

        [XmlElement("OKCryColor")]
        public int _okCryColor = -16760832;

        ///// <summary>
        ///// 保存晶粒NG图
        ///// </summary>
        //public bool isSaveNGCryImg = false;
        ///// <summary>
        ///// 瑕疵数目
        ///// </summary>
        //public long SaveNgCryNum { get; set; } = 20;

        /// <summary>
        /// 统计单位
        /// </summary>
        public int mAnalyzeUnit { get; set; } = (int)AnalyzeUnit.pixel;
        /// <summary>
        /// 统计单位
        /// </summary>
        public int mSystemLevel { get; set; } = (int)SystemLevel.全开放式;

        public static bool SaveParam(InspectPlatConfig platConfig)
        {
            try
            {
                XmlSerializer xsInspect = new XmlSerializer(typeof(InspectPlatConfig));
                using (Stream stream = new FileStream(paramFilePath, FileMode.Create, FileAccess.Write, FileShare.Read))
                {
                    xsInspect.Serialize(stream, platConfig);
                    stream.Close();
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
          
        }
       
        public static InspectPlatConfig Load()
        {
            try
            {
                XmlSerializer xs = new XmlSerializer(typeof(InspectPlatConfig));
                InspectPlatConfig item = null;
                if (File.Exists(paramFilePath))
                {
                    Stream stream = new FileStream(paramFilePath, FileMode.Open, FileAccess.Read, FileShare.Read);
                    item = xs.Deserialize(stream) as InspectPlatConfig;
                    stream.Close();
                }
                else
                {
                    System.Windows.Forms.MessageBox.Show("加载检测台公共参数文件路径不存在，位置:" + paramFilePath);
                    item = new InspectPlatConfig();
                }
                return item;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("加载检测台公共参数文件，加载位置:" + paramFilePath);
                System.Windows.Forms.MessageBox.Show("加载检测台公共参数文件" + ex.ToString());
                return new InspectPlatConfig();
            }

        }

      
    }
 
}
