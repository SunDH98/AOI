using OPTC;
using PublicFuctionMeth;
using SubInspectStation.Enums;
using SubInspectStation.Parma;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace SubInspectStation.Param
{
   
    public class DirectMeasureWorkParam : MeasureWorkerParam
    {
        #region 主相机定位抽检参数

        /// <summary>
        /// 匹配方法对象
        /// </summary>
        [XmlIgnore]
        public InspectionSystem.VisionMatchWorker _MatchWorker;

        public Models.PlatRotateParam _PlatRotateParam = new Models.PlatRotateParam();
     

        public BindingList<LightConfig> MainLightConfigs = new BindingList<LightConfig>();

        [DisplayName("主相机跟随定位名")]
        public string MatchResultName { get; set; } = "主定位";
        [DisplayName("晶圆尺寸")]
        public WaferInch _WaferInch { get; set; } = WaferInch.六寸;

        [DisplayName("主相机对焦高度")]
        public double MainFocusAxisValue { get; set; } = 0;

        /// <summary>
        /// 直接工作点位
        /// </summary>
        public BindingList<DirectWorkPoint> _DirectWorkPoints = new BindingList<DirectWorkPoint>();
        #endregion
        public override bool InitParam(string recipeFilePath, string recipe)
        {
            if (_MatchWorker!=null)
            {
                _MatchWorker.DisposeData();
            }
            _MatchWorker = new InspectionSystem.VisionMatchWorker(recipeFilePath);
            foreach (CryWorkFuctionParam item in _CryWorkFuctionParams)
            {
                item.LoadParam(recipeFilePath + "\\" + item.Name, recipe);
            }
            return true;
        }
        public override void SaveParam()
        {

            if (!Directory.Exists(Path.GetDirectoryName(ParamFilePath)))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(ParamFilePath));
            }
            XmlSerializer<DirectMeasureWorkParam>.Save(this, ParamFilePath);

            foreach (CryWorkFuctionParam item in _CryWorkFuctionParams)
            {
                item.SaveParam();
            }

        }
    }


    public class DirectWorkPoint
    {
        public DirectWorkPoint() { }
        public DirectWorkPoint(int index, double waferRowAxis, double waferColAxis)
        {
            Index = index;
            WaferRowAxis = waferRowAxis;
            WaferColumnAxis = waferColAxis;
            WaferRowAxisWorld = waferRowAxis;
            WaferColAxisWorld = waferColAxis;
        }
    

        [DisplayName("索引")]
        public int Index { get; set; }
        [DisplayName("行物理坐标")]
        public double WaferRowAxis { get; set; }
        [DisplayName("列物理坐标")]
        public double WaferColumnAxis { get; set; }


        public double WaferRowAxisWorld;
        public double WaferColAxisWorld;


    }


   
}
 