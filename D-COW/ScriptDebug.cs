using System;
using System.Text;
using DScriptPlus;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using D_AOISystem;
using MainFlow;

public class ScriptTextcs
{
    public Auto auto;

    public Machine mc;

    public ScriptOutPut outShow;

    public Command cmd;//机械手命令对象

    public Station stat;//料框管理对象

    public WaferInfo waferUp;//上手料片信息

    public WaferInfo waferDown;//下手料片信息

    public WaferInfo waferFindLine;//寻边料

    public WaferInfo waferOCR;//OCR识别料

    public WaferInfo waferScanCode;//扫码枪料

    public WaferInfo waferReadyInspect;//准备检测的料

    public WaferInfo waferWaitInspect;//等待检测的料

    public WaferInfo waferInspecting;//正在载台检测中的料

    public WaferInfo waferFinishInspect;//检测完成的料

    public CassetteInfo CurInspectCass;//当前检测的料框

    bool isClearing = false;//清料

    bool AllowCatch = true;//机器手可否取料标志


    bool AllowUpRobotCatch = true;//上手臂可否取料
    bool AllowDownRobotCatch = true;//下手臂可否取料


    int layer = 1;

    int delayTime = 40;

    bool IsCallCassetteEmpty;//判断是否通知料盒已经空

    string CurRobotRecipeName = "";//当前的机械手配方名称

    //public void start()
    //{
    //    ResetBoolWithOut(auto.CurrentStep);
    //    //outShow.Print("当前步号："+auto.CurrentStep.ToString());
    //    Thread.Sleep(delayTime);
    //    switch (auto.CurrentStep)
    //    {
    //        case 10000://暂停
    //            {
    //                break;
    //            }
    //        case 0://空步
    //            {
    //                break;
    //            }
    //        case 1://机械手回零
    //            {
    //                if (auto.tripUp[1].TrigAppaly())
    //                {
    //                    cmd.ORG();
    //                    auto.NextStep = 2;
    //                    //mc.AutoStepLog(1,"机械手回零");
    //                }
    //                break;
    //            }
    //        case 2://等待通讯
    //            {
    //                auto.Wait(cmd.IsFinish);

    //                if (cmd.IsOK())
    //                {

    //                    if (mc.hw.systemParam.HansAligner)
    //                    {
    //                        auto.NextStep = 3;//回零寻边器
    //                    }
    //                    else
    //                    {
    //                        auto.NextStep = 8;//回零成功 
    //                    }

    //                }
    //                else
    //                {
    //                    auto.NextStep = 0;//回零超时
    //                }
    //                break;
    //            }
    //        case 3://Hans寻边器回零
    //            {
    //                if (auto.tripUp[3].TrigAppaly())
    //                {
    //                    cmd.YORG(4); //四六寸回零方式不同，需要进行切换先默认4寸               
    //                    auto.NextStep = 4;
    //                }
    //                break;
    //            }
    //        case 4://等待Hans寻边器回零完成
    //            {
    //                Thread.Sleep(delayTime);
    //                auto.Wait(cmd.IsFinish);

    //                if (cmd.IsOK())
    //                {
    //                    auto.NextStep = 8;//回零成功 
    //                }
    //                else
    //                {
    //                    auto.NextStep = 0;//回零超时
    //                }
    //                break;
    //            }
    //        case 8://初始化完成
    //            {

    //                auto.NextStep = 9;

    //                waferUp = null;//上手料片信息

    //                waferDown = null;//下手料片信息

    //                waferFindLine = null;//寻边料

    //                waferOCR = null;//OCR识别料

    //                waferScanCode = null;

    //                waferReadyInspect = null;//准备检测的料

    //                waferWaitInspect = null;//等待检测的料

    //                waferInspecting = null;//正在载台检测中的料
    //                waferFinishInspect = null;//检测完成的料
    //                IsCallCassetteEmpty = false;
    //                CurInspectCass = null;
    //                auto.fc.isInit = true;
    //                //mc.AutoStepLog(8,"脚本初始化");
    //                break;
    //            }
    //        case 9://等待
    //            {
    //                layer = 1;
    //                Thread.Sleep(delayTime);
    //                break;
    //            }
    //        case 10://程序启动,停止位
    //            {
    //                Thread.Sleep(500);
    //                auto.NextStep = 12;//执行流程
    //                break;
    //            }
    //        case 12://程序启动
    //            {
    //                Thread.Sleep(delayTime);

