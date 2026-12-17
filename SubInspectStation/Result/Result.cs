using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubInspectStation.Result
{
    public class CryResult
    {
        public CryResult() { }
        public CryResult(int row, int col)
        {
            WaferRow = row;
            WaferColumn = col;
        }
        public int WaferRow { get; set; }

        public int WaferColumn { get; set; }

        public virtual void DisposeData()
        {

        }
    }
}
