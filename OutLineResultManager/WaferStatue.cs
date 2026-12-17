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

namespace D_COW
{
    enum enWaferState
    {
          图像列表中存在图片_超时异常,
          图片发送异常_已终止发送,
          转正失败,
          采图中,
          检测中,
          检测完成,
          检测完成_进行合档_生成数据,
          检测合档OK,
          检测合档NG,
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


        [XmlIgnore]
        public object lockObj = new object ();

        #region 构造函数
        public WaferStatue(string id)
        {
            WaferID = id;
        }

        public WaferStatue()
        {
        }
        public WaferStatue(string id, string state, int cass, int layer, string judgeMes, string Time)
        {
            this.WaferID = id;
            this.status = state;
            this.CassertteNo = cass;
            this.LayerNo = layer;
            this.resultDispInfo = new OutReportManager.ResultDispInfo();
            this.resultDispInfo.JudgeMes = judgeMes;
            this.InspectTime = Time;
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
            PropertyChanged?.Invoke (this, new PropertyChangedEventArgs (propertyName));
        }
        #endregion
        #region 片号标志
        ///// <summary>
        ///// 查看检测数目是否一直在变化
        ///// </summary>
        //[XmlIgnore]
        //Stopwatch sw_valueChange = new Stopwatch();
        ///// <summary>
        ///// 指示该片号是发送片，但还不能开始发送
        ///// </summary>
        //[XmlIgnore]
        //public bool SendingWafer = false;
        //[XmlIgnore]
        //public bool IsAllowSendImg = false;

        /// <summary>
        /// 料片是否在发送中
        /// </summary>
        [XmlIgnore]
        public bool IsSendingImg = false;

        /// <summary>
        /// 是否进行检测且后续步骤都完成
        /// </summary>
        public bool IsDealFinish = false;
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
        [XmlIgnore]
        public int SnapPosAll = 0;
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
        public DateTime RunStartTime { get; set; }

        /// <summary>
        /// 开始检测时间
        /// </summary>
        public DateTime InspectStartTime { get; set; }

        /// <summary>
        /// 检测结束时间
        /// </summary>
        public DateTime InspectEndTime { get; set; }

        /// <summary>
        /// 检测时间
        /// </summary>
        public string InspectTime { get; set; }

        /// <summary>
        /// 最终时间
        /// </summary>
        public string FinalTime { get; set; }
        #endregion
        #region 主属性

        #region 自动属性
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
        public string CassetID { set; get; } = "";
        /// <summary>
        /// 配方名称
        /// </summary>
        public string RecipeName { set; get; } = "";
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
                //if (MainForm.isStarting) return;

                if (Status != enWaferState.采图中.ToString())
                {
                    if (snapPosNumFont != 0) { Status = enWaferState.采图中.ToString (); }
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
                NotifyPropertyChanged("SnapFontAllNum");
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
                NotifyPropertyChanged ("finishNum");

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
                        #region 更新Map
                        //if(File.Exists(COriMapDataManage.m_strOriMapFileFullPath))
                        //{
                        //   if( DialogResult.Yes ==  MessageBox.Show(HW.Instance.RecipeParam.CurrentProject + "::项目中已经存在Map档,是否更新","提示", MessageBoxButtons.YesNo))
                        //   {
                        //        //修改默认bin值和颜色
                        //        COriMapDataManage.ModifyChipData (m_stfinshChipInfo.list_FontChipInfo, 1, 1, out m_stfinshChipInfo.list_ProbeChipInfo);
                        //        COriMapDataManage.WriteChipInfoList (HW.Instance.RecipeParam.ProductBasePath, HW.Instance.RecipeParam.CurrentProject, m_stfinshChipInfo.list_ProbeChipInfo);
                        //    }
                        //}
                        //else
                        //{
                        //    //修改默认bin值和颜色
                        //    COriMapDataManage.ModifyChipData (m_stfinshChipInfo.list_FontChipInfo, 1, 1, out m_stfinshChipInfo.list_ProbeChipInfo);
                        //    COriMapDataManage.WriteChipInfoList (HW.Instance.RecipeParam.ProductBasePath, HW.Instance.RecipeParam.CurrentProject, m_stfinshChipInfo.list_ProbeChipInfo);
                        //}
                        #endregion
                        isFinishFont = true;    //检测完成
                        isFinishAll = true;
                        return;
                    }

