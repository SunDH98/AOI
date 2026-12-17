using HalconDotNet;
using MeasureSystem.Enums;
using MeasureSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MeasureSystem.Meths
{
    public interface IMeasureMeth
    {
        /// <summary>
        /// 开始检测
        /// </summary>
        /// <param name="img">图像</param>
        /// <param name="matchResult">匹配结果</param>
        /// <param name="regionIndex">第几区</param>
        /// <param name="inspectResult">返回的结果</param>
        /// <returns></returns>
        bool StartInspect(List<HObject> colorImgs,  MeasureResult inspectResult,  CommonDatas commonDatas, RunMode runMode);

        /// <summary>
        /// 初始化检测参数
        /// </summary>
        /// <returns></returns>
        bool InitParam();

        void CheckParam();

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
        InspectionSystem.InspectMeths.JudgeParam GetJudgeParam();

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
        bool SaveParam(InspectParam inspectParam = null, InspectionSystem.InspectMeths.JudgeParam judgeParam = null, BaseParam baseParam = null);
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
     
        void DisposeData();


        MethViews.IMethForm GetMethForm(InspectionSystem.MatchMeths.MatchItem matchItem);
    }

    public class BaseParam
    {
        public string MethName;
        public Enums.MeasureMethType MethType;
        public string MethInspectParamPath;
        public string MethJudgeParamPath;
        public string MethBaseParamPath;
    }

    public class InspectParam
    {

    }


}
