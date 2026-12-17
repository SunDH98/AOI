/**********************************************

      类 名 称:Station
      命名空间:MainFlow
      创建时间:2021/9/17 15:21:20
      作    者:DingHW
      描    述：
      修改时间:
      修 改 人:
      版 本 号:v1.0.0

**********************************************/

using EquipSecsNet;
using LogNetD;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.AxHost;

namespace MainFlow
{
    public enum WaferErrorStation
    {
        None,
        AlignStation,
        ScanCodeStation,
        InspectPlatStation,
    }
    public class Station
    {
        public StationParam Param = new StationParam();
        public Command cmd;//机械手通讯指令
        /// <summary>
        /// 总检测料框
        /// </summary>
        public List<CassetteInfo> caseetees = new List<CassetteInfo>();

        /// <summary>
        /// 料框数目
        /// </summary>
        public int CassettesNum { get; set; }

        /// <summary>
        /// 料片数
        /// </summary>
        public int WaferNum { get; set; }
        /// <summary>
        /// EAP状态改变
        /// </summary>
        public string EAPState { get; set; } = "eCOMM_DISABLED";
        /// <summary>
        /// 待检测料框
        /// </summary>
        public PublicFuctionMeth.ThreadSafeBindingList<CassetteInfo> InspectCassettes;

        /// <summary>
        /// 当前检测的料框
        /// </summary>
        public CassetteInfo InspectCassette;

        /// <summary>
        /// 当前窗体展示的料框
        /// </summary>
        public CassetteInfo ShowCassette;


        #region 委托事件
        /// <summary>
        /// 用于通知检测料框已经改变
        /// </summary>
        public Action<string> A_InspectCassetChange;
        /// <summary>
        /// 用于通知移除已经检测完的料框,-99为清空所有
        /// </summary>
        public Action<int> A_InspectCassetteRemove;
        /// <summary>
        /// 料盒IO
        /// </summary>
        public Func<List<int>, List<bool>> F_IOState;

        /// <summary>
        /// 设置IO状态，料盒工位上锁
        /// </summary>
        public Func<int, bool, bool> Set_IOState;
        /// <summary>
        /// 用于获取当前配方的wafer尺寸
        /// </summary>
        public Func<string, double> F_GetRecipeSize;
        /// <summary>
        /// 用于获取MES的连接状态
        /// </summary>
        public Func<bool> F_GetMesState;

        /// <summary>
        /// 用于获取TCP连接状态
        /// </summary>
        public Func<List<List<bool>>> F_GetAllTcpState;
        /// <summary>
        /// 用于设置是否从Mes获取档案信息
        /// </summary>
        public Action<bool> A_SetDataFromMes;

        public Action<CassetteInfo> A_InspectedCasset;

        public Func<CassetteInfo, bool, bool> A_AddCassetToProcess;

        public Action<CassetteInfo> A_StartCasset;
        #endregion


        Task t_CassetStateListen;
        CancellationTokenSource token;

        public Station(int caseeteNum, int waferNum, StationParam param)
        {

            this.CassettesNum = caseeteNum;
            for (int i = 0; i < caseeteNum; i++)
            {
                caseetees.Add(new CassetteInfo((i + 1) + "号料框", waferNum)
                {
                    CasseteeNo = i + 1
                });
            }

            if (param != null)
            {
                this.Param = param;
            }
            for (int i = 0; i < caseetees.Count; i++)
            {
                if (param.cassetStateMes.Count > i)
                {
                    caseetees[i].mCassetStateMes = param.cassetStateMes[i];
                }
                else
                {
                    param.cassetStateMes.Add(new CassetStateMes(caseetees[i].CasseteeNo));
                    caseetees[i].mCassetStateMes = param.cassetStateMes[i];
                }
            }

            token = new CancellationTokenSource();
            t_CassetStateListen = new Task(new Action(() =>
            {
                CassetStateListen(token.Token);
            }), token.Token);
            t_CassetStateListen.Start();
        }

        public string TestMapping(int cassetteNo)
        {
            string strMappingRst = string.Empty;
            string CurRobotRecipes = "-1";
            List<string> rst = cmd.SendCmdSynch(string.Format("#RTIP"));

            if (rst.Count > 0)
            {
                CurRobotRecipes = rst[0];
            }
            //cmd.GetCurRobotRecipes(ref CurRobotRecipes);

            if (CurRobotRecipes == "-1")
            {
                Log.Error("获取机器手配方失败");
                //return false;
            }
            else
            {
                if (this.caseetees[cassetteNo - 1].CassetIOstate == "4寸料盒")
                {
                    if (CurRobotRecipes != "1")
                    {
                        Task<bool> taskState = cmd.ChangeRobotRecipes("1");
                        if (taskState.Result == true)
                        {
                            //MessageBox.Show("切换机械手配方成功");
                            Log.Info("切换机械手配方成功");
                        }

                    }
                }
                else if (this.caseetees[cassetteNo - 1].CassetIOstate == "6寸料盒")
                {
                    if (CurRobotRecipes != "2")
                    {
                        Task<bool> taskState = cmd.ChangeRobotRecipes("2");
                        if (taskState.Result == true)
                        {
                            //MessageBox.Show("切换机械手配方成功");
                            Log.Info("切换机械手配方成功");
                        }
                    }
                }
            }


            cmd.MappingProcess(cassetteNo, ref strMappingRst);
            if (strMappingRst != string.Empty)
            {
                return strMappingRst;
            }

            return null;
        }