    //                if (mc.IsAllowRobotRun())//添加载台到位判定
    //                {
    //                    waferUp = null;//上手料片信息
    //                    waferDown = null;//下手料片信息
    //                    waferFindLine = null;//寻边料
    //                    waferOCR = null;//OCR识别料
    //                    waferScanCode = null;//扫码枪料
    //                    waferReadyInspect = null;//准备检测的料
    //                    waferWaitInspect = null;//等待检测的料
    //                    waferInspecting = null;//正在载台检测中的料
    //                    waferFinishInspect = null;//检测完成的料
    //                    CurInspectCass = null;//检测料框
    //                    IsCallCassetteEmpty = false;//是否已经通知没有待检测料框

    //                    auto.NextStep = 80;//判断手臂状态
    //                }
    //                else
    //                {
    //                    auto.NextStep = 10;
    //                }

    //                break;
    //            }
    //        case 16://等待上手臂料框取料完成
    //            {
    //                auto.Wait(cmd.IsFinish);
    //                if (cmd.IsOK())
    //                {
    //                    waferUp.statue = WaferStatueEnum.Transfering;
    //                    auto.NextStep = 80;//取完载台料片，判断可否放料  
    //                }
    //                else
    //                {
    //                    if (mc.hw.stationParam.mPutWaferErrorFuction == StationParam.PutWaferErrorFuction.流程正常运行)
    //                    {
    //                        waferUp.statue = WaferStatueEnum.运动异常;
    //                        waferUp.JudgeMes = "上手臂取料失败";
    //                        waferUp = null;
    //                        auto.NextStep = 80;
    //                    }
    //                }
    //                break;
    //            }
    //        case 17://等待下手臂料框取料完成
    //            {
    //                auto.Wait(cmd.IsFinish);
    //                if (cmd.IsOK())
    //                {
    //                    waferDown.statue = WaferStatueEnum.Transfering;
    //                    auto.NextStep = 80;//取完载台料片，判断可否放料  

    //                }
    //                else
    //                {
    //                    if (mc.hw.stationParam.mPutWaferErrorFuction == StationParam.PutWaferErrorFuction.流程正常运行)
    //                    {
    //                        waferDown.statue = WaferStatueEnum.运动异常;
    //                        waferDown.JudgeMes = "下手臂取料失败";
    //                        waferDown = null;
    //                        auto.NextStep = 80;
    //                    }
    //                }
    //                break;
    //            }
    //        case 18://等待上手臂料框放料完成
    //            {
    //                auto.Wait(cmd.IsFinish);
    //                if (cmd.IsOK())
    //                {
    //                    waferFinishInspect.statue = WaferStatueEnum.OK;
    //                    waferFinishInspect = null;
    //                    waferUp = null;
    //                    auto.NextStep = 80;//取完载台料片，判断可否放料

    //                }
    //                break;
    //            }
    //        case 19://等待下手臂料框放料完成
    //            {
    //                auto.Wait(cmd.IsFinish);
    //                if (cmd.IsOK())
    //                {

    //                    waferFinishInspect.statue = WaferStatueEnum.OK;
    //                    waferFinishInspect = null;
    //                    waferDown = null;
    //                    auto.NextStep = 80;//取完载台料片，判断可否放料

