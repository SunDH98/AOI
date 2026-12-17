using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using AutoFocusSystem;
using OPTC;
using MeasureSystem;
using System.ComponentModel;
using System.Drawing;

namespace SubInspectStation.Parma
{
    public class CryWorkFuctionParam
    {
        public  CryWorkFuctionParam() { }

        public CryWorkFuctionParam(string name,int bin)
        {
            Name = name;
            Bin = bin;
        }

        [XmlIgnore]
        public AutoFocusParam _AutoFocusParam;
        [XmlIgnore]
        public MeasureSystem.Models.MeasurePlat _VisionInspectPlat;

        [DisplayName("Bin值")]
        public int Bin { get; set; }

        [DisplayName("功能名")]
        public string Name { get; set; }
        [DisplayName("物镜索引")]
        public int LenAdapterIndex { get; set; } = -1;

        //拍照时的XYA运动偏移量(每一组也有一个自己的位置补偿，用于测量不同位置)

     
        [DisplayName("最终行偏移")]
        public double _FinalOffsetRow 
        {
            get
            {
                return m_OffsetRow + m_LenOffsetRow;
            }
        }
        [DisplayName("最终列偏移")]
        public double _FinalOffsetCol
        {
            get
            {
                return m_OffsetCol + m_LenOffsetCol;
            }
        }

        [DisplayName("最终角度偏移")]
        public double _FinalOffsetAngle
        {
            get
            {
                return m_OffsetAngle + m_LenOffsetAngle;
            }
        }



        [DisplayName("晶圆行偏移")]
        public double m_OffsetRow { get; set; } = 0;
        [DisplayName("晶圆列偏移")]
        public double m_OffsetCol { get; set; } = 0;
        [DisplayName("晶圆角度偏移")]
        public double m_OffsetAngle { get; set; } = 0;

        [XmlIgnore]
        [DisplayName("转镜行偏移"),ReadOnly(true)]
        public double m_LenOffsetRow { get; set; } = 0;
        [XmlIgnore]
        [DisplayName("转镜列偏移"), ReadOnly(true)]
        public double m_LenOffsetCol { get; set; } = 0;
        [XmlIgnore]
        [DisplayName("转镜角度偏移"), ReadOnly(true)]
        public double m_LenOffsetAngle { get; set; } = 0;



        [DisplayName("对焦高度")]
        public double FocusAxis { get; set; } = 0;

        [DisplayName("抽检数目")]
        public double SnapNum { get; set; } = 0;

        public BindingList<LightConfig> _LightConfigs = new BindingList<LightConfig>();

        public override string ToString()
        {
            return Name + "||Bin:" + Bin;
        }

        public void LoadParam(string filePath,string recipeName)
        {
            if (_AutoFocusParam!=null)
            {
                _AutoFocusParam.DisposeData();
            }
            if (!AutoFocusParam.Load(filePath + "\\Focus\\", out _AutoFocusParam,out string mes))
            {
                Log.Error(mes);
            }

            if (_VisionInspectPlat!=null)
            {
                _VisionInspectPlat.DisposeData();
            }
            MeasureSystem.Models.InspectSystemParam sysParam = new MeasureSystem.Models.InspectSystemParam();
            _VisionInspectPlat = new MeasureSystem.Models.MeasurePlat(filePath, "InspectMeth");
        }
        public void SaveParam()
        {
            _AutoFocusParam?.SaveParam();
            _VisionInspectPlat?.SaveParam();
        }
    }
}
