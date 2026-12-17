/*******************************************************************************************************************************************************************************************************************************************************
**       Copyright (c) 2022 All Rights Reserved.
**       CLR版本： 4.0.30319.42000
**       机器名称：DESKTOP-OJ9FLG9
**       唯一标识：08e5e4de-9871-4a4e-95d2-09c9f4dfca98
**       创建人：  DingHW
**       电子邮箱：496407151@qq.com
**       创建时间：2022/4/27 16:32:54
**       描述：
*=======================================================================================================================================================================================================================================================
*修改标记
*修改时间：time
*修改人： username
*版本号： V1.0.0.0
*描述：
*************************************************************************************************************************************************************************************************************************************************************/



using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MotionCard.Googol_E
{
    public class MotionCard_Googol_E : IMotionCard,IHomeOperator
    {
        const short CORE = 1;


        MotionCardConfig _config;


        [DllImport("gts.dll")]
        public static extern short GTN_GetEcatDcErrorEx(short core, out TEcatErrInfo pEcatErrorInfo);

        public struct TEcatErrInfo
        {
            public short dcError;
            public short workingCountErrorCnt;
            public short ecatCommStatus;
            public short workingCount;
            public short offlineFlag;
            public short rootOfflineFlag;
            public short workingCountFirstError;
            public short profileTimeOutFlag;
            [MarshalAs(System.Runtime.InteropServices.UnmanagedType.ByValArray, SizeConst = 20, ArraySubType = System.Runtime.InteropServices.UnmanagedType.I2)]
            public short[] dump;
        }

        // 该函数检测某条GT指令的执行结果，command为指令名称，error为指令执行返回值
        void commandhandler(string command, short error)
        {
            // 如果指令执行返回值为非0，说明指令执行错误，向屏幕输出错误结果
            if (error != 0)
            {
                Console.WriteLine("{0}={1}\n", command, error);
            }
        }


        public MotionCard_Googol_E(MotionCardConfig config)
        {
            _config = config;
        }



        /// <summary>
        /// 毫米转脉冲
        /// </summary>
        /// <param name="MM"></param>
        /// <param name="ScrewPulse"></param>
        /// <param name="Screw"></param>
        /// <returns></returns>
        long MMToPulse(int Axis_ID, double MM)
        {
            double ScrewPulse = _config.AxisParams[Axis_ID-1].ScrewPulse;
            double ScrewPitch = _config.AxisParams[Axis_ID-1].ScrewPitch;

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
            double ScrewPulse = _config.AxisParams[Axis_ID-1].ScrewPulse;
            double ScrewPitch = _config.AxisParams[Axis_ID-1].ScrewPitch;

            double dbMM = 0;

            dbMM = Pulse * ScrewPitch / ScrewPulse;

            return dbMM;
        }



        bool _isOpen = false;
        public bool IsOpen { get { return _isOpen; } }
        bool _isInitialed = false;
        public bool Initialized { get { return _isInitialed; } }

        public bool AxisPower(int axis, bool onOrOff)
        {
            axis = _config.AxisParams[axis].AxisID;
            short sRtn;

            TEcatErrInfo ecatErrInfo;

            GTN_GetEcatDcErrorEx(CORE, out ecatErrInfo);
            Console.WriteLine(ecatErrInfo.workingCount.ToString());
            if (onOrOff)
            {
                sRtn = GTN.mc.GTN_AxisOn(CORE, (short)axis); //上伺服
                commandhandler("GTN_AxisOn", sRtn);
            }
            else
            {
                sRtn = GTN.mc.GTN_AxisOff(CORE, (short)axis); //下伺服
                commandhandler("GTN_AxisOff", sRtn);

                _config.AxisParams[axis - 1].isHomed = 0;
            }

            return sRtn == 0 ? true : false;
        }

        public bool Close()
        {
            // 关闭运动控制器
            short sRtn = GTN.mc.GTN_Close();
            commandhandler("GTN_Close", sRtn);

            return sRtn == 0 ? true : false;
        }

        public bool GetAxisParameter(int Axis_ID, MotorParmeter cardparameter, ref double ParameterValue)
        {

            Axis_ID = _config.AxisParams[Axis_ID].AxisID;

            uint uiClock;

            short AXIS = (short)Axis_ID;

            short sRtn;

            int Val;

            switch (cardparameter)
            {
                case MotorParmeter.Speed:

                    sRtn = GTN.mc.GTN_GetEcatEncVel(CORE, AXIS,out Val);
                    ParameterValue = PulseToMM(Axis_ID, Val);
                    //ParameterValue = Val;
                    break;
                //case MotorParmeter.Accelerate:
                //    sRtn = GTN.mc.GTN_GetAxisEncAcc(CORE, AXIS, out ParameterValue, 1, out uiClock);

                //    break;
                //case MotorParmeter.Decelerate:
                //    sRtn = GTN.mc.GTN_GetAxisEncAcc(CORE, AXIS, out ParameterValue, 1, out uiClock);
                //    break;
                case MotorParmeter.MaxSpeed:
                    break;
                case MotorParmeter.StartSpeed:
                    break;
                case MotorParmeter.MaxLimitPosition:
                    break;
                case MotorParmeter.MinLimitPosition:
                    break;
                default:
                    break;
            }


            return true;

            //// 读取运动数据
            //sRtn = GTN.mc.GTN_GetPrfPos(CORE, AXIS, out dPrfPos, 1, out uiClock);
            //commandhandler("GTN_GetPrfPos", sRtn);
            //Console.WriteLine("规划位置{0}\n", dPrfPos);
            //sRtn = GTN.mc.GTN_GetPrfVel(CORE, AXIS, out dPrfVel, 1, out uiClock);
            //commandhandler("GTN_GetPrfVel", sRtn);
            //Console.WriteLine("规划速度{0}\n", dPrfVel);
            //sRtn = GTN.mc.GTN_GetPrfAcc(CORE, AXIS, out dPrfAcc, 1, out uiClock);
            //commandhandler("GTN_GetPrfAcc", sRtn);
            //Console.WriteLine("规划加速度{0}\n", dPrfAcc);
        }

        public bool GetAxisPosition(int Axis_ID, ref double Position)
        {
            Axis_ID = _config.AxisParams[Axis_ID].AxisID;
            uint uiClock;

            int pos;

            // 读取运动数据
            //short sRtn = GTN.mc.GTN_GetEcatEncPos(CORE, (short)Axis_ID, out pos);
            short sRtn = GTN.mc.GTN_GetEncPos(CORE, (short)Axis_ID, out Position, 1, out uiClock);

            //short sRtn = GTN.mc.GTN_GetPrfPos(CORE, (short)Axis_ID, out Position, 1, out uiClock);


            commandhandler("GTN_GetEncPos", sRtn);

            Position = PulseToMM(Axis_ID, Position);//脉冲转mm

            if (_config.AxisParams[Axis_ID - 1].AxisDiffValue != 0)
            {
                Position -= _config.AxisParams[Axis_ID - 1].AxisDiffValue;
            }

            return sRtn == 0 ? true : false;
        }

        public bool GetAxisStatus(int Axis_ID, ref int status)
        {
            Axis_ID = _config.AxisParams[Axis_ID].AxisID;
            uint uiClock;

            // 读取轴状态 
            short sRtn = GTN.mc.GTN_GetSts(CORE, (short)Axis_ID, out status, 1, out uiClock);
            commandhandler("GTN_GetSts", sRtn);

            return sRtn == 0 ? true : false;
        }

        public bool GetHomeStatue(int Axis_ID, ref bool isOk)
        {
            Axis_ID = _config.AxisParams[Axis_ID].AxisID;
            //ushort HomeSts;
            //GTN.mc.GTN_GetEcatHomingStatus(CORE, (short)Axis_ID, out HomeSts);

            isOk = _config.AxisParams[Axis_ID - 1].isHomed == 1 ? true : false;

            return true;
        }

        public bool GoHomeAxis(int Axis)
        {
            int Axis_ID = _config.AxisParams[Axis].AxisID;
            //ushort HomeSts;
            //GTN.mc.GTN_GetEcatHomingStatus(CORE, (short)Axis_ID, out HomeSts);


            // 必须处于伺服使能状态，切换到回零模式
            short sRtn = GTN.mc.GTN_SetHomingMode(CORE, (short)Axis_ID, 6);
            commandhandler("GTN_SetHomingMode", sRtn);
            // 设置回零参数
            //short method = 33;
            //double speed1 = 500000;
            short method = (short)_config.AxisParams[Axis_ID - 1].HomeMode;
            double speed1 = _config.AxisParams[Axis_ID - 1].HomeSpeed/10.0;
            double speed2 = _config.AxisParams[Axis_ID - 1].HomeSpeed/100.0; 
            //double acc = _config.AxisParams[Axis_ID - 1].Acceleration;
            double acc = speed1*10.0;

            speed1 = MMToPulse(Axis_ID, speed1);
            speed2= MMToPulse(Axis_ID, speed2);
            acc= MMToPulse(Axis_ID, acc);

            Int32 offset = 0;
            ushort probeFunc = 0;
            sRtn = GTN.mc.GTN_SetEcatHomingPrm(CORE, (short)Axis_ID, method, speed1, speed2, acc, offset, probeFunc);
            commandhandler("GTN_SetEcatHomingPrm", sRtn);
            // 启动回零
            sRtn = GTN.mc.GTN_StartEcatHoming(CORE, (short)Axis_ID);
            commandhandler("GTN_StartEcatHoming", sRtn);

            SetHomeStatue(Axis_ID-1, false);

            new Task(() =>
            {
                ushort usHomeSts;
                do
                {
                    sRtn = GTN.mc.GTN_GetEcatHomingStatus(CORE, (short)Axis_ID, out usHomeSts);
                    commandhandler("GTN_GetEcatHomingStatus", sRtn);

                    if(sRtn!=0)
                    {
                        Console.WriteLine("轴{0}回零失败 ", Axis_ID);
                        return;
                    }

                } while (3 != usHomeSts);   // 等待搜索原点完成

                Thread.Sleep(300);//等待轴稳定
                sRtn = GTN.mc.GTN_SetHomingMode(CORE, (short)Axis_ID, 8); // 切换到位置控制模式
                //原点偏移量
                if (_config.AxisParams[Axis].HomeShift != 0)
                {
                    MoveAxisToReletive(Axis, _config.AxisParams[Axis_ID - 1].HomeShift, _config.AxisParams[Axis_ID - 1].HomeSpeed);
                    WaitAxisStop(Axis, 20000);
                    
                }
                Thread.Sleep(100);                                   
                //控制器内部编码器计数清零
                GTN.mc.GTN_ZeroPos(CORE, (short)Axis_ID, 1);

                //回零标识位置位
                SetHomeStatue(Axis_ID-1, true);


                commandhandler("GTN_SetHomingMode", sRtn);

                // 系统复位(可能会碰到极限，所以清楚报警)
                sRtn = GTN.mc.GTN_ClrSts(CORE, (short)Axis_ID, 1);

            }).Start();


            return sRtn == 0 ? true : false;
        }

        public bool Initialize()
        {
            if (Initialized) return true;

            // 指令返回值变量
            short sRtn;
            short sEcatSts;

            // 打开运动控制器
            sRtn = GTN.mc.GTN_Open(5, 1);

            if (sRtn != 0)
            {
                Console.WriteLine("Failure to access card!\n");
                return false;
            }

            // 初始化EtherCAT总线
            sRtn = GTN.mc.GTN_InitEcatComm(CORE);
            if (sRtn != 0)
            {
                Console.WriteLine("EtherCAT communication error!\n");
                return false;
            }

            // 等待EtherCAT总线初始化成功(加一个超时)
            WaitEcatReady(5000);

            // 启动EtherCAT通讯
            sRtn = GTN.mc.GTN_StartEcatComm(CORE);
            if (sRtn != 0)
            {
                Console.WriteLine("GTN_StartEcatComm error!\n");
                return false;
            }

            // 系统复位
            sRtn = GTN.mc.GTN_Reset(CORE);
            if (sRtn != 0)
            {
                Console.WriteLine("GTN_Reset error!\n");
                return false;
            }


            sRtn = GTN.mc.GTN_LoadConfig(CORE, _config.CardProfilePath);
            commandhandler("GTN_LoadConfig", sRtn);


            //清楚报警
            sRtn = GTN.mc.GTN_ClrSts(CORE, 1, 8);
            commandhandler("GTN_ClrSts", sRtn);


            for (int i = 0; i < _config.AxisCount; i++)
            {
                //if (i >= 4)
                //    break;
                int aixsID = i+1;

                double StopDeceleration = MMToPulse(aixsID, _config.AxisParams[aixsID - 1].StopDeceleration)/(1000.0*1000.0);

                //减速停止加速度
                GTN.mc.GTN_SetStopDec(CORE, (short)aixsID, StopDeceleration, StopDeceleration);
            }

            _isInitialed = true;
            _isOpen = true;

            return true;
        }


        private bool WaitEcatReady(int timeOut)//单位ms
        {
            var now = Environment.TickCount;

            do
            {
                Thread.Sleep(10);
                // 读取EtherCAT总线状态
                short sEcatSts;
                int sRtn = GTN.mc.GTN_IsEcatReady(CORE, out sEcatSts);
                if (sEcatSts == 1)
                {
                    return true;
                }
            } while (Environment.TickCount - now < timeOut);

            return false;
        }



        public bool IsMoving(int Axis_ID)
        {
            Axis_ID = _config.AxisParams[Axis_ID].AxisID;

            int iAxisSts;   				// 轴状态
            uint uiClock;                   // 控制器时钟

            // 读取轴状态 
            short sRtn = GTN.mc.GTN_GetSts(CORE, (short)Axis_ID, out iAxisSts, 1, out uiClock);
            commandhandler("GTN_GetSts", sRtn);


            // 规划器正在运动标志
            if ((iAxisSts & 0x400) != 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool LoadSystemFile()
        {
            short sRtn = GTN.mc.GTN_LoadConfig(CORE, _config.CardProfilePath);
            commandhandler("GTN_LoadConfig", sRtn);

            return sRtn == 0 ? true : false;
        }

        public int ManualTrigger(int channel)
        {
            throw new NotImplementedException();

        }

        public bool MoveAxisToAbsolute(int Axis_ID, double Position, double fVel, bool isAuto = true)
        {
            bool isok = false;
            GetHomeStatue(Axis_ID, ref isok);

            if (!isok)
            {
                Console.WriteLine("还没有回原点，不能绝对定位");
                return false;
            }


            Axis_ID = _config.AxisParams[Axis_ID].AxisID;

            double diffValue = _config.AxisParams[Axis_ID - 1].AxisDiffValue;

            int iAxisSts;   				// 轴状态
            uint uiClock;                   // 控制器时钟
            // 读取轴状态 
            short sRtn = GTN.mc.GTN_GetSts(CORE, (short)Axis_ID, out iAxisSts, 1, out uiClock);
            commandhandler("GTN_GetSts", sRtn);

            // 正向限位
            if ((iAxisSts & 0x20) != 0)
            {
                sRtn = GTN.mc.GTN_ClrSts(CORE, (short)Axis_ID, 1);

            }
            // 负向限位
            if ((iAxisSts & 0x40) != 0)
            {
                sRtn = GTN.mc.GTN_ClrSts(CORE, (short)Axis_ID, 1);
            }






            GTN.mc.TTrapPrm trap;
            

            short axis = (short)Axis_ID;

            sRtn = GTN.mc.GTN_PrfTrap(CORE, axis); // 设置为点位运动模式
            commandhandler("GTN_PrfTrap", sRtn);

            //设置定位参数
            trap.acc = MMToPulse(Axis_ID, _config.AxisParams[Axis_ID - 1].Acceleration) / (1000.0 * 1000.0);
            trap.dec = MMToPulse(Axis_ID, _config.AxisParams[Axis_ID - 1].StopDeceleration) / (1000.0 * 1000.0);
            trap.smoothTime = 10;//平滑时间，取值范围0-50；
            trap.velStart = MMToPulse(Axis_ID, _config.AxisParams[Axis_ID - 1].StartVelocity) / 1000.0;

            sRtn = GTN.mc.GTN_SetTrapPrm(CORE, axis, ref trap); // 设置点位运动参数
            commandhandler("GTN_SetTrapPrm", sRtn);

            //当量转换
            fVel = MMToPulse(Axis_ID, fVel)/1000.0;
            Position= MMToPulse(Axis_ID, Position);
            if (diffValue != 0)
            {
                //添加补偿
                Position += diffValue;
            }
            sRtn = GTN.mc.GTN_SetVel(CORE, axis, fVel);  // 设置目标速度
            commandhandler("GTN_SetVel", sRtn);
            sRtn = GTN.mc.GTN_SetPos(CORE, axis, (int)Position);  // 设置目标位置
            commandhandler("GTN_SetPos", sRtn);
            sRtn = GTN.mc.GTN_Update(CORE, 1 << (axis - 1));    // 更新轴运动
            commandhandler("GTN_Update", sRtn);

            return sRtn == 0 ? true : false;
        }

        public bool MoveAxisToReletive(int Axis_ID, double Position, double fVel)
        {
            //uint clk;
            //double pos=0;
            ////short sRtn = GTN.mc.GTN_GetEncPos(CORE, (short)Axis_ID, out pos, 1, out clk);
            //GetAxisPosition(Axis_ID, ref pos);

            //pos = pos + Position;

            //MoveAxisToAbsolute(Axis_ID, pos, fVel);

            //return true;

            Axis_ID = _config.AxisParams[Axis_ID].AxisID;



            int iAxisSts;   				// 轴状态
            uint uiClock;                   // 控制器时钟
            // 读取轴状态 
            short sRtn = GTN.mc.GTN_GetSts(CORE, (short)Axis_ID, out iAxisSts, 1, out uiClock);
            commandhandler("GTN_GetSts", sRtn);

            // 正向限位
            if ((iAxisSts & 0x20) != 0)
            {
                sRtn = GTN.mc.GTN_ClrSts(CORE, (short)Axis_ID, 1);

            }
            // 负向限位
            if ((iAxisSts & 0x40) != 0)
            {
                sRtn = GTN.mc.GTN_ClrSts(CORE, (short)Axis_ID, 1);
            }


            GTN.mc.TTrapPrm trap;
            double pos = 0;

            short axis = (short)Axis_ID;

            sRtn = GTN.mc.GTN_PrfTrap(CORE, axis); // 设置为点位运动模式
            commandhandler("GTN_PrfTrap", sRtn);

            //设置定位参数

            double acc= MMToPulse(Axis_ID, _config.AxisParams[Axis_ID - 1].Acceleration) / (1000.0 * 1000.0);
            double dec= MMToPulse(Axis_ID, _config.AxisParams[Axis_ID - 1].StopDeceleration) / (1000.0 * 1000.0);
            double velStart= MMToPulse(Axis_ID, _config.AxisParams[Axis_ID - 1].StartVelocity) / 1000.0;

            trap.acc = acc;
            trap.dec = dec;
            trap.smoothTime = 10;//平滑时间，取值范围0-50；
            trap.velStart = velStart;

            sRtn = GTN.mc.GTN_SetTrapPrm(CORE, axis, ref trap); // 设置点位运动参数
            commandhandler("GTN_SetTrapPrm", sRtn);

            //当量转换
            fVel = MMToPulse(Axis_ID, fVel)/1000.0;
            Position = MMToPulse(Axis_ID, Position);

            //获取规划位置
            sRtn += GTN.mc.GTN_GetPrfPos(CORE, (short)Axis_ID, out pos, 1, out uiClock);
            commandhandler("GTN_GetEncPos", sRtn);

            Position = Position + pos;//计算相对最终位置

            sRtn = GTN.mc.GTN_SetVel(CORE, axis, fVel);  // 设置目标速度
            commandhandler("GTN_SetVel", sRtn);
            sRtn = GTN.mc.GTN_SetPos(CORE, axis, (int)Position);  // 设置目标位置
            commandhandler("GTN_SetPos", sRtn);
            sRtn = GTN.mc.GTN_Update(CORE, 1 << (axis - 1));    // 更新轴运动
            commandhandler("GTN_Update", sRtn);

            return sRtn == 0 ? true : false;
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
            if (IsOpen) return true;

            // 打开运动控制器
            short sRtn = GTN.mc.GTN_Open(5, 1);
            if (sRtn != 0)
            {
                Console.WriteLine("Failure to access card!\n");
                return false;
            }
            else
            {
                return true;
            }
        }

        public bool ReadBatch(int Mod_No, int Port_No, ref uint InPutStatue)
        {
            throw new NotImplementedException();
        }

        public bool ReadBathchOut(int Mod_No, int Port_No, ref uint OutPutStatue)
        {
            throw new NotImplementedException();
        }

        public bool ReadIO(int nBit, out int sts)
        {
            byte[] byDInput = new byte[2];
            sts = 0;
            ushort station = (ushort)_config.StartStationIO;


            if(nBit>=16)
            {
                station++;
                nBit = nBit % 16;
            }
            // 读取数字量模块的输入值
            short sRtn = GTN.mc.GTN_EcatIOReadInput(CORE, station, 2, 2, out byDInput[0]);
            commandhandler("GTN_EcatIOReadInput", sRtn);
            Console.Write("DI: {1} {0}\n", Convert.ToString(byDInput[0], 2), Convert.ToString(byDInput[1], 2));
            if(nBit<8)
            {
                sts = (byDInput[0] >> nBit) & 0x01;
            }
            else if(nBit>=8 && nBit<16)
            {
                nBit = nBit - 8;
                sts = (byDInput[1] >> nBit) & 0x01;
            }
            return sRtn == 0 ? true : false;
        }

        public bool ReadOutPutIO(int nBit, out int sts)
        {
            throw new NotImplementedException();
        }

        public bool ResetAxisStatus(int axis)
        {
            axis = _config.AxisParams[axis].AxisID;

            // 系统复位
            short sRtn = GTN.mc.GTN_ClrSts(CORE, (short)axis, 1);
            if (sRtn != 0)
            {
                Console.WriteLine("GTN_ClrSts error!\n");
                return false;
            }
            else
            {
                return true;
            }
        }

        public bool ResetStatus()
        {
            // 系统复位
            short sRtn = GTN.mc.GTN_Reset(CORE);
            if (sRtn != 0)
            {
                Console.WriteLine("GTN_Reset error!\n");
                return false;
            }
            else
            {
                return true;
            }
        }

        public bool ScanField()
        {
            // 系统复位
            short sRtn = GTN.mc.GTN_Reset(CORE);
            commandhandler("GTN_Reset", sRtn);

            return sRtn==0 ? true:false;
        }

        public bool SetAxisParameters(int axis)
        {
            if (!_isInitialed) return false;

            uint uiClock;

            short AXIS = (short)axis;

            short sRtn;

            int Val;


            //GTN.mc.GTN_SetSoftLimitMode(CORE, AXIS, 1);
            ////设置正负软极限
            //GTN.mc.GTN_SetSoftLimit(CORE, AXIS, (int)MMToPulse(AXIS, _config.AxisParams[axis-1].PelPos), (int)MMToPulse(AXIS, _config.AxisParams[axis-1].MelPos));


            ////减速停止加速度
            //double StopDeceleration = MMToPulse(AXIS, _config.AxisParams[axis - 1].StopDeceleration);
            //GTN.mc.GTN_SetStopDec(CORE, AXIS, StopDeceleration, StopDeceleration);



            return true;
        }

        public bool SetHomeStatue(int Axis_ID, bool isOk)
        {
            Axis_ID = _config.AxisParams[Axis_ID].AxisID;

            _config.AxisParams[Axis_ID - 1].isHomed = isOk?1:0;

            return true;
        }

        public bool StartJOGMove(int Axis_ID, Direction dir, double fVel)
        {
            Axis_ID = _config.AxisParams[Axis_ID].AxisID;

            GTN.mc.TJogPrm jog;
            short sRtn;

            double vel;
            if (dir==Direction.Positive)
            {
                vel = fVel;
            }
            else
            {
                vel = -fVel;
            }

            short axis =(short) Axis_ID;

            sRtn = GTN.mc.GTN_PrfJog(CORE, axis); // 设置为Jog运动模式
            commandhandler("GTN_PrfJog", sRtn);

            //设置jog参数
            jog.acc = MMToPulse(Axis_ID, _config.AxisParams[Axis_ID - 1].Acceleration)/(1000.0*1000.0);
            jog.dec = MMToPulse(Axis_ID, _config.AxisParams[Axis_ID - 1].StopDeceleration) / (1000.0 * 1000.0);
            jog.smooth = _config.AxisParams[Axis_ID - 1].SFactor; //平滑系数，取值范围0-1
            sRtn = GTN.mc.GTN_SetJogPrm(CORE, axis, ref jog); // 设置Jog运动参数
            commandhandler("GTN_SetJogPrm", sRtn);

            vel = MMToPulse(Axis_ID, vel)/1000.0;

            sRtn = GTN.mc.GTN_SetVel(CORE, axis, vel);  // 设置目标速度
            commandhandler("GTN_SetVel", sRtn);
            sRtn = GTN.mc.GTN_Update(CORE, 1 << (axis - 1));    // 更新轴运动
            commandhandler("GTN_Update", sRtn);

            return sRtn == 0 ? true : false;
        }

        public bool Stop()
        {
            // 中断EtherCAT通讯
            short sRtn = GTN.mc.GTN_TerminateEcatComm(CORE);
            commandhandler("GTN_TerminateEcatComm", sRtn);
            // 关闭运动控制器
            sRtn = GTN.mc.GTN_Close();
            commandhandler("GTN_Close", sRtn);

            return sRtn == 0 ? true : false;
        }

        public bool StopAxis(int Axis_ID)
        {
            Axis_ID = _config.AxisParams[Axis_ID].AxisID;

            short sRtn = 0;

            //sRtn += GTN.mc.GTN_StopEcatHoming(CORE, (short)Axis_ID);   // 停止回原
            //commandhandler("GTN_StopEcatHoming", sRtn);

            sRtn = GTN.mc.GTN_Stop(CORE, 1 << (Axis_ID - 1), 0);   // 平滑停止
            commandhandler("GTN_Stop", sRtn);

           
            return sRtn == 0 ? true : false;
        }

        public bool StopJOGMove(int Axis_ID)
        {
            Axis_ID = _config.AxisParams[Axis_ID].AxisID;

            short sRtn = GTN.mc.GTN_Stop(CORE, 1 << (Axis_ID - 1), 0);   // 平滑停止
            commandhandler("GTN_Stop", sRtn);
            return sRtn == 0 ? true : false;
        }

        public bool WaitAllAxisHomeFinish(int WaitTime)
        {
            var now = Environment.TickCount;

            do
            {
                bool ret = false;

                // 读取轴状态 
                for (int i = 0; i < _config.AxisCount; i++)
                {
                    bool isOk = false;
                    int axis = i;
                    GetHomeStatue(axis, ref isOk);

                  

                    ret = ret || (!isOk);
                }


                if (!ret)
                {
                    return true;
                }


            } while (Environment.TickCount - now < WaitTime);

            return false;
        }


        public bool WaitAllAxisStop(int WaitTime)
        {
            var now = Environment.TickCount;

            do
            {
                bool ret=false;

                // 读取轴状态 
                for (int i = 0; i < _config.AxisCount; i++)
                {
                    int axis = i;
                    ret = ret || IsMoving(axis);
                }


                if(!ret)
                {
                    return true;
                }


            } while (Environment.TickCount - now < WaitTime);

            return false;
        }

        public bool WaitAxisStop(int Axis_ID, long WaitTime)
        {
            Axis_ID = _config.AxisParams[Axis_ID].AxisID;

            int iAxisSts;   				// 轴状态
            uint uiClock;                   // 控制器时钟

            var now = Environment.TickCount;

            do
            {
                // 读取轴状态 
                short sRtn = GTN.mc.GTN_GetSts(CORE, (short)Axis_ID, out iAxisSts, 1, out uiClock);
                commandhandler("GTN_GetSts", sRtn);


                // 规划器正在运动标志
                if ((iAxisSts & 0x400) == 0)
                {
                    return true;
                }


            } while (Environment.TickCount-now<WaitTime);

            return false;

        }

        public bool WaitAxisHomeFinish(int Axis_ID, long WaitTime)
        {
            var now = Environment.TickCount;
            if (Axis_ID >= _config.AxisCount)
                return false;
            do
            {
                bool ret = false;

                bool isOk = false;
                int axis = Axis_ID;
                GetHomeStatue(axis, ref isOk);



                ret = ret || (!isOk);
                // 读取轴状态 
               
                if (!ret)
                {
                    return true;
                }


            } while (Environment.TickCount - now < WaitTime);

            return false;
        }
        public bool WriteBatch(int Mod_No, int Port_No, uint OutPutStatue)
        {
            throw new NotImplementedException();
        }

        public bool WriteIO(int nBit, int sts)
        {
            ushort station = (ushort)_config.StartStationIO;
            //byte[] byDOutput = new byte[2];
            if (nBit >= 16)
            {
                station++;
                nBit = nBit % 16;
            }
            short sRtn = GTN.mc.GTN_EcatIOBitWriteOutput(CORE, station, 0, (short)nBit, (byte)sts);


            return sRtn == 0 ? true : false;

            //// 写入数字量模块的输出值
            //byDOutput[0] = 0x55;
            //byDOutput[1] = 0xAA;
            //sRtn += GTN.mc.GTN_EcatIOWriteOutput(CORE, (ushort)_config.StartStationIO, 2, 2, ref byDOutput[0]);
            //commandhandler("GTN_EcatIOWriteOutput", sRtn);
            ////Console.Write("DO: {1} {0}\n", Convert.ToString(byDOutput[0], 2), Convert.ToString(byDOutput[1], 2));


        }
        public bool GoHomeAxisWithOutAsync(int Axis, double homeShiftValue)
        {
            int Axis_ID = _config.AxisParams[Axis].AxisID;
            //ushort HomeSts;
            //GTN.mc.GTN_GetEcatHomingStatus(CORE, (short)Axis_ID, out HomeSts);


            // 必须处于伺服使能状态，切换到回零模式
            short sRtn = GTN.mc.GTN_SetHomingMode(CORE, (short)Axis_ID, 6);
            commandhandler("GTN_SetHomingMode", sRtn);
            // 设置回零参数
            //short method = 33;
            //double speed1 = 500000;
            short method = (short)_config.AxisParams[Axis_ID - 1].HomeMode;
            double speed1 = _config.AxisParams[Axis_ID - 1].HomeSpeed / 10.0;
            double speed2 = _config.AxisParams[Axis_ID - 1].HomeSpeed / 100.0;
            //double acc = _config.AxisParams[Axis_ID - 1].Acceleration;
            double acc = speed1 * 10.0;

            speed1 = MMToPulse(Axis_ID, speed1);
            speed2 = MMToPulse(Axis_ID, speed2);
            acc = MMToPulse(Axis_ID, acc);

            Int32 offset = 0;
            ushort probeFunc = 0;
            sRtn = GTN.mc.GTN_SetEcatHomingPrm(CORE, (short)Axis_ID, method, speed1, speed2, acc, offset, probeFunc);
            commandhandler("GTN_SetEcatHomingPrm", sRtn);
            // 启动回零
            sRtn = GTN.mc.GTN_StartEcatHoming(CORE, (short)Axis_ID);
            commandhandler("GTN_StartEcatHoming", sRtn);

            SetHomeStatue(Axis_ID - 1, false);


            ushort usHomeSts;
            do
            {
                sRtn = GTN.mc.GTN_GetEcatHomingStatus(CORE, (short)Axis_ID, out usHomeSts);
                commandhandler("GTN_GetEcatHomingStatus", sRtn);

                if (sRtn != 0)
                {
                    Console.WriteLine("轴{0}回零失败 ", Axis_ID);
                    return false;
                }

            } while (3 != usHomeSts);   // 等待搜索原点完成
            Thread.Sleep(300);//等待轴稳定
            sRtn = GTN.mc.GTN_SetHomingMode(CORE, (short)Axis_ID, 8); // 切换到位置控制模式
                                                                      //原点偏移量
            if (_config.AxisParams[Axis_ID - 1].HomeShift + homeShiftValue != 0)
            {
                MoveAxisToReletive(Axis, _config.AxisParams[Axis_ID - 1].HomeShift + homeShiftValue, _config.AxisParams[Axis_ID - 1].HomeSpeed);
                WaitAxisStop(Axis, 20000);

            }
            Thread.Sleep(100);
            //控制器内部编码器计数清零
            GTN.mc.GTN_ZeroPos(CORE, (short)Axis_ID, 1);

            //回零标识位置位
            SetHomeStatue(Axis_ID - 1, true);


            commandhandler("GTN_SetHomingMode", sRtn);

            // 系统复位(可能会碰到极限，所以清楚报警)
            sRtn = GTN.mc.GTN_ClrSts(CORE, (short)Axis_ID, 1);

            return sRtn == 0 ? true : false;
        }
    
    }
}
