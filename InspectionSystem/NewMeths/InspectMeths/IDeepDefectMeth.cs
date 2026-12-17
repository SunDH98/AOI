using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InspectionSystem.InspectMeths
{
    public interface IDeepDefectMeth
    {

        List<DefectClassifyType> GetDefectType();
    }
    public class DefectClassifyType
    {
        public DefectClassifyType() { }
        public DefectClassifyType(string typeName, int bin)
        {
            DefectType = typeName;
     
            DefectOutBin = bin;
        }

        [DisplayName("瑕疵类型")]
        public string DefectType { get; set; } = "OK";
        [DisplayName("瑕疵Bin值")]
        public int DefectOutBin { get; set; } = 1;

    }
}
