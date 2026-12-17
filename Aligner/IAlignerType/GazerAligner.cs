using NetWorkHelper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace Aligner
{
    public class GazerAligner : Aligner1
    {
        public GazerAligner() { }
        public GazerAligner(string name) : base(name) { }
        public enum ActionCommandCode
        {
            [Description("WAS")]
            设置Or查询当前晶圆尺寸,
            [Description("WOP")]
            设置Or查询当前校准角度,
            [Description("RD")]
            清除报错信息,
            [Description("W0")]
            系统回原,
            [Description("CS")]
            判断校准仪吸盘上是否有晶圆,
            [Description("WUC")]
            真空打开,
            [Description("WDF")]
            真空关闭,
            [Description("WN")]
            设置校准仪的晶圆校准类型,
            [Description("G17")]
            进行校准流程,
            [Description("G12")]
            移动至上料位置,
            [Description("G13")]
            移动至校准位置,
            [Description("G14")]
            移动至下料位置,

        }

        public enum ErrorCode
        {
            [Description("清除报错，取走晶圆")]
            校准失败_晶圆偏移量过大 = 1,
            [Description("清除报错。注意动作前打开真空及检查是否达到阈值")]
            真空未开启 = 2,
            [Description("清除报错，再次尝试关闭真空并取走晶圆")]
            真空未断开 = 3,
            [Description("执行复位指令")]
            开机后_未执行复位指令 = 4,
            [Description("晶圆偏移量过大，请检查")]
            校准结果超出5mm = 5,
            [Description("晶圆偏移量过大，请检查")]
            电机需要移动的位置超过限位 = 6,
            [Description("清除报错，关闭真空并取走晶圆")]
            电机复位时_有晶圆吸附 = 7,
            [Description("清除报错，重新设置波特率")]
            波特率设置失败 = 8,
            [Description("检查命令，重新设置工作模式")]
            工作模式设置错误 = 10,
            [Description("晶圆偏移量过大，为防止撞片，请检查放置晶圆动作")]
            超出传感器检测范围 = 11,
            [Description("解除急停按钮，清除报错并复位")]
            急停状态未解除_电机需复位 = 12,
            [Description("点动发生错误的轴，返回工作区间后复位")]
            电机超出硬限位_需要复位 = 14,
            [Description("检查尺寸设置并重试")]
            尺寸选择错误 = 17,
            [Description("检查IP格式并重新设置")]
            IP设置错误 = 18,
            [Description("重新校准并查询当前晶圆直径")]
            直径输出错误 = 19,
            [Description("输入范围0~360")]
            角度设置错误 = 21,
            [Description("重新设置校准仪的晶圆校准类型")]
            检测晶圆类型设置错误 = 22,
        }



        [XmlIgnore]
        AlignerParam stateAlignParam = null;

        public NetWorkHelper.TCP.ITcpClient TcpClient = new NetWorkHelper.TCP.ITcpClient();
        public string GetDescription(Enum value)
        {
            var field = value.GetType().GetField(value.ToString());
            var attribute = field?.GetCustomAttribute<DescriptionAttribute>();
            return attribute?.Description ?? value.ToString();
        }


        bool isCommunicationFinish = true;
        bool CommunicationResult = false;
        string CommunicationReciveMes = "";
        string SendCommand = "";

        Stopwatch sw_communication = new Stopwatch();

        public NetWorkHelper.TCP.ITcpClient GetTCP()
        {
            return TcpClient;
        }

        /// <summary>
        /// 同步阻塞发送指令
        /// </summary>
        /// <param name="cmd"></param>
        /// <returns></returns>
        public string SendCmdSynch(string cmd, ActionCommandCode actionCommandCode)
        {

            if (!isCommunicationFinish)
            {
                return "上一条指令未完成";
            }
            SendMes(cmd, actionCommandCode, 30000);

            //刷新等待命令完成
            while (isCommunicationFinish != true)
            {
                Thread.Sleep(100);
                if (sw_communication.ElapsedMilliseconds > 30000)
                {
                    isCommunicationFinish = true;
                    CommunicationResult = false;
                    CommunicationReciveMes = Name + "通讯超时";
                }
            }

            return CommunicationReciveMes;
        }
        public void SendMes(string msg, ActionCommandCode actionCommandCode, int overTime = 15000)
        {
            string commandCode = "";
            switch (actionCommandCode)
            {
                case ActionCommandCode.设置Or查询当前晶圆尺寸:
                    commandCode = GetDescription(actionCommandCode);
                    break;
                case ActionCommandCode.设置Or查询当前校准角度:
                    commandCode = GetDescription(actionCommandCode);
                    break;
                case ActionCommandCode.真空打开:
                    commandCode = GetDescription(actionCommandCode);
                    break;
                case ActionCommandCode.真空关闭:
                    commandCode = GetDescription(actionCommandCode);
                    break;
                case ActionCommandCode.系统回原:
                    commandCode = GetDescription(actionCommandCode);
                    break;
                case ActionCommandCode.清除报错信息:
                    commandCode = GetDescription(actionCommandCode);
                    break;
                case ActionCommandCode.判断校准仪吸盘上是否有晶圆:
                    commandCode = GetDescription(actionCommandCode);
                    break;
                case ActionCommandCode.设置校准仪的晶圆校准类型:
                    commandCode = GetDescription(actionCommandCode);
                    break;
                case ActionCommandCode.进行校准流程:
                    commandCode = GetDescription(actionCommandCode);
                    break;
                case ActionCommandCode.移动至上料位置:
                    commandCode = GetDescription(actionCommandCode);
                    break;
                default:
                    break;
            }

            try
            {
                if (TcpClient.Client != null)
                {
                    isCommunicationFinish = false;
                    CommunicationResult = false;
                    CommunicationReciveMes = "";
                    sw_communication.Restart();
                    SendCommand = "#1" + commandCode + msg;

                    TcpClient.SendData(SendCommand + "\r", Encoding.Default);
                }
                else
                {
                    Log.Error("通讯对象为空");
                    return;
                }
            }
            catch (Exception ex)
            {
                Log.Error("发送信息失败:" + SendCommand + "||" + ex.Message);
            }

        }
        bool Errorinfe = true;
        private void TcpClient_OnRecevice(object sender, NetWorkHelper.ICommond.TcpClientReceviceEventArgs e)
        {
            string mes = Encoding.Default.GetString(e.Data);
            // CommunicationReciveMes 

            Log.Info(CommunicationReciveMes);
            string[] data = mes.Split("\r".ToCharArray());

            if (data.Count() != 0)
            {
                //CommunicationReciveMes = data[0];
                if (data[data.Count() - 2].Contains("ERROR"))
                {
                    Errorinfe = true;
                    CommunicationResult = false;
                    isCommunicationFinish = true;
                }
                else if (data[data.Count() - 2].Contains("ACK"))
                {

                }
                else
                {
                    if (data[data.Count() - 2].Contains(SendCommand))
                    {
                        CommunicationResult = true;
                    }
                    else
                    {
                        CommunicationResult = false;
                    }
                    isCommunicationFinish = true;
                }
                CommunicationReciveMes = data[data.Count() - 2];
            }
        }

        public override bool AlignAndMoveSpecifyPositonInternal(int i = 1)
        {
            throw new NotImplementedException();
        }

        public override AlignerType GetAlignerType()
        {
            return AlignerType.GazerAligner;
        }

        public override bool GetAlignerWaferSize(out WaferSize waferSize)
        {
            waferSize = WaferSize.inch_0;
            string mes = SendCmdSynch("", ActionCommandCode.设置Or查询当前晶圆尺寸);
            if (isCommunicationFinish && CommunicationResult)
            {
                double size = Convert.ToDouble(mes.Replace("OD", ""));
                int wafer = Convert.ToInt32(size / 25.4);
                if (wafer == 4)
                {
                    waferSize = WaferSize.inch_4;
                }
                else if (wafer == 2)
                {
                    waferSize = WaferSize.inch_2;
                }
                else if (wafer == 6)
                {
                    waferSize = WaferSize.inch_6;
                }
                else if (wafer == 8)
                {
                    waferSize = WaferSize.inch_8;
                }
                return true;
            }
            else
            {
                return false;
            }

        }

        public override object GetCommunicationInstance()
        {
            throw new NotImplementedException();
        }

        public override string GetErrorStatus()
        {
            throw new NotImplementedException();
        }

        public override bool GetMotorSpeed(out int xSpeed, out int ySpeed, out int rSpeed, out int zSpeed)
        {
            xSpeed = 0;
            ySpeed = 0;
            rSpeed = 0;
            zSpeed = 0;
            return true;
        }

        public override bool GetWaferState()
        {
            if (RestError())
            {
                string mes = SendCmdSynch("", ActionCommandCode.判断校准仪吸盘上是否有晶圆);
                if (isCommunicationFinish)
                {
                    string data = CommunicationReciveMes.Replace("\r", "");
                    data = data.Replace(SendCommand, "");
                    if (data == "1")
                    {
                        SendCmdSynch("", ActionCommandCode.真空关闭);//防止吸附
                        return true;
                    }
                    else
                    {
                        SendCmdSynch("", ActionCommandCode.真空关闭);//防止吸附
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
                Log.Error(Name + "异常清除失败！");
                return false;
            }
        }

        public override bool GoHome(ref string mes)
        {
            if (RestError())
            {
                string DATA = SendCmdSynch("", ActionCommandCode.系统回原);
                if (!CommunicationResult)
                {
                    Log.Error(Name + AnalyzeErrorCode(mes));
                    return false;
                }
                SendCmdSynch("", ActionCommandCode.移动至上料位置);
                return true;
            }
            else
            {
                Log.Error(Name + "异常清除失败！");
                return false;
            }
        }

        public override bool Init()
        {
            if (!IsInit)
            {
                TcpClient.OnRecevice += TcpClient_OnRecevice;
                TcpClient.OnErrorMsg += TcpClient_OnErrorMsg;
                TcpClient.StartConnect();
                IsInit = true;
            }

            return true;
        }

        private void TcpClient_OnErrorMsg(object sender, NetWorkHelper.ICommond.TcpClientErrorEventArgs e)
        {
            Log.Error(Name + ":通讯异常信息—" + e.ErrorMsg);
        }

        private void TcpClient_OnStateInfo(object sender, NetWorkHelper.ICommond.TcpClientStateEventArgs e)
        {

        }

        public override bool RestError()
        {
            if (Errorinfe)
            {
                string mes = SendCmdSynch("", ActionCommandCode.清除报错信息);
                Errorinfe = false;
                if (!CommunicationResult)
                {
                    Log.Error(Name + AnalyzeErrorCode(mes));
                    return false;
                }
            }

            return true;

        }

        public override bool Run()
        {
            if (RestError())
            {
                string mes = SendCmdSynch("", ActionCommandCode.进行校准流程);
                if (!CommunicationResult)
                {
                    SendCmdSynch("", ActionCommandCode.真空关闭);//防止吸附
                    Log.Error(Name + AnalyzeErrorCode(mes));
                    return false;
                }
                return true;
            }
            else
            {
                Log.Error(Name + "异常清除失败！");
                return false;
            }


        }

        public override bool Run(string recipeName, AlignerParam param)
        {
            if (RestError())
            {
                if (!SetParam(param, out string mes))
                {
                    return false;
                }
                return Run();
            }
            else
            {
                return false;
            }
        }

       

        public override bool SetParam(AlignerParam param, out string mes)
        {
            mes = "";
            if (stateAlignParam != null)
            {
                if (stateAlignParam.m_WaferType != param.m_WaferType)
                {
                    if (SetWaferType(param.m_WaferType))
                    {
                        stateAlignParam.m_WaferType = param.m_WaferType;
                    }
                    else
                    {
                        return false;
                    }
                }
                if (stateAlignParam.m_WaferSize != param.m_WaferSize)
                {
                    if (SetWaferSize(param.m_WaferSize))
                    {
                        stateAlignParam.m_WaferSize = param.m_WaferSize;
                    }
                    else
                    {
                        return false;
                    }
                }
                if (stateAlignParam.m_ROffset != param.m_ROffset)
                {
                    if (SetAlignerAngle(param.m_ROffset))
                    {
                        stateAlignParam.m_ROffset = param.m_ROffset;
                    }
                    else
                    {
                        return false;
                    }
                }

                return true;
            }
            else
            {
                stateAlignParam = new AlignerParam();

                if (SetWaferType(param.m_WaferType))
                {
                    stateAlignParam.m_WaferType = param.m_WaferType;
                }
                else
                {
                    return false;
                }


                if (SetWaferSize(param.m_WaferSize))
                {
                    stateAlignParam.m_WaferSize = param.m_WaferSize;
                }
                else
                {
                    return false;
                }


                if (SetAlignerAngle(param.m_ROffset))
                {
                    stateAlignParam.m_ROffset = param.m_ROffset;
                }
                else
                {
                    return false;
                }

                stateAlignParam.SetSameParam(param);
                return false;
            }

        }

        public override bool SetRecipeParam(AlignerParam alignerParam)
        {
            this.mAlignerParam = alignerParam;
            return true;
        }

        public override bool StopDecelerate()
        {
            return true;
        }

        public override bool VacuumOperate(bool b)
        {
            if (RestError())
            {
                if (b)
                {
                    string mes = SendCmdSynch("", ActionCommandCode.真空打开);
                    if (isCommunicationFinish)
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
                    string mes = SendCmdSynch("", ActionCommandCode.真空关闭);
                    if (CommunicationResult)
                    {
                        return true;
                    }
                    else
                    {
                        Log.Error(AnalyzeErrorCode(mes));
                        return false;
                    }
                }
            }
            else
            {
                Log.Error(Name + "异常清除失败！");
                return false;

            }

        }


        bool SetWaferType(WaferType waferType)
        {
            if (RestError())
            {
                int type = 0;
                switch (waferType)
                {
                    case WaferType.None:
                        type = 0;
                        break;
                    case WaferType.notch:
                        type = 2;
                        break;
                    case WaferType.flat:
                        type = 1;
                        break;
                    default:
                        break;
                }

                string mes = SendCmdSynch(type.ToString(), ActionCommandCode.设置校准仪的晶圆校准类型);
                if (CommunicationResult)
                {
                    return true;
                }
                else
                {
                    Log.Error(AnalyzeErrorCode(mes));
                    return false;
                }
            }
            else
            {
                Log.Error(Name + "异常清除失败！");
                return false;
            }


        }
        bool SetWaferSize(WaferSize waferSize)
        {
            if (RestError())
            {
                string size = "0";

                switch (waferSize)
                {
                    case WaferSize.inch_0:
                        size = "0";
                        break;
                    case WaferSize.inch_2:
                        size = "2";
                        break;
                    case WaferSize.inch_4:
                        size = "4";
                        break;
                    case WaferSize.inch_5:
                        size = "5";
                        break;
                    case WaferSize.inch_6:
                        size = "6";
                        break;
                    case WaferSize.inch_8:
                        size = "8";
                        break;
                    default:
                        break;
                }

                string mes = SendCmdSynch(size, ActionCommandCode.设置Or查询当前晶圆尺寸);
                if (CommunicationResult)
                {
                    if (!MoveTakePosition())
                    {
                        return false;
                    }


                    return true;
                }
                else
                {
                    Log.Error(AnalyzeErrorCode(mes));
                    return false;
                }

            }
            else
            {
                Log.Error(Name + "异常清除失败！");
                return false;
            }

        }
        bool SetAlignerAngle(double angle)
        {
            if (RestError())
            {
                string mes = SendCmdSynch((angle * 10).ToString(), ActionCommandCode.设置Or查询当前校准角度);
                if (CommunicationResult)
                {
                    return true;
                }
                else
                {
                    Log.Error(AnalyzeErrorCode(mes));
                    return false;
                }

            }
            else
            {
                Log.Error(Name + "异常清除失败！");
                return false;
            }

        }

        bool MoveTakePosition()
        {
            if (RestError())
            {
                string mes = SendCmdSynch("", ActionCommandCode.移动至上料位置);
                if (CommunicationResult)
                {
                    return true;
                }
                else
                {
                    Log.Error(AnalyzeErrorCode(mes));
                    return false;
                }
            }
            else
            {
                Log.Error(Name + "异常清除失败！");
                return false;
            }
        }

        public override UserControl GetForm()
        {
            AlignerForm.FormGazerAligner form = new AlignerForm.FormGazerAligner(this);
            form.Dock = DockStyle.Fill;
            form.Show();
            return form;
        }

        public string AnalyzeErrorCode(string mes)
        {
            if (mes.Contains("ERROR"))
            {
                try
                {
                    string code = mes.Replace("ERROR", "");
                    ErrorCode errorCode = (ErrorCode)Enum.Parse(typeof(ErrorCode), code);
                    return errorCode.ToString();
                }
                catch (Exception)
                {
                    return Name + "存在无法解析的错误代码" + mes;

                }
            }
            else
            {
                return Name + "存在无法解析的错误代码" + mes;
            }
        }

       
    }

    public class GazerAlignerDeviceParam
    {
        public string IP { get; set; }
        public string Port { get; set; }

    }
}
