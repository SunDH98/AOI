using MeasureSystem.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubInspectStation.Result
{
    public class MeasureMethResultData
    {

        public MeasureMethResultData() { }
        public MeasureMethResultData(string fuctionName, int Row, int Col)
        {
            FuctionName = fuctionName;
            nRow = Row;
            nCol = Col;
        }
        public MeasureMethResultData(string groupName, int Row, int Col, string regionName, string methorName, string resultName, string resultNGLoc, string resultData, string diffResultData)
        {
            FuctionName = groupName;
            nRow = Row;
            nCol = Col;
            MethorName = methorName;
            ResultName = resultName;
            ResultNGLoc = resultNGLoc;
            ResultData = resultData;
            ResultDiffData = diffResultData;
        }
        public string FuctionName = "CDX_1";//组名
        public int nRow = 0;                    //晶粒行坐标
        public int nCol = 0;                    //晶粒列坐标
        public string MethorName = "";//什么测量项,测线宽，测圆，测矩形，复检
        public string ResultName = "";//结果名称，长边长度，短边长度，圆半径，圆心_X,圆心Y，矩形长边，矩形短边，bin值,
        public string ResultNGLoc = "";//是什么样的结果,检测项的NG信息,长边长度NG、短边长度NG、检测项NG
        public string ResultData = "0"; //结果数据，长度，bin值
        public string ResultDiffData = "0"; //结果数据，与设置标准值得差
        public string ResultState = JudgeResultType.None.ToString();//结果状态

    }
}
