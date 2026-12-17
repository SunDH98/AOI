using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Measurement
{
    static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            string strProductPath = "C:\\RecipeParam\\Products";
            string strCurrentProject = "BPB0F11W";
            string strPosition = "DX_1";
            VisionInspectPlat InspectPlat = new VisionInspectPlat (strProductPath, strCurrentProject, InspectPlatType.量测, strPosition);
            Measurement.MeasureMent_Main m_GlobleObj = new MeasureMent_Main (ref InspectPlat);
            Application.Run(m_GlobleObj);
        }
    }
}
