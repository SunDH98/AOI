using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Xml.Serialization;
using System.Threading;
using System.IO;
using MotionCard;

namespace MotionCard.ADlinks
{

    public class MotionCard_ADLink : IMotionCard
    {
        public MotionCard_ADLink(MotionCardConfig config)
        {
            _config = config;
        }
        bool _isOpen = false;
        public bool IsOpen { get { return _isOpen; } }

        bool _isInitialed = false;
        public bool Initialized { get { return _isInitialed; } }

        int _id;
        int _totalAxisNum = 8;
        int _channels = 2;
        public int Channels { get { return _channels; } }
        bool _configed = false;

        MotionCardConfig _config;

        AxisStatus currentaxisstatus;

        int BoardID = 0;

        #region -- New --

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

            //dbMM = ScrewPulse / Pulse * ScrewPitch;
            dbMM = Pulse * ScrewPitch / ScrewPulse;

            return dbMM;
        }

        public bool Open()
        {
            Int32 boardID_InBits = 0;
            Int32 mode = 0;
            Int32 ret = 0;
            Int32 i = 0;
            Int32 card_name = 0;
            Int32 tamp = 0;
            Int32 StartAxisID = 0;
            try
            {
                if (_isOpen)
                {
                    return true;
                }
                ret = APS168.APS_initial(ref boardID_InBits, mode);
                if (ret == 0)
                {
                    for (i = 0; i < 16; i++)
                    {
                        tamp = (boardID_InBits >> i) & 1;

                        if (tamp == 1)
                        {
                            ret = APS168.APS_get_card_name(i, ref card_name);

                            if (card_name == (Int32)APS_Define.DEVICE_NAME_PCI_825458
                                || card_name == (Int32)APS_Define.DEVICE_NAME_AMP_20408C)
                            {
                                ret = APS168.APS_get_first_axisId(i, ref StartAxisID, ref _totalAxisNum);
                                _id = i;
                                if (_totalAxisNum == 4) _channels = 2;
                                else if (_totalAxisNum == 8) _channels = 4;
                                break;
                            }
                        }
                    }
                }
                else
                {
                    _isOpen = _isInitialed = false;
                    return false;
                }
            }
            catch (Exception) { return false; }
            _isOpen = true;
            return true;
        }
        public bool AxisPower(int axis, bool onOrOff)
        {
            if (!_isInitialed)
            {
                return false;
            }

            int val = onOrOff ? 1 : 0;
            int ret = APS168.APS_set_servo_on(_config.AxisParams[axis].AxisID, val);
            return ret == 0;
        }

        public bool LoadSystemFile()
        {
            Int32 ret = 0;
            string filepath = _config.CardProfilePath;
            if (File.Exists(filepath))
            {
                ret += APS168.APS_load_param_from_file(filepath);
                _configed = ret == 0;
                return _configed;
            }
            else
            {
                ret += APS168.APS_load_parameter_from_flash(BoardID);
            }

            if (ret == 0)
            {
                _configed = true;
                return true;
            }
            else
            {
                _configed = false;
                return false;
            }

        }

