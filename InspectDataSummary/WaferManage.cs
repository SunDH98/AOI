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
using NetWorkHelper;

namespace InspectDataSummary
{
    public class WaferManage
    {
        static string filePath = Environment.CurrentDirectory + "\\WafersInfo.xml";

        //如果有配置配方，则更新为配方路径保存
        static string fileOriChipPath = Environment.CurrentDirectory + "\\Ori-Map\\Ori-Map.csv";

        private static WaferManage instance = null;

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
          
            
        }
        [DisplayName("TCP服务器")]
        /// <summary>
        /// TCP服务器
        /// </summary>
        public TcpServer TcpServer { set; get; } = new TcpServer();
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
                return false;            
            }
            instance = temp;         
            return true;
        }

        [XmlIgnore]
        public static Action<string> A_UpdateInspectWafer;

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
        public BindingList<WaferStatue> WaferList = new BindingList<WaferStatue>();
        /// <summary>
        /// 检测完成的晶粒列表
        /// </summary>
        public List<WaferStatue> WaferListFinish = new List<WaferStatue>();

        /// <summary>
        /// 正在取图的wafer
        /// </summary>
        public WaferStatue wafer_shoting;
        /// <summary>
        /// 正在检测的wafer
        /// </summary>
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

                while (true)
                {
                    do
                    {

                        if (IsStart == false)
                        {
                            Thread.Sleep(1000);
                            continue;
                        }
                        if (WaferList.Count == 0)
                        {
                            Thread.Sleep(100);
                            continue;
                        }
                        Thread.Sleep(100);
                        curWafer = WaferList.ToList().Find(s => s.IsFinishAll == false);//第一片没有完成的,bi
                    } while (curWafer == null || WaferList.Count == 0);

                    //if (curWafer != null && curWafer.WaferID != lastWaferName)
                    //{
                    //    Save();//先保存当前
                    //    lastWaferName = curWafer.WaferID;

                    //    this.wafer_Inspecting = curWafer;
                    //    if (th_SenddingWafer != null)
                    //    {
                    //        th_SenddingWafer.Abort();
                    //        Thread.Sleep(500);
                    //    }
                    //    th_SenddingWafer = new Thread(SendWaferImg);
                    //    th_SenddingWafer.Start();
                    //}
                    if (curWafer != null)
                    {
                        if (task_SenddingWafer != null)
                        {
                            if (task_SenddingWafer.IsCompleted && !task_SenddingWafer.IsFaulted)
                            {
                                Save();//先保存当前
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
                            Thread.Sleep(500);
                        }
                        if (A_UpdateInspectWafer!=null)
                        {
                            A_UpdateInspectWafer(wafer_Inspecting.WaferID);
                        }
                        task_SenddingWafer.Wait();
                    }
                }
            });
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
            //wafer有没有发送图片了
            bool StartInsptect = false;
            //获取所有辅机
            List<TcpNetClientMessage> PCs = GetSlavePCs();
            HW.LogNet.WriteInfo("开始发送片号:" + wafer_Inspecting.WaferID);
            wafer_Inspecting.IsSendingImg = true;
            sw_valueChange.Restart();

            //*****************//
            //正常逻辑为正面检测完成,并合档完成，才进行量测计算
            //正面检测
            while (!wafer_Inspecting.IsFinishAll)
            {
                Thread.Sleep(30);
                try
                {
                    //task取消
                    if (ct.IsCancellationRequested)
                    {
                        wafer_Inspecting.IsSendingImg = false;
                        return;
                    }

                    PCs = GetSlavePCs();
                    if (PCs.Count == 0)
                    {
                        sw_valueChange.Restart();
                        HW.LogNet.WriteInfo("未找到可以发送的子机");
                        wafer_Inspecting.IsSendingImg = false;
                        Thread.Sleep(1000);
                        break;      //没有辅机则跳出处理循环
                                    // continue;//没有辅机可以处理则循环等待
                    }

                    //如果队列里持续5秒没有图片
                    if (wafer_Inspecting.ImageFileInfoList.Count == 0 && sw_valueChange.ElapsedMilliseconds > 20000)
                    {
                        wafer_Inspecting.Status = enWaferState.图像列表中存在图片_超时异常.ToString();
                        wafer_Inspecting.IsSendingImg = false;
                        wafer_Inspecting.IsFinishAll = true;//强制认为完成
                    }
                    ////停止发送
                    //if (wafer_Inspecting.IsAllowSendImg == false)
                    //{
                    //    HW.LogNet.WriteInfo("片号:" + wafer_Inspecting.WaferID + "停止发送");
                    //    return;
                    //}
                    if (wafer_Inspecting.ImageFileInfoList.Count > 0)
                    {
                        if (!StartInsptect)
                        {
                            wafer_Inspecting.InspectStartTime = DateTime.Now;
                            StartInsptect = true;
                        }

                        string imageInfo;
                        lock (wafer_Inspecting.lockObj)
                        {
                            imageInfo = wafer_Inspecting.ImageFileInfoList[0];
                        }

                        sw_valueChange.Restart();

                        //重新分配
                        wafer_Inspecting.debugParam.SendTimes++;
                        int PcID = wafer_Inspecting.debugParam.SendTimes % PCs.Count;

                        TcpNetClientMessage client = PCs[PcID];

                        var clients = HW.Instance.TcpServer.itcpServer.ClientSocketList;

                        var clientFind = clients.Find(s => s.Ip == client.ClientIP);

                        if (clientFind == null)
                        {
                            HW.LogNet.WriteError(string.Format("{0}号子机没有正常连接", PcID));
                            continue;
                        }
                        try
                        {
                            //统计到子机的数据中
                            WaferClientColData waferSlaveColData = wafer_Inspecting.debugParam.slaveColDatas.Find(s => s.ClientName == client.ClientName);
                            if (waferSlaveColData != null)
                            {
                                waferSlaveColData.ImageFileInfoSendList.Add(imageInfo);
                            }
                            else
                            {
                                waferSlaveColData = new WaferClientColData(client.ClientName, client.ClientIP);
                                waferSlaveColData.ImageFileInfoSendList.Add(imageInfo);
                                wafer_Inspecting.debugParam.slaveColDatas.Add(waferSlaveColData);
                            }
                            HW.Instance.TcpServer.itcpServer.SendData(clientFind, imageInfo + "$", Encoding.Default);

                            if (HW.Instance.debugParam.isShowTcpSendMsg) HW.LogNet.WriteInfo("Send:" + imageInfo);
                        }
                        catch (Exception ex)
                        {
                            HW.LogNet.WriteError(string.Format("{0}号子机发送{1}失败", PcID, imageInfo));
                            HW.LogNet.WriteException(ex);
                            continue;
                        }
                        //运行到这里，表示数据正常发送，此时把数据从列表中删除
                        lock (wafer_Inspecting.lockObj)
                        {
                            wafer_Inspecting.ImageFileInfoList.Remove(imageInfo);
                        }
                        //保留一份总的数据
                        wafer_Inspecting.debugParam.ImageFileInfoSendList.Add(imageInfo);


                        Thread.Sleep(30);//不要发送太快
                    }
                }
                catch (Exception ex)
                {
                    wafer_Inspecting.Status = enWaferState.图片发送异常_已终止发送.ToString();
                    wafer_Inspecting.IsSendingImg = false;
                    break;
                }

            }
            //wafer_Finish = wafer_Inspecting;
            wafer_Inspecting.IsSendingImg = false;
        }

        /// <summary>
        /// 获取辅机数目
        /// </summary>
        /// <returns></returns>
        private List<TcpNetClientMessage> GetSlavePCs()
        {
            return HW.Instance.TcpServer.clients.FindAll(s => s.OpenFlag == true && s.IsMaster == false && s.ConntectStatus == true);
        }
    }
}
