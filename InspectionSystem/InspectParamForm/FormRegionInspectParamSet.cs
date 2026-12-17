using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using HalconDotNet;

namespace InspectionSystem
{
    public partial class FormRegionInspectParamSet : UserControl
    {
        public FormRegionInspectParamSet(VisionInspectPlat inspectPlat,VisionInspectItem inspectItem,VisionInspectDieType dieType,VisionInspectDie die, CartoonRegion cartoonRegion)
        {
            InitializeComponent();
            globalCartoonRegion = cartoonRegion;
            globalInspectItem = inspectItem;
            globalInspectPlat = inspectPlat;
            globalInspectDieType = dieType;
            globalInspectDie = die;

            ckb_use.BackColor = globalCartoonRegion.regionParam.RegionColor;
            //开启区域检测
            if ((globalCartoonRegion.regionParam.IsUseToInspect))
            {
                ckb_use.Checked = true;
            }
            else
            {
                ckb_use.Checked = false;
            }
          
            //杂讯滤除
            if ((globalCartoonRegion.regionParam.FuctionMode & 0x01) != 0)
            {
                ckb_useFilter.Checked = true;
            }
            else
            {
                ckb_useFilter.Checked = false;
            }
            nud_FilterSize.Value = globalCartoonRegion.regionParam.MedianSize;
            //缩放
            if ((globalCartoonRegion.regionParam.FuctionMode & 0x02) != 0)
            {
                ckb_useZoom.Checked = true;
            }
            else
            {
                ckb_useZoom.Checked = false;
            }
            nud_zoomValue.Value = globalCartoonRegion.regionParam.ZoomSize;

     


            //UI.FormSetClipRegion formSetClipRegion = new UI.FormSetClipRegion(globalInspectPlat, globalInspectItem, globalInspectDieType, globalInspectDie, globalCartoonRegion);
            //pnl_clipRegion.Controls.Add(formSetClipRegion);



            string[] type = Enum.GetNames(typeof(InspectMethType));
            cbx_newMethType.Items.Clear();
            string name = "";
            foreach (var item in type)
            {
                name = EnumExtensions.GetDescription((InspectMethType)Enum.Parse(typeof(InspectMethType), item));
                switch ((InspectPlatConfig.SystemLevel)inspectPlat.platConfig.mSystemLevel)
                {
                    case InspectPlatConfig.SystemLevel.基础方式:
                        if (name.Contains("基础方法"))
                        {
                            cbx_newMethType.Items.Add(item);
                        }
                        break;
                    case InspectPlatConfig.SystemLevel.进阶方式:
                        if (name.Contains("基础方法") || name.Contains("特殊方法"))
                        {
                            cbx_newMethType.Items.Add(item);
                        }
                        break;
                    case InspectPlatConfig.SystemLevel.全开放式:
                        {
                            cbx_newMethType.Items.Add(item);
                        }
                        break;
                    default:
                        break;
                }


            }

        }

        /// <summary>
        /// 检测区域对象
        /// </summary>
        CartoonRegion globalCartoonRegion;
        VisionInspectItem globalInspectItem;
        VisionInspectPlat globalInspectPlat;
        VisionInspectDieType globalInspectDieType;
        VisionInspectDie globalInspectDie;
        /// <summary>
        /// 右键打开的选项页
        /// </summary>
        TabPage tbp_openContext;
        /// <summary>
        /// 保存检测方法事件
        /// </summary>
        Action A_SaveInspectMethParam;

        /// <summary>
        /// 控件重绘事件
        /// </summary>
        public Action A_UIRepaint;

