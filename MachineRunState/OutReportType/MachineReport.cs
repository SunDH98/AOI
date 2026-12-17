using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace MachineRunState.OutReportType
{
    [XmlInclude(typeof(NCZCMachineReport))]
    [XmlInclude(typeof(WHSAMachineReport))]
    [XmlInclude(typeof(AoyYangMachineReport))]
    [XmlInclude(typeof(SQJC_COTMachineReport))]
    public abstract class MachineReport
    {
        public virtual bool OutReport(EquipmentData equipmentData,TimeSpan timeSpan,MachineStateParam param)
        {
            return true;
        }
       
    }
}
