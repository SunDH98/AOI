using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeasureSystem.MethViews
{
    public interface IMethForm
    {
        string DisplayName { get; }
        void SaveParam();
    }
}