        private void Init()
        {
            //方法页
            TabPage tbp_Meth;
            foreach (InspectMeths.ICOTInspectMeth item in globalCartoonRegion.InspectMeths)
            {
                tbp_Meth = new TabPage();
                if (item is InspectMeths.Meth_BreakLine)
                {
                    InspectMeths.Meth_BreakLine meth_BreakLine = item as InspectMeths.Meth_BreakLine;
                    UI.FormBreakLineMethParam formBreakLineParam = new UI.FormBreakLineMethParam(meth_BreakLine.inspectParam,meth_BreakLine.thresholdParams);
                    A_SaveInspectMethParam += formBreakLineParam.SaveParam;
                    tbp_Meth.Text = meth_BreakLine.GetBaseParam().MethName.ToString();
                    tbp_Meth.Controls.Add(formBreakLineParam);
                    tbc_InspectMeth.TabPages.Add(tbp_Meth);
                }
                else if (item is InspectMeths.Meth_DefectBreak)
                {
                    InspectMeths.Meth_DefectBreak meth = item as InspectMeths.Meth_DefectBreak;
                    UI.FormDefectBreakMethParam form = new UI.FormDefectBreakMethParam(meth.inspectParam, meth.thresholdParams);
                    A_SaveInspectMethParam += form.SaveParam;
                    tbp_Meth.Text = meth.GetBaseParam().MethName.ToString();
                    tbp_Meth.Controls.Add(form);
                    tbc_InspectMeth.TabPages.Add(tbp_Meth);
                }
                else if (item is InspectMeths.Meth_CrystalMore)
                {
                    InspectMeths.Meth_CrystalMore meth_CrystalMore = item as InspectMeths.Meth_CrystalMore;
                    UI.FormCryMoreMethParam formCryMoreParam = new UI.FormCryMoreMethParam(meth_CrystalMore.inspectParam, meth_CrystalMore.thresholdParams, globalInspectItem, globalInspectPlat);
                    A_SaveInspectMethParam += formCryMoreParam.SaveParam;
                    tbp_Meth.Text = meth_CrystalMore.GetBaseParam().MethName.ToString();
                    tbp_Meth.Controls.Add(formCryMoreParam);
                    tbc_InspectMeth.TabPages.Add(tbp_Meth);
                }
                else if (item is InspectMeths.Meth_RegionCilp)
                {
                    InspectMeths.Meth_RegionCilp meth_RegionCilp = item as InspectMeths.Meth_RegionCilp;
                    UI.FormRegionClipMethParam formRegionClipParam = new UI.FormRegionClipMethParam(globalInspectPlat, globalInspectItem, meth_RegionCilp.inspectParam, meth_RegionCilp.thresholdParams,globalInspectDie);
                    A_SaveInspectMethParam += formRegionClipParam.SaveParam;
                    tbp_Meth.Text = meth_RegionCilp.GetBaseParam().MethName.ToString();
                    tbp_Meth.Controls.Add(formRegionClipParam);
                    tbc_InspectMeth.TabPages.Add(tbp_Meth);
                }
                else if (item is InspectMeths.Meth_Threshold)
                {
                    InspectMeths.Meth_Threshold meth_Threshold = item as InspectMeths.Meth_Threshold;
                    UI.FormThresholdMethParam formThresholdParam = new UI.FormThresholdMethParam(globalInspectItem, meth_Threshold.inspectParam,meth_Threshold.thresholdParams);
                    formThresholdParam.Dock = DockStyle.Fill;
                    A_SaveInspectMethParam += formThresholdParam.SaveParam;
                    tbp_Meth.Text = meth_Threshold.GetBaseParam().MethName.ToString();
                    tbp_Meth.Controls.Add(formThresholdParam);
                    tbc_InspectMeth.TabPages.Add(tbp_Meth);
                }
                else if (item is InspectMeths.Meth_RegionComplete)
                {
                    InspectMeths.Meth_RegionComplete meth_RegionComplete = item as InspectMeths.Meth_RegionComplete;
                    UI.FormRegionCompleteParam formRegionCompleteParam = new UI.FormRegionCompleteParam(meth_RegionComplete.inspectParam,meth_RegionComplete.thresholdParams);
                    A_SaveInspectMethParam += formRegionCompleteParam.SaveParam;
                    tbp_Meth.Text = meth_RegionComplete.GetBaseParam().MethName.ToString();
                    tbp_Meth.Controls.Add(formRegionCompleteParam);
                    tbc_InspectMeth.TabPages.Add(tbp_Meth);
                }
                else if (item is InspectMeths.Meth_CrystalLackOfThres)
                {
                    InspectMeths.Meth_CrystalLackOfThres meth_CrystalLackOfThres = item as InspectMeths.Meth_CrystalLackOfThres;
                    UI.FormCryLackOfThresMethParam formCryLackOfThresParam = new UI.FormCryLackOfThresMethParam(globalInspectItem,meth_CrystalLackOfThres.inspectParam, meth_CrystalLackOfThres.thresholdParams);
                    A_SaveInspectMethParam += formCryLackOfThresParam.SaveParam;
                    tbp_Meth.Text = meth_CrystalLackOfThres.GetBaseParam().MethName.ToString();
                    tbp_Meth.Controls.Add(formCryLackOfThresParam);
                    tbc_InspectMeth.TabPages.Add(tbp_Meth);
                }
                else if (item is InspectMeths.Meth_ColorDiff)
                {
                    InspectMeths.Meth_ColorDiff meth_ColorDiff = item as InspectMeths.Meth_ColorDiff;
                    UI.FormColorDiffMethParam formColorDiffMethParam = new UI.FormColorDiffMethParam(meth_ColorDiff.inspectParam);
                    formColorDiffMethParam.Dock = DockStyle.Fill;
                    A_SaveInspectMethParam += formColorDiffMethParam.SaveParam;
                    tbp_Meth.Text = meth_ColorDiff.GetBaseParam().MethName.ToString();
                    tbp_Meth.Controls.Add(formColorDiffMethParam);
                    tbc_InspectMeth.TabPages.Add(tbp_Meth);
                }
                //else if (item is InspectMeths.Meth_LineThreshold)
                //{
                //    InspectMeths.Meth_LineThreshold meth_LineThreshold = item as InspectMeths.Meth_LineThreshold;
                //    UI.FormLineThresholdMethParam formLineThresholdMethParam = new UI.FormLineThresholdMethParam(meth_LineThreshold.inspectParam, meth_LineThreshold.thresholdParams);
                //    formLineThresholdMethParam.Dock = DockStyle.Fill;
                //    A_SaveInspectMethParam += formLineThresholdMethParam.SaveParam;
                //    tbp_Meth.Text = meth_LineThreshold.GetBaseParam().MethName.ToString();
                //    tbp_Meth.Controls.Add(formLineThresholdMethParam);
                //    tbc_InspectMeth.TabPages.Add(tbp_Meth);
                //}
                else if (item is InspectMeths.Meth_EdgeSize)
                {
                    InspectMeths.Meth_EdgeSize  meth_EdgeSize = item as InspectMeths.Meth_EdgeSize;
                    UI.FormEdgeSizeMethParam formEdgeSizeMethParam = new UI.FormEdgeSizeMethParam(meth_EdgeSize,globalInspectPlat, globalInspectItem,globalInspectDie);
                    formEdgeSizeMethParam.Dock = DockStyle.Fill;
                    A_SaveInspectMethParam += formEdgeSizeMethParam.SaveParam;
                    tbp_Meth.Text = meth_EdgeSize.GetBaseParam().MethName.ToString();
                    tbp_Meth.Controls.Add(formEdgeSizeMethParam);
                    tbc_InspectMeth.TabPages.Add(tbp_Meth);
                }
                //else if (item is InspectMeths.Meth_CircleRing)
                //{
                //    InspectMeths.Meth_CircleRing meth_CircleRing = item as InspectMeths.Meth_CircleRing;
                //    UI.FormCirlcleRingMethParam formCirlcleRingMethParam = new UI.FormCirlcleRingMethParam(meth_CircleRing.inspectParam, meth_CircleRing.thresholdParams);
                //    formCirlcleRingMethParam.Dock = DockStyle.Fill;
                //    A_SaveInspectMethParam += formCirlcleRingMethParam.SaveParam;
                //    tbp_Meth.Text = meth_CircleRing.GetBaseParam().MethName.ToString();
                //    tbp_Meth.Controls.Add(formCirlcleRingMethParam);
                //    tbc_InspectMeth.TabPages.Add(tbp_Meth);
                //}
                else if (item is InspectMeths.Meth_CryCrack)
                {
                    InspectMeths.Meth_CryCrack meth_CryCrack = item as InspectMeths.Meth_CryCrack;
                    UI.FromCryCrackMethParam fromCryCrackMethParam = new UI.FromCryCrackMethParam(meth_CryCrack,globalInspectPlat, globalInspectItem, globalInspectDie, globalCartoonRegion);
                    fromCryCrackMethParam.Dock = DockStyle.Fill;
                    A_SaveInspectMethParam += fromCryCrackMethParam.SaveParam;
                    tbp_Meth.Text = meth_CryCrack.GetBaseParam().MethName.ToString();
                    tbp_Meth.Controls.Add(fromCryCrackMethParam);
                    tbc_InspectMeth.TabPages.Add(tbp_Meth);
                }
                else if (item is InspectMeths.Meth_Measure)
                {
                    InspectMeths.Meth_Measure meth_Measure = item as InspectMeths.Meth_Measure;
                    MatchMeths.MatchItem matchItem = globalInspectPlat.globalMatchMeths.FirstOrDefault(s => s.Name == globalInspectItem.inspectItemParam.FollowMatchName);
                    UI.FormMeasureMethParam formMeasureMethParam = new UI.FormMeasureMethParam(globalInspectItem, meth_Measure.inspectParam, matchItem);
                    formMeasureMethParam.Dock = DockStyle.Fill;
                    A_SaveInspectMethParam += formMeasureMethParam.SaveParam;
                    tbp_Meth.Text = meth_Measure.GetBaseParam().MethName.ToString();
                    tbp_Meth.Controls.Add(formMeasureMethParam);
                    tbc_InspectMeth.TabPages.Add(tbp_Meth);
                }
                else if (item is InspectMeths.Meth_FitLC)
                {
                    InspectMeths.Meth_FitLC meth_FitLC = item as InspectMeths.Meth_FitLC;
                    MatchMeths.MatchItem matchItem = globalInspectPlat.globalMatchMeths.FirstOrDefault(s => s.Name == globalInspectItem.inspectItemParam.FollowMatchName);
                    UI.FormFitLCMethParam formFitLCMethParam = new UI.FormFitLCMethParam(globalInspectItem, meth_FitLC.inspectParam, matchItem);
                    formFitLCMethParam.Dock = DockStyle.Fill;
                    A_SaveInspectMethParam += formFitLCMethParam.SaveParam;
                    tbp_Meth.Text = meth_FitLC.GetBaseParam().MethName.ToString();
                    tbp_Meth.Controls.Add(formFitLCMethParam);
                    tbc_InspectMeth.TabPages.Add(tbp_Meth);
                }
                else if (item is InspectMeths.Meth_ChipOffset)
                {
                    InspectMeths.Meth_ChipOffset meth = item as InspectMeths.Meth_ChipOffset;
                    UI.FormChipOffsetMethParam form = new UI.FormChipOffsetMethParam(meth.inspectParam);
                    form.Dock = DockStyle.Fill;
                    A_SaveInspectMethParam += form.SaveParam;
                    tbp_Meth.Text = meth.GetBaseParam().MethName.ToString();
                    tbp_Meth.Controls.Add(form);
                    tbc_InspectMeth.TabPages.Add(tbp_Meth);
                }
                else if (item is InspectMeths.Meth_DeepDefectCheck)
                {
                    InspectMeths.Meth_DeepDefectCheck meth = item as InspectMeths.Meth_DeepDefectCheck;
                    UI.FormDeepDefectCheckMethParam form = new UI.FormDeepDefectCheckMethParam(globalInspectItem, meth.inspectParam,meth,meth.thresholdParams);
                    form.Dock = DockStyle.Fill;
                    A_SaveInspectMethParam += form.SaveParam;
                    tbp_Meth.Text = meth.GetBaseParam().MethName.ToString();
                    tbp_Meth.Controls.Add(form);
                    tbc_InspectMeth.TabPages.Add(tbp_Meth);
                }
                else if (item is InspectMeths.Meth_MarginCheck)
                {
                    InspectMeths.Meth_MarginCheck meth = item as InspectMeths.Meth_MarginCheck;
                    UI.FormMarginCheckMethParam form = new UI.FormMarginCheckMethParam(meth.inspectParam,meth.thresholdParams, globalInspectItem);
                    form.Dock = DockStyle.Fill;
                    A_SaveInspectMethParam += form.SaveParam;
                    tbp_Meth.Text = meth.GetBaseParam().MethName.ToString();
                    tbp_Meth.Controls.Add(form);
                    tbc_InspectMeth.TabPages.Add(tbp_Meth);
                }
                //else if (item is InspectMeths.Meth_Grainoutbursh)
                //{
                //    InspectMeths.Meth_Grainoutbursh meth = item as InspectMeths.Meth_Grainoutbursh;
                //    UI.FormGrainoutburstMethParam formGrainoutburstMethParam = new UI.FormGrainoutburstMethParam(meth.inspectParam, meth.thresholdParams);
                //    A_SaveInspectMethParam += formGrainoutburstMethParam.SaveParam;
                //    tbp_Meth.Text = meth.GetBaseParam().MethName.ToString(); ;
                //    formGrainoutburstMethParam.Dock = DockStyle.Fill;
                //    tbp_Meth.Controls.Add(formGrainoutburstMethParam);
                //    tbc_InspectMeth.TabPages.Add(tbp_Meth);
                //}
                //else if (item is InspectMeths.Meth_Roughness)
                //{
                //    InspectMeths.Meth_Roughness meth = item as InspectMeths.Meth_Roughness;
                //    UI.FormRoughnessMethParam form  = new UI.FormRoughnessMethParam(meth.inspectParam);
                //    A_SaveInspectMethParam += form.SaveParam;
                //    tbp_Meth.Text = meth.GetBaseParam().MethName.ToString(); ;
                //    form.Dock = DockStyle.Fill;
                //    tbp_Meth.Controls.Add(form);
                //    tbc_InspectMeth.TabPages.Add(tbp_Meth);
                //}
				 //else if(item is InspectMeths.Meth_AfterTheSplitCutPath)
     //           {
     //               InspectMeths.Meth_AfterTheSplitCutPath meth = item as InspectMeths.Meth_AfterTheSplitCutPath;
     //               UI.FormAfterTheSplitCutPathParam formAfterTheSplitCutPathParam = new UI.FormAfterTheSplitCutPathParam(meth.inspectParam, meth.thresholdParams);
     //               A_SaveInspectMethParam += formAfterTheSplitCutPathParam.SaveParam;
     //               tbp_Meth.Text = meth.GetBaseParam().MethName.ToString(); ;
     //               formAfterTheSplitCutPathParam.Dock = DockStyle.Fill;
     //               tbp_Meth.Controls.Add(formAfterTheSplitCutPathParam);
     //               tbc_InspectMeth.TabPages.Add(tbp_Meth);
     //           }
                else if (item is InspectMeths.Meth_AreaClosure)
                {
                    InspectMeths.Meth_AreaClosure meth = item as InspectMeths.Meth_AreaClosure;
                    UI.FormAreaClosureMethParam formAreaClosureMethParam = new UI.FormAreaClosureMethParam(meth.inspectParam, meth.thresholdParams);
                    A_SaveInspectMethParam += formAreaClosureMethParam.SaveParam;
                    tbp_Meth.Text = meth.GetBaseParam().MethName.ToString(); ;
                    formAreaClosureMethParam.Dock = DockStyle.Fill;
                    tbp_Meth.Controls.Add(formAreaClosureMethParam);
                    tbc_InspectMeth.TabPages.Add(tbp_Meth);
                }
            }
        }

