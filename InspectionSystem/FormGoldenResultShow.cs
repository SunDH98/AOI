using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HalconDotNet;

namespace InspectionSystem
{
    public partial class FormGoldenResultShow : Form
    {
        public FormGoldenResultShow(List<HObject> imgs, VisionInspectPlat inspectPlat,CryInspectMes cryInspectMes)
        {
            InitializeComponent();
            this.globalImgs = imgs;
            this.globalInspectPlat = inspectPlat;
            this.globalCryInspectMes = cryInspectMes;
    
            Init();
        }

        /// <summary>
        /// 检测对象
        /// </summary>
        VisionInspectPlat globalInspectPlat;
        /// <summary>
        /// 检测对象
        /// </summary>
        VisionInspectItem globalInspectItem;
        /// <summary>
        /// 差异对象
        /// </summary>
        VariationModelMeth globalVaritionModelMeth;
        /// <summary>
        /// 
        /// </summary>
        VaritionItemParam globalVaritionItemParam;
        /// <summary>
        /// 定位数据
        /// </summary>
        CryInspectMes globalCryInspectMes;


        /// <summary>
        /// 检测图像
        /// </summary>
        List<HObject> globalImgs;

        HObject DispImg;

        void Init()
        {
            cbx_inspectItem.Items.Clear();
            foreach (var item in globalInspectPlat.InspectItems)
            {
                cbx_inspectItem.Items.Add(item.InspectItemName);
            }
        }
        List<List<VaritionProcessResult>> processResults = new List<List<VaritionProcessResult>>();
        private void btn_show_Click(object sender, EventArgs e)
        {
            if (globalInspectItem != null)
            {
                VariationModelMeth meth = globalInspectItem.VaritionModels.Find(s => s.ModelName == cbx_variationModels.SelectedItem.ToString());
                if (meth != null)
                {
                    List<HObject> inspectImgs = new List<HObject>();
                    HTuple imgChannel;
                    HOperatorSet.CountChannels(DispImg, out imgChannel);

                    inspectImgs.Add(DispImg);
                    //是否彩色图
                    if (imgChannel == 3)
                    {
                        HObject imgRed;
                        HObject imgGreen;
                        HObject imgBlue;
                        HObject imgGray;
                        VisionInspectPlat.RgbToGray(DispImg, out imgRed, out imgGreen, out imgBlue, out imgGray);
                        inspectImgs.Add(imgRed);
                        inspectImgs.Add(imgGreen);
                        inspectImgs.Add(imgBlue);
                        inspectImgs.Add(imgGray);
                    }

                    List<HObject> region;
                    processResults = new List<List<VaritionProcessResult>>();
                    HObject cryImg;
                    meth.OutlineVariationCompare(inspectImgs, globalCryInspectMes,globalInspectItem.inspectItemParam.FollowMatchName, out region, out cryImg, out processResults);

                    if (cbx_itemVarition.SelectedIndex != -1)
                    {
                        HObject imgMean;
                        HObject imgVar;
                        if (meth.VaritionParam.ReTrainModelWhenInspect)
                        {
                            HOperatorSet.GetVariationModel(out imgMean, out imgVar, meth.VaritionParam.TemporaryVaritionModelID);
                        }
                        else
                        {
                            HOperatorSet.GetVariationModel(out imgMean, out imgVar, meth.VaritionParam.VaritionModelID);
                        }
                        hWindow_Mean.ClearWindow();
                        hWindow_Mean.DispImage(imgMean);
                        if (meth.VaritionParam.VaritionItemModels[cbx_itemVarition.SelectedIndex].Use)
                        {
                            cbx_processResults.Items.Clear();
                            if (processResults.Count>0)
                            {
                                foreach (var item in processResults[cbx_itemVarition.SelectedIndex])
                                {
                                    cbx_processResults.Items.Add(item.Name);
                                }

                                hWindow_Mean.DispObj(region[cbx_itemVarition.SelectedIndex]);
                                hWindow_main.ClearWindow();
                                hWindow_main.DispImage(cryImg);
                               
                                hWindow_main.DispObj(region[cbx_itemVarition.SelectedIndex]);
                                #region 重新定位判读是否定位有误
                                //if (globalInspectItem.inspectItemParam.UseToMatch)
                                //{
                                //    MatchMeths.MatchResult match1 = new MatchMeths.MatchResult();
                                //    globalInspectItem.StartMatchOnly(cryImg, ref match1);

                                //    MatchMeths.MatchResult match2 = new MatchMeths.MatchResult();
                                //    globalInspectItem.StartMatchOnly(imgMean, ref match2);

                                //    double rowDiff;
                                //    double colDiff;
                                //    double angleDiff;
                                //    string mes = "";
                                //    HTuple deg = new HTuple();
                                //    if (match1.matchPoint.Count == match2.matchPoint.Count)
                                //    {
                                //        for (int i = 0; i < match1.matchPoint.Count; i++)
                                //        {
                                //            rowDiff = match1.matchPoint[i].Row - match2.matchPoint[i].Row;
                                //            colDiff = match1.matchPoint[i].Col - match2.matchPoint[i].Col;
                                //            angleDiff = match1.matchPoint[i].Angle - match2.matchPoint[i].Angle;
                                //            deg.Dispose();
                                //            HOperatorSet.TupleDeg(angleDiff, out deg);
                                //            mes += "RowDiff:" + rowDiff.ToString("f3") + "|ColDiff:" + colDiff.ToString("f3") + "AngleDiff" + angleDiff.ToString("f3") + "\r\n";
                                //        }
                                //        MessageBox.Show(mes);
                                //    }
                                //}
                                #endregion
                            }

                        }
                        else
                        {
                            MessageBox.Show(cbx_itemVarition.SelectedItem.ToString() + "未启用检测");
                        }
                    }

                    imgChannel.Dispose();
                    cryImg.Dispose();
                }
            }
        }

