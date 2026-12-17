using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;
using System.Xml.Serialization;
using System.IO;
using InspectionSystem.MatchMeths;

namespace Measurement
{

    #region 枚举定义
    public enum InspectPlatType
    {
        量测
    }
    public enum InspectPositionType
    {
        DX_0,
        DX_1,
        DX_2,
        DX_3,
        DX_4,
        DX_5,
        DX_6,
    }
    public enum InspectMethType
    {
        圆形检测,
        矩形检测,
        线宽检测,
        一维线宽检测,
        一维多圆测量,
        圆弧线宽,
        多拟合圆检测,
        拟合线宽检测,
        圆心距检测,
        线比例检测,
        位置偏移检测,
    }
    public enum InspectAbnormal
    {
        线宽检测异常,
        一维线宽检测异常,
        一维多圆测量异常,
        矩形检测异常,
        圆形检测异常,
        圆弧线宽检测异常,
        圆心距检测异常,
        线比例检测异常,
    }

    public enum RunMode
    {
        自动模式,
        手动模式,
        测试模式,
        单颗模式,
        预处理图像显示,
    }
    public enum InspectRunStatus
    {
        检测正常,
        匹配数目为空,
        检测图像为空,
        匹配异常,
        中值滤波异常,
        未设定匹配项,
        手动测试异常,
        未设定定位项,
        定位项名称不存在
    }
    public enum SettingParamName
    {
        模板参数设置,
        模板参数修改,
        检测项参数修改,
        区域参数修改,
        方法参数修改,
        方法分析参数修改,
        检测系统参数,
    }
    public enum InitStatus
    {
        初始化完成,

        检测台目标文件不存在,
        检测项未进行匹配参数设置,

        检测项定位部分未创建,
        检测区域未进行定义,

        检测项参数文件不存在,
        检测项定位参数文件不存在,
        检测项卡通图区域文件不存在,
        检测区域参数文件不存在,

        检测台初始化异常,
        检测项初始化异常,
        检测区域初始化异常,
        检测方法初始化异常,
        检测项定位部分初始化异常,

        方法检测参数文件不存在,
        方法基础参数文件不存在,
        方法判断参数文件不存在,
        区域切割方法所需区域未定义或文件不存在
    }
    public enum JudgeResultType
    {
        None,
        OK,
        NG,
    }
    //结果的枚举类型
    public enum PlatResultDataType
    {
        线宽Min,
        线宽Max,
        线宽Mid,
        弧线宽Min,
        弧线宽Max,
        弧线宽Mid,
        //圆心坐标Row,
        //圆心坐标Col,
        圆半径,
        圆直径,
        圆周长,
        圆面积,
        //矩形中点坐标Row,
        //矩形中点坐标Col,
        矩形角度,
        矩形长边,
        矩形短边,
        矩形周长,
        矩形面积,
        //矩形图像长边,
        //矩形图像短边,
        //矩形图像周长,
        //矩形图像面积,
    }

    #endregion
    public class VisionInspectPlat
    {
        /// <summary>
        /// 日志写入对象
        /// </summary>
        public LogNetD.ILogNet logNet;

        /// <summary>
        /// 一个COTInspect对象负责一道光检测,检测方法都放里面//默认三道光
        /// </summary>
        public List<CowInspectItem> InspectItems = new List<CowInspectItem>();
        public string InspectPlatBasePath = "C:\\Products";
        /// <summary>
        /// 检测台路径         确认检测台路径，应该先传入 基本路径+产品档案名 的路径
        /// </summary>
        public string InspectPlatPath = "C:\\Products";

        //public string InspectPlatItemPath = "C:\\Products";
        /// <summary>
        /// 检测台名称,对应产品档,配方名
        /// </summary>
        public string InspectPlatName = "1031X";
        /// <summary>
        /// 组别名
        /// </summary>
        public string InspectPlatPosition = "DX_0";
        /// <summary>
        /// 检测台参数文件名
        /// </summary>
        public string PlatParamName = "PlatParam.xml";
        //检测台系统参数文件名
        public string PlatSystemParamName = "PlatSysParam.xml";

        //public string PlatParamFileName = "PlatParam.xml";
        /// <summary>
        /// 检测台参数,保存检测项名称，检测项类型，检测项数量
        /// </summary>
        public InspectPlatParam inspectPlatParam = new InspectPlatParam();
        //量测系统参数
        public InspectSystemParam inspectPlatSystemParam = new InspectSystemParam ();//系统参数(运行时设置到方法中,)