                    Status = enWaferState.检测完成_进行合档_生成数据.ToString ();
                    isFinishAll = true;
                    isFinishFont = true;    //检测完成
                    //进行合档，生成报表
                    InspectEndTime = DateTime.Now;
                    InspectTime = (DateTime.Now - InspectStartTime).TotalMilliseconds.ToString ();

                    if (CombainFileFun != null)
                    {
                            //合档
                         bool rst = CombainFileFun (waferID, this);

                         if (rst)
                         {
                            Status = enWaferState.检测合档OK.ToString ();
                            isOk = true;
                         }
                         else
                         {
                             Status = enWaferState.检测合档NG.ToString ();
                             isOk = false;                  
                         }

                        // string dirpath = HW.Instance.TcpServer.itcpServer.ImageSavePath + "\\" + waferID + "\\";
                        //if(HW.Instance.basicParam.IsDeleteFinishImage == true)
                        //{
                        //    FileOperate.DeleteFolder (dirpath);
                        //}
                    }
                    IsDealFinish = true;
                    FinalTime = (DateTime.Now - InspectStartTime).TotalMilliseconds.ToString();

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
        #endregion
        #region 正检相关
        #region  正检拍照数
        public int snapPosNumFontSup = 0;//因为原子操作不能直接作用于属性，所以添加一个变量
        int snapPosNumFont = 0;
      
        /// <summary>
        /// 拍照位置数
        /// </summary>
        public int SnapPosNumFont
        {
            get { return snapPosNumFont; }
            set
            {
                snapPosNumFont = value;
            }
        }
        #endregion

        #region 正检完成数
        public int finishNumFontSup = 0;//因为原子操作不能直接作用于属性，所以添加一个变量
        int finishNumFont = 0;

        /// <summary>
        /// 检测完成数
        /// </summary>
        public int FinishNumFont
        {
            get { return finishNumFont; }
            set
            {
                finishNumFont = value;
                NotifyPropertyChanged ("finishNumFont");
            }
        }
        #endregion

        #region 正检完成
        bool isFinishFont = false;

        /// <summary>
        /// 正检是否完成完成
        /// </summary>
        public bool IsFinishFont
        {
            get
            {
                return isFinishFont;
            }
            set { isFinishFont = value; }

        }
        #endregion
        #endregion
        #region 量测相关
        public int snapPosNumSupMeasure = 0; //量测点位计数，因为原子操作不能直接作用于属性，所以添加一个变量
        int snapPosNumMeasure;               //量测点位计数记录
        public int SnapPosNumMeasure
        {
            get { return snapPosNumMeasure; }
            set
            {
                snapPosNumMeasure = value;
                NotifyPropertyChanged ("SnapPosNumMeasure");
            }
        }
        public int finishNumMeasureSup = 0; //量测完成点位,因为原子操作不能直接作用于属性，所以添加一个变量记录
        int finnishNumMeasure;
        public int FinishNumMeasure
        {
            get { return finnishNumMeasure; }
            set
            {
                finnishNumMeasure = value;
                NotifyPropertyChanged ("FinishNumMeasure");
            }
        }
        bool isFinishMeasure = false;       //量测是否完成的标志位
        public bool IsFinishMeasure
        {
            get{
                return isFinishMeasure;
            }
            set{
                isFinishMeasure = value;
            }
        }
        #endregion
        #region 保留数据

        /// <summary>
        /// 晶粒相关信息 ChipInfo数据不进行序列化，进行文件读取
        /// </summary>
        public OutReportManager.ChipInfoCol m_stfinshChipInfo = new OutReportManager.ChipInfoCol();
    
        /// <summary>
        /// 统计数据
        /// </summary>
        public OutReportManager.ResultDispInfo resultDispInfo;

        /// <summary>
        /// 要输出的文件数据
        /// </summary>
        public OutReportManager.OutResultFileDatas OutResultFileDatas;

        #endregion

        #region 方法
        /// <summary>
        /// 重新发送 重置对应信息
        /// </summary>
        public void ResetSend()
        {
            m_stfinshChipInfo = new OutReportManager.ChipInfoCol();
            resultDispInfo = new OutReportManager.ResultDispInfo();
            OutResultFileDatas = new OutReportManager.OutResultFileDatas();
            IsDealFinish = false;
            IsCombining = false;

            finishNumFontSup = 0;
            FinishNumFont = 0;
            IsFinishFont = false;

            finishNumSup = 0;
            FinishNum = 0;
            IsFinishAll = false;

            ImageFileInfoList.Clear();
            ImageFileInfoList.AddRange(debugParam.ImageFileInfoListCopy);
        }
        ///// <summary>
        ///// 进行发送
        ///// </summary>
        //public void StartSend()
        //{
        //    //获取所有辅机
        //    List<TcpNetClientMessage> PCs = GetSlavePCs();
        //    HW.LogNet.WriteInfo ("开始发送片号:" + waferID);
        //    isFinishAll = false;
        //    isFinishFont = false;

