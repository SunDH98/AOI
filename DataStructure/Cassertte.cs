using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DataStructure
{
    public enum WaferInCassertte
    {
        SETTONULL=0,
        SETTOFILLED=2,
        SCANNEDNULLBUTSETFILLED=4,
        SCANNEDFILLED=8,
        TESTING=16,
        TESTEDPASS=32,
        TESTEDFAIL=64,
    }
    public class Cassertte
    {
        public Cassertte(int index,int fulWCnt)
        {
            Number = index;
            FullWaferCount = fulWCnt;
            wafersInfo = new List<WaferInfo>();
            waferStatus = new List<int>();
            for (int i = 0; i < fulWCnt; i++)
            {
                wafersInfo.Add(new WaferInfo());
                waferStatus.Add(0);
            }
                    }
        const string noWafer = "NULL";
        
        bool enabled = true;        
        public bool Enabled { get { return enabled; } set { enabled = value; } }

        int Number;
        List<int> waferStatus;
        public System.Drawing.Color GetColor(int idx)
        {
            WaferInCassertte val = GetStatus(idx);
            switch (val)
            {
                case WaferInCassertte.SETTONULL: return System.Drawing.Color.White;
                case WaferInCassertte.SETTOFILLED: return System.Drawing.Color.LightBlue;
                case WaferInCassertte.SCANNEDNULLBUTSETFILLED: return System.Drawing.Color.Orange;
                case WaferInCassertte.SCANNEDFILLED: return System.Drawing.Color.Blue;
                case WaferInCassertte.TESTING: return System.Drawing.Color.Yellow;
                case WaferInCassertte.TESTEDPASS: return System.Drawing.Color.Green;
                case WaferInCassertte.TESTEDFAIL: return System.Drawing.Color.Red;
                default: return System.Drawing.Color.White;
            }

        }

        public WaferInCassertte GetStatus(int idx)
        {
            if (!enabled||waferStatus.Count<idx+1) return WaferInCassertte.SETTONULL;
            return (WaferInCassertte)waferStatus[idx];

        }
        public void AddWafer(string waferNo)
        {
            
        }
        public void FillUpCasserttle(List<bool> wafers)
        {
            waferStatus.Clear();
            for (int i = 0; i < wafers.Count; i++)
            {
                if (wafers[i])
                    waferStatus.Add((int)WaferInCassertte.SETTOFILLED);
                else waferStatus.Add(0);
            }
        }
        public void AddWaferToCasserttle(int idx)
        {
            while (true)
            {
                if (waferStatus.Count < idx + 1)
                    waferStatus.Add(0);
                else break;
            }
            waferStatus.Add((int)WaferInCassertte.SETTOFILLED);
        }
        public void AddScannedWaferToCasserttle(int idx, bool res)
        {
           if(res) waferStatus[idx] = (int)WaferInCassertte.SCANNEDFILLED;
           else
           {
               if(waferStatus[idx]==(int)WaferInCassertte.SETTOFILLED)
                   waferStatus[idx] = (int)WaferInCassertte.SCANNEDNULLBUTSETFILLED;
           }
        }
        public void SetPlate(int waf, bool havePlate)
        {
            waferStatus[waf] = havePlate? (int)WaferInCassertte.SETTOFILLED : 0;
        }
        public bool ContainsWaferNo(string waferNo)
        {
            foreach (var item in wafersInfo)
            {
                if(item.waferID.Equals(waferNo))
                {
                    return true;
                }
            }
            return false;
        }

        public int WaferPanelCount { get { return wafersInfo.Count; } }

        public int FullWaferCount;

        List<WaferInfo> wafersInfo;

        public Cassertte Clone()
        {
            Cassertte temp = new Cassertte(this.Number, this.FullWaferCount);
            for (int i = 0; i < this.waferStatus.Count; i++)
            {
                temp.waferStatus[i] = this.waferStatus[i];
            }
            return temp;
        }
    }
}