        public async Task<bool> RunOtherStepLOAD(bool RobotIsEmpty, int PORT, string RecipeName, int SIZE)
        {
            try
            {
                if (InspectCassettes.FirstOrDefault(s => s.CasseteeNo.Equals(PORT)) != null)
                {
                    Log.Error("LOAD指令失败：料框" + PORT + "正在检测队列中，不可重复加入！");
                    return false;
                }
                CassetteInfo cassetteInfo = caseetees.FirstOrDefault(s => s.CasseteeNo == PORT);
                if (RobotIsEmpty)
                {
                    List<string> rst = new List<string>();
                    string RobotRecipe = "";
                    //  bool IsChangeRobotRecipe = false;
                    string[] Params;

                    if (cmd.IsFinish() && cmd.IsOK())
                    {
                        rst = await cmd.SendCmdAsynch(string.Format("#RTIP"));//获取当前机器手的配方
                                                                              // rst.Add("2");//sunDH测试使用
                    }
                    if (rst.Count > 0)
                    {
                        RobotRecipe = rst[0];
                    }

                    Params = cmd.F_GetRecipeDataRobot(RecipeName);
                    if (Params[0] != RobotRecipe)
                    {
                        Task<bool> taskState = cmd.ChangeRobotRecipes(Params[0]);
                        if (taskState.Result == true)
                        {
                            Log.Info("LOAD指令切换机械手配方成功:" + Params[0]);
                        }
                        else
                        {
                            Log.Error("LOAD指令切换机械手配方失败:" + Params[0]);
                            return false;
                        }
                    }
                    if (cmd.IsFinish() && cmd.IsOK())
                    {
                        if (rst != null)
                        {
                            foreach (WaferInfo item in cassetteInfo.Wafers)
                            {
                                item.WaferSize = SIZE;
                            }
                            cassetteInfo.IsScan = true;
                            cassetteInfo.CassetSize = SIZE;
                        }
                        else
                        {
                            Log.Error("获取扫描结果为空");
                            return false;
                        }
                    }
                    else
                    {
                        Log.Error("获取扫描结果异常");
                        return false;
                    }
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                Log.Error("LOAD指令异常！" + ex.ToString());
                return false;
            }
        }
        public async Task<bool> RunOtherStepLOAD(bool RobotIsEmpty, int PORT, string RecipeName, int SIZE, bool isenable)//控制Mapping
        {
            try
            {
                if (InspectCassettes.FirstOrDefault(s => s.CasseteeNo.Equals(PORT)) != null)
                {
                    //RunOtherStep(true);//测试使用
                    Log.Error("LOAD指令失败：料框" + PORT + "正在检测队列中，不可重复加入！");
                    return false;
                }
                CassetteInfo cassetteInfo = caseetees.FirstOrDefault(s => s.CasseteeNo == PORT);
                if (RobotIsEmpty)
                {
                    cmd.TrigPause("LOAD指令生效", cassetteInfo.Wafers[0], false, -1);//触发暂停

                    List<string> rst = new List<string>();
                    // WaitCasset commandParam = waitCassets.Dequeue();
                    //if (commandParam.IsJudge && !RobotIsEmpty)
                    //{
                    //    waitCassets.Enqueue(commandParam);
                    //    return;
                    //}
                    string RobotRecipe = "";
                    bool IsChangeRobotRecipe = false;
                    string[] Params;
                    // if (Param.IsChangeRobotRecipe)//流程允许切换手臂配方
                    {
                        if (cmd.IsFinish() && cmd.IsOK())
                        {
                            rst = await cmd.SendCmdAsynch(string.Format("#RTIP"));//获取当前机器手的配方
                                                                                  // rst.Add("2");//sunDH测试使用
                        }
                        if (rst.Count > 0)
                        {
                            RobotRecipe = rst[0];
                        }

                        Params = cmd.F_GetRecipeDataRobot(RecipeName);
                        if (Params[0] != RobotRecipe)
                        {
                            Task<bool> taskState = cmd.ChangeRobotRecipes(Params[0]);
                            if (taskState.Result == true)
                            {
                                IsChangeRobotRecipe = true;
                                Log.Info("LOAD指令切换机械手配方成功:" + Params[0]);
                            }
                            else
                            {
                                IsChangeRobotRecipe = false;
                                Log.Error("LOAD指令切换机械手配方失败:" + Params[0]);
                                return false;
                            }
                        }
                    }
                    rst = await cmd.SendCmdAsynch(string.Format("#MAP {0}", PORT));
                    if (cmd.IsFinish() && cmd.IsOK())
                    {
                        rst = await cmd.SendCmdAsynch(string.Format("#MCD {0}", PORT), true, true);
                        //rst[0] = "1111111111111111111111111";//sunDH测试使用
                        if (cmd.IsFinish() && cmd.IsOK())
                        {
                            if (rst != null)
                            {
                                char[] chRst = rst[0].ToCharArray();
                                //JngSecs.SetValue(10004, rst[0]);
                                //JngSecs.SetValue(10005, PORT.ToString());
                                if (cassetteInfo != null)
                                {
                                    for (int i = 0; i < chRst.Length; i++)
                                    {
                                        if (chRst[i] == '1')
                                        {
                                            cassetteInfo.Wafers.ToList().Find(s => s.LayerNo == i + 1).IsCheck = true;
                                            cassetteInfo.Wafers.ToList().Find(s => s.LayerNo == i + 1).statue = WaferStatueEnum.UnProcess;
                                        }
                                        else if (chRst[i] == 'C')
                                        {
                                            cassetteInfo.Wafers.ToList().Find(s => s.LayerNo == i + 1).IsCheck = false;
                                            cassetteInfo.Wafers.ToList().Find(s => s.LayerNo == i + 1).statue = WaferStatueEnum.ScanNG;
                                        }
                                        else if (chRst[i] == 'D')
                                        {
                                            cassetteInfo.Wafers.ToList().Find(s => s.LayerNo == i + 1).IsCheck = false;
                                            cassetteInfo.Wafers.ToList().Find(s => s.LayerNo == i + 1).statue = WaferStatueEnum.ScanNG;
                                        }
                                        else
                                        {
                                            cassetteInfo.Wafers.ToList().Find(s => s.LayerNo == i + 1).IsCheck = false;
                                            cassetteInfo.Wafers.ToList().Find(s => s.LayerNo == i + 1).statue = WaferStatueEnum.ScanNG;
                                        }
                                    }
                                }
                                bool result = new[] { 'C', 'D', 'E' }.Any(c => chRst.Contains(c));
                                if (result)
                                {
                                    Log.Error(cassetteInfo.Wafers[0].DeviceNameID.ToString() + "LOAD指令扫描结果存在异常片！");
                                }
                                foreach (WaferInfo item in cassetteInfo.Wafers)
                                {
                                    item.WaferSize = SIZE;
                                }
                                cassetteInfo.IsScan = true;
                                cassetteInfo.CassetSize = SIZE;
                                //  JngSecs.SendEvent(13001);//扫描料框完成
                            }
                            else
                            {
                                Log.Error("获取扫描结果为空");
                                return false;
                            }
                        }
                        else
                        {
                            Log.Error("获取扫描结果异常");
                            return false;
                        }
                    }
                    else
                    {
                        Log.Error("扫描异常");
                        return false;
                    }
                    //必须切回原来的机械手配方
                    if (IsChangeRobotRecipe)
                    {
                        if (cmd.IsFinish() && cmd.IsOK())
                        {
                            Task<bool> taskState = cmd.ChangeRobotRecipes(RobotRecipe);
                            if (taskState.Result == true)
                            {
                                Log.Info("返回切换机械手配方成功:" + RobotRecipe);
                                IsChangeRobotRecipe = false;
                            }
                            else
                            {
                                Log.Error("返回切换机械手配方失败:" + RobotRecipe);
                                return false;
                            }
                        }
                    }
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                Log.Error("LOAD指令异常！" + ex.ToString());
                return false;
            }
        }
        public async void RunOtherStepLOAD(bool RobotIsEmpty)//old
        {
            try
            {
                if (InspectCassettes.Count() != 0)
                {
                    Log.Error("正在检测队列中，无法执行LOAD指令！");
                    RobotIsEmpty = false;
                }
                if (RobotIsEmpty)
                {
                    List<string> rst = new List<string>();
                    WaitCasset commandParam = waitCassets.Dequeue();
                    //if (commandParam.IsJudge && !RobotIsEmpty)
                    //{
                    //    waitCassets.Enqueue(commandParam);
                    //    return;
                    //}
                    string RobotRecipe = "";
                    string[] Params;
                    if (Param.IsChangeRobotRecipe)//流程允许切换手臂配方
                    {
                        rst = await cmd.SendCmdAsynch(string.Format("#RTIP"));//获取当前机器手的配方
                        if (rst.Count > 0)
                        {
                            RobotRecipe = rst[0];
                        }

                        Params = cmd.F_GetRecipeDataRobot(commandParam.RecipeName);
                        if (Params[0] != RobotRecipe)
                        {
                            if (RobotIsEmpty)
                            {
                                Task<bool> taskState = cmd.ChangeRobotRecipes(Params[0]);
                                if (taskState.Result == true)
                                {
                                    Log.Info("切换机械手配方成功:" + Params[0]);
                                }
                                else
                                {
                                    Log.Error("切换机械手配方失败:" + Params[0]);
                                    return;
                                }
                            }
                            else
                            {
                                commandParam.IsJudge = true;
                                //waitCassets.Enqueue(commandParam);
                                Log.Debug("机器手配方不同等待当前料盒完成后再继续:" + Params[0]);
                                return;
                            }
                        }
                    }
                    rst = await cmd.SendCmdAsynch(string.Format("#MAP {0}", commandParam.Port));
                    if (cmd.IsFinish() && cmd.IsOK())
                    {
                        rst = await cmd.SendCmdAsynch(string.Format("#MCD {0}", commandParam.Port), true, true);
                        if (cmd.IsFinish() && cmd.IsOK())
                        {
                            if (rst != null)
                            {
                                char[] chRst = rst[0].ToCharArray();
                                CassetteInfo cassetteInfo = caseetees.FirstOrDefault(s => s.CasseteeNo.ToString() == commandParam.Port);
                                //JngSecs.SetValue(10004, rst[0]);
                                //JngSecs.SetValue(10005, cassetteInfo.CasseteeNo.ToString());
                                if (cassetteInfo != null)
                                {
                                    for (int i = 0; i < chRst.Length; i++)
                                    {
                                        if (chRst[i] == '1')
                                        {
                                            cassetteInfo.Wafers.ToList().Find(s => s.LayerNo == i + 1).IsCheck = true;
                                            cassetteInfo.Wafers.ToList().Find(s => s.LayerNo == i + 1).statue = WaferStatueEnum.UnProcess;
                                        }
                                        else if (chRst[i] == 'C')
                                        {
                                            cassetteInfo.Wafers.ToList().Find(s => s.LayerNo == i + 1).IsCheck = false;
                                            cassetteInfo.Wafers.ToList().Find(s => s.LayerNo == i + 1).statue = WaferStatueEnum.ScanNG;
                                        }
                                        else if (chRst[i] == 'D')
                                        {
                                            cassetteInfo.Wafers.ToList().Find(s => s.LayerNo == i + 1).IsCheck = false;
                                            cassetteInfo.Wafers.ToList().Find(s => s.LayerNo == i + 1).statue = WaferStatueEnum.ScanNG;
                                        }
                                        else
                                        {
                                            cassetteInfo.Wafers.ToList().Find(s => s.LayerNo == i + 1).IsCheck = false;
                                            cassetteInfo.Wafers.ToList().Find(s => s.LayerNo == i + 1).statue = WaferStatueEnum.ScanNG;
                                        }
                                    }
                                }
                                bool result = new[] { 'C', 'D', 'E' }.Any(c => chRst.Contains(c));
                                if (result)
                                {
                                    //JngSecs.Setwarning(20001, true);//true发生异常，false恢复正常
                                    cmd.TrigPause("存在异常片", cassetteInfo.Wafers[0], true, 20001);//触发暂停
                                }
                                foreach (WaferInfo item in cassetteInfo.Wafers)
                                {
                                    item.WaferSize = Convert.ToInt32(commandParam.WaferSize);
                                }
                                cassetteInfo.IsScan = true;
                                cassetteInfo.CassetSize = Convert.ToInt32(commandParam.WaferSize);
                                //JngSecs.SendEvent(13001);//扫描料框完成
                            }
                            else
                            {
                                Log.Error("获取扫描结果为空");
                            }
                        }
                        else
                        {
                            Log.Error("获取扫描结果异常");
                        }
                    }
                    else
                    {
                        Log.Error("扫描异常");
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error("LOAD指令异常！");
            }
        }
        Queue<WaitCasset> waitCassets = new Queue<WaitCasset>();
        /// <summary>
        /// 
        /// </summary>
        /// <param name="carrierid">批次</param>
        /// <param name="port">工位号</param>
        /// <param name="recipeName">配方名称</param>
        /// <param name="Issecsauto">是否自动</param>
        /// <param name="size">尺寸</param>
        /// <returns></returns>
        public bool MappingCassetAdd(string carrierid, string port, string recipeName, bool Issecsauto, ref string size)
        {
            string[] Params = cmd.F_GetRecipeDataRobot(recipeName);
            size = Params[1];
            int sizeint = Convert.ToInt32(size);
            if (InspectCassettes.FirstOrDefault(s => s.CasseteeNo.Equals(Convert.ToInt32(port))) != null)
            {
                Log.Error("LOAD指令失败：料框" + port + "正在检测队列中，不可重复加入");
                return false;
            }
            waitCassets.Clear();
            //if (cmd.F_CassetIOExit(Convert.ToInt32(port), Convert.ToInt32(size)))//待检测料框的IO存在
            {
                waitCassets.Enqueue(new WaitCasset(carrierid, port, size, recipeName) { IsJudge = Issecsauto });
                return true;
            }
            // else
            // {
            //  Log.Error("LOAD指令失败：料框感应不存在" + port + "号料框||" + size + "寸");
            // return false;
            //  }

        }
        public bool MappingCassetAdd(string carrierid, string port, string waferSize, string recipeName)//old
        {
            if (cmd.F_CassetIOExit(Convert.ToInt32(port)))
            {
                waitCassets.Enqueue(new WaitCasset(carrierid, port, waferSize, recipeName));

                return true;
            }
            else
            {
                Log.Error("料框感应不存在" + port + "号料框||" + waferSize + "寸");
                return false;
            }

        }

        public void CassetStateListen(CancellationToken token)
        {
            List<int> IOs = new List<int>();
            List<bool> result = new List<bool>();
            int booNum = 0;
            int exitIndex = -1;
            bool sensorType = false;
            bool sendSECSstate1 = true;//是否发送过eap
            bool sendSECSstate2 = true;
            while (!token.IsCancellationRequested)
            {
                try
                {
                    foreach (CassetteInfo item in caseetees)
                    {
                        if (item.mCassetStateMes.StateIOs.Count > 0)
                        {
                            if (Param.EnableCassetIO)
                            {
                                IOs.Clear();
                                foreach (CassetStateMes.StateIO itemio in item.mCassetStateMes.StateIOs)
                                {
                                    IOs.Add(itemio.IO);
                                }

                                if (F_IOState != null)
                                {
                                    result = F_IOState(IOs);
                                    if (result.Count != IOs.Count)
                                    {
                                        item.CassetIOstate = "没有IO结果";
                                        item.CassetOn = false;
                                        item.mStateIO = null;
                                    }
                                    switch (Param.mSensorWorkType)
                                    {
                                        case StationParam.SensorWorkType.常暗:
                                            {
                                                sensorType = false;
                                                booNum = result.Where(b => !b).Count();
                                            }
                                            break;
                                        case StationParam.SensorWorkType.常亮:
                                            {
                                                sensorType = true;
                                                booNum = result.Where(b => b).Count();
                                            }
                                            break;
                                        default:
                                            break;
                                    }

                                    if (booNum == 1)
                                    {
                                        exitIndex = result.IndexOf(sensorType);
                                        if (Param.OuterCheck)
                                        {
                                            result = F_IOState(new List<int>() { item.mCassetStateMes.StateIOs[exitIndex].OuterIO });
                                            if (result.Where(b => b).Count() == 0)
                                            {
                                                item.CassetIOstate = "料盒料片存在凸起";
                                                item.CassetOn = false;
                                                item.mStateIO = null;
                                                continue;
                                            }
                                        }
                                        item.CassetIOstate = item.mCassetStateMes.StateIOs[exitIndex].IOType;
                                        item.mStateIO = item.mCassetStateMes.StateIOs[exitIndex];
                                        item.CassetOn = true;
                                    }
                                    else if (booNum == 0)
                                    {
                                        item.CassetIOstate = "未检测到料盒";
                                        item.CassetOn = false;
                                        item.mStateIO = null;
                                    }
                                    else
                                    {
                                        item.CassetIOstate = "多IO点生效";
                                        item.CassetOn = false;
                                        item.mStateIO = null;
                                    }
                                    switch (item.CasseteeNo)
                                    {
                                        case 1:
                                            {
                                               
                                                if (sendSECSstate1 != item.CassetOn)
                                                {
                                                    sendSECSstate1 = item.CassetOn;//需要测试
                                                    //JngSecs.m_pSecs.VariableSet(13011, item.CassetIOstate);
                                                    //JngSecs.m_pSecs.EventPos(13011);
                                                    Log.Info("IO状态改变:" + item.CasseteeNo + "号工位__" + item.CassetIOstate);
                                                }
                                            }
                                            break;
                                        case 2:
                                            {
                                                
                                                if (sendSECSstate2 != item.CassetOn)
                                                {
                                                    sendSECSstate2 = item.CassetOn;//需要测试
                                                    //JngSecs.m_pSecs.VariableSet(13012, item.CassetIOstate);
                                                    //JngSecs.m_pSecs.EventPos(13012);
                                                    Log.Info("IO状态改变:" + item.CasseteeNo + "号工位__" + item.CassetIOstate);
                                                }
                                            }
                                            break;
                                        default:
                                            break;
                                    }
                                }
                            }
                            else
                            {
                                item.CassetIOstate = "不启用料盒IO判断,默认存在";
                                item.mStateIO = item.mCassetStateMes.StateIOs.First();
                                item.CassetOn = true;
                            }

                        }
                        else
                        {
                            item.CassetIOstate = "未配置料盒IO";
                            item.CassetOn = false;
                            item.mStateIO = null;
                        }
                    }
                }
                catch (Exception EX)
                {
                    Log.Error("料盒IO监控异常" + EX.Message);
                }
                Thread.Sleep(1500);
            }
        }
        #region 方法
        public bool CheckCassetOn(int cassetNo)
        {
            CassetteInfo cassetteInfo = caseetees.FirstOrDefault(s => s.CasseteeNo == cassetNo);
            if (cassetteInfo != null)
            {
                return cassetteInfo.CassetOn;
            }
            else
            {
                return false;
            }
        }
        public void AddInspectCasset(CassetteInfo cassetteInfo)
        {
            InspectCassettes.Add(cassetteInfo);
            cassetteInfo.HaveSetCassetWaferMes = false;
        }
        public bool ResetCasset(int port, out string mes)
        {
            mes = "";
            if (InspectCassette == null || InspectCassette.CasseteeNo != port)
            {
                CassetteInfo cassette = InspectCassettes.FirstOrDefault(s => s.CasseteeNo == port);

                if (cassette != null)
                {
                    int index = InspectCassettes.IndexOf(cassette);

                    if (A_InspectCassetteRemove != null)
                    {
                        A_InspectCassetteRemove(index);
                        System.Threading.Thread.Sleep(2000);
                        cassette.IsWorking = false;
                        cassette.IsScan = false;
                        mes = port + "号料盒已从流程中移除";
                        return true;
                    }
                }
                else
                {
                    cassette = caseetees.FirstOrDefault(s => s.CasseteeNo == port);
                    cassette?.InitWafers();
                    Log.Info("料框" + cassette.CasseteeNo + "已拿出,清除信息");
                }
                return true;

            }
            else
            {
                mes = "当前" + port + "号料盒正在检测中或无检测中料框,已被移除,造成异常";
                return false;
            }
        }

        public bool RemoveInspectCasset()
        {
            if (InspectCassette != null)
            {
                int i = InspectCassettes.IndexOf(InspectCassette);
                if (i >= 0 && i <= InspectCassettes.Count)
                {

                    InspectCassettes.RemoveAt(i);


                    if (InspectCassette.A_Reset != null)
                    {
                        InspectCassette.A_Reset();
                    }

                    Log.Info("检测料框已移除" + InspectCassette.CassetName);
                    InspectCassette.InitWafers();
                    InspectCassette = null;
                    return true;
                }
                else
                {
                    Log.Error("检测料框索引超界限,不能移除" + InspectCassette.CassetName);
                    return false;
                }

            }
            else
            {
                Log.Error("检测料框为空,不能移除" + InspectCassette.CassetID);
                return false;
            }
        }
        /// <summary>
        /// 更新料框扫描的晶片结果,value=-1，代表不进行扫描.00001001
        /// </summary>
        /// <returns></returns>
        public bool UpdateCassScanResult(string value, out List<string> cassetName, out int cassetNo, out string stationName)
        {
            cassetName = new List<string>();
            cassetNo = -1;
            stationName = "";
            try
            {
                if (InspectCassette != null)
                {
                    foreach (string item in InspectCassette.LotIDs)
                    {
                        cassetName.Add(item);
                    }

                    if (value != "-1")
                    {
                        char[] values = value.ToCharArray();
                        for (int i = 0; i < values.Length; i++)
                        {
                            if (values[i] == '1')
                            {
                                InspectCassette.Wafers.ToList().Find(s => s.LayerNo == i + 1).IsCheck = true;
                                InspectCassette.Wafers.ToList().Find(s => s.LayerNo == i + 1).statue = WaferStatueEnum.UnProcess;
                            }
                            else if (values[i] == 'C')
                            {
                                InspectCassette.Wafers.ToList().Find(s => s.LayerNo == i + 1).IsCheck = false;
                                InspectCassette.Wafers.ToList().Find(s => s.LayerNo == i + 1).statue = WaferStatueEnum.ScanNG;
                            }
                            else if (values[i] == 'D')
                            {
                                InspectCassette.Wafers.ToList().Find(s => s.LayerNo == i + 1).IsCheck = false;
                                InspectCassette.Wafers.ToList().Find(s => s.LayerNo == i + 1).statue = WaferStatueEnum.ScanNG;
                            }
                            else
                            {
                                InspectCassette.Wafers.ToList().Find(s => s.LayerNo == i + 1).IsCheck = false;
                                InspectCassette.Wafers.ToList().Find(s => s.LayerNo == i + 1).statue = WaferStatueEnum.ScanNG;
                            }
                        }
                    }
                    else
                    {
                        foreach (var item in InspectCassette.Wafers)
                        {
                            item.IsCheck = true;
                            item.statue = WaferStatueEnum.UnProcess;
                        }
                    }
                    cassetNo = InspectCassette.CasseteeNo;
                    stationName = InspectCassette.WorkStation;
                    InspectCassette.IsScan = true;
                    return true;
                }
                else
                {
                    foreach (string item in ShowCassette.LotIDs)
                    {
                        cassetName.Add(item);
                    }
                    cassetNo = ShowCassette.CasseteeNo;
                    stationName = ShowCassette.WorkStation;
                    if (value != "-1")
                    {
                        char[] values = value.ToCharArray();
                        for (int i = 0; i < values.Length; i++)
                        {
                            if (values[i] == '1')
                            {
                                ShowCassette.Wafers.ToList().Find(s => s.LayerNo == i + 1).IsCheck = true;
                                ShowCassette.Wafers.ToList().Find(s => s.LayerNo == i + 1).statue = WaferStatueEnum.UnProcess;
                            }
                            else if (values[i] == 'C')
                            {
                                ShowCassette.Wafers.ToList().Find(s => s.LayerNo == i + 1).IsCheck = false;
                                ShowCassette.Wafers.ToList().Find(s => s.LayerNo == i + 1).statue = WaferStatueEnum.ScanNG;
                            }
                            else if (values[i] == 'D')
                            {
                                ShowCassette.Wafers.ToList().Find(s => s.LayerNo == i + 1).IsCheck = false;
                                ShowCassette.Wafers.ToList().Find(s => s.LayerNo == i + 1).statue = WaferStatueEnum.ScanNG;
                            }
                            else
                            {
                                ShowCassette.Wafers.ToList().Find(s => s.LayerNo == i + 1).IsCheck = false;
                                ShowCassette.Wafers.ToList().Find(s => s.LayerNo == i + 1).statue = WaferStatueEnum.ScanNG;
                            }
                        }
                    }
                    else
                    {
                        foreach (var item in ShowCassette.Wafers)
                        {
                            item.IsCheck = true;
                            item.statue = WaferStatueEnum.UnProcess;
                        }
                    }
                    return false;
                }

            }
            catch (Exception)
            {

                return false;
            }
        }


        /// <summary>
        /// 确定料层里的料片数据是否正确
        /// </summary>
        /// <returns></returns>
        public bool CorrectWaferLayNoData()
        {
            try
            {
                if (InspectCassette != null)
                {
                    //抽取所有需要检测的料片,但是扫描没扫到的
                    IEnumerable<WaferInfo> waferInfos = InspectCassette.Wafers.Where(s => s.IsInspect == true && s.IsCheck == false);
                    foreach (WaferInfo item in waferInfos)
                    {
                        WaferInfo waferScan = InspectCassette.Wafers.FirstOrDefault(s => s.IsCheck == true && s.IsInspect == false);//找到不需要检测,但是扫描有扫到的
                        if (waferScan != null)
                        {
                            item.IsInspect = false;
                            waferScan.IsInspect = true;
                            waferScan.WaferID = item.WaferID;
                            waferScan.WaferName = item.WaferName;
                            waferScan.WorkStation = item.WorkStation;
                            waferScan.Recipe = item.Recipe;
                            waferScan.FileLaserID = item.FileLaserID;

                            item.WaferID = "UnKnow";
                            item.WaferName = "UnKnow";
                            item.WorkStation = "AOI";
                            item.FileLaserID = "";
                        }
                    }

                    waferInfos = InspectCassette.Wafers.Where(s => s.IsInspect == true);//抽取所有需要检测的料
                    foreach (WaferInfo item in waferInfos)
                    {
                        if (!item.IsCheck)
                        {
                            WaferInfo waferInfo = InspectCassette.Wafers.FirstOrDefault(s => s.LayerNo > item.LayerNo && s.IsCheck == true);
                            if (waferInfo != null)
                            {
                                waferInfo.IsInspect = true;
                            }
                            else
                            {
                                waferInfo = InspectCassette.Wafers.FirstOrDefault(s => s.IsCheck == true);
                                if (waferInfo != null)
                                {
                                    waferInfo.IsInspect = true;
                                }
                                else
                                {
                                    Log.Error("料框中已扫描到的料片数小于所需抽检数");
                                    return false;
                                }
                            }
                        }
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                Log.Error("校准各料层数据时出现异常");
                Log.Exception(ex);
                return false;
            }
        }

        /// <summary>
        /// 判断mapping的数目与文档的数目是否一致
        /// </summary>
        /// <returns></returns>
        public bool JudgeScanNumCorrect(out string mes)
        {
            mes = "";
            try
            {
                if (InspectCassette != null)
                {
                    if (InspectCassette.JudgeWaferNum)
                    {
                        #region 判断扫描层号是否正确
                        //int num = 0;
                        //int inspectNum = 0;
                        foreach (WaferInfo item in InspectCassette.Wafers)
                        {
                            //if (item.IsCheck)
                            //{
                            //    num++;
                            //}
                            //if (item.IsInspect)
                            //    inspectNum++;

                            if (item.IsInspect != item.IsCheck)//需要测试！
                            {
                                Log.Info("产品料层与EAP层数不符！");
                                JngSecs.Setwarning(20001, true);//true发生异常，false恢复正常
                                return false;
                            }

                        }

                        //if (inspectNum != num)
                        //{
                        //    mes += "扫描料片数目:" + num + "与文件料片数目" + (InspectCassette.ReadData.Count - 1).ToString() + "不一致";
                        //    return false;
                        //}
                        //else
                        //{
                        //    return true;
                        //}
                        return true;
                        #endregion
                    }
                    else
                    {
                        Log.Info("料框设置为不判断料片数目，已跳过判断");
                        return true;
                    }
                }
                else
                {
                    mes += "检测料框为空";
                    return false;
                }
            }
            catch (Exception ex)
            {
                mes += "判断扫描数目时出现异常";
                return false;
            }
        }

        /// <summary>
        /// 更新检测的料框
        /// </summary>
        /// <param name="lastCassetteInfo"></param>
        /// <param name="continueCasset">判断是否是连续料盒</param>
        /// <returns></returns>
        public CassetteInfo UpdateInspectCasset(CassetteInfo lastCassetteInfo, out bool continueCasset)
        {
            try
            {
                for (int i = 0; i < InspectCassettes.Count; i++)
                {
                    if (!InspectCassettes[i].IsWorking || InspectCassettes[i].IsScan == false)
                    {
                        InspectCassette = InspectCassettes[i];
                        InspectCassette.IsWorking = true;
                        if (A_InspectCassetChange != null)
                        {
                            A_InspectCassetChange(InspectCassette.CassetID);
                        }
                        continueCasset = false;
                        if (A_StartCasset != null)
                        {
                            A_StartCasset(InspectCassette);
                        }
                        return InspectCassette;
                    }
                    else
                    {
                        if (InspectCassettes[i].Wafers.FirstOrDefault(s => s.statue == WaferStatueEnum.UnProcess && s.IsCheck == true && s.IsInspect == true) != null)
                        {
                            //料盒中还有未检完的料片,继续检测
                            InspectCassette = InspectCassettes[i];
                            if (A_InspectCassetChange != null)
                            {
                                A_InspectCassetChange(InspectCassette.CassetID);
                            }
                            continueCasset = true;
                            return InspectCassette;
                        }
                        else
                        {

                            A_InspectCassetteRemove(i);
                            System.Threading.Thread.Sleep(2000);
                            Set_IOState(InspectCassettes[i].mCassetStateMes.CassetLock, false);
                            InspectCassettes.RemoveAt(i);
                            InspectCassette.IsWorking = false;
                            InspectCassette.IsScan = false;
                            InspectCassette = null;
                            if (A_InspectCassetChange != null)
                            {
                                A_InspectCassetChange("");//当前检测料框已经清除
                            }
                            i--;

                        }
                    }
                }
                continueCasset = false;
                return null;
            }
            catch (Exception ex)
            {
                continueCasset = false;
                return null;
            }

        }


        #region 更新料框数据
        /// <summary>
        /// 更新料框扫描的晶片结果,value=-1，代表不进行扫描.00001001
        /// </summary>
        /// <returns></returns>
        public bool UpLoadReadFileData(string CassetID, int recipeWaferSize, List<string> data, string headText, List<string> recipes, IntranetReader.ReadFileParam readParam, out int cassetIdx)
        {

            try
            {
                if (ShowCassette != null)
                {
                    if (InspectCassettes.ToList().Find(s => s.CassetID.Equals(ShowCassette.CassetID)) == null)
                    {
                        ShowCassette.IsScan = false;
                        ShowCassette.CassetName = CassetID;
                        ShowCassette.LotIDs.Clear();
                        ShowCassette.LotIDs.Add(CassetID);
                        ShowCassette.ReadData.Clear();
                        ShowCassette.ReadData.Add(headText);
                        foreach (var item in data)
                        {
                            ShowCassette.ReadData.Add(item);
                        }

                        ShowCassette.InitWafers();

                        if (readParam.FindWaferSizeFromRecipe && recipeWaferSize != -1)
                        {
                            ShowCassette.CassetSize = recipeWaferSize;
                            foreach (var item in ShowCassette.Wafers)
                            {
                                item.WaferSize = recipeWaferSize;
                            }
                        }
                        if (!readParam.FindWaferSizeFromRecipe)
                        {
                            if (data[0].Split(',').Length >= readParam.WaferSizeIndex)//是芯片刻号ID
                            {
                                int waferSize = Convert.ToInt32(data[0].Split(',')[readParam.WaferSizeIndex]);
                                foreach (var item in ShowCassette.Wafers)
                                {
                                    item.WaferSize = waferSize;
                                }
                            }
                        }

                        cassetIdx = ShowCassette.CasseteeNo;
                        for (int i = 0; i < ShowCassette.Wafers.Count; i++)
                        {
                            WaferInfo wafer = ShowCassette.Wafers.FirstOrDefault(s => s.LayerNo.Equals(i + 1));
                            if (wafer != null)
                            {
                                wafer.CasseterID = CassetID;
                                wafer.Recipe = recipes[0];
                                wafer.WaferSize = 4;

                                if (data.Count > i)
                                {
                                    List<string> itemData = data[i].Split(',').ToList();
                                    if (itemData.Find(s => s != string.Empty) != null)
                                    {
                                        wafer.Recipe = recipes[i];
                                        if (data[i].Split(',').Length > readParam.WaferIDIndex)//是片号ID的默认位置
                                        {
                                            wafer.WaferID = data[i].Split(',')[readParam.WaferIDIndex];
                                            wafer.FileLaserID = data[i].Split(',')[readParam.WaferIDIndex];
                                        }
                                        else
                                        {
                                            wafer.WaferID = "文件列数不足,不存在WaferID列|" + data[i] + ":" + data[i].Split(',').Length;
                                        }
                                        if (data[i].Split(',').Length > readParam.WaferNameIndex)//是片号ID的默认位置
                                        {
                                            wafer.WaferName = data[i].Split(',')[readParam.WaferNameIndex];

                                        }
                                        else
                                        {
                                            wafer.WaferName = "文件列数不足,不存在片号列|" + data[i] + ":" + data[i].Split(',').Length;
                                        }
                                        if (data[i].Split(',').Length > readParam.WaferStationIndex)//站点的默认位置
                                        {
                                            wafer.WorkStation = data[i].Split(',')[readParam.WaferStationIndex];
                                            ShowCassette.WorkStation = data[i].Split(',')[readParam.WaferStationIndex];
                                        }
                                        else
                                        {
                                            wafer.WorkStation = "文件列数不足,不存在站点列|" + data[i] + ":" + data[i].Split(',').Length;
                                        }
                                        if (data[i].Split(',').Length > readParam.ICChipIndex)//是芯片刻号ID
                                        {
                                            wafer.ICChipID = data[i].Split(',')[readParam.ICChipIndex];
                                        }
                                        else
                                        {
                                            wafer.ICChipID = "文件列数不足,不存在芯片刻号列|" + data[i] + ":" + data[i].Split(',').Length;
                                        }
                                        if (data[i].Split(',').Length > readParam.ProductIndex)//是芯片刻号ID
                                        {
                                            wafer.ProductType = data[i].Split(',')[readParam.ProductIndex];
                                        }
                                        else
                                        {
                                            wafer.ProductType = "文件列数不足,不存在产品类型列|" + data[i] + ":" + data[i].Split(',').Length;
                                        }
                                        if (readParam.IsInspectJudge)
                                        {
                                            if (data[i].Split(',').Length > readParam.InspectJudgeIndex)//是抽检的默认位置
                                            {
                                                if (data[i].Split(',')[readParam.InspectJudgeIndex] == "1")
                                                {
                                                    wafer.IsInspect = true;
                                                }
                                                else
                                                {
                                                    wafer.IsInspect = false;
                                                }
                                            }
                                            else
                                            {
                                                wafer.IsInspect = true;
                                            }

                                        }
                                        else
                                        {
                                            wafer.IsInspect = true;
                                        }

                                    }
                                    else
                                    {
                                        wafer.IsInspect = false;
                                        wafer.Recipe = "NoRecipe";
                                    }

                                }
                                else
                                {
                                    wafer.IsInspect = false;
                                }
                            }

                        }

                        if (ShowCassette.A_GetReady != null)
                        {
                            ShowCassette.A_GetReady(ShowCassette.CassetSize, recipes[0], ShowCassette.OperatorID);
                        }
                        return true;
                    }
                    else
                    {
                        System.Windows.Forms.MessageBox.Show(ShowCassette.CassetID + "处于检测流程中,无法进行信息更新");
                        cassetIdx = -1;
                        return false;
                    }
                }
                else
                {
                    cassetIdx = -1;
                    return false;
                }

            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("更新料框文件信息异常" + ex.ToString());
                cassetIdx = -1;
                return false;
            }
        }

        /// <summary>
        /// 更新料盒的参数
        /// </summary>
        /// <param name="cassetReadDatas"></param>
        /// <param name="recipes"></param>
        /// <param name="useInspect"></param>
        /// <param name="inspectIndex"></param>
        /// <param name="waferIDIndex"></param>
        /// <param name="waferNameIndex"></param>
        /// <returns></returns>
        public bool UpLoadReadFileData(List<IntranetReader.CassetReadData> cassetReadDatas, int recipeWaferSize, List<string> recipes, IntranetReader.ReadFileParam readParam, out int cassetIndex)
        {
            try
            {
                cassetIndex = -1;
                if (ShowCassette != null)
                {
                    if (InspectCassettes.ToList().Find(s => s.CassetID.Equals(ShowCassette.CassetID)) == null)
                    {
                        List<string> data = new List<string>();
                        ShowCassette.IsScan = false;
                        ShowCassette.ReadData.Clear();

                        IntranetReader.CassetReadData casset = cassetReadDatas.FirstOrDefault();
                        if (casset != null)
                        {
                            ShowCassette.LotIDs.Clear();
                            ShowCassette.CassetID = casset.CassetID;
                            ShowCassette.ReadData.Add(casset.HeadText);
                            foreach (IntranetReader.CassetReadData cassetReadData in cassetReadDatas)
                            {
                                ShowCassette.LotIDs.Add(cassetReadData.CassetID);
                                foreach (string readData in cassetReadData.data)
                                {
                                    string itemData = readData + "," + cassetReadData.CassetID;
                                    ShowCassette.ReadData.Add(readData);
                                    data.Add(itemData);
                                }
                            }

                            ShowCassette.InitWafers();
                            if (readParam.FindWaferSizeFromRecipe && recipeWaferSize != -1)
                            {
                                ShowCassette.CassetSize = recipeWaferSize;
                                foreach (var item in ShowCassette.Wafers)
                                {
                                    item.WaferSize = recipeWaferSize;
                                }
                            }
                            else
                            {
                                if (data[0].Split(',').Length > readParam.WaferSizeIndex)//料片尺寸索引
                                {
                                    int waferSize = Convert.ToInt32(data[0].Split(',')[readParam.WaferSizeIndex]);
                                    foreach (var item in ShowCassette.Wafers)
                                    {
                                        item.WaferSize = waferSize;
                                    }
                                }
                            }
                            cassetIndex = ShowCassette.CasseteeNo;
                            for (int i = 0; i < ShowCassette.Wafers.Count; i++)
                            {
                                WaferInfo wafer = ShowCassette.Wafers.FirstOrDefault(s => s.LayerNo.Equals(i + 1));
                                if (wafer != null)
                                {
                                    if (data.Count > i)
                                    {
                                        wafer.CasseterID = data[i].Split(',').Last();//默认批号的数据在最尾部，后续添加的
                                        wafer.Recipe = recipes[0];

                                        if (data[i].Split(',').Length > readParam.WaferIDIndex)//是片号ID的默认位置
                                        {
                                            wafer.WaferID = data[i].Split(',')[readParam.WaferIDIndex];
                                        }
                                        else
                                        {
                                            wafer.WaferID = "文件列数不足,不存在WaferID列|" + data[i] + ":" + data[i].Split(',').Length;
                                        }
                                        if (data[i].Split(',').Length > readParam.WaferNameIndex)//是片号ID的默认位置
                                        {
                                            wafer.WaferName = data[i].Split(',')[readParam.WaferNameIndex];
                                        }
                                        else
                                        {
                                            wafer.WaferName = "文件列数不足,不存在片号列|" + data[i] + ":" + data[i].Split(',').Length;
                                        }
                                        if (readParam.IsInspectJudge)
                                        {
                                            if (data[i].Split(',').Length > readParam.InspectJudgeIndex)//是抽检的默认位置
                                            {
                                                if (data[i].Split(',')[readParam.InspectJudgeIndex] == "1")
                                                {
                                                    wafer.IsInspect = true;
                                                }
                                                else
                                                {
                                                    wafer.IsInspect = false;
                                                }
                                            }
                                            else
                                            {
                                                wafer.IsInspect = true;
                                            }

                                        }
                                        else
                                        {
                                            wafer.IsInspect = true;
                                        }

                                    }
                                    else
                                    {
                                        wafer.IsInspect = false;
                                        wafer.WaferSize = -1;
                                        wafer.Recipe = "Unknow";
                                    }
                                }

                            }
                        }

                        if (ShowCassette.A_GetReady != null)
                        {
                            ShowCassette.A_GetReady(ShowCassette.CassetSize, recipes[0], ShowCassette.OperatorID);
                        }
                        return true;
                    }
                    else
                    {
                        System.Windows.Forms.MessageBox.Show(ShowCassette.CassetID + "处于检测流程中,无法进行信息更新");
                        return false;
                    }
                }
                else
                {
                    return false;
                }

            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("更新料框文件信息异常" + ex.ToString());
                cassetIndex = -1;
                return false;
            }
        }

        /// <summary>
        /// 更新料盒的参数
        /// </summary>
        /// <param name="cassetReadDatas"></param>
        /// <param name="recipes"></param>
        /// <param name="useInspect"></param>
        /// <param name="inspectIndex"></param>
        /// <param name="waferIDIndex"></param>
        /// <param name="waferNameIndex"></param>
        /// <returns></returns>
        public bool UpLoadLayNoWaferFileData(WaferInfo wafer, string data, string recipes, IntranetReader.ReadFileParam readParam, out string mes)
        {
            mes = "";
            try
            {

                CassetteInfo cassetteInfo = caseetees.FirstOrDefault(s => s.CasseteeNo.Equals(wafer.StationNo));
                if (cassetteInfo != null)
                {
                    if (readParam.IsInspectJudge)
                    {
                        if (data.Split(',').Length > readParam.InspectJudgeIndex)//是抽检的默认位置
                        {
                            if (data.Split(',')[readParam.InspectJudgeIndex] == "1")
                            {
                                wafer.IsInspect = true;
                            }
                            else
                            {
                                wafer.IsInspect = false;
                            }
                        }
                        else
                        {
                            wafer.IsInspect = true;
                        }

                    }
                    else
                    {
                        wafer.IsInspect = true;
                    }

                    wafer.Recipe = recipes;

                    #region 尺寸
                    if (data.Split(',').Length > readParam.WaferSizeIndex && readParam.WaferSizeIndex != -1)//是片号ID的默认位置
                    {
                        wafer.WaferSize = Convert.ToInt32(data.Split(',')[readParam.WaferSizeIndex]);
                    }
                    else
                    {
                        if (readParam.WaferSizeIndex != -1)
                        {
                            mes += "文件列数不足,不存在晶圆尺寸列|" + data + ":" + data.Split(',').Length;
                            return false;
                        }
                    }
                    #endregion

                    #region 雷克码
                    if (data.Split(',').Length > readParam.WaferIDIndex && readParam.WaferIDIndex != -1)//是片号ID的默认位置
                    {
                        wafer.WaferID = data.Split(',')[readParam.WaferIDIndex];
                    }
                    else
                    {
                        if (readParam.WaferIDIndex != -1)
                        {
                            mes += "文件列数不足,不存在WaferID列|" + data + ":" + data.Split(',').Length;
                            return false;
                        }
                    }
                    #endregion
                    #region 片号
                    if (data.Split(',').Length > readParam.WaferNameIndex && readParam.WaferNameIndex != -1)//是片号ID的默认位置
                    {
                        wafer.WaferName = data.Split(',')[readParam.WaferNameIndex];
                    }
                    else
                    {
                        if (readParam.WaferNameIndex != -1)
                        {
                            mes += "文件列数不足,不存在片号列|" + data + ":" + data.Split(',').Length;
                            return false;
                        }
                    }
                    #endregion
                    #region 站点
                    if (data.Split(',').Length >= readParam.WaferStationIndex && readParam.WaferStationIndex != -1)//站点的默认位置
                    {
                        wafer.WorkStation = data.Split(',')[readParam.WaferStationIndex];
                    }
                    else
                    {
                        if (readParam.WaferStationIndex != -1)
                        {
                            mes += "文件列数不足,不存在站点列|" + data + ":" + data.Split(',').Length;
                            return false;
                        }
                    }
                    #endregion
                    #region 芯片刻号
                    if (data.Split(',').Length >= readParam.ICChipIndex && readParam.ICChipIndex != -1)//是芯片刻号ID
                    {
                        wafer.ICChipID = data.Split(',')[readParam.ICChipIndex];
                    }
                    else
                    {
                        if (readParam.ICChipIndex != -1)
                        {
                            mes += "文件列数不足,不存在芯片刻号列|" + data + ":" + data.Split(',').Length;
                            return false;
                        }
                    }
                    #endregion
                    #region 产品类型
                    if (data.Split(',').Length >= readParam.ProductIndex && readParam.ProductIndex != -1)//是芯片刻号ID
                    {
                        wafer.ProductType = data.Split(',')[readParam.ProductIndex];
                    }
                    else
                    {
                        if (readParam.ProductIndex != -1)
                        {
                            mes += "文件列数不足,不存在产品类型列|" + data + ":" + data.Split(',').Length;
                            return false;
                        }
                    }
                    #endregion
                    #region 料号
                    if (data.Split(',').Length >= readParam.DeviceNameIDIndex && readParam.DeviceNameIDIndex != -1)//是芯片刻号ID
                    {
                        wafer.ProductType = data.Split(',')[readParam.DeviceNameIDIndex];
                    }
                    else
                    {
                        if (readParam.DeviceNameIDIndex != -1)
                        {
                            mes += "文件列数不足,不存在料号列|" + data + ":" + data.Split(',').Length;
                            return false;
                        }
                    }
                    #endregion

                    return true;
                }
                else
                {
                    Log.Error(wafer.StationNo + "号料框处于检测流程中,无法进行信息更新");
                    return false;
                }


            }
            catch (Exception ex)
            {
                mes += "更新料框文件信息异常" + ex.Message;
                return false;
            }
        }


        /// <summary>
        /// 更新料框扫描的晶片结果,value=-1，代表不进行扫描.00001001
        /// </summary>
        /// <returns></returns>
        public bool UpLoadReadFileDataWhenTest(string CassetID, int recipeWaferSize, List<string> data, string headText, List<string> recipes, int cassetIndex, IntranetReader.ReadFileParam readParam)
        {
            try
            {
                if (InspectCassettes.Count == 0)
                {
                    ShowCassette = caseetees.Find(s => s.CasseteeNo.Equals(cassetIndex));
                    if (ShowCassette != null)
                    {
                        ShowCassette.IsScan = false;
                        ShowCassette.CassetID = CassetID;
                        ShowCassette.ReadData.Clear();
                        ShowCassette.ReadData.Add(headText);
                        foreach (var item in data)
                        {
                            ShowCassette.ReadData.Add(item);
                        }
                        ShowCassette.InitWafers();
                        if (readParam.FindWaferSizeFromRecipe && recipeWaferSize != -1)
                        {
                            ShowCassette.CassetSize = recipeWaferSize;
                            foreach (var item in ShowCassette.Wafers)
                            {
                                item.WaferSize = recipeWaferSize;
                            }
                        }
                        if (!readParam.FindWaferSizeFromRecipe)
                        {
                            if (data[0].Split(',').Length >= readParam.WaferSizeIndex)//是芯片刻号ID
                            {
                                int waferSize = Convert.ToInt32(data[0].Split(',')[readParam.WaferSizeIndex]);
                                foreach (var item in ShowCassette.Wafers)
                                {
                                    item.WaferSize = waferSize;
                                }
                            }
                        }
                        for (int i = 0; i < ShowCassette.Wafers.Count; i++)
                        {
                            WaferInfo wafer = ShowCassette.Wafers.FirstOrDefault(s => s.LayerNo.Equals(i + 1));
                            if (wafer != null)
                            {
                                wafer.CasseterID = CassetID;
                                wafer.Recipe = recipes[0];
                                if (data.Count > i)
                                {
                                    if (data[i].Split(',').Length >= readParam.WaferIDIndex)//是片号ID的默认位置
                                    {
                                        wafer.WaferID = data[i].Split(',')[readParam.WaferIDIndex];
                                    }
                                    else
                                    {
                                        wafer.WaferID = "文件列数不足,不存在WaferID列|" + data[i] + ":" + data[i].Split(',').Length;
                                    }
                                    if (data[i].Split(',').Length >= readParam.WaferNameIndex)//是片号ID的默认位置
                                    {
                                        wafer.WaferName = data[i].Split(',')[readParam.WaferNameIndex];
                                    }
                                    else
                                    {
                                        wafer.WaferName = "文件列数不足,不存在片号列|" + data[i] + ":" + data[i].Split(',').Length;
                                    }
                                    if (readParam.IsInspectJudge)
                                    {
                                        if (data[i].Split(',').Length >= readParam.InspectJudgeIndex)//是抽检的默认位置
                                        {
                                            if (data[i].Split(',')[readParam.InspectJudgeIndex] == "1")
                                            {
                                                wafer.IsInspect = true;
                                            }
                                            else
                                            {
                                                wafer.IsInspect = false;
                                            }
                                        }
                                        else
                                        {
                                            wafer.IsInspect = true;
                                        }

                                    }
                                    else
                                    {
                                        wafer.IsInspect = true;
                                    }

                                }
                                else
                                {
                                    wafer.IsInspect = false;
                                }
                            }

                        }

                        if (ShowCassette.A_GetReady != null)
                        {
                            ShowCassette.A_GetReady(ShowCassette.CassetSize, recipes[0], ShowCassette.OperatorID);
                        }
                    }

                    else
                    {
                        System.Windows.Forms.MessageBox.Show(ShowCassette.CassetID + "处于检测流程中,无法进行信息更新");
                        return false;
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("更新料框文件信息异常" + ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// 更新料框扫描的晶片结果,value=-1，代表不进行扫描.00001001
        /// </summary>
        /// <returns></returns>
        public bool UpLoadReadFileDataWhenTest(List<IntranetReader.CassetReadData> cassetReadDatas, int recipeWaferSize, List<string> recipes, int cassetIndex, IntranetReader.ReadFileParam readParam)
        {
            try
            {
                if (InspectCassettes.Count == 0)
                {
                    ShowCassette = caseetees.Find(s => s.CasseteeNo.Equals(cassetIndex));
                    if (ShowCassette != null)
                    {
                        List<string> data = new List<string>();
                        ShowCassette.IsScan = false;
                        ShowCassette.ReadData.Clear();

                        IntranetReader.CassetReadData casset = cassetReadDatas.FirstOrDefault();
                        if (casset != null)
                        {
                            ShowCassette.CassetID = casset.CassetID;
                            ShowCassette.ReadData.Add(casset.HeadText);
                            foreach (IntranetReader.CassetReadData cassetReadData in cassetReadDatas)
                            {
                                foreach (string readData in cassetReadData.data)
                                {
                                    string itemData = readData + "," + cassetReadData.CassetID;
                                    ShowCassette.ReadData.Add(readData);
                                    data.Add(itemData);
                                }
                            }

                            ShowCassette.InitWafers();
                            if (readParam.FindWaferSizeFromRecipe && recipeWaferSize != -1)
                            {
                                ShowCassette.CassetSize = recipeWaferSize;
                                foreach (var item in ShowCassette.Wafers)
                                {
                                    item.WaferSize = recipeWaferSize;
                                }
                            }
                            if (!readParam.FindWaferSizeFromRecipe)
                            {
                                if (data[0].Split(',').Length >= readParam.WaferSizeIndex)//是芯片刻号ID
                                {
                                    int waferSize = Convert.ToInt32(data[0].Split(',')[readParam.WaferSizeIndex]);
                                    foreach (var item in ShowCassette.Wafers)
                                    {
                                        item.WaferSize = waferSize;
                                    }
                                }
                            }
                            cassetIndex = ShowCassette.CasseteeNo;
                            for (int i = 0; i < ShowCassette.Wafers.Count; i++)
                            {
                                WaferInfo wafer = ShowCassette.Wafers.FirstOrDefault(s => s.LayerNo.Equals(i + 1));
                                if (wafer != null)
                                {
                                    if (data.Count > i)
                                    {
                                        wafer.CasseterID = data[i].Split(',').Last();//默认批号的数据在最尾部，后续添加的
                                        wafer.Recipe = recipes[0];

                                        if (data[i].Split(',').Length >= readParam.WaferIDIndex)//是镭刻ID的默认位置
                                        {
                                            wafer.WaferID = data[i].Split(',')[readParam.WaferIDIndex];
                                            wafer.FileLaserID = data[i].Split(',')[readParam.WaferIDIndex];
                                        }
                                        else
                                        {
                                            wafer.WaferID = "文件列数不足,不存在WaferID列|" + data[i] + ":" + data[i].Split(',').Length;
                                        }
                                        if (data[i].Split(',').Length >= readParam.WaferNameIndex)//是片号ID的默认位置
                                        {
                                            wafer.WaferName = data[i].Split(',')[readParam.WaferNameIndex];
                                        }
                                        else
                                        {
                                            wafer.WaferName = "文件列数不足,不存在片号列|" + data[i] + ":" + data[i].Split(',').Length;
                                        }
                                        if (readParam.IsInspectJudge)
                                        {
                                            if (data[i].Split(',').Length >= readParam.InspectJudgeIndex)//是抽检的默认位置
                                            {
                                                if (data[i].Split(',')[readParam.InspectJudgeIndex] == "1")
                                                {
                                                    wafer.IsInspect = true;
                                                }
                                                else
                                                {
                                                    wafer.IsInspect = false;
                                                }
                                            }
                                            else
                                            {
                                                wafer.IsInspect = true;
                                            }

                                        }
                                        else
                                        {
                                            wafer.IsInspect = true;
                                        }

                                    }
                                    else
                                    {
                                        wafer.IsInspect = false;
                                        wafer.WaferSize = -1;
                                        wafer.Recipe = "Unknow";
                                    }
                                }

                            }
                        }

                        if (ShowCassette.A_GetReady != null)
                        {
                            ShowCassette.A_GetReady(ShowCassette.CassetSize, recipes[0], ShowCassette.OperatorID);
                        }
                        return true;
                    }

                    else
                    {
                        System.Windows.Forms.MessageBox.Show(ShowCassette.CassetID + "处于检测流程中,无法进行信息更新");
                        return false;
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("更新料框文件信息异常" + ex.ToString());
                return false;
            }
        }
        #endregion

        /// <summary>
        /// 寻找料片信息
        /// </summary>
        /// <param name="cassetIndex"></param>
        /// <param name="layNO"></param>
        /// <param name="waferInfo"></param>
        /// <param name="WorkMes"></param>
        /// <returns></returns>
        public bool FindWaferInfo(int cassetIndex, int layNO, out WaferInfo waferInfo, out string WorkMes)
        {
            WorkMes = "";
            waferInfo = null;
            try
            {
                CassetteInfo cassetteInfo = caseetees.Find(s => s.CasseteeNo.Equals(cassetIndex));
                if (cassetteInfo != null)
                {
                    waferInfo = cassetteInfo.Wafers.FirstOrDefault(s => s.LayerNo.Equals(layNO));
                    if (waferInfo != null)
                    {
                        return true;
                    }
                    else
                    {
                        WorkMes += "未找到" + cassetIndex.ToString() + "号料框" + layNO.ToString() + "层料片信息";
                        return false;
                    }
                }
                else
                {
                    return false;

                }

            }
            catch (Exception ex)
            {
                WorkMes += "寻找料片信息异常" + ex.ToString();
                return false;
            }
        }

        /// <summary>
        /// 更新量测位置
        /// </summary>
        /// <returns></returns>
        public bool UpLoadAlignLocaData(string CassetID, List<string> locaValue)
        {
            try
            {
                if (ShowCassette != null)
                {
                    if (InspectCassettes.ToList().Find(s => s.CassetID.Equals(ShowCassette.CassetID)) == null)
                    {
                        locaValue.Reverse();
                        for (int i = 0; i < locaValue.Count; i++)
                        {
                            if (locaValue[i] == "1")
                            {
                                ShowCassette.Wafers[i].IsAlign = true;
                            }
                            else
                            {
                                ShowCassette.Wafers[i].IsAlign = false;
                            }

                        }
                        return true;
                    }
                    else
                    {
                        System.Windows.Forms.MessageBox.Show(ShowCassette.CassetID + "处于检测流程中,无法进行量测位置信息更新");
                        Log.Info(ShowCassette.CassetID + "处于检测流程中,无法进行量测位置信息更新");
                        return false;
                    }
                }
                else
                {
                    return false;
                }

            }
            catch (Exception ex)
            {
                Log.Info("更新量测位置信息异常");
                Log.Exception(ex);
                return false;
            }
        }

        /// <summary>
        /// 更新抽检料片位置
        /// </summary>
        /// <returns></returns>
        public bool UpLoadInspectLocaData(string CassetID, List<string> locaValue)
        {
            try
            {
                if (ShowCassette != null)
                {
                    if (InspectCassettes.ToList().Find(s => s.CassetID.Equals(ShowCassette.CassetID)) == null)
                    {
                        locaValue.Reverse();
                        for (int i = 0; i < locaValue.Count; i++)
                        {
                            if (locaValue[i] == "1")
                            {
                                ShowCassette.Wafers[i].IsInspect = true;
                            }
                            else
                            {
                                ShowCassette.Wafers[i].IsInspect = false;
                            }
                        }
                        return true;
                    }
                    else
                    {
                        System.Windows.Forms.MessageBox.Show(ShowCassette.CassetID + "处于检测流程中,无法进行抽料位置信息更新");
                        Log.Info(ShowCassette.CassetID + "处于检测流程中,无法进行抽料位置信息更新");
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("更新料框文件信息异常" + ex.ToString());
                Log.Info("更新抽料检测文件信息异常");
                Log.Exception(ex);
                return false;
            }
        }

        /// <summary>
        /// 写入调档数据
        /// </summary>
        /// <returns></returns>
        public bool WriteShowCassetData(string aimDir)
        {
            try
            {
                if (ShowCassette != null)
                {
                    if (InspectCassettes.ToList().Find(s => s.CassetID.Equals(ShowCassette.CassetID)) == null)
                    {
                        try
                        {
                            string path = aimDir + "\\ReadyCasset\\";
                            if (Directory.Exists(path))
                            {
                                Directory.CreateDirectory(path);
                            }
                            string fileDir = path + "\\" + ShowCassette.CasseteeNo + "\\";
                            if (!Directory.Exists(fileDir))
                            {
                                Directory.CreateDirectory(fileDir);
                            }

                            using (StreamWriter fileWriter = new StreamWriter(fileDir + "\\" + "ResultColFile.csv", false, Encoding.Default))
                            {
                                foreach (string item in ShowCassette.ReadData)
                                {
                                    fileWriter.WriteLine(item);
                                }

                                fileWriter.Flush();
                                fileWriter.Close();
                            }

                        }
                        catch (Exception ex)
                        {
                            System.Windows.Forms.MessageBox.Show("写入调档文件异常" + ex.ToString());
                        }
                        return true;
                    }
                    else
                    {
                        System.Windows.Forms.MessageBox.Show(ShowCassette.CassetID + "处于检测流程中,无法进行信息更新");
                        return false;
                    }
                }
                else
                {
                    System.Windows.Forms.MessageBox.Show("未选择料框，请点击要加载的料框");
                    return false;
                }

            }
            catch (Exception)
            {

                return false;
            }
        }
        /// <summary>
        /// 写入调档数据
        /// </summary>
        /// <returns></returns>
        public bool WriteShowCassetDatas(string aimDir)
        {
            try
            {
                if (ShowCassette != null)
                {
                    if (InspectCassettes.ToList().Find(s => s.CasseteeNo.Equals(ShowCassette.CasseteeNo)) == null)
                    {
                        try
                        {
                            int writedCount = 0;
                            foreach (string item in ShowCassette.LotIDs)
                            {
                                writedCount = 0;
                                string fileDir = aimDir + "\\" + item + "$" + ShowCassette.WorkStation + "\\";
                                if (!Directory.Exists(fileDir))
                                {
                                    Directory.CreateDirectory(fileDir);
                                }
                                string headText = ShowCassette.ReadData[0];
                                using (StreamWriter fileWriter = new StreamWriter(fileDir + "\\" + "ResultColFile.csv", false, Encoding.Default))
                                {
                                    fileWriter.WriteLine(headText);
                                    //第一行都是标题
                                    for (int i = 1; i < ShowCassette.ReadData.Count; i++)
                                    {
                                        if (i > writedCount)
                                        {
                                            fileWriter.WriteLine(ShowCassette.ReadData[i]);
                                            writedCount++;
                                        }
                                        else
                                        {
                                            fileWriter.WriteLine("");
                                        }
                                    }
                                    fileWriter.Flush();
                                    fileWriter.Close();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            System.Windows.Forms.MessageBox.Show("写入调档文件异常" + ex.ToString());
                            return false;
                        }
                        return true;
                    }
                    else
                    {
                        System.Windows.Forms.MessageBox.Show(ShowCassette.CassetID + "处于检测流程中,无法进行信息更新");
                        return false;
                    }
                }
                else
                {
                    System.Windows.Forms.MessageBox.Show("未选择料框，请点击要加载的料框");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Log.Error("写入批次数据至离线程序异常");
                Log.Exception(ex);
                return false;
            }
        }

        /// <summary>
        /// 写入调档数据
        /// </summary>
        /// <returns></returns>
        public bool WriteShowCassetData(string lotID, int port, string aimDir)
        {
            try
            {
                CassetteInfo cassetteInfo = caseetees.FirstOrDefault(s => s.CassetID == lotID && s.CasseteeNo == port);
                if (cassetteInfo != null)
                {
                    //if (InspectCassette!= null&& InspectCassette.waferNum ==cassetteInfo .waferNum )
                    //{
                    //    System.Windows.Forms.MessageBox.Show(cassetteInfo.CassetID + "处于检测流程中,无法进行信息更新");
                    //    return false;
                    //}

                    string fileDir = aimDir + "\\" + cassetteInfo.CassetID + "$" + cassetteInfo.WorkStation + "\\";
                    if (!Directory.Exists(fileDir))
                    {
                        Directory.CreateDirectory(fileDir);
                    }
                    string headText = cassetteInfo.ReadData[0];
                    using (StreamWriter fileWriter = new StreamWriter(fileDir + "\\" + "ResultColFile.csv", false, Encoding.Default))
                    {
                        fileWriter.WriteLine(headText);
                        //第一行都是标题
                        for (int i = 1; i < cassetteInfo.ReadData.Count; i++)
                        {

                            fileWriter.WriteLine(cassetteInfo.ReadData[i]);

                        }
                        fileWriter.Flush();
                        fileWriter.Close();
                    }
                    return true;
                }
                else
                {
                    Log.Error(cassetteInfo.CassetID + "未知料框,无法进行信息更新");
                    return false;
                }
            }
            catch (Exception)
            {

                return false;
            }
        }
        /// <summary>
        /// 获取流程中的料片,用于流程复位
        /// </summary>
        /// <returns></returns>
        public bool GetProcessWafers(out List<WaferInfo> waferInfos)
        {
            waferInfos = new List<WaferInfo>();
            try
            {

                foreach (CassetteInfo item in caseetees)
                {
                    foreach (WaferInfo wafer in item.Wafers)
                    {
                        if ((int)wafer.statue >= (int)WaferStatueEnum.Processing)
                        {
                            waferInfos.Add(wafer);
                        }
                    }
                }
                if (waferInfos.Count > 2)
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        /// <summary>
        /// 判断料框里对应料层有无料片
        /// </summary>
        /// <param name="cassetNo"></param>
        /// <param name="layNo"></param>
        /// <returns></returns>
        public RobotRunJudgeState IsCassetLayNoExitWafer(int cassetNo, int layNo)
        {
            CassetteInfo cassetteInfo = caseetees.Find(s => s.CasseteeNo.Equals(cassetNo));
            if (cassetteInfo != null)
            {
                WaferInfo waferInfo = cassetteInfo.Wafers.FirstOrDefault(s => s.LayerNo.Equals(layNo));
                if (waferInfo != null)
                {
                    if (waferInfo.IsCheck)
                    {
                        return RobotRunJudgeState.料层有料;
                    }
                    else
                    {
                        return RobotRunJudgeState.料层无料;
                    }
                }
                else
                {
                    return RobotRunJudgeState.料层对象未找到;
                }
            }
            else
            {
                return RobotRunJudgeState.料框对象未找到;
            }

        }

        public bool InitProcess()
        {
            try
            {
                if (A_InspectCassetteRemove != null)
                {
                    A_InspectCassetteRemove(-99);
                }
                InspectCassettes.Clear();

                foreach (CassetteInfo item in caseetees)
                {
                    item.IsScan = false;
                    item.IsWorking = false;
                    item.InitWafers();
                    Set_IOState(item.mCassetStateMes.CassetLock, false);
                }
                InspectCassette = null;

                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 获取指定料盒的工站信息
        /// </summary>
        /// <returns></returns>
        public bool GetCassetStation(int casssetIndex, out string stationName)
        {
            stationName = "";
            try
            {
                CassetteInfo cassetteInfo = caseetees.Find(s => s.CasseteeNo == casssetIndex);
                if (cassetteInfo != null)
                {
                    WaferInfo waferInfo = cassetteInfo.Wafers.FirstOrDefault(s => s.IsInspect == true);
                    if (waferInfo != null)
                    {
                        stationName = waferInfo.WorkStation;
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
            catch (Exception ex)
            {
                Log.Error("获取指定料盒站点名称信息异常:" + casssetIndex);
                Log.Exception(ex);
                return false;
            }
        }

        public CassetteInfo GetCasset(string cassetName)
        {
            return caseetees.FirstOrDefault(s => s.CassetName == cassetName);
        }
        #endregion

        public void DisposeData()
        {
            if (t_CassetStateListen != null && token != null)
            {
                token.Cancel();
                t_CassetStateListen.Wait();
                Thread.Sleep(1000);
                t_CassetStateListen.Dispose();
            }
        }




        List<string> layerNos = new List<string>();
        /// <summary>
        /// 总检测料框
        /// </summary>
        public bool StartSetWarferinfo(string recipe, string cassetID, List<string> cassetIDs, string station, int waferSize, int port, string opid, List<string> layerNo, List<string> waferID,
             bool activeEroMap = false, bool returnAligner = false, double alignAngle = 0, bool CassetteSetWaferID = false)
        {
            layerNos = layerNo;
            CassetteInfo cassetteInfo = caseetees.FirstOrDefault(s => s.CasseteeNo.Equals(port));
            try
            {
                cassetteInfo.InitWafers();
                cassetteInfo.CassetID = cassetID;
                cassetteInfo.WorkStation = station;
                cassetteInfo.CassetSize = waferSize;
                cassetteInfo.LotIDs.Clear();
                cassetteInfo.OperatorID = opid;
                foreach (var item in cassetIDs)
                {
                    cassetteInfo.LotIDs.Add(item);
                }
                cassetteInfo.JudgeWaferNum = true;//手动加入不进行料片数目的判断


                foreach (var item in cassetteInfo.Wafers)
                {
                    item.Recipe = recipe;
                    item.WaferSize = waferSize;
                    item.CasseterID = cassetID;
                    if (layerNo.Contains("0"))
                    {
                        item.IsInspect = true;
                        int number;
                        if (int.TryParse(item.WaferID, out number))
                        {
                            if (number < 10)
                                item.WaferID = cassetID + "-0" + item.WaferID;
                            else
                                item.WaferID = cassetID + "-" + item.WaferID;
                        }
                    }
                    else
                    {
                        if (layerNo.Contains(item.LayerNo.ToString()))
                        {
                            item.IsInspect = true;
                            item.WaferID = waferID[layerNo.FindIndex(x => x == item.LayerNo.ToString())];
                        }
                    }

                    item.IsScanCodeError = true;
                    item.IsFindWaferAngleSuccessful = true;
                    item.WorkStation = station;
                    item.ActiveErosionMap = activeEroMap;
                    if (returnAligner)
                    {
                        item.ReturnProcessAlign = true;
                        item.AlignAngle = alignAngle;
                    }
                    item.ReturnProcessAlignWorking = false;
                }
                cassetteInfo.HaveSetCassetWaferMes = true;
                caseetees[Convert.ToInt16(port) - 1] = cassetteInfo;
                A_StartCasset(cassetteInfo);
                Log.Info("设置料盒信息成功！");
            }
            catch (Exception e)
            {
                return false;
            }
            return true;
        }



        public bool StartCarrierToInspect(string LotID, int port, string aimDir, string station)
        {
            station = "Null";
            if (InspectCassettes.FirstOrDefault(s => s.CasseteeNo.Equals(port)) != null)
            {
                Log.Error("料框" + port + "正在检测队列中，不可重复加入");
                return false;
            }
            CassetteInfo cassetteInfo = caseetees.FirstOrDefault(s => s.CasseteeNo.Equals(port));

            if (cassetteInfo != null)
            {
                station = cassetteInfo.WorkStation;
                if (cassetteInfo.CassetID == LotID)
                {
                    if (A_AddCassetToProcess != null)
                    {
                        if (A_AddCassetToProcess(cassetteInfo, false))
                        {
                            WriteShowCassetData(LotID, port, aimDir);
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
                else
                {
                    Log.Error("料框" + port + "批次ID不正确" + LotID + "未匹配，远程START失败！");
                    return false;
                }
            }
            else
            {
                return false;
            }

        }

    }




    public class WaitCasset
    {
        public WaitCasset(string carrierid, string port, string waferSize, string recipeName)
        {
            CarrierID = carrierid;
            Port = port;
            WaferSize = waferSize;
            RecipeName = recipeName;
        }
        public string CarrierID { get; set; }

        public string Port { get; set; }

        public string WaferSize { get; set; }
        public string RecipeName { get; set; }
        public bool IsJudge { get; set; } = false;
    }
    public class ReciveWaferMes
    {
        public ReciveWaferMes(int layNo, string waferID)
        {
            LayNo = layNo;
            WaferID = waferID;
        }
        public int LayNo { get; set; }
        public string WaferID { get; set; }

    }

    /// <summary>
    /// 料框对象
    /// </summary>
    public class CassetteInfo : INotifyPropertyChanged
    {
        public CassetteInfo(string cassetName, int waferNum)
        {
            this.CassetName = cassetName;
            this.waferNum = waferNum;
            for (int i = 0; i < waferNum; i++)
            {

                Wafers.Add(new WaferInfo()
                {
                    LayerNo = waferNum - i,
                    statue = WaferStatueEnum.NULL,
                    WaferID = (waferNum - i).ToString() + "层"
                });
            }
        }
        /// <summary>
        /// 通知准备好
        /// </summary>
        public Action<int, string, string> A_GetReady;
        /// <summary>
        /// 通知重置
        /// </summary>
        public Action A_Reset;

        public BindingList<string> ReadData = new BindingList<string>();

        public BindingList<WaferInfo> Wafers = new BindingList<WaferInfo>();


        /// <summary>
        /// 当流程中设置需要判断料片数目时,手动跑料时将其置False将不进行判断
        /// </summary>
        public bool JudgeWaferNum { get; set; } = true;

        public bool HaveSetCassetWaferMes { get; set; } = false;

        public int waferNum { set; get; }

        public string CassetID { set; get; } = "DefaultCasset";

        public int CassetSize { set; get; }

        public string CassetName { set; get; }

        public string WorkStation { get; set; } = "AOI";
        /// <summary>
        /// 批次ID集合
        /// </summary>
        public List<string> LotIDs { get; set; } = new List<string>();

        bool cassetOn = false;
        /// <summary>
        /// 料盒是否就位状态    
        /// </summary>
        public bool CassetOn
        {
            get { return cassetOn; }
            set { cassetOn = value; OnPropertyChange(); }
        }
        string cassetIOstate = string.Empty;
        public string CassetIOstate
        {
            get { return cassetIOstate; }
            set { cassetIOstate = value; OnPropertyChange(); }
        }

        public CassetStateMes mCassetStateMes { get; set; }
        public CassetStateMes.StateIO mStateIO { get; set; }


        private string operatorID;
        public string OperatorID
        {
            set
            {
                operatorID = value;
                foreach (WaferInfo item in Wafers)
                {
                    item.OPID = value;

                }
            }
            get { return operatorID; }

        }


        int casseteeNo = 0;

        public int CasseteeNo
        {
            set
            {
                casseteeNo = value;
                foreach (var item in Wafers)
                {
                    item.StationNo = value;
                }
            }
            get
            {
                return casseteeNo;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        bool isScan = false;
        /// <summary>
        /// 是否经过扫描
        /// </summary>
        public bool IsScan { set { isScan = value; } get { return isScan; } }
        /// <summary>
        /// 是否加工完成
        /// </summary>
        public bool IsWorking { get; set; }
        /// <summary>
        /// 返回有料，并且选中的料片
        /// </summary>
        /// <returns></returns>
        public WaferInfo GetNextWafer()
        {
            WaferInfo wafer = Wafers.LastOrDefault(s => s.statue == WaferStatueEnum.UnProcess && s.IsCheck == true && s.IsInspect == true);
            if (wafer == null)
            {
                return null;//没有片子了
            }
            else
            {
                return wafer;
            }
        }
        public void SetCassetInfo(string recipe, string cassetID, List<string> cassetIDs, string station, int waferSize,
            bool activeEroMap, bool returnAligner = false, double alignAngle = 0, bool CassetteSetWaferID = false)
        {
            CassetID = cassetID;
            WorkStation = station;
            CassetSize = waferSize;
            LotIDs.Clear();
            InitWafers();
            foreach (var item in cassetIDs)
            {
                LotIDs.Add(item);
            }

            JudgeWaferNum = false;//手动加入不进行料片数目的判断


            foreach (var item in Wafers)
            {
                item.Recipe = recipe;
                item.WaferSize = waferSize;
                item.CasseterID = cassetID;
                item.IsInspect = true;
                item.IsScanCodeError = false;
                item.IsFindWaferAngleSuccessful = true;
                item.WorkStation = station;
                item.ActiveErosionMap = activeEroMap;
                if (returnAligner)
                {
                    item.ReturnProcessAlign = true;
                    item.AlignAngle = alignAngle;
                }
                if (CassetteSetWaferID)
                {
                    int number;
                    if (int.TryParse(item.WaferID, out number))
                    {
                        if (number < 10)
                            item.WaferID = cassetID + "-0" + item.WaferID;
                        else
                            item.WaferID = cassetID + "-" + item.WaferID;
                    }
                    else
                    {

                    }
                }

                item.ReturnProcessAlignWorking = false;
            }
            HaveSetCassetWaferMes = true;
        }
        public void InitWafers()
        {
            foreach (WaferInfo item in Wafers)
            {
                item.Recipe = string.Empty;
                item.IsInspect = false;
                item.IsCheck = false;
                item.Recipe = string.Empty;
                item.WaferID = item.LayerNo.ToString()/* + "层*/;
                item.FileLaserID = "";
                item.WaferName = "";
                item.FileLaserID = "";
                item.IsAlign = false;
                item.RobotType = -1;
                item.WaferSize = 0;
                item.CasseterID = "DefaultCasset";
                item.Result = "";
                item.JudgeMes = "";
                item.WorkStation = "AOI";
                item.IsScanCodeError = false;
                item.IsFindWaferAngleSuccessful = true;
                item.ErrorMes.Clear();
                item.StartWorkTime = DateTime.Parse("00:00:00");
                item.EndWorkTime = DateTime.Parse("00:00:00");
                item.ActiveErosionMap = false;
                item.ReturnProcessAlign = false;
                item.ReturnProcessAlignWorking = false;
            }
            IsWorking = false;
            IsScan = false;
            JudgeWaferNum = true;
            if (A_Reset != null)
            {
                A_Reset();
            }
        }



        void OnPropertyChange([CallerMemberName] string name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
    public class WaferInfo : INotifyPropertyChanged
    {

        public int StationNo = -1;

        bool isCheck = false;
        [DisplayName("是否选中")]
        [RefreshProperties(RefreshProperties.Repaint)]

        public bool IsCheck
        {
            set
            {
                isCheck = value;
                NotifyPropertyChanged("IsCheck");

                //如果被选中
                if (isCheck)
                {
                    statue = WaferStatueEnum.UnProcess;
                }
                else
                {
                    statue = WaferStatueEnum.NULL;
                }
                NotifyPropertyChanged("statue");

            }
            get { return isCheck; }
        }

        bool isInspect = false;
        [DisplayName("检测")]
        [RefreshProperties(RefreshProperties.Repaint)]
        public bool IsInspect
        {
            set
            {
                isInspect = value;
                NotifyPropertyChanged("IsInspect");
            }
            get { return isInspect; }
        }


        [DisplayName("层号")]
        [ReadOnly(true)]
        public int LayerNo { set; get; } = 0;

        string waferID = "";
        [DisplayName("片号")]
        public string WaferID { set { waferID = value; NotifyPropertyChanged("WaferID"); } get { return waferID; } }

        string orcID = "";
        [DisplayName("识别镭刻码")]
        public string OCRID { set { orcID = value; NotifyPropertyChanged("OCRID"); } get { return orcID; } }

        string fileLaserID = "";
        [DisplayName("文件镭刻号")]
        [ReadOnly(true)]
        public string FileLaserID { set { fileLaserID = value; NotifyPropertyChanged("FileLaserID"); } get { return fileLaserID; } }

        string waferName = "";
        [DisplayName("晶元片号")]
        [ReadOnly(true)]
        public string WaferName { set { waferName = value; NotifyPropertyChanged("WaferName"); } get { return waferName; } }

        string casseterID = "DefaultCasset";
        [DisplayName("料盒ID")]
        [ReadOnly(true)]
        public string CasseterID { set { casseterID = value; NotifyPropertyChanged("CasseterID"); } get { return casseterID; } }

        string workStation = "AOI";
        [DisplayName("站点")]
        [ReadOnly(true)]
        public string WorkStation { set { workStation = value; NotifyPropertyChanged("WorkStation"); } get { return workStation; } }
        string opID = string.Empty;
        [DisplayName("OPID")]
        [ReadOnly(true)]
        public string OPID { set { opID = value; NotifyPropertyChanged("OPID"); } get { return opID; } }
        string iCChipID = "Null";
        [DisplayName("芯片刻号")]
        [ReadOnly(true)]
        public string ICChipID { set { iCChipID = value; NotifyPropertyChanged("ICChipID"); } get { return iCChipID; } }
        string productType = "Null";
        [DisplayName("产品类型")]
        [ReadOnly(true)]
        public string ProductType { set { productType = value; NotifyPropertyChanged("productType"); } get { return productType; } }

        int robotType = -1;
        [DisplayName("机器手")]
        [ReadOnly(true)]
        public int RobotType { set { robotType = value; NotifyPropertyChanged("RobotType"); } get { return robotType; } }

        int waferSize = 0;
        [DisplayName("晶粒尺寸")]
        [ReadOnly(true)]
        public int WaferSize { set { waferSize = value; NotifyPropertyChanged("WaferSize"); } get { return waferSize; } }


        string recipe = "";
        [DisplayName("配方")]
        [ReadOnly(true)]
        public string Recipe { set { recipe = value; NotifyPropertyChanged("recipe"); } get { return recipe; } }

        string result = "";
        [DisplayName("结果")]
        [ReadOnly(true)]
        public string Result { set { result = value; NotifyPropertyChanged("Result"); } get { return result; } }

        WaferStatueEnum ws = WaferStatueEnum.NULL;
        [DisplayName("状态")]
        [ReadOnly(true)]
        public WaferStatueEnum statue { set { ws = value; NotifyPropertyChanged("statue"); } get { return ws; } }

        string judgeMes = "";
        [DisplayName("状态")]
        [ReadOnly(true)]
        public string JudgeMes { set { judgeMes = value; NotifyPropertyChanged("JudgeMes"); } get { return judgeMes; } }
        /// <summary>
        /// 开始运作时间
        /// </summary>
        DateTime startWorkTime;
        [ReadOnly(true)]
        [DisplayName("流程开始时间")]
        public DateTime StartWorkTime { get { return startWorkTime; } set { startWorkTime = value; NotifyPropertyChanged("StartWorkTime"); } }
        /// <summary>
        /// 结束运行时间
        /// </summary>
        DateTime endWorkTime;
        [ReadOnly(true)]
        [DisplayName("流程结束时间")]
        public DateTime EndWorkTime { get { return endWorkTime; } set { endWorkTime = value; NotifyPropertyChanged("EndWorkTime"); } }


        bool activeErosionMap = false;
        [ReadOnly(true)]
        [DisplayName("启用结果内缩")]
        public bool ActiveErosionMap { get { return activeErosionMap; } set { activeErosionMap = value; NotifyPropertyChanged("ActiveErosionMap"); } }

        bool isAlign = false;
        [DisplayName("量测")]
        [RefreshProperties(RefreshProperties.Repaint)]
        public bool IsAlign
        {
            set
            {
                isAlign = value;
                NotifyPropertyChanged("IsAlign");
            }
            get { return isAlign; }
        }


        /// <summary>
        /// 料号
        /// </summary>
        /// <returns></returns>
        public string DeviceNameID = "";
        #region 流程料片工位状态
        /// <summary>
        /// 预准转正是否失败
        /// </summary>
        public bool IsFindWaferAngleSuccessful = true;
        /// <summary>
        /// 扫码是否失败
        /// </summary>
        public bool IsScanCodeError = false;

        /// <summary>
        /// 料片返回时
        /// </summary>
        public bool ReturnProcessAlign = false;
        /// <summary>
        /// 料片返回时
        /// </summary>
        public bool ReturnProcessAlignWorking = false;
        public double AlignAngle = 90;

        //public WaferErrorStation GetErrorStation()
        //{
        //    if (IsScanCodeError)
        //    {
        //        return WaferErrorStation.ScanCodeStation;
        //    }
        //    return WaferErrorStation.None;
        //}
        public void SetStartWorkTime()
        {
            StartWorkTime = DateTime.Now;
        }
        public void SetEndWorkTime()
        {
            EndWorkTime = DateTime.Now;
        }
        #endregion
        /// <summary>
        /// 料片运行状态异常信息记录
        /// </summary>
        public List<string> ErrorMes = new List<string>();


        public void SetErrorMes(string mes)
        {
            ErrorMes.Add(mes);
        }
        public event PropertyChangedEventHandler PropertyChanged;

        private void NotifyPropertyChanged(string propertyName = "")
        {
            try
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
            catch (Exception ex)
            {

            }
        }
    }


    public enum WaferStatueEnum
    {
        NULL,
        UnProcess,
        ScanNG,
        运动异常,
        //枚举值与顺序不可以进行改动，与机器手运行逻辑有关
        OK,
        Processing,
        FinishProcess,

        Transfering,
        ReadyFindLine,
        FindLine,
        FinishFindLine,
        ReadyOCR,
        OCR,
        FinishOCR,
        ReadyScanCode,
        ScanCode,
        FinishScanCode,
        ReadyPrescanPlat,
        PrescanPlat,
        FinishPrescanPlat,
        ReadyProcess,
        WaitProcess,

    }
}
