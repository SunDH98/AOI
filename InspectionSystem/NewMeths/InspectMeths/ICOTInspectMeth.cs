using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HalconDotNet;

namespace InspectionSystem.InspectMeths
{
    public interface ICOTInspectMeth
    {

        ///// <summary>
        ///// 开始检测
        ///// </summary>
        ///// <param name="img">图像</param>
        ///// <param name="matchResult">匹配结果</param>
        ///// <param name="regionIndex">第几区</param>
        ///// <param name="inspectResult">返回的结果</param>
        ///// <returns></returns>
        //bool StartColorInspect(List<HObject> img, MatchMeths.MatchResult matchResult, RegionParam regionParam, ref InspectResult inspectResult,ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode);
        /// <summary>
        /// 开始检测
        /// </summary>
        /// <param name="img">图像</param>
        /// <param name="matchResult">匹配结果</param>
        /// <param name="regionIndex">第几区</param>
        /// <param name="inspectResult">返回的结果</param>
        /// <returns></returns>
        void StartDieInspect(List<HObject> globalImgs, HObject region, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode, bool useTranImg = false);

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
        bool SaveParam(InspectParam inspectParam = null, JudgeParam judgeParam = null, BaseParam baseParam=null);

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

        bool GetMethAnalyzeShowMes(out string analyzeMes, out string workMes,out string classFlag);

        void DisposeData();
        void SetInspectParam(ICOTInspectMeth meth);
        void SetJudgeParam(ICOTInspectMeth meth);
    }


    public interface IDieInspectMeth
    {
        /// <summary>
        /// 开始检测
        /// </summary>
        /// <param name="img">图像</param>
        /// <param name="matchResult">匹配结果</param>
        /// <param name="regionIndex">第几区</param>
        /// <param name="inspectResult">返回的结果</param>
        /// <returns></returns>
        void StartDieInspect(List<VariaCryImage> img,HObject region, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode);

    }
    public class BaseParam
    {
        public string MethName;
        public InspectMethType MethType;
        public string MethInspectParamPath;
        public string MethJudgeParamPath;
        public string MethBaseParamPath;
        public int MethNGBin = 99;
    }

    public class InspectParam
    {
        public int FuctionMode;

     

    }

    public class JudgeParam
    {
        public bool JudgeDefectArea { get; set; } = false;

        public string JudgeShowMes { get; set; } = "";

        public int AnalyzeType { get; set; } = 0;

        public string ClassFlag { get; set; } = "";

        public int mJudgeAndOrType { get; set; } = 0;

    }
   
    public class CryInspectedInfo
    {
        public CryInspectedInfo(string dieTypeName,string dieName,string regionName, string methsName, InspectMethType inspectMethType, System.Drawing.Color color)
        {
            RegionName = regionName;
            MethsName = methsName;
            InspectMethType = inspectMethType;
            DieTypeName = dieTypeName;
            DieName = dieName;
            RegionColor = color;
        }


        [System.ComponentModel.DisplayName("类型名称")]
        public string DieTypeName { get; set; }
        [System.ComponentModel.DisplayName("晶元名称")]
        public string DieName { get; set; }
        [System.ComponentModel.DisplayName("区域名称")]
        public string RegionName { get; set; }

        [System.ComponentModel.DisplayName("方法名")]
        public string MethsName { get; set; }
        [System.ComponentModel.DisplayName("方法类型")]
        public InspectMethType InspectMethType { get; set; }
        [System.ComponentModel.DisplayName("颜色")]
        public System.Drawing.Color RegionColor { get; set; }

        public virtual void DisposeData()
        {
           
        }
    }
}
