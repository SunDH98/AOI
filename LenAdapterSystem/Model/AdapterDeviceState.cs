using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LenAdapterSystem.Model
{
    public class AdapterDeviceState
    {
        public int AxisCurrentPos { get; set; }

        public bool AxisEnable { get; set; }

        public bool AxisError { get; set; }

        public bool AxisBusy { get; set; }

        public bool AxisPositiveLimit { get; set; }

        public bool AxisNegativeLimit { get; set; }

        public bool AxisPositiveLimitSoft { get; set; }

        public bool AxisNegativeLimitSoft { get; set; }
    }
}