        public void SaveRegionParam()
        {

            globalCartoonRegion.regionParam.IsUseToInspect = ckb_use.Checked;
     

            if (pnl_clipRegion.Controls.Count>0)
            {
                UI.FormSetClipRegion formSetClipRegion = (UI.FormSetClipRegion)pnl_clipRegion.Controls[0];

                globalCartoonRegion.regionParam.IsUseClipRegion = formSetClipRegion.GetUse();
                if (formSetClipRegion.GetClipInspectItem().Split('$').Length > 2)
                {
                    globalCartoonRegion.regionParam.ClipInspectItemName = formSetClipRegion.GetClipInspectItem().Split('$')[0];
                    globalCartoonRegion.regionParam.ClipInspectDieTypeName = formSetClipRegion.GetClipInspectItem().Split('$')[1];
                    globalCartoonRegion.regionParam.ClipInspectDieName = formSetClipRegion.GetClipInspectItem().Split('$')[2];
                    globalCartoonRegion.regionParam.ClipInspectRegionName = formSetClipRegion.GetClipInspectItem().Split('$')[3];
                    globalCartoonRegion.regionParam.ClipInspectMethName = formSetClipRegion.GetClipInspectItem().Split('$')[4];
                }
                else
                {
                    globalCartoonRegion.regionParam.ClipInspectItemName = "";
                    globalCartoonRegion.regionParam.ClipInspectDieTypeName = "";
                    globalCartoonRegion.regionParam.ClipInspectDieName = "";
                    globalCartoonRegion.regionParam.ClipInspectRegionName = "";
                    globalCartoonRegion.regionParam.ClipInspectMethName = "";
                }
            }

            globalCartoonRegion.regionParam.FuctionMode = ckb_useFilter.Checked ? globalCartoonRegion.regionParam.FuctionMode | (0x01) : globalCartoonRegion.regionParam.FuctionMode & (0xFE);
            globalCartoonRegion.regionParam.MedianSize = Convert.ToInt16(nud_FilterSize.Value);

            globalCartoonRegion.regionParam.FuctionMode = ckb_useZoom.Checked ? globalCartoonRegion.regionParam.FuctionMode | (0x02) : globalCartoonRegion.regionParam.FuctionMode & (0xFD);
            globalCartoonRegion.regionParam.ZoomSize = Convert.ToInt16(nud_zoomValue.Text);
            if (ckb_useZoom.Checked)
            {
                if (globalCartoonRegion.regionParam.ZoomSize > 0)
                {
                    HOperatorSet.DilationRectangle1(globalCartoonRegion.CartRegion, out globalCartoonRegion.ModifyCartRegion, globalCartoonRegion.regionParam.ZoomSize * 2 + 1, globalCartoonRegion.regionParam.ZoomSize * 2 + 1);
                }
                else if (globalCartoonRegion.regionParam.ZoomSize < 0)
                {
                    int a = Math.Abs(globalCartoonRegion.regionParam.ZoomSize);
                    HOperatorSet.ErosionRectangle1(globalCartoonRegion.CartRegion, out globalCartoonRegion.ModifyCartRegion, a * 2 + 1, a * 2 + 1);
                }
                else
                {
                    globalCartoonRegion.ModifyCartRegion = globalCartoonRegion.CartRegion.Clone();
                }
            }
            else
            {
                globalCartoonRegion.ModifyCartRegion = globalCartoonRegion.CartRegion.Clone();
            }

            if (A_SaveInspectMethParam!=null)
            {
                A_SaveInspectMethParam();
            }
        }

