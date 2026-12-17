using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OutReportManager.ProbeFile
{
    public interface ISourceFileCombine
    {
        bool IsDataFileExit(string oriPath, string waferID, string deviceNameID, string recipeName, string cassetID, string station, out string mes);
        bool IsDataFileExit(string oriPath, string waferID, string deviceNameID, string recipeName, string cassetID, string station,string ScoureName ,out string mes);
        OutReportMes ReadfFile(string filePath, ChipInfoCol chipInfoCol, CombineProbeOutData combineProbeOutData, out string mes);
        bool JudgeFileExIT(DirectoryInfo dirInfo, string fileName, ref string filePath);

      
    }
}
