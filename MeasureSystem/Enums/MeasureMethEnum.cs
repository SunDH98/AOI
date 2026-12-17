using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace MeasureSystem.Enums
{
    public static class EnumExtensions
    {
        public static string GetDescription(this Enum value)
        {
            var field = value.GetType().GetField(value.ToString());
            var attribute = field?.GetCustomAttribute<DescriptionAttribute>();
            return attribute?.Description ?? value.ToString();
        }
    }
    public enum Transition
    {
        [Description("all")]
        所有,
        [Description("positive")]
        暗到亮,
        [Description("negative")]
        亮到暗,
    }
    public enum PointSelect
    {
        [Description("all")]
        所有,
        [Description("first")]
        第一个,
        [Description("last")]
        最后一个,
    }
    public enum FitlineAlgorithm
    {
        regression,
        huber,
        tukey,
        gauss,
        drop
    }
}