    //                }
    //                break;
    //            }
    //        case 21://等待载台放料
    //            {
    //                auto.Wait(cmd.IsFinish);
    //                if (cmd.IsOK())
    //                {
    //                    auto.NextStep = 80;//取完载台料片，判断可否放料
    //                }
    //                break;
    //            }
    //        case 25://到寻边器点位
    //            {
    //                auto.Wait(cmd.IsFinish);
    //                if (cmd.IsOK())
    //                {
    //                    if (cmd.PUT(8, 1, waferFindLine.RobotType, waferFindLine.WaferSize))
    //                    {
    //                        auto.NextStep = 26;
    //                    }
    //                    else
    //                    {
    //                        mc.ProcessError("寻边器放料指令执行失败");
    //                    }
    //                }
    //                break;
    //            }
    //        case 26://寻边
    //            {
    //                auto.Wait(cmd.IsFinish);
    //                if (cmd.IsOK())
    //                {
    //                    waferFindLine.statue = WaferStatueEnum.FindLine;
    //                    mc.OffLineAlign(false, waferFindLine, 0);
    //                    auto.NextStep = 27;
    //                }
    //                break;
    //            }
    //        case 27://等待寻边完成
    //            {
    //                if (mc.isAlignFinish)
    //                {
    //                    if (cmd.GET(8, 1, waferFindLine.RobotType, waferFindLine.WaferSize))
    //                    {
    //                        auto.NextStep = 28;
    //                    }
    //                    else
    //                    {
    //                        mc.ProcessError("寻边器取料指令执行失败");
    //                    }
    //                }
    //                break;
    //            }
    //        case 28://等待取寻边器料
    //            {
    //                auto.Wait(cmd.IsFinish);
    //                if (cmd.IsOK())
    //                {
    //                    waferFindLine.statue = WaferStatueEnum.FinishFindLine;
    //                    waferFindLine = null;
    //                    auto.NextStep = 70;
    //                }
    //                break;
    //            }
    //        case 30://到OCR点位
    //            {
    //                auto.Wait(cmd.IsFinish);
    //                if (cmd.IsOK())
    //                {
    //                    int sizeType;
    //                    if (waferOCR.WaferSize == 4)
    //                    {
    //                        sizeType = 1;
    //                    }
    //                    else
    //                    {
    //                        sizeType = 2;
    //                    }
    //                    cmd.ROTATE(waferOCR.RobotType, sizeType);
    //                    auto.NextStep = 31;
    //                }
    //                break;
    //            }
    //        case 31://OCR
    //            {
    //                auto.Wait(cmd.IsFinish);
    //                if (cmd.IsOK())
    //                {
    //                    waferOCR.statue = WaferStatueEnum.OCR;
    //                    mc.OffLineOCR(false, waferOCR);
    //                    auto.NextStep = 32;
    //                }
    //                break;
    //            }
    //        case 32://等待OCR完成
    //            {
    //                if (mc.isOCRFinish)
    //                {
    //                    waferOCR.statue = WaferStatueEnum.FinishOCR;
    //                    waferOCR = null;
    //                    auto.NextStep = 70;
    //                }
    //                break;
    //            }
    //        case 50://到扫码枪位置
    //            {
    //                auto.Wait(cmd.IsFinish);
    //                if (cmd.IsOK())
    //                {
    //                    int sizeType;
    //                    if (waferScanCode.WaferSize == 4)
    //                    {
    //                        sizeType = 1;
    //                    }
    //                    else
    //                    {
    //                        sizeType = 2;
    //                    }
    //                    if (mc.hw.stationParam.ScanCodeInPlat)
    //                    {
    //                        int state = mc.GetWaferPlatState();
    //                        if (state != 2)
    //                        {
    //                            if (state != 1)
    //                            {
    //                                if (cmd.PUT(8, 1, waferScanCode.RobotType, waferScanCode.WaferSize))
    //                                {
    //                                    auto.NextStep = 51;
    //                                }
    //                                else
    //                                {
    //                                    mc.ProcessError("预准平台放料指令执行失败");
    //                                }
    //                            }
    //                            else
    //                            {
    //                                mc.ProcessPause("预准平台上判断有片,流程暂停");
    //                            }
    //                        }
    //                        else
    //                        {
    //                            mc.ProcessPause("预准平台上判断料片异常,流程暂停");
    //                        }
    //                    }
    //                    else
    //                    {
    //                        cmd.ROTATE(waferScanCode.RobotType, sizeType);
    //                        auto.NextStep = 51;
    //                    }
    //                }
    //                break;
    //            }
    //        case 51://扫码
    //            {
    //                auto.Wait(cmd.IsFinish);
    //                if (cmd.IsOK())
    //                {
    //                    waferScanCode.statue = WaferStatueEnum.ScanCode;
    //                    mc.OffLineScanerWork(waferScanCode);
    //                    auto.NextStep = 52;
    //                }
    //                break;
    //            }
    //        case 52://等待扫码完成
    //            {
    //                if (mc.isScanCodeFinish)
    //                {
    //                    if (mc.hw.stationParam.ScanCodeInPlat)
    //                    {
    //                        if (cmd.GET(8, 1, waferScanCode.RobotType, waferScanCode.WaferSize))
    //                        {
    //                            auto.NextStep = 53;
    //                        }
    //                        else
    //                        {
    //                            mc.ProcessError("预准平台取料指令执行失败");
    //                        }
    //                    }
    //                    else
    //                    {
    //                        if (waferScanCode.IsScanCodeError)
    //                        {
    //                            waferScanCode.statue = WaferStatueEnum.FinishProcess;
    //                        }
    //                        else
    //                        {
    //                            waferScanCode.statue = WaferStatueEnum.FinishScanCode;
    //                        }
    //                        waferScanCode = null;
    //                        auto.NextStep = 70;
    //                    }
    //                }
    //                break;
    //            }
    //        case 53://等待取预准平台料
    //            {
    //                auto.Wait(cmd.IsFinish);
    //                if (cmd.IsOK())
    //                {
    //                    if (waferScanCode.IsScanCodeError)
    //                    {
    //                        waferScanCode.statue = WaferStatueEnum.FinishProcess;
    //                    }
    //                    else
    //                    {
    //                        waferScanCode.statue = WaferStatueEnum.FinishScanCode;
    //                    }
    //                    waferScanCode = null;
    //                    auto.NextStep = 70;
    //                }
    //                break;
    //            }
    //        case 35://到载台取料准备位
    //            {
    //                auto.Wait(cmd.IsFinish);
    //                if (cmd.IsOK())
    //                {
    //                    if (waferReadyInspect.RobotType == 1)
    //                    {
    //                        cmd.GRDY(9, 1, 2);
    //                    }
    //                    else
    //                    {
    //                        cmd.GRDY(9, 1, 1);
    //                    }
    //                    auto.NextStep = 36;
    //                }
    //                break;
    //            }
    //        case 36://等待载台取料准备位
    //            {
    //                auto.Wait(cmd.IsFinish);
    //                if (cmd.IsOK())
    //                {
    //                    waferReadyInspect.statue = WaferStatueEnum.WaitProcess;
    //                    waferReadyInspect = null;
    //                    auto.NextStep = 70;
    //                }
    //                break;
    //            }
    //        case 37://载台放料
    //            {
    //                auto.Wait(cmd.IsFinish);
    //                if (cmd.IsOK())
    //                {
    //                    if (cmd.PUT(9, 1, waferWaitInspect.RobotType, waferWaitInspect.WaferSize))
    //                    {
    //                        auto.NextStep = 38;
    //                    }
    //                    else
    //                    {
    //                        mc.ProcessError("载台放料指令执行失败");
    //                    }
    //                }
    //                break;
    //            }
    //        case 38://等待载台放料
    //            {
    //                auto.Wait(cmd.IsFinish);
    //                if (cmd.IsOK())
    //                {
    //                    waferWaitInspect.statue = WaferStatueEnum.Processing;
    //                    waferInspecting = waferWaitInspect;
    //                    waferWaitInspect = null;

