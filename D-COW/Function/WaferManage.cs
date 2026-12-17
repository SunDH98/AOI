/**********************************************

      类 名 称:WaferManage
      命名空间:D_COW.Function
      创建时间:2021/7/15 8:56:49
      作    者:DingHW
      描    述：
      修改时间:
      修 改 人:
      版 本 号:v1.0.0

**********************************************/

using DataStructure;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;
using InspectDataSummary;
using System.IO;

namespace D_AOISystem
{
    public class WaferManage
    {
      
        static string filePath = AppDomain.CurrentDomain.BaseDirectory+ "\\WafersInfo.xml";


        static string waferFileColDir = AppDomain.CurrentDomain.BaseDirectory + "\\Param\\Wafers\\";
        //如果有配置配方，则更新为配方路径保存
        static string fileOriChipPath = AppDomain.CurrentDomain.BaseDirectory + "\\Ori-Map\\Ori-Map.csv";

        private static WaferManage instance = null;

        /// <summary>
        /// 有无进行料片的发送。
        /// </summary>
        [XmlIgnore]
        private bool IsWorking { get; set; } = false;

        public static WaferManage Instance
        {
            get
            {
                if (instance == null)
                {
                    Load ();
                }
                return instance;
            }
        }

        private WaferManage() {
            string solutionPath = HW.Instance.RecipeParam.RecipeParamPath;
            string currentProject = HW.Instance.RecipeParam.CurrentProject;
            
        }
  
        public static bool Save()
        {          
            bool isRet = XMLSerializer<WaferManage>.Save (Instance, filePath);           
            return isRet;
        }

