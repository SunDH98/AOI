/**********************************************

      类 名 称:Command
      命名空间:WindowsFormsApplication2
      创建时间:2021/8/11 18:44:08
      作    者:DingHW
      描    述：
      修改时间:
      修 改 人:
      版 本 号:v1.0.0

**********************************************/

using NetWorkHelper.TCP;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MainFlow
{
    public enum RobotErrorCode
    {
        命令无效 = -100,
        命令字头无效 = -101,
        命令名无效 = -102,
        参数无效 = -103,
        参数越界 = -104,
        写入条件不满足 = -105,
        系统暂不支持功能 = -106,
        运动中不支持操作 = -107,
        此次操作未成功 = -110,
        当前处于示教器模式 = -200,
        控制器未初始化完成 = -201,
        运动中接受到运动指令 = -202,
        系统报错中接收到运动指令 = -203,
        急停中 = -204,
        运动中 = -300,
        手臂上有料禁止再取料 = -500,
        手臂上无料禁止放料 = -501,
        手臂上无料不进行镭刻码 = -502,
        夹持式暂不支持镭刻码功能 = -503,
        轴报错中接收到运动指令 = -1001,
        轴未回原或未使能时收到运动指令 = -1002,
        执行单轴回原失败 = -1100,
        执行单轴定位失败 = -1101,
        整体回原失败 = -1102,
        定位失败 = -1103,
        执行Mapping上升轴未准备好 = -1104,
        Mapping失败感应器异常上升沿与下降沿次数不一致 = -1105,
        获取Mapping结果失败 = -1106,
        Mapping计算失败 = -1107,
        交叉换料失败 = -1108,
        下手臂真空异常 = -1200,
        上手臂真空异常 = -1201,
        下手臂取料异常 = -1202,
        上手臂取料异常 = -1203,
        下手臂放料异常 = -1204,
        上手臂放料异常 = -1205,
        下手臂取放料异常 = -1206,
        上手臂取放料异常 = -1207,
        载台取放料异常 = -1208,
        R1驱动器报错 = -1501,
        R2驱动器报错 = -1502,
        Z驱动器报错 = -1503,
        T驱动器报错 = -1504,

        预准仪4_6寸切换气缸报警 = -1600,
        预准仪升降气缸报警 = -1601,
        预准仪夹持气缸报警 = -1602,
        预准仪载台真空报警 = -1603,
        预准仪寻边过程中没找到平边或者缺口报警 = -1604,
        预准仪寻边偏移角度保存异常 = -1605,
        预准仪当前配方尺寸没有选择是4寸还是6寸 = -1608,
        预准仪选择寻边尺寸和当前配方尺寸不一致 = -1609,
        预准仪寻边器在运行过程禁止取放料 = -1610,

    }
    public enum PlatFormState
    {
        无片,
        有片,
        判断异常
    }
    public enum RobotRunJudgeState
    {
        判断过程异常,

        载台检测未到位,
        未寻找到料片,
        料框对象未找到,
        料层对象未找到,
        料层有料,
        料层无料,
        检测无异常,


        //下面顺序不要改动
        上手臂检测有料,
        下手臂检测有料,
        寻边器检测有料,
        载台检测有料,
    }
    public enum ManualRobotMode
    {
        取片,
        放片,
        取片_寻边_载台,
        取片_寻边_OCR,
        取片_寻边_OCR6寸,
        取片_寻边_OCR_载台,

    }

    public enum ManualRobotErrorCode
    {
        流程未进行 = 0,
        手动流程异常,
        手臂取料异常,
        手臂放料异常,
        手臂OCR位置异常,
        等待OCR识别超时,
        扫码枪扫描失败或配方获取失败,
        流程存在变量异常,
        寻边失败,
        感应不到料盒,
        手动流程完成,
    }
    public class Command
    {
        ITcpClient tcpClient;
        ITcpServer tcpServer;

        string clientIP = "";

        /// <summary>
        /// 机器手异常触发停止
        /// </summary>
        public Action<string, WaferInfo, int> TrigStop;
        /// <summary>
        /// 机器手异常触发暂停
        /// </summary>
        public Action<string, WaferInfo, bool, int> TrigPause;
        /// <summary>
        /// 机器手LOAD指令出发开始
        /// </summary>
        public Func<bool, bool> Trigstrart;
        /// <summary>
        /// 判断载台是否有料
        /// </summary>
        public Func<bool> F_isPlatHaveWafer;
        /// <summary>
        /// 判断载台是否就位
        /// </summary>
        public Func<bool, bool> F_isPlatInPosition;
        /// <summary>
        /// 判断寻边器是否有料
        /// </summary>
        public Func<int> F_isAlignHaveWafer;
        /// <summary>
        /// 寻边器执行寻边
        /// </summary>
        public Func<bool> F_AlignWork;
        /// <summary>
        /// 扫码枪扫码
        /// </summary>
        public Func<WaferInfo, bool, bool> F_ScanerWork;
        /// <summary>
        /// OCR执行识别
        /// </summary>
        public Action<bool, WaferInfo> A_OCRWork;
        /// <summary>
        /// 执行检测
        /// </summary>
        public Action<bool, WaferInfo, int> A_InspectWork;
        /// <summary>
        /// 判断检测流程扫描是否结束
        /// </summary>
        public Func<bool> F_InspectFinish;
        /// <summary>
        /// 判断OCR执行是否完成
        /// </summary>
        public Func<bool> F_OCRFinish;

        public Action<WaferInfo, int, int> A_GetWafer;

        /// <summary>
        /// 判断料盒对应的料层是否有料
        /// </summary>
        public Func<int, int, RobotRunJudgeState> F_CassetWaferExit;
        /// <summary>
        /// 获取配方中的机械手配方
        /// </summary>
        public Func<string, string[]> F_GetRecipeDataRobot;
        /// <summary>
        /// 判断料盒是否就位感应器判断
        /// </summary>
        public Func<int, bool> F_CassetIOExit;
        public Stopwatch sw = new Stopwatch();
        System.Windows.Forms.Timer t1 = new System.Windows.Forms.Timer();
        StationParam mStationParam = new StationParam();
        string ErrorCode;
        public Command(ITcpClient tcpClient)
        {
            this.tcpClient = tcpClient;

            t1.Interval = 1000;
            t1.Tick += T1_Tick;
            t1.Start();
        }
        public Command(ITcpServer tcpServer, string IP, StationParam param)
        {
            this.tcpServer = tcpServer;
            clientIP = IP;
            t1.Interval = 1000;
            t1.Tick += T1_Tick;
            t1.Start();
            mStationParam = param;
        }
        private void T1_Tick(object sender, EventArgs e)
        {
            long timeAll = sw.ElapsedMilliseconds;

            if (timeAll > RobotGlobal.Instance.overTime)
            {
                if (!RobotGlobal.Instance.isCallOverError)
                {
                    if (TrigPause != null)
                    {
                        if (RobotGlobal.Instance.Wafer != null)
                        {
                            RobotGlobal.Instance.Wafer.ErrorMes.Add("机械手通讯超时");
                        }
                        TrigStop("通讯超时", RobotGlobal.Instance.Wafer, 20004);
                        RobotGlobal.Instance.overTime = 60000;
                        RobotGlobal.Instance.isCallOverError = true;
                        RobotGlobal.Instance.isOk = false;
                        RobotGlobal.Instance.Wafer = null;
                        RobotGlobal.Instance.isFinist = true;
                        sw.Restart();
                        sw.Stop();
                    }
                }

            }
        }
        public void SetErrorCode(string errorCode, string errormsg = "")
        {
            ErrorCode = errorCode;
        }
        public void GetErrorCode(out string errorCode, out string errorMsg)
        {
            errorCode = ErrorCode;
            errorMsg = "";
        }


        /// <summary>
        /// 异步调用
        /// </summary>
        /// <param name="cmd"></param>
        /// <returns></returns>
        public Task<List<string>> SendCmdAsynch(string cmd, bool wait = true, bool outline = false)
        {
            Task<List<string>> rst = Task.Run(() =>
             {
                 return SendCmdSynch(cmd, wait, outline);
             });
            while (!rst.IsCompleted)
            {
                Thread.Sleep(50);
            }
            return rst;
        }

        /// <summary>
        /// 同步阻塞发送指令
        /// </summary>
        /// <param name="cmd"></param>
        /// <returns></returns>
        public List<string> SendCmdSynch(string cmd, bool wait = true, bool outLineSend = false)
        {
            if (RobotGlobal.Instance.isFinist == false && wait)
            {
                MessageBox.Show("请等待上一条指令执行完成");
                return new List<string>();
            }

            SendMes(cmd, 30000, outLineSend);

            //刷新等待命令完成
            while (RobotGlobal.Instance.isFinist != true)
            {
                Thread.Sleep(100);
                if (sw.ElapsedMilliseconds > 30000)
                {
                    RobotGlobal.Instance.isFinist = true;
                    RobotGlobal.Instance.isOk = false;
                    Log.Error("异步发送机器手通讯信息异常");
                }
            }
            RobotGlobal.Instance.isOutlineSend = false;

            return RobotGlobal.Instance.RstList;
        }
        public async Task<int> IsReadyRobotToRun()
        {
            try
            {
                List<string> mes;
                mes = await SendCmdAsynch("#NIDI 10", true);//上手臂有无料输入口为10,澳洋为9
                if (IsFinish() && IsOK())
                {
                    //有料放回料框
                    if (mes[0] == "1")//有料
                    {
                        return (int)RobotRunJudgeState.上手臂检测有料;
                    }
                }
                mes = await SendCmdAsynch("#NIDI 9", true);//下手臂有无料输入口为9，澳洋为8
                if (IsFinish() && IsOK())
                {
                    //有料放回料框
                    if (mes[0] == "1")//有料
                    {
                        return (int)RobotRunJudgeState.下手臂检测有料;
                    }
                }
                if (F_isAlignHaveWafer != null)
                {
                    if (F_isAlignHaveWafer() != 0)
                    {
                        return (int)RobotRunJudgeState.寻边器检测有料;
                    }
                }
                if (F_isPlatHaveWafer != null)
                {
                    if (F_isPlatHaveWafer())
                    {
                        return (int)RobotRunJudgeState.载台检测有料;
                    }
                }
                if (F_isPlatInPosition != null)
                {
                    if (!F_isPlatInPosition(true))
                    {
                        return (int)RobotRunJudgeState.载台检测未到位;
                    }
                }
                return (int)RobotRunJudgeState.检测无异常;
            }
            catch (Exception)
            {
                return (int)RobotRunJudgeState.判断过程异常;
            }

        }
        public async Task<int> IsWaferOn()
        {
            try
            {
                List<string> mes;
                mes = await SendCmdAsynch("#NIDI 10", true);//上手臂有无料输入口为10，澳洋为9
                if (IsFinish() && IsOK())
                {
                    //有料放回料框
                    if (mes[0] == "1")//有料
                    {
                        return (int)RobotRunJudgeState.上手臂检测有料;
                    }
                }
                mes = await SendCmdAsynch("#NIDI 9", true);//下手臂有无料输入口为9，澳洋为8
                if (IsFinish() && IsOK())
                {
                    //有料放回料框
                    if (mes[0] == "1")//有料
                    {
                        return (int)RobotRunJudgeState.下手臂检测有料;
                    }
                }

                if (F_isAlignHaveWafer != null)
                {
                    if (F_isAlignHaveWafer() == 1)
                    {
                        return (int)RobotRunJudgeState.寻边器检测有料;
                    }
                }


                if (F_isPlatHaveWafer != null)
                {
                    if (F_isPlatHaveWafer())
                    {
                        return (int)RobotRunJudgeState.载台检测有料;
                    }
                }

                return (int)RobotRunJudgeState.未寻找到料片;
            }
            catch (Exception)
            {
                return (int)RobotRunJudgeState.判断过程异常;
            }

        }

        public bool IsCassetExit(int stationNo, int waferSize)
        {
            if (stationNo <= 7)
            {
                if (F_CassetIOExit(stationNo))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            {
                return true;
            }
        }


        /// <summary>
        /// 取片流程
        /// </summary>
        /// <param name="cassetNo">料盒No</param>
        /// <param name="waferLayNo">料层</param>
        /// <param name="manualMode"></param>
        public async void TakeWaferProcess(int cassetNo, int waferLayNo, int manualMode, int waferSize)
        {
            Task<int> task = IsReadyRobotToRun();
            while (!task.IsCompleted)
            {
                Thread.Sleep(100);
            }
            if (!task.IsFaulted)
            {
                if (task.Result == (int)RobotRunJudgeState.检测无异常)
                {
                    List<string> rst = await SendCmdAsynch(string.Format("#MAP {0}", cassetNo));
                    if (IsFinish() && IsOK())
                    {
                        rst = await SendCmdAsynch(string.Format("#MCD {0}", cassetNo), true, true);
                        if (IsFinish() && IsOK())
                        {
                            if (rst != null)
                            {
                                char[] charRst = rst[0].ToCharArray();
                                if (charRst[waferLayNo - 1] != '1')
                                {
                                    MessageBox.Show(cassetNo + "盒" + waferLayNo + "层扫描为空");
                                    return;
                                }
                            }
                            else
                            {
                                MessageBox.Show("获取扫描结果为空");
                                return;
                            }
                        }
                        else
                        {
                            MessageBox.Show("获取扫描结果异常");
                            return;
                        }
                    }
                    else
                    {
                        MessageBox.Show("扫描异常");
                        return;
                    }

                    #region
                    int statue = 0;
                    switch ((ManualRobotMode)manualMode)
                    {
                        case ManualRobotMode.取片:
                            statue = await AsyncGetWafer(cassetNo, waferLayNo, (int)RobotType.上手臂, waferSize);
                            break;
                        case ManualRobotMode.取片_寻边_载台:
                            statue = await AsyncRobotRun取片_寻边_载台(cassetNo, waferLayNo, (int)RobotType.上手臂, waferSize);
                            break;
                        case ManualRobotMode.取片_寻边_OCR:
                            statue = await AsyncRobotRun取片_寻边_OCR(cassetNo, waferLayNo, (int)RobotType.上手臂, waferSize);
                            break;
                    }
                    MessageBox.Show(((ManualRobotErrorCode)statue).ToString());
                    #endregion
                }
                else
                {
                    RobotRunJudgeState robotRunJudgeState = (RobotRunJudgeState)task.Result;
                    MessageBox.Show(robotRunJudgeState.ToString() + "动作停止");
                    return;
                }
            }
            else
            {
                MessageBox.Show(task.Exception.ToString());
                return;
            }

        }
        /// <summary>
        /// 单片检测取料流程
        /// </summary>
        /// <param name="cassetNo">料盒No</param>
        /// <param name="waferLayNo">料层</param>
        /// <param name="manualMode"></param>
        public async Task<bool> InspectReadyProcess(int cassetNo, int waferLayNo, int manualMode, WaferInfo waferInfo)
        {
            Task<int> task = IsReadyRobotToRun();
            while (!task.IsCompleted)
            {
                Thread.Sleep(100);
            }
            if (!task.IsFaulted)
            {
                if (task.Result == (int)RobotRunJudgeState.检测无异常)
                {
                    List<string> rst = await SendCmdAsynch(string.Format("#MAP {0}", cassetNo));
                    if (IsFinish() && IsOK())
                    {
                        rst = await SendCmdAsynch(string.Format("#MCD {0}", cassetNo), true, true);
                        if (IsFinish() && IsOK())
                        {
                            if (rst != null)
                            {
                                char[] charRst = rst[0].ToCharArray();
                                if (charRst[waferLayNo - 1] != '1')
                                {
                                    MessageBox.Show(cassetNo + "盒" + waferLayNo + "层扫描为空");
                                    return false;
                                }
                            }
                            else
                            {
                                MessageBox.Show("获取扫描结果为空");
                                return false;
                            }
                        }
                        else
                        {
                            MessageBox.Show("获取扫描结果异常");
                            return false;
                        }
                    }
                    else
                    {
                        MessageBox.Show("扫描异常");
                        return false;
                    }
                    int statue = 0;
                    switch ((ManualRobotMode)manualMode)
                    {
                        case ManualRobotMode.取片_寻边_OCR_载台:
                            statue = await AsyncRobotRun取片_寻边_OCR_载台(cassetNo, waferLayNo, (int)RobotType.上手臂, waferInfo);
                            break;
                        default:
                            break;
                    }
                    if (statue == (int)ManualRobotErrorCode.手动流程完成)
                    {
                        //MessageBox.Show(((ManualRobotErrorCode)statue).ToString());
                        return true;
                    }
                    else
                    {
                        MessageBox.Show(((ManualRobotErrorCode)statue).ToString());
                        return false;
                    }


                }
                else
                {
                    RobotRunJudgeState robotRunJudgeState = (RobotRunJudgeState)task.Result;
                    MessageBox.Show(robotRunJudgeState.ToString() + "动作停止");
                    return false;
                }
            }
            else
            {
                MessageBox.Show(task.Exception.ToString());
                return false;
            }

        }

        /// <summary>
        /// 单片检测取料流程
        /// </summary>
        /// <param name="cassetNo">料盒No</param>
        /// <param name="waferLayNo">料层</param>
        /// <param name="manualMode"></param>
        public void InspectProcess(bool offline, WaferInfo waferInfo, int inspectMode)
        {
            if (A_InspectWork != null)
            {
                A_InspectWork(offline, waferInfo, inspectMode);
            }
        }

        /// <summary>
        /// 寻边流程
        /// </summary>
        public void FindLineProcess()
        {
            if (F_AlignWork != null)
            {
                if (F_AlignWork())
                {
                    MessageBox.Show("寻边完成", "手动操作");
                }
                else
                {
                    MessageBox.Show("寻边失败", "手动操作");
                }
            }

        }
        /// <summary>
        /// 放片流程
        /// </summary>
        /// <param name="cassetNo">料盒No</param>
        /// <param name="waferLayNo">料层</param>
        /// <param name="mamualMode"></param>
        public async void PutWaferProcess(int cassetNo, int waferLayNo, int mamualMode, int waferSize)
        {
            int statue = await IsWaferOn();

            if (statue >= (int)RobotRunJudgeState.上手臂检测有料)
            {
                List<string> rst;
                rst = await SendCmdAsynch(string.Format("#MAP {0}", cassetNo));
                if (IsFinish() && IsOK())
                {
                    rst = await SendCmdAsynch(string.Format("#MCD {0}", cassetNo), true, true);
                    if (IsFinish() && IsOK())
                    {
                        if (rst != null)
                        {
                            char[] chRst = rst[0].ToCharArray();
                            if (chRst[waferLayNo - 1] != '0')
                            {
                                MessageBox.Show(cassetNo + "盒" + waferLayNo + "层扫描为有料,不能放片");
                                return;
                            }
                        }
                        else
                        {
                            MessageBox.Show("获取扫描结果为空");
                            return;
                        }
                    }
                    else
                    {
                        MessageBox.Show("获取扫描结果异常");
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("扫描异常");
                    return;
                }
                #region
                switch ((RobotRunJudgeState)statue)
                {
                    case RobotRunJudgeState.上手臂检测有料:
                        statue = await AsyncPutWafer(cassetNo, waferLayNo, (int)RobotType.上手臂, waferSize);
                        break;
                    case RobotRunJudgeState.下手臂检测有料:
                        statue = await AsyncPutWafer(cassetNo, waferLayNo, (int)RobotType.下手臂, waferSize);
                        break;
                    case RobotRunJudgeState.寻边器检测有料:
                        rst = await SendCmdAsynch(string.Format("#GET {0},{1},{2}", 8, 1, (int)RobotType.上手臂));
                        if (IsFinish() && IsOK())
                        {
                            statue = await AsyncPutWafer(cassetNo, waferLayNo, (int)RobotType.上手臂, waferSize);
                        }
                        else
                        {
                            MessageBox.Show("寻边器取料异常");
                        }

                        break;
                    case RobotRunJudgeState.载台检测有料:
                        if (F_isPlatInPosition != null)
                        {
                            if (F_isPlatInPosition(true))
                            {
                                rst = await SendCmdAsynch(string.Format("#GET {0},{1},{2}", 9, 1, (int)RobotType.上手臂));
                                if (IsFinish() && IsOK())
                                {
                                    statue = await AsyncPutWafer(cassetNo, waferLayNo, (int)RobotType.上手臂, waferSize);
                                }
                                else
                                {
                                    MessageBox.Show("取平台料异常,动作停止");
                                }
                            }
                            else
                            {
                                MessageBox.Show("平台未就位,动作停止");

                            }
                        }

                        break;
                    default:
                        break;
                }
                #endregion
            }
            else
            {
                MessageBox.Show(((RobotRunJudgeState)statue).ToString());
            }
        }
        public void MappingProcess(int cassetNo, ref string MappingRst)
        {
            Task<int> task = IsReadyRobotToRun();
            while (!task.IsCompleted)
            {
                Thread.Sleep(100);
            }
            if (!task.IsFaulted)
            {
                if (task.Result == (int)RobotRunJudgeState.检测无异常)
                {
                    //判断料盒是否存在
                    if (F_CassetIOExit != null)
                    {
                        bool bExit = F_CassetIOExit(cassetNo);
                        if (bExit != true)
                        {
                            MessageBox.Show(cassetNo + "盒" + "不存在");
                            return;
                        }
                    }
                    List<string> rst;
                    Task<List<string>> taskRst = SendCmdAsynch(string.Format("#MAP {0}", cassetNo));
                    while (!taskRst.IsCompleted)
                    {
                        Thread.Sleep(100);
                    }
                    if (!taskRst.IsFaulted)
                    {
                        taskRst = SendCmdAsynch(string.Format("#MCD {0}", cassetNo), true, true);
                        if (IsFinish() && IsOK())
                        {
                            if (taskRst.Result != null && ((List<string>)taskRst.Result).Count > 0)
                            {
                                string strRst = ((List<string>)taskRst.Result)[0];
                                MappingRst = strRst;
                                //char[] chRst = ((List<string>)taskRst.Result)[0].ToArray();
                                //foreach(char item in chRst)
                                //{
                                //    if(item  == '1')
                                //    {
                                //        MappingRst += item.ToString();
                                //    }                                    
                                //}
                            }
                            else
                            {
                                MessageBox.Show("获取扫描结果为空");
                                return;
                            }
                        }
                        else
                        {
                            MessageBox.Show("获取扫描结果异常");
                            return;
                        }
                    }
                    else
                    {
                        MessageBox.Show("扫描异常");
                        return;
                    }
                }
                else
                {
                    MessageBox.Show(((RobotRunJudgeState)task.Result).ToString());
                }
            }
            else
            {
                MessageBox.Show(task.Exception.ToString());
            }
        }
        public void GetCurRobotRecipes(ref string RobotRecipeName)
        {
            RobotRecipeName = "-1";
            Task<int> task = IsReadyRobotToRun();
            while (!task.IsCompleted)
            {
                Thread.Sleep(100);
            }
            if (!task.IsFaulted)
            {
                List<string> rst = SendCmdSynch(string.Format("#RTIP"));

                if (rst.Count > 0)
                {
                    RobotRecipeName = rst[0];
                }
            }
        }

        #region 异步手动流程
        public async Task<bool> ChangeRobotRecipes(string RobotRecipeName, int type = 1)
        {
            if (type == 1)
            {
                Task<int> task = IsReadyRobotToRun();
                while (!task.IsCompleted)
                {
                    Thread.Sleep(100);
                }
                if (!task.IsFaulted)
                {
                    if (task.Result == (int)RobotRunJudgeState.检测无异常)
                    {
                        List<string> rst = await SendCmdAsynch(string.Format("#WTIP {0}", RobotRecipeName));
                        if (rst != null && rst.Count > 0)
                        {
                            string result = RobotGlobal.Instance.revCmd;

                            if (result.Contains("WTIP"))
                            {
                                //MessageBox.Show("切换配方成功");
                                return true;
                            }
                            else
                            {
                                MessageBox.Show("切换配方失败");
                                return false;
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("流程中有料片,不允许切配方");
                        return false;
                    }
                }
                else
                {
                    return false;
                }
                return true;
            }
            else
            {
                Task<int> task = IsReadyRobotToRun();
                while (!task.IsCompleted)
                {
                    Thread.Sleep(100);
                }
                if (!task.IsFaulted)
                {
                    //if (task.Result == (int)RobotRunJudgeState.检测无异常)
                    //{
                    List<string> rst = await SendCmdAsynch(string.Format("#WTIP {0}", RobotRecipeName));
                    if (rst != null && rst.Count > 0)
                    {
                        string result = RobotGlobal.Instance.revCmd;

                        if (result.Contains("WTIP"))
                        {
                            //MessageBox.Show("切换配方成功");
                            return true;
                        }
                        else
                        {
                            MessageBox.Show("切换配方失败");
                            return false;
                        }
                    }
                    //}
                    //else
                    //{
                    //    MessageBox.Show("流程中有料片,不允许切配方");
                    //    return false;
                    //}
                }
                else
                {
                    return false;
                }
                return true;
            }

        }
        public async Task<int> AsyncRobotRun取片_寻边_载台(int cassetNo, int waferIndex, int RobotType, int waferSize)
        {
            int statue;
            try
            {
                statue = await AsyncGetWafer(cassetNo, waferIndex, RobotType, waferSize);//取片
                if (statue == (int)ManualRobotErrorCode.手动流程完成)
                {
                    if (mStationParam.FindLineMode)
                    {
                        statue = await AsyncPutWafer(8, 1, RobotType, waferSize);//放寻边器
                        if (statue == (int)ManualRobotErrorCode.手动流程完成)
                        {
                            if (F_AlignWork != null)
                            {
                                if (F_AlignWork())
                                {
                                    statue = await AsyncGetWafer(8, 1, RobotType, waferSize);//取寻边器片
                                    if (statue == (int)ManualRobotErrorCode.手动流程完成)
                                    {

                                    }
                                    else
                                    {
                                        return statue;
                                    }
                                }
                                else
                                {
                                    return (int)ManualRobotErrorCode.寻边失败;
                                }

                            }
                            else
                            {
                                return (int)ManualRobotErrorCode.流程存在变量异常;
                            }
                        }
                        else
                        {
                            return statue;
                        }
                    }

                    statue = await AsyncPutWafer(9, 1, RobotType, waferSize);//放载台
                    if (statue == (int)ManualRobotErrorCode.手动流程完成)
                    {

                    }
                    else
                    {
                        return statue;
                    }

                }
                else
                {
                    return statue;
                }

                return (int)ManualRobotErrorCode.手动流程完成;
            }
            catch (Exception)
            {
                return (int)ManualRobotErrorCode.手动流程异常;
            }
        }
        public async Task<int> AsyncRobotRun取片_寻边_OCR(int cassetNo, int waferIndex, int RobotType, int waferSize)
        {
            int statue;
            try
            {
                statue = await AsyncGetWafer(cassetNo, waferIndex, RobotType, waferSize);//取片
                if (statue == (int)ManualRobotErrorCode.手动流程完成)
                {
                    statue = await AsyncPutWafer(8, 1, RobotType, waferSize);//放寻边器
                    if (statue == (int)ManualRobotErrorCode.手动流程完成)
                    {
                        if (mStationParam.FindLineMode)
                        {
                            if (F_AlignWork != null)
                            {
                                if (F_AlignWork())
                                {
                                    statue = await AsyncGetWafer(8, 1, RobotType, waferSize);//取寻边器片
                                    if (statue == (int)ManualRobotErrorCode.手动流程完成)
                                    {
                                        statue = await AsyncGoOCRPoint(RobotType, 1);//放载台
                                        if (statue == (int)ManualRobotErrorCode.手动流程完成)
                                        {

                                        }
                                        else
                                        {
                                            return statue;
                                        }
                                    }
                                    else
                                    {
                                        return statue;
                                    }
                                }
                                else
                                {
                                    return (int)ManualRobotErrorCode.寻边失败;
                                }

                            }
                            else
                            {
                                return (int)ManualRobotErrorCode.流程存在变量异常;
                            }
                        }

                    }
                    else
                    {
                        return statue;
                    }
                }
                else
                {
                    return statue;
                }

                return (int)ManualRobotErrorCode.手动流程完成;
            }
            catch (Exception)
            {
                return (int)ManualRobotErrorCode.手动流程异常;
            }
        }
        public async Task<int> AsyncRobotRun取片_寻边_OCR_载台(int cassetNo, int waferIndex, int RobotType, WaferInfo waferInfo)
        {
            int statue;
            try
            {
                statue = await AsyncGetWafer(cassetNo, waferIndex, RobotType, waferInfo.WaferSize);//取片
                if (statue == (int)ManualRobotErrorCode.手动流程完成)
                {
                    if (mStationParam.FindLineMode)
                    {
                        statue = await AsyncPutWafer(8, 1, RobotType, waferInfo.WaferSize);//放寻边器
                        if (statue == (int)ManualRobotErrorCode.手动流程完成)
                        {
                            if (F_AlignWork != null)
                            {
                                if (F_AlignWork())
                                {
                                    statue = await AsyncGetWafer(8, 1, RobotType, waferInfo.WaferSize);//取寻边器片
                                    if (statue != (int)ManualRobotErrorCode.手动流程完成)
                                    {
                                        return statue;
                                    }
                                }
                                else
                                {
                                    return (int)ManualRobotErrorCode.寻边失败;
                                }
                            }
                            else
                            {
                                return (int)ManualRobotErrorCode.流程存在变量异常;
                            }
                        }
                        else
                        {
                            return statue;
                        }

                    }
                    if (mStationParam.OCRMode)
                    {
                        if (A_OCRWork != null)
                        {
                            A_OCRWork(false, waferInfo);
                            if (F_OCRFinish != null)
                            {
                                int num = 0;
                                while (!F_OCRFinish())
                                {
                                    Thread.Sleep(500);
                                    num++;
                                    if (num == 10)
                                    {
                                        return (int)ManualRobotErrorCode.等待OCR识别超时;
                                    }
                                }
                            }

                        }
                        else
                        {
                            return (int)ManualRobotErrorCode.流程存在变量异常;
                        }
                    }
                    if (mStationParam.ScanCode)
                    {
                        if (mStationParam.ScanCodeInPlat)
                        {
                            statue = await AsyncPutWafer(8, 1, RobotType, waferInfo.WaferSize);//放载台
                            if (statue == (int)ManualRobotErrorCode.手动流程完成)
                            {
                                if (F_ScanerWork != null)
                                {
                                    if (!F_ScanerWork(waferInfo, true))
                                    {
                                        return (int)ManualRobotErrorCode.扫码枪扫描失败或配方获取失败;
                                    }
                                    else
                                    {
                                        statue = await AsyncGetWafer(8, 1, RobotType, waferInfo.WaferSize);//放载台
                                        if (statue != (int)ManualRobotErrorCode.手动流程完成)
                                        {
                                            return statue;
                                        }
                                    }
                                }
                            }
                            else
                            {
                                return statue;
                            }

                        }
                        else
                        {
                            statue = await AsyncGoOCRPoint(RobotType, 1);//去OCR点位
                            if (statue == (int)ManualRobotErrorCode.手动流程完成)
                            {
                                if (F_ScanerWork != null)
                                {
                                    if (!F_ScanerWork(waferInfo, true))
                                    {
                                        return (int)ManualRobotErrorCode.扫码枪扫描失败或配方获取失败;
                                    }
                                }
                            }
                            else
                            {
                                return statue;
                            }
                        }


                    }

                    statue = await AsyncPutWafer(9, 1, RobotType, waferInfo.WaferSize);//放载台
                    if (statue == (int)ManualRobotErrorCode.手动流程完成)
                    {

                    }
                    else
                    {
                        return statue;
                    }
                }
                else
                {
                    return statue;
                }

                return (int)ManualRobotErrorCode.手动流程完成;
            }
            catch (Exception)
            {
                return (int)ManualRobotErrorCode.手动流程异常;
            }
        }


        /// <summary>
        /// 异步执行取料
        /// </summary>
        /// <param name="cassetNo"></param>
        /// <param name="waferIndex"></param>
        /// <param name="RobotType"></param>
        /// <returns></returns>
        public async Task<int> AsyncGetWafer(int cassetNo, int waferIndex, int RobotType, int waferSize)
        {
            try
            {
                if (cassetNo <= 7)
                {
                    if (!F_CassetIOExit(cassetNo))
                    {
                        return (int)ManualRobotErrorCode.感应不到料盒;
                    }
                }
                List<string> rst = await SendCmdAsynch(string.Format("#GET {0},{1},{2}", cassetNo, waferIndex, RobotType));
                if (IsFinish() && IsOK())
                {
                    return (int)ManualRobotErrorCode.手动流程完成;
                }
                else
                {
                    return (int)ManualRobotErrorCode.手臂取料异常;
                }
            }
            catch (Exception)
            {
                return (int)ManualRobotErrorCode.手动流程异常;
            }
        }
        /// <summary>
        /// 异步执行放料
        /// </summary>
        /// <param name="cassetNo"></param>
        /// <param name="waferIndex"></param>
        /// <param name="RobotType"></param>
        /// <returns></returns>
        public async Task<int> AsyncPutWafer(int cassetNo, int waferIndex, int RobotType, int waferSize)
        {
            try
            {
                if (cassetNo <= 7)
                {
                    if (!F_CassetIOExit(cassetNo))
                    {
                        return (int)ManualRobotErrorCode.感应不到料盒;
                    }
                }

                List<string> rst = await SendCmdAsynch(string.Format("#PUT {0},{1},{2}", cassetNo, waferIndex, RobotType));
                if (IsFinish() && IsOK())
                {
                    return (int)ManualRobotErrorCode.手动流程完成;
                }
                else
                {
                    return (int)ManualRobotErrorCode.手臂放料异常;
                }
            }
            catch (Exception)
            {
                return (int)ManualRobotErrorCode.手动流程异常;
            }
        }
        /// <summary>
        /// 异步执行放料
        /// </summary>
        /// <param name="cassetNo"></param>
        /// <param name="waferIndex"></param>
        /// <param name="RobotType"></param>
        /// <returns></returns>
        public async Task<int> AsyncGoOCRPoint(int robotType, int pointType)
        {
            try
            {
                List<string> rst = await SendCmdAsynch(string.Format("#ROTATE {0},{1}", robotType, pointType));
                if (IsFinish() && IsOK())
                {
                    return (int)ManualRobotErrorCode.手动流程完成;
                }
                else
                {
                    return (int)ManualRobotErrorCode.手臂OCR位置异常;
                }
            }
            catch (Exception)
            {
                return (int)ManualRobotErrorCode.手动流程异常;
            }
        }


        #endregion

        #region 非异步操作
        public void SendMes(string msg, int overTime = 15000, bool outLine = false)
        {
            List<NetWorkHelper.IModels.IClient> clients = tcpServer.ClientSocketList;
            NetWorkHelper.IModels.IClient client = clients.Find(s => s.Ip.Equals(clientIP));
            if (client != null)
            {
                sw.Restart();
                RobotGlobal.Instance.isCallOverError = false;
                RobotGlobal.Instance.overTime = overTime;
                RobotGlobal.Instance.isFinist = false;
                RobotGlobal.Instance.isOutlineSend = false;
                RobotGlobal.Instance.revCmd = "";
                if (outLine)
                {
                    RobotGlobal.Instance.isOutlineSend = true;
                }
                else
                {
                    RobotGlobal.Instance.isOutlineSend = false;
                }
                string sendCmd = msg.Substring(1).Split(' ')[0];

                RobotGlobal.Instance.sendCmd = sendCmd;

                tcpServer.SendData(client, msg, Encoding.Default);
            }
            else
            {
                MessageBox.Show("通讯还未连接!");
                return;
            }
        }
        /// <summary>
        /// 分析接受到的错误码
        /// </summary>
        /// <param name="errorCode"></param>
        /// <param name="mes"></param>
        /// <returns></returns>
        public bool ErrorCodeAnalyze(string errorCode, out string mes)
        {
            try
            {
                mes = "未知代码:";
                if (Enum.IsDefined(typeof(RobotErrorCode), Convert.ToInt32(errorCode)))
                {
                    RobotErrorCode robotErrorCode = (RobotErrorCode)Enum.Parse(typeof(RobotErrorCode), errorCode);
                    mes = robotErrorCode.ToString() + "_" + errorCode;
                    return true;
                }
                else
                {
                    mes += errorCode;
                    return false;
                }
            }
            catch (Exception ex)
            {
                mes = "机器手编码转换异常" + errorCode + ex.Message;
                return false;
            }

        }
        /// <summary>
        /// 判断通讯是否接收完成
        /// </summary>
        /// <returns></returns>
        public bool IsFinish()
        {
            return RobotGlobal.Instance.isFinist;
        }
        /// <summary>
        /// 判断指令是否执行完成
        /// </summary>
        /// <returns></returns>
        public bool IsOK()
        {
            return RobotGlobal.Instance.isOk;
        }
        public void InitOK()
        {
            RobotGlobal.Instance.isOk = true;
        }

        /// <summary>
        /// 通知拿料片
        /// </summary>
        /// <param name="stationNo">料框</param>
        /// <param name="slot">料层</param>
        /// <param name="armNo">手臂号？</param>
        public bool GET(int stationNo, int slot, int armNo, int waferSize, WaferInfo wafer)
        {
            RobotGlobal.Instance.Wafer = wafer;
            if (stationNo <= 7)
            {
                if (F_CassetIOExit(stationNo))
                {
                    SendMes(string.Format("#GET {0},{1},{2}", stationNo, slot, armNo));
                    A_GetWafer(wafer, stationNo, slot);
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else if (stationNo == 8)
            {
                if (F_isAlignHaveWafer != null)
                {
                    if (F_isAlignHaveWafer() == (int)PlatFormState.有片)
                    {
                        SendMes(string.Format("#GET {0},{1},{2}", stationNo, slot, armNo));
                        return true;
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
            else if (stationNo == 9)
            {
                if (F_isPlatInPosition != null)
                {
                    if (F_isPlatInPosition(false))
                    {
                        SendMes(string.Format("#GET {0},{1},{2}", stationNo, slot, armNo));
                        return true;
                        //if (F_isPlatHaveWafer!=null)
                        //{
                        //    if (F_isPlatHaveWafer())
                        //    {
                        //        SendMes(string.Format("#GET {0},{1},{2}", stationNo, slot, armNo));
                        //        return true;
                        //    }
                        //    else
                        //    {
                        //        return false;
                        //    }
                        //}
                        //else
                        //{
                        //    return false;
                        //}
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
            else
            {
                SendMes(string.Format("#GET {0},{1},{2}", stationNo, slot, armNo));
                return true;
            }
        }
        public bool PUT(int stationNo, int slot, int armNo, int waferSize, WaferInfo wafer)
        {
            RobotGlobal.Instance.Wafer = wafer;
            if (stationNo <= 7)
            {
                if (F_CassetIOExit(stationNo))
                {
                    SendMes(string.Format("#PUT {0},{1},{2}", stationNo, slot, armNo));
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else if (stationNo == 8)
            {
                if (F_isAlignHaveWafer != null)
                {
                    if (F_isAlignHaveWafer() == (int)PlatFormState.无片)
                    {
                        SendMes(string.Format("#PUT {0},{1},{2}", stationNo, slot, armNo));
                        return true;
                    }
                    else
                    {
                        Log.Error("工位8进行放料时发现有料");
                        return false;
                    }
                }
                else
                {
                    return false;
                }

            }
            else if (stationNo == 9)
            {
                if (F_isPlatInPosition != null)
                {
                    if (F_isPlatInPosition(false))
                    {
                        SendMes(string.Format("#PUT {0},{1},{2}", stationNo, slot, armNo));
                        return true;
                        //if (F_isPlatHaveWafer != null)
                        //{
                        //    if (!F_isPlatHaveWafer())
                        //    {
                        //        SendMes(string.Format("#PUT {0},{1},{2}", stationNo, slot, armNo));
                        //        return true;
                        //    }
                        //    else
                        //    {
                        //        Log.Error("工位9进行放料时发现有料");
                        //        return false;
                        //    }
                        //}
                        //else
                        //{
                        //    return false;
                        //}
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
            else
            {
                SendMes(string.Format("#PUT {0},{1},{2}", stationNo, slot, armNo));
                return true;
            }
        }
        public void GRDY(int stationNo, int slot, int armNo, WaferInfo wafer)
        {
            RobotGlobal.Instance.Wafer = wafer;
            SendMes(string.Format("#GRDY {0},{1},{2}", stationNo, slot, armNo));
        }
        public void PRDY(int stationNo, int slot, int armNo, WaferInfo wafer)
        {
            RobotGlobal.Instance.Wafer = wafer;
            SendMes(string.Format("#PRDY {0},{1},{2}", stationNo, slot, armNo));
        }
        /// <summary>
        /// 走镭刻码点位
        /// </summary>
        /// <param name="robotType">手臂 1-下手臂，2-上手臂</param>
        /// <param name="pointType">晶片尺寸 1-4寸，2-6寸</param>
        public void ROTATE(int robotType, int pointType, WaferInfo wafer)
        {
            RobotGlobal.Instance.Wafer = wafer;
            SendMes(string.Format("#ROTATE {0},{1}", robotType, pointType));
        }




        public void ORG()
        {
            SendMes("#ORG", 60000);
        }
        /// <summary>
        /// 寻边器回原
        /// </summary>
        /// <param name="waferSize">晶粒尺寸</param>
        public void YORG(int waferSize)
        {
            SendMes(string.Format("#YORG {0}", waferSize), 60000);
        }
        /// <summary>
        /// 寻边
        /// </summary>
        /// <param name="waferSize">晶粒尺寸</param>
        public void YALG(int waferSize)
        {
            SendMes(string.Format("#YALG {0}", waferSize));
        }
        /// <summary>
        /// 寻边有无料
        /// </summary>
        /// <param name="waferSize">晶粒尺寸</param>
        public void YSENSOR(int waferSize)
        {
            SendMes(string.Format("#YALG {0}", waferSize));
        }
        /// <summary>
        /// 清除报警
        /// </summary>
        public void CLR()
        {
            SendMes("#CLR");
        }
        /// <summary>
        /// 轴立刻停止
        /// </summary>
        public void AES()
        {
            SendMes("#AES");
        }
        /// <summary>
        /// 同时取放料
        /// </summary>
        /// <param name="stationNo"></param>
        /// <param name="slot"></param>
        /// <param name="armNo"></param>
        public void GETPUT(int stationNo, int slot, int armNo)
        {
            SendMes(string.Format("#GETPUT {0},{1},{2}", stationNo, slot, armNo));
        }
        /// <summary>
        /// 交换料
        /// </summary>
        /// <param name="stationNo"></param>
        public void CRO(int stationNo)
        {
            SendMes(string.Format("#CRO {0}", stationNo));
        }
        public void JOG(int axisNo, int dir)
        {
            SendMes(string.Format("#JOG {0},{1}", axisNo, dir));
        }
        public void ENABLE(int axisNo)
        {
            SendMes(string.Format("#ENABLE {0}", axisNo));
        }
        public void DISABLE(int axisNo)
        {
            SendMes(string.Format("#DISABLE {0}", axisNo));
        }
        public void WTIP(string recipe)
        {
            SendMes(string.Format("#WTIP {0}", recipe));
        }
        /// <summary>
        /// 获取机械手配方
        /// </summary>
        public void RTIP()
        {
            SendMes(string.Format("#RTIP"));
        }
        /// <summary>
        /// 进行扫描
        /// </summary>
        /// <param name="stationNo"></param>
        public void MAP(int stationNo)
        {
            SendMes(string.Format("#MAP {0}", stationNo), 80000);
        }
        /// <summary>
        /// 获取扫描结果
        /// </summary>
        /// <param name="stationNo"></param>
        public void MCD(int stationNo)
        {
            SendMes(string.Format("#MCD {0}", stationNo));
        }
        /// <summary>
        /// 轴减速停止
        /// </summary>
        public void ASS()
        {
            SendMes("#ASS");
        }
        #endregion
    }
}
