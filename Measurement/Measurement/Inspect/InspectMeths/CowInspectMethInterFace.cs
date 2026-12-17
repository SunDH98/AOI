using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HalconDotNet;
using InspectionSystem.MatchMeths;

namespace Measurement
{
    public interface CowInspectMethInterface
    {

        /// <summary>
        /// 开始检测
        /// </summary>
        /// <param name="img">图像</param>
        /// <param name="matchResult">匹配结果</param>
        /// <param name="regionIndex">第几区</param>
        /// <param name="inspectResult">返回的结果</param>
        /// <returns></returns>
        bool StartInspect(HObject img, MatchResultCol matchResult, RegionParam regionParam, ref InspectResult inspectResult, ref CommonDatas commonDatas, RunMode runMode);

        /// <summary>
        /// 初始化检测参数
        /// </summary>
        /// <returns></returns>
        bool InitParam();

        #region 获取参数
        /// <summary>
        /// 获取检测参数
        /// </summary>
        /// <returns></returns>
        InspectParam GetInspectParam();

        /// <summary>
        /// 获取判断参数
        /// </summary>
        /// <returns></returns>
        JudgeParam GetJudgeParam();

        /// <summary>
        /// 获取基础参数
        /// </summary>
        /// <returns></returns>
        BaseParam GetBaseParam();
        #endregion

        /// <summary>
        /// 保存参数
        /// </summary>
        /// <param name="inspectParam"></param>
        /// <param name="judgeParam"></param>
        /// <param name="baseParam"></param>
        /// <returns></returns>
        bool SaveParam(InspectParam inspectParam = null, JudgeParam judgeParam = null, BaseParam baseParam = null);
        //删除参数文件
        bool DeleteParamFile();
        /// <summary>
        /// 获取初始化状态
        /// </summary>
        /// <returns></returns>
        InitStatus GetInitStatus();

        /// <summary>
        /// 修改名称时，更换对应文件名称
        /// </summary>
        /// <param name="newRegionPath"></param>
        /// <returns></returns>
        bool UpdateInspectMethPath(string newRegionPath);
        //设置系统参数
        void SetSysParam(InspectSystemParam sys);
        void DisposeData();
    }



    public class BaseParam
    {
        public string MethName;
        public InspectMethType MethType;
        public string MethInspectParamPath;
        public string MethJudgeParamPath;
        public string MethBaseParamPath;
    }

    public class InspectParam
    {

    }

    public class JudgeParam
    {

    }

    public class CryInspectedInfo
    {
        public CryInspectedInfo(string regionName, string methsName, InspectMethType inspectMethType)
        {
            RegionName = regionName;
            MethsName = methsName;
            InspectMethType = inspectMethType;
        }
        public string RegionName;

        public string MethsName;

        public InspectMethType InspectMethType;

    }
    public class MeasureOutputParam
    {
        [System.ComponentModel.Browsable(false)]
        public double DataUpperLimit = 1;
        [System.ComponentModel.Browsable(false)]
        public double DataLowerLimt = 0;

        [System.ComponentModel.Browsable(false)]
        public double pixelValue = 0;
    }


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
        public CMeasureItemResultData(string groupName, int Row, int Col)
        {
            strPosIndexName = groupName;
            nRow = Row;
            nCol = Col;
        }
        public CMeasureItemResultData(string groupName, int Row, int Col, string regionName, string methorName, string resultName, string resultNGLoc, string resultData, string diffResultData)
        {
            strPosIndexName = groupName;
            nRow = Row;
            nCol = Col;
            RegionName = regionName;
            MethorName = methorName;
            ResultName = resultName;
            ResultNGLoc = resultNGLoc;
            ResultData = resultData;
            ResultDiffData = diffResultData;
        }
        public string strPosIndexName = "CDX_1";//组名
        public int nRow = 0;                    //晶粒行坐标
        public int nCol = 0;                    //晶粒列坐标
        public string RegionName = "";//区域名称
        public string MethorName = "";//什么测量项,测线宽，测圆，测矩形，复检
        public string ResultName = "";//结果名称，长边长度，短边长度，圆半径，圆心_X,圆心Y，矩形长边，矩形短边，bin值,
        public string ResultNGLoc = "";//是什么样的结果,检测项的NG信息,长边长度NG、短边长度NG、检测项NG
        public string ResultData = "0"; //结果数据，长度，bin值
        public string ResultDiffData = "0"; //结果数据，与设置标准值得差
        public string ResultState = ResultStates.Null.ToString();//结果状态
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
   
        public List<CMeasureItemResultData> list_MethorItemValue = new List<CMeasureItemResultData>();//每个检测项对应的值

        public List<List<CMeasureItemResultData>> list_CryMethorItemValue = new List<List<CMeasureItemResultData>>();//每个晶粒检测项对应的值]]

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