    //                    mc.OffLineTest(false, waferInspecting, 2);//去进行检测fangfa
    //                    auto.NextStep = 70;
    //                }
    //                break;
    //            }
    //        case 39://载台取料
    //            {
    //                auto.Wait(cmd.IsFinish);
    //                if (cmd.IsOK())
    //                {
    //                    if (cmd.GET(9, 1, waferInspecting.RobotType, waferInspecting.WaferSize))//取载台片
    //                    {
    //                        auto.NextStep = 40;
    //                    }
    //                    else
    //                    {
    //                        mc.ProcessError("载台取料指令执行失败");
    //                    }
    //                }
    //                break;
    //            }
    //        case 40://等待载台取料
    //            {
    //                auto.Wait(cmd.IsFinish);
    //                if (cmd.IsOK())
    //                {
    //                    waferInspecting.statue = WaferStatueEnum.FinishProcess;
    //                    waferFinishInspect = waferInspecting;
    //                    waferInspecting = null;
    //                    auto.NextStep = 70;
    //                    if (mc.AutoRunPauseFlag())//判断主程序有无触发暂停
    //                    {
    //                        mc.ProcessPause("流程触发暂停");
    //                        Thread.Sleep(1000);
    //                        mc.AutoRunPauseFinish();
    //                        Thread.Sleep(1000);
    //                    }
    //                }
    //                break;
    //            }
    //        case 70://判断料片状态
    //            {
    //                auto.Wait(cmd.IsFinish);
    //                outShow.Print("进行料片判断");
    //                if ((waferUp == null && AllowUpRobotCatch) && (waferDown == null && AllowDownRobotCatch))    //两个都是空
    //                {
    //                    if (AllowCatch)
    //                    {
    //                        auto.NextStep = 80;//判断手臂
    //                    }
    //                    else
    //                    {
    //                        auto.NextStep = 81;//等待新料框
    //                    }
    //                }
    //                WaferInfo waferTran = null;
    //                if (waferUp == null || waferDown == null)//其中一个是空的
    //                {
    //                    if (waferUp != null)
    //                    {
    //                        waferTran = waferUp;
    //                    }
    //                    else if (waferDown != null)
    //                    {
    //                        waferTran = waferDown;
    //                    }

