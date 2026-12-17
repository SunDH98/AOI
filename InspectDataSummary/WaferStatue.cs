/**********************************************

      类 名 称:WaferStatue
      命名空间:D_COW.DataInfo
      创建时间:2021/7/8 11:10:53
      作    者:DingHW
      描    述：
      修改时间:
      修 改 人:
      版 本 号:v1.0.0

**********************************************/

using DataStructure;
using DataStructureBase;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace InspectDataSummary
{
    public class SaveWaferImgParam
    {
        [CategoryAttribute("保存原图参数"), DisplayName("料片保存最多数目")]
        public int WaferSaveNum { get; set; } = 25;
        [CategoryAttribute("保存原图参数"), DisplayName("料片NG最多数目")]
        public int WaferNGnum { get; set; } = 15;
        [CategoryAttribute("保存原图参数"), DisplayName("按时间段保存NG图")]
        public bool OnlySaveNGInTime { get; set; } = false;
        [CategoryAttribute("保存原图参数"), DisplayName("开始保存NG原图时间段")]
        public DateTime TimeStart { get; set; } = DateTime.Parse("8:30");
        [CategoryAttribute("保存原图参数"), DisplayName("结束保存NG原图时间段")]
        public DateTime TimeEnd { get; set; } = DateTime.Parse("20:30");

        public bool JudgeInTime(DateTime dateTime)
        {
            TimeSpan ts_start = TimeStart.TimeOfDay;
            TimeSpan ts_end = TimeEnd.TimeOfDay;
            TimeSpan ts_now = dateTime.TimeOfDay;
            if (ts_start >= ts_end)
            {
                if (ts_now > ts_start || ts_now < ts_end)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                if (ts_now > ts_start && ts_now < ts_end)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }



        }
    }

    public enum enWaferState
    {
        缺少可进行检测辅机_检测无法进行,
        图像列表中存在图片_超时异常,
        图片发送异常_已终止发送,
        测试文件不存在,
        转正失败,
        采图中,
        检测中,
        检测完成,
        检测完成_进行合档_生成数据,
        OK,
        NG,
        量测图像列表中存在图片_超时异常,
        量测发送异常_已终止发送,
        量测采图中,
        量测中,
        量测完成,
        量测OK,
        量测NG,
    }
    [Serializable]
    public class WaferStatue : INotifyPropertyChanged
    {
        public static Action<string, bool> UpdateStatusAction;
        public static Func<string, WaferStatue, bool> CombainFileFun;
   
        public static Func<string, WaferStatue, bool> UpdataWaferData;

        public WaferDebugParam debugParam = new WaferDebugParam ();
        //量测数据锁
        static  public ManualResetEvent m_metux = new ManualResetEvent(true);//定义同步锁，初始化为有信号状态，在有量测时，把当前片锁住,让其不能走,需要等待量测完成
                                                                             //量测数据锁
        static public ManualResetEvent m_metux_review = new ManualResetEvent(true);//定义同步锁，初始化为有信号状态，在有量测时，把当前片锁住,让其不能走,需要等待量测完成

        [XmlIgnore]
        public object lockObj = new object ();
        [XmlIgnore]
        public object lockFinishNum = new object();
        [XmlIgnore]
        public object lockUnknowMes = new object();

        #region 运行状态信息记录
        [XmlIgnore]
        MainFlow.WaferInfo mWaferInfo = new MainFlow.WaferInfo();

        public void AddWaferInfo(MainFlow.WaferInfo waferInfo)
        {
            mWaferInfo = waferInfo;
        }
        public void RemoveWaferInfo()
        {
            mWaferInfo = null;
        }
        public void AddWaferRunErrorMes(string mes)
        {
            mWaferInfo.ErrorMes.Add(mes);
        }
        public MainFlow.WaferInfo GetWaferInfo()
        {
            return mWaferInfo;
        }
        #endregion

        #region 构造函数
        public WaferStatue(string id)
        {
            WaferID = id;
        }

        public WaferStatue()
        {
        }
        public WaferStatue(string id, int cass, int layer,int chipHeight,int chipWidth,int lightCount)
        {
            this.WaferID = id;
          
            this.CassertteNo = cass;
            this.LayerNo = layer;
            this.resultDispInfo = new OutReportManager.ResultDispInfo();
            this.ChipWidth = chipWidth;
            this.ChipHeight = ChipHeight;
            this.LightCount = lightCount;
        }
        #endregion
        #region UI刷新事件
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// 该方法由每个属性Set访问器调用。
        /// </summary>
        /// <param name="propertyName"></param>
        private void NotifyPropertyChanged(string propertyName = "")
        {
            try
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
            catch (Exception)
            {

            }
         
        }
        #endregion
        #region 片号标志


        /// <summary>
        /// 料片是否发送过(发送过不代表完成)
        /// </summary>
        public bool HaveSendingImg = false;

        public bool IsUseMasterWork = false;

        /// <summary>
        /// 是否为量测片
        /// </summary>
        [XmlIgnore]
        public bool IsAlign = false;
       
        /// <summary>
        /// 是否进行检测且后续步骤都完成(是否已经进行合档)
        /// </summary>
        public bool IsDealFinish = false;
        /// <summary>
        /// 是否已经生成检测MAP
        /// </summary>
        public bool IsGenMapFinish = false;

        /// <summary>
        /// 是否正在进行合档操作了,发现在同一片中会存在多次合档情况
        /// </summary>
        public bool IsCombining = false;
        //待发送图片信息列表    格式为(1_5_0_3_SASDF4616ASD_"test2")(row_col_cameraID_lightTimes_waferID_RecipeName),要发送给辅机
        public List<string> ImageFileInfoList = new List<string>();        //检测

        //待发送图片信息列表    格式为(Measure_1_5_0_3_SASDF4616ASD_"test")(function_row_col_cameraID_lightTimes_waferID_RecipeName),要发送给辅机的量测图片
        public List<string> ImageFileMeasureInfoList = new List<string>(); //量测

        #endregion
        #region 隐藏，作为标记位判断
        /// <summary>
        /// 拍照总数 包括正背检
        /// </summary>
        private int snapPosAll = 0;
        public int SnapPosAll
        {
            get { return snapPosAll; }
            set
            {
                snapPosAll = value;
                //NotifyPropertyChanged("SnapPosAll");


            }
        }


        /// <summary>
        /// 正检拍照数目
        /// </summary>
        [XmlIgnore]
        public int SnapPosFont = 0;

        /// <summary>
        /// 量测拍照数
        /// </summary>
        [XmlIgnore]
        public int SnapPosMeasure = 0;
        
        //记录生成原始档案时的ID,用于判断是否为原始档案
        [XmlIgnore]
        public string OriMapWaferId { get; set; } = "-1";
        #endregion
        #region 时间
        /// <summary>
        /// 开始移动时间
        /// </summary>
        public DateTime RunStartTime { get; set; } = DateTime.Now;
        /// <summary>
        /// 开始移动时间
        /// </summary>
        public DateTime RunEndTime { get; set; } = DateTime.Now;
        /// <summary>
        /// 开始检测时间
        /// </summary>
        public DateTime InspectStartTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 检测结束时间
        /// </summary>
        public DateTime InspectEndTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 检测时间
        /// </summary>
        public TimeSpan InspectedTime { get; set; } = TimeSpan.Zero;
        /// <summary>
        /// 检测时间
        /// </summary>
        public string InspectTime { get; set; } = "";

        public string PlatMoveTime { get; set; } = "";
        public string InspectTime_标准式 { get; set; } = "";

        /// <summary>
        /// 最终时间
        /// </summary>
        public string FinalTime { get; set; } = "";
        #endregion

        #region 自动属性
        public int WaferSize { get; set; } = 4;
        public string LaserWaferID { get; set; } = "";
        public string WaferStation { get; set; } = "AOI";
        public string WaferProcess { get; set; } = "Null";
        //芯片刻号,等其他ID
        public string ICChipID { get; set; } = "Null";
        //产品类型
        public string ProductType { get; set; } = "";
        public double WaferPhiDiff { get; set; }
        /// <summary>
        /// 晶粒高
        /// </summary>
        public int ChipHeight { get; set; }

        /// <summary>
        /// 晶粒宽
        /// </summary>
        public int ChipWidth { get; set; }
        /// <summary>
        /// 机台名称
        /// </summary>
        public string MachineID { get; set; } = "";
        /// <summary>
        /// 操作员名称
        /// </summary>
        public string OperatorID { get; set; } = "";
        public int LightCount { get; set; }
        public int LightBackCount { get; set; }
        /// <summary>
        /// 理论晶粒数
        /// </summary>
        public int BaseCryNum { get; set; } = 100;
        #region 料片预扫数据
        public bool WaferPrescan { get; set; } = false;

        public PrescanPlat.ShotLocaMes scanShotMes = new PrescanPlat.ShotLocaMes();

        public List<PublicFuctionMeth.ScanShotPoint> shotPoint = new List<PublicFuctionMeth.ScanShotPoint>();
        #endregion
        #region 配方参数模板配置
        //配方参数模板路径
        public string RecipeDir { get; set; } = "";
        public string RecipeParamModelFilePath { get; set; } = "";
        //配方参数模板路径
        public string RecipeParamModelName { get; set; } = "";
        #endregion

        #region 主动功能开关
        public bool Active_EroMapResult { get; set; } = false;
        #endregion

        public OutReportManager.CombineCheckParamCol CombineCheckParams { get; set; } = new OutReportManager.CombineCheckParamCol();
        public List<int> LightType { get; set; }
        /// <summary>
        /// 料片进行抽测
        /// </summary>
        public bool waferSpotCheck { get; set; } = false;
        /// <summary>
        /// 料框号
        /// </summary>
        public int CassertteNo { set; get; } = 0;

        /// <summary>
        /// 层号
        /// </summary>
        public int LayerNo { set; get; } = 0;

        /// <summary>
        /// 检测模式
        /// </summary>
        public int inspectMode { set; get; } = 1;

        /// <summary>
        /// 料盒ID
        /// </summary>
        public string CassetID { set; get; } = "DefaultCasset";
        /// <summary>
        /// 配方名称
        /// </summary>
        public string RecipeName { set; get; } = "";
        /// <summary>
        /// 是否是大晶体
        /// </summary>
        public bool LargeCrystal { set; get; } = false;

        /// <summary>
        /// 料号
        /// </summary>
        public string DeviceNameid { set; get; } = "";

        /// <summary>
        /// MAP档运行扫描起始点
        /// </summary>
        public double RowScanStartPoint { set; get; } = 0;
        public double ColumnScanStartPoint { set; get; } = 0;
        /// <summary>
        /// MAP档运行扫描步长
        /// </summary>
        public double RowScanStep { set; get; } = 0;
        public double ColScanStep { set; get; } = 0;

   

        public bool UnAllowInspect = false;

        /// <summary>
        /// 报表良率卡控是否跟随配方
        /// </summary>
        public bool ReportYeildControlFollowRecipe { get; set; } = false;
        /// <summary>
        /// 报表良率卡控设置
        /// </summary>
        public List<OutReportManager.ReportYeildControlMes> reportYeildControlMes = new List<OutReportManager.ReportYeildControlMes>();
        #endregion
        #region 料片ID
        string waferID = "";
        /// <summary>
        /// 晶圆片编号
        /// </summary>
        public string WaferID
        {
            set
            {
                waferID = value;
                NotifyPropertyChanged ("WaferID");
            }

            get
            {
                if (waferID == "")
                {
                    waferID = DateTime.Now.ToString ("MM-dd HH-mm-ss");
                    return waferID;
                }
                else
                {
                    return waferID;
                }
            }
        }

        #endregion
        #region 状态
        string status = "";
        /// <summary>
        /// 检测状态
        /// </summary>
        public string Status
        {
            set { status = value; NotifyPropertyChanged ("Status"); }
            get { return status; }
        }
        #endregion
        public bool isOk = false;
        #region 总采集数
        public int snapPosNumSup = 0;//因为原子操作不能直接作用于属性，所以添加一个变量
        int snapPosNum;
        /// <summary>
        /// 总采图位置数
        /// </summary>
        public int SnapPosNum
        {
            get { return snapPosNum; }
            set
            {
                snapPosNum = value;
                NotifyPropertyChanged ("SnapPosNum");

                if (Status != enWaferState.采图中.ToString())
                {
                    if (snapPosNum != 0) { Status = enWaferState.采图中.ToString (); }
                }
            }
        }
        #endregion
        #region 正面采集数
        public int SnapFontPosAllNum
        {
            get { return SnapPosFont; }
            set 
            {   
                SnapPosFont = value;
                //NotifyPropertyChanged("SnapFontAllNum");
            }
        }
        #endregion
        #region 总存图数
        public int ImgWriteNumSup = 0;//因为原子操作不能直接作用于属性，所以添加一个变量
        int imgWriteNum;
        /// <summary>
        /// 总存图数数
        /// </summary>
        public int ImgWriteNum
        {
            get { return imgWriteNum; }
            set
            {
                imgWriteNum = value;
                NotifyPropertyChanged ("ImgWriteNum");
            }
        }
        #endregion
        #region 检测完成数
        public int finishNumSup = 0;//因为原子操作不能直接作用于属性，所以添加一个变量
        int finishNum = 0;
        /// <summary>
        /// 检测完成数
        /// </summary>
        public int FinishNum
        {
            get { return finishNum; }
            set
            {
                finishNum = value;
                NotifyPropertyChanged ("FinishNum");

                if (finishNum == 0 || SnapPosAll == 0) return;

                //检测未完成
                if (finishNum < SnapPosAll)
                {
                    if (Status != enWaferState.检测中.ToString ())
                    {
                        Status = enWaferState.检测中.ToString ();
                    }
                }
                else if (finishNum == SnapPosAll)
                {
                    if (IsCombining == true)
                    {
                        return;
                    }
                    IsCombining = true;
                    //判断是否为原始Map
                    if (WaferID == OriMapWaferId)
                    {
                        Status = enWaferState.检测完成.ToString();
                        isOk = true;
                        //要把保存文件加载上来
                        if (null != UpdataWaferData)
                            UpdataWaferData (waferID, this);
                   
                        isFinishAll = true;
                        return;
                    }

                    Status = enWaferState.检测完成_进行合档_生成数据.ToString ();
                   
                    //进行合档，生成报表
                    InspectEndTime = DateTime.Now;
                    InspectedTime = InspectEndTime - InspectStartTime;
                    InspectTime = InspectedTime.TotalMilliseconds.ToString();
                    InspectTime_标准式 = InspectedTime.ToString(@"hh\:mm\:ss");
                    isFinishAll = true;

                    if (CombainFileFun != null)
                    {
                        Task.Run(new Action(() =>
                        {
                            bool rst = CombainFileFun(waferID, this);
                            if (rst)
                            {
                                isOk = true;
                            }
                            else
                            {
                                isOk = false;
                            }
                            //IsDealFinish = true;
                            FinalTime = (DateTime.Now - InspectStartTime).TotalMilliseconds.ToString();
                            RemoveWaferInfo();
                        }));
                    }
             
                 

                }
                else if(finishNum > SnapPosFont && finishNum < SnapPosAll)
                {
                    //量测中
                    Status = enWaferState.量测中.ToString();
                }
                else if(finishNum == SnapPosAll)
                {
                    //检测量测完成
                    Status = enWaferState.量测完成.ToString ();
                }
            }
        }
        #endregion



        #region 检测是否完成
        bool isFinishAll = false;
        /// <summary>
        /// 全部检测是否完成
        /// </summary>
        public bool IsFinishAll
        {
            get
            {
                //如果子变量完成，那么就强制认为完成
                return isFinishAll;
            }
            set
            {
                isFinishAll = value;
                //如果子变量完成，那么就强制认为完成
                if (isFinishAll == true)
                {
                    NotifyPropertyChanged("IsFinishAll");
                }

                if (SnapPosNum == 0)
                {
                    isFinishAll = false;
                    NotifyPropertyChanged("IsFinishAll");
                }
                else if (FinishNum < SnapPosAll)
                {
                    isFinishAll = false;
                    NotifyPropertyChanged("IsFinishAll");
                }
                else
                {
                    isFinishAll = true;
                    NotifyPropertyChanged("IsFinishAll");
                }
            }
        }
        #endregion
    
   
        #region 量测相关
        public DataStructure.CMeasureResult Measureresultdata = new CMeasureResult();
        #endregion
        #region 保留数据

        /// <summary>
        /// 晶粒相关信息 ChipInfo数据不进行序列化，进行文件读取
        /// </summary>
        public OutReportManager.ChipInfoCol m_stfinshChipInfo = new OutReportManager.ChipInfoCol();

        /// <summary>
        /// 统计数据
        /// </summary>
        public OutReportManager.ResultDispInfo resultDispInfo = new OutReportManager.ResultDispInfo();

        /// <summary>
        /// 要输出的文件数据
        /// </summary>
        [XmlIgnore]
        public OutReportManager.OutResultFileDatas OutResultFileDatas=new OutReportManager.OutResultFileDatas();

        #endregion
        #region 方法
        /// <summary>
        /// 重新发送 重置对应信息
        /// </summary>
        public bool ResetSend()
        {
            m_stfinshChipInfo = new OutReportManager.ChipInfoCol();
            resultDispInfo = new OutReportManager.ResultDispInfo();
            OutResultFileDatas = new OutReportManager.OutResultFileDatas();
            IsDealFinish = false;
            IsGenMapFinish = false;
            IsCombining = false;
            HaveSendingImg = false;


            finishNumSup = 0;
            FinishNum = 0;
            IsFinishAll = false;

            debugParam.SendTimes = 0;
            debugParam.ImageFileInfoSendList.Clear();
            debugParam.UnKnowRecData.Clear();
            debugParam.slaveColDatas.Clear();
            if (debugParam.ImageFileInfoListCopy.Count == 0)
            {
                Log.Info("料片备份发送子机信息未空,无法重新检测!!");
                return false;
            }
            else
            {
                if (debugParam.ImageFileInfoListCopy.Count != imgWriteNum)
                {
                    ImageFileInfoList.AddRange(debugParam.ImageFileInfoListCopy);

                }
                else
                {
                    ImageFileInfoList.Clear();
                    ImageFileInfoList.AddRange(debugParam.ImageFileInfoListCopy);
                }
                return true;
            }


        }

        public void ClearChipInfoData()
        {
            foreach (ChipInfo item in m_stfinshChipInfo.list_FontChipInfo)
            {
                item.DisposeData();
            }
            m_stfinshChipInfo.list_FontChipInfo.Clear();

            foreach (ChipInfo item in m_stfinshChipInfo.list_FontChipExpandInfo)
            {
                item.DisposeData();
            }
            m_stfinshChipInfo.list_FontChipExpandInfo.Clear();
            foreach (ChipInfo item in m_stfinshChipInfo.list_CombineStateChipInfo)
            {
                item.DisposeData();
            }
            m_stfinshChipInfo.list_CombineStateChipInfo.Clear();
            foreach (ChipInfo item in m_stfinshChipInfo.list_OriOKAOINGChipInfo)
            {
                item.DisposeData();
            }
            m_stfinshChipInfo.list_OriOKAOINGChipInfo.Clear();
            foreach (ChipInfo item in m_stfinshChipInfo.list_AOINGInOriChipInfo)
            {
                item.DisposeData();
            }
            m_stfinshChipInfo.list_AOINGInOriChipInfo.Clear();
            foreach (ChipInfo item in m_stfinshChipInfo.list_CombineOKChipInfo)
            {
                item.DisposeData();
            }
            m_stfinshChipInfo.list_CombineOKChipInfo.Clear();
            foreach (ChipInfo item in m_stfinshChipInfo.list_FinalCombineChipInfo)
            {
                item.DisposeData();
            }
            m_stfinshChipInfo.list_FinalCombineChipInfo.Clear();
            foreach (ChipInfo item in m_stfinshChipInfo.list_OriChipInfo)
            {
                item.DisposeData();
            }
            m_stfinshChipInfo.list_OriChipInfo.Clear();
            foreach (ChipInfo item in m_stfinshChipInfo.list_InspectedChipInfo)
            {
                item.DisposeData();
            }
            m_stfinshChipInfo.list_InspectedChipInfo.Clear();
            foreach (ChipInfo item in m_stfinshChipInfo.list_InspectedChipInfoRotate)
            {
                item.DisposeData();
            }
            m_stfinshChipInfo.list_InspectedChipInfoRotate.Clear();
            foreach (ChipInfo item in m_stfinshChipInfo.list_OriFontChipInfo)
            {
                item.DisposeData();
            }
            m_stfinshChipInfo.list_OriFontChipInfo.Clear();
            foreach (ChipInfo item in m_stfinshChipInfo.list_OriBackChipInfo)
            {
                item.DisposeData();
            }
            m_stfinshChipInfo.list_OriBackChipInfo.Clear();
            foreach (List<ChipInfo> item in m_stfinshChipInfo.list_subProbeChipInfos)
            {
                foreach (ChipInfo items in item)
                {
                    items.DisposeData();
                }
                item.Clear();
            }
            m_stfinshChipInfo.list_subProbeChipInfos.Clear();
            m_stfinshChipInfo.list_ProbeFileOriData.Clear();
        
           

            foreach (var item in m_stfinshChipInfo.chipInfosCombineDatas)
            {
                item.Dispose();
            }
            m_stfinshChipInfo.chipInfosCombineDatas.Clear();
            OutResultFileDatas.ClearData();
        }


        public List<ChipInfo> GetInspectChips()
        {
            List<ChipInfo> chipInfos=new List<ChipInfo>();
            foreach (ChipInfo item in m_stfinshChipInfo.list_FontChipInfo)
            {
                chipInfos.Add(item.Clone());
            }
            return chipInfos;
        }
        #endregion

    }

    /// <summary>
    /// 过程调试变量
    /// </summary>
    [Serializable]
    public class WaferDebugParam
    {
        //待发送图片信息列表    格式为(1_5_0_3_SASDF4616ASD_"test2")(row_col_cameraID_lightTimes_waferID_RecipeName),要发送给辅机
        public List<string> ImageFileInfoListCopy = new List<string>();        //检测图像
        /// <summary>
        /// 需发送的图片数目
        /// </summary>
        public int SendImgNum = 0;
        /// <summary>
        /// 发送出去的数目
        /// </summary>
        public int SendTimes = 0;
        /// <summary>
        /// 已发送图片信息列表 
        /// </summary>
        public List<string> ImageFileInfoSendList = new List<string>();
        /// <summary>
        /// 未知的接收信息
        /// </summary>
        public List<string> UnKnowRecData = new List<string>();
        /// <summary>
        /// 各子机信息统计
        /// </summary>
        public List<WaferClientColData> slaveColDatas = new List<WaferClientColData>();

        public WaferClientColData GetSlaveItem()
        {
            return slaveColDatas.OrderBy(s => s.diffNum).FirstOrDefault(s => s.UseInspect == true && s.ConnectBreak == false);
        }

        public List<WaferClientColData> GetConnectBreakClient()
        {
            return slaveColDatas.Where(s => s.ConnectBreak == true).ToList();
        }
        public WaferClientColData GetImageClientLoca(string mes)
        {
            return slaveColDatas.FirstOrDefault(s => s.ImageFileInfoSendList.Contains(mes));
        }
    }
    /// <summary>
    /// 统计各子机的数据
    /// </summary>
    [Serializable]
    public class WaferClientColData
    {
        public object LockObj = new object();
        public WaferClientColData() { }
        /// <summary>
        /// 创建子机信息
        /// </summary>
        /// <param name="name">客户端名称</param>
        /// <param name="ip">客户端IP</param>
        public WaferClientColData(string name,string ip)
        {
            ClientName = name;
            ClientIP = ip;
        }
        public WaferClientColData(bool isMaster,string name,string ip)
        {
            IsMaster = isMaster;
            ClientName = name;
            ClientIP = ip;
        }
        public bool IsMaster  = false;

        public bool UseInspect { get; set; } = false;

        public bool ConnectBreak { get; set; } = false;
        /// <summary>
        /// 子机名称
        /// </summary>
        public string ClientName = "";
        /// <summary>
        /// 子机IP
        /// </summary>
        public string ClientIP = "";
        /// <summary>
        /// 已发送给该子机的图片信息
        /// </summary>
        public List<string> ImageFileInfoSendList = new List<string>();
        /// <summary>
        ///子机接收的图片信息
        /// </summary>
        public List<string> ImageFileInfoRecList = new List<string>();


        public int diffNum = 0;

        public void AddSendInfo(string info)
        {
            lock (LockObj)
            {
                ImageFileInfoSendList.Add(info);
                diffNum = ImageFileInfoSendList.Count - ImageFileInfoRecList.Count;
            }
        }

        public void AddReciveInfo(string info)
        {
            lock (LockObj)
            {
                ImageFileInfoRecList.Add(info);
                diffNum = ImageFileInfoSendList.Count - ImageFileInfoRecList.Count;
            }
        }

        public void Dispose()
        {
            ImageFileInfoSendList.Clear();
            ImageFileInfoRecList.Clear();
        }

    }
}
