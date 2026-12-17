/*******************************************************************************************************************************************************************************************************************************************************
**       Copyright (c) 2021 All Rights Reserved.
**       CLR版本： 4.0.30319.42000
**       机器名称：DESKTOP-OJ9FLG9
**       唯一标识：a533a405-e083-4b3e-9cbd-d37b0e139d1e
**       创建人：  DingHW
**       电子邮箱：496407151@qq.com
**       创建时间：2021/2/1 15:06:29
**       描述：
*=======================================================================================================================================================================================================================================================
*修改标记
*修改时间：time
*修改人： username
*版本号： V1.0.0.0
*描述：
*************************************************************************************************************************************************************************************************************************************************************/



using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;


namespace OPTC
{
    [Serializable]
    public class SeqTableData
    {
        [DisplayName("触发源"), Range(1, 4)]
        public int TrgSrc { set; get; } = 1;

        [DisplayName("CH1"), Range(0, 255)]
        public int Int_CH1 { set; get; }

        [DisplayName("脉宽1"), Range(0, 2000)]
        public int TrgWth_CH1 { set; get; }

        [DisplayName("CH2"), Range(0, 255)]
        public int Int_CH2 { set; get; }

        [DisplayName("脉宽2"), Range(0, 2000)]
        public int TrgWth_CH2 { set; get; }

        [DisplayName("CH3"), Range(0, 255)]
        public int Int_CH3 { set; get; }

        [DisplayName("脉宽3"), Range(0, 2000)]
        public int TrgWth_CH3 { set; get; }

        [DisplayName("CH4"), Range(0, 255)]
        public int Int_CH4 { set; get; }

        [DisplayName("脉宽4"), Range(0, 2000)]
        public int TrgWth_CH4 { set; get; }


        //int trgSrc = 1;
        //int int_CH1;
        //int int_CH2;
        //int int_CH3;
        //int int_CH4;

        //int trgWth_CH1;
        //int trgWth_CH2;
        //int trgWth_CH3;
        //int trgWth_CH4;

    }


    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
    public class RangeAttribute : System.Attribute
    {
        public RangeAttribute(int _min, int _max)
        {
            this.max = _max;
            this.min = _min;
        }
        private int max;
        public int Max
        {
            get; set;
        }
        private int min;
        public int Min
        {
            get; set;
        }
        private string errorMessage;
        public string ErrorMessage
        {
            get; set;
        }
        public bool Validate(int _value)
        {
            return _value >= min && _value <= max;
        }

      
    }


}
