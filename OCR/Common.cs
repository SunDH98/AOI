/*******************************************************************************************************************************************************************************************************************************************************
**       Copyright (c) 2021 All Rights Reserved.
**       CLR版本： 4.0.30319.42000
**       机器名称：DESKTOP-OJ9FLG9
**       唯一标识：45e6778a-be71-4c7f-be36-263e1bca2c1a
**       创建人：  DingHW
**       电子邮箱：496407151@qq.com
**       创建时间：2021/8/24 20:22:33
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
using System.ComponentModel.Design;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;

namespace WaferThick
{
    public class Common
    {
    }


    [Serializable]
    [TypeConverter(typeof(ComboxConverter))]
    public class NameList
    {
        public NameList(string cName, List<string> nList)
        {
            CurrentName = cName;
            nameList = nList;
        }

        private string currentName;
        public List<string> nameList { set; get; }

        public string CurrentName
        {
            get
            {
                return currentName;
            }

            set
            {
                currentName = value;
            }
        }

        public override string ToString()
        {
            return currentName;
        }

    }

    public class ComboxConverter : TypeConverter
    {
        public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
        {
            return true;
        }

        //使指定对象转换为字符串
        public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
        {

            NameList ns = value as NameList;

            if (ns != null)
            {
                return ns.CurrentName;
            }
            else
            {
                return base.ConvertTo(context, culture, value, destinationType);
            }

        }

        public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
        {
            return true;
        }

        //从字符串转换为制定对象
        public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
        {

            object obj = context.Instance;

            string property = context.PropertyDescriptor.Name;

            Type type = obj.GetType();

            PropertyInfo prop = type.GetProperty(property);

            object nls = prop.GetValue(obj);


            if (nls != null)
            {
                NameList nl = nls as NameList;

                nl.CurrentName = (string)value; //编辑下拉框中的items
                return nl;
            }

            return base.ConvertFrom(context, culture, value);
        }


        public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
        {
            return true;
        }

        //指定标准选项
        public override StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
        {
            object obj = context.Instance;

            string property = context.PropertyDescriptor.Name;


            Type type = obj.GetType();

            PropertyInfo prop = type.GetProperty(property);

            object nls = prop.GetValue(obj);

            if (nls != null)
            {
                NameList nl = nls as NameList;

                return new StandardValuesCollection(nl.nameList); //编辑下拉框中的items
            }

            return new StandardValuesCollection(new string[] {  }); //编辑下拉框中的items
        }

        //指定不可编辑
        public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
        {
            return true;
        }

    }
}