    //                }
    //                else
    //                {
    //                    if ((int)waferUp.statue >= (int)waferDown.statue)
    //                    {
    //                        waferTran = waferUp;
    //                    }
    //                    else
    //                    {
    //                        waferTran = waferDown;
    //                    }
    //                }
    //                outShow.Print("手臂" + waferTran.RobotType.ToString() + ":" + waferTran.statue.ToString());
    //                switch (waferTran.statue)
    //                {
    //                    case WaferStatueEnum.Transfering:
    //                        {
    //                            if (mc.hw.stationParam.FindLineMode)
    //                            {
    //                                //手臂料放寻边器
    //                                waferTran.statue = WaferStatueEnum.ReadyFindLine;
    //                            }
    //                            else
    //                            {
    //                                if (mc.GetRecipeOCRMode(waferTran.Recipe))
    //                                {
    //                                    //手臂料放OCR点位
    //                                    waferTran.statue = WaferStatueEnum.ReadyOCR;
    //                                }
    //                                else
    //                                {
    //                                    if (mc.hw.stationParam.ScanCodeMode)
    //                                    {
    //                                        waferTran.statue = WaferStatueEnum.ReadyScanCode;
    //                                    }
    //                                    else
    //                                    {
    //                                        //手臂放载台
    //                                        waferTran.statue = WaferStatueEnum.ReadyProcess;
    //                                    }
    //                                }
    //                            }
    //                            auto.NextStep = 71;
    //                            break;
    //                        }
    //                    case WaferStatueEnum.ReadyFindLine:
    //                        {
    //                            waferFindLine = waferTran;
    //                            auto.NextStep = 25;
    //                            break;
    //                        }
    //                    case WaferStatueEnum.FinishFindLine:
    //                        {
    //                            if (mc.GetRecipeOCRMode(waferTran.Recipe))
    //                            {
    //                                //手臂料放OCR点位
    //                                waferTran.statue = WaferStatueEnum.ReadyOCR;
    //                            }
    //                            else
    //                            {
    //                                if (mc.hw.stationParam.ScanCodeMode)
    //                                {
    //                                    waferTran.statue = WaferStatueEnum.ReadyScanCode;
    //                                }
    //                                else
    //                                {
    //                                    //手臂放载台
    //                                    waferTran.statue = WaferStatueEnum.ReadyProcess;
    //                                }
    //                            }
    //                            auto.NextStep = 71;
    //                            break;
    //                        }
    //                    case WaferStatueEnum.ReadyOCR:
    //                        {
    //                            waferOCR = waferTran;
    //                            auto.NextStep = 30;
    //                            break;
    //                        }
    //                    case WaferStatueEnum.FinishOCR:
    //                        {
    //                            waferTran.statue = WaferStatueEnum.ReadyProcess;
    //                            auto.NextStep = 71;
    //                            break;
    //                        }
    //                    case WaferStatueEnum.ReadyScanCode:
    //                        {
    //                            waferScanCode = waferTran;
    //                            auto.NextStep = 50;
    //                            break;
    //                        }
    //                    case WaferStatueEnum.FinishScanCode:
    //                        {
    //                            waferTran.statue = WaferStatueEnum.ReadyProcess;
    //                            auto.NextStep = 71;
    //                            break;
    //                        }
    //                    case WaferStatueEnum.ReadyProcess:
    //                        {
    //                            waferReadyInspect = waferTran;
    //                            auto.NextStep = 35;//到检测准备位
    //                            break;
    //                        }
    //                    case WaferStatueEnum.WaitProcess:
    //                        {
    //                            waferWaitInspect = waferTran;
    //                            auto.NextStep = 75;//准备检测
    //                            break;
    //                        }
    //                    case WaferStatueEnum.FinishProcess:
    //                        {
    //                            waferFinishInspect = waferTran;
    //                            if (cmd.PUT(waferFinishInspect.StationNo, waferFinishInspect.LayerNo, waferFinishInspect.RobotType, waferFinishInspect.WaferSize))
    //                            {
    //                                if (waferFinishInspect.RobotType == 1)
    //                                {
    //                                    auto.NextStep = 19;
    //                                }
    //                                else
    //                                {
    //                                    auto.NextStep = 18;
    //                                }
    //                                break;
    //                            }
    //                            else
    //                            {
    //                                waferFinishInspect = null;
    //                                mc.ProcessError("手臂放料回" + waferTran.StationNo + "盒" + waferTran.LayerNo + "层指令执行失败");
    //                                auto.NextStep = 71;
    //                                break;
    //                            }
    //                        }
    //                    case WaferStatueEnum.Processing:
    //                        {
    //                            auto.NextStep = 76;
    //                            break;
    //                        }
    //                }
    //                break;
    //            }
    //        case 71://料片状态过渡步
    //            {
    //                Thread.Sleep(100);
    //                auto.NextStep = 70;
    //                break;
    //            }
    //        case 72://载台状态过渡步
    //            {
    //                Thread.Sleep(100);
    //                auto.NextStep = 75;
    //                break;
    //            }
    //        case 75://判断载台状态
    //            {
    //                if (waferWaitInspect != null)
    //                {
    //                    if (mc.isScanFinish && waferInspecting == null)//判断载台是否可以放料
    //                    {
    //                        if (mc.IsPlatAllowToTakePut())
    //                        {
    //                            if (mc.IsPlatEmptyWafer())
    //                            {
    //                                outShow.Print("载台放料");
    //                                auto.NextStep = 37;//手臂载台放料
    //                                break;
    //                            }
    //                            else
    //                            {
    //                                auto.NextStep = 72;//手臂载台放料
    //                            }
    //                        }
    //                        else
    //                        {
    //                            auto.NextStep = 72;//手臂载台放料
    //                        }