        private void cbx_inspectItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbx_inspectItem.SelectedIndex != -1)
            {
                DispImg = globalImgs[cbx_inspectItem.SelectedIndex];
                globalInspectItem = globalInspectPlat.InspectItems.Find(s => s.InspectItemName.Equals(cbx_inspectItem.SelectedItem.ToString()));
                cbx_variationModels.Items.Clear();
                cbx_itemVarition.Items.Clear();
                foreach (var item in globalInspectItem.VaritionModels)
                {
                    cbx_variationModels.Items.Add(item.ModelName);
                }
                cbx_variationModels.SelectedIndex = -1;
                if (cbx_variationModels.Items.Count>0)
                {
                    cbx_variationModels.SelectedIndex = 0;
                }
            }
        }

        private void FormGoldenResultShow_Load(object sender, EventArgs e)
        {
            cbx_inspectItem.SelectedIndex = 0;
        }

        private void cbx_variationModels_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbx_variationModels.SelectedIndex != -1)
            {
                globalVaritionModelMeth = globalInspectItem.VaritionModels[cbx_variationModels.SelectedIndex];
                ppgt_VariaParam.SelectedObject = globalVaritionModelMeth.VaritionParam;
                cbx_itemVarition.Items.Clear();
                foreach (var item in globalVaritionModelMeth.VaritionParam.VaritionItemModels)
                {
                    cbx_itemVarition.Items.Add(item.ItemName);
                }
                cbx_itemVarition.SelectedIndex = -1;
                if (cbx_itemVarition.Items.Count > 0)
                {
                    cbx_itemVarition.SelectedIndex = 0;
                }
            }
        }

        private void cbx_itemVarition_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbx_itemVarition.SelectedIndex != -1)
            {
                if (globalVaritionModelMeth!=null)
                {
                    globalVaritionItemParam = globalVaritionModelMeth.VaritionParam.VaritionItemModels[cbx_itemVarition.SelectedIndex];
                    ppgt_varitionItemParam.SelectedObject = globalVaritionItemParam;
                }
            }
        }

        private void btn_saveParam_Click(object sender, EventArgs e)
        {
            if (globalVaritionModelMeth!=null)
            {
                globalVaritionModelMeth.SaveParam();
            }
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            if (txt_newItemName.Text.Trim() == "")
            {
                MessageBox.Show("请输入新名称");
                return;
            }
            string name = txt_newItemName.Text.Trim();
            if (globalVaritionModelMeth!=null)
            {
                foreach (var item in globalVaritionModelMeth.VaritionParam.VaritionItemModels)
                {
                    if (item.ItemName == name)
                    {
                        MessageBox.Show("已有同名，请修改名称后重新添加");
                        return;
                    }
                }
            }
            cbx_itemVarition.Items.Add(name);

            globalVaritionModelMeth.VaritionParam.VaritionItemModels.Add(new VaritionItemParam(name));
        }

        private void btn_del_Click(object sender, EventArgs e)
        {
            if (cbx_itemVarition.SelectedIndex != -1)
            {
                if (globalVaritionModelMeth != null)
                {
                    if (globalVaritionModelMeth.VaritionParam.VaritionItemModels.Count> cbx_itemVarition.SelectedIndex)
                    {
                        globalVaritionModelMeth.VaritionParam.VaritionItemModels.RemoveAt(cbx_itemVarition.SelectedIndex);
                        cbx_itemVarition.Items.RemoveAt(cbx_itemVarition.SelectedIndex);
                    }
                }
            }
        }

        private void cbx_processResults_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbx_processResults.SelectedIndex != -1)
            {
                if (processResults != null)
                {
                    hWindow_main.ClearROI();
                    hWindow_main.DispObj(processResults[cbx_itemVarition.SelectedIndex][cbx_processResults.SelectedIndex].Region);
                    hWindow_Mean.ClearROI();
                    hWindow_Mean.DispObj(processResults[cbx_itemVarition.SelectedIndex][cbx_processResults.SelectedIndex].Region);
                }
            }
        }

        private void btn_modiEdgeRegion_Click(object sender, EventArgs e)
        {
            FormRegionManager formCartRegionManager = new FormRegionManager(globalVaritionModelMeth.VaritionParam.DrawEdgeArea, globalInspectItem);
            formCartRegionManager.ShowDialog();
            if (formCartRegionManager.DialogResult == DialogResult.Cancel)
            {
                if (DialogResult.Yes == MessageBox.Show("是否保存编辑区域？？", "提示", MessageBoxButtons.YesNo))
                {

                    HObject emptyobj;
                    HOperatorSet.GenEmptyObj(out emptyobj);
                    HTuple hv_IsEqual = new HTuple();
                    HObject managerRegion = formCartRegionManager.GetManagerRegion();
                    HOperatorSet.Union1(managerRegion, out managerRegion);
                    HOperatorSet.TestEqualObj(managerRegion, emptyobj, out hv_IsEqual);
                    if (hv_IsEqual != 1)
                    {
                        globalVaritionModelMeth.VaritionParam.DrawEdgeArea = managerRegion;
                        HOperatorSet.WriteRegion(globalVaritionModelMeth.VaritionParam.DrawEdgeArea, globalVaritionModelMeth.VaritionParamDir + "\\EdgeRegion.hobj");
                    }
                    MessageBox.Show("编辑区域已保存");
                    emptyobj.Dispose();
                    hv_IsEqual.Dispose();
                }

            }
        }
    }
}