        //    //设为发送片
        //    SendingWafer = true;
        //    //可以发送
        //    IsAllowSendImg = true;
       
        //    isFinishMeasure = false;

        //    sw_valueChange.Restart();
        //    Stopwatch swMeasure = new Stopwatch ();

       
        //    //*****************//
        //    //正常逻辑为正面检测完成,并合档完成，才进行量测计算
        //    //正面检测
        //    while (!isFinishAll)
        //    {
        //        Thread.Sleep (30);
        //        try
        //        {
        //            PCs = GetSlavePCs ();
        //            if (PCs.Count == 0)
        //            {
        //                sw_valueChange.Restart ();
        //                HW.LogNet.WriteInfo ("未找到可以发送的子机");
        //                Thread.Sleep (1000);
        //                break;      //没有辅机则跳出处理循环
        //                            // continue;//没有辅机可以处理则循环等待
        //            }

        //            //如果队列里持续5秒没有图片
        //            if (ImageFileInfoList.Count == 0 && sw_valueChange.ElapsedMilliseconds > 20000)
        //            {
        //                //Status = "图像列表中未存在图片，超时异常";
        //                Status = enWaferState.图像列表中存在图片_超时异常.ToString ();
        //                isFinishAll = true;//强制认为完成
        //            }
        //            //停止发送
        //            if (IsAllowSendImg == false)
        //            {
        //                HW.LogNet.WriteInfo("片号:" + waferID + "停止发送");
        //                return;
        //            }
        //            if (ImageFileInfoList.Count > 0)
        //            {
        //                if (!StartInsptect)
        //                {
        //                    InspectStartTime = DateTime.Now;
        //                    StartInsptect = true;
        //                }

        //                string imageInfo;
        //                lock (lockObj)
        //                {
        //                    imageInfo = ImageFileInfoList[0];
        //                }

        //                sw_valueChange.Restart ();

        //                //重新分配
        //                debugParam.SendTimes++;
        //                int PcID = debugParam.SendTimes % PCs.Count;

        //                TcpNetClientMessage client = PCs[PcID];

        //                var clients = HW.Instance.TcpServer.itcpServer.ClientSocketList;

        //                var clientFind = clients.Find (s => s.Ip == client.ClientIP);

        //                if (clientFind == null)
        //                {
        //                    HW.LogNet.WriteError (string.Format ("{0}号子机没有正常连接", PcID));
        //                    continue;
        //                }
        //                try
        //                {
        //                    if (imageInfo == "2G4J1")
        //                    {

        //                    }
        //                    HW.Instance.TcpServer.itcpServer.SendData (clientFind, imageInfo + "$", Encoding.Default);

        //                    if (HW.Instance.debugParam.isShowTcpSendMsg) HW.LogNet.WriteInfo ("Send:" + imageInfo);
        //                }
        //                catch (Exception ex)
        //                {
        //                    HW.LogNet.WriteError (string.Format ("{0}号子机发送{1}失败", PcID, imageInfo));
        //                    HW.LogNet.WriteException (ex);
        //                    continue;
        //                }
        //                //运行到这里，表示数据正常发送，此时把数据从列表中删除
        //                lock (lockObj)
        //                {
        //                    ImageFileInfoList.Remove (imageInfo);
        //                }
        //                //保留一份总的数据
        //                debugParam.ImageFileInfoSendList.Add (imageInfo);