        private void btn_addNewMeth_Click(object sender, EventArgs e)
        {
            if (txt_newMethName.Text.Trim() == "")
            {
                MessageBox.Show("请输入方法名称");
                return;
            }
         

            switch ((InspectMethType)Enum.Parse(typeof(InspectMethType), cbx_newMethType.SelectedItem.ToString()))
            {
                case InspectMethType.瑕疵断开检测:
                    AddNewMethUI(tbc_InspectMeth, txt_newMethName.Text, InspectMethType.瑕疵断开检测);
                    break;
                case InspectMethType.断线检测:
                    AddNewMethUI(tbc_InspectMeth, txt_newMethName.Text, InspectMethType.断线检测);
                    break;
                case InspectMethType.阈值瑕疵检测:
                    AddNewMethUI(tbc_InspectMeth, txt_newMethName.Text, InspectMethType.阈值瑕疵检测);
                    break;
                case InspectMethType.多晶检测:
                    AddNewMethUI(tbc_InspectMeth, txt_newMethName.Text, InspectMethType.多晶检测);
                    break;
                case InspectMethType.检测区域分割:
                    AddNewMethUI(tbc_InspectMeth, txt_newMethName.Text, InspectMethType.检测区域分割);
                    break;
                case InspectMethType.完整性检测:
                    AddNewMethUI(tbc_InspectMeth, txt_newMethName.Text, InspectMethType.完整性检测);
                    break;
                case InspectMethType.阈值磊缺检测:
                    AddNewMethUI(tbc_InspectMeth, txt_newMethName.Text, InspectMethType.阈值磊缺检测);
                    break;
                case InspectMethType.色差检测:
                    AddNewMethUI(tbc_InspectMeth, txt_newMethName.Text, InspectMethType.色差检测);
                    break;
                case InspectMethType.晶粒偏移检测:
                    AddNewMethUI(tbc_InspectMeth, txt_newMethName.Text, InspectMethType.晶粒偏移检测);
                    break;
                case InspectMethType.大小边检测:
                    AddNewMethUI(tbc_InspectMeth, txt_newMethName.Text, InspectMethType.大小边检测);
                    break;
                //case InspectMethType.环检测:
                //    AddNewMethUI(tbc_InspectMeth, txt_newMethName.Text, InspectMethType.环检测);
                //    break;
                case InspectMethType.崩边检测:
                    AddNewMethUI(tbc_InspectMeth, txt_newMethName.Text, InspectMethType.崩边检测);
                    break;
                case InspectMethType.测量检测:
                    AddNewMethUI(tbc_InspectMeth, txt_newMethName.Text, InspectMethType.测量检测);
                    break;
                case InspectMethType.拟合线圆环检测:
                    AddNewMethUI(tbc_InspectMeth, txt_newMethName.Text, InspectMethType.拟合线圆环检测);
                    break;
                case InspectMethType.深度AI瑕疵检测:
                    AddNewMethUI(tbc_InspectMeth, txt_newMethName.Text, InspectMethType.深度AI瑕疵检测);
                    break;
                case InspectMethType.边缘检测:
                    AddNewMethUI(tbc_InspectMeth, txt_newMethName.Text, InspectMethType.边缘检测);
                    break;
                //case InspectMethType.晶粒完整性检测:
                //    AddNewMethUI(tbc_InspectMeth, txt_newMethName.Text, InspectMethType.晶粒完整性检测);
                //    break;
                //case InspectMethType.表面粗糙检测:
                //    AddNewMethUI(tbc_InspectMeth, txt_newMethName.Text, InspectMethType.表面粗糙检测);
                //    break;
			    //case InspectMethType.划裂后切割道检测:
       //             AddNewMethUI(tbc_InspectMeth, txt_newMethName.Text, InspectMethType.划裂后切割道检测);
       //             break;
                case InspectMethType.区域闭合检测:
                    AddNewMethUI(tbc_InspectMeth, txt_newMethName.Text, InspectMethType.区域闭合检测);
                    break;
                default:
                    MessageBox.Show("不存在该类型方法");
                    break;
            }
         
         
        }

