/**
* 命名空间: OPTController__ExampleCSharp._2008
*
* 功 能： N/A
* 类 名： LightC
*
* Ver 变更日期 		负责人   变更内容
* ───────────────────────────────────
* V0.01 2021/2/1 10:06:05 		DingHw 初版
*
*/

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Diagnostics;

namespace OPTC
{
    public partial class LightC : UserControl
    {
        public Action<int, int,int> SetLightValueAction;//通道，亮度

        public Action<int, int,bool> SetSwitchAction;//model, 通道，开关

        public int model = -1;

        private int channel = 1;
        public int Channel { set { groupBox_CH.Text = "CH" + value; channel = value; }  get { return channel; } }


        private int lightValue=0;
        public int LightValue { set { if (SetLightValueAction != null) SetLightValueAction(model, channel, value);lightValue = value; numericUpDown_LightValue.Value = value; /*checkBox_Switch.Checked = true; */} get { return lightValue; } } 


        private bool onOff = false;
        public bool OnOff { set { if (SetSwitchAction != null) SetSwitchAction(model, channel, value); onOff = value;checkBox_Switch.Checked = value; } get { return onOff; } }

        //public string Status { get { return OnOff ? "ON" : "OFF"; } set { value == "ON" ? (OnOff = true) : (OnOff = false); } }

        public LightC()
        {
            InitializeComponent();
            trackBar_LightValue.DataBindings.Add("Value", this, "LightValue", false, DataSourceUpdateMode.OnPropertyChanged);
            numericUpDown_LightValue.DataBindings.Add("Value", this, "LightValue", false, DataSourceUpdateMode.OnPropertyChanged);
        }

        private void LightC_Load(object sender, EventArgs e)
        {


            //if(!IsDesignMdoe())
            //{
      

            //checkBox_Switch.DataBindings.Add("Checked", this, "OnOff", false, DataSourceUpdateMode.OnPropertyChanged);
            //}

        }


        public static bool IsDesignMdoe()
        {
            bool returnFlag = false;

            if(LicenseManager.UsageMode==LicenseUsageMode.Designtime)
            {
                returnFlag = true;
            }
            else if(Process.GetCurrentProcess().ProcessName == "devenv")
            {
                returnFlag = true;
            }

            return returnFlag;
        }

        private void checkBox_Switch_CheckedChanged(object sender, EventArgs e)
        {
            OnOff = checkBox_Switch.Checked;
        }
    }
}
