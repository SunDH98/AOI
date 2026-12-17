using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DataStructure
{
    public enum WaferDimention
    {
        TwoInch=2,
        FourInch=4,
        SixInch=6,
        EightInch=8,
    }
    class WaferInfo
    {
        public WaferInfo() { }
        public WaferInfo(string id)
        {
            waferID = id;
        }
        public void SetWaferID(string id)
        {
            waferID = id;
        }
        WaferDimention Dim;

        public string waferID;
        public string lotNo;
        public string waferType;

        public double chipXDim;
        public double chipYDim;
        /// <summary>
        /// untested = -1, ok=0, fail=1;
        /// </summary>
        public short result = -1;

        public WaferInfo Clone()
        {
            WaferInfo temp = new WaferInfo()
            {
                chipXDim = this.chipXDim,
                chipYDim = this.chipYDim,

                waferID = (string)this.waferID.Clone(),
                lotNo = (string)this.lotNo.Clone(),
                waferType = (string)this.waferType.Clone(),
            };
            return temp;
        }
    }
}
