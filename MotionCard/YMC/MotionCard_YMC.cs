/****************************************************************************/
/*  Department  :   AOI Hans*Laser                                          */
/*  Purpose     :   LightSourceControl Module                               */
/*  Date        :   2018/9/17                                               */
/*  Programmer  :   LiuD	                                                */
/****************************************************************************/


using MotionAPI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MotionCard.YMC
{
    class MotionCard_YMC //: IMotionCard
    {
        MotionCardConfig _config;

        public MotionCard_YMC(MotionCardConfig config)
        {
            _config = config;
            //============================================================================ To Contents of Processing
            // Establishes the communications with the Machine Controller.
            // Must be called for each thread.
            //============================================================================
            ComDevice.ComDeviceType = (UInt16)CMotionAPI.ApiDefs.COMDEVICETYPE_PCI_MODE;
            ComDevice.PortNumber = 1;
            ComDevice.CpuNumber = (UInt16)3;  //cpuno;
            ComDevice.NetworkNumber = 0;
            ComDevice.StationNumber = 0;
            ComDevice.UnitNumber = 0;
            ComDevice.IPAddress = "";
            ComDevice.Timeout = 10000;

            //轴卡参数获取
            i = 0;
            VelData[i] = (int)_config.AxisParams[i].MaxAutoVelocity;
            AccData[i] = (int)_config.AxisParams[i].Acceleration;
            DecData[i] = (int)_config.AxisParams[i].StopDeceleration;
            PosData[i] = 0;
            i = 1;
            VelData[i] = (int)_config.AxisParams[i].MaxAutoVelocity;
            AccData[i] = (int)_config.AxisParams[i].Acceleration;
            DecData[i] = (int)_config.AxisParams[i].StopDeceleration;
            PosData[i] = 0;
            i = 2;
            VelData[i] = (int)_config.AxisParams[i].MaxAutoVelocity;
            AccData[i] = (int)_config.AxisParams[i].Acceleration;
            DecData[i] = (int)_config.AxisParams[i].StopDeceleration;
            PosData[i] = 0;

            for (i = 0; i < (short)3; i++)
            {
                // Motion data setting
                MotionData[i].CoordinateSystem = (Int16)CMotionAPI.ApiDefs.WORK_SYSTEM;
                MotionData[i].MoveType = (Int16)CMotionAPI.ApiDefs.MTYPE_RELATIVE;
                MotionData[i].VelocityType = (Int16)CMotionAPI.ApiDefs.VTYPE_UNIT_PAR;
                MotionData[i].AccDecType = (Int16)CMotionAPI.ApiDefs.ATYPE_TIME;
                MotionData[i].FilterType = (Int16)CMotionAPI.ApiDefs.FTYPE_S_CURVE;
                MotionData[i].DataType = 0;
                /* Not Use MotionData[i].MaxVelocity      = NULL; */
                MotionData[i].Acceleration = AccData[i];
                MotionData[i].Deceleration = DecData[i];
                MotionData[i].FilterTime = 10;
                MotionData[i].Velocity = VelData[i];
                /* Not Use MotionData[i].ApproachVelocity = NULL; */
                /* Not Use MotionData[i].CreepVelocity    = NULL; */

                // Position data setting
                Pos[i].DataType = (UInt16)CMotionAPI.ApiDefs.DATATYPE_IMMEDIATE;
                Pos[i].PositionData = PosData[i];

                // By setting the completion attribute to "COMMAND_STARTED (starting the command)," 
                // the control returns to the application immediately after positioning command execution.
                WaitForCompletion[i] = (UInt16)CMotionAPI.ApiDefs.COMMAND_STARTED;
            }

        }

        UInt32 g_hController = 0;    // Controller handle
        UInt32[] g_hDevice = new UInt32[3];  // Device handle
        // Definition of Motion API Variables
        CMotionAPI.COM_DEVICE ComDevice;                                  // The ymcOpenController setting structure
        UInt32[] hAxis = new UInt32[3];                      // Axis handle (for 3 axis)
        UInt32[] lhAxis = new UInt32[3];                     // Axis handle
        CMotionAPI.MOTION_DATA[] MotionData = new CMotionAPI.MOTION_DATA[3]; // MOTION_DATA structure (for 3 axes)
        CMotionAPI.POSITION_DATA[] Pos = new CMotionAPI.POSITION_DATA[3];      // POSITION_DATA structure (for 3 axes)
        UInt16[] WaitForCompletion = new UInt16[3];          // Completion attribute storage variable (for 3 axes)
        UInt32 rc;                                         // Motion API return value
        Int16 i;                                          // Index of number of axes
        String AxisName;                                   // Axis name
        Int32[] VelData = new Int32[3];                     // Speed storage variable (for 3 axes)
        Int32[] PosData = new Int32[3];                     // Target position storage variable (for 3 axes)
        Int32[] AccData = new Int32[3];                     // Acceleration storage variable (for 3 axes)
        Int32[] DecData = new Int32[3];                     // Deceleration storage variable (for 3 axes)

        

        bool _isOpen = false;
        public bool IsOpen { get { return _isOpen; } }
        bool _isInitialed = false;
        public bool Initialized { get { return _isInitialed; } }
        int _status;
        public int Status { get { return _status; } }


        public bool AxisPower(int axis, bool onOrOff)
        {
            
            rc = CMotionAPI.ymcServoControl(g_hDevice[axis], (UInt16)CMotionAPI.ApiDefs.SERVO_ON, 5000);
            if (rc != CMotionAPI.MP_SUCCESS)
            {
                //MessageBox.Show(String.Format("Error ymcServoControl ON \nErrorCode [ 0x{0} ]", rc.ToString("X")));
                return false;
            }
            return true;
        }

        public bool Close()
        {
            throw new NotImplementedException();
        }

        public int ManualTrigger(int channel)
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
            CMotionAPI.MOTION_DATA[] tempMotionData = new CMotionAPI.MOTION_DATA[1]; // MOTION_DATA structure
            CMotionAPI.POSITION_DATA[] tempPos = new CMotionAPI.POSITION_DATA[1];      // POSITION_DATA structure
            UInt16[] HomeMethod = new UInt16[1];     // Zero point return method
            UInt16[] Direction = new UInt16[1];     // Moving direction
            UInt16[] WaitForCompletion = new UInt16[1];    // Completion attribute storage variable

            tempMotionData[0].VelocityType = (Int16)CMotionAPI.ApiDefs.VTYPE_UNIT_PAR;    // Speed [reference unit/s]
            tempMotionData[0].AccDecType = (Int16)CMotionAPI.ApiDefs.ATYPE_TIME;        // Time constant specified [ms]
                                                                                        /* Not Use MotionData[0].FilterType       = NULL; */
            tempMotionData[0].DataType = 0;                 // All parameters directly specified                                                        /* MotionData[0].MaxVelocity              = NULL; */
            tempMotionData[0].Acceleration = 10000;               // Acceleration time constant [ms] 
            tempMotionData[0].Deceleration = 10000;               // Deceleration time constant [ms]
            tempMotionData[0].ApproachVelocity = 10000;     // Approach speed [reference unit/s]
            tempMotionData[0].CreepVelocity = 10000;        // Creep speed [reference unit/s]
            tempPos[0].DataType = (UInt16)CMotionAPI.ApiDefs.DATATYPE_IMMEDIATE;

            tempPos[0].PositionData = 10000;
            HomeMethod[0] = (UInt16)CMotionAPI.ApiDefs.HMETHOD_C;     // Zero point return method
            Direction[0] = (UInt16)CMotionAPI.ApiDefs.DIRECTION_POSITIVE;     // Moving direction

            // By setting the completion attribute to "COMMAND_STARTED (starting the command),"
            // the control returns to the application immediately after positioning command execution. 
            WaitForCompletion[0] = (UInt16)CMotionAPI.ApiDefs.COMMAND_STARTED;

            rc = CMotionAPI.ymcMoveHomePosition(g_hDevice[Axis_ID], tempMotionData, tempPos, HomeMethod, Direction, 0, "Start", WaitForCompletion, 0);
            if (rc != CMotionAPI.MP_SUCCESS)
            {
                return false;
            }
            return true;
        }

        public bool GoHomeSmart(int Axis_ID)
        {
            throw new NotImplementedException();
        }

        public bool Initialize()
        {
            rc = CMotionAPI.ymcClearAllAxes();
            if (rc != CMotionAPI.MP_SUCCESS)
            {
                //MessageBox.Show(String.Format("Error ClearAllAxes \nErrorCode [ 0x{0} ]", rc.ToString("X")));
                return false;
            }

            for (int i = 0; i < (Int16)3; i++)
            {               
                string  AxisName = "Axis-" + (i + 1);
                rc = CMotionAPI.ymcDeclareAxis(1, 0, 3, (UInt16)(i + 1), (UInt16)(i + 1), (UInt16)CMotionAPI.ApiDefs.REAL_AXIS, AxisName, ref hAxis[i]);
                if (rc != CMotionAPI.MP_SUCCESS)
                {
                    //MessageBox.Show(String.Format("Error ymcDeclareAxis \nErrorCode [ 0x{0} ]", rc.ToString("X")));
                    return false;
                }
            }

            // Creates a device handle using the axis handle obtained by the ymcDeclareAxis.
            // The following sets the number of connected axes as one device.
            // The device handle is needed for each thread.
            // Therefore, the device handle created here cannot be used for any other thread.
            //============================================================================
            for (i = 0; i < 3; i++)
            {
                lhAxis[0] = hAxis[i];
                rc = CMotionAPI.ymcDeclareDevice(1, lhAxis, ref g_hDevice[i]);
                if (rc != CMotionAPI.MP_SUCCESS)
                {                   
                    return false;
                }
            }

            bool suc = true;
            for (int i = 0; i < 3; i++)
            {
                if (!AxisPower(i, true)) suc = false;
            }
            _isInitialed = suc;
            return suc;

        }

        public bool LoadSystemFile(string path)
        {
            throw new NotImplementedException();
        }

        public bool MoveAxisToAbsolute(int Axis_ID, double Position, double fVel)
        {
            PosData[Axis_ID] = (int)Position;
            VelData[Axis_ID] = (int)fVel;

            CMotionAPI.MOTION_DATA[] tempMotionData = new CMotionAPI.MOTION_DATA[1];
            CMotionAPI.POSITION_DATA[] tempPos = new CMotionAPI.POSITION_DATA[1];
            tempMotionData[0].CoordinateSystem = (Int16)CMotionAPI.ApiDefs.WORK_SYSTEM;

            tempMotionData[0].MoveType = (Int16)CMotionAPI.ApiDefs.MTYPE_ABSOLUTE;

            tempMotionData[0].VelocityType = (Int16)CMotionAPI.ApiDefs.VTYPE_UNIT_PAR;
            tempMotionData[0].AccDecType = (Int16)CMotionAPI.ApiDefs.ATYPE_TIME;
            tempMotionData[0].FilterType = (Int16)CMotionAPI.ApiDefs.FTYPE_S_CURVE;
            tempMotionData[0].DataType = 0;
            /* Not Use MotionData[i].MaxVelocity      = NULL; */
            tempMotionData[0].Acceleration = AccData[Axis_ID];
            tempMotionData[0].Deceleration = DecData[Axis_ID];
            tempMotionData[0].FilterTime = 10;
            tempMotionData[0].Velocity = VelData[Axis_ID];
            /* Not Use MotionData[i].ApproachVelocity = NULL; */
            /* Not Use MotionData[i].CreepVelocity    = NULL; */

            // Position data setting
            tempPos[i].DataType = (UInt16)CMotionAPI.ApiDefs.DATATYPE_IMMEDIATE;
            tempPos[i].PositionData = PosData[Axis_ID];


            rc = CMotionAPI.ymcMoveDriverPositioning(g_hDevice[Axis_ID], tempMotionData, tempPos, 0, "Start", WaitForCompletion, 0);
            if (rc != CMotionAPI.MP_SUCCESS)
            {
                return false;
            }
            return true;
        }

        public bool MoveAxisToReletive(int Axis_ID, double Position, double fVel)
        {
            PosData[Axis_ID] = (int)Position;
            VelData[Axis_ID] = (int)fVel;

            CMotionAPI.MOTION_DATA[] tempMotionData = new CMotionAPI.MOTION_DATA[1];
            CMotionAPI.POSITION_DATA[] tempPos = new CMotionAPI.POSITION_DATA[1];
            tempMotionData[0].CoordinateSystem = (Int16)CMotionAPI.ApiDefs.WORK_SYSTEM;

            tempMotionData[0].MoveType = (Int16)CMotionAPI.ApiDefs.MTYPE_RELATIVE;

            tempMotionData[0].VelocityType = (Int16)CMotionAPI.ApiDefs.VTYPE_UNIT_PAR;
            tempMotionData[0].AccDecType = (Int16)CMotionAPI.ApiDefs.ATYPE_TIME;
            tempMotionData[0].FilterType = (Int16)CMotionAPI.ApiDefs.FTYPE_S_CURVE;
            tempMotionData[0].DataType = 0;
            /* Not Use MotionData[i].MaxVelocity      = NULL; */
            tempMotionData[0].Acceleration = AccData[Axis_ID];
            tempMotionData[0].Deceleration = DecData[Axis_ID];
            tempMotionData[0].FilterTime = 10;
            tempMotionData[0].Velocity = VelData[Axis_ID];
            /* Not Use MotionData[i].ApproachVelocity = NULL; */
            /* Not Use MotionData[i].CreepVelocity    = NULL; */

            // Position data setting
            tempPos[i].DataType = (UInt16)CMotionAPI.ApiDefs.DATATYPE_IMMEDIATE;
            tempPos[i].PositionData = PosData[Axis_ID];

            rc = CMotionAPI.ymcMoveDriverPositioning(g_hDevice[Axis_ID], tempMotionData, tempPos, 0, "Start", WaitForCompletion, 0);
            if (rc != CMotionAPI.MP_SUCCESS)
            {
                return false;
            }
            return true;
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
            
            CMotionAPI.COM_DEVICE ComDevice;

            //============================================================================ To Contents of Processing
            // Sets the ymcOpenController parameters.		
            //============================================================================
            ComDevice.ComDeviceType = (UInt16)CMotionAPI.ApiDefs.COMDEVICETYPE_PCI_MODE;
            ComDevice.PortNumber = 1;
            //ComDevice.CpuNumber = (UInt16)spn_CpuNo.Value;	//cpuno;
            ComDevice.CpuNumber = 1;
            ComDevice.NetworkNumber = 0;
            ComDevice.StationNumber = 0;
            ComDevice.UnitNumber = 0;
            ComDevice.IPAddress = "";
            ComDevice.Timeout = 10000;

            rc = CMotionAPI.ymcOpenController(ref ComDevice, ref g_hController);
            if (rc != CMotionAPI.MP_SUCCESS)
            {
                //MessageBox.Show(String.Format("Error ymcOpenController Board 1 \nErrorCode [ 0x{0} ]", rc.ToString("X")));
                return false;
            }

            //============================================================================ To Contents of Processing
            // Sets the motion API timeout. 		
            //============================================================================
            rc = CMotionAPI.ymcSetAPITimeoutValue(30000);
            if (rc != CMotionAPI.MP_SUCCESS)
            {
                //MessageBox.Show(String.Format("Error ymcSetAPITimeoutValue \nErrorCode [ 0x{0} ]", rc.ToString("X")));
                return false;
            }

            return true;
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
            VelData[axis] = (int)cardparameter.MaxManualVelocity;                                        
            AccData[axis] = (int)cardparameter.Acceleration;                     
            DecData[axis] = (int)cardparameter.StopDeceleration;
            MotionData[axis].Acceleration = AccData[axis];
            MotionData[axis].Deceleration = DecData[axis];
            MotionData[axis].Velocity     = VelData[axis];
            return true;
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
