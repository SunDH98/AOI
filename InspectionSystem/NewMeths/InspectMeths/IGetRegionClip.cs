using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;

namespace InspectionSystem.InspectMeths
{
    public interface IGetRegionClip
    {
        HObject GetClipRegion(string itemName, string dieTypeName, string dieName, string regionName, string methName);
    }
}