        //                //统计到子机的数据中
        //                WaferClientColData waferSlaveColData = debugParam.slaveColDatas.Find (s => s.ClientName == client.ClientName);
        //                if (waferSlaveColData != null)
        //                {
        //                    waferSlaveColData.ImageFileInfoSendList.Add (imageInfo);
        //                }
        //                else
        //                {
        //                    waferSlaveColData = new WaferClientColData (client.ClientName, client.ClientIP);
        //                    waferSlaveColData.ImageFileInfoSendList.Add (imageInfo);
        //                    debugParam.slaveColDatas.Add (waferSlaveColData);
        //                }
        //                //Thread.Sleep(200);//不要发送太快
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            HW.LogNet.WriteError ("图片发送异常,已中止发送");
        //            //Status = "图片发送异常,已中止发送";
        //            Status = enWaferState.图片发送异常_已终止发送.ToString ();
        //            break;
        //        }
        //    }
        //    #region 量测
        //    ////使用正检完成信号控制是否进入,量测是否完成跳出循环
        //    ////量测辅机发送流程
        //    //while (!isFinishMeasure)
        //    //{
        //    //    Thread.Sleep (10);
        //    //    try
        //    //    {
        //    //        PCs = GetMeasureSlavePCs ();
        //    //        if (PCs.Count == 0)
        //    //        {
        //    //            swMeasure.Restart ();
        //    //            HW.LogNet.WriteInfo ("未找到可以发送的子机");
        //    //            Thread.Sleep (1000);
        //    //            break;      //没有辅机则跳出处理循环

        //    //        }
        //    //        //如果队列里持续5秒没有图片
        //    //        if (ImageFileMeasureInfoList.Count == 0 && swMeasure.ElapsedMilliseconds > 120000)
        //    //        {
        //    //            //Status = "图像列表中未存在图片，超时异常";
        //    //            Status = enWaferState.量测图像列表中存在图片_超时异常.ToString ();
        //    //            isFinishMeasure = true;//强制认为完成
        //    //        }
        //    //        //
        //    //        if (ImageFileMeasureInfoList.Count > 0)
        //    //        {
        //    //            string imageInfo;
        //    //            lock (lockObj)
        //    //            {
        //    //                imageInfo = ImageFileMeasureInfoList[0];
        //    //            }
        //    //            swMeasure.Restart ();

        //    //            //重新分配
        //    //            debugParam.SendMeasureTimes++;
        //    //            int PcID = debugParam.SendMeasureTimes % PCs.Count;

        //    //            TcpNetClientMessage client = PCs[PcID];

        //    //            var clients = HW.Instance.TcpServer.itcpServer.ClientSocketList;

        //    //            var clientFind = clients.Find (s => s.Ip == client.ClientIP);

        //    //            if (clientFind == null)
        //    //            {
        //    //                HW.LogNet.WriteError (string.Format ("量测{0}号子机没有正常连接", PcID));
        //    //                continue;
        //    //            }
        //    //            try
        //    //            {
        //    //                HW.Instance.TcpServer.itcpServer.SendData (clientFind, imageInfo + "$", Encoding.Default);

        //    //                if (HW.Instance.debugParam.isShowTcpSendMsg) HW.LogNet.WriteInfo ("Send:" + imageInfo);
        //    //            }
        //    //            catch (Exception ex)
        //    //            {
        //    //                HW.LogNet.WriteError (string.Format ("量测{0}号子机发送{1}失败", PcID, imageInfo));
        //    //                HW.LogNet.WriteException (ex);
        //    //                continue;
        //    //            }
        //    //            //运行到这里，表示数据正常发送，此时把数据从列表中删除
        //    //            lock (lockObj)
        //    //            {
        //    //                ImageFileMeasureInfoList.Remove (imageInfo);
        //    //            }
        //    //            //保留一份总的数据
        //    //            debugParam.ImageFileMeasureInfoSendList.Add (imageInfo);

        //    //            //统计到子机的数据中
        //    //            WaferClientColData waferSlaveColData = debugParam.MeasureSlaveColDatas.Find (s => s.ClientName == client.ClientName);
        //    //            if (waferSlaveColData != null)
        //    //            {
        //    //                waferSlaveColData.ImageFileInfoSendList.Add (imageInfo);
        //    //            }
        //    //            else
        //    //            {
        //    //                waferSlaveColData = new WaferClientColData (client.ClientName, client.ClientIP);
        //    //                waferSlaveColData.ImageFileInfoSendList.Add (imageInfo);
        //    //                debugParam.MeasureSlaveColDatas.Add (waferSlaveColData);
        //    //            }
        //    //        }
        //    //    }
        //    //    catch (Exception ex)
        //    //    {
        //    //        HW.LogNet.WriteError ("图片发送异常,已中止发送");
        //    //        //Status = "图片发送异常,已中止发送";
        //    //        Status = enWaferState.图片发送异常_已终止发送.ToString ();
        //    //        break;
        //    //    }
        //    //}
        //    #endregion
        //}
        ///// <summary>
        ///// 获取辅机数目
        ///// </summary>
        ///// <returns></returns>
        //public List<TcpNetClientMessage> GetSlavePCs()
        //{
        //    return HW.Instance.TcpServer.clients.FindAll(s => s.OpenFlag == true && s.IsMaster == false && s.ConntectStatus == true);
        //}
        ////获取所有量测辅机
        //public List<TcpNetClientMessage> GetMeasureSlavePCs()
        //{
        //    return HW.Instance.TcpServer.clients.FindAll (s => s.IsOpenMeasureFlag == true && s.IsMaster == false && s.ConntectStatus == true);
        //}

