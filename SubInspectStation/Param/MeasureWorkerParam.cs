using DataStructure;
using PublicFuctionMeth;
using SubInspectStation.Parma;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace SubInspectStation.Param
{
    public class MeasureWorkerParam : WorkerParam
    {

       
        public BindingList<WorkPoint> _WorkPoints = new BindingList<WorkPoint>();

        public CombineMode CombineMode { get; set; } = CombineMode.空洞点;

        public BindingList<CryWorkFuctionParam> _CryWorkFuctionParams = new BindingList<CryWorkFuctionParam>();
        [XmlIgnore]
        public List<ChipInfo> _Chips = new List<ChipInfo>();

        public virtual void LoadChips()
        {
            _Chips.Clear();
            PublicFuctionMeth.ChipInfoModify.ReadMeasureChipInfoList(RecipeDir, RecipeName, out _Chips);
        }

        public override bool InitParam(string recipeFilePath,string recipe)
        {
            foreach (CryWorkFuctionParam item in _CryWorkFuctionParams)
            {
                item.LoadParam(recipeFilePath+"\\"+item.Name, recipe);
            }
            return true;
        }
        public override void SaveParam()
        {
     
            if (!Directory.Exists(Path.GetDirectoryName(ParamFilePath)))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(ParamFilePath));
            }
            XmlSerializer<MeasureWorkerParam>.Save(this, ParamFilePath);
         
            foreach (CryWorkFuctionParam item in _CryWorkFuctionParams)
            {
                item.SaveParam();
            }

        }

    }

    public class WorkPoint
    {
        public WorkPoint() { }
        public WorkPoint(int index,int waferRow,int waferCol, double imgRow,double imgCol) 
        {
            Index = index;
            WaferRow = waferRow;
            WaferCol=waferCol;
            WaferImageRow = imgRow;
            WaferImageColumn = imgCol;
        }
        public WorkPoint(int index, int waferRow, int waferCol)
        {
            Index = index;
            WaferRow = waferRow;
            WaferCol = waferCol;
        }
      
        [DisplayName("索引")]
        public int Index { get; set; }
        [DisplayName("行坐标")]
        public int WaferRow { get; set; }
        [DisplayName("列坐标")]
        public int WaferCol { get; set; }


        public double WaferRowAxis;
        public double WaferColumnAxis;
        public double WaferImageRow;
        public double WaferImageColumn;
        public int ImageRowIndex;
        public double ImageColumnIndex;
        public int InspectNum;
    }

}
