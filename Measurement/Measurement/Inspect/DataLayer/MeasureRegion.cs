using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using InspectionSystem.MatchMeths;

namespace Measurement
{
    public enum RegionType
    {
        Rect1,
        Rect2,
        Circle,
        Line,
    }
    public class InspectMeasureRegion
    {
        public InspectMeasureRegion(string inspectItemPath, string regionName, LogNetD.ILogNet logNet = null)
        {
            try
            {
                RegionName = regionName;
                RegionDir = inspectItemPath + "\\" + regionName;

                if (logNet != null)
                {
                    this.logNet = logNet;
                }
                if (InitParam())
                {
                    regionParam.RegionName = regionName; ;
                }
            }
            catch (Exception ex)
            {
                initStatus = InitStatus.检测区域初始化异常;
                if (this.logNet != null)
                {
                    logNet.WriteError(regionName + "初始化异常");
                    logNet.WriteException(ex);
                }
            }


        }
        public InspectMeasureRegion(string inspectItemPath, string regionName, Color regionColor, LogNetD.ILogNet logNet = null, int regionIndex = 0)
        {
            try
            {
                if (logNet != null)
                {
                    this.logNet = logNet;
                }

                RegionName = regionName;
                RegionDir = inspectItemPath + "\\" + regionName;

                InitParam();

                regionParam.RegionColor = regionColor;
                regionParam.RegionName = regionName;
                if (regionIndex != 0)
                {
                    regionParam.RegionIndex = regionIndex;

                }
            }
            catch (Exception ex)
            {
                initStatus = InitStatus.检测区域初始化异常;
                if (this.logNet != null)
                {
                    logNet.WriteError(regionName + "初始化异常");
                    logNet.WriteException(ex);
                }
            }
        }
        protected bool InitParam()
        {
            XmlSerializer xs = new XmlSerializer(typeof(RegionParam));

            if (!Directory.Exists(RegionDir))
            {
                Directory.CreateDirectory(RegionDir);
            }
            if (File.Exists(RegionDir + "\\" + "Param.xml"))
            {
                using (Stream stream = new FileStream(RegionDir + "\\" + "Param.xml", FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    regionParam = xs.Deserialize(stream) as RegionParam;
                    stream.Close();
                }
            }
            else
            {
                initStatus = InitStatus.检测区域参数文件不存在;
                return false;
            }
            //加载区域
            if (File.Exists(RegionDir + "\\" + "InspectRegion.hobj"))
            {
                HOperatorSet.ReadRegion(out ho_InspectMeasureRegion, RegionDir + "\\" + "InspectRegion.hobj");
            }
            else
            {
                initStatus = InitStatus.检测区域未进行定义;
                return false;
            }

            return true;
        }
        public bool SaveInspectRegion()
        {
            try
            {
                XmlSerializer xs = new XmlSerializer(typeof(RegionParam));

                if (!Directory.Exists(RegionDir))
                {
                    Directory.CreateDirectory(RegionDir);
                }
                using (Stream stream = new FileStream(RegionDir + "\\" + "Param.xml", FileMode.Create, FileAccess.Write, FileShare.Read))
                {
                    xs.Serialize(stream, regionParam);
                    stream.Close();
                }

                if (File.Exists(RegionDir + "\\InspectRegion.hobj"))
                {
                    File.Delete(RegionDir + "\\InspectRegion.hobj");
                }
                HOperatorSet.WriteRegion(ho_InspectMeasureRegion, RegionDir + "\\InspectRegion.hobj");

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        
        public void SaveParam()
        {
            try
            {
                try
                {
                    //SaveInspectRegion();
                    XmlSerializer xs = new XmlSerializer(typeof(RegionParam));

                    if (!Directory.Exists(RegionDir))
                    {
                        Directory.CreateDirectory(RegionDir);
                    }
                    using (Stream stream = new FileStream(RegionDir + "\\" + "Param.xml", FileMode.Create, FileAccess.Write, FileShare.Read))
                    {
                        xs.Serialize(stream, regionParam);
                        stream.Close();
                    }
                }
                catch (FileNotFoundException) { }

 
            }
            catch (Exception ex)
            {

            }
        }
        public bool DeleteParamFile()
        {
            try
            {
                if (Directory.Exists(RegionDir))
                {
                    Directory.Delete(RegionDir, true);
                }
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }
        /// <summary>
        /// 区域名称，为了给检测使用，应与外部的区域名称保持一致,不主动改动
        /// </summary>
        public string RegionName;
        /// <summary>
        /// 该区域路径
        /// </summary>
        public string RegionDir;

        public HObject ho_InspectMeasureRegion = new HObject();
        /// <summary>
        /// 区域参数
        /// </summary>
        public RegionParam regionParam = new RegionParam();
        //绘制区域参数
        public RegionDrawParam regionDrawParam = new RegionDrawParam();
        /// <summary>
        /// 日志对象
        /// </summary>
        public LogNetD.ILogNet logNet;
        /// <summary>
        /// 初始化状态
        /// </summary>
        public InitStatus initStatus;
        /// <summary>
        /// 该区域NG时Bin值
        /// </summary>
        public int NGBin = 0;

        /// <summary>
        /// 第几区,不代表实际检测的顺序
        /// </summary>
        public int RegionIndex;
    }
    public class RegionParam
    {

        /// <summary>
        /// 该区域是否启用区检测
        /// </summary>
        public bool IsUseToInspect = true;

        /// <summary>
        /// 区域名称，为了给检测使用，应与外部的区域名称保持一致,不主动改动
        /// </summary>
        public string RegionName;


        /// <summary>
        /// 该区域有哪些检测小区域。
        /// </summary>
        public List<string> insPectRegions = new List<string>();
        /// <summary>
        /// 开启的功能
        /// </summary>
        //public int FuctionMode;

        /// <summary>
        /// 均值
        /// </summary>
        //public int MedianSize;

        /// <summary>
        /// 缩放大小
        /// </summary>
        public int ZoomSize = 0;

        /// <summary>
        /// 内缩大小
        /// </summary>
        public int EroSize = 0;

        /// <summary>
        /// 放大大小
        /// </summary>
        public int DilaSize = 0;

        //public double dRectRowCenter = 0;

        //public double dRectColCenter = 0;

        //public double dRectPhi = 0;

        //public double dLen1 = 0;

        //public double dLen2 = 0;

        //public double dRadius = 0;
        //区域类型
        public RegionType RegionType = RegionType.Rect1;

        /// <summary>
        /// 该检测区域的颜色
        /// </summary>
        [XmlIgnore]
        public Color RegionColor
        {
            get { return Color.FromArgb (_RegionColor); }
            set { _RegionColor = value.ToArgb (); }
        }

        [XmlElement ("RegionColor")]
        public int _RegionColor;

        /// <summary>
        /// 该区域NG时Bin值
        /// </summary>
        public int NGBin = 0;

        /// <summary>
        /// 第几区,不代表实际检测的顺序
        /// </summary>
        public int RegionIndex;

        /// <summary>
        /// 检测方法类型
        /// </summary>
        public List<InspectMethType> inspectMethsType = new List<InspectMethType> ();

        /// <summary>
        /// 检测方法名称  应与上述检测方法名保存一致
        /// </summary>
        public List<string> inspectMethsName = new List<string> ();

        /// <summary>
        /// 检测区域所对应的图像宽
        /// </summary>
        public double ImgWidth = 0;

        /// <summary>
        /// 检测区域所对应的图像高
        /// </summary>
        public double ImgHeight = 0;


        /// <summary>
        /// 区域骨骼长度
        /// </summary>
        public double RegionSkeletonLength = 0;

        /// <summary>
        /// 区域的数目
        /// </summary>
        public double RegionNum = 1;
    }
    //绘制区域参数
    public class RegionDrawParam
    {

    }
    public class RegionRect1Param: RegionDrawParam
    {
        public double Row1 = 0;
        public double Col1 = 0;
        public double Row2 = 0;
        public double Col2 = 0;
    }
    public class RegionRect2Param: RegionDrawParam
    {
        public double Row = 0;
        public double Col = 0;
        public double Phi = 0;
        public double Len1 = 0;
        public double Len2 = 0;
    }
    public class RegionCircleParam: RegionDrawParam
    {
        public double Row = 0;
        public double Col = 0;
        public double Radius = 0;
    }
    public class RegionLineParam: RegionDrawParam
    {
        public double StartRow = 0;
        public double StartCol = 0;
        public double EndRow = 0;
        public double EndCol = 0;
    }

    public class MeasureRegion
    {

        //参数定义
        #region
        /// <summary>
        /// 该区域命名,不可直接修改名称
        /// </summary>
        public string RegionName;

        /// <summary>
        /// 该区域路径
        /// </summary>
        public string RegionDir;

        /// <summary>
        /// 绘制的区域
        /// </summary>
        public HObject MeasurementRegion = new HObject();
        /// <summary>
        /// 绘制的区域集合
        /// </summary>
        public List<HObject> MeasurementRegions = new List<HObject>();
        /// <summary>
        /// 根据绘制的区域，并且通过缩放后的大小
        /// </summary>
        public HObject ModifyCartRegion = new HObject();

        /// <summary>
        /// 区域参数
        /// </summary>
        public RegionParam regionParam = new RegionParam();
        /// <summary>
        /// 检测小区参数
        /// </summary>
        public List<InspectMeasureRegion> inspectMeasureRegion = new List<InspectMeasureRegion>();
        

        //绘制区域参数
        public RegionDrawParam regionDrawParam = new RegionDrawParam ();

        //绘制区域参数文件名
        private string RegionDrawName = "DrawParam.xml";

        /// <summary>
        /// 初始化状态
        /// </summary>
        public InitStatus initStatus;

        /// <summary>
        /// 日志对象
        /// </summary>
        public LogNetD.ILogNet logNet;

        /// <summary>
        /// 检测方法的集合
        /// </summary>
        public List<CowInspectMethInterface> InspectMeths = new List<CowInspectMethInterface>();


        ////量测系统参数,由检测台类传入
        [XmlIgnore]
        public InspectSystemParam inspectSystemParam = new InspectSystemParam ();

        #region 过渡变量
        HTuple judgeNum, isEqual, clipRegionArea, clipRegionLength, clipRegionNum;

        HObject eroRegion;
        HObject region;
        HObject transRegion1;
        HObject clipRegion;
        HObject emptyRegion;
        HObject InspectImg;
        HObject moveRegion;
        #endregion

        #endregion

        #region 构造
        public MeasureRegion(string inspectItemPath, string regionName, LogNetD.ILogNet logNet = null)
        {
            try
            {
                RegionName = regionName;
                RegionDir = inspectItemPath + "\\" + regionName + "\\";

                if (logNet != null)
                {
                    this.logNet = logNet;
                }

                if (InitParam())
                {
                    regionParam.RegionName = regionName;
                    for (int i = 0; i < regionParam.inspectMethsType.Count; i++)
                    {
                        AddNewInspectMeth(regionParam.inspectMethsType[i], regionParam.inspectMethsName[i]);
                    }

                    if(regionParam.insPectRegions.Count>0)
                    {
                        for (int i = 0; i < regionParam.insPectRegions.Count; i++)
                        {
                            inspectMeasureRegion.Add(new InspectMeasureRegion(RegionDir, regionParam.insPectRegions[i]));
                        }
                    }
                    initStatus = InitStatus.初始化完成;
                }



            }
            catch (Exception ex)
            {
                initStatus = InitStatus.检测区域初始化异常;
                if (this.logNet != null)
                {
                    logNet.WriteError(regionName + "初始化异常");
                    logNet.WriteException(ex);

                }
            }
        }
        public MeasureRegion(string inspectItemPath, string regionName, Color regionColor, LogNetD.ILogNet logNet = null, int regionIndex = 0)
        {
            try
            {
                if (logNet != null)
                {
                    this.logNet = logNet;
                }

                RegionName = regionName;
                RegionDir = inspectItemPath + "\\" + regionName;

                InitParam();

                regionParam.RegionColor = regionColor;
                regionParam.RegionName = regionName;
                if (regionIndex != 0)
                {
                    regionParam.RegionIndex = regionIndex;

                }

                for (int i = 0; i < regionParam.inspectMethsType.Count; i++)
                {
                    AddNewInspectMeth(regionParam.inspectMethsType[i], regionParam.inspectMethsName[i]);
                }

                if (regionParam.insPectRegions.Count > 0)
                {
                    for (int i = 0; i < regionParam.insPectRegions.Count; i++)
                    {
                        inspectMeasureRegion.Add(new InspectMeasureRegion(RegionDir, regionParam.insPectRegions[i]));
                    }
                }

            }
            catch (Exception ex)
            {
                initStatus = InitStatus.检测区域初始化异常;
                if (this.logNet != null)
                {
                    logNet.WriteError(regionName + "初始化异常");
                    logNet.WriteException(ex);
                }
            }
        }

        protected bool InitParam()
        {
            XmlSerializer xs = new XmlSerializer(typeof(RegionParam));

            if (!Directory.Exists(RegionDir))
            {
                Directory.CreateDirectory(RegionDir);
            }
            if (File.Exists(RegionDir + "\\" + "Param.xml"))
            {
                using (Stream stream = new FileStream(RegionDir + "\\" + "Param.xml", FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    regionParam = xs.Deserialize(stream) as RegionParam;
                    stream.Close();
                }
            }
            else
            {
                initStatus = InitStatus.检测区域参数文件不存在;
                return false;
            }
            if(File.Exists(RegionDir + "\\" + RegionDrawName))
            {
                switch(regionParam.RegionType)
                {
                    case RegionType.Rect1:
                        RegionRect1Param rect1 = XML.XMLSerializer<RegionRect1Param>.Load (RegionDir + "\\" + RegionDrawName);
                        regionDrawParam = rect1;
                        break;
                    case RegionType.Rect2:
                        RegionRect2Param rect2 = XML.XMLSerializer<RegionRect2Param>.Load (RegionDir + "\\" + RegionDrawName);
                        regionDrawParam = rect2;
                        break;
                    case RegionType.Circle:
                        RegionCircleParam circle = XML.XMLSerializer<RegionCircleParam>.Load (RegionDir + "\\" + RegionDrawName);
                        regionDrawParam = circle;
                        break;
                    case RegionType.Line:
                        RegionLineParam line = XML.XMLSerializer<RegionLineParam>.Load (RegionDir + "\\" + RegionDrawName);
                        regionDrawParam = line;
                        break;
                    default:
                        break;
                }                   
            }
            else
            {
                initStatus = InitStatus.检测区域参数文件不存在;
                return false;
            }
            //加载区域
            if (File.Exists(RegionDir + "\\" + "InspectRegion.hobj"))
            {
                HOperatorSet.ReadRegion(out MeasurementRegion, RegionDir + "\\" + "InspectRegion.hobj");
            }
            else
            {
                initStatus = InitStatus.检测区域未进行定义;
                return false;
            }
            return true;
        }
        public void SaveParam()
        {
            try
            {
                try
                {
                    XmlSerializer xs = new XmlSerializer(typeof(RegionParam));

                    if (!Directory.Exists(RegionDir))
                    {
                        Directory.CreateDirectory(RegionDir);
                    }
                    using (Stream stream = new FileStream(RegionDir + "\\" + "Param.xml", FileMode.Create, FileAccess.Write, FileShare.Read))
                    {
                        xs.Serialize(stream, regionParam);
                        stream.Close();
                    }
                    bool bretDrawParam = false;
                    switch (regionParam.RegionType)
                    {
                        case RegionType.Rect1:
                            RegionRect1Param rect1 = (RegionRect1Param)regionDrawParam;
                            bretDrawParam = XML.XMLSerializer<RegionRect1Param>.Save (rect1, RegionDir + "\\" + RegionDrawName);                            
                            break;
                        case RegionType.Rect2:
                            RegionRect2Param rect2 = (RegionRect2Param)regionDrawParam;
                            bretDrawParam = XML.XMLSerializer<RegionRect2Param>.Save (rect2, RegionDir + "\\" + RegionDrawName);                           
                            break;
                        case RegionType.Circle:
                            RegionCircleParam circle = (RegionCircleParam)regionDrawParam;
                            bretDrawParam = XML.XMLSerializer<RegionCircleParam>.Save (circle, RegionDir + "\\" + RegionDrawName);                           
                            break;
                        case RegionType.Line:
                            RegionLineParam line = (RegionLineParam)regionDrawParam;
                            bretDrawParam = XML.XMLSerializer<RegionLineParam>.Save (line, RegionDir + "\\" + RegionDrawName);                            
                            break;
                        default:
                            break;
                    }
    
                    SaveInspectRegion ();

                    if (regionParam.insPectRegions.Count > 0)
                    {
                        for (int i = 0; i < regionParam.insPectRegions.Count; i++)
                        {
                            inspectMeasureRegion[i].SaveInspectRegion();
                            //inspectMeasureRegion.Add(new InspectMeasureRegion(RegionDir, regionParam.insPectRegions[i]));
                        }
                    }

                }
                catch (FileNotFoundException) { }

                foreach (var item in InspectMeths)
                {
                    item.SaveParam(item.GetInspectParam (), item.GetJudgeParam (), item.GetBaseParam ());//保存测量区域信息时，同时保存区域内的方法信息
                }

            }
            catch (Exception ex)
            {

            }
        }
        //设置系统参数
        public void SetSysParam(InspectSystemParam sys)
        {
            inspectSystemParam.CamerePixRatio = sys.CamerePixRatio;
            inspectSystemParam.MeasureSystemScale = sys.MeasureSystemScale;
            foreach (var item in InspectMeths)
            {
                item.SetSysParam (sys);
            }
        }
        #endregion

        public bool DeleteParamFile()
        {
            try
            {
                if(Directory.Exists(RegionDir))
                {
                    Directory.Delete (RegionDir, true);
                }
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }
        public InspectMeasureRegion GetRegionItem(string name)
        {
            foreach (var item in inspectMeasureRegion)
            {
                if (item.RegionName == name)
                {
                    return item;
                }
            }
            return null;
        }

        #region 检测相关
        /// <summary>
        /// 开始检测
        /// </summary>
        /// <param name="img"></param>
        /// <param name="matchResult"></param>
        /// <param name="inspectResult"></param>
        /// <param name="commonDatas"></param>
        /// <param name="runMode"></param>
        public void StartInspect(HObject img, MatchResultCol matchResult, ref InspectResult inspectResult, ref CommonDatas commonDatas, RunMode runMode)
        {
            HObject ho_thresh = new HObject();

            double min, max;
            HObject ho_Rectangle, ho_ImageReducedRect, ho_contours;
            string sMgs = "";

            //启用检测
            if (regionParam.IsUseToInspect)
            {
                //HOperatorSet.Rgb1ToGray(img, out InspectImg);

                try
                {

                    //进行仿射变换，将img经过区域分割，并获取每个晶粒变换过去的区域
                    for (int i = 0; i < inspectResult.CryInspectMes.Count; i++)
                    {
                        inspectResult.CryInspectMes[i].AffineRegion.Dispose();
                        inspectResult.CryInspectMes[i].CryImg.Dispose();
                        //把当前区域内的测量区域映射到匹配区域中
                        HOperatorSet.AffineTransRegion(MeasurementRegion, out inspectResult.CryInspectMes[i].AffineRegion, inspectResult.CryInspectMes[i].Homat2D, "nearest_neighbor");
                        //需进行一次联合，否则在出现多个区域时候会出现异常
                        HOperatorSet.Union1(inspectResult.CryInspectMes[i].AffineRegion, out inspectResult.CryInspectMes[i].AffineRegion);
                        HOperatorSet.ReduceDomain(img, inspectResult.CryInspectMes[i].AffineRegion, out inspectResult.CryInspectMes[i].CryImg);

                        inspectResult.CryInspectMes[i].cryInspectMesRegioins.Clear();

                        for (int j = 0; j < inspectMeasureRegion.Count; j++)
                        {
                            CryInspectMesRegioin cryInspectMesRegioin = new CryInspectMesRegioin();
                            cryInspectMesRegioin.RegionName = inspectMeasureRegion[j].RegionName;
                            cryInspectMesRegioin.Homat2D = inspectResult.CryInspectMes[i].Homat2D;
                            //把当前区域内的测量区域映射到匹配区域中
                            HOperatorSet.AffineTransRegion(inspectMeasureRegion[j].ho_InspectMeasureRegion, out cryInspectMesRegioin.AffineRegion, cryInspectMesRegioin.Homat2D, "nearest_neighbor");
                            //需进行一次联合，否则在出现多个区域时候会出现异常
                            HOperatorSet.Union1(cryInspectMesRegioin.AffineRegion, out cryInspectMesRegioin.AffineRegion);
                            HOperatorSet.ReduceDomain(img, cryInspectMesRegioin.AffineRegion, out cryInspectMesRegioin.CryImg);


                            inspectResult.CryInspectMes[i].cryInspectMesRegioins.Add(cryInspectMesRegioin);
                        }
                        //MeasureProcessResultRegion processRegion = new MeasureProcessResultRegion (RegionName);
                        //processRegion.list_RegionInfo.Add (new MeasureProcessResultRegionInfo ("匹配映射区域", inspectResult.CryInspectMes[i].AffineRegion));
                        //processRegion.list_RegionInfo.Add (new MeasureProcessResultRegionInfo ("使用图片",InspectImg));
                        //inspectResult.CryInspectMes[i].list_ProcessRegion.Add (processRegion);
                    }
                }
                catch (Exception ex)
                {
                    for (int i = 0; i < inspectResult.CryInspectMes.Count; i++)
                    {
                        inspectResult.CryInspectMes[i].Result = false;
                    }
                }
                //进行检测
                foreach (CowInspectMethInterface item in InspectMeths)
                {
                    //设置当前检测方法
                    commonDatas.CurrentInspectMethName = item.GetBaseParam().MethName;
                    string curMethName = item.GetBaseParam().MethName;

                    item.SetSysParam(inspectSystemParam);//设置系统参数
                    for (int i = 0; i < commonDatas.cryCommonDatas.Count; i++)
                    {
                        //在对应的位置添加该区域的公共数据对象
                        string curInspectItem = commonDatas.CurrentInspectItemName;
                        InspectItemCommonData inspectItem = commonDatas.cryCommonDatas[i].inspectItemCommonDatas.Find(s => s.InspectItemName == curInspectItem);
                        InspectRegionCommonData regionItem = inspectItem.regionCommonDatas.Find(s => s.InspectRegionName == RegionName);
                        InspectMethCommonData methItem = regionItem.inspectMethCommonDatas.Find(s => s.InspectMethName == curMethName);
                        if (methItem != null)
                        {
                            methItem.ClipRegion = inspectResult.CryInspectMes[i].AffineRegion;
                        }
                        else
                        {
                            InspectMethCommonData methItemTmp = new InspectMethCommonData(curMethName);
                            methItemTmp.ClipRegion = inspectResult.CryInspectMes[i].AffineRegion;
                            regionItem.inspectMethCommonDatas.Add(methItemTmp);
                        }
                    }

                    // item.StartInspect(InspectImg, matchResult, regionParam, ref inspectResult, ref commonDatas, runMode);
                    item.StartInspect(img, matchResult, regionParam, ref inspectResult, ref commonDatas, runMode);
                }
            }
        }



        /// <summary>
        /// 添加新的检测方法
        /// </summary>
        /// <param name="inspectMethType"></param>
        public void AddNewInspectMeth(InspectMethType inspectMethType, string methName)
        {
            CowInspectMethInterface item;

            try
            {
                switch (inspectMethType)
                {
                    case InspectMethType.线宽检测:
                        Meth_LineToLineDis meth_LineToLineDis = new Meth_LineToLineDis(RegionDir, methName, logNet);
                        item = meth_LineToLineDis;
                        break;
                    case InspectMethType.一维线宽检测:
                        Meth_Line_One_Dimensional meth_Line_One_Dimensional = new Meth_Line_One_Dimensional(RegionDir, methName, logNet);
                        item = meth_Line_One_Dimensional;
                        break;
                    case InspectMethType.一维多圆测量 :
                        Meth_Cir_One_Dimensional meth_Cir_One_Dimensional = new Meth_Cir_One_Dimensional(RegionDir, methName, logNet);
                        item = meth_Cir_One_Dimensional;
                        break;
                    case InspectMethType.圆形检测:
                        Meth_CircularMeasure meth_CircularMeasure = new Meth_CircularMeasure(RegionDir, methName, logNet);
                        item = meth_CircularMeasure;
                        break;
                    case InspectMethType.矩形检测:
                        Meth_RectangleMeasure meth_RectangleMeasure = new Meth_RectangleMeasure(RegionDir, methName, logNet);
                        item = meth_RectangleMeasure;
                        break;
                    case InspectMethType.圆弧线宽:
                        Meth_CirLineDistMeasure meth_CirLineDistMeasure = new Meth_CirLineDistMeasure (RegionDir, methName, logNet);
                        item = meth_CirLineDistMeasure;
                        break;
                    case InspectMethType.多拟合圆检测:
                        Meth_CircleDistances meth_CircleDistances = new Meth_CircleDistances(RegionDir, methName, logNet);
                        item = meth_CircleDistances;
                        break;
                    case InspectMethType.圆心距检测:
                        Meth_CircularToCircularDist meth_CircularToCircularDist = new Meth_CircularToCircularDist(RegionDir, methName, logNet);
                        item = meth_CircularToCircularDist;
                        break;
                    case InspectMethType.位置偏移检测:
                        Meth_PositionOffset meth = new Meth_PositionOffset(RegionDir, methName, logNet);
                        item = meth;
                        break;
                    case InspectMethType.拟合线宽检测:
                        Meth_FitLineWidth meth1 = new Meth_FitLineWidth(RegionDir, methName, logNet);
                        item = meth1;
                        break;
                    default:
                        System.Windows.Forms.MessageBox.Show("生成方法对象,不存在方法:" + inspectMethType.ToString());
                        item = null;
                        break;
                }
                InspectMeths.Add(item);

            }
            catch (Exception ex)
            {
                if (this.logNet != null)
                {
                    logNet.WriteError("添加方法:" + inspectMethType.ToString() + "_" + methName + "失败");
                    logNet.WriteException(ex);
                }
            }

        }
        /// <summary>
        /// 删除检测方法
        /// </summary>
        /// <param name="inspectMethType"></param>
        /// <param name="methName"></param>
        //public void DelectInspectMeth(InspectMethType inspectMethType, string methName)
        //{
            
        //}

        /// <summary>
        /// 根据名称返回检测方法
        /// </summary>
        /// <param name="name"></param>
        public CowInspectMethInterface GetInspectMethByName(string name)
        {
            foreach (var item in InspectMeths)
            {
                if (item.GetBaseParam().MethName == name)
                {
                    return item;
                }
            }
            return null;
        }
        public InitStatus GetInitStatus()
        {
            return initStatus;
        }
        /// <summary>
        /// 保存检测区域
        /// </summary>
        /// <returns></returns>
        public bool SaveInspectRegion()
        {
            try
            {
                if (!Directory.Exists(RegionDir))
                {
                    Directory.CreateDirectory(RegionDir);
                }

                if (File.Exists(RegionDir + "\\InspectRegion.hobj"))
                {
                    File.Delete(RegionDir + "\\InspectRegion.hobj");
                }
                HOperatorSet.WriteRegion(MeasurementRegion, RegionDir + "\\InspectRegion.hobj");

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public void UpdateInspectMethPath(string newRegionPath)
        {
            foreach (var item in InspectMeths)
            {
                item.UpdateInspectMethPath(newRegionPath);
            }
        }

        #endregion
        public void DisposeData()
        {
            if (MeasurementRegion != null)
                MeasurementRegion.Dispose();
            if (ModifyCartRegion != null)
                ModifyCartRegion.Dispose();
            foreach (CowInspectMethInterface item in InspectMeths)
            {
                if (item != null)
                    item.DisposeData();
            }
            foreach (InspectMeasureRegion item in inspectMeasureRegion)
            {
                if (item.ho_InspectMeasureRegion != null)
                    item.ho_InspectMeasureRegion.Dispose();
            }
        }
    }
}
