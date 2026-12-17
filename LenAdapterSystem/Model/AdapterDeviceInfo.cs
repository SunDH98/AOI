using LenAdapterSystem.Enums;
using Mvotem.Melt.Communicate.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LenAdapterSystem.Model
{
    public class AdapterDeviceInfo
    {
        public AdapterNumType AdapterNumType { get; set; } = AdapterNumType.None;

        public string DeviceVersion { get; set; }

        public string DeviceSN { get; set; }
    }
}