        /// <summary>
        /// 在原有区域添加新方法
        /// </summary>
        /// <param name="mainTbcFuction"></param>
        /// <param name="regionName"></param>
        /// <param name="methName"></param>
        /// <param name="inspectMethType"></param>
        /// <param name="uc_paramForm"></param>
        private void AddNewMethUI(TabControl tbc_meth, string methName, InspectMethType inspectMethType)
        {

            foreach (var item in globalCartoonRegion.InspectMeths)
            {
                if (item.GetBaseParam().MethName == methName)
                {
                    MessageBox.Show("已有同名方法，请修改名称后重新添加");
                    return;
                }
            }

            globalCartoonRegion.AddNewInspectMeth(inspectMethType, methName);
            globalCartoonRegion.regionParam.inspectMethsName.Add(methName);
            globalCartoonRegion.regionParam.inspectMethsType.Add(inspectMethType);
       
            InspectMeths.ICOTInspectMeth inspectMeth = globalCartoonRegion.GetInspectMethByName(methName);
       
            if (!globalInspectPlat.inspectPlatParam.methPriorityManager.Contain(globalInspectItem.InspectItemName + "&" + globalInspectDieType.DieTypeName+"&"+globalInspectDie.DieName + "&" + globalCartoonRegion.RegionName + "&" + methName))
            {
                globalInspectPlat.inspectPlatParam.methPriorityManager.AddPriorityMeth(globalInspectItem.InspectItemName + "&" + globalInspectDieType.DieTypeName + "&" + globalInspectDie.DieName + "&" + globalCartoonRegion.RegionName + "&" + methName, inspectMeth.GetBaseParam().MethNGBin.ToString());
            }


            TabPage tbp_meth = new TabPage();
            switch ((InspectMethType)Enum.Parse(typeof(InspectMethType), cbx_newMethType.SelectedItem.ToString()))
            {
                case InspectMethType.断线检测:
                    InspectMeths.Meth_BreakLine meth_BreakLine = inspectMeth as InspectMeths.Meth_BreakLine;
                    UI.FormBreakLineMethParam formBreakLineParam = new UI.FormBreakLineMethParam(meth_BreakLine.inspectParam,meth_BreakLine.thresholdParams);
                    A_SaveInspectMethParam += formBreakLineParam.SaveParam;
                    tbp_meth.Text = methName;
                    formBreakLineParam.Dock = DockStyle.Fill;
                    tbp_meth.Controls.Add(formBreakLineParam);
                    tbc_meth.TabPages.Add(tbp_meth);
                    break;
                case InspectMethType.瑕疵断开检测:
                    InspectMeths.Meth_DefectBreak meth_DefectBreak = inspectMeth as InspectMeths.Meth_DefectBreak;
                    UI.FormDefectBreakMethParam formDefectBreakParam = new UI.FormDefectBreakMethParam(meth_DefectBreak.inspectParam, meth_DefectBreak.thresholdParams);
                    A_SaveInspectMethParam += formDefectBreakParam.SaveParam;
                    tbp_meth.Text = methName;
                    formDefectBreakParam.Dock = DockStyle.Fill;
                    tbp_meth.Controls.Add(formDefectBreakParam);
                    tbc_meth.TabPages.Add(tbp_meth);
                    break;
                case InspectMethType.阈值瑕疵检测:
                    InspectMeths.Meth_Threshold meth_Threshold = inspectMeth as InspectMeths.Meth_Threshold;
                    UI.FormThresholdMethParam formThresholdParam = new UI.FormThresholdMethParam(globalInspectItem,meth_Threshold.inspectParam, meth_Threshold.thresholdParams);
                    A_SaveInspectMethParam += formThresholdParam.SaveParam;
                    tbp_meth.Text = methName;
                    formThresholdParam.Dock = DockStyle.Fill;
                    tbp_meth.Controls.Add(formThresholdParam);
                    tbc_meth.TabPages.Add(tbp_meth);
                    break;
                case InspectMethType.多晶检测:
                    InspectMeths.Meth_CrystalMore meth_CrystalMore = inspectMeth as InspectMeths.Meth_CrystalMore;
                    UI.FormCryMoreMethParam formCryMoreParam = new UI.FormCryMoreMethParam(meth_CrystalMore.inspectParam, meth_CrystalMore.thresholdParams, globalInspectItem, globalInspectPlat);
                    A_SaveInspectMethParam += formCryMoreParam.SaveParam;
                    tbp_meth.Text = methName;
                    formCryMoreParam.Dock = DockStyle.Fill;
                    tbp_meth.Controls.Add(formCryMoreParam);
                    tbc_meth.TabPages.Add(tbp_meth);
                    break;
                case InspectMethType.检测区域分割:
                    InspectMeths.Meth_RegionCilp meth_RegionCilp = inspectMeth as InspectMeths.Meth_RegionCilp;
                    UI.FormRegionClipMethParam formRegionClipParam = new UI.FormRegionClipMethParam(globalInspectPlat, globalInspectItem, meth_RegionCilp.inspectParam,meth_RegionCilp.thresholdParams,globalInspectDie);
                    A_SaveInspectMethParam += formRegionClipParam.SaveParam;
                    tbp_meth.Text = methName;
                    formRegionClipParam.Dock = DockStyle.Fill;
                    tbp_meth.Controls.Add(formRegionClipParam);
                    tbc_meth.TabPages.Add(tbp_meth);
                    break;
                case InspectMethType.完整性检测:
                    InspectMeths.Meth_RegionComplete meth_RegionComplete = inspectMeth as InspectMeths.Meth_RegionComplete;
                    UI.FormRegionCompleteParam formRegionCompleteParam = new UI.FormRegionCompleteParam(meth_RegionComplete.inspectParam, meth_RegionComplete.thresholdParams);
                    A_SaveInspectMethParam += formRegionCompleteParam.SaveParam;
                    tbp_meth.Text = methName;
                    formRegionCompleteParam.Dock = DockStyle.Fill;
                    tbp_meth.Controls.Add(formRegionCompleteParam);
                    tbc_meth.TabPages.Add(tbp_meth);
                    break;
                case InspectMethType.阈值磊缺检测:
                    InspectMeths.Meth_CrystalLackOfThres meth_CrystalLackOfThres = inspectMeth as InspectMeths.Meth_CrystalLackOfThres;
                    UI.FormCryLackOfThresMethParam formCryLackOfThresParam = new UI.FormCryLackOfThresMethParam(globalInspectItem,meth_CrystalLackOfThres.inspectParam, meth_CrystalLackOfThres.thresholdParams);
                    A_SaveInspectMethParam += formCryLackOfThresParam.SaveParam;
                    tbp_meth.Text = methName;
                    formCryLackOfThresParam.Dock = DockStyle.Fill;
                    tbp_meth.Controls.Add(formCryLackOfThresParam);
                    tbc_meth.TabPages.Add(tbp_meth);
                    break;
                case InspectMethType.色差检测:
                    InspectMeths.Meth_ColorDiff meth_ColorDiff = inspectMeth as InspectMeths.Meth_ColorDiff;
                    UI.FormColorDiffMethParam formColorDiffMethParam = new UI.FormColorDiffMethParam(meth_ColorDiff.inspectParam);
                    A_SaveInspectMethParam += formColorDiffMethParam.SaveParam;
                    tbp_meth.Text = methName;
                    formColorDiffMethParam.Dock = DockStyle.Fill;
                    tbp_meth.Controls.Add(formColorDiffMethParam);
                    tbc_meth.TabPages.Add(tbp_meth);
                    break;
                //case InspectMethType.线状区域检测:
                //    InspectMeths.Meth_LineThreshold meth_LineThreshold = inspectMeth as InspectMeths.Meth_LineThreshold;
                //    UI.FormLineThresholdMethParam formLineThresholdMethParam = new UI.FormLineThresholdMethParam(meth_LineThreshold.inspectParam, meth_LineThreshold.thresholdParams);
                //    A_SaveInspectMethParam += formLineThresholdMethParam.SaveParam;
                //    tbp_meth.Text = methName;
                //    formLineThresholdMethParam.Dock = DockStyle.Fill;
                //    tbp_meth.Controls.Add(formLineThresholdMethParam);
                //    tbc_meth.TabPages.Add(tbp_meth);
                //    break;
                case InspectMethType.大小边检测:
                    InspectMeths.Meth_EdgeSize meth_EdgeSize = inspectMeth as InspectMeths.Meth_EdgeSize;
                    UI.FormEdgeSizeMethParam formEdgeSizeMethParam = new UI.FormEdgeSizeMethParam(meth_EdgeSize, globalInspectPlat, globalInspectItem,globalInspectDie);
                    A_SaveInspectMethParam += formEdgeSizeMethParam.SaveParam;
                    tbp_meth.Text = methName;
                    formEdgeSizeMethParam.Dock = DockStyle.Fill;
                    tbp_meth.Controls.Add(formEdgeSizeMethParam);
                    tbc_meth.TabPages.Add(tbp_meth);
                    break;
                //case InspectMethType.环检测:
                //    InspectMeths.Meth_CircleRing meth_CircleRing = inspectMeth as InspectMeths.Meth_CircleRing;
                //    UI.FormCirlcleRingMethParam formCirlcleRingMethParam = new UI.FormCirlcleRingMethParam(meth_CircleRing.inspectParam, meth_CircleRing.thresholdParams);
                //    A_SaveInspectMethParam += formCirlcleRingMethParam.SaveParam;
                //    tbp_meth.Text = methName;
                //    formCirlcleRingMethParam.Dock = DockStyle.Fill;
                //    tbp_meth.Controls.Add(formCirlcleRingMethParam);
                //    tbc_meth.TabPages.Add(tbp_meth);
                //    break;
                case InspectMethType.崩边检测:
                    InspectMeths.Meth_CryCrack meth_CryCrack = inspectMeth as InspectMeths.Meth_CryCrack;
                    UI.FromCryCrackMethParam fromCryCrackMethParam = new UI.FromCryCrackMethParam(meth_CryCrack,globalInspectPlat, globalInspectItem, globalInspectDie, globalCartoonRegion);
                    A_SaveInspectMethParam += fromCryCrackMethParam.SaveParam;
                    tbp_meth.Text = methName;
                    fromCryCrackMethParam.Dock = DockStyle.Fill;
                    tbp_meth.Controls.Add(fromCryCrackMethParam);
                    tbc_meth.TabPages.Add(tbp_meth);
                    break;
                case InspectMethType.测量检测:
                    InspectMeths.Meth_Measure meth_Measure = inspectMeth as InspectMeths.Meth_Measure;
                    MatchMeths.MatchItem matchItem = globalInspectPlat.globalMatchMeths.FirstOrDefault(s => s.Name == globalInspectItem.inspectItemParam.FollowMatchName);
                    UI.FormMeasureMethParam formMeasureMethParam = new UI.FormMeasureMethParam(globalInspectItem, meth_Measure.inspectParam, matchItem);
                    A_SaveInspectMethParam += formMeasureMethParam.SaveParam;
                    tbp_meth.Text = methName;
                    formMeasureMethParam.Dock = DockStyle.Fill;
                    tbp_meth.Controls.Add(formMeasureMethParam);
                    tbc_meth.TabPages.Add(tbp_meth);
                    break;
                case InspectMethType.拟合线圆环检测:
                    InspectMeths.Meth_FitLC meth_FitLC = inspectMeth as InspectMeths.Meth_FitLC;
                    MatchMeths.MatchItem matchItem1 = globalInspectPlat.globalMatchMeths.FirstOrDefault(s => s.Name == globalInspectItem.inspectItemParam.FollowMatchName);
                    UI.FormFitLCMethParam formFitLCMethParam = new UI.FormFitLCMethParam(globalInspectItem, meth_FitLC.inspectParam, matchItem1);
                    A_SaveInspectMethParam += formFitLCMethParam.SaveParam;
                    tbp_meth.Text = methName;
                    formFitLCMethParam.Dock = DockStyle.Fill;
                    tbp_meth.Controls.Add(formFitLCMethParam);
                    tbc_meth.TabPages.Add(tbp_meth);
                    break;
                case InspectMethType.晶粒偏移检测:
                    InspectMeths.Meth_ChipOffset meth_ChipOffset = inspectMeth as InspectMeths.Meth_ChipOffset;
                    UI.FormChipOffsetMethParam formChipOffsetMethParam = new UI.FormChipOffsetMethParam(meth_ChipOffset.inspectParam);
                    A_SaveInspectMethParam += formChipOffsetMethParam.SaveParam;
                    tbp_meth.Text = methName;
                    formChipOffsetMethParam.Dock = DockStyle.Fill;
                    tbp_meth.Controls.Add(formChipOffsetMethParam);
                    tbc_meth.TabPages.Add(tbp_meth);
                    break;
                case InspectMethType.深度AI瑕疵检测:
                    InspectMeths.Meth_DeepDefectCheck methNew = inspectMeth as InspectMeths.Meth_DeepDefectCheck;
                    UI.FormDeepDefectCheckMethParam formNew = new UI.FormDeepDefectCheckMethParam(globalInspectItem,methNew.inspectParam,methNew, methNew.thresholdParams);
                    A_SaveInspectMethParam += formNew.SaveParam;
                    tbp_meth.Text = methName;
                    formNew.Dock = DockStyle.Fill;
                    tbp_meth.Controls.Add(formNew);
                    tbc_meth.TabPages.Add(tbp_meth);
                    break;
                case InspectMethType.边缘检测:
                    InspectMeths.Meth_MarginCheck methNew1 = inspectMeth as InspectMeths.Meth_MarginCheck;
                    UI.FormMarginCheckMethParam formNew1 = new UI.FormMarginCheckMethParam(methNew1.inspectParam,methNew1.thresholdParams, globalInspectItem);
                    A_SaveInspectMethParam += formNew1.SaveParam;
                    tbp_meth.Text = methName;
                    formNew1.Dock = DockStyle.Fill;
                    tbp_meth.Controls.Add(formNew1);
                    tbc_meth.TabPages.Add(tbp_meth);
                    break;
                //case InspectMethType.晶粒完整性检测:
                //    InspectMeths.Meth_Grainoutbursh meth_Grainoutbursh = inspectMeth as InspectMeths.Meth_Grainoutbursh;
                //    UI.FormGrainoutburstMethParam formGrainoutburshParam = new UI.FormGrainoutburstMethParam(meth_Grainoutbursh.inspectParam, meth_Grainoutbursh.thresholdParams);
                //    A_SaveInspectMethParam += formGrainoutburshParam.SaveParam;
                //    tbp_meth.Text = methName;
                //    formGrainoutburshParam.Dock = DockStyle.Fill;
                //    tbp_meth.Controls.Add(formGrainoutburshParam);
                //    tbc_meth.TabPages.Add(tbp_meth);
                //    break;
                //case InspectMethType.表面粗糙检测:
                //    InspectMeths.Meth_Roughness meth_Roughness = inspectMeth as InspectMeths.Meth_Roughness;
                //    UI.FormRoughnessMethParam formRoughnessMethParam = new UI.FormRoughnessMethParam(meth_Roughness.inspectParam);
                //    A_SaveInspectMethParam += formRoughnessMethParam.SaveParam;
                //    tbp_meth.Text = methName;
                //    formRoughnessMethParam.Dock = DockStyle.Fill;
                //    tbp_meth.Controls.Add(formRoughnessMethParam);
                //    tbc_meth.TabPages.Add(tbp_meth);
                //    break;
				//case InspectMethType.划裂后切割道检测:
    //                InspectMeths.Meth_AfterTheSplitCutPath meth_AfterTheSplitCutPath = inspectMeth as InspectMeths.Meth_AfterTheSplitCutPath;
    //                UI.FormAfterTheSplitCutPathParam formAfterTheSplitCutPathParam = new UI.FormAfterTheSplitCutPathParam(meth_AfterTheSplitCutPath.inspectParam, meth_AfterTheSplitCutPath.thresholdParams);
    //                A_SaveInspectMethParam += formAfterTheSplitCutPathParam.SaveParam;
    //                tbp_meth.Text = methName;
    //                formAfterTheSplitCutPathParam.Dock = DockStyle.Fill;
    //                tbp_meth.Controls.Add(formAfterTheSplitCutPathParam);
    //                tbc_meth.TabPages.Add(tbp_meth);
    //                break;
                case InspectMethType.区域闭合检测:
                    InspectMeths.Meth_AreaClosure meth_AreaClosure = inspectMeth as InspectMeths.Meth_AreaClosure;
                    UI.FormAreaClosureMethParam formAreaClosureMethParam = new UI.FormAreaClosureMethParam(meth_AreaClosure.inspectParam, meth_AreaClosure.thresholdParams);
                    A_SaveInspectMethParam += formAreaClosureMethParam.SaveParam;
                    tbp_meth.Text = methName;
                    formAreaClosureMethParam.Dock = DockStyle.Fill;
                    tbp_meth.Controls.Add(formAreaClosureMethParam);
                    tbc_meth.TabPages.Add(tbp_meth);
                    break;
                default:
                    break;
            }
         
            globalInspectItem.SaveParam();
            globalInspectPlat.SaveParam(true);
        }

