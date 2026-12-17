using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SubInspectStation.Result
{
    public interface IGenMeasureResultImage
    {
        bool GenResultImage(string filePath,out string mes);
    }
}
