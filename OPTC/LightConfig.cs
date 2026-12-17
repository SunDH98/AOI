/**********************************************

      类 名 称:LightConfig
      命名空间:OPTC
      创建时间:2021/4/30 15:41:10
      作    者:DingHW
      描    述：
      修改时间:
      修 改 人:
      版 本 号:v1.0.0

**********************************************/

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace OPTC
{
    public class LightConfig
    {
        public LightConfig()
        { }
        public LightConfig(string lightName, int triggerSouce,int modelNum,int chNum)
        {
            LightName = lightName;
            TriggerSouce = triggerSouce;
            ModelNum = modelNum;
            CHNum = chNum;
            modelParams.Clear();
            for (int i = 0; i < ModelNum; i++)
            {
                modelParams.Add(new ModelParam(CHNum));
            }

        }

        public LightConfig(string lightName, int triggerSouce, int modelNum, int chNum,List<string> describe)
        {
            LightName = lightName;
            TriggerSouce = triggerSouce;
            ModelNum = modelNum;
            CHNum = chNum;
            modelParams.Clear();
            for (int i = 0; i < ModelNum; i++)
            {
                while (describe.Count< ((i+1) * chNum))
                {
                    describe.Add("");
                }
                modelParams.Add(new ModelParam(CHNum, describe.GetRange(i * chNum, chNum)));
            }

        }
        /// <summary>
        /// 模组数
        /// </summary>
        public int ModelNum { get; set; } = 2;

        /// <summary>
        /// 通道数
        /// </summary>
        public int CHNum { get; set; } = 4;

        /// <summary>
        /// 名称
        /// </summary>
        public string LightName = "1";

        /// <summary>
        /// 触发源 1或2
        /// </summary>
        public int TriggerSouce = 1;

        /// <summary>
        /// 光源参数
        /// </summary>
        public List<ModelParam> modelParams = new List<ModelParam>();
    }

    public class ModelParam
    {
        public ModelParam()
        {

        }

        public ModelParam(int chNum)
        {
            CHNum = chNum;
            LightValue = new int[chNum];
            LightTime = new int[chNum];
            CHDescribe = new string[chNum];
            for (int i = 0; i < LightValue.Length; i++)
            {
                LightValue[i] = 0;
                LightTime[i] = 0;
                CHDescribe[i] = "";
            }
        }
        public ModelParam(int chNum,List<string> describe)
        {
            CHNum = chNum;
            LightValue = new int[chNum];
            LightTime = new int[chNum];
            CHDescribe = new string[chNum];
            for (int i = 0; i < LightValue.Length; i++)
            {
                LightValue[i] = 0;
                LightTime[i] = 0;
                CHDescribe[i] = describe[i];
            }
        }

        /// <summary>
        /// 通道数
        /// </summary>
        public int CHNum { get; set; }
        /// <summary>
        /// 光源设置前4位
        /// </summary>
        public int[] LightValue { set; get; } 
        /// <summary>
        /// 光源脉冲时间后4位
        /// </summary>
        public int[] LightTime { set; get; }
        /// <summary>
        /// 备注
        /// </summary>
        public string[] CHDescribe { set; get; }
    }
}
