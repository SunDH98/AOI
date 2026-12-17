using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using HalconDotNet;
using System.IO;
using System.ComponentModel;
using System.Drawing;
using InspectionSystem.MatchMeths;

namespace Measurement
{
    public class CowInspectItem
    {
        /// <summary>
        /// 检测项参数
        /// </summary>
        public InspectItemParam inspectItemParam = new InspectItemParam();

        /// <summary>
        /// 当前检测项名称
        /// </summary>
        public string InspectItemName = "第几道光";

        /// <summary>
        /// 当前检测项路径
        /// </summary>
        public string InspectItemPath;

     
   
        /// <summary>
        /// 总匹配方法对象
        /// </summary>
        [XmlIgnore]
        public InspectionSystem.MatchMeths.MatchItem matchMeth;

        /// <summary>
        /// 各个检测区域
        /// </summary>
        [XmlIgnore]
        public List<MeasureRegion> regions = new List<MeasureRegion>();
        ////量测系统参数,由检测台类传入
        //[XmlIgnore]
        //public InspectSystemParam inspectSystemParam = new InspectSystemParam ();
        #region 过渡变量
        HObject emptyRegion = new HObject();
        HTuple isEmpty;
    
        #endregion

        /// <summary>
        /// 初始化状态
        /// </summary>
        [XmlIgnore]
        public InitStatus initStatus;

        /// <summary>
        /// 日志对象
        /// </summary>
        [XmlIgnore]
        public LogNetD.ILogNet logNet;

        //量测系统参数
        [XmlIgnore]
        public InspectSystemParam inspectPlatSystemParam = new InspectSystemParam ();//系统参数固定