    //                    }
    //                    else//还在检测中
    //                    {
    //                        auto.NextStep = 76;
    //                    }
    //                }
    //                else
    //                {
    //                    auto.NextStep = 80;//没有待检测的料
    //                }
    //                break;
    //            }

    //        case 76://等待检测
    //            {
    //                if (mc.isScanFinish && waferInspecting != null)//是否检测完成
    //                {
    //                    if (mc.IsPlatAllowToTakePut())
    //                    {
    //                        outShow.Print("检测完成,取载台料");
    //                        auto.NextStep = 39;
    //                    }
    //                }
    //                else
    //                {
    //                    if (IsCallCassetteEmpty)
    //                    {
    //                        auto.NextStep = 80;//是否已经通知过料盒空了
    //                    }
    //                    auto.NextStep = 80;
    //                }

    //                break;
    //            }
    //        case 80://判断手臂状态
    //            {
    //                auto.Wait(cmd.IsFinish);//命令完成
    //                if (CurInspectCass != null)//有可检测料框
    //                {
    //                    if (waferUp == null || waferDown == null)
    //                    {
    //                        if (AllowCatch)//允许机器手取料
    //                        {
    //                            if (waferUp == null && AllowUpRobotCatch)//上手臂无料，并且允许上手臂取料
    //                            {
    //                                outShow.Print("上手臂空闲无料");
    //                                waferUp = CurInspectCass.GetNextWafer();
    //                                if (waferUp == null)//说明该料框无料可取,去更新料框
    //                                {
    //                                    auto.NextStep = 81;
    //                                    break;
    //                                }
    //                                else
    //                                {
    //                                    int StationNo = waferUp.StationNo;
    //                                    int LayerNo = waferUp.LayerNo;
    //                                    waferUp.RobotType = 2;
    //                                    //waferUp.statue = WaferStatueEnum.Transfering;
    //                                    outShow.Print("上手臂取料:" + LayerNo.ToString() + "层");
    //                                    if (cmd.GET(StationNo, LayerNo, waferUp.RobotType, waferUp.WaferSize))//上手取片
    //                                    {
    //                                        auto.NextStep = 16;//等待上手臂取料框片
    //                                        break;
    //                                    }
    //                                    else
    //                                    {
    //                                        mc.ProcessError("手臂取料" + waferUp.StationNo + "盒" + waferUp.LayerNo + "层指令执行失败");
    //                                        waferUp = null;
    //                                        break;
    //                                    }
    //                                }
    //                            }
    //                            else if (waferDown == null && AllowDownRobotCatch)//下手臂无料，并且允许下手臂取料
    //                            {
    //                                outShow.Print("下手臂空闲无料");
    //                                waferDown = CurInspectCass.GetNextWafer();
    //                                if (waferDown == null)//说明该料框无料可取,去更新料框
    //                                {
    //                                    auto.NextStep = 81;
    //                                    break;
    //                                }
    //                                else
    //                                {
    //                                    int StationNo = waferDown.StationNo;
    //                                    int LayerNo = waferDown.LayerNo;
    //                                    waferDown.RobotType = 1;
    //                                    //waferDown.statue = WaferStatueEnum.Transfering;
    //                                    outShow.Print("下手臂取料:" + LayerNo.ToString() + "层");
    //                                    if (cmd.GET(StationNo, LayerNo, waferDown.RobotType, waferDown.WaferSize))//下手取片
    //                                    {
    //                                        auto.NextStep = 17;//等待下手臂取料框片
    //                                        outShow.Print("等待下手臂取料:" + LayerNo.ToString() + "层");
    //                                        break;
    //                                    }
    //                                    else
    //                                    {
    //                                        mc.ProcessError("手臂取料" + waferDown.StationNo + "盒" + waferDown.LayerNo + "层指令执行失败");
    //                                        waferDown = null;
    //                                        break;
    //                                    }
    //                                }
    //                            }
    //                            else
    //                            {
    //                                auto.NextStep = 70;//判断手臂料状态
    //                            }
    //                        }
    //                        else
    //                        {
    //                            auto.NextStep = 70;//判断手臂料状态
    //                        }
    //                    }
    //                    else
    //                    {
    //                        //手臂上都有料
    //                        auto.NextStep = 70;//判断手臂料状态
    //                    }
    //                }
    //                else
    //                {
    //                    auto.NextStep = 81;
    //                }
    //                break;
    //            }
    //        case 79://等待料框中间步
    //            {
    //                auto.NextStep = 81;
    //                break;
    //            }
    //        case 81://获取料框
    //            {
    //                bool isContinueCasset = false;//判断是否是继续执行，不需要扫码的料盒
    //                CurInspectCass = stat.UpdateInspectCasset(CurInspectCass, out isContinueCasset);
    //                if (CurInspectCass == null)
    //                {
    //                    if (!IsCallCassetteEmpty)
    //                    {
    //                        outShow.Print("流程中不存在检测料框,请确认流程管理");
    //                        if (waferUp == null && waferDown == null)
    //                        {
    //                            mc.ChangeWaitMode(true);
    //                            IsCallCassetteEmpty = true;

