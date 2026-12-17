using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MainFlow;
using CommunicationSerial;
using System.Xml.Serialization;
using System.Windows.Forms;

namespace Aligner
{
    [XmlInclude(typeof(OldAligner))]
    [XmlInclude(typeof(HansAligner))]
    [XmlInclude(typeof(GazerAligner))]
    public abstract class Aligner1
    {

        public Aligner1() { }
        public Aligner1(string name) { Name = name; }
        public AlignerParam mAlignerParam = new AlignerParam();
        public string Name { get; set; }
        [XmlIgnore]
        public bool IsInit { get; set; } = false;
        public abstract AlignerType GetAlignerType();


        public abstract bool Run();
        public abstract bool Run(string recipeName, AlignerParam param);

        public abstract bool GoHome(ref string mes);
        public abstract bool GetWaferState();
        public abstract bool GetMotorSpeed(out int xSpeed, out int ySpeed, out int rSpeed, out int zSpeed);

        public abstract bool Init();

        public abstract bool GetAlignerWaferSize(out WaferSize waferSize);

        public abstract object GetCommunicationInstance();

        public abstract bool StopDecelerate();
        public abstract bool RestError();
        public abstract bool VacuumOperate(bool b);
        public abstract string GetErrorStatus();
        public abstract bool AlignAndMoveSpecifyPositonInternal(int i = 1);
        public abstract bool SetParam(AlignerParam param, out string mes);
     
        public abstract bool SetRecipeParam(AlignerParam alignerParam);
        public abstract UserControl GetForm();
    }



    public class AlignerParam
    {
        public WaferType m_WaferType { get; set; } = WaferType.flat;
        public WaferSize m_WaferSize { get; set; } = WaferSize.inch_4;
        public double m_XOffset { get; set; } = 0;
        public double m_YOffset { get; set; } = 0;
        public double m_ROffset { get; set; } = 0;
        public int m_OffsetPositionNum { get; set; } = (int)WaferOffsetPostionNum.Num_1;
        public int m_XSpeed { get; set; } = 80000;
        public int m_YSpeed { get; set; } = 80000;
        public int m_RSpeed { get; set; } = 60000;
        public int m_ZSpeed { get; set; } = 40000;
        public bool isSetSpeed { get; set; } = false;

        public void SetSameParam(AlignerParam param)
        {
            m_WaferType = param.m_WaferType;
            m_WaferSize = param.m_WaferSize;
            m_XOffset = param.m_XOffset;
            m_YOffset = param.m_YOffset;
            m_ROffset = param.m_ROffset;
            m_OffsetPositionNum = param.m_OffsetPositionNum;
            m_XSpeed = param.m_XSpeed;
            m_YSpeed = param.m_YSpeed;
            m_RSpeed = param.m_RSpeed;
            m_ZSpeed = param.m_ZSpeed;
            isSetSpeed = param.isSetSpeed;
        }

        public AlignerParam Clone()
        {
            AlignerParam alignerParam = new AlignerParam();
            alignerParam.m_WaferType = this.m_WaferType;
            alignerParam.m_WaferSize = this.m_WaferSize;
            alignerParam.m_XOffset = this.m_XOffset;
            alignerParam.m_YOffset = this.m_YOffset;
            alignerParam.m_ROffset = this.m_ROffset;
            alignerParam.m_OffsetPositionNum = this.m_OffsetPositionNum;
            alignerParam.m_XSpeed = this.m_XSpeed;
            alignerParam.m_YSpeed = this.m_YSpeed;
            alignerParam.m_RSpeed = this.m_RSpeed;
            alignerParam.m_ZSpeed = this.m_ZSpeed;
            alignerParam.isSetSpeed = this.isSetSpeed;
            return alignerParam;
        }
    }
}