        private void btn_delSelectMeth_Click(object sender, EventArgs e)
        {
            TabPage tbp_meth = tbc_InspectMeth.SelectedTab;
            if (tbp_meth != null)
            {
                for (int i = 0; i < globalCartoonRegion.InspectMeths.Count; i++)
                {
                    if (globalCartoonRegion.InspectMeths[i].GetBaseParam().MethName == tbp_meth.Text)
                    {
                        if (DialogResult.OK == MessageBox.Show("是否删除方法:" + globalCartoonRegion.InspectMeths[i].GetBaseParam().MethType + "_" + globalCartoonRegion.InspectMeths[i].GetBaseParam().MethName, "tips", MessageBoxButtons.OKCancel))
                        {
                            if (Directory.Exists(globalCartoonRegion.RegionDir + "\\" + globalCartoonRegion.InspectMeths[i].GetBaseParam().MethType + "_" + globalCartoonRegion.InspectMeths[i].GetBaseParam().MethName))
                            {
                                Directory.Delete(globalCartoonRegion.RegionDir + "\\" + globalCartoonRegion.InspectMeths[i].GetBaseParam().MethType + "_" + globalCartoonRegion.InspectMeths[i].GetBaseParam().MethName,true);
                                globalCartoonRegion.InspectMeths.Remove(globalCartoonRegion.InspectMeths[i]);
                                globalCartoonRegion.regionParam.inspectMethsName.RemoveAt(i);
                                globalCartoonRegion.regionParam.inspectMethsType.RemoveAt(i);
                                //如果方法选项卡中还有其他方法页，就不删除区域选项卡
                                tbc_InspectMeth.TabPages.Remove(tbp_meth);
                                globalInspectPlat.inspectPlatParam.methPriorityManager.DeletePriorityMeth(globalInspectItem.InspectItemName, globalCartoonRegion.RegionName, tbp_meth.Text);
                                globalCartoonRegion.SaveParam();
                                globalInspectPlat.SaveParam(true);
                                break;
                            }
                            else
                            {
                                MessageBox.Show("路径不存在,无法删除文件夹:" + globalCartoonRegion.RegionDir + "\\" + globalCartoonRegion.InspectMeths[i].GetBaseParam().MethType + "_" + globalCartoonRegion.InspectMeths[i].GetBaseParam().MethName);
                            }
                        }
                    }
                }

            }
            else
            {
                MessageBox.Show("未选中要删除的方法");
            }
        }