    //                        }
    //                        AllowCatch = false;
    //                        if (waferUp != null || waferDown != null)
    //                        {
    //                            auto.NextStep = 70;
    //                        }
    //                        else
    //                        {
    //                            auto.NextStep = 79;
    //                        }
    //                    }
    //                    else
    //                    {
    //                        //Thread.Sleep(3000);
    //                        auto.NextStep = 76;//查看检测是否完成
    //                    }
    //                }
    //                else
    //                {
    //                    if (IsCallCassetteEmpty)
    //                    {
    //                        mc.ChangeWaitMode(false);
    //                    }
    //                    IsCallCassetteEmpty = false;
    //                    AllowCatch = true;
    //                    if (isContinueCasset)
    //                    {
    //                        auto.NextStep = 80;//继续运行的料框，不需要进行扫描，直接取料
    //                    }
    //                    else
    //                    {
    //                        auto.NextStep = 85;//判断切换机械手配方
    //                    }
    //                }
    //                break;
    //            }
    //        case 82://扫描料框
    //            {
    //                auto.Wait(cmd.IsFinish);//命令完成
    //                if (cmd.IsOK())
    //                {
    //                    cmd.MAP(CurInspectCass.CasseteeNo);//料框扫描
    //                    auto.NextStep = 83;//获取扫描结果
    //                }
    //                break;
    //            }
    //        case 83://获取扫描结果
    //            {
    //                auto.Wait(cmd.IsFinish);//命令完成
    //                if (cmd.IsOK())
    //                {
    //                    CurInspectCass.IsScan = true;
    //                    cmd.MCD(CurInspectCass.CasseteeNo);//获取扫描结果
    //                    Thread.Sleep(200);
    //                    auto.NextStep = 84;//判断手臂状态
    //                }
    //                break;
    //            }
    //        case 84://等待获取扫描结果
    //            {
    //                auto.Wait(cmd.IsFinish);//命令完成
    //                if (cmd.IsOK())
    //                {
    //                    bool isRemoveInspectCasset = false;
    //                    if (mc.IsScanWaferNumCorrect(out isRemoveInspectCasset))
    //                    {
    //                        if (isRemoveInspectCasset)
    //                        {
    //                            CurInspectCass = null;
    //                            auto.NextStep = 80;//判断手臂状态
    //                        }
    //                        else
    //                        {
    //                            auto.NextStep = 80;//判断手臂状态
    //                        }
    //                    }
    //                }
    //                break;
    //            }
    //        case 85://获取机械手当前配方
    //            {
    //                auto.Wait(cmd.IsFinish);//命令完成
    //                if (cmd.IsOK())
    //                {
    //                    mc.GetRobotRecipeCommand();
    //                    auto.NextStep = 86;
    //                    Thread.Sleep(delayTime);
    //                }
    //                break;
    //            }
    //        case 86://判断机械手配方是否获取成功
    //            {
    //                auto.Wait(cmd.IsFinish);//命令完成
    //                if (cmd.IsOK())
    //                {
    //                    mc.GetRobotRecipe(ref CurRobotRecipeName);
    //                    Thread.Sleep(delayTime);
    //                    auto.NextStep = 87;
    //                }
    //                break;
    //            }
    //        case 87://判断是否需要切换机械手配方
    //            {
    //                auto.Wait(cmd.IsFinish);//命令完成
    //                if (cmd.IsOK())
    //                {
    //                    if (CurInspectCass != null)
    //                    {
    //                        bool isChangeRecipe = false;
    //                        if (mc.isChangeRobotRecipe(CurInspectCass, ref isChangeRecipe, ref CurRobotRecipeName))
    //                        {
    //                            if (isChangeRecipe)
    //                            {
    //                                auto.NextStep = 88;//切换机械手配方
    //                            }
    //                            else//不需要切换机械手配方
    //                            {
    //                                if (mc.hw.stationParam.ScanMode)
    //                                {
    //                                    auto.NextStep = 82;//扫描
    //                                }
    //                                else
    //                                {
    //                                    List<string> cassetName;
    //                                    int cassetNo;
    //                                    string workStation;
    //                                    stat.UpdateCassScanResult("-1", out cassetName, out cassetNo, out workStation);//-1,不扫描全检测
    //                                    mc.SetAddCassetToOutLine(cassetName, cassetNo, workStation);
    //                                    Thread.Sleep(delayTime);
    //                                    auto.NextStep = 80;
    //                                }
    //                            }
    //                        }
    //                        else
    //                        {
    //                            //获取配方名称失败,暂停
    //                            mc.ProcessError("CurInspectCass.CassetName获取配方失败");
    //                        }
    //                    }
    //                }
    //                break;
    //            }
    //        case 88://切换机械手配方
    //            {
    //                auto.Wait(cmd.IsFinish);//命令完成
    //                if (cmd.IsOK())
    //                {
    //                    if (waferUp != null || waferDown != null)
    //                    {
    //                        auto.NextStep = 70;//判断料片状态
    //                    }
    //                    else
    //                    {
    //                        cmd.WTIP(CurRobotRecipeName);  //切换机械手配方                                                                           
    //                        auto.NextStep = 89;//判断是否切换完毕 
    //                        Thread.Sleep(delayTime);
    //                    }
    //                }
    //                break;
    //            }
    //        case 89://判断切配方是否完成
    //            {
    //                auto.Wait(cmd.IsFinish);//命令完成
    //                if (cmd.IsOK())
    //                {
    //                    auto.NextStep = 82;//扫描
    //                    Thread.Sleep(delayTime);
    //                }

    //                break;
    //            }
    //    }
    //}

    public void ResetBoolWithOut(int index)
    {
        for (int i = 0; i < auto.LB.Length; i++)
        {
            if (i != index)
            {
                auto.LB[i] = false;
            }
        }
    }
}
