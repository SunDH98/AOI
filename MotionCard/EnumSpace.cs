using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotionCard
{
    public enum MCardType
    {
        凌华,
        固高,
        固高总线,
        安川总线,
        凌华总线,
        雷赛
        
    }

    public enum AxisUnit
    {
        PULSE,
        MM
    }
    public enum MotionType
    {
        Motion_Absolute,
        Motion_Relative
    }
    public enum MotorParmeter
    {
        Speed,
        Accelerate,
        Decelerate,
        MaxSpeed,
        StartSpeed,
        MaxLimitPosition,
        MinLimitPosition

    }
    public enum Direction
    {
        Positive=0,
        Negative=1
    }
    public enum AxisStatus
    {
        ServoOFF,
        Moving,
        Reach,
        Alarm,
        Error,
        Emergency,
        Stop
    }
    public enum AxisMotionStatus
    {
        Moving,
        Stop,
        ErrorStop
    }

    public struct AxisSensorStatus
    {
        public bool
            SVON, // servo ON
            INP, // arrived in position
            EZ, // encoder Z
            EMG, // emergency
            ORG, // origin position
            MEL, // Negtive limit
            PEL,// Positive limit
            ALM,// alarming
            ERR;// motion error
    }
}
