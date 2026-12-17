using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotionCard
{
    public interface IHomeOperator
    {
        bool GoHomeAxisWithOutAsync(int Axis_ID,double homeShiftValue);
    }
}
