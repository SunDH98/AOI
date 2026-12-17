using AutoFocusSystem;
using OPTC;
using PublicFuctionMeth;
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
    public class ReviewWorkerParam:WorkerParam
    {

        [DisplayName("主相机对焦高度")]
        public double MainFocusAxisValue { get; set; } = 0;
        [DisplayName("单晶粒对焦")]
        public bool EnableSingleFocus { get; set; } = false;

        [DisplayName("至多拍摄点位")]
        public int MaxPointNum { get; set; }
        [DisplayName("单点位最多拍摄次数")]
        public int MaxSinglePointNum { get; set; }


        public LightConfig _MainLightConfigs = new LightConfig();

        [XmlIgnore]
        public AutoFocusParam _AutoFocusParam;

        public void LoadParam(string filePath, string recipeName)
        {
            if (_AutoFocusParam != null)
            {
                _AutoFocusParam.DisposeData();
            }
            if (!AutoFocusParam.Load(filePath + "\\Focus\\", out _AutoFocusParam, out string mes))
            {
                Log.Error(mes);
            }
        }
        public override void SaveParam()
        {

            if (!Directory.Exists(Path.GetDirectoryName(ParamFilePath)))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(ParamFilePath));
            }
            XmlSerializer<ReviewWorkerParam>.Save(this, ParamFilePath);

            _AutoFocusParam?.SaveParam();

        }
    }
}
