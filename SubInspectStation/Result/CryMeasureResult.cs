using HalconDotNet;
using MeasureSystem.Models;
using SubInspectStation.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubInspectStation.Result
{
    /// <summary>
    /// 一个晶粒的结果合集
    /// </summary>
    public class CryMeasureResult : CryResult,IGenMeasureResultImage
    {
        public CryMeasureResult() { }
        public CryMeasureResult(int row, int col) : base(row, col) { }

        public List<CryMeasureFuctionResultData> cryMeasureItemResultDatas = new List<CryMeasureFuctionResultData>();

        public bool GetCryState(out string mes)
        {
            mes = "";
            foreach (CryMeasureFuctionResultData item in cryMeasureItemResultDatas)
            {
                if (!item.GetState(out mes))
                {
                    return false;
                }
            }
            return true;
        }

        public bool GenResultImage(string filePath,out string mes)
        {
            mes = "";
            foreach (CryMeasureFuctionResultData item in cryMeasureItemResultDatas)
            {
                if (!item._Cscreenshot.GenScreenResultImage(filePath,out mes))
                {
                    return false;
                }
            }
            return true;
        }

        public override void DisposeData()
        {
            foreach (CryMeasureFuctionResultData item in cryMeasureItemResultDatas)
            {
                item.DisposeData();
            }
            cryMeasureItemResultDatas.Clear();
            base.DisposeData();
        }
    }

    public class CryMeasureFuctionResultData
    {
        public CryMeasureFuctionResultData() { }
        public CryMeasureFuctionResultData(int waferRow,int waferCol,string name)
        {
            WaferRow = waferRow;
            WaferCol = waferCol;
            Name = name;
            _Cscreenshot = new Cscreenshot("R_"+WaferRow + "_C_" + WaferCol + "_组名_" + Name);
        }
        public int WaferRow { get; set; }
        public int WaferCol { get; set; }
        public int CryIndex { get; set; }
        public string Name { get; set; }

        public List<MeasureSystem.Models.MeasureOutputMes> MesOutDatas = new List<MeasureSystem.Models.MeasureOutputMes>();

        public Cscreenshot _Cscreenshot;
       
        public bool GetState(out  string mes)
        {
            mes = "";
            if (MesOutDatas.Count > 0)
            {
                foreach (MeasureOutputMes item in MesOutDatas)
                {
                    if (item.JudgeResult == MeasureSystem.Enums.JudgeResultType.NG)
                    {
                        mes += "方法名_" + item.StrMethOutName + "_" + item.DataType + ":" + item.DataValue + "||标准值与误差:" + item.StandardValue + "_" + item.StandardValueDif + "||卡控区间Min-max:" + item.DataLowerLimt + "-" + item.DataUpperLimit;
                        return false;
                    }
                }
                return true;
            }
            else
            {
                return false;
            }
        }
        public void DisposeData()
        {
            MesOutDatas.Clear();
            _Cscreenshot.DisposeData();
        }


    }
}
