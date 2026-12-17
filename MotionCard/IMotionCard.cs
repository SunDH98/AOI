/****************************************************************************/
/*  Department  :   AOI Hans*Laser                                          */
/*  File Name   :   IMotionCard.cs                                          */
/*  Purpose     :   Motion card Module                                      */
/*  Date        :   2018/7/19                                               */
/*  Programmer  :   ZhouF	                                                */
/****************************************************************************/
namespace MotionCard
{
    public interface  IMotionCard
    {
        //int Status { get;  }
        bool Initialized { get;  }
        bool IsOpen { get;  }
        


        bool Open();

        bool Close();

        bool Initialize();

        bool ScanField();

        bool AxisPower(int axis, bool onOrOff);

        bool ResetAxisStatus(int axis);

        bool ResetStatus();

        bool LoadSystemFile();

        bool SetAxisParameters(int axis);

        bool GetAxisParameter(int Axis_ID, MotorParmeter cardparameter, ref double ParameterValue);

        bool GetAxisStatus(int Axis_ID, ref int status);
        //bool GetAxisStatus(int Axis_ID, ref AxisSensorStatus status);

        bool MoveAxisToAbsolute(int Axis_ID, double Position, double fVel,bool isAuto = true);

        bool MoveAxisToReletive(int Axis_ID, double Position, double fVel);

        bool MoveMultiAxisToAbsolute(int[] AxisArray, double[] Position, double fVel);

        bool MoveMultiAxisToReletive(int[] AxisArray, double[] Position, double fVel);

        int ManualTrigger(int channel);

        bool Stop();

        bool StopAxis(int Axis_ID);

        bool GoHomeAxis(int Axis_ID);

        bool StartJOGMove(int Axis_ID,Direction dir, double fVel);

        bool StopJOGMove(int Axis_ID);

        bool GetAxisPosition(int Axis_ID, ref double Position);
        bool WaitAllAxisHomeFinish(int WaitTime);

        bool WaitAxisHomeFinish(int Axis_ID, long WaitTime);
        bool  WaitAxisStop(int Axis_ID,  long WaitTime);

        bool WaitAllAxisStop(int WaitTime);

        bool IsMoving(int Axis_ID);

        //新增

        bool ReadOutPutIO(int nBit, out int sts);

        bool ReadIO(int nBit, out int sts);

        bool WriteIO(int nBit, int sts);

        bool SetHomeStatue(int Axis_ID, bool isOk);

        bool GetHomeStatue(int Axis_ID, ref bool isOk);


        bool ReadBatch(int Mod_No, int Port_No, ref uint InPutStatue);

        bool WriteBatch(int Mod_No, int Port_No, uint OutPutStatue);

        bool ReadBathchOut(int Mod_No, int Port_No, ref uint OutPutStatue);

        //// 标准IO接口
        //bool ReadInPut(int stationNo, int portNo, int nBit, out int sts);

        //bool ReadOutPut(int stationNo, int portNo, int nBit, out int sts);

        //bool WriteOutPut(int stationNo, int portNo, int nBit, int sts);

    }


}
