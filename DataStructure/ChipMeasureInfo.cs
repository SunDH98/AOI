using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace DataStructure
{

    public enum ResultStates
    {
        Null,
        OK,
        NG,

    }
    //量测每项的结果数据,
    public class CMeasureItemResultData
    {
        public CMeasureItemResultData() { }
     
        public CMeasureItemResultData(int cryindex, string groupName, int Row, int Col, string regionName, string methorName, string resultName, string resultNGLoc, string resultData, string diffResultData,double pixelValue,double standardValue,double regionLocaRow,double regionLocCol)
        {
            CryIndex = cryindex;
            strPosIndexName = groupName;
            nRow = Row;
            nCol = Col;
            RegionName = regionName;
            MethorName = methorName;
            ResultName = resultName;
            ResultState = resultNGLoc;
            ResultData = resultData;
            ResultDiffData = diffResultData;
            PixelValue = pixelValue;
            StandardValue = standardValue;
            AreaLocaRow = regionLocaRow;
            AreaLocaCol = regionLocCol;
        }
        [DisplayName("晶元序号")]
        public int CryIndex { get; set; }

        [DisplayName("结果")]
        public string ResultState { get; set; } = "";//是什么样的结果,检测项的NG信息,长边长度NG、短边长度NG、检测项NG
        /// <summary>
        /// 组名
        /// </summary>
        [DisplayName("组名")]
        public string strPosIndexName { get; set; } = "CDX_1";
        /// <summary>
        /// 晶粒行坐标
        /// </summary>
        [DisplayName("行")]
        public int nRow { get; set; } = 0;
        /// <summary>
        /// 晶粒列坐标
        /// </summary> 
        [DisplayName("列")]
        public int nCol { get; set; } = 0;
        [DisplayName("数据")]
        public string ResultData { get; set; } = "0"; //结果数据，长度，bin值
        [DisplayName("数据差")]
        public string ResultDiffData { get; set; } = "0"; //结果数据，与设置标准值得差
        [DisplayName("区域名")]
        public string RegionName { get; set; } = "";
        [DisplayName("方法名")]
        public string MethorName { get; set; } = "";//什么测量项,测线宽，测圆，测矩形，复检
        [DisplayName("数据类型")]
        public string ResultName { get; set; } = "";//结果名称，长边长度，短边长度，圆半径，圆心_X,圆心Y，矩形长边，矩形短边，bin值,
        [DisplayName("NG记录")]
        public string Logs { get; set; } = "";//记录 组别名&第几行&第几列&检测类型&检测项名称&第几区&什么方法&什么类型&什么输出名称
        [DisplayName("分辨率误差")]
        public double PixelValue { get; set; } = 0;
        [DisplayName("标准值大小")]
        public double StandardValue { get; set; } = 0;


        public double AreaLocaRow = -1;

        public double AreaLocaCol = -1;
    }

    public class CMeasureResult
    {
        public CMeasureResult() { }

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
       
        public List<DataStructure.CMeasureItemResultData> list_MethorItemValue = new List<DataStructure.CMeasureItemResultData>();//每个检测项对应的值


        public List<CryMeasureResult> cryResult = new List<CryMeasureResult>();


    
      
    }

    public class CryMeasureResult
    {
        public CryMeasureResult() { }
        public CryMeasureResult(int row, int col) { this.nRow = row; this.nCol = col; }

        public int nRow = 0;                    //晶粒行坐标
        public int nCol = 0;                    //晶粒列坐标


        public List<CMeasureItemResultData> itemResults = new List<CMeasureItemResultData>();

    }
}
