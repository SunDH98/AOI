using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace InspectionSystem.UI
{
    public partial class FormDeepDefectCheckMethParam : UserControl
    {
        public FormDeepDefectCheckMethParam(VisionInspectItem InspectItem,InspectMeths.InspectParam thresholdInspectParam,InspectMeths.Meth_DeepDefectCheck meth, List<InspectMeths.ThresholdParam> thresholdParams)
        {
            InitializeComponent();
            if (thresholdInspectParam is InspectMeths.DeepDefectCheckInspectParam)
            {
                this.Param = thresholdInspectParam as InspectMeths.DeepDefectCheckInspectParam;
            }
            this.thresholdParams = thresholdParams;
            GlobalInspectItem = InspectItem;
            Meth = meth;
            SetParam();
        }
        VisionInspectItem GlobalInspectItem;
        InspectMeths.DeepDefectCheckInspectParam Param = new InspectMeths.DeepDefectCheckInspectParam();
        List<InspectMeths.ThresholdParam> thresholdParams;
        InspectMeths.Meth_DeepDefectCheck Meth;
        /// <summary>
        /// 参数设置
        /// </summary>
        private void SetParam()
        {
            cbx_use.Checked = (Param.FuctionMode & 0x01) != 0 ? true : false;
            nud_zoomSize.Value = Param.ZoomSize;
            cbx_useZoom.Checked = Param.ZoomRegion;
            cbx_useVariaResult.Checked = Param.UseCompareReust; 

            FormThresholdParam formThresholdParam = new FormThresholdParam(thresholdParams);
            formThresholdParam.Dock = DockStyle.Fill;
            formThresholdParam.Show();
            gbx_thresholdParams.Controls.Add(formThresholdParam);


            foreach (var item in GlobalInspectItem.VaritionModels)
            {
                foreach (var itemModel in item.VaritionParam.VaritionItemModels)
                {
                    cbx_varitionItem.Items.Add(itemModel.ItemName);
                }
            }
            cbx_varitionItem.SelectedItem = Param.UseVaritionItemName;

            ppgt_inspectParam.SelectedObject = Param;
        }
        /// <summary>
        /// 参数保存
        /// </summary>
        public void SaveParam()
        {
            Param.FuctionMode = cbx_use.Checked ? Param.FuctionMode | (0x01) : Param.FuctionMode & (0xFE);
            Param.ZoomSize = Convert.ToInt32(nud_zoomSize.Value);
            Param.ZoomRegion = cbx_useZoom.Checked;
            Param.UseCompareReust = cbx_useVariaResult.Checked;
            if (cbx_varitionItem.SelectedItem != null)
            {
                Param.UseVaritionItemName = cbx_varitionItem.SelectedItem.ToString();
            }
            else
            {
                Param.UseVaritionItemName = "Null";
            }
        }

        private void btn_selectModel_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "模型文件hdl|*.hdl";
            //ofd.InitialDirectory = Environment.CurrentDirectory;
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                if (File.Exists(ofd.FileName))
                {
                    if (Param.mModelBasePath==string.Empty)
                    {
                        string[] path = Meth.BaseParamFilePath.Split('\\');
                        int needNum = 0;
                        for (int i = 0; i < path.Count(); i++)
                        {
                            if (path[i] != string.Empty)
                            {
                                Param.mModelBasePath += path[i]+"\\";
                                needNum++;
                            }
                            if (needNum==3)
                            {
                                Param.mModelBasePath += "\\DeepModel";
                                break;
                            }
                        }
                    }
                    if (!Directory.Exists(Param.mModelBasePath))
                    {
                        Directory.CreateDirectory(Param.mModelBasePath);
                    }
                
                    if (Param.mModelBasePath + "\\" + ofd.SafeFileName!=ofd.FileName)
                    {
                        if (Path.GetFullPath(Param.mModelBasePath + "\\" + ofd.SafeFileName)!=Path.GetFullPath(ofd.FileName))
                        {
                            if (File.Exists(Param.mModelBasePath + "\\" + ofd.SafeFileName))
                            {
                                File.Delete(Param.mModelBasePath + "\\" + ofd.SafeFileName);
                            }
                            File.Copy(ofd.FileName, Param.mModelBasePath + "\\" + ofd.SafeFileName);
                        }
                    }
                }

                Param.mModelName = ofd.SafeFileName;
                Meth.param.ModelFilename = Param.mModelBasePath + "\\" + ofd.SafeFileName;

                if (Meth.ins.DLModelHandleInfer.IsInitialized())
                {
                    Meth.ins.Dispose();
                }
                Meth.param.DeviceRuntime = DeepL.DeviceEnum.openvino;
                Meth.param.BatchSize = Param.BatchSize;
                Meth.ins.LoadModel(Meth.param);
                MessageBox.Show("加载完成");
            }
        }
    }
}