        public CowInspectItem(string platPath, string inspectItemName, int itemIndex = 0, LogNetD.ILogNet logNet = null)
        {
            try
            {
                InspectItemPath = platPath + "\\" + inspectItemName;
                InspectItemName = inspectItemName;
             
                if (logNet != null)
                {
                    this.logNet = logNet;
                }
                if (!InitParam())
                {
                    //return;
                }


                if (inspectItemParam.Regions != null)
                {
                    for (int i = 0; i < inspectItemParam.Regions.Count; i++)
                    {
                        regions.Add(new MeasureRegion(InspectItemPath, inspectItemParam.Regions[i]));
                    }
                }
                initStatus = InitStatus.初始化完成;
            }
            catch (Exception ex)
            {
                if (this.logNet != null)
                {
                    logNet.WriteError(inspectItemName + "初始化异常");
                    logNet.WriteException(ex);
                }
                initStatus = InitStatus.检测项初始化异常;
            }
        }
        /// <summary>
        /// 参数初始化
        /// </summary>
        private bool InitParam()
        {
            try
            {
                XmlSerializer xs = new XmlSerializer(typeof(InspectItemParam));

                if (File.Exists(InspectItemPath + "\\" + "InspectItemParam.xml"))
                {
                    using (Stream stream = new FileStream(InspectItemPath + "\\" + "InspectItemParam.xml", FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        inspectItemParam = xs.Deserialize(stream) as InspectItemParam;
                        stream.Close();
                    }


                    switch (inspectItemParam.MatchClassType)
                    {
                        case MatchClassType.常规定位:
                            matchMeth = new InspectionSystem.MatchMeths.MatchMeth(InspectItemPath, inspectItemParam.MatchName);
                            break;
                        case MatchClassType.模糊定位:
                            matchMeth = new InspectionSystem.MatchMeths.NCCMatchMeth(InspectItemPath, inspectItemParam.MatchName);
                            break;
                        default:
                            break;
                    }
                    return true;
                }
                else
                {
                    initStatus = InitStatus.检测项参数文件不存在;
                    return false;
                }
            }
            catch (Exception ex)
            {
                if (this.logNet != null)
                {
                    logNet.WriteError(InspectItemName + "初始化参数异常");
                    logNet.WriteException(ex);
                }
                return false;
            }

        }
        /// <summary>
        /// 保存检测项参数，以及匹配参数
        /// </summary>
        public void SaveParam()
        {
            try
            {
                try
                {
                    if(!Directory.Exists(InspectItemPath))
                    {
                        Directory.CreateDirectory (InspectItemPath);
                    }
                    XmlSerializer xs = new XmlSerializer(typeof(InspectItemParam));

                    using (Stream stream = new FileStream(InspectItemPath + "\\" + "InspectItemParam.xml", FileMode.Create, FileAccess.Write, FileShare.Read))
                    {
                        xs.Serialize(stream, inspectItemParam);
                        stream.Close();
                    }
                    matchMeth.SaveParam();
                }
                catch (FileNotFoundException ex) {
                    if(logNet != null)
                    {
                        logNet.WriteError (InspectItemName + "保存参数异常");
                        logNet.WriteException (ex);
                    }
                }

          

                foreach (var item in regions)
                {
                    item.SaveParam();
                }
            }
            catch (Exception ex)
            {
                if (this.logNet != null)
                {
                    logNet.WriteError(InspectItemName + "保存参数异常");
                    logNet.WriteException(ex);
                }
            }
        }
        #region 获取区域对象
        /// <summary>
        /// 根据设定的索引获取区域
        /// </summary>
        /// <param name="regionIndex"></param>
        /// <returns></returns>
        public MeasureRegion GetRegionItem(int regionIndex)
        {
            foreach (var item in regions)
            {
                if (item.regionParam.RegionIndex == regionIndex)
                {
                    return item;
                }
            }
            return null;
        }
        /// <summary>
        /// 根据区域名称获取区域
        /// </summary>
        /// <param name="regionIndex"></param>
        /// <returns></returns>
        public MeasureRegion GetRegionItem(string name)
        {
            foreach (var item in regions)
            {
                if (item.RegionName == name)
                {
                    return item;
                }
            }
            return null;
        }
        /// <summary>
        /// 根据区域颜色返回区域项。
        /// </summary>
        /// <param name="regionColor"></param>
        /// <returns></returns>
        public MeasureRegion GetRegionItem(Color regionColor)
        {
            foreach (var item in regions)
            {
                if (item.regionParam.RegionColor == regionColor)
                {
                    return item;
                }
            }
            return null;
        }
        //设置系统参数
        public void SetSystemParam(InspectSystemParam sys)
        {
            //量测系统参数
            inspectPlatSystemParam.MeasureSystemScale = sys.MeasureSystemScale;//系统参数固定
            inspectPlatSystemParam.CamerePixRatio = sys.CamerePixRatio;
            foreach (var item in regions)
            {
                item.SetSysParam (sys);
            }
        }
        #endregion
        public InitStatus GetInitStatus()
        {
            if (initStatus == InitStatus.初始化完成)
            {
                return initStatus;
            }
            else
            {
                return initStatus;
            }
        }

        public void UpdateRegionPath(string newInspectItemPath)
        {
            foreach (var item in regions)
            {
                item.RegionDir = newInspectItemPath + "\\" + item.RegionName;
                item.UpdateInspectMethPath(item.RegionDir);
            }
        }
        public bool DeleteParamFile()
        {
            try
            {
                if (Directory.Exists (InspectItemPath))
                {
                    Directory.Delete (InspectItemPath, true);
                }
            }
            catch (Exception ex)
            {
                
                return false;
            }
            return true;
        }

        public bool SetLightTime(int time)
        {
            inspectItemParam.ItemLightTime = time;
            return true;
        }
        public int  GetLightTime()
        {
           return  inspectItemParam.ItemLightTime;
        }

        #region 移除定位  
        ///// <summary>
        ///// 只进行匹配，不进行剔除，排序等阶段
        ///// </summary>
        ///// <param name="img">检测图像</param>
        ///// <param name="matchResult">匹配结果</param>
        ///// <returns></returns>
        //public InspectRunStatus StartMatchOnly(HObject img, ref MatchResult matchResult, double AngleStartRad = 0, double AngleExtentRad = 0)
        //{
        //    if (matchMeth.StartMatchOnly(img, ref matchResult, "All", AngleStartRad, AngleExtentRad)!=MatchRunStatus.定位正常)
        //    {
        //        return InspectRunStatus.匹配异常;
        //    }
        //    else
        //    {
        //        return InspectRunStatus.检测正常;
        //    }

        //}
        #endregion

        /// <summary>
        /// 进行检测
        /// </summary>
        /// <param name="img"></param>
        /// <param name="matchResult"></param>
        /// <param name="inspectResult"></param>
        /// <param name="runMode"></param>
        /// <returns></returns>
        public void StartInspect(HObject img, MatchResultCol matchResult, ref InspectResult inspectResult, ref CommonDatas commonDatas, RunMode runMode)
        {

            HOperatorSet.GenEmptyObj(out emptyRegion);


            HOperatorSet.TestEqualObj(img, emptyRegion, out isEmpty);
            if (isEmpty != 1)
            {

                InspectionSystem.CryMatchPoint cryMatchPoint;
                for (int i = 0; i < inspectResult.CryInspectMes.Count; i++)
                {
                    cryMatchPoint = inspectResult.CryInspectMes[i].mCryInspectPoint.GetSelectMatchData(inspectItemParam.FollowMatchName);
                    if (cryMatchPoint != null)
                    {
                        inspectResult.CryInspectMes[i].Homat2D.Dispose();
                        cryMatchPoint.GetCryHomat2D(out inspectResult.CryInspectMes[i].Homat2D);
                    }
                    else
                    {
                        inspectResult.CryInspectMes[i].Result = false;
                        //inspectResult.CryInspectMes[i].CryNGReason = "未获取到晶粒定位信息";
                    }
                    commonDatas.cryCommonDatas[i].inspectItemCommonDatas.Add(new InspectItemCommonData(InspectItemName));
                }

                //当前检测项内有多少个区域，
                string curInspectItem;
                foreach (MeasureRegion region in regions)
                {
                    //设置当前检测区域
                    commonDatas.CurrentInspectRegionName = region.RegionName;
                    curInspectItem = commonDatas.CurrentInspectItemName;
                    for (int i = 0; i < commonDatas.cryCommonDatas.Count; i++)
                    {
                        //在对应的位置添加该区域的公共数据对象
                        commonDatas.cryCommonDatas[i].inspectItemCommonDatas.Find(s => { return s.InspectItemName.Equals(curInspectItem); }).regionCommonDatas.Add(new InspectRegionCommonData(region.RegionName));
                    }
                    region.SetSysParam (inspectPlatSystemParam);
                    //输入的图像应该是对应光的图像，(对每个区域进行检测，使用区域内部配置的方法)
                    region.StartInspect(img, matchResult, ref inspectResult, ref commonDatas, runMode);

                }

            }
            //else
            //{
            //    //如果图像为空
            //    for (int i = 0; i < matchResult.Rows.Length; i++)
            //    {
            //        cryInspectMes = new CryInspectMes();

            //        cryInspectMes.MatchRow = matchResult.Rows[i];
            //        cryInspectMes.MatchColumn = matchResult.Columns[i];
            //        cryInspectMes.MatchPhi = matchResult.Phis[i];
            //        cryInspectMes.MatchScore = matchResult.Scores[i];
            //        //获得该检测项的模板原点后进行计算，得到每个晶粒的变换矩阵,并生成每个晶粒的信息集合类
            //        HOperatorSet.VectorAngleToRigid(matchLocation.MatchLocaRow, matchLocation.MatchLocaCol, matchLocation.MatchLocaPhi,
            //           cryInspectMes.MatchRow, cryInspectMes.MatchColumn, cryInspectMes.MatchPhi, out cryInspectMes.Homat2D);

            //        cryInspectMes.Result = false;
            //        inspectResult.CryInspectMes.Add(cryInspectMes);
            //    }
            //}

        }


        public void DisposeData()
        {
            if (inspectItemParam.MeasureMentRegion != null)
                inspectItemParam.MeasureMentRegion.Dispose();
            foreach (MeasureRegion item in regions)
            {
                item.DisposeData();
            }
         
            if (emptyRegion != null)
                emptyRegion.Dispose();
        }
    }


