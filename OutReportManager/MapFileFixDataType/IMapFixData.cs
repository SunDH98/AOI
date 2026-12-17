using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OutReportManager.MapFileFixDataType
{
    public interface IMapTypeFileData
    {
        void NoCombineOutFixData(List<string> ProbeFileOutData, List<DataStructure.ChipInfo> chipss, MapFixDataOutConfig config);

        void CombineOutFixData(ProbeFile.ProbeReadParam probeReadParam, List<publicReportNeedData> publicReportNeedData, ChipInfoCol stFinshChipInfo, CombineProbeOutData combineProbeOutData,List<string> probeNGBins);
    }

    public class MapFixDataOutConfig
    {
        public string NGBin = "152";
        public bool UseSummaryOut = false;

    }
}