        public bool Close()
        {
            try
            {
                int val = 0;
                if (_isOpen)
                    val = APS168.APS_close();
                if (val == 0) _isOpen = false;
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        #endregion

        public bool Initialize()
        {
            if (!_isOpen)
            {
                if (!Open()) return false;
            }
            if (LoadSystemFile())
            {
                _isInitialed = true;
                return true;
            }
            else
            {
                return false;
            }
        }



        public bool SetAxisParameters(int Axis_ID)
        {
            if (!_isInitialed)
            {
                return false;
            }

            AxisConfig cardparameter = _config.AxisParams[Axis_ID];

            int re = 0;
            re = APS168.APS_set_axis_param_f(_config.AxisParams[Axis_ID].AxisID, (Int32)APS_Define.PRA_SF, cardparameter.SFactor);
            re += APS168.APS_set_axis_param_f(_config.AxisParams[Axis_ID].AxisID, (Int32)APS_Define.PRA_ACC, MMToPulse(Axis_ID, cardparameter.Acceleration));
            re += APS168.APS_set_axis_param_f(_config.AxisParams[Axis_ID].AxisID, (Int32)APS_Define.PRA_DEC, MMToPulse(Axis_ID, cardparameter.StopDeceleration));
            re += APS168.APS_set_axis_param_f(_config.AxisParams[Axis_ID].AxisID, (Int32)APS_Define.PRA_VM, MMToPulse(Axis_ID, cardparameter.MaxAutoVelocity));
            //re += APS168.APS_set_axis_param_f(_config.AxisParams[Axis_ID].AxisID, (Int32)APS_Define.PRA_HOME_VM, MMToPulse(Axis_ID, cardparameter.HomeSpeed));
            re += APS168.APS_set_axis_param_f(_config.AxisParams[Axis_ID].AxisID, (Int32)APS_Define.PRA_JG_VM, MMToPulse(Axis_ID, cardparameter.MaxManualVelocity));

            re += APS168.APS_set_axis_param_f(_config.AxisParams[Axis_ID].AxisID, (Int32)APS_Define.PRA_SPEL_POS, MMToPulse(Axis_ID, cardparameter.PelPos));
            re += APS168.APS_set_axis_param_f(_config.AxisParams[Axis_ID].AxisID, (Int32)APS_Define.PRA_SMEL_POS, MMToPulse(Axis_ID, cardparameter.MelPos));

            if (re != 0) return false;
            return true;
        }

        public bool SeveoOn(int axis)
        {
            if (!_isInitialed) return false;

            int ret = APS168.APS_set_servo_on(_config.AxisParams[axis].AxisID, 1);
            return ret == 0;
        }

        /// <summary>
        /// 轴运动到位判断
        /// </summary>
        public bool GetAxisStatus(int Axis_ID, ref int status)
        {
            if (!_isInitialed) return false;

            Int32 ret = 0;
            Int32 Stop_Code = 0;

            ret = APS168.APS_motion_status(_config.AxisParams[Axis_ID].AxisID); // Get motion status
            ret = (ret >> 5) & 1;                   // Get motion done bit

            // Get stop code.
            APS168.APS_get_stop_code(_config.AxisParams[Axis_ID].AxisID, ref Stop_Code);

            if (ret == 1)
            {
                // Check move success or not
                ret = APS168.APS_motion_status(_config.AxisParams[Axis_ID].AxisID); // Get motion status
                ret = (ret >> 16) & 1;                  // Get abnormal stop bit

                if (ret == 1)
                { // Error handling ...
                    APS168.APS_get_stop_code(_config.AxisParams[Axis_ID].AxisID, ref Stop_Code);
                    status = Stop_Code;
                    //currentaxisstatus = AxisStatus.Error;
                    return false;
                }
                else
                {   // Motion success.
                    status = Stop_Code;
                    //currentaxisstatus = AxisStatus.Reach;
                    return true;
                }
            }
            status = Stop_Code;
            //currentaxisstatus = AxisStatus.Moving;
            return true;
        }

        public bool GoHomeAxis(int Axis_ID)
        {
            if (!_isInitialed) return false;

            Int32 axis_id = _config.AxisParams[Axis_ID].AxisID;
            Int32 return_code = 0;

            //当前速度与最大速度比较
            if (_config.AxisParams[Axis_ID].HomeSpeed > _config.AxisParams[Axis_ID].MaxManualVelocity)
                _config.AxisParams[Axis_ID].HomeSpeed = _config.AxisParams[Axis_ID].MaxManualVelocity;

            //int HomeDirection = _config.AxisParams[axis_id].ReturnOrgDir == Direction.Positive ? 1 : 0;

            //APS168.APS_set_axis_param(axis_id, (Int32)APS_Define.PRA_HOME_MODE, _config.AxisParams[axis_id].HomeMode); // Set home mode
            //APS168.APS_set_axis_param(axis_id, (Int32)APS_Define.PRA_HOME_DIR, HomeDirection); // Set home direction
            //APS168.APS_set_axis_param_f(axis_id, (Int32)APS_Define.PRA_HOME_ACC, MMToPulse(Axis_ID, _config.AxisParams[axis_id].HomeSpeed * 10)); // Set homing acceleration rate
            //APS168.APS_set_axis_param_f(axis_id, (Int32)APS_Define.PRA_HOME_VM, MMToPulse(Axis_ID, _config.AxisParams[Axis_ID].HomeSpeed)); // Set homing maximum velocity.
            //APS168.APS_set_axis_param_f(axis_id, (Int32)APS_Define.PRA_HOME_SHIFT, MMToPulse(Axis_ID, _config.AxisParams[Axis_ID].HomeShift)); // Set home position shfit distance. 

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

        public bool WaitAllAxisHomeFinish(int WaitTime)
        {
            int _totalAxisNum = _config.AxisParams.Count;
            var now = Environment.TickCount;
            List<int> vals = new List<int>();
            for (int n = 0; n < _totalAxisNum; n++)
            { vals.Add(0); }
            while (Environment.TickCount - now < WaitTime)
            {
                int ret = 0;
                for (int n = 0; n < _totalAxisNum; n++)
                {
                    //if (vals[n] > 0) break;
                    ret = APS168.APS_motion_status(_config.AxisParams[n].AxisID);
                    if (((ret >> 5) & 1) == 1)
                    {
                        vals[n] = 1;
                    }
                    else
                    {
                        vals[n] = 0;
                    }
                    Thread.Sleep(1);
                }
                if (vals.Min() > 0) return true;
            }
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

        public bool WaitAllAxisStop(int timeout = 10000)
        {
            int _totalAxisNum = _config.AxisParams.Count;
            var now = Environment.TickCount;
            List<int> vals = new List<int>();
            for (int n = 0; n < _totalAxisNum; n++)
            { vals.Add(0); }
            while (Environment.TickCount - now < timeout)
            {
                int ret = 0;
                for (int n = 0; n < _totalAxisNum; n++)
                {
                    //if (vals[n] > 0) break;
                    ret = APS168.APS_motion_status(_config.AxisParams[n].AxisID);
                    if (((ret >> 5) & 1) == 1)
                    {
                        vals[n] = 1;
                    }
                    else
                    {
                        vals[n] = 0;
                    }
                    Thread.Sleep(1);
                }
                if (vals.Min() > 0) return true;
            }
            return false;
        }

        public bool WaitAxisStop(int axis, long timeout = 10000)
        {
            var now = Environment.TickCount;
            while (Environment.TickCount - now < timeout)
            {
                int ret = APS168.APS_motion_status(_config.AxisParams[axis].AxisID);
                if ((ret & (0x01 << 5)) == 0)
                {
                    return true;
                }
                Thread.Sleep(1);
            }
            return false;
        }

        public bool StopAxis(int Axis_ID)
        {
            int ret = APS168.APS_stop_move(_config.AxisParams[Axis_ID].AxisID);
            return ret == 0 ? true : false;
        }

        public bool Stop()
        {
            int array = 0;
            int ret = APS168.APS_stop_move_multi(_totalAxisNum, ref array);
            return ret == 0;
        }


        public bool GetAxisPosition(int Axis_ID, ref double Position)
        {
            Position = 0;
            if (!_isInitialed)
            {
                Position = 0;
                return false;
            }

            APS168.APS_get_position_f(_config.AxisParams[Axis_ID].AxisID, ref Position);

            Position = PulseToMM(Axis_ID, Position);//脉冲转mm

            return true;

        }

        public bool GetAxisParameter(int Axis_ID, MotorParmeter cardparameter, ref double ParameterValue)
        {
            int re = 0;
            switch (cardparameter)
            {
                case MotorParmeter.Accelerate:
                    re = APS168.APS_get_axis_param_f(_config.AxisParams[Axis_ID].AxisID, (Int32)APS_Define.PRA_ACC, ref ParameterValue);
                    break;
                case MotorParmeter.Decelerate:
                    re = APS168.APS_get_axis_param_f(_config.AxisParams[Axis_ID].AxisID, (Int32)APS_Define.PRA_DEC, ref ParameterValue);
                    break;
                case MotorParmeter.MaxSpeed:
                    re = APS168.APS_get_axis_param_f(_config.AxisParams[Axis_ID].AxisID, (Int32)APS_Define.PRA_VM, ref ParameterValue);
                    break;
                case MotorParmeter.StartSpeed:
                    re = APS168.APS_get_axis_param_f(_config.AxisParams[Axis_ID].AxisID, (Int32)APS_Define.PRA_VS, ref ParameterValue);
                    break;
                default: break;
            }
            ParameterValue = PulseToMM(Axis_ID, ParameterValue);

            if (re == -1) return false;
            else return true;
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

            int ret = 0;
            // Config speed profile parameters.
            //ret += APS168.APS_set_axis_param_f(Axis_ID, (Int32)APS_Define.PRA_SF, _config.AxisParams[Axis_ID].SFactor);
            //ret += APS168.APS_set_axis_param_f(Axis_ID, (Int32)APS_Define.PRA_ACC, MMToPulse(Axis_ID ,_config.AxisParams[Axis_ID].Acceleration));
            //ret += APS168.APS_set_axis_param_f(Axis_ID, (Int32)APS_Define.PRA_DEC, MMToPulse(Axis_ID, _config.AxisParams[Axis_ID].StopDeceleration));
            ret += APS168.APS_set_axis_param_f(_config.AxisParams[Axis_ID].AxisID, (Int32)APS_Define.PRA_VM, currentVel);

            //脉冲转换
            Position = MMToPulse(Axis_ID, Position);
            // Start a relative p to p move
            ret += APS168.APS_ptp(_config.AxisParams[Axis_ID].AxisID, (Int32)APS_Define.OPT_ABSOLUTE, Position, ref p);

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

            //if (_config.AxisParams[Axis_ID].isHomed == 0) return false;//没有回原点

            //当前速度与最大速度比较
            double currentVel = fVel;
            if (currentVel > _config.AxisParams[Axis_ID].MaxManualVelocity)
                currentVel = _config.AxisParams[Axis_ID].MaxManualVelocity;

            int ret = 0;
            // Config speed profile parameters.

            //脉冲转换
            currentVel = MMToPulse(Axis_ID, currentVel);

            //ret += APS168.APS_set_axis_param_f(Axis_ID, (Int32)APS_Define.PRA_SF, _config.AxisParams[Axis_ID].SFactor);
            //ret += APS168.APS_set_axis_param_f(Axis_ID, (Int32)APS_Define.PRA_ACC, MMToPulse(Axis_ID, _config.AxisParams[Axis_ID].Acceleration));
            //ret += APS168.APS_set_axis_param_f(Axis_ID, (Int32)APS_Define.PRA_DEC, MMToPulse(Axis_ID, _config.AxisParams[Axis_ID].StopDeceleration));
            ret += APS168.APS_set_axis_param_f(_config.AxisParams[Axis_ID].AxisID, (Int32)APS_Define.PRA_VM, currentVel);

            //脉冲转换
            Position = MMToPulse(Axis_ID, Position);

            // Start a relative p to p move
            ret += APS168.APS_ptp(_config.AxisParams[Axis_ID].AxisID, (Int32)APS_Define.OPT_RELATIVE, Position, ref p);


            if (ret == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool StopAxis(int[] Axis_ID)
        {
            if (!_isInitialed) return false;

            int length = Axis_ID.Length, ret = 0;
            for (int j = 0; j < length; j++)
            {
                ret += APS168.APS_stop_move(_config.AxisParams[Axis_ID[j]].AxisID);
            }
            return ret == 0;
        }

        public bool ReadOutPutIO(int nBit, out int sts)
        {
            int nb = 0;
            int nRt = 0;
            if (APS168.APS_read_d_output(0, 0, ref nb) == 0)
            {
                sts = nb;
                return true;
            }
            else
            {
                sts = 0;
                return false;
            }

        }

        public bool ReadIO(int nBit, out int sts)
        {
            int nb = 0;
            if (APS168.APS_read_d_input(0, 0, ref nb) == 0)
            {
                sts = (nb >> nBit) & 0X01;
                return true;
            }
            sts = 0;
            return false;
        }

        public bool WriteIO(int nBit, int sts)
        {
            int nb = 0;
            int nRt = 0;
            if (APS168.APS_read_d_output(0, 0, ref nb) != 0) return false;

            if (sts == 1)
            {
                nRt = ((0X01 << nBit) | nb);
            }
            else
            {
                nRt = (~(0X01 << nBit) & nb);
            }
            if (APS168.APS_write_d_output(0, 0, nRt) != 0) return false;

            return true;
        }

        public bool GetAxisStatus(int Axis_ID, ref AxisSensorStatus _AxisErrorStatus)
        {
            int mvalue = APS168.APS_motion_io_status(_config.AxisParams[Axis_ID].AxisID);
            _AxisErrorStatus.ALM = (mvalue & (0x01)) == 1;
            _AxisErrorStatus.PEL = (mvalue & (0x01 << 1)) == 1;
            _AxisErrorStatus.MEL = (mvalue & (0x01 << 2)) == 1;
            _AxisErrorStatus.EMG = (mvalue & (0x01 << 4)) == 1;
            _AxisErrorStatus.ORG = (mvalue & (0x01 << 3)) == 1;
            _AxisErrorStatus.EZ = (mvalue & (0x01 << 5)) == 1;
            _AxisErrorStatus.INP = (mvalue & (0x01 << 6)) == 1;
            _AxisErrorStatus.SVON = (mvalue & (0x01 << 7)) == 1;
            return mvalue == 0;
        }

        public bool MoveMultiAxisToAbsolute(int[] AxisArray, double[] Position, double fVel)
        {
            int ret = 0;
            if (!_isInitialed) return false;
            double TransPara = 0;
            ASYNCALL p = new ASYNCALL();

            for (int i = 0; i < Position.Length; i++)
            {
                Position[i] = MMToPulse(AxisArray[i], Position[i]);
            }

            fVel = MMToPulse(AxisArray[0], fVel);

            for (int i = 0; i < AxisArray.Length; i++)
            {
                AxisArray[i] = _config.AxisParams[i].AxisID;
            }

            // Start a 2 dimension linear interpolation
            ret += APS168.APS_line(
                  AxisArray.Length // I32 Dimension
                , AxisArray // I32 *Axis_ID_Array
                , (Int32)APS_Define.OPT_ABSOLUTE  // I32 Option
                , Position // F64 *PositionArray
                , ref TransPara    // F64 *TransPara
                , ref p // ASYNCALL *Wait
                );
            return ret == 0;
        }



        public bool MoveMultiAxisToReletive(int[] AxisArray, double[] Position, double fVel)
        {
            for (int i = 0; i < Position.Length; i++)
            {
                Position[i] = MMToPulse(AxisArray[i], Position[i]);
            }

            fVel = MMToPulse(AxisArray[0], fVel);

            for (int i = 0; i < AxisArray.Length; i++)
            {
                AxisArray[i] = _config.AxisParams[i].AxisID;
            }

            int length = AxisArray.Length, ret = 0;
            ASYNCALL p = new ASYNCALL();
            for (int i = 0; i < length; i++)
            {
                ret += APS168.APS_ptp(AxisArray[i], (Int32)APS_Define.OPT_RELATIVE, Position[i], ref p);
            }
            return ret == 0;
        }


        public bool EmegencyStop()
        {
            int ret = 0;
            for (int i = 0; i < _totalAxisNum; i++)
            {
                ret += APS168.APS_emg_stop(i);
            }
            return (ret == 0 ? true : false);
        }


        public bool StartJOGMove(int Axis_ID, Direction dir, double fVel)
        {
            int axis = _config.AxisParams[Axis_ID].AxisID;

            int ret = 0;
            ret += APS168.APS_set_axis_param(axis, (Int32)APS_Define.PRA_JG_MODE, 0);  // Set jog mode
            ret += APS168.APS_set_axis_param(axis, (Int32)APS_Define.PRA_JG_DIR, (int)dir);  // Set jog direction

            ret += APS168.APS_set_axis_param_f(axis, (Int32)APS_Define.PRA_JG_VM, MMToPulse(Axis_ID, fVel));

            // Create a rising edge.
            ret += APS168.APS_jog_start(axis, 0);  //Jog Off
            ret += APS168.APS_jog_start(axis, 1);  //Jog ON
            return ret == 0 ? true : false;
        }

        public bool StopJOGMove(int Axis_ID)
        {
            int axis = _config.AxisParams[Axis_ID].AxisID;

            int ret = 0;
            ret += APS168.APS_jog_start(axis, 1);
            ret += APS168.APS_jog_start(axis, 0);
            return ret == 0 ? true : false;
        }



        public bool IsMoving(int Axis_ID)
        {
            int axis = _config.AxisParams[Axis_ID].AxisID;

            if (!_isInitialed) return false;


            int ret = APS168.APS_motion_status(axis);
            return (((ret >> 5) & 1) != 1);

            //ret = APS168.APS_motion_status(axis); // Get motion status
            //ret = (ret >> 5) & 1;                   // Get motion done bit

            //return ret == 1 ? false : true;

            //// Get stop code.
            //APS168.APS_get_stop_code(axis, ref Stop_Code);

            //if (ret == 1)
            //{
            //    // Check move success or not
            //    ret = APS168.APS_motion_status(axis); // Get motion status
            //    ret = (ret >> 16) & 1;                  // Get abnormal stop bit

            //    if (ret == 1)
            //    { // Error handling ...
            //        APS168.APS_get_stop_code(axis, ref Stop_Code);
            //        currentaxisstatus = AxisStatus.Error;
            //        return false;
            //    }
            //    else
            //    {   // Motion success.
            //        currentaxisstatus = AxisStatus.Reach;
            //        return false;
            //    }
            //}
            //currentaxisstatus = AxisStatus.Moving;
            //return true;
        }


        public bool ResetAxisStatus(int axis)
        {
            return true;
            //throw new NotImplementedException();
        }

        public bool ResetStatus()
        {
            return true;
            //throw new NotImplementedException();
        }

        public bool SetTriggerMode(int nAxis, int nChannel, int nTriggerSrc, int PulseWidth, TriggerMode nTriggerMode)
        {
            int nrt = 0;
            int nTRG_Source = nChannel + 0X10;
            int nTRGsts = 0;
            //先清0，然后
            nrt += APS168.APS_get_axis_param(BoardID, (Int32)APS_Define.TGR_TRG_EN, ref nTRGsts);//get trigger statues，disable  or enable
            int nb = (~(0x01 << nChannel)) & nTRGsts;
            nrt += APS168.APS_set_trigger_param(BoardID, (Int32)APS_Define.TGR_TRG_EN, nb);//disable the bit
            //Disable all CMP
            nrt += APS168.APS_set_trigger_param(BoardID, (Int32)APS_Define.TGR_TRG0_SRC, 0);
            nrt += APS168.APS_set_trigger_param(BoardID, (Int32)APS_Define.TGR_TRG1_SRC, 0);
            nrt += APS168.APS_set_trigger_param(BoardID, (Int32)APS_Define.TGR_TRG2_SRC, 0);
            nrt += APS168.APS_set_trigger_param(BoardID, (Int32)APS_Define.TGR_TRG3_SRC, 0);

            int nNo = 0;
            nNo = (0x01 << nChannel) | nTRGsts;//enable bit
            nrt += APS168.APS_set_trigger_param(BoardID, (Int32)APS_Define.TGR_TRG_EN, nNo);//Bit-n == 1: TRG-n  enable;else  TRG-n  disable

            APS168.APS_set_trigger_param(BoardID, (Int32)APS_Define.TGR_TRG0_PWD, PulseWidth); //PulseWidth
            APS168.APS_set_trigger_param(BoardID, (Int32)APS_Define.TGR_TRG1_PWD, PulseWidth);
            APS168.APS_set_trigger_param(BoardID, (Int32)APS_Define.TGR_TRG2_PWD, PulseWidth);
            APS168.APS_set_trigger_param(BoardID, (Int32)APS_Define.TGR_TRG3_PWD, PulseWidth);

            int nSouce = 0;
            int nRRG = 0;

            switch (nTriggerMode)
            {
                case TriggerMode.DASK_TRIGGER_LINER:
                    nSouce = (Int32)APS_Define.TGR_LCMP0_SRC;
                    nRRG = (0x01 << 4) & 0xFF;
                    nrt += APS168.APS_set_trigger_param(BoardID, nSouce, nAxis);
                    nrt += APS168.APS_set_trigger_param(BoardID, nTRG_Source, nRRG);
                    break;
                case TriggerMode.DASK_TRIGGER_LINER2:
                    nSouce = (Int32)APS_Define.TGR_LCMP1_SRC;
                    nRRG = (0x01 << 5) & 0xFF;
                    nrt += APS168.APS_set_trigger_param(BoardID, nSouce, nAxis);
                    nrt += APS168.APS_set_trigger_param(BoardID, nTRG_Source, nRRG);
                    break;
                case TriggerMode.DASK_TRIGGER_TABLE:
                    nrt += APS168.APS_set_trigger_param(BoardID, (Int32)APS_Define.TGR_TRG0_SRC, 0x4);
                    nrt += APS168.APS_set_trigger_param(BoardID, (Int32)APS_Define.TGR_TRG1_SRC, 0x4);
                    nrt += APS168.APS_set_trigger_param(BoardID, (Int32)APS_Define.TGR_TRG2_SRC, 0x4);
                    nrt += APS168.APS_set_trigger_param(BoardID, (Int32)APS_Define.TGR_TRG3_SRC, 0x4);
                    nSouce = (Int32)APS_Define.TGR_TCMP0_SRC; //通道0
                    nRRG = (0x01 << 2) & 0xFF;
                    nrt += APS168.APS_set_trigger_param(BoardID, nSouce, nAxis);
                    nrt += APS168.APS_set_trigger_param(BoardID, nTRG_Source, nRRG);
                    break;
                case TriggerMode.DASK_TRIGGER_TABLE2:
                    nSouce = (Int32)APS_Define.TGR_TCMP1_SRC;
                    nRRG = (0x01 << 3) & 0xFF;
                    nrt += APS168.APS_set_trigger_param(BoardID, nSouce, nAxis);
                    nrt += APS168.APS_set_trigger_param(BoardID, nTRG_Source, nRRG);
                    break;
                case TriggerMode.DASK_TRIGGER_MANUAL:
                    nrt += APS168.APS_set_trigger_param(BoardID, (Int32)APS_Define.TGR_TRG0_SRC, 0x1);
                    nrt += APS168.APS_set_trigger_param(BoardID, (Int32)APS_Define.TGR_TRG1_SRC, 0x1);
                    nrt += APS168.APS_set_trigger_param(BoardID, (Int32)APS_Define.TGR_TRG2_SRC, 0x1);
                    nrt += APS168.APS_set_trigger_param(BoardID, (Int32)APS_Define.TGR_TRG3_SRC, 0x1);
                    nrt += APS168.APS_set_trigger_manual(BoardID, nSouce);
                    break;
                case TriggerMode.DASK_TRIGGER_NONE:
                    nrt += APS168.APS_set_trigger_param(BoardID, (Int32)APS_Define.TGR_TRG_EN, nNo);
                    break;
            }
            return nrt == 0;
        }


        public int ManualTrigger(int channel)
        {

            return APS168.APS_set_trigger_manual(BoardID, channel);

        }


        public bool ScanField()
        {
            return true;
        }

        public bool ReadBatch(int Mod_No, int Port_No, ref uint InPutStatue)
        {
            if (!_isInitialed)
                return false;

            Mod_No = _config.StartStationIO + Mod_No;

            int input = 0;
            if (APS168.APS_read_d_input(0, 0, ref input) == 0) return false;

            InPutStatue = (uint)input;
            return true;
        }

        public bool WriteBatch(int Mod_No, int Port_No, uint OutPutStatue)
        {
            if (!_isInitialed)
                return false;

            Mod_No = _config.StartStationIO + Mod_No;
            //写入状态
            if (APS168.APS_write_d_output(0, 0, (int)OutPutStatue) != 0) return false;

            return true;
        }

        public bool ReadBathchOut(int Mod_No, int Port_No, ref uint OutPutStatue)
        {
            if (!_isInitialed)
                return false;

            Mod_No = _config.StartStationIO + Mod_No;

            int output = 0;
            if (APS168.APS_read_d_output(0, 0, ref output) != 0) return false;
            OutPutStatue = (uint)output;

            return true;
        }
    }
    public enum TriggerMode
    {
        DASK_TRIGGER_LINER,         //线性触发模式
        DASK_TRIGGER_LINER2,        //线性触发模式
        DASK_TRIGGER_TABLE,         //点位触发模式
        DASK_TRIGGER_TABLE2,        //点位触发模式
        DASK_TRIGGER_MANUAL,        //手动触发模式
        DASK_TRIGGER_NONE,			//关闭触发
    }

    public enum AxisErrorStatus
    {
        SVON, INP, EZ,
        EMG,
        ORG,
        MEL, PEL,
        ALM,
        SMEL,
        SPEL,
        SCL,
    }
}