        private void FormRegionInspectParamSet_Load(object sender, EventArgs e)
        {
            Init();
        }

        private void btn_setSame_Click(object sender, EventArgs e)
        {
            if (globalInspectDieType != null && tbc_InspectMeth.SelectedIndex != -1)
            {
                string methName = globalCartoonRegion.InspectMeths[tbc_InspectMeth.SelectedIndex].GetBaseParam().MethName;

                if (DialogResult.Yes== MessageBox.Show("是否将当前晶粒:" + globalInspectDie.DieName + "_区域:" + globalCartoonRegion.RegionName + "_方法:" + methName + "设置同步至其他晶粒区域中","tips",MessageBoxButtons.YesNo))
                {
                    foreach (VisionInspectDie die in globalInspectDieType.Dies)
                    {
                        CartoonRegion region = die.regions.Find(s => s.RegionName == globalCartoonRegion.RegionName);
                        if (region != null)
                        {
                            InspectMeths.ICOTInspectMeth Imeth = region.InspectMeths.Find(s => s.GetBaseParam().MethName == methName);
                            (Imeth as InspectMeths.Meth_Threshold).SetInspectParam(globalCartoonRegion.InspectMeths[tbc_InspectMeth.SelectedIndex]);
                    
                        }
                    }
                    globalInspectDieType.SaveParam();
                }

            }
        }
    }
}