        public static bool Load()
        {
            WaferManage temp = XMLSerializer<WaferManage>.Load (filePath);
            if (temp == null)
            {
                temp = new WaferManage ();
                instance = temp;
            }
            else
            {
                instance = temp;
            }
            List<WaferStatue> waferStatues = new List<WaferStatue>();
            List<DirectoryInfo> exitDirectoryInfos = new List<DirectoryInfo>();
            if (Directory.Exists(HW.Instance.systemParam.ImageSavePath))
            {
                exitDirectoryInfos = new DirectoryInfo(HW.Instance.systemParam.ImageSavePath).GetDirectories().ToList();
            }
            DirectoryInfo readyWaferDir = new DirectoryInfo(waferFileColDir + "\\Ready");
            if (!readyWaferDir.Exists)
            {
                readyWaferDir.Create();
            }
            FileInfo[] readyWaferFile = readyWaferDir.GetFiles("*.xml", SearchOption.AllDirectories);
            foreach (FileInfo item in readyWaferFile)
            {
                try
                {
                    WaferStatue waferStatue = XMLSerializer<WaferStatue>.Load(item.FullName);
                    instance.WaferList.Add(waferStatue);
                    if (exitDirectoryInfos.Count > 0)
                    {
                        int i = exitDirectoryInfos.FindLastIndex(s => s.Name == item.Name.Split('.').First());
                        if (i != -1)
                        {
                            exitDirectoryInfos.RemoveAt(i);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log.Error("序列化料片失败,已删除该缓存" + item.FullName + ex.Message);
                    item.Delete();
                }

            }
            DirectoryInfo finishWaferDir = new DirectoryInfo(waferFileColDir + "\\Finish");
            if (!finishWaferDir.Exists)
            {
                finishWaferDir.Create();
            }
        
            
            FileInfo[] finishWaferFile = finishWaferDir.GetFiles("*.xml", SearchOption.AllDirectories);
            foreach (FileInfo item in finishWaferFile)
            {
                try
                {
                    WaferStatue waferStatue = XMLSerializer<WaferStatue>.Load(item.FullName);
                    instance.WaferListFinish.Add(waferStatue);
                 
                    if (exitDirectoryInfos.Count>0)
                    {
                        int i = exitDirectoryInfos.FindLastIndex(s => s.Name == item.Name.Split('.').First());
                        if (i!=-1)
                        {
                            exitDirectoryInfos.RemoveAt(i);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log.Error("序列化料片失败,已删除该缓存" + item.FullName + ex.Message);
                    item.Delete();
                }
            }
            if (HW.Instance.systemParam.stationType == StationType.master)
            {
                if (exitDirectoryInfos.Count>0)
                {
                    if (System.Windows.Forms.DialogResult.Yes== System.Windows.Forms.MessageBox.Show("是否清空掉未记录的检测原图？？", "提示", System.Windows.Forms.MessageBoxButtons.YesNo))
                    {
                        foreach (var item in exitDirectoryInfos)
                        {
                            Log.Debug("存在未记录图片数据，进行删除" + item.FullName);
                            item.Delete(true);
                        }
                    }   
                }
            }


            instance.WaferList.ListChanged += WaferList_ListChanged;
            instance.WaferListFinish.ListChanged += WaferListFinish_ListChanged;
          
            return true;
        }

      

        [XmlIgnore]
        public static Action<string> A_UpdateInspectWafer;
        [XmlIgnore]
        public static Action<WaferStatue,bool> A_RegisterWaferBar;
        /// <summary>
        /// 通知离线检测处理出现异常报警
        /// </summary>
        [XmlIgnore]
        public static Action<string,MainFlow.WaferInfo, bool> A_OutlineInspectError;

        [XmlIgnore]
        public object LockObj = new object();
        /// <summary>
        /// 是否启动发送
        /// </summary>
        [XmlIgnore]
        public bool IsStart = false;

        /// <summary>
        /// 正在发送的料片ID
        /// </summary>
        [XmlIgnore]
        public string sendindWaferID;
        /// <summary>
        /// 检测中的料片ID
        /// </summary>
        [XmlIgnore]
        public string inspectingWaferID;

       
        /// <summary>
        /// 图片发送线程
        /// </summary>
        [XmlIgnore]
        Task task_SenddingWafer;

        /// <summary>
        /// 取消任务信息,每次启动task时都需要new
        /// </summary>
        [XmlIgnore]
        CancellationTokenSource canceltokenSource;
      
        /// <summary>
        /// 未检测的晶粒列表
        /// </summary>
        [XmlIgnore]
        private BindingList<WaferStatue> WaferList = new BindingList<WaferStatue>();
        /// <summary>
        /// 检测完成的晶粒列表
        /// </summary>
        [XmlIgnore]
        private BindingList<WaferStatue> WaferListFinish = new BindingList<WaferStatue>();

        /// <summary>
        /// 正在取图的wafer
        /// </summary>
        [XmlIgnore]
        public WaferStatue wafer_shoting;
        /// <summary>
        /// 正在检测的wafer
        /// </summary>
        [XmlIgnore]
        public WaferStatue wafer_Inspecting;
        ////刚处理完的wafer
        //public WaferStatue wafer_Finish;
        /// <summary>
        /// 查看检测数目是否一直在变化
        /// </summary>
        [XmlIgnore]
        Stopwatch sw_valueChange = new Stopwatch();


        public void StartProcess()
        {
            //int a = 1;
            //自动寻找列表中未完成的第一项，然后启动作业。循环运行
            Task.Run(() =>
            {
                string lastWaferName = "";
                WaferStatue curWafer = null;
                int time = 0;
                while (true)
                {
                    try
                    {
                        do
                        {
                            if (curWafer!=null)
                            {
                                curWafer = null;
                            }
                            if (IsStart == false)
                            {
                                Thread.Sleep(1000);
                                continue;
                            }
                            if (WaferList.Count == 0)
                            {
                                Thread.Sleep(100);
                                time++;
                                if (time == 1000)
                                {
                                    HW.Instance.CameraM.InitCamerasImageNum();
                                 
                                    time = 0;
                                }
                                continue;
                            }
                         
                            time = 0;
                            Thread.Sleep(100);
                            curWafer = WaferList.ToList().Find(s => s.IsFinishAll == false && s.HaveSendingImg == false);//第一片没有完成的并且没有进行发送过的
                        } while (curWafer == null);

                        if (curWafer != null)
                        {
                            IsWorking = true;
                            if (task_SenddingWafer != null)
                            {
                                if (task_SenddingWafer.IsCompleted && !task_SenddingWafer.IsFaulted)
                                {
                                    //Save();//先保存当前
                                    lastWaferName = curWafer.WaferID;
                                    task_SenddingWafer.Dispose();
                                    this.wafer_Inspecting = curWafer;
                                    if (task_SenddingWafer != null)
                                    {
                                        task_SenddingWafer.Dispose();
                                        canceltokenSource.Dispose();
                                        canceltokenSource = new CancellationTokenSource();
                                        task_SenddingWafer = new Task(new Action(() => SendWaferImg(canceltokenSource.Token)), canceltokenSource.Token);
                                        task_SenddingWafer.Start();
                                        Thread.Sleep(500);
                                    }

                                }
                            }
                            else
                            {
                                this.wafer_Inspecting = curWafer;
                                canceltokenSource = new CancellationTokenSource();
                                task_SenddingWafer = new Task(new Action(() => SendWaferImg(canceltokenSource.Token)), canceltokenSource.Token);
                                task_SenddingWafer.Start();
                                Thread.Sleep(100);
                            }
                            if (A_UpdateInspectWafer != null)
                            {
                                A_UpdateInspectWafer(wafer_Inspecting.WaferID);
                            }
                            if (A_RegisterWaferBar!=null)
                            {
                                A_RegisterWaferBar(wafer_Inspecting, false);
                            }  
                            task_SenddingWafer.Wait();
                            IsWorking = false;
                        }
                    }
                    catch (Exception ex)
                    {
                        Log.Info("离线料片检测管理线程异常");
                        Log.Exception(ex);
                    }
                 
                }
            });
        }
        public bool JudgeWorking()
        {
            return IsWorking;
        }

        public void StopSendWafer()
        {
            if (canceltokenSource!=null)
            {
                canceltokenSource.Cancel();
            }
        }

        /// <summary>
        /// 发送料片图片
        /// </summary>
        private void SendWaferImg(CancellationToken ct)
        {

            if (wafer_Inspecting == null)
            {
                return;
            }
            foreach (WaferClientColData item in wafer_Inspecting.debugParam.slaveColDatas)
            {
                item.Dispose();
            }
            //wafer有没有发送图片了
            bool StartInsptect = false;
            WaferClientColData masterClientCol = null;
            TcpNetClientMessage masterPC = GetMasterPC();
            if (masterPC != null)
            {
                masterClientCol = new WaferClientColData(true, masterPC.ClientName, masterPC.ClientIP);

                masterClientCol.UseInspect = masterPC.OpenFlag;

                if (masterClientCol.UseInspect)
                {
                    wafer_Inspecting.IsUseMasterWork = true;
                }
                wafer_Inspecting.debugParam.slaveColDatas.Add(masterClientCol);
            }
            else
            {
                Log.Error("服务器中未设置主机，无法进行检测，请指定下主机项！！");
                return;
            }

            List<TcpNetClientMessage> PCs = GetSlavePCs();
            foreach (var item in PCs)
            {
                WaferClientColData waferSlaveColData = new WaferClientColData(item.ClientName, item.ClientIP);
                waferSlaveColData.UseInspect = item.OpenFlag;
                wafer_Inspecting.debugParam.slaveColDatas.Add(waferSlaveColData);
            }
         
            if (PCs.Count == 0)
            {
                sw_valueChange.Restart();
                Log.Error("未找到可以发送的机子,已临时使用主机代为检测，请查看辅机软件是否在在线！！");
            }
      
            wafer_Inspecting.HaveSendingImg = true;
            int curFinishNum = 0;
            int finishNum = 0;
            int NoConnectClientNum = 0;
            int ClientDiffNum = 0;


            //*****************//
            //正常逻辑为正面检测完成,并合档完成，才进行量测计算
            //正面检测
            sw_valueChange.Restart();
            while (wafer_Inspecting.ImageFileInfoList.Count == 0&& !wafer_Inspecting.UnAllowInspect)
            {
                Thread.Sleep(100);
                if (sw_valueChange.ElapsedMilliseconds > 20000)
                {
                    wafer_Inspecting.Status = enWaferState.图像列表中存在图片_超时异常.ToString();
                    wafer_Inspecting.AddWaferRunErrorMes("离线检测:" + enWaferState.图像列表中存在图片_超时异常.ToString());
                    if (A_OutlineInspectError != null)
                    {
                        string mes = "离线检测: " + wafer_Inspecting.WaferID + enWaferState.图像列表中存在图片_超时异常.ToString() + "\r\n";
                        mes += "存图数:" + wafer_Inspecting.ImgWriteNum + "\r\n完成数" + wafer_Inspecting.FinishNum + "\r\n拍照数:" + wafer_Inspecting.SnapPosNum + "\r\n";
                        mes += "已发送数目:" + wafer_Inspecting.debugParam.SendTimes + "\r\n";
                        foreach (var item in wafer_Inspecting.debugParam.slaveColDatas)
                        {
                            mes += "子机:" + item.ClientName + "已发送数目:" + item.ImageFileInfoSendList.Count + "_已返回数目:" + item.ImageFileInfoRecList.Count + "\r\n";
                        }
                        mes += "剩余待检测料片数目:" + (WaferList.Count() - 1).ToString();
                        A_OutlineInspectError(mes, wafer_Inspecting.GetWaferInfo(), true);
                    }
                    return;
                }
            }
            sw_valueChange.Restart();
            Log.Info("开始发送片号:" + wafer_Inspecting.WaferID);
            while (!wafer_Inspecting.IsFinishAll)
            {
                Thread.Sleep(30);
                try
                {
                    //task取消 退出当前检测方向
                    if (ct.IsCancellationRequested)
                    {
                        Log.Debug("退出料片:" + wafer_Inspecting.WaferID + "检测流程!");
                        return;
                    }
                    lock (wafer_Inspecting.lockFinishNum)
                    {
                        curFinishNum = wafer_Inspecting.FinishNum;
                    }

                    if (finishNum != curFinishNum)
                    {
                        sw_valueChange.Restart();
                        finishNum = curFinishNum;
                    }
                    //如果队列里持续5秒没有图片
                    if (wafer_Inspecting.ImageFileInfoList.Count == 0 && sw_valueChange.ElapsedMilliseconds > 20000)
                    {
                        wafer_Inspecting.Status = enWaferState.图像列表中存在图片_超时异常.ToString();
                        if (A_OutlineInspectError != null)
                        {
                            string mes = "离线检测: " + wafer_Inspecting.WaferID + "_" + enWaferState.图像列表中存在图片_超时异常.ToString() + "\r\n";
                            mes += "存图数:" + wafer_Inspecting.ImgWriteNum + "\r\n完成数" + wafer_Inspecting.FinishNum + "\r\n拍照数:" + wafer_Inspecting.SnapPosNum + "\r\n";
                            mes += "已发送数目:" + wafer_Inspecting.debugParam.SendTimes + "\r\n";
                            foreach (var item in wafer_Inspecting.debugParam.slaveColDatas)
                            {
                                mes += "子机:" + item.ClientName + "已发送数目:" + item.ImageFileInfoSendList.Count + "_已返回数目:" + item.ImageFileInfoRecList.Count + "\r\n";
                            }
                            mes += "剩余待检测料片数目:" + (WaferList.Count() - 1).ToString();
                            A_OutlineInspectError(mes, wafer_Inspecting.GetWaferInfo(), true);
                        }
                        break;
                    }
                  
                    if (wafer_Inspecting.ImageFileInfoList.Count > 0)
                    {
                        if (!StartInsptect)
                        {
                            wafer_Inspecting.InspectStartTime = DateTime.Now;
                            StartInsptect = true;
                        }

                        if (ClientDiffNum>1000)
                        {
                            wafer_Inspecting.Status = enWaferState.图像列表中存在图片_超时异常.ToString();
                            if (A_OutlineInspectError != null)
                            {
                                string mes = "离线检测: " + wafer_Inspecting.WaferID + "_" + enWaferState.图像列表中存在图片_超时异常.ToString() + "\r\n";
                                mes += "存图数:" + wafer_Inspecting.ImgWriteNum + "\r\n完成数" + wafer_Inspecting.FinishNum + "\r\n拍照数:" + wafer_Inspecting.SnapPosNum + "\r\n";
                                mes += "已发送数目:" + wafer_Inspecting.debugParam.SendTimes + "\r\n";
                                foreach (var item in wafer_Inspecting.debugParam.slaveColDatas)
                                {
                                    mes += "子机:" + item.ClientName + "已发送数目:" + item.ImageFileInfoSendList.Count + "_已返回数目:" + item.ImageFileInfoRecList.Count + "\r\n";
                                }
                                mes += "剩余待检测料片数目:" + (WaferList.Count() - 1).ToString();
                                A_OutlineInspectError(mes, wafer_Inspecting.GetWaferInfo(), true);
                            }
                            break;
                        }

                        string imageInfo;
                        lock (wafer_Inspecting.lockObj)
                        {
                            imageInfo = wafer_Inspecting.ImageFileInfoList[0];
                        }

                        sw_valueChange.Restart();

                        WaferClientColData data = wafer_Inspecting.debugParam.GetSlaveItem();
                        if (data != null)
                        {
                            if (data.IsMaster)
                            {
                                if (data.diffNum > HW.Instance.systemParam.InspectDiffNum / 2)
                                {
                                    ClientDiffNum++;
                                    continue;
                                }
                                ClientDiffNum = 0;
                                data.AddSendInfo(imageInfo);
                            }
                            else
                            {
                                if (data.diffNum > HW.Instance.systemParam.InspectDiffNum)
                                {
                                    ClientDiffNum++;
                                    continue;
                                }
                                ClientDiffNum = 0;
                                var clientFind = HW.Instance.TcpServer.itcpServer.ClientSocketList.Find(s => s.Ip == data.ClientIP);
                                if (clientFind == null)
                                {
                                    Log.Error("子机:" + data.ClientName + "没有正常连接!!,请检查辅机软件!!");
                                    data.ConnectBreak = true;
                                    continue;
                                }
                                else
                                {
                                    HW.Instance.TcpServer.itcpServer.SendData(clientFind, imageInfo + "$", Encoding.Default);
                                    data.AddSendInfo(imageInfo);
                                    wafer_Inspecting.debugParam.SendTimes++;
                                    if (HW.Instance.debugParam.isShowTcpSendMsg) Log.Info("Send:" + imageInfo);

                                }
                            }
                        }
                        else
                        {
                            Log.Error("用于检测子机数量为空:" + "没有正常连接,!!,请检查辅机连接软件!!");
                            NoConnectClientNum++;
                            if (NoConnectClientNum > 5)
                            {
                                wafer_Inspecting.Status = enWaferState.缺少可进行检测辅机_检测无法进行.ToString();
                                if (A_OutlineInspectError != null)
                                {
                                    string mes = "离线检测: " + wafer_Inspecting.WaferID + "_" + enWaferState.缺少可进行检测辅机_检测无法进行.ToString() + "\r\n";
                                    mes += "存图数:" + wafer_Inspecting.ImgWriteNum + "\r\n完成数" + wafer_Inspecting.FinishNum + "\r\n拍照数:" + wafer_Inspecting.SnapPosNum + "\r\n";
                                    mes += "已发送数目:" + wafer_Inspecting.debugParam.SendTimes + "\r\n";
                                    foreach (var item in wafer_Inspecting.debugParam.slaveColDatas)
                                    {
                                        mes += "子机:" + item.ClientName + "已发送数目:" + item.ImageFileInfoSendList.Count + "_已返回数目:" + item.ImageFileInfoRecList.Count + "\r\n";
                                    }
                                    mes += "剩余待检测料片数目:" + (WaferList.Count() - 1).ToString();
                                    A_OutlineInspectError(mes, wafer_Inspecting.GetWaferInfo(), true);
                                }
                                break;
                            }
                            Thread.Sleep(3000);
                            continue;
                        }
                        //运行到这里，表示数据正常发送，此时把数据从列表中删除
                        lock (wafer_Inspecting.lockObj)
                        {
                            if (!wafer_Inspecting.ImageFileInfoList.Remove(imageInfo))
                            {
                                Log.Error(string.Format("移除发送图片信息失败:" + imageInfo));
                            }
                        }
                        //保留一份总的数据
                        wafer_Inspecting.debugParam.ImageFileInfoSendList.Add(imageInfo);

                        if (wafer_Inspecting.debugParam.GetConnectBreakClient().Count>0)
                        {
                            List<WaferClientColData> waferClientColDatas = wafer_Inspecting.debugParam.GetConnectBreakClient();
                            foreach (var item in waferClientColDatas)
                            {
                                var clientFind = HW.Instance.TcpServer.itcpServer.ClientSocketList.Find(s => s.Ip == item.ClientIP);
                                if (clientFind!=null)
                                {
                                    item.ConnectBreak = false;
                                    Log.Debug("子机:" + item.ClientName + "已连接");
                                }
                            }
                        }


                      

                        Thread.Sleep(5);//不要发送太快
                    }
                }
                catch (Exception ex)
                {
                    Log.Error("图片发送异常,已中止发送");
                    Log.Exception(ex);
                    wafer_Inspecting.Status = enWaferState.图片发送异常_已终止发送.ToString();
                    if (A_OutlineInspectError != null)
                    {
                        A_OutlineInspectError("离线检测:" + enWaferState.图片发送异常_已终止发送.ToString(), wafer_Inspecting.GetWaferInfo(), true);
                    }
                    break;
                }

            }
       
          
        }

        public bool SendInfoToPC(string info, WaferStatue wafer, out string mes)
        {
            mes = "";
            try
            {
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }


        /// <summary>
        /// 获取辅机数目
        /// </summary>
        /// <returns></returns>
        private List<TcpNetClientMessage> GetWorkPCs()
        {
            return HW.Instance.TcpServer.clients.FindAll(s => s.OpenFlag == true && s.ConntectStatus == true);
        }

        /// <summary>
        /// 获取可检测机台
        /// </summary>
        /// <returns></returns>
        private List<TcpNetClientMessage> GetSlavePCs()
        {
            return HW.Instance.TcpServer.clients.FindAll(s => s.IsMaster == false);
        }

        private TcpNetClientMessage GetMasterPC()
        {
            return HW.Instance.TcpServer.clients.Find(S=>S.IsMaster);
        }


        #region 准备料片操作

        private static void WaferList_ListChanged(object sender, ListChangedEventArgs e)
        {

            switch (e.ListChangedType)
            {
                case ListChangedType.Reset:
                    DeleteAllReadyWaferFile();
                    break;
                default:
                    break;
            }
        }
        public WaferStatue FindReadyWafer(string waferID)
        {
            try
            {
                return WaferManage.Instance.WaferList.FirstOrDefault(s => s.WaferID == waferID);
            }
            catch (Exception ex)
            {
                Log.Error("寻找片号对象异常:"+waferID);
                Log.Exception(ex);
                return null;
            }
        }
        public bool AddReadyWafer(WaferStatue wafer)
        {
            try
            {
                WaferList.Add(wafer);
                return true;
            }
            catch (Exception ex)
            {
                Log.Error(wafer.WaferID + "添加进准备检测列表中异常");
                Log.Exception(ex);
                return false;
            }
        }
   
        public bool AddReadyWafer(int index,WaferStatue wafer)
        {
            try
            {
                WaferList.Insert(index, wafer);
                return true;
            }
            catch (Exception ex)
            {
                Log.Error(wafer.WaferID + "添加进准备检测列表中异常");
                Log.Exception(ex);
                return false;
            }
        }
        public bool RemoveReadyWafer(string waferID)
        {
            try
            {
                WaferStatue wafer = WaferList.FirstOrDefault(s => s.WaferID == waferID);
                if (wafer != null)
                {
                    WaferList.Remove(wafer);
                    string saveFile = waferFileColDir + "\\Ready\\" + wafer.WaferID + ".xml";
                    if (File.Exists(saveFile))
                    {
                        File.Delete(saveFile);
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                Log.Error(waferID + "移除料片异常");
                Log.Exception(ex);
                return false;
            }
        }
        public int GetReadyWaferCount()
        {
            try
            {
                return WaferList.Count;
            }
            catch (Exception ex)
            {
                Log.Error("计算准备料片数目异常");
                Log.Exception(ex);
                return 0;
            }
        }
        public BindingList<WaferStatue> GetReadyWaferList()
        {
            try
            {
                return WaferList;
            }
            catch (Exception ex)
            {
                Log.Error("获取准备料片列表异常");
                Log.Exception(ex);
                return null;
            }
        }
        private static void DeleteAllReadyWaferFile()
        {
            DirectoryInfo directoryInfo = new DirectoryInfo(waferFileColDir + "\\Ready\\");
            if (directoryInfo.Exists)
            {
                directoryInfo.Delete(true);
            }
        }
        #endregion

        #region 完成料片操作
        private static void WaferListFinish_ListChanged(object sender, ListChangedEventArgs e)
        {
          
            switch (e.ListChangedType)
            {
                case ListChangedType.Reset:
                    DeleteAllFinishWaferFile();
                    break;
                case ListChangedType.ItemAdded:
                    BindingList<WaferStatue> obj = sender as BindingList<WaferStatue>;
                    AddFinishWafer(obj[e.NewIndex]);
                    break;
                //删除之后才到改事件，拿不到删除的对象，无法进行
                //case ListChangedType.ItemDeleted:
                //    BindingList<WaferStatue> obj1 = sender as BindingList<WaferStatue>;
                //    RemoveFinishWafer(obj1[e.NewIndex].WaferID);
                //    break;
                default:
                    break;
            }
        }
        public WaferStatue FindFinishWafer(string waferID)
        {
            try
            {
                return WaferListFinish.FirstOrDefault(s => s.WaferID == waferID);
            }
            catch (Exception ex)
            {
                Log.Error("完成料片列表中寻找片号对象异常:" + waferID);
                Log.Exception(ex);
                return null;
            }
        }
        public int GetFinishWaferCount()
        {
            try
            {
                return WaferListFinish.Count;
            }
            catch (Exception ex)
            {
                Log.Error("计算准备料片数目异常");
                Log.Exception(ex);
                return 0;
            }
        }
        public BindingList<WaferStatue> GetFinishWaferList()
        {
            try
            {
                return WaferListFinish;
            }
            catch (Exception ex)
            {
                Log.Error("获取完成料片列表异常");
                Log.Exception(ex);
                return null;
            }
        }
        private static void DeleteAllFinishWaferFile()
        {
            DirectoryInfo directoryInfo = new DirectoryInfo(waferFileColDir + "\\Finish\\");
            if (directoryInfo.Exists)
            {
                directoryInfo.Delete(true);
            }
            Task.Run(new Action(() =>
            {
                try
                {
                    if (!Directory.Exists(HW.Instance.systemParam.ImageSavePath))
                    {
                        return;
                    }
                    Directory.Delete(HW.Instance.systemParam.ImageSavePath, true);
                    Log.Info("开始删除所有缓存料片原图:" + HW.Instance.systemParam.ImageSavePath);
                }
                catch (Exception ex)
                {
                    Log.Error("删除所有缓存料片原图异常:" + HW.Instance.systemParam.ImageSavePath);
                    Log.Exception(ex);
                }
            }));
        }
        private static bool AddFinishWafer(WaferStatue wafer)
        {
            try
            {
                string saveFile = waferFileColDir + "\\Finish\\" + wafer.WaferID + ".xml";
                if (XMLSerializer<WaferStatue>.Save(wafer, saveFile))
                {
                    return true;
                }
                else
                {
                    Log.Error(wafer.WaferID + "添加进准备检测列表中失败");
                    return false;
                }

            }
            catch (Exception ex)
            {
                Log.Error(wafer.WaferID + "添加进准备检测列表中异常");
                Log.Exception(ex);
                return false;
            }
        }
        private static bool RemoveFinishWafer(string waferID)
        {
            try
            {
                string saveFile = waferFileColDir + "\\Finish\\" + waferID + ".xml";
                if (File.Exists(saveFile))
                {
                    File.Delete(saveFile);
                }
                Task.Run(new Action(() =>
                {
                    try
                    {
                        if (!Directory.Exists(HW.Instance.systemParam.ImageSavePath + "\\" + waferID))
                        {
                            return;
                        }
                        Directory.Delete(HW.Instance.systemParam.ImageSavePath + "\\" + waferID, true);
                        Log.Info("开始删除缓存料片原图:" + HW.Instance.systemParam.ImageSavePath + "\\" + waferID);
                    }
                    catch (Exception ex)
                    {
                        Log.Error("删除缓存料片原图异常:" + HW.Instance.systemParam.ImageSavePath + "\\" + waferID);
                        Log.Exception(ex);
                    }
                }));


                return true;
            }
            catch (Exception ex)
            {
                Log.Error(waferID + "移除料片异常");
                Log.Exception(ex);
                return false;
            }
        }
    
        #endregion

        public bool SetShotWafer(WaferStatue wafer)
        {
            if (wafer_shoting != null)
            {
                try
                {
                    if (wafer_shoting.IsFinishAll != true && !wafer_shoting.HaveSendingImg)
                    {
                        string saveFile = waferFileColDir + "\\Ready\\" + wafer_shoting.WaferID + ".xml";
                        if (XMLSerializer<WaferStatue>.Save(wafer_shoting, saveFile))
                        {
                            wafer_shoting = wafer;
                            if (A_RegisterWaferBar != null)
                            {
                                A_RegisterWaferBar(wafer_shoting, true);
                            }
                            return true;
                        }
                        else
                        {
                            Log.Error("保存上一料片数据失败" + wafer_shoting.WaferID);
                            return false;
                        }
                    }
                    else
                    {
                        Log.Info(wafer_shoting.WaferID + "已经检测完成,不保存准备数据");
                        wafer_shoting = wafer;
                        if (A_RegisterWaferBar != null)
                        {
                            A_RegisterWaferBar(wafer_shoting, true);
                        }
                        return false;
                    }

                }
                catch (Exception ex)
                {
                    Log.Error("保存上一料片数据异常" + wafer_shoting.WaferID);
                    Log.Exception(ex);
                    return false;
                }
            }
            else 
            {
                wafer_shoting = wafer;
                if (A_RegisterWaferBar!=null)
                {
                    A_RegisterWaferBar(wafer_shoting, true);
                }
                return true;
            }
        }
    }
}
