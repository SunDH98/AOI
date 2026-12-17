
/*******************************************************************************************************************************************************************************************************************************************************
**       Copyright (c) 2021 All Rights Reserved.
**       CLR版本： 4.0.30319.42000
**       机器名称：DESKTOP-OJ9FLG9
**       唯一标识：de7e6641-8929-4ffe-880a-64915eecc75d
**       创建人：  DingHW
**       电子邮箱：496407151@qq.com
**       创建时间：2021/3/22 19:31:02
**       描述：
*=======================================================================================================================================================================================================================================================
*修改标记
*修改时间：time
*修改人： username
*版本号： V1.0.0.0
*描述：
*************************************************************************************************************************************************************************************************************************************************************/



using CSharp_OPTControllerAPI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace OPTC
{
    public enum LightGroupType
    {
        正检,
        预扫寻边,
        预扫定位,
        量测,
        OCR上相机,
        OCR下相机,
    }
    public enum ConnectionType
    {
        串口,
        网口,
    }
    public enum ControlWorkMode
    {
        标准,
        组合
    }
    public class OPTController
    {
        public OPTController() { }
        public OPTController(string name) 
        {
            Name = name;
        }
        public string Name { get; set; } = "主光控";
        public ConnectionType mConnectionType { set; get; } = ConnectionType.网口;



        public List<LightControlModel> mLightControls = new List<LightControlModel>() ;


        /// <summary>
        /// 模块数
        /// </summary>
        public int ModelNum { get; set; } = 2;
        /// <summary>
        /// 通道数
        /// </summary>
        public int CHNum { get; set; } = 4;
        public string ConnectString { set; get; } = "";

        [XmlIgnore]
        public Action<bool> UpdateUI;

        /// <summary>
        /// 通道描述
        /// </summary>
        public List<string> CHDescribe = new List<string>();

        public List<LightGroupParam> lightGroupParams = new List<LightGroupParam>();



        [XmlIgnore]
        public bool isTrigMode = true;



        public int GetLightCount(LightGroupType lightGroupType)
        {
            LightGroupParam lightGroupParam= lightGroupParams.Find(s => s.LightGroupType == lightGroupType);
            if (lightGroupParam!=null)
            {
                return lightGroupParam.GetLightTime();
            }
            else
            {
                return 0;
            }
        }
        public List<int> GetLightType(LightGroupType lightGroupType)
        {
            LightGroupParam lightGroupParam = lightGroupParams.Find(s => s.LightGroupType == lightGroupType);
            if (lightGroupParam != null)
            {
                return lightGroupParam.GetLightType();
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// 设置光控参数至控制器
        /// </summary>
        /// <param name="config"></param>
        /// <param name="nMode"></param>
        public void SetParamToControl(BindingList<LightConfig> config)
        {
            TurnOffAll();

            //改为触发模式
            SetWorkMode(2);

            SetSeq(config);

            Thread.Sleep(1000);
        }

        public bool OpenLightC()
        {
            if (mLightControls.Count==0)
            {
                mLightControls.Add(new LightControlModel(ConnectString, ModelNum, CHNum));
            }
         
            foreach (LightControlModel item in mLightControls)
            {
                if (!item.OpenLightControl(mConnectionType))
                {
                    Thread.Sleep(5000);
                    if (!item.OpenLightControl(mConnectionType))
                    {
                        MessageBox.Show("光控:" + item.ConnectString + "连接失败");

                        return false;
                    }
                } 
            }
            return true;
        }

        public bool CloseLightC()
        {
            foreach (LightControlModel item in mLightControls)
            {
                if (!item.CloseLightControl(mConnectionType))
                {
                    MessageBox.Show("光控:" + item.ConnectString + "关闭失败");
                    return false;
                }
            }
            return true;
        }

        public bool GetConnectState()
        {
            foreach (LightControlModel item in mLightControls)
            {
                if (!item.isOpenSuccess)
                {
                    return false;
                }
            }
            return true;
        }

        public bool ReadWorkMode(out int mode)
        {
            List<int> modes = new List<int>();
            mode = -1;
            foreach (LightControlModel item in mLightControls)
            {
                modes.Add(item.ReadWorkMode());
            }
            if (modes.Count>0)
            {
                if (modes.All(n => n.Equals(modes.First())))
                {
                    mode = modes.First();
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }
        /// <summary>
        /// 1,常亮，2,逻辑触发
        /// </summary>
        /// <param name="mode"></param>
        /// <returns></returns>
        public bool SetWorkMode(int mode)
        {
            if (!GetConnectState())
            {
                return false;
            }
            TurnOffAll();
            foreach (LightControlModel item in mLightControls)
            {
                if (!item.SetWorkMode(mode))
                {
                    return false;
                }
            }
            return true;
        }
        /// <summary>
        /// 关闭所有光控
        /// </summary>
        public bool TurnOffAll()
        {
            foreach (LightControlModel item in mLightControls)
            {
                if (!item.TurnOffAll())
                {
                    return false;
                }
            }
            return true;
        }
        public int GetModelNum()
        {
            int modelNum = 0;
            foreach (LightControlModel item in mLightControls)
            {
                modelNum += item.ModelNum;
            }
            return modelNum;
        }
        public bool GetCHNum(out int chNum)
        {
            chNum = -1;
            List<int> CHNums = new List<int>();
            foreach (LightControlModel item in mLightControls)
            {
                CHNums.Add(item.CHNum);
            }
            if (CHNums.Count > 0)
            {
                if (CHNums.All(m => m.Equals(CHNums.First())))
                {
                    chNum = CHNums.First();
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }

           
        }
        public bool SetSeq(BindingList<LightConfig> lightConfigs)
        {
            int modelStart = 0;
            foreach (LightControlModel item in mLightControls)
            {
                if (!item.SetSeq(lightConfigs,modelStart))
                {
                    return false;
                }
                modelStart += item.ModelNum;
            }
            return true;
        }

        /// <summary>
        /// 设置常亮值
        /// </summary>
        /// <param name="channel"></param>
        /// <param name="LightValue"></param>
        public void SetLightValue(int model, int channel, int LightValue)
        {
            int nowModel = 0;
            foreach (LightControlModel item in mLightControls)
            {
                nowModel += item.ModelNum;
                if (model < nowModel)
                {
                    item.SetLightValue(channel, LightValue);
                    break;
                }
                else
                {
                    channel -= (item.CHNum * item.ModelNum);
                }
            }

        }
        /// <summary>
        /// 读取常亮值
        /// </summary>
        /// <param name="channel"></param>
        /// <param name="LightValue"></param>
        public void ReadLightValue(int model, int channel,ref int LightValue)
        {
            int nowModel = 0;
            foreach (LightControlModel item in mLightControls)
            {
                nowModel += item.ModelNum;
                if (model < nowModel)
                {
                    item.ReadLightValue(channel, ref LightValue);
                }
                else
                {
                    channel -= (item.CHNum * item.ModelNum);
                }
            }
        }

        public void SetSwitch(int model,int channel, bool OnOff)
        {
            int nowModel = 0;
            foreach (LightControlModel item in mLightControls)
            {
                nowModel += item.ModelNum;
                if (nowModel < model)
                {
                    item.SetSwitch(channel, OnOff);
                }
                else
                {
                    channel -= (item.CHNum * item.ModelNum);
                }
            }
        }
        public bool ResSeq()
        {
            if (!GetConnectState())
            {
                return false;
            }
      
            foreach (LightControlModel item in mLightControls)
            {
                if (!item.ResSeq())
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// 光控软触发模式 ,点亮单光源
        /// </summary>
        /// <param name="nMode">类型</param>
        /// <param name="lightTime">第几道光</param>
        /// <returns></returns>
        public bool SoftTrigger(int lightValue, int lightTime)
        {
            try
            {
                if (lightTime <= 0)
                    lightTime = 1;
                int nRetSum = 0;
                bool bret = SetWorkMode(1);

                nRetSum += bret == true ? 0 : 1;
                TurnOffAll();
                Thread.Sleep(10);

                int chNum = -1;
                if (!GetCHNum(out chNum))
                {
                    return false;
                } 

                int model = lightTime / chNum;

                SetLightValue(model, lightTime, lightValue);

                Thread.Sleep(10);
                if (nRetSum != 0)
                    return false;
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }
        /// <summary>
        /// 光控软触发模式
        /// </summary>
        /// <param name="nMode">类型</param>
        /// <param name="lightTime">第几道光</param>
        /// <returns></returns>
        public bool SoftTrigger(LightGroupType nMode, int lightTime)
        {
            try
            {
                if (lightTime <= 0)
                    lightTime = 1;
                int nRetSum = 0;
                bool bret = SetWorkMode(1);
              
                nRetSum += bret == true ? 0 : 1;
                TurnOffAll();
                Thread.Sleep(500);
                LightGroupParam lightGroupParam = lightGroupParams.Find(s => s.LightGroupType == nMode);
                if (lightGroupParam != null)
                {

                    if (lightTime <= lightGroupParam.lightConfigs.Count)
                    {
                        int chNum = -1;
                        if (!GetCHNum(out chNum))
                        {
                            return false;
                        }

                        for (int a = 0; a < GetModelNum(); a++)
                        {
                            for (int i = 1; i <= chNum; i++)
                            {
                                //SetLightValue(this.CHNum * a + i, lightGroupParam.lightConfigs[lightTime - 1].modelParams[a].LightValue[i - 1]);

                                SetLightValue(a, chNum * a + i, lightGroupParam.lightConfigs[lightTime - 1].modelParams[a].LightValue[i - 1]);
                            }
                        }
                       
                    }
                    Thread.Sleep(10);
                    if (nRetSum != 0)
                        return false;
                }


            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// 光控软触发模式
        /// </summary>
        /// <param name="nMode">类型</param>
        /// <param name="lightTime">第几道光</param>
        /// <returns></returns>
        public bool SoftTrigger(LightConfig config, out string mes)
        {
            mes = "";
            try
            {
                int nRetSum = 0;
                bool bret = SetWorkMode(1);

                nRetSum += bret == true ? 0 : 1;
                //TurnOffAll();
                Thread.Sleep(50);

                int chNum = -1;
                if (!GetCHNum(out chNum))
                {
                    return false;
                }

                for (int a = 0; a < GetModelNum(); a++)
                {
                    for (int i = 1; i <= chNum; i++)
                    {
                        SetLightValue(a, chNum * a + i, config.modelParams[a].LightValue[i - 1]);
                    }
                }

                Thread.Sleep(300);
                if (nRetSum != 0)
                    return false;
            }
            catch (Exception ex)
            {
                mes += "光控触发异常" + ex.Message;
                return false;
            }
            return true;
        }

        /// <summary>
        /// 光控软触发模式
        /// </summary>
        /// <param name="nMode">类型</param>
        /// <param name="lightTime">第几道光</param>
        /// <returns></returns>
        public bool SoftTrigger(LightGroupType nMode,List<LightGroupParam> subLightGroupParams, int lightTime)
        {
            try
            {
                if (lightTime <= 0)
                    lightTime = 1;
                int nRetSum = 0;
                bool bret = SetWorkMode (1);
                nRetSum += bret == true ? 0 : 1;
                TurnOffAll ();
                LightGroupParam lightGroupParam = subLightGroupParams.Find (s => s.LightGroupType == nMode);
                if (lightGroupParam != null)
                {

                    if (lightTime <= lightGroupParam.lightConfigs.Count)
                    {
                        int chNum = -1;
                        if (!GetCHNum(out chNum))
                        {
                            return false;
                        }

                        for (int a = 0; a < GetModelNum(); a++)
                        {
                            for (int i = 1; i <= chNum; i++)
                            {
                                //SetLightValue (this.CHNum * a + i, lightGroupParam.lightConfigs[lightTime - 1].modelParams[a].LightValue[i - 1]);


                                SetLightValue(a, chNum * a + i, lightGroupParam.lightConfigs[lightTime - 1].modelParams[a].LightValue[i - 1]);
                            }
                        }

                    }
                    Thread.Sleep (10);
                    if (nRetSum != 0)
                        return false;
                }


            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// 光控软触发模式
        /// </summary>
        /// <param name="nMode">类型</param>
        /// <param name="lightTime">第几道光</param>
        /// <returns></returns>
        public bool SoftTrigger(List<LightConfig> config, int lightTime,out string mes)
        {
            mes = "";
            try
            {
                if (lightTime <= 0)
                    lightTime = 1;
                int nRetSum = 0;
                bool bret = SetWorkMode(1);
                nRetSum += bret == true ? 0 : 1;
                TurnOffAll();
                if (lightTime <= config.Count)
                {
                    int chNum = -1;
                    if (!GetCHNum(out chNum))
                    {
                        return false;
                    }
                    for (int a = 0; a < GetModelNum(); a++)
                    {
                        for (int i = 1; i <= chNum; i++)
                        {
                            //SetLightValue(this.CHNum * a + i, config[lightTime - 1].modelParams[a].LightValue[i - 1]);
                            SetLightValue(a, chNum * a + i, config[lightTime - 1].modelParams[a].LightValue[i - 1]);
                        }
                    }
                }
                else
                {
                    mes += "配置光控数目不满足触发所需索引";
                    return false;
                }
                Thread.Sleep(10);
                if (nRetSum != 0)
                    return false;
            }
            catch (Exception ex)
            {
                mes += "光控触发异常" + ex.Message;
                return false;
            }
            return true;
        }
      
    }

    /// <summary>
    /// 光控参数分类(如正检，背检)
    /// </summary>
    public class LightGroupParam
    {
        public LightGroupParam()
        { }
        public LightGroupParam(LightGroupType lightGroupType)
        {
           
            LightGroupType = lightGroupType;
        }
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 参数分类
        /// </summary>
        public LightGroupType LightGroupType { get; set; }
      
        /// <summary>
        /// 光控参数
        /// </summary>
        public BindingList<LightConfig> lightConfigs = new BindingList<LightConfig>();

        public int GetLightTime()
        {
         
            return lightConfigs.Count;
        }
        public List<int> GetLightType()
        {
            List<int> trigType = new List<int>();

            foreach (LightConfig item in lightConfigs)
            {
                trigType.Add(item.TriggerSouce);
            }
            return trigType;
        }
    }

   

}
