using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LenAdapterSystem.Model
{
    public class MotorParam
    {
        public int PositiveLimitSoft { get; set; }

        public int NegativeLimitSoft { get; set; }

        public int Speed { get; set; }

        public int Acceleration { get; set; }
    }
}
