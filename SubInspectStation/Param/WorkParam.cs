using DataStructure;
using SubInspectStation.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace SubInspectStation.Param
{
    [XmlInclude(typeof(DirectMeasureWorkParam))]
    [XmlInclude(typeof(MeasureWorkerParam))]
    public class WorkerParam
    {
        public static string ParamFileName { get; set; } = "WorkParam.xml";


        [DisplayName("使用设置像素大小")]
        public bool _UseSetCameraPixel { get; set; } = false;
        [DisplayName("当前镜头像素大小")]
        public double _CurCameraPixel { get; set; } = 0;

        [XmlIgnore]
        public string RecipeName { get; set; } = "";
        [XmlIgnore]
        public string RecipeDir;
        [XmlIgnore]
        public string ParamFileDir;
        [XmlIgnore]
        public string ParamFilePath;

     
        public virtual void SaveParam()
        {

        }
        public virtual bool InitParam(string recipeFilePath, string recipe)
        {
            
            return false;
        }
    }


}
