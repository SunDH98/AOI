using OutReportManager.ProbeForm;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OutReportManager
{
    public partial class FormComBineProbeFile : UserControl
    {
        public FormComBineProbeFile(ProbeFile.ComBineProbeFile probeReport, OutResultFileHelperParam outReportHelperParam)
        {
            InitializeComponent();
            this.outReportHelperParam = outReportHelperParam;
            this.probeReport = probeReport;

            Init();
        }
        OutResultFileHelperParam outReportHelperParam;
        ProbeFile.ComBineProbeFile probeReport;
        public  static string ProbeReportName= "T:\\AOI";
        /// <summary>
        /// 初始化
        /// </summary>
        private void Init()
        {
        
            ppg_combineSet.SelectedObject = probeReport.comBineParam;
            ppg_probeReadSet.SelectedObject = probeReport.probeReadParam;
            probeReport.probeReadParam.PropertyChanged += ProbeReadParam_PropertyChanged;

            txt_fileFromPath.Text = probeReport.combineProbeBaseParam.FilefromPath;
            ckb_outFile.Checked = probeReport.combineProbeBaseParam.IsOutFile;

        }

        private void ProbeReadParam_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName =="ProbeTypes")
            {
                ppg_probeReadSet.SelectedObject = null;
                ppg_probeReadSet.SelectedObject = probeReport.probeReadParam;
            }
            else if (e.PropertyName == "_MapProbeFileDataType")
            {
                ppg_probeReadSet.SelectedObject = null;
                ppg_probeReadSet.SelectedObject = probeReport.probeReadParam;
            }
        }

        private void txt_fileFromPath_MouseLeave(object sender, EventArgs e)
        {
            probeReport.combineProbeBaseParam.FilefromPath = txt_fileFromPath.Text;
        }

       
        private void ckb_outFile_CheckedChanged(object sender, EventArgs e)
        {
            probeReport.combineProbeBaseParam.IsOutFile = ckb_outFile.Checked;
        }

        private void btn_AOISpecialBinOut_Click(object sender, EventArgs e)
        {
            List<string> subMethType = new List<string>();

            if (probeReport.comBineParam.subInspectFileReadParams.Count > 0)
            {
                foreach (var item in probeReport.comBineParam.subInspectFileReadParams)
                {
                    subMethType.Add(item.FileName + "|&|" + item.NGCryWriteBin);

                }
            }

            Form_AOIDefectBinManager form_AOIDefectBinManager = new Form_AOIDefectBinManager(probeReport.comBineParam.AOISpecialDefectBinSets, outReportHelperParam.BList_InspectBinWithMethTypes, subMethType);
            form_AOIDefectBinManager.ShowDialog();
        }

        private void FormComBineProbeFile_Load(object sender, EventArgs e)
        {
          
        }
    }
}
