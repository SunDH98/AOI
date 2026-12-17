/**********************************************

      类 名 称:Performance
      命名空间:D_COW.Common
      创建时间:2021/6/1 17:06:12
      作    者:DingHW
      描    述：
      修改时间:
      修 改 人:
      版 本 号:v1.0.0

**********************************************/

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace D_AOISystem
{
    public class Performance
    {
        
        PerformanceCounter cpuCounter ;
        PerformanceCounter totalCpu ;
        PerformanceCounter ramCounter;


        public Performance()
        {
            string name = Process.GetCurrentProcess().ProcessName;
            cpuCounter = new PerformanceCounter("Process", "% Processor Time", name);
            totalCpu = new PerformanceCounter("Processor", "% Processor Time", "_Total", true);
            ramCounter = new PerformanceCounter("Process", "Working Set", name);
        }

        public  string GetPerformance()
        {
            try
            {
                var value = totalCpu.NextValue();
                string TotalCPU = value.ToString("f2") + " %";
                string CPU = (cpuCounter.NextValue() / Environment.ProcessorCount).ToString("f2") + " %";
                string Memory = (ramCounter.NextValue() / 1024 / 1024).ToString("f2") + " MB";

                return string.Format("总CPU:{0} | 内存:{1} | CPU:{2}", TotalCPU, Memory, CPU);

            }
            catch (Exception ex)
            {
                Console.WriteLine("性能计数器异常,请输入CMD运行后输入LODCTR/R");
            }

            return "";
        }
    }
}
