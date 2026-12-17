using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainFlow.AutoRunProcess
{
    public enum ProcessState
    {
        上手臂待料中,
        检测台等待料片中,
        检测台检测中,
        等待中,
    }
    public interface IGetDeviceCurState
    {
        ProcessState GetProcessState();

    }
}