    public class InspectItemParam
    {
        /// <summary>
        /// 该道光是否定位
        /// </summary>
        public bool UseToMatch = true;
        /// <summary>
        /// 使用定位模板名称
        /// </summary>
        public string FollowMatchName = "主定位";
        /// <summary>
        /// 该检测项是否进行检测
        /// </summary>
        public bool UseToInspect = true;

      
        public int mMatchClassType;
        public MatchClassType MatchClassType
        {
            get { return (MatchClassType)mMatchClassType; }
            set { mMatchClassType = (int)value; }
        }

        public string MatchName { get; set; } = "主定位";
        /// <summary>
        /// 是否开启多晶体检测
        /// </summary>
        public bool UseToMoreCysInsp = false;
        /// <summary>
        /// 该检测项有哪些区域。
        /// </summary>
        public List<string> Regions = new List<string>();


        /// <summary>
        /// 检测时图像应该保存为集合，确认该检测项使用的图像是集合的哪张图
        /// </summary>
        public int ImageIndex = 0;

        /// <summary>
        /// 检测项索引，给自己识别用，并不是对应实际检测的索引
        /// </summary>
        public int ItemIndex;

        /// <summary>
        /// 卡通图区域???这个区域是用来干甚么的
        /// </summary>
        [XmlIgnore]
        public HObject MeasureMentRegion = new HObject();
        /// <summary>
        /// 检测项使用那一道光
        /// </summary>
        public int itemLightTime = 1;

        [CategoryAttribute("检测项参数信息"), DisplayName("该道光是否定位")]
        public bool bUseToMatch
        {
            get { return UseToMatch; }
            set { UseToMatch = value; }
        }
        [CategoryAttribute("检测项参数信息"), DisplayName("该检测项是否进行检测")]
        public bool bUseToInspect
        {
            get { return UseToInspect; }
            set { UseToInspect = value; }
        }
        [CategoryAttribute("检测项参数信息"), DisplayName("是否开启多晶体检测")]
        public bool bUseToMoreCysInsp
        {
            get { return UseToMoreCysInsp; }
            set { UseToMoreCysInsp = value; }
        }
        [CategoryAttribute ("检测项参数信息"), DisplayName ("使用图片索引")]
        public int UseImageIndex
        {
            get { return ImageIndex + 1; }
            set { ImageIndex = value - 1; }
        }
        [CategoryAttribute ("检测项参数信息"), DisplayName ("使用第几道光")]
        public int ItemLightTime
        {
            get { return itemLightTime; }
            set { itemLightTime = value; }
        }
    }
 }
