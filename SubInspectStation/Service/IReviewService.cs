using InspectDataSummary;
using SubInspectStation.Models;
using SubInspectStation.Param;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubInspectStation.Service
{
    public interface IReviewService
    {
        bool Run(List<DataStructure.ChipInfo> chipInfos, WaferStatue waferStatue, ReviewWorkerParam workParam, RunProcessData runProcessData, out string mes);
    }
}
