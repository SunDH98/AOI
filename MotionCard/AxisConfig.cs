using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotionCard
{
    [Serializable]
    public class AxisConfig
    {
        public override string ToString()
        {
            return string.Format("轴号:{0}", mAxisID);
        }
        private double _m_Acceleration = 50;
        private double _m_Stop_Deceleration = 50;
        private double _m_Max_AutoVelocity = 50;
        private double _m_Max_ManualVelocity = 50;
        private double _m_Start_Velocity = 50;
        private double m_SFactor = 0.2;


        double screwPitch = 1;				//螺距d
        double screwPulse = 1;				//每转脉冲

        private int mAxisID = 0;


        [NonSerialized]
        [System.Xml.Serialization.XmlIgnore]
        public int isHomed = 0;

        [CategoryAttribute("Identity"), DisplayName("轴ID")]
        public int AxisID
        {
            get { return mAxisID; }
            set { mAxisID = value; }
        }
        [CategoryAttribute("位置补偿"), DisplayName("补偿数据")]
        public double AxisDiffValue { get; set; } = 0;
        [CategoryAttribute("运动参数"), DisplayName("S加速因子")]
        public double SFactor
        {

            get { return m_SFactor; }
            set { m_SFactor = value; }
        }

        [CategoryAttribute("运动参数"), DisplayName("加速度")]
        public double Acceleration
        {
            get { return _m_Acceleration; }
            set { _m_Acceleration = value; }
        }

        [CategoryAttribute("运动参数"), DisplayName("减速度")]
        public double StopDeceleration
        {
            get { return _m_Stop_Deceleration; }
            set { _m_Stop_Deceleration = value; }
        }
        [CategoryAttribute("运动参数"), DisplayName("最大自动速度")]
        public double MaxAutoVelocity
        {
            get { return _m_Max_AutoVelocity; }
            set { _m_Max_AutoVelocity = value; }
        }
        [CategoryAttribute("运动参数"), DisplayName("最大手动速度")]
        public double MaxManualVelocity
        {
            get { return _m_Max_ManualVelocity; }
            set { _m_Max_ManualVelocity = value; }
        }
        [CategoryAttribute("运动参数"), DisplayName("起始速度")]
        public double StartVelocity
        {
            get { return _m_Start_Velocity; }
            set { _m_Start_Velocity = value; }
        }

        double pelPos = 10000;
        [CategoryAttribute("运动参数"), DisplayName("正极限")]
        public double PelPos
        {
            get { return pelPos; }
            set { pelPos = value; }
        }

        double melPos = 0;
        [CategoryAttribute("运动参数"), DisplayName("负极限")]
        public double MelPos
        {
            get { return melPos; }
            set { melPos = value; }
        }

        [CategoryAttribute("运动参数"), DisplayName("螺距")]
        [Description("每转轴移动距离")]
        public double ScrewPitch
        {
            get { return screwPitch; }
            set { screwPitch = value; }
        }

        [CategoryAttribute("运动参数"), DisplayName("螺距脉冲")]
        [Description("每转所需要的脉冲数")]
        public double ScrewPulse
        {
            get { return screwPulse; }
            set { screwPulse = value; }
        }

        private int homeMode = 0;
        [CategoryAttribute("回零参数"), DisplayName("回零模式")]
        public int HomeMode
        {
            get { return homeMode; }
            set
            {
                homeMode = value;
                //if (value > 0 && value < 3)
                //{
                //    homeMode = value;
                //}

            }
        }

        Direction returnOrgDir = Direction.Negative;
        [CategoryAttribute("回零参数"), DisplayName("回零方向")]
        public Direction ReturnOrgDir
        {
            get { return returnOrgDir; }
            set { returnOrgDir = value; }
        }

        double homeSpeed=10;
        [CategoryAttribute("回零参数"), DisplayName("回零速度")]
        public double HomeSpeed
        {
            get { return homeSpeed; }
            set { homeSpeed = value; }
        }

        private double homeShift = 0;
        [CategoryAttribute("回零参数"), DisplayName("原点偏移")]
        public double HomeShift
        {
            get { return homeShift; }
            set
            {
                homeShift = value;
            }
        }

        private bool homeEZA = false;
        [CategoryAttribute("回零参数"), DisplayName("Home EZA")]
        public bool HomeEZA
        {
            get { return homeEZA; }
            set
            {
                homeEZA = value;
            }
        }

    }



}
