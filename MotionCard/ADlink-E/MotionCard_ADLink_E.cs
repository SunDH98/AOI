using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;

namespace MotionCard.ADlink_E
{
    class MotionCard_ADLink_E : IMotionCard
    {
        /////Main form data/////////////////////////////////////////////////////////////
        const Int32 YES = 1;
        const Int32 NO = 0;
        const Int32 ON = 1;
        const Int32 OFF = 0;
        const UInt32 BCM_SETSHIELD = 0x160C;

        Int32 v_card_name = 0;
        Int32 v_board_id = -1;
        Int32 v_channel = 0;
        Int32 v_total_axis = 0;
        Int32 v_StartAxisID = 0;
        Int32 CurrentAxisID = 0;
        //////////////////////////////////////////////////////////////////////////////////

        public MotionCard_ADLink_E(MotionCardConfig config)
        {
            _config = config;
        }
        bool _isOpen = false;
        public bool IsOpen { get { return _isOpen; } }
        bool _isInitialed = false;
        public bool Initialized { get { return _isInitialed; } }

        MotionCardConfig _config;

        /// <summary>
        /// 毫米转脉冲
        /// </summary>
        /// <param name="MM"></param>
        /// <param name="ScrewPulse"></param>
        /// <param name="Screw"></param>
        /// <returns></returns>
        long MMToPulse(int Axis_ID, double MM)
        {
            double ScrewPulse = _config.AxisParams[Axis_ID].ScrewPulse;
            double ScrewPitch = _config.AxisParams[Axis_ID].ScrewPitch;

            long pulse;
            try
            {
                pulse = (long)(MM * ScrewPulse / ScrewPitch);
            }
            catch (Exception)
            {
                return 0;
            }
            return pulse;
        }

        /// <summary>
        /// 脉冲转mm
        /// </summary>
        /// <param name="Pulse">电机脉冲</param>
        /// <param name="dbPulse">从电机当前走了的脉冲值</param>
        /// <param name="bRotate">轴是否是旋转运动</param>
        /// <param name="Screw"></param>
        /// <returns></returns>
        double PulseToMM(int Axis_ID, double Pulse)
        {
            double ScrewPulse = _config.AxisParams[Axis_ID].ScrewPulse;
            double ScrewPitch = _config.AxisParams[Axis_ID].ScrewPitch;

            double dbMM = 0;

            dbMM = Pulse * ScrewPitch / ScrewPulse;

            return dbMM;
        }