        #endregion
    }

    /// <summary>
    /// 检测保留数据,ChipInfo类数据不进行序列化，将值保存在csv文件上
    /// </summary>
    //public class FinshChipInfo
    //{
    //    #region 正检相关晶粒数据
    //    /// <summary>
    //    /// 正检晶粒列表
    //    /// </summary>
    //    [XmlIgnore]
    //    public List<ChipInfo> list_FontChipInfo;
    //    /// <summary>
    //    /// 正检晶粒数组
    //    /// </summary>
    //    [XmlIgnore]
    //    public ChipInfo[,] arry_FonrChipInfo;
    //    #endregion

    //    #region 背检相关晶粒数据
    //    /// <summary>
    //    /// 背检晶粒列表
    //    /// </summary>
    //    [XmlIgnore]
    //    public List<ChipInfo> list_BackChipInfo;
    //    /// <summary>
    //    /// 背检晶粒数组
    //    /// </summary>
    //    [XmlIgnore]
    //    public ChipInfo[,] arry_BackChipInfo;
    //    #endregion

    //    #region 正背合档相关晶粒数据
    //    /// <summary>
    //    /// 正背合档晶粒数组
    //    /// </summary>
    //    [XmlIgnore]
    //    public ChipInfo[,] arry_FBCombineChipInfo;
    //    /// <summary>
    //    /// 正背合档晶粒旋转数组
    //    /// </summary>
    //    [XmlIgnore]
    //    public ChipInfo[,] arry_FBCombineChipInfoRotate;
    //    #endregion

    //    #region 点测文件相关晶粒数据
    //    /// <summary>
    //    /// 点测晶粒数据列表
    //    /// </summary>
    //    [XmlIgnore]
    //    public List<ChipInfo> list_ProbeChipInfo;
    //    /// <summary>
    //    /// 点测晶粒数组
    //    /// </summary>
    //    [XmlIgnore]
    //    public ChipInfo[,] arry_ProbeChipInfo;
    //    #endregion

    //    #region 点测与正背合档相关晶粒数据
    //    /// <summary>
    //    /// 点测与正背检合档晶粒列表
    //    /// </summary>
    //    [XmlIgnore]
    //    public List<ChipInfo> list_FinalCombineChipInfo;
    //    /// <summary>
    //    /// 点测与正背检合档晶粒数组
    //    /// </summary>
    //    [XmlIgnore]
    //    public ChipInfo[,] arry_FinalCombineChipInfo;

    //    #endregion

    //    /// <summary>
    //    /// 点测OKAOING的晶粒列表
    //    /// </summary>
    //    [XmlIgnore]
    //    public List<ChipInfo> list_ProbeOKAOINGChipInfo;

    //    /// <summary>
    //    /// 点测文件原始数据
    //    /// </summary>
    //    public List<string> list_ProbeFileOriData;
    //    /// <summary>
    //    /// 点测文件输出数据
    //    /// </summary>
    //    public List<string> list_ProbeFileOutData;

    //    /// <summary>
    //    /// 点测与正背检合档晶粒数据的偏移
    //    /// </summary>
    //    [XmlIgnore]
    //    public TwoDIndex FinalCombineOffset;
    //}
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
        //量测信息项
        //量测需要发送的图片数目
        public int SendMeasureImgNum = 0;
        //量测发送出去的数目
        public int SendMeasureTimes = 0;
        //量测已发送图片信息列表
        public List<string> ImageFileMeasureInfoSendList = new List<string> ();
        //量测未知的接收信息
        public List<string> UnKnowMeasureRecData = new List<string> ();
        //量测各个子机信息统计
        public List<WaferClientColData> MeasureSlaveColDatas = new List<WaferClientColData> ();
    }
    /// <summary>
    /// 统计各子机的数据
    /// </summary>
    [Serializable]
    public class WaferClientColData
    {
        public object LockObj = new object();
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
        public WaferClientColData()
        {

        }    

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

    }
}