        /// <summary>
        /// 总匹配方法对象
        /// </summary>
        [XmlIgnore]
        public List<InspectionSystem.MatchMeths.MatchItem> globalMatchMeths = new List<InspectionSystem.MatchMeths.MatchItem>();

        /// <summary>
        /// 初始化时状态,记录当前的检测状态
        /// </summary>
        public InitStatus initStatus;
       
        /// <summary>
        /// 整个初始化是否成功，能否进行正常检测使用
        /// </summary>
        public bool isInitSuccessful;

        /// <summary>
        /// 创建一个检测台
        /// </summary>
        /// <param name="inspectPlatbasePath">参数档主路径</param>
        /// <param name="inspectPlatName">配方名称</param>
        /// <param name="inspectPlatType">检测台类型</param>
        /// <param name="inspectPlatPosition">组别</param>
        /// <param name="InspectNum">有几道检测项，对应有几道光控，检测项数量应小于等于光控数量</param>
        public VisionInspectPlat(string inspectPlatbasePath, string inspectPlatName, InspectPlatType inspectPlatType,string inspectPlatPosition, LogNetD.ILogNet logNet = null)
        {
            if (logNet != null)
            {
                this.logNet = logNet;
            }
            try
            {
                InspectPlatBasePath = inspectPlatbasePath;
                InspectPlatPath = inspectPlatbasePath + "\\" + inspectPlatName + "\\" + inspectPlatType.ToString() + "\\" + inspectPlatPosition + "\\";

                //InspectPlatItemPath = InspectPlatPath;//检测方法保存路径
                InspectPlatName = inspectPlatName;//配方名
                InspectPlatPosition = inspectPlatPosition;//组别名
                //PlatParamFileName =  PlatParamName;
                HOperatorSet.SetSystem("clip_region", "false");
                inspectPlatParam.InspectPlatType = inspectPlatType;//检测台类型
                InitParam ();
               
            }
            catch (Exception ex)
            {
                if (this.logNet != null)
                {
                    this.logNet.WriteError(inspectPlatType + InspectPlatName + "初始化失败");
                    this.logNet.WriteException(ex);
                }
            }

        }
        /// <summary>
        /// 初始化检测台的参数
        /// </summary>
        /// <returns></returns>
        private void InitParam()
        {
            try
            {
                XmlSerializer xs = new XmlSerializer(typeof(InspectPlatParam));        
                //加载检测台检测项名称，类型和数量
                if (File.Exists(InspectPlatPath + "\\" + PlatParamName))
                {
                    using (Stream stream = new FileStream (InspectPlatPath + "\\" + PlatParamName, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        inspectPlatParam = xs.Deserialize (stream) as InspectPlatParam;
                        stream.Close ();
                    }                        
                }
                else
                {
                    initStatus = InitStatus.检测台目标文件不存在;
                    return;
                }
                if(File.Exists(InspectPlatPath + "\\" + PlatSystemParamName))
                {
                    InspectSystemParam sysParam = XML.XMLSerializer<InspectSystemParam>.Load (InspectPlatPath + "\\" + PlatSystemParamName);
                    if (sysParam != null)
                    {
                        inspectPlatSystemParam = sysParam;
                    }
                }
                else
                {
                }
                //如果存在检测项名称，则按照名称加载检测项
                if (inspectPlatParam != null)
                {
                    InspectItems.Clear ();
                    foreach (var item in inspectPlatParam.strl_InspectItems)
                    {
                        CowInspectItem inspect = new CowInspectItem(InspectPlatPath, item);
                        InspectItems.Add(inspect);
                    }
                    int inspectNum = 0;
                    foreach(CowInspectItem item in InspectItems)
                    {
                        if(item.inspectItemParam.UseToInspect == true)
                        {
                            inspectNum++;
                        }
                    }
                    inspectPlatParam.InspectItemNum = inspectNum; 
                }
            }
            catch (Exception ex)
            {
                if (logNet != null)
                {
                    logNet.WriteError(inspectPlatParam.InspectPlatType.ToString() + "保存参数失败");
                    logNet.WriteException(ex);
                }
                initStatus = InitStatus.检测台初始化异常;
            }
        }
        /// <summary>
        /// 保存参数
        /// </summary>
        /// <returns></returns>
        public bool SaveParam()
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
                SaveSysParam ();

                foreach (var item in InspectItems)
                {
                    item.SaveParam();
                }

                return true;

            }
            catch (Exception ex)
            {
                if (logNet != null)
                {
                    logNet.WriteError(inspectPlatParam.InspectPlatType.ToString() + "保存参数失败");
                    logNet.WriteException(ex);
                }
                return false;
            }

        }
       /// <summary>
       /// 加载参数
       /// </summary>
       /// <param name="inspectPlatPath"></param>
       /// <param name="inspectPlatName"></param>
       /// <param name="inspectPlatType"></param>
       /// <param name="inspectPlatPosition"></param>
       /// <returns></returns>
        public bool LoadParam(string inspectPlatPath, string inspectPlatName, InspectPlatType inspectPlatType, string inspectPlatPosition)
        {
            try
            {
                string FilePath = inspectPlatPath + "\\" + inspectPlatName + "\\" + inspectPlatType.ToString () + "\\" + inspectPlatPosition ;
                XmlSerializer xs = new XmlSerializer (typeof (InspectPlatParam));
                if (!Directory.Exists (FilePath))
                {
                    return false;
                    //Directory.CreateDirectory (InspectPlatPath);
                }
                using (Stream stream = new FileStream (FilePath + "\\" + PlatParamName, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    inspectPlatParam = xs.Deserialize (stream) as InspectPlatParam;                  
                    stream.Close ();
                }
                InspectSystemParam sysParam = XML.XMLSerializer<InspectSystemParam>.Load (FilePath + "\\" + PlatSystemParamName);
                if(sysParam != null)
                {
                    inspectPlatSystemParam  = sysParam;
                }
                if (inspectPlatParam != null)
                {
                    InspectItems.Clear ();
                    foreach (var item in inspectPlatParam.strl_InspectItems)
                    {
                        CowInspectItem inspect = new CowInspectItem (InspectPlatPath, item);
                        InspectItems.Add (inspect);
                    }
                }

                return true;

            }
            catch (Exception ex)
            {
                if (logNet != null)
                {
                    logNet.WriteError (inspectPlatParam.InspectPlatType.ToString () + "加载参数失败");
                    logNet.WriteException (ex);
                }
                return false;
            }
            return true;
        }

        public bool SaveSysParam()
        {
            bool bret = false;
            try
            {
                bret = XML.XMLSerializer<InspectSystemParam>.Save (inspectPlatSystemParam, InspectPlatPath + "\\" + PlatSystemParamName);
            }
            catch(Exception ex)
            {
                if (logNet != null)
                {
                    logNet.WriteError (inspectPlatParam.InspectPlatType.ToString () + "保存系统参数失败");
                    logNet.WriteException (ex);
                }
                return false;
            }
            return bret;
        }             

        //public bool LoadParam(string inspectPath)
        //{
        //    try
        //    {
        //        string FilePath = inspectPath;
        //        XmlSerializer xs = new XmlSerializer (typeof (InspectPlatParam));
        //        if (!Directory.Exists (FilePath))
        //        {
        //            return false;
        //            //Directory.CreateDirectory (InspectPlatPath);
        //        }
        //        using (Stream stream = new FileStream (FilePath + "\\" + PlatParamName, FileMode.Open, FileAccess.Read, FileShare.Read))
        //        {
        //            inspectPlatParam = xs.Deserialize (stream) as InspectPlatParam;
        //            stream.Close ();
        //        }
        //        if (inspectPlatParam != null)
        //        {
        //            InspectItems.Clear ();
        //            foreach (var item in inspectPlatParam.strl_InspectItems)
        //            {
        //                CowInspectItem inspect = new CowInspectItem (InspectPlatPath, item);
        //                InspectItems.Add (inspect);
        //            }
        //        }

        //        return true;

        //    }
        //    catch (Exception ex)
        //    {
        //        if (logNet != null)
        //        {
        //            logNet.WriteError (inspectPlatParam.InspectPlatType.ToString () + "加载参数失败");
        //            logNet.WriteException (ex);
        //        }
        //        return false;
        //    }
        //    return true;
        //}
        /// <summary>
        /// 传入一组图像，再根据选中的检测项进行匹配
        /// </summary>
        /// <param name="imgs"></param>
        /// <param name="matchResult"></param>
        /// <returns></returns>
   
        #region 定位方法
        /// <summary>
        /// 传入一组图像，再根据选中的检测项进行匹配
        /// </summary>
        /// <param name="imgs"></param>
        /// <param name="matchResult"></param>
        /// <returns></returns>
        public InspectRunStatus StartMatch(List<HObject> imgs, out InspectionSystem.MatchMeths.MatchResultCol matchResultCol, out string mes, string matchReusltType = "All")
        {
            mes = "";
            InspectRunStatus status = InspectRunStatus.未设定定位项;
            matchResultCol = new InspectionSystem.MatchMeths.MatchResultCol();
            try
            {
                foreach (InspectionSystem.MatchMeths.MatchItem item in globalMatchMeths)
                {
                    if (matchReusltType != "All")
                    {
                        if (matchReusltType == item.Name)
                        {
                            if (item.GetMatchParam().IsUse)
                            {
                                InspectionSystem.MatchMeths.MatchResult matchResultItem = new InspectionSystem.MatchMeths.MatchResult(item.Name);

                                item.StartMatch(imgs, ref matchResultItem);
                                matchResultCol.AddMatchResult(matchResultItem);
                            }
                        }

                    }
                    else
                    {
                        if (item.GetMatchParam().IsUse)
                        {
                            InspectionSystem.MatchMeths.MatchResult matchResultItem = new InspectionSystem.MatchMeths.MatchResult(item.Name);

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
                return InspectRunStatus.匹配异常;
            }
        }

        /// <summary>
        /// 传入一组图像，再根据选中的检测项进行匹配
        /// </summary>
        /// <param name="imgs"></param>
        /// <param name="matchResult"></param>
        /// <returns></returns>
        public InspectRunStatus StartSingleImgMatch(HObject img, out InspectionSystem.MatchMeths.MatchResultCol matchResultCol, out string mes, string matchName = "", double AngleStartRad = 0, double AngleExtentRad = 0, double numMatches = 0, double score = 0)
        {
            mes = "";
            InspectRunStatus status = InspectRunStatus.未设定定位项;
            matchResultCol = new InspectionSystem.MatchMeths.MatchResultCol();
            try
            {
                InspectionSystem.MatchMeths.MatchItem item = null;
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
                        InspectionSystem.MatchMeths.MatchResult matchResultItem = new InspectionSystem.MatchMeths.MatchResult(item.Name);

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
                return InspectRunStatus.匹配异常;
            }
        }


        /// <summary>
        /// 传入一组图像，再根据选中的检测项进行匹配
        /// </summary>
        /// <param name="imgs"></param>
        /// <param name="matchResult"></param>
        /// <returns></returns>
        public InspectRunStatus StartSingleImgMatch(HObject img, out InspectionSystem.MatchMeths.MatchResult matchResult, out string mes, string matchName = "", double AngleStartRad = 0, double AngleExtentRad = 0, double numMatches = 0, double score = 0)
        {
            mes = "";
            InspectRunStatus status = InspectRunStatus.未设定定位项;
            matchResult = null;
            try
            {
                InspectionSystem.MatchMeths.MatchItem item = null;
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
                        matchResult = new InspectionSystem.MatchMeths.MatchResult(item.Name);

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
                return InspectRunStatus.匹配异常;
            }
        }

        public InspectionSystem.MatchMeths.MatchRunStatus StartMatchOnly(List<HObject> imgs, out InspectionSystem.MatchMeths.MatchResult matchResult, string matchReultType, double AngleStartRad = 0, double AngleExtentRad = 0, int numMatches = 0, double score = 0)
        {

            InspectionSystem.MatchMeths.MatchRunStatus status = InspectionSystem.MatchMeths.MatchRunStatus.定位正常;
            matchResult = new InspectionSystem.MatchMeths.MatchResult();



            try
            {

                InspectionSystem.MatchMeths.MatchItem matchItem = globalMatchMeths.FirstOrDefault(s => s.GetMatchParam().IsUse);
                if (matchItem != null)
                {
                    status = matchItem.StartMatchOnly(imgs[matchItem.GetMatchParam().ImageIndex], ref matchResult, matchReultType, AngleStartRad, AngleExtentRad, numMatches, score);
                }
                else
                {
                    status = InspectionSystem.MatchMeths.MatchRunStatus.未设定定位项;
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
                return InspectionSystem.MatchMeths.MatchRunStatus.定位异常;
            }
        }


        public HObject GetMatchShapeModelContour(string name, out int color)
        {
            InspectionSystem.MatchMeths.MatchItem matchItem = globalMatchMeths.FirstOrDefault(s => s.Name == name);
            if (matchItem != null)
            {
                color = matchItem.GetMatchParam().Color;
                return matchItem.GetShapeModelContour();
            }
            else
            {
                color = System.Drawing.Color.DarkRed.ToArgb();
                return null;
            }
        }

        public bool GetMatchModelImageIndex(out int imageIndex, string matchName = "")
        {
            imageIndex = -1;
            if (globalMatchMeths.Count == 0)
            {
                return false;
            }
            if (matchName == "")
            {
                imageIndex = globalMatchMeths[0].GetMatchParam().ImageIndex;
                return true;
            }
            else
            {
                InspectionSystem.MatchMeths.MatchItem matchItem = globalMatchMeths.FirstOrDefault(s => s.Name == matchName);
                if (matchItem != null)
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


        /// <summary>
        /// 方法预处理检测
        /// </summary>
        /// <param name="imgs"></param>
        /// <param name="runMode"></param>
        /// <param name="inspectResults"></param>
        /// <returns></returns>
        public InspectRunStatus StartPreprocessedImage(List<HObject> imgs, RunMode runMode, out List<InspectResult> inspectResults)
        {
            inspectResults = new List<InspectResult>();
            MatchResultCol matchResult = new MatchResultCol();
            if (imgs == null || imgs.Count <= 0)
            {
                return InspectRunStatus.检测图像为空;
            }

            string matchMes;
            InspectRunStatus status = StartMatch(imgs, out matchResult, out matchMes);
            try
            {
                //必须设置，不然当此矩形在图像边缘的时候，生成的矩形区域将被截断，不是一个完整的区域
                //HOperatorSet.SetSystem("clip_region", "false");

                //检测过程里的公共数据
                CommonDatas commonDatas = new CommonDatas();

                //根据匹配的个数生成对应个数
                foreach (InspectionSystem.CryInspectPoint item in matchResult.CryInspectPoints)
                {
                    commonDatas.cryCommonDatas.Add(new CryCommonData());
                }

                //返回的inspectResult中有匹配的结果在，
                foreach (CowInspectItem item in InspectItems)
                {
                    if (item.inspectItemParam.UseToInspect)
                    {
                        //单检测项的检测结果
                        InspectResult inspectResultItem = new InspectResult();

                        //根据匹配晶粒生成对应单个晶粒的信息采集
                        for (int i = 0; i < matchResult.CryInspectPoints.Count; i++)
                        {
                            CryInspectMes cryInspectMes = new CryInspectMes();
                            cryInspectMes.SetCryInspectPoint(matchResult.CryInspectPoints[i].Clone());
                            inspectResultItem.CryInspectMes.Add(cryInspectMes);
                        }
                        //设置当前运行检测项
                        commonDatas.CurrentInspectItemName = item.InspectItemName;

                        //命名为了后续进行追踪
                        inspectResultItem.InspectItemName = item.InspectItemName;

                        item.SetSystemParam(inspectPlatSystemParam);
                        //输入的图像应该是对应光的图像
                        item.StartInspect(imgs[item.inspectItemParam.ImageIndex], matchResult, ref inspectResultItem, ref commonDatas, runMode);
                        //把每个检测项的检测结果添加到总的结果列表
                        inspectResults.Add(inspectResultItem);
                    }

                }
                return InspectRunStatus.检测正常;

            }
            catch (Exception ex)
            {
                if (logNet != null)
                {
                    logNet.WriteError(InspectRunStatus.手动测试异常.ToString());
                    logNet.WriteException(ex);
                }
                return InspectRunStatus.手动测试异常;
            }
        }
        /// <summary>
        /// 单张检测
        /// </summary>
        /// <param name="imgs">对应组光的检测图像</param>
        /// <param name="inspectResults">返回检测结果</param>
        /// <returns></returns>
        public InspectRunStatus StartSingleInspect(List<HObject> imgs,  out List<InspectResult> inspectResults)
        {
            inspectResults = new List<InspectResult>();
            MatchResultCol matchResult = new MatchResultCol();
            if(imgs == null || imgs.Count <= 0 )
            {
                return InspectRunStatus.检测图像为空;
            }

            string matchMes;
            InspectRunStatus status = StartMatch(imgs, out matchResult, out matchMes);
            try
            {
                //检测过程里的公共数据
                CommonDatas commonDatas = new CommonDatas();
                foreach (InspectionSystem.CryInspectPoint item in matchResult.CryInspectPoints)
                {
                    commonDatas.cryCommonDatas.Add(new CryCommonData());
                }
                //返回的inspectResult中有匹配的结果在，
                foreach (CowInspectItem item in InspectItems)
                {
                    if (item.inspectItemParam.UseToInspect)
                    {
                        //单检测项的检测结果
                        InspectResult inspectResultItem = new InspectResult();

                        //根据匹配晶粒生成对应单个晶粒的信息采集
                        for (int i = 0; i < matchResult.CryInspectPoints.Count; i++)
                        {

                            CryInspectMes cryInspectMes = new CryInspectMes();
                        
                            cryInspectMes.SetCryInspectPoint(matchResult.CryInspectPoints[i].Clone());
                            inspectResultItem.CryInspectMes.Add(cryInspectMes);
                        }

                        //设置当前运行检测项
                        commonDatas.CurrentInspectItemName = item.InspectItemName;

                        //命名为了后续进行追踪
                        inspectResultItem.InspectItemName = item.InspectItemName;

                        item.SetSystemParam (inspectPlatSystemParam);
                        //输入的图像应该是对应光的图像
                        item.StartInspect(imgs[item.inspectItemParam.ImageIndex], matchResult, ref inspectResultItem, ref commonDatas, RunMode.单颗模式);
                        //把每个检测项的检测结果添加到总的结果列表
                        inspectResults.Add(inspectResultItem);
                    }

                }
                return InspectRunStatus.检测正常;

            }
            catch (Exception ex)
            {
                if (logNet != null)
                {
                    logNet.WriteError(InspectRunStatus.手动测试异常.ToString());
                    logNet.WriteException(ex);
                }
                return InspectRunStatus.手动测试异常;
            }
        }

        /// <summary>
        /// 自动测试时使用
        /// </summary>
        /// <param name="imgs">图像集合</param>
        /// <param name="gradRow">行坐标</param>
        /// <param name="gradCol">列坐标</param>
        /// <param name="inspectResult">检测结果</param>
        public void StartAutoInspect(List<HObject> imgs, int gradRow, int gradCol, out InspectResult inspectResult)
        {
            MatchResultCol matchResult = new MatchResultCol();
            inspectResult = new InspectResult();
            inspectResult.CryInspectMes.Clear();
            inspectResult.GrabRow = gradRow;
            inspectResult.GrabColumn = gradCol;
            CommonDatas commonDatas = new CommonDatas();

            string matchMes;
            InspectRunStatus status = StartMatch(imgs, out matchResult, out matchMes);

            if (status == InspectRunStatus.检测正常 || status == InspectRunStatus.匹配数目为空)
            {
                //根据匹配的个数生成对应个数的晶粒公共数据对象和晶粒检测信息对象
                for (int i = 0; i < matchResult.CryInspectPoints.Count; i++)
                {
                    commonDatas.cryCommonDatas.Add(new CryCommonData());


                    CryInspectMes cryInspectMes = new CryInspectMes();

                    cryInspectMes.SetCryInspectPoint(matchResult.CryInspectPoints[i].Clone());
               
                    inspectResult.CryInspectMes.Add(cryInspectMes);//记录当前有多少颗晶粒等待检测

                }
                //必须设置，不然当此矩形在图像边缘的时候，生成的矩形区域将被截断，不是一个完整的区域
                HOperatorSet.SetSystem("clip_region", "false");
                //根据匹配晶粒生成对应单个晶粒的信息采集
                commonDatas.CurrentInspectPlatType = inspectPlatParam.InspectPlatType.ToString();

                //返回的inspectResult中有匹配的结果在，
                foreach (CowInspectItem item in InspectItems)
                {
                    if (item.inspectItemParam.UseToInspect)
                    {
                        //设置当前运行检测项
                        commonDatas.CurrentInspectItemName = item.InspectItemName;
                        inspectResult.InspectItemImageIndex = item.inspectItemParam.ImageIndex;
                        //输入的图像应该是对应光的图像，返回当前
                        item.SetSystemParam(inspectPlatSystemParam);
                        item.StartInspect(imgs[item.inspectItemParam.ImageIndex], matchResult, ref inspectResult, ref commonDatas, RunMode.自动模式);
                        

                    }
                }       
            }
        }
        /// <summary>
        /// 根据传入名称返回与名称一致的检测项
        /// </summary>
        /// <param name="Name"></param>
        /// <returns></returns>
        public bool GetInspectItem(string Name, out CowInspectItem Inspect)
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
                if (initStatus != InitStatus.初始化完成)
                {
                    strb_initMes.Append(InspectPlatName + ":" + initStatus.ToString() + "\r\n");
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
                            #region 判断各检测项的各个区域是否初始化完成
                            foreach (var region in inspectItem.regions)
                            {
                                if (region.GetInitStatus() != InitStatus.初始化完成)
                                {
                                    strb_initMes.Append(inspectItem.InspectItemName + "_" + region.RegionName + ":" + region.GetInitStatus().ToString() + "\r\n");
                                    isInitOK = false;
                                }
                                else
                                {
                                    #region 判断各区域里检测方法是否初始化完成
                                    if (region is MeasureRegion)
                                    {
                                        MeasureRegion cartoonRegion = region as MeasureRegion;
                                        foreach (var meth in cartoonRegion.InspectMeths)
                                        {
                                            if (meth.GetInitStatus() != InitStatus.初始化完成)
                                            {
                                                strb_initMes.Append(inspectItem.InspectItemName + "_" + region.RegionName + "_" + meth.GetBaseParam().MethName + ":" + meth.GetInitStatus().ToString() + "\r\n");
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

        /// <summary>
        /// 获取该检测台有的检测方法名称列表。
        /// </summary>
        /// <returns></returns>
        public List<string> GetInspectMethList()
        {
            List<string> InspectMeths = new List<string>();
            foreach (var inspectItem in InspectItems)
            {
                foreach (var region in inspectItem.regions)
                {
                    if (region is MeasureRegion)
                    {
                        MeasureRegion cartoonRegion = region as MeasureRegion;
                        foreach (var meth in cartoonRegion.InspectMeths)
                        {
                            InspectMeths.Add(inspectPlatParam.InspectPlatType + "&" + inspectItem.InspectItemName + "&" + region.RegionName + "&" + meth.GetBaseParam().MethName);
                        }
                    }
                }
            }
            return InspectMeths;
        }        

        //设置系统参数(还是)
        public void SetSystemParam(InspectSystemParam sys)
        {
            inspectPlatSystemParam.CamerePixRatio = sys.CamerePixRatio;
            inspectPlatSystemParam.MeasureSystemScale = sys.MeasureSystemScale;
            foreach (var item in InspectItems)
            {
                item.SetSystemParam (sys);
            }
        }

        //获取系统参数
        public  InspectSystemParam GetSystemParam()
        {
            return inspectPlatSystemParam;
        }
        //获取当前光控
        public List<int> GetInspectLightTimeList()
        {
            List<int> inspectLightTime = new List<int> ();
            foreach (var item in InspectItems)
            {
                if(item.inspectItemParam.bUseToInspect == true)
                {
                    inspectLightTime.Add (item.inspectItemParam.ItemLightTime);
                }
            }
            return inspectLightTime;
        }
        public void DisposeData()
        {
            foreach (CowInspectItem item in InspectItems)
            {
                item.DisposeData();
            }
        }
    }


    public class InspectPlatParam
    {
        /// <summary>
        /// 存取着所有检测项的名称，用来检索
        /// </summary>
        public List<string> strl_InspectItems = new List<string>();

        /// <summary>
        /// 用于检测的数量
        /// </summary>
        public int InspectItemNum = 0;

        /// <summary>
        /// 检测台类型
        /// </summary>
        public InspectPlatType InspectPlatType = InspectPlatType.量测;
    }
    //量测系统参数(包括分辨率和系统间的系数比例)
    public class InspectSystemParam
    {
        [System.ComponentModel.ReadOnly(true)]
        [System.ComponentModel.CategoryAttribute ("检测系统参数"), System.ComponentModel.DisplayName ("系统分辨率")]
        public double CamerePixRatio { get; set; } = 0.00017;
        [System.ComponentModel.ReadOnly(true)]
        [System.ComponentModel.CategoryAttribute ("检测系统参数"), System.ComponentModel.DisplayName ("系统比率")]
        public double MeasureSystemScale { get; set; } = 1;
    }
}