        public bool AxisPower(int axis, bool onOrOff)
        {
            if (!_isInitialed)
                return false;

            int rst = 0;

            if (onOrOff)
            {
                rst += APS168.APS_set_servo_on(_config.AxisParams[axis].AxisID, 1);
            }
            else
            {
                rst += APS168.APS_set_servo_on(_config.AxisParams[axis].AxisID, 0);
                ////新增
                //SetHomeStatue(axis, false);
            }

            if (rst == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool Close()
        {
            APS168.APS_close();
            _isInitialed = false;

            return true;
        }

        public bool GetAxisParameter(int Axis_ID, MotorParmeter cardparameter, ref double ParameterValue)
        {
            if (!_isInitialed)
            {
                ParameterValue = 0;
                return false;
            }

            switch (cardparameter)
            {
                case MotorParmeter.Speed:
                    APS168.APS_get_feedback_velocity_f(_config.AxisParams[Axis_ID].AxisID, ref ParameterValue);
                    ParameterValue = PulseToMM(Axis_ID, (int)ParameterValue);
                    break;
                default:
                    ParameterValue = 0;
                    break;
            }
            return true;
        }

        public bool GetAxisPosition(int Axis_ID, ref double Position)
        {
            if (!_isInitialed)
            {
                Position = 0;
                return false;
            }

            APS168.APS_get_position_f(_config.AxisParams[Axis_ID].AxisID, ref Position);


            Position = PulseToMM(Axis_ID, Position);//脉冲转mm

            return true;
        }

        public bool GetAxisStatus(int Axis_ID, ref int status)
        {
            if (!_isInitialed)
            {
                return false;
            }

            //新增，判断轴参数列表数
            if ((Axis_ID >= _config.AxisParams.Count()) || (Axis_ID < 0))
            {
                status = -1;
                return false;
            }

            status = APS168.APS_motion_io_status(_config.AxisParams[Axis_ID].AxisID);

            if ((status & (0x01 << 0)) == 1 || (status & (0x01 << 7)) == 0) _config.AxisParams[Axis_ID].isHomed = 0; //伺服off或者报警，原点丢失

            int isHomed = _config.AxisParams[Axis_ID].isHomed;
            //isHomed = 1;//测试用

            int CustomAlarm = ((status & (0x01 << 0)) == 1) || ((status & (0x01 << 1)) == 1) || ((status & (0x01 << 2)) == 0) ? 1 : 0;

            //添加自定义状态HOME，决定在第29位添加
            status = status | (isHomed << 28);
            status = status | (isHomed << 29);

            return true;

        }

        public bool GoHomeAxis(int Axis_ID)
        {
            if (!_isInitialed)
                return false;
            Int32 axis_id = _config.AxisParams[Axis_ID].AxisID;
            Int32 return_code = 0;

            //当前速度与最大速度比较
            if (_config.AxisParams[Axis_ID].HomeSpeed > _config.AxisParams[Axis_ID].MaxManualVelocity)
                _config.AxisParams[Axis_ID].HomeSpeed = _config.AxisParams[Axis_ID].MaxManualVelocity;

            int HomeDirection = (int)_config.AxisParams[Axis_ID].ReturnOrgDir;

            //APS168.APS_set_axis_param(axis_id, (Int32)APS_Define.PRA_HOME_MODE, _config.AxisParams[Axis_ID].HomeMode); // Set home mode
            APS168.APS_set_axis_param(axis_id, (Int32)APS_Define.PRA_HOME_DIR, HomeDirection); // Set home direction
            //APS168.APS_set_axis_param_f(axis_id, (Int32)APS_Define.PRA_HOME_ACC, MMToPulse(Axis_ID, _config.AxisParams[Axis_ID].HomeSpeed * 10)); // Set homing acceleration rate
            APS168.APS_set_axis_param_f(axis_id, (Int32)APS_Define.PRA_HOME_VM, MMToPulse(Axis_ID, _config.AxisParams[Axis_ID].HomeSpeed)); // Set homing maximum velocity.
            //APS168.APS_set_axis_param_f(axis_id, (Int32)APS_Define.PRA_HOME_SHIFT, MMToPulse(Axis_ID,_config.AxisParams[Axis_ID].HomeShift)); // Set home position shfit distance. 

            if (_isInitialed)
            {
                return_code = APS168.APS_home_move(axis_id); //Start homing 
                if (return_code == (Int32)APS_Define.ERR_NoError)
                {
                    _config.AxisParams[axis_id].isHomed = 1;
                    return true;
                }
                else
                {
                    _config.AxisParams[axis_id].isHomed = 0;
                    return false;
                }
            }

            return false;
        }

        public bool Initialize()
        {
            Int32 boardID_InBits = 0;
            Int32 mode = 0;
            Int32 ret = 0;
            Int32 i = 0, j = 0;
            Int32 card_name = 0;
            Int32 tamp = 0;
            Int32 StartAxisID = 0;
            Int32 TotalAxisNum = 0;

            // UI protection
            if (_isInitialed == true)
            {
                return true;
            }

            try
            {
                // Card(Board) initial，初始化板卡
                //int ret1 = APS168.APS_close();
                ////int ret1 = APS168.APS_reset_field_bus_alarm(1);
                ret = APS168.APS_initial(ref boardID_InBits, mode);
            }
            catch (Exception e)
            {
                _isInitialed = false;
                return false;
            }

            if (ret == 0)
            {
                for (i = 0; i < 16; i++)
                {
                    tamp = (boardID_InBits >> i) & 1;

                    if (tamp == 1)
                    {
                        ret += APS168.APS_get_card_name(i, ref card_name);

                        if (card_name == (Int32)APS_Define.DEVICE_NAME_PCIE_8338 || card_name == (Int32)APS_Define.DEVICE_NAME_PCIE_8334)
                        {
                            ret += APS168.APS_get_first_axisId(i, ref StartAxisID, ref TotalAxisNum);

                            //----------------------------------------------------
                            v_card_name = card_name;
                            v_board_id = i;
                            v_total_axis = TotalAxisNum;
                            //_isInitialed = true;
                            v_StartAxisID = StartAxisID;

                            break;
                        }
                    }
                }

                if (v_board_id == -1)
                {
                    _isInitialed = false;
                }
                else
                {
                    //加载文档配置 ，并打开控制卡
                    if (LoadSystemFile() && Open())
                    {
                        _isInitialed = true;
                    }

                }
            }
            else
            {
                _isInitialed = false;
            }

            return _isInitialed;
        }

        public bool LoadSystemFile()
        {
            Int32 ret = 0;
            string filepath = _config.CardProfilePath;
            if (File.Exists(filepath))
            {
                ret = APS168.APS_load_param_from_file(filepath);
            }
            else
            {
                ret = APS168.APS_load_parameter_from_flash(v_board_id);
            }

            if (ret == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public int ManualTrigger(int channel)
        {
            throw new NotImplementedException();
        }

        public bool MoveAxisToAbsolute(int Axis_ID, double Position, double fVel, bool isAuto = true)
        {
            ASYNCALL p = new ASYNCALL();

            if (_config.AxisParams[Axis_ID].isHomed == 0) return false;//没有回原点

            //当前速度与最大速度比较
            double currentVel = fVel;
            if (isAuto)
            {
                if (currentVel > _config.AxisParams[Axis_ID].MaxAutoVelocity)
                    currentVel = _config.AxisParams[Axis_ID].MaxAutoVelocity;
            }
            else
            {
                if (currentVel > _config.AxisParams[Axis_ID].MaxManualVelocity)
                    currentVel = _config.AxisParams[Axis_ID].MaxManualVelocity;
            }

            //脉冲转换
            currentVel = MMToPulse(Axis_ID, currentVel);

            int axis = _config.AxisParams[Axis_ID].AxisID;

            int ret = 0;
            // Config speed profile parameters.
            ret += APS168.APS_set_axis_param_f(axis, (Int32)APS_Define.PRA_SF, _config.AxisParams[Axis_ID].SFactor);
            //ret += APS168.APS_set_axis_param_f(axis, (Int32)APS_Define.PRA_ACC, MMToPulse(Axis_ID, _config.AxisParams[Axis_ID].Acceleration));
            //ret += APS168.APS_set_axis_param_f(axis, (Int32)APS_Define.PRA_DEC, MMToPulse(Axis_ID, _config.AxisParams[Axis_ID].StopDeceleration));
            ret += APS168.APS_set_axis_param_f(axis, (Int32)APS_Define.PRA_VM, currentVel);

            //脉冲转换
            Position = MMToPulse(Axis_ID, Position);
            // Start a relative p to p move
            ret += APS168.APS_ptp(axis, (Int32)APS_Define.OPT_ABSOLUTE, Position, ref p);

            if (ret == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool MoveAxisToReletive(int Axis_ID, double Position, double fVel)
        {
            ASYNCALL p = new ASYNCALL();

            if (_config.AxisParams[Axis_ID].isHomed == 0) return false;//没有回原点

            //当前速度与最大速度比较
            double currentVel = fVel;
            if (currentVel > _config.AxisParams[Axis_ID].MaxManualVelocity)
                currentVel = _config.AxisParams[Axis_ID].MaxManualVelocity;

            int ret = 0;
            // Config speed profile parameters.

            //脉冲转换
            currentVel = MMToPulse(Axis_ID, currentVel);

            int axis = _config.AxisParams[Axis_ID].AxisID;

            ret += APS168.APS_set_axis_param_f(axis, (Int32)APS_Define.PRA_SF, _config.AxisParams[Axis_ID].SFactor);
            //ret += APS168.APS_set_axis_param_f(axis, (Int32)APS_Define.PRA_ACC, MMToPulse(Axis_ID, _config.AxisParams[Axis_ID].Acceleration));
            //ret += APS168.APS_set_axis_param_f(axis, (Int32)APS_Define.PRA_DEC, MMToPulse(Axis_ID, _config.AxisParams[Axis_ID].StopDeceleration));
            ret += APS168.APS_set_axis_param_f(axis, (Int32)APS_Define.PRA_VM, currentVel);

            //脉冲转换
            Position = MMToPulse(Axis_ID, Position);

            // Start a relative p to p move
            ret += APS168.APS_ptp(axis, (Int32)APS_Define.OPT_RELATIVE, Position, ref p);


            if (ret == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool MoveMultiAxisToAbsolute(int[] AxisArray, double[] Position, double fVel)
        {
            bool rst = true;

            for (int i = 0; i < AxisArray.Length; i++)
            {
                rst &= MoveAxisToAbsolute(AxisArray[i], Position[i], fVel);
            }

            return rst;

        }

        public bool MoveMultiAxisToReletive(int[] AxisArray, double[] Position, double fVel)
        {
            bool rst = true;

            for (int i = 0; i < AxisArray.Length; i++)
            {
                rst &= MoveAxisToReletive(AxisArray[i], Position[i], fVel);
            }

            return rst;
        }

        public bool Open()
        {
            if (_isOpen)
            {
                return true;
            }

            Int32 ret = 0;
            Int32 Board_ID = v_board_id;
            Int32 BUS_No = 0;

            ret = APS168.APS_start_field_bus(Board_ID, BUS_No, v_StartAxisID);
            if (ret == 0)
            {
                _isOpen = true;
                return true;
            }
            else
            {
                _isOpen = false;
                return false;
            }

        }

        public bool ScanField()
        {
            if (!_isOpen)
            {
                Open();
            }

            Int32 ret = 0;
            Int32 Board_ID = v_board_id;
            Int32 BUS_No = 0;

            ret = APS168.APS_scan_field_bus(Board_ID, BUS_No);
            if (ret != 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public bool IsMoving(int Axis_ID)
        {
            if (!_isInitialed) return false;

            int ret = APS168.APS_motion_status(_config.AxisParams[Axis_ID].AxisID);
            return (((ret >> 5) & 1) != 1);
        }

        public bool ResetAxisStatus(int axis)
        {
            if (!_isInitialed)
            {
                return false;
            }

            int AxisSts = -1;
            GetAxisStatus(axis, ref AxisSts);

            if (AxisSts < 0)
            {
                //先断使能
                AxisPower(axis, false);
            }

            APS168.APS_reset_field_bus_alarm(_config.AxisParams[axis].AxisID);
            return true;
        }

        public bool ResetStatus()
        {
            throw new NotImplementedException();
        }

        public bool SetAxisParameters(int Axis_ID)
        {
            if (!_isInitialed)
            {
                return false;
            }

            int axis = _config.AxisParams[Axis_ID].AxisID;

            AxisConfig cardparameter = _config.AxisParams[Axis_ID];

            int re = 0;
            re = APS168.APS_set_axis_param_f(axis, (Int32)APS_Define.PRA_SF, cardparameter.SFactor);
            re += APS168.APS_set_axis_param_f(axis, (Int32)APS_Define.PRA_ACC, MMToPulse(Axis_ID, cardparameter.Acceleration));
            re += APS168.APS_set_axis_param_f(axis, (Int32)APS_Define.PRA_DEC, MMToPulse(Axis_ID, cardparameter.StopDeceleration));
            re += APS168.APS_set_axis_param_f(axis, (Int32)APS_Define.PRA_VM, MMToPulse(Axis_ID, cardparameter.MaxAutoVelocity));
            //re += APS168.APS_set_axis_param_f(axis, (Int32)APS_Define.PRA_HOME_VM, MMToPulse(Axis_ID, cardparameter.HomeSpeed));
            re += APS168.APS_set_axis_param_f(axis, (Int32)APS_Define.PRA_JG_VM, MMToPulse(Axis_ID, cardparameter.MaxManualVelocity));

            re += APS168.APS_set_axis_param_f(axis, (Int32)APS_Define.PRA_SPEL_POS, MMToPulse(Axis_ID, cardparameter.PelPos));
            re += APS168.APS_set_axis_param_f(axis, (Int32)APS_Define.PRA_SMEL_POS, MMToPulse(Axis_ID, cardparameter.MelPos));

            if (re != 0) return false;
            return true;
        }

        public bool StartJOGMove(int Axis_ID, Direction dir, double fVel)
        {
            if (!_isInitialed)
            {
                return false;
            }

            //当前速度与最大速度比较
            double currentVel = fVel;
            if (currentVel > _config.AxisParams[Axis_ID].MaxManualVelocity)
                currentVel = _config.AxisParams[Axis_ID].MaxManualVelocity;

            int axis = _config.AxisParams[Axis_ID].AxisID;

            APS168.APS_set_axis_param(axis, (Int32)APS_Define.PRA_JG_MODE, 0);  // Set jog mode

            APS168.APS_set_axis_param_f(axis, (Int32)APS_Define.PRA_JG_CURVE, _config.AxisParams[Axis_ID].SFactor);
            APS168.APS_set_axis_param_f(axis, (Int32)APS_Define.PRA_JG_ACC, MMToPulse(Axis_ID, _config.AxisParams[Axis_ID].Acceleration));
            APS168.APS_set_axis_param_f(axis, (Int32)APS_Define.PRA_JG_DEC, MMToPulse(Axis_ID, _config.AxisParams[Axis_ID].StopDeceleration));
            APS168.APS_set_axis_param_f(axis, (Int32)APS_Define.PRA_JG_VM, MMToPulse(Axis_ID, currentVel));


            if (dir == Direction.Positive)
            {
                APS168.APS_set_axis_param(axis, (Int32)APS_Define.PRA_JG_DIR, 0);  // Set jog direction
            }
            else
            {
                APS168.APS_set_axis_param(axis, (Int32)APS_Define.PRA_JG_DIR, 1);  // Set jog direction
            }


            // Create a rising edge.
            APS168.APS_jog_start(axis, 0);  //Jog Off
            APS168.APS_jog_start(axis, 1);  //Jog ON

            return true;
        }

        public bool Stop()
        {
            if (!_isInitialed) return false;

            bool ret = true;
            for (int i = 0; i < _config.AxisCount; i++)
            {
                ret &= StopAxis(i);
            }

            return ret;
        }

        public bool StopAxis(int Axis_ID)
        {
            if (!_isInitialed) return false;

            //int length = Axis_ID.Length;
            //int ret = 0;
            //for (int j = 0; j < length; j++)
            //{
            //    ret += APS168.APS_stop_move(Axis_ID[j]);
            //}
            return APS168.APS_stop_move(_config.AxisParams[Axis_ID].AxisID) == 0;
        }

        public bool StopJOGMove(int Axis_ID)
        {
            if (!_isInitialed)
                return false;

            int rst = APS168.APS_jog_start(_config.AxisParams[Axis_ID].AxisID, 0);  //Jog Off

            if (rst == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool WaitAxisStop(int Axis_ID, long WaitTime)
        {
            if (!_isInitialed)
                return false;

            var now = Environment.TickCount;

            int ret = 0;
            do
            {
                ret = APS168.APS_motion_status(_config.AxisParams[Axis_ID].AxisID);
                if (((ret >> 5) & 1) == 1)
                {
                    return true;
                }
                Thread.Sleep(5);
            } while (Environment.TickCount - now < WaitTime);

            return false;
        }
        public bool WaitAxisHomeFinish(int Axis_ID, long WaitTime)
        {
            if (!_isInitialed)
                return false;

            var now = Environment.TickCount;

            int ret = 0;
            do
            {
                ret = APS168.APS_motion_status(_config.AxisParams[Axis_ID].AxisID);
                if (((ret >> 5) & 1) == 1)
                {
                    return true;
                }
                Thread.Sleep(5);
            } while (Environment.TickCount - now < WaitTime);

            return false;
        }

        public bool WaitAllAxisHomeFinish(int WaitTime)
        {
            if (!_isInitialed) return false;

            //bool[] isStop = new bool[4];

            var now = Environment.TickCount;
            int ret = 0;
            do
            {
                bool rst = true;
                Thread.Sleep(5);
                for (int i = 0; i < _config.AxisCount; i++)
                {
                    bool temp = false;
                    ret = APS168.APS_motion_status(_config.AxisParams[i].AxisID);
                    temp = (((ret >> 5) & 1) == 1);
                    //isStop[i] = temp;
                    rst &= temp;
                }
                if (rst)
                {
                    return true;
                }
            } while (Environment.TickCount - now < WaitTime);
            return false;
        }

        public bool WaitAllAxisStop(int WaitTime)
        {
            if (!_isInitialed) return false;

            //bool[] isStop = new bool[4];

            var now = Environment.TickCount;
            int ret = 0;
            do
            {
                bool rst = true;
                Thread.Sleep(5);
                for (int i = 0; i < _config.AxisCount; i++)
                {
                    bool temp = false;
                    ret = APS168.APS_motion_status(_config.AxisParams[i].AxisID);
                    temp = (((ret >> 5) & 1) == 1);
                    //isStop[i] = temp;
                    rst &= temp;
                }
                if (rst)
                {
                    return true;
                }
            } while (Environment.TickCount - now < WaitTime);
            return false;
        }

        public bool SetHomeStatue(int Axis_ID, bool isOk)
        {
            if (isOk)
            {
                _config.AxisParams[Axis_ID].isHomed = 1;
            }
            else
            {
                _config.AxisParams[Axis_ID].isHomed = 0;
            }

            return true;
        }

        public bool GetHomeStatue(int Axis_ID, ref bool isOk)
        {
            if (Axis_ID >= _config.AxisParams.Count)
            {
                isOk = true;
                return false;
            }

            isOk = (_config.AxisParams[Axis_ID].isHomed == 1);

            return true;
        }

        public bool ReadBatch(int Mod_No, int Port_No, ref uint InPutStatue)
        {
            if (!_isInitialed)
                return false;

            Mod_No = _config.StartStationIO + Mod_No;

            if (APS168.APS_get_field_bus_d_port_input(0, 0, Mod_No, Port_No, ref InPutStatue) == 0) return false;

            return true;

        }


        public bool ReadBathchOut(int Mod_No, int Port_No, ref uint OutPutStatue)
        {
            if (!_isInitialed)
                return false;

            Mod_No = _config.StartStationIO + Mod_No;
            if (APS168.APS_get_field_bus_d_port_output(0, 0, Mod_No, Port_No, ref OutPutStatue) != 0) return false;

            return true;
        }

        public bool WriteBatch(int Mod_No, int Port_No, uint OutPutStatue)
        {
            if (!_isInitialed)
                return false;

            Mod_No = _config.StartStationIO + Mod_No;
            //写入状态
            if (APS168.APS_set_field_bus_d_port_output(0, 0, Mod_No, Port_No, OutPutStatue) != 0) return false;

            return true;
        }



        public bool WriteIO(int nBit, int sts)
        {
            if (!Initialized)
            {
                return false;
            }

            int Board_ID = 0;
            int BUS_No = 0;
            int Mod_No = _config.StartStationIO;
            int Port_No = 0;
            uint OutPutStatue = 0;
            //sts = 0;

            if (nBit < 0) return false;
            //nBit = nBit - 1; //从0开始

            //判断是第几张卡
            Mod_No += nBit / 100;
            nBit = nBit % 100;


            //判断是第几个通道
            Port_No = nBit / 16;
            nBit = nBit % 16;


            //读取状态
            if (APS168.APS_get_field_bus_d_port_output(Board_ID, BUS_No, Mod_No, Port_No, ref OutPutStatue) != 0) return false;

            if (sts == 1)
            {
                OutPutStatue = (UInt32)((0x01 << nBit) | (int)OutPutStatue);
            }
            else
            {
                OutPutStatue = (UInt32)(~(0x01 << nBit) & (int)OutPutStatue);
            }

            //写入状态
            if (APS168.APS_set_field_bus_d_port_output(Board_ID, BUS_No, Mod_No, Port_No, OutPutStatue) != 0) return false;

            return true;
        }

        public bool ReadIO(int nBit, out int sts)
        {
            if (!_isInitialed)
            {
                sts = 0;
                return false;
            }

            int Board_ID = 0;
            int BUS_No = 0;
            int Mod_No = _config.StartStationIO;
            int Port_No = 0;
            uint InPutStatue = 0;
            sts = 0;

            if (nBit < 0) return false;
            //nBit = nBit - 1;

            #region 无法识别到第二个IO摸块IO点 澳洋顺昌使用 凌华专用IO卡
            //判断是第几张卡
            //Mod_No += nBit / 100;
            //nBit = nBit % 100;

            ////判断是第几个通道
            //Port_No = nBit / 16;
            //nBit = nBit % 16;

            #endregion

            #region 其他 现场
            Mod_No += nBit / 16;
            nBit = nBit % 16;
            Port_No = 0;
            #endregion

            if (APS168.APS_get_field_bus_d_port_input(Board_ID, BUS_No, Mod_No, Port_No, ref InPutStatue) == 0)
            {
                sts = ((int)InPutStatue >> nBit) & 0x01;

                return sts == 1 ? true : false;
            }
            else
            {
                sts = 0;
                return false;
            }
        }



        public bool ReadOutPutIO(int nBit, out int sts)
        {
            if (!_isInitialed)
            {
                sts = 0;
                return false;
            }

            int Board_ID = 0;
            int BUS_No = 0;
            int Mod_No = _config.StartStationIO;
            int Port_No = 0;
            uint OutPutStatue = 0;
            sts = 0;

            if (nBit < 0) return false;
            //nBit = nBit - 1;

            //判断是第几张卡
            Mod_No += nBit / 100;
            nBit = nBit % 100;

            //判断是第几个通道
            Port_No = nBit / 16;
            nBit = nBit % 16;


            if (APS168.APS_get_field_bus_d_port_output(Board_ID, BUS_No, Mod_No, Port_No, ref OutPutStatue) == 0)
            {
                sts = ((int)OutPutStatue >> nBit) & 0x01;

                return sts == 1 ? true : false;
            }
            else
            {
                sts = 0;
                return false;
            }
        }


        /// <summary>
        /// 通用读取输入方法
        /// </summary>
        /// <param name="stationNo"></param>
        /// <param name="portNo"></param>
        /// <param name="nBit"></param>
        /// <param name="sts"></param>
        /// <returns></returns>
        public bool ReadInPut(int portNo, int nBit, out int sts)
        {
            int Board_ID = 0;
            int BUS_No = 0;
            int Mod_No = _config.StartStationIO;
            int Port_No = portNo;
            uint InPutStatue = 0;
            sts = 0;

            if (nBit < 0) return false;
            //nBit = nBit - 1;


            if (APS168.APS_get_field_bus_d_port_input(Board_ID, BUS_No, Mod_No, Port_No, ref InPutStatue) == 0)
            {
                sts = ((int)InPutStatue >> nBit) & 0x01;
                return sts == 1 ? true : false;
            }
            else
            {
                sts = 0;
                return false;
            }
        }

        /// <summary>
        /// 通用读取输出方法
        /// </summary>
        /// <param name="stationNo"></param>
        /// <param name="portNo"></param>
        /// <param name="nBit"></param>
        /// <param name="sts"></param>
        /// <returns></returns>
        public bool ReadOutPut(int portNo, int nBit, out int sts)
        {
            int Board_ID = 0;
            int BUS_No = 0;
            int Mod_No = _config.StartStationIO;
            int Port_No = portNo;
            uint OutPutStatue = 0;
            sts = 0;

            if (nBit < 0) return false;
            //nBit = nBit - 1;

            if (APS168.APS_get_field_bus_d_port_output(Board_ID, BUS_No, Mod_No, Port_No, ref OutPutStatue) == 0)
            {
                sts = ((int)OutPutStatue >> nBit) & 0x01;

                return sts == 1 ? true : false;
            }
            else
            {
                sts = 0;
                return false;
            }
        }


        /// <summary>
        /// 新方法
        /// </summary>
        /// <param name="stationNo"></param>
        /// <param name="portNo"></param>
        /// <param name="nBit"></param>
        /// <param name="sts"></param>
        /// <returns></returns>
        public bool WriteOutPut(int portNo, int nBit, int sts)
        {
            int Board_ID = 0;
            int BUS_No = 0;
            int Mod_No = _config.StartStationIO;
            int Port_No = portNo;
            uint OutPutStatue = 0;
            sts = 0;

            if (nBit < 0) return false;
            //nBit = nBit - 1;

            //先获取当前状态
            if (APS168.APS_get_field_bus_d_port_input(Board_ID, BUS_No, Mod_No, Port_No, ref OutPutStatue) != 0) return false;

            if (sts == 1)
            {
                OutPutStatue = (UInt32)((0x01 << nBit) | (int)OutPutStatue);
            }
            else
            {
                OutPutStatue = (UInt32)(~(0x01 << nBit) | (int)OutPutStatue);
            }

            if (APS168.APS_set_field_bus_d_port_output(Board_ID, BUS_No, Mod_No, Port_No, OutPutStatue) != 0) return false;

            return true;

        }
    }
}
