using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;

namespace InspectionSystem.InspectMeths
{
    public interface IGetCompareResult
    {

        /// <summary>
        /// 获取对比
        /// </summary>
        /// <param name="area"></param>
        /// <param name="compareRegion"></param>
        /// <param name="cryIndex"></param>
        /// <param name="commonDatas"></param>
        /// <returns></returns>
        bool GetCompareRegion(HObject area, out HObject compareRegion,out string mes, int cryIndex, CommonDatas commonDatas, DefectMethInfo methInfo, RunMode runMode);

        /// <summary>
        /// 获取功能是否启用
        /// </summary>
        /// <returns></returns>
        bool GetCompareFuction();
    }
}
