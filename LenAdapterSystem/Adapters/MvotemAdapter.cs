using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;
using LenAdapterSystem.Enums;
using LenAdapterSystem.Model;
using Microsoft.Win32;
using Mvotem.Melt.Communicate;
using Mvotem.Melt.Communicate.Command;
using Mvotem.Melt.Communicate.Contract;
using Mvotem.Melt.Communicate.Model;

namespace LenAdapterSystem.Adapters
{
    public class MvotemAdapter : BaseAdapter
    {
        public MvotemAdapter() { }
        public MvotemAdapter(string name, AdapterType adapterType,Func<bool> f_saveParam) : base(name, adapterType, f_saveParam)
        {

        }

        private int[] _channelPos;//孔位坐标
        private double[] _channelPos01;//孔位坐标
        private AxisPara _axisPara;//电机参数
        private DeviceInfo _deviceInfo;//设备信息
        private AxisStatus _axisStatus;//设备状态

        [XmlIgnore]
        public ICommuniteService CommuniteService;
        [XmlElement("Param")]
        public MvotemAdapterParam Param = new MvotemAdapterParam();
        [XmlIgnore]
        public string ErrorMes = "";

        public override bool Connect()
        {
            try
            {
                if (CommuniteService == null)
                {
                    CommuniteService = new MvotemCommunicateBuilder().UseMonitor(msg =>
                    {
#if DEBUG
                        System.Diagnostics.Debug.Write(msg);//监控功能(调试使用)
#endif
                    }).Build();
                }
                CommuniteService.Connect(Param.PortName, Param.BaudRate);

                if (!IsConnected)
                {
                    IsConnected = false;
                    //获取应答信号
                    CommuniteService.SendCommand(new QueryDeviceReplayCmd(), (sender, arg) =>
                    {
                        IsConnected = true;
                    });
                    if (IsConnected)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                ErrorMes += ex.Message;
                return false;
            }
        }
        public override bool Disconnect()
        {
            try
            {
                IsConnected = false;
                if (CommuniteService != null)
                {
                    CommuniteService.DisConnect();
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                ErrorMes += ex.Message;
                return false;
            }
        }
        public override bool Enable()
        {
            try
            {
                if (IsConnected)
                {
                    CommuniteService?.SendCommand(new AxisEnableCmd());
                    return true;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public override bool Disable()
        {
            try
            {
                if (IsConnected)
                {
                    CommuniteService?.SendCommand(new AxisEnableCmd(false));
                    return true;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
        AdapterDeviceState Devicestion = new AdapterDeviceState();
        public override bool GetDeviceState(out AdapterDeviceState deviceState)
        {
            deviceState = null;
            try
            {
                if (IsConnected)
                {
                    _axisStatus = null;
                    CommuniteService?.SendCommand(new QueryDeviceStatusCmd(), (sender, arg) =>
                    {
                        dynamic callback = arg.CommandCallback;
                        _axisStatus = callback.AxisStatus;
                    });
                    if (_axisStatus != null)
                    {

                        deviceState = new AdapterDeviceState();
                        deviceState.AxisCurrentPos = _axisStatus.AxisCurrentPos;
                        deviceState.AxisEnable = _axisStatus.AxisEnable;
                        deviceState.AxisError = _axisStatus.AxisError;
                        deviceState.AxisBusy = _axisStatus.AxisBusy;
                        deviceState.AxisNegativeLimit = _axisStatus.AxisNegativeLimit;
                        deviceState.AxisPositiveLimit = _axisStatus.AxisPositiveLimit;
                        deviceState.AxisNegativeLimitSoft = _axisStatus.AxisNegativeLimitSoft;
                        deviceState.AxisPositiveLimitSoft = _axisStatus.AxisPositiveLimitSoft;
                        Devicestion = deviceState;
                        return true;
                    }

                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public override bool GetDeviceInfo(out AdapterDeviceInfo deviceInfo)
        {
            deviceInfo = null;
            try
            {
                if (IsConnected)
                {
                    _deviceInfo = null;
                    //获取设备信息
                    CommuniteService?.SendCommand(new QueryDeviceInfoCmd(), (sender, arg) =>
                    {
                        dynamic callback = arg.CommandCallback;
                        _deviceInfo = callback.DeviceInfo;

                    });
                    if (_deviceInfo != null)
                    {
                        deviceInfo = new AdapterDeviceInfo();
                        switch (_deviceInfo.DeviceType)
                        {
                            case DeviceType.ThreeHoleMelt:
                                deviceInfo.AdapterNumType = Enums.AdapterNumType.ThreeHole;
                                Param.AdapterNumType= Enums.AdapterNumType.ThreeHole;
                                break;
                            case DeviceType.FourHoleMelt:
                                deviceInfo.AdapterNumType = Enums.AdapterNumType.FourHole;
                                Param.AdapterNumType = Enums.AdapterNumType.FourHole;
                                break;
                            case DeviceType.FiveHoleMelt:
                                deviceInfo.AdapterNumType = Enums.AdapterNumType.FiveHole;
                                Param.AdapterNumType = Enums.AdapterNumType.FiveHole;
                                break;
                            default:
                                break;
                        }
                        deviceInfo.DeviceSN = _deviceInfo.DeviceSN;
                        deviceInfo.DeviceVersion = _deviceInfo.DeviceVersion;
                        return true;
                    }
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public override bool GetPositions(out int[] positions)
        {
            positions = Array.Empty<int>();
            try
            {

                if (IsConnected)
                {
                    _channelPos = null;
                    CommuniteService?.SendCommand(new QueryChannelPosCmd(), (sender, args) =>
                    {
                        dynamic callback = args.CommandCallback;
                        _channelPos = callback.ChannelPos;
                    });
                    if (_channelPos != null)
                    {
                        positions = _channelPos;
                        return true;
                    }
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public bool GetMotorParam(out MotorParam motorParam)
        {
            motorParam = null;
            try
            {
                if (IsConnected)
                {
                    _axisPara = null;

                    CommuniteService?.SendCommand(new QueryAxisParaCmd(), (sender, args) =>
                    {
                        dynamic callback = args.CommandCallback;
                        _axisPara = callback.AxisPara;
                    });
                    if (_axisPara != null)
                    {
                        motorParam = new MotorParam();
                        motorParam.PositiveLimitSoft = _axisPara.PositiveLimitSoft;
                        motorParam.NegativeLimitSoft = _axisPara.NegativeLimitSoft;
                        motorParam.Speed = _axisPara.Speed;
                        motorParam.Acceleration = _axisPara.Acceleration;
                        return true;
                    }
                    else
                    {
                        IsConnected = false;
                    }
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public override bool SetHolePositions(int holeIndex, int position)
        {
            try
            {
                if (!IsConnected)
                {
                    return false;
                }
                bool isFinish = false;
                //把当前位置设置成选中的孔位号
                CommuniteService?.SendCommand(new SetChannelPosCmd(holeIndex, position), (arg, sender) =>
                {
                    isFinish = true;
                });
                if (isFinish)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }


        public bool SetMotorParam(MotorParam motorParam)
        {
            motorParam = new MotorParam();
            try
            {
                if (IsConnected)
                {
                    _axisPara = null;

                    CommuniteService?.SendCommand(new QueryAxisParaCmd(), (sender, args) =>
                    {
                        dynamic callback = args.CommandCallback;
                        _axisPara = callback.AxisPara;
                    });
                    if (_axisPara != null)
                    {
                        motorParam.PositiveLimitSoft = _axisPara.PositiveLimitSoft;
                        motorParam.NegativeLimitSoft = _axisPara.NegativeLimitSoft;
                        motorParam.Speed = _axisPara.Speed;
                        motorParam.Acceleration = _axisPara.Acceleration;
                        return true;
                    }
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public override bool ChangeToHole(int holeIndex, int replayCount = 2)
        {
            int runCount = 0;
            do
            {
                try
                {
                    if (!IsConnected)
                    {
                        return false;
                    }

                    //把当前位置设置成选中的孔位号
                    CommuniteService?.SendCommand(new SetChannelNumCmd(holeIndex), (arg, sender) => { });

                    if (JuagePos(holeIndex))
                    {
                        return true;
                    }
                    else
                    {
                        runCount++;
                    }
                }
                catch (Exception)
                {
                    return false;
                }
            } while (runCount<replayCount);

            Disconnect();
            Connect();

            //把当前位置设置成选中的孔位号
            CommuniteService?.SendCommand(new SetChannelNumCmd(holeIndex), (arg, sender) => { });

            if (JuagePos(holeIndex))
            {
                return true;
            }
            else
            {
                return false;
            }
          
        }

        public override AdapterParam GetParam()
        {
            return Param;
        }
        public override bool MotorRest()
        {
            if (IsConnected)
            {
                CommuniteService?.SendCommand(new AxisResetCmd());
                return true;
            }
            else
            {
                return false;
            }
        }
        public bool GetConnectState()
        {
            return IsConnected;
        }
        public override bool JuagePos(int position)
        {
            int[] _channelPos = null;
            GetPositions(out _channelPos);
            GetDeviceState(out AdapterDeviceState _axisStatus);
            if (_axisStatus == null) return false;
            if (_axisStatus.AxisCurrentPos == _channelPos[position - 1])
            {
                return true;
            }
            return false;
        }

        public override Form GetForm(bool ownerSelf=false)
        {
            UI.FormMvotemAdapter formMvotemAdapter = new UI.FormMvotemAdapter(this);
            if (!ownerSelf)
            {
                formMvotemAdapter.Dock = DockStyle.Fill;
                formMvotemAdapter.TopLevel = false;
                formMvotemAdapter.FormBorderStyle = FormBorderStyle.None;
            }
            formMvotemAdapter.Show();
            return formMvotemAdapter;
        }

        public override bool ABSMove(int position)
        {
            try
            {
                if (!IsConnected)
                {
                    return false;
                }
                bool isFinish = false;
                //把当前位置设置成选中的孔位号
                CommuniteService?.SendCommand(new AbsoluteMoveCmd((uint)position), (arg, sender) =>
                {
                    isFinish = true;
                });
                if (isFinish)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        public override bool RelativeMove(int position)
        {
            try
            {
                if (!IsConnected)
                {
                    return false;
                }
                bool isFinish = false;
                //把当前位置设置成选中的孔位号
                CommuniteService?.SendCommand(new RelativeMoveCmd(position), (arg, sender) =>
                {
                    isFinish = true;
                });
                if (isFinish)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        public override string GetLastErrorMes()
        {
            return ErrorMes;
        }

        public override bool Init()
        {
            if (Connect())
            {
                if (MotorRest())
                {
                    IsInit = true;
                    return true;
                }
                else
                {
                    IsInit = false;
                    return false;
                }
            }
            else
            {
                IsInit = false;
                return false;
            }

        }

        public override bool GetPositions(out double[] positions)
        {
            positions = Array.Empty<double>();
            try
            {

                if (IsConnected)
                {
                    _channelPos = null;
                    CommuniteService?.SendCommand(new QueryChannelPosCmd(), (sender, args) =>
                    {
                        dynamic callback = args.CommandCallback;
                        _channelPos = callback.ChannelPos;
                    });
                    if (_channelPos != null)
                    {
                        positions = _channelPos01;
                        return true;
                    }
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public override void SaveParam()
        {
            if (A_SaveParam!=null)
            {
                A_SaveParam();
            }
        }

        public override void RegisterSaveParam(Func<bool> meth)
        {
            A_SaveParam += meth;
        }

        public override int GetAdapterHoleNum()
        {
            return (int)Param.AdapterNumType;
        }

        public override void SetAdapterLenDifMes(List<AdapterLenDifMes> adapterLenDifMes)
        {
            Param._AdapterLenDifs = adapterLenDifMes;
        }
    }


    public class MvotemAdapterParam : AdapterParam
    {

    }
}
