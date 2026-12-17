using CSharp_OPTControllerAPI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace OPTC
{
    public class LightControlModel
    {
        public LightControlModel() { }
        public LightControlModel(string name,int modelNum,int chNum)
        {
            ConnectString = name;
            ModelNum = modelNum;
            CHNum = chNum;
        }
        [XmlIgnore]
        public bool isOpenSuccess { get; set; }
        public OPTControllerAPI OPTControllerApi = new OPTControllerAPI();

        /// <summary>
        /// 模块数
        /// </summary>
        public int ModelNum { get; set; } = 2;

        /// <summary>
        /// 通道数
        /// </summary>
        public int CHNum { get; set; } = 4;
    
        public string ConnectString { set; get; } = "";

        public bool GetConnectState()
        {
            return isOpenSuccess;
        }

        public bool OpenLightControl(ConnectionType connectionType)
        {
            if (isOpenSuccess)
            {
                return true;
            }

            int lRet = -1;

            switch (connectionType)
            {
                case ConnectionType.串口:
                    lRet = OPTControllerApi.InitSerialPort(ConnectString);
                    break;
                case ConnectionType.网口:
                    lRet = OPTControllerApi.CreateEthernetConnectionByIP(ConnectString);
                    break;
                default:
                    break;
            }

            if (lRet == 0)
            {
                isOpenSuccess = true;
            }
            else
            {
                isOpenSuccess = false;
            }
            return isOpenSuccess;
        }
        public bool CloseLightControl(ConnectionType connectionType)
        {
            int lRet = -1;

            switch (connectionType)
            {
                case ConnectionType.串口:
                    lRet = OPTControllerApi.ReleaseSerialPort();
                    break;
                case ConnectionType.网口:
                    lRet = OPTControllerApi.DestroyEthernetConnect();
                    break;
                default:
                    break;
            }

            isOpenSuccess = false;
            if (lRet == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public int ReadWorkMode()
        {
            int mode = -1;
            OPTControllerApi.ReadWorkMode(ref mode);
            return mode;
        }
        public bool SetWorkMode(int mode)
        {
            int ret = 0;

            if (mode == 1)
            {
                ret += OPTControllerApi.SetWorkMode(0);//常亮模式
            }
            else
            {
                ret += OPTControllerApi.SetWorkMode(1);//常用触发模式
                for (int i = 0; i < ModelNum; i++)
                {
                    ret += OPTControllerApi.SetTriggerMode(i + 1, 2);
                }
            }

            if (ret == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool TurnOffAll()
        {
            int num = ModelNum * CHNum;

            int[] channel = new int[num];
            for (int i = 0; i < channel.Length; i++)
            {
                channel[i] = i + 1;
            }
         
            int ret = OPTControllerApi.TurnOffMultiChannel(channel, channel.Length);
            if (ret==0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 设置光控参数
        /// </summary>
        /// <param name="lightConfigs"></param>
        public bool SetSeq(BindingList<LightConfig> lightConfigs,int modelStart)
        {
            int cout = lightConfigs.Count;
            int ret = -1;
            for (int i = 0; i < ModelNum; i++)
            {
                int[] triggerSouceF = new int[cout];
                int[] intensityF = new int[cout * CHNum];
                int[] pulseWidthF = new int[cout * CHNum];
                for (int a = 0; a < cout; a++)
                {
                    triggerSouceF[a] = lightConfigs[a].TriggerSouce;

                    for (int b = 0; b < lightConfigs[a].modelParams[i].LightValue.Length; b++)
                    {
                        intensityF[CHNum * a + b] = lightConfigs[a].modelParams[i+ modelStart].LightValue[b];
                        pulseWidthF[CHNum * a + b] = lightConfigs[a].modelParams[i+ modelStart].LightTime[b];
                    }
                }
                if (isOpenSuccess)
                {
                    ret = OPTControllerApi.SetSeqTable(i + 1, cout, triggerSouceF, intensityF, pulseWidthF);
                    if (ret!=0)
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }
            return true;
        }

        public bool ResSeq()
        {
            if (!isOpenSuccess)
            {
                return false;
            }
            int ret = 0;
            for (int i = 0; i < ModelNum; i++)
            {
                ret += OPTControllerApi.ResetSEQ(i + 1);
            }

            return ret == 0 ? true : false;
        }
        public void SetSwitch(int channel, bool OnOff)
        {
            if (isOpenSuccess)
            {
                if (OnOff)
                {
                    OPTControllerApi.TurnOnChannel(channel);
                }
                else
                {
                    OPTControllerApi.TurnOffChannel(channel);
                }
            }
        }
        /// <summary>
        /// 读取常亮值
        /// </summary>
        /// <param name="channel"></param>
        /// <param name="LightValue"></param>
        public void ReadLightValue(int channel, ref int LightValue)
        {
          
            if (isOpenSuccess)
                OPTControllerApi.ReadIntensity(channel, ref LightValue);
        }
        public void SetLightValue(int channel, int LightValue)
        {
            if (isOpenSuccess)
                OPTControllerApi.SetIntensity(channel, LightValue);
        }
        public bool ReadStepCount(out int count)
        {
            int read = -1;
            count = -1;
            List<int> readCounts = new List<int>();
            for (int i = 0; i < ModelNum; i++)
            {
                OPTControllerApi.ReadStepCount(i + 1, ref read);
                readCounts.Add(read);
            }
            if (readCounts.Count > 0)
            {
                if (readCounts.All(s=>s.Equals(readCounts.First())))
                {
                    count = readCounts.First();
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

        public void ReadSeqTable(int model, BindingList<LightConfig> config)
        {
            int maxCount = config.Count;
            int SeqCont = 0;
            int[] triggerSouceF = new int[maxCount];
            int[] intensityF = new int[maxCount * CHNum];
            int[] pulseWidthF = new int[maxCount * CHNum];
            for (int i = 0; i < ModelNum; i++)
            {
                OPTControllerApi.ReadSeqTable(i + 1, ref SeqCont, triggerSouceF, intensityF, pulseWidthF);
                for (int a = 0; a < config.Count; a++)
                {
                    config[a].TriggerSouce = triggerSouceF[0];
                    for (int b = 0; b < CHNum; b++)
                    {
                        config[a].modelParams[i + model].LightValue[b] = intensityF[CHNum * a + b];
                        config[a].modelParams[i + model].LightTime[b] = pulseWidthF[CHNum * a + b];
                    }
                }
            }

        }

        public void SetSeqTable(int model, BindingList<LightConfig> config)
        {
            int cout = config.Count;
            for (int i = 0; i < ModelNum; i++)
            {
                int[] triggerSouceF = new int[cout];
                int[] intensityF = new int[cout * CHNum];
                int[] pulseWidthF = new int[cout * CHNum];
                for (int a = 0; a < cout; a++)
                {
                    triggerSouceF[a] = config[a].TriggerSouce;

                    for (int b = 0; b < config[a].modelParams[i + model].LightValue.Length; b++)
                    {
                        intensityF[CHNum * a + b] = config[a].modelParams[i + model].LightValue[b];
                        pulseWidthF[CHNum * a + b] = config[a].modelParams[i + model].LightTime[b];
                    }
                }
                OPTControllerApi.SetSeqTable(i + 1, cout, triggerSouceF, intensityF, pulseWidthF);
            }

        }
    }
}
