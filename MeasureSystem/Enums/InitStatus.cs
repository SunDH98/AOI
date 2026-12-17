using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeasureSystem.Enums
{
    public enum InitStatus
    {
        初始化完成,

        量测台目标文件不存在,
        未进行匹配参数设置,

        检测项定位部分未创建,
        检测区域未进行定义,

        检测项参数文件不存在,
        检测项定位参数文件不存在,
        检测项卡通图区域文件不存在,
        检测区域参数文件不存在,

        量测台初始化异常,
        量测项初始化异常,
        量测方法初始化异常,

        方法检测参数文件不存在,
        方法基础参数文件不存在,
        方法判断参数文件不存在,
    }
}
