using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubInspectStation.Result
{
    public class WorkedResult
    {
        public WorkedResult() { }

        /// 开始检测时间
        public DateTime InspectStartTime { get; set; }
        /// 检测结束时间
        public DateTime InspectEndTime { get; set; }
        /// 检测时间
        public string InspectTime { get; set; }
        public TimeSpan InspectedTime { get; set; }
        //料盒号
        public int CassertteNo { set; get; } = 0;
        /// 层号
        public int LayerNo { set; get; } = 0;
        /// 检测模式
        public int inspectMode { set; get; } = 1;
        /// 料盒ID
        public string CassetID { set; get; } = "";
        /// 配方名称
        public string RecipeName { set; get; } = "";

        //ID
        public string WaferID = "";
        //状态
        public string Status = "";
        //工序
        public string WaferProcess = "Null";
        //站点
        public string WaferStation = "Station";
        //opid
        public string OperatorName = "AOI-3";
        //机器ID
        public string MachineName = "AOI-3";

        public List<CryResult> cryResults = new List<CryResult>();

        public bool ConvertMeasureResultData(out DataStructure.CMeasureResult cMeasureResult)
        {
            cMeasureResult = new DataStructure.CMeasureResult();
            try
            {
                cMeasureResult.InspectStartTime = InspectStartTime;
                cMeasureResult.InspectEndTime = InspectEndTime;
                cMeasureResult.InspectTime = InspectTime;
                cMeasureResult.InspectedTime = InspectedTime;
                cMeasureResult.CassetID = CassetID;
                cMeasureResult.CassertteNo = CassertteNo;
                cMeasureResult.LayerNo = LayerNo;
                cMeasureResult.inspectMode = inspectMode;
                cMeasureResult.RecipeName = RecipeName;
                cMeasureResult.WaferID = WaferID;
                cMeasureResult.Status = Status;
                cMeasureResult.WaferProcess = WaferProcess;
                cMeasureResult.WaferStation = WaferStation;
                cMeasureResult.OperatorName = OperatorName;
                cMeasureResult.MachineName = MachineName;

                int index = 0;
                foreach (CryResult result in cryResults)
                {
                    index++;
                    DataStructure.CryMeasureResult cryMeasureResult = new DataStructure.CryMeasureResult(result.WaferRow, result.WaferColumn);
                    if (result is CryMeasureResult)
                    {
                        CryMeasureResult cryMeasure = result as CryMeasureResult;
                        foreach (CryMeasureFuctionResultData fuctionResult in cryMeasure.cryMeasureItemResultDatas)
                        {
                            foreach (var item in fuctionResult.MesOutDatas)
                            {
                                DataStructure.CMeasureItemResultData cMeasureItemResultData = new DataStructure.CMeasureItemResultData();
                                cMeasureItemResultData.ResultDiffData = item.DiffDataValue.ToString();
                                cMeasureItemResultData.ResultData = item.DataValue.ToString();
                                cMeasureItemResultData.PixelValue = item.PixelValue;
                                cMeasureItemResultData.CryIndex = index;
                                cMeasureItemResultData.StandardValue = item.StandardValue;
                                cMeasureItemResultData.nRow = result.WaferRow;
                                cMeasureItemResultData.nCol = result.WaferColumn;
                                cMeasureItemResultData.MethorName = item.StrMethOutName;
                                cMeasureItemResultData.ResultName = item.DataType;
                                cMeasureItemResultData.strPosIndexName = fuctionResult.Name;
                                cMeasureItemResultData.ResultState = item.JudgeResult.ToString();
                                

                                cryMeasureResult.itemResults.Add(cMeasureItemResultData);
                                cMeasureResult.list_MethorItemValue.Add(cMeasureItemResultData);
                            }
                        }
                    }
                    cMeasureResult.cryResult.Add(cryMeasureResult);
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }


        public bool GenResultImage(string filePath,out string mes)
        {
            mes = "";
            try
            {
                foreach (CryResult item in cryResults)
                {
                    if (item is IGenMeasureResultImage)
                    {
                        if (!((IGenMeasureResultImage)item).GenResultImage(filePath, out mes))
                        {
                            return false;
                        } 
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }


        public void DisposeData()
        {
            foreach (CryResult item in cryResults)
            {

            }
        }
    }
}
