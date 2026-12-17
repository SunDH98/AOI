using Leadshine.SMC.IDE.Motion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MotionCard.Leadshine
{
    class MotionCard_Leadshine //: IMotionCard
    {
        private ushort _ConnectNo = 0;
        public bool Initialized
        {
            get
            {
                throw new NotImplementedException();
            }
        }

        public bool IsOpen
        {
            get
            {
                throw new NotImplementedException();
            }
        }

        public int Status
        {
            get
            {
                throw new NotImplementedException();
            }
        }

        public bool AxisPower(int axis, bool onOrOff)
        {
            if(onOrOff)
            {
                LTSMC.smc_write_sevon_pin(_ConnectNo, (ushort)axis, 1);//打开伺服使能
            }
            else
            {
                LTSMC.smc_write_sevon_pin(_ConnectNo, (ushort)axis, 0);//关闭伺服使能
            }
            throw new NotImplementedException();
        }

        public bool Close()
        {
            throw new NotImplementedException();
        }

        public bool EmegencyStop()
        {
            throw new NotImplementedException();
        }

        public bool GetAxisParameter(int Axis_ID, MotorParmeter cardparameter, ref double ParameterValue)
        {
            throw new NotImplementedException();
        }

        public bool GetAxisPosition(int Axis_ID, ref double Position)
        {
            throw new NotImplementedException();
        }

        public bool GetAxisStatus(int Axis_ID, ref int status)
        {
            throw new NotImplementedException();
        }

        public bool GoHome()
        {
            throw new NotImplementedException();
        }

        public bool GoHomeAxis(int Axis_ID)
        {
            throw new NotImplementedException();
        }

        public bool GoHomeSmart(int Axis_ID)
        {
            throw new NotImplementedException();
        }

        public bool Initialize()
        {
            short res = LTSMC.smc_board_init(_ConnectNo, 2, "192.168.5.11", 115200);//连接控制器

            return (res == 0 ? true : false);
        }

        public bool LoadSystemFile(string path)
        {
            throw new NotImplementedException();
        }

        public int ManualTrigger(int channel)
        {
            throw new NotImplementedException();
        }

        public bool MoveAxisToAbsolute(int Axis_ID, double Position, double fVel)
        {
            throw new NotImplementedException();
        }

        public bool MoveAxisToReletive(int Axis_ID, double Position, double fVel)
        {
            throw new NotImplementedException();
        }

        public bool MoveMultiAxisToAbsolute(int[] AxisArray, double[] Position, double fVel)
        {
            throw new NotImplementedException();
        }

        public bool MoveMultiAxisToReletive(int[] AxisArray, double[] Position, double fVel)
        {
            throw new NotImplementedException();
        }

        public bool Open()
        {
            throw new NotImplementedException();
        }

        public bool PosTriggerOff()
        {
            throw new NotImplementedException();
        }

        public bool PosTriggerOn(int axis, double[] positions)
        {
            throw new NotImplementedException();
        }

        public bool PosTriggerOn(int axis, double startPos, int times, double disInterval)
        {
            throw new NotImplementedException();
        }

        public bool ReadOutPutIO(int nBit, out int sts)
        {
            throw new NotImplementedException();
        }

        public bool IsMoving(int Axis_ID)
        {
            throw new NotImplementedException();
        }
        public bool ReadIO(int nBit, out int sts)
        {
            throw new NotImplementedException();
        }

        public bool ResetAxisStatus(int axis)
        {
            throw new NotImplementedException();
        }

        public bool ResetStatus()
        {
            throw new NotImplementedException();
        }

        public bool SetAxisParameters(int axis, AxisConfig cardparameter)
        {
            throw new NotImplementedException();
        }

        public bool SetAxisZero(int Axis_ID)
        {
            throw new NotImplementedException();
        }

        public bool SetZero()
        {
            throw new NotImplementedException();
        }

        public bool StartJOGMove(int Axis_ID, Direction dir, double fVel)
        {
            throw new NotImplementedException();
        }

        public bool Stop()
        {
            throw new NotImplementedException();
        }

        public bool StopAxis(int Axis_ID)
        {
            throw new NotImplementedException();
        }

        public bool StopJOGMove(int Axis_ID)
        {
            throw new NotImplementedException();
        }

        public bool WaitAxisStop(int Axis_ID, long WaitTime)
        {
            throw new NotImplementedException();
        }

        public bool WaitStop()
        {
            throw new NotImplementedException();
        }

        public bool WriteIO(int nBit, int sts)
        {
            throw new NotImplementedException();
        }

        // 标准IO接口
        public bool ReadInPut(int stationNo, int portNo, int nBit, out int sts) { sts = 0; return false; }

        public bool ReadOutPut(int stationNo, int portNo, int nBit, out int sts) { sts = 0; return false; }

        public bool WriteOutPut(int stationNo, int portNo, int nBit, int sts) { sts = 0; return false; }
    }
}
