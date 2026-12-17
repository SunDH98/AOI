using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace InspectionSystem
{
    public partial class FormRegionJudgeParamSet : UserControl
    {
        public FormRegionJudgeParamSet(CartoonRegion cartoonRegion,InspectPlatConfig config)
        {
            InitializeComponent();
            GlobalCartoon = cartoonRegion;
            //GlobalInspectItem = inspectItem;
            Config = config;
            InitAll();
            
        }
        InspectPlatConfig Config;
        CartoonRegion GlobalCartoon;

        public Action<CartoonRegion, InspectMeths.ICOTInspectMeth> A_InspectMethUpdate;

        //COWInspectItem GlobalInspectItem;

        private void InitAll()
        {
            TabPage tbp_meth;
            foreach (var item in GlobalCartoon.InspectMeths)
            {
                tbp_meth = new TabPage();
                tbp_meth.Text = item.GetBaseParam().MethName;
              
                if (item is InspectMeths.IUnionAnalyzeJudge)
                {
                    FormMethAnalyzeParamSet form = new FormMethAnalyzeParamSet(GlobalCartoon, (InspectMeths.IUnionAnalyzeJudge)item);
                    form.Dock = DockStyle.Fill;
                    form.Show();
                    tbp_meth.Controls.Add(form);
                }
                else
                {
                    SplitContainer spilt_Can = new SplitContainer();
                    spilt_Can.Orientation = Orientation.Horizontal;

                    DataGridView dataGridView = new DataGridView();
                    dataGridView.Dock = DockStyle.Fill;
                    InitDTGV(ref dataGridView);
                    FormAnalyzeMes anaylze = null;
                    if (false)
                    {

                    }
                    //if (item is InspectMeths.Meth_BreakLine)
                    //{
                    //    InspectMeths.Meth_BreakLine meth_BreakLine = item as InspectMeths.Meth_BreakLine;
                    //    SetBreakLineData(ref dataGridView, meth_BreakLine);
                    //    anaylze = new FormAnalyzeMes(meth_BreakLine.judgeParam, Enum.GetValues(typeof(BreakLineAnalyzeType)));
                    //}
                    //if (item is InspectMeths.Meth_DefectBreak)
                    //{
                    //    InspectMeths.Meth_DefectBreak meth = item as InspectMeths.Meth_DefectBreak;
                    //    SetDefectBreakData(ref dataGridView, meth);
                    //    anaylze = new FormAnalyzeMes(meth.judgeParam, Enum.GetValues(typeof(DefectBreakAnalyzeType)));
                    //}
                    //else if (item is InspectMeths.Meth_CrystalMore)
                    //{
                    //    InspectMeths.Meth_CrystalMore meth_CrystalMore = item as InspectMeths.Meth_CrystalMore;
                    //    SetCrystalMoreData(ref dataGridView, meth_CrystalMore);
                    //    anaylze = new FormAnalyzeMes(meth_CrystalMore.judgeParam, Enum.GetValues(typeof(CryMoreAnalyzeType)));
                    //}
                    //else if (item is InspectMeths.Meth_Threshold)
                    //{
                        //InspectMeths.Meth_Threshold meth_Threshold = item as InspectMeths.Meth_Threshold;
                        //SetThresholdData(ref dataGridView, meth_Threshold);
                        //anaylze = new FormAnalyzeMes(meth_Threshold.judgeParam, Enum.GetValues(typeof(ThresholdAnalyzeType)));
                    //}
                    //else if (item is InspectMeths.Meth_RegionComplete)
                    //{
                    //    InspectMeths.Meth_RegionComplete meth_RegionComplete = item as InspectMeths.Meth_RegionComplete;
                    //    SetRegionCompleteData(ref dataGridView, meth_RegionComplete);
                    //    anaylze = new FormAnalyzeMes(meth_RegionComplete.judgeParam, Enum.GetValues(typeof(RegionCompleteAnalyzeType)));
                    //}
                    //else if (item is InspectMeths.Meth_CrystalLackOfThres)
                    //{
                    //    InspectMeths.Meth_CrystalLackOfThres meth_CrystalLackOf = item as InspectMeths.Meth_CrystalLackOfThres;
                    //    SetCrystalLackOfThresData(ref dataGridView, meth_CrystalLackOf);
                    //    anaylze = new FormAnalyzeMes(meth_CrystalLackOf.judgeParam, Enum.GetValues(typeof(CrystalLackOfAnalyzeType)));
                    //}
                    //else if (item is InspectMeths.Meth_ColorDiff)
                    //{
                    //    InspectMeths.Meth_ColorDiff meth_ColorDiff = item as InspectMeths.Meth_ColorDiff;
                    //    SetColorDiffData(ref dataGridView, meth_ColorDiff);
                    //    anaylze = new FormAnalyzeMes(meth_ColorDiff.judgeParam, Enum.GetValues(typeof(ColorDiffAnalyzeType)));
                    //}
                    //else if (item is InspectMeths.Meth_LineThreshold)
                    //{
                    //    InspectMeths.Meth_LineThreshold meth_LineThreshold = item as InspectMeths.Meth_LineThreshold;
                    //    SetLineThresholdData(ref dataGridView, meth_LineThreshold);
                    //    anaylze = new FormAnalyzeMes(meth_LineThreshold.judgeParam, Enum.GetValues(typeof(LineThresholdAnalyzeType)));
                    //}
                    //else if (item is InspectMeths.Meth_EdgeSize)
                    //{
                    //    InspectMeths.Meth_EdgeSize meth_EdgeSize = item as InspectMeths.Meth_EdgeSize;
                    //    SetEdgeSizeData(ref dataGridView, meth_EdgeSize);
                    //    anaylze = new FormAnalyzeMes(meth_EdgeSize.judgeParam, Enum.GetValues(typeof(EdgeSizeAnalyzeType)));
                    //}
                    //else if (item is InspectMeths.Meth_CircleRing)
                    //{
                    //    InspectMeths.Meth_CircleRing meth_CircleRing = item as InspectMeths.Meth_CircleRing;
                    //    SetCircleRingData(ref dataGridView, meth_CircleRing);
                    //    anaylze = new FormAnalyzeMes(meth_CircleRing.judgeParam, Enum.GetValues(typeof(CircleRingAnalyzeType)));
                    //}
                    //else if (item is InspectMeths.Meth_CryCrack)
                    //{
                    //    InspectMeths.Meth_CryCrack Meth_CryCrack = item as InspectMeths.Meth_CryCrack;
                    //    SetCryCrackData(ref dataGridView, Meth_CryCrack);
                    //    anaylze = new FormAnalyzeMes(Meth_CryCrack.judgeParam, Enum.GetValues(typeof(CryCrackAnalyzeType)));
                    //}
                    //else if (item is InspectMeths.Meth_Measure)
                    //{
                    //    InspectMeths.Meth_Measure meth_Measure = item as InspectMeths.Meth_Measure;
                    //    SetMeasureData(ref dataGridView, meth_Measure);
                    //    anaylze = new FormAnalyzeMes(meth_Measure.judgeParam, Enum.GetValues(typeof(MeasureAnalyzeType)));
                    //}
                    //else if (item is InspectMeths.Meth_FitLC)
                    //{
                    //    InspectMeths.Meth_FitLC meth_FitLC = item as InspectMeths.Meth_FitLC;
                    //    SetFitLCMeasureData(ref dataGridView, meth_FitLC);
                    //    anaylze = new FormAnalyzeMes(meth_FitLC.judgeParam, Enum.GetValues(typeof(FitLCMeasureAnalyzeType)));
                    //}
                    else if (item is InspectMeths.Meth_ChipOffset)
                    {
                        InspectMeths.Meth_ChipOffset meth = item as InspectMeths.Meth_ChipOffset;
                        SetChipOffsetData(ref dataGridView, meth);
                        anaylze = new FormAnalyzeMes(meth.judgeParam, Enum.GetValues(typeof(ChipOffsetAnalyzeType)));
                    }
                    //else if (item is InspectMeths.Meth_DeepDefectCheck)
                    //{
                    //    InspectMeths.Meth_DeepDefectCheck meth = item as InspectMeths.Meth_DeepDefectCheck;
                    //    SetDeepDefectCheckData(ref dataGridView, meth);
                    //    anaylze = new FormAnalyzeMes(meth.judgeParam, Enum.GetValues(typeof(DeepDefectCheckAnalyzeType)));
                    //}
                    //else if (item is InspectMeths.Meth_MarginCheck)
                    //{
                    //    InspectMeths.Meth_MarginCheck meth = item as InspectMeths.Meth_MarginCheck;
                    //    SetMarginCheckData(ref dataGridView, meth);
                    //    anaylze = new FormAnalyzeMes(meth.judgeParam, Enum.GetValues(typeof(MarginCheckAnalyzeType)));
                    //}
                    //else if (item is InspectMeths.Meth_Grainoutbursh)
                    //{
                    //    InspectMeths.Meth_Grainoutbursh Meth_Grainoutbursh = item as InspectMeths.Meth_Grainoutbursh;
                    //    SetGrainoutburst(ref dataGridView, Meth_Grainoutbursh);
                    //    anaylze = new FormAnalyzeMes(Meth_Grainoutbursh.judgeParam, Enum.GetValues(typeof(Grainoutburst)));
                    //}
                    //else if (item is InspectMeths.Meth_Roughness)
                    //{
                    //    InspectMeths.Meth_Roughness meth_Roughness = item as InspectMeths.Meth_Roughness;
                    //    SetRoughnessData(ref dataGridView, meth_Roughness);
                    //    anaylze = new FormAnalyzeMes(meth_Roughness.judgeParam, Enum.GetValues(typeof(MethRoughnessAnalyzeType)));
                    //}
                    //else if (item is InspectMeths.Meth_AfterTheSplitCutPath)
                    //{
                    //    InspectMeths.Meth_AfterTheSplitCutPath Meth_AfterTheSplitCutPath = item as InspectMeths.Meth_AfterTheSplitCutPath;
                    //    SetAfterTheSplitCutPath(ref dataGridView, Meth_AfterTheSplitCutPath);
                    //    //tbp_meth.Controls.Add(dataGridViewMeth_AfterTheSplitCutPath
                    //    anaylze = new FormAnalyzeMes(Meth_AfterTheSplitCutPath.judgeParam, Enum.GetValues(typeof(Grainoutburst)));
                    //}
                    //else if (item is InspectMeths.Meth_AreaClosure)
                    //{
                    //    InspectMeths.Meth_AreaClosure Meth_AreaClosure = item as InspectMeths.Meth_AreaClosure;
                    //    SetAreaClosureData(ref dataGridView, Meth_AreaClosure);
                    //    //tbp_meth.Controls.Add(dataGridViewMeth_AfterTheSplitCutPath
                    //    anaylze = new FormAnalyzeMes(Meth_AreaClosure.judgeParam, Enum.GetValues(typeof(AreaClosureAnalyzeType)));
                    //}
                    if (anaylze!=null)
                    {
                        anaylze.Dock = DockStyle.Fill;
                        spilt_Can.Panel2.Controls.Add(anaylze);
                        spilt_Can.Panel1.Controls.Add(dataGridView);
                        spilt_Can.FixedPanel = FixedPanel.Panel2;
                        spilt_Can.Dock = DockStyle.Fill;
                        tbp_meth.Controls.Add(spilt_Can);
                    }
               
                }
         

          
                tbc_meths.TabPages.Add(tbp_meth);

            }
        }
        public void SaveParam()
        {
            UpdateJudgeParam();
        }
        private void InitDTGV(ref DataGridView dataGridView)
        {
            dataGridView.RowHeadersVisible = false;
            dataGridView.AutoGenerateColumns = false;
            dataGridView.AllowUserToAddRows = false;

            dataGridView.Columns.Add("tips", "检测条件");
            dataGridView.Columns.Add("methType", "方法类型");
            dataGridView.Columns.Add("methName", "方法名");
            dataGridView.Columns.Add("paramMin", "参数Min");
            dataGridView.Columns.Add("paramMax", "参数Max");
            dataGridView.Columns.Add("unit", "单位");

            DataGridViewCheckBoxColumn cb = new DataGridViewCheckBoxColumn();
            cb.HeaderText = "开启";
            cb.Name = "use";
            dataGridView.Columns.Insert(0, cb);

            dataGridView.Columns["tips"].ReadOnly = true;
            dataGridView.Columns["methType"].ReadOnly = true;
            dataGridView.Columns["methName"].ReadOnly = true;
            dataGridView.Columns["unit"].ReadOnly = true;
      

            dataGridView.Columns["use"].Width = 50;
            dataGridView.Columns["tips"].Width = 150;
            dataGridView.Columns["methType"].Width = 100;
            dataGridView.Columns["methName"].Width = 100;
            dataGridView.Columns["paramMin"].Width = 70;
            dataGridView.Columns["paramMax"].Width = 70;
            dataGridView.Columns["unit"].Width = 60;
         
        }

        #region 参数设置
        //private void SetAreaClosureData(ref DataGridView dataGridView, InspectMeths.Meth_AreaClosure meth)
        //{
        //    #region 断线数据设置
        //    bool flag;
        //    int rowIndex;
        //    if ((meth.judgeParam.JudgeMode & 0x01) != 0)
        //    {
        //        flag = true;
        //    }
        //    else
        //    {
        //        flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(flag, AreaClosureAnalyzeType.区域异常个数, meth.GetBaseParam().MethType, meth.GetBaseParam().MethName, meth.judgeParam.BreakRegionNumMin, meth.judgeParam.BreakRegionNumMax, "pixel");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
        //    if ((meth.judgeParam.JudgeMode & 0x02) != 0)
        //    {
        //        flag = true;
        //    }
        //    else
        //    {
        //        flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(flag, AreaClosureAnalyzeType.区域断开总长度, meth.GetBaseParam().MethType, meth.GetBaseParam().MethName, meth.judgeParam.BreakRegionLengthMin, meth.judgeParam.BreakRegionLengthMax, "pixel");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
        //    if ((meth.judgeParam.JudgeMode & 0x04) != 0)
        //    {
        //        flag = true;
        //    }
        //    else
        //    {
        //        flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(flag, AreaClosureAnalyzeType.区域最大断开长度, meth.GetBaseParam().MethType, meth.GetBaseParam().MethName, meth.judgeParam.BreakRegionLengthMaxMin, meth.judgeParam.BreakRegionLengthMaxMax, "pixel");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
        //    #endregion
        //}
        //private void SetRoughnessData(ref DataGridView dataGridView, InspectMeths.Meth_Roughness meth)//划痕待优化 2022 11 02 10：19 
        //{
        //    #region 划痕数据设置
        //    bool flag;
        //    int rowIndex;
        //    if ((meth.judgeParam.JudgeMode & 0x01) != 0)
        //    {
        //        flag = true;
        //    }
        //    else
        //    {
        //        flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(flag, MethRoughnessAnalyzeType.瑕疵数目, meth.GetBaseParam().MethType, meth.GetBaseParam().MethName, meth.judgeParam.DefectNumMin, meth.judgeParam.DefectNumMax, "个");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
        //    if ((meth.judgeParam.JudgeMode & 0x02) != 0)
        //    {
        //        flag = true;
        //    }
        //    else
        //    {
        //        flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(flag, MethRoughnessAnalyzeType.瑕疵密集度, meth.GetBaseParam().MethType, meth.GetBaseParam().MethName, meth.judgeParam.DefectCompactnessMin, meth.judgeParam.DefectCompactnessMax, "pix");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
        //    #endregion
        //}

        //private void SetAfterTheSplitCutPath(ref DataGridView dataGridView, InspectMeths.Meth_AfterTheSplitCutPath meth_AfterTheSplitCutPath)
        //{
        //    bool Flag;
        //    int rowIndex;
        //    if ((meth_AfterTheSplitCutPath.judgeParam.JudgeMode & 0x01) != 0)
        //    {
        //        Flag = true;
        //    }
        //    else
        //    {
        //        Flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(Flag, Grainoutburst.瑕疵滤除大小, meth_AfterTheSplitCutPath.GetBaseParam().MethType, meth_AfterTheSplitCutPath.GetBaseParam().MethName, meth_AfterTheSplitCutPath.judgeParam.DefectFilterSizeMin, meth_AfterTheSplitCutPath.judgeParam.DefectFilterSizeMax, "Pixel");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
        //    if ((meth_AfterTheSplitCutPath.judgeParam.JudgeMode & 0x02) != 0)
        //    {
        //        Flag = true;
        //    }
        //    else
        //    {
        //        Flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(Flag, Grainoutburst.瑕疵面积, meth_AfterTheSplitCutPath.GetBaseParam().MethType, meth_AfterTheSplitCutPath.GetBaseParam().MethName, meth_AfterTheSplitCutPath.judgeParam.DefectMinSize, meth_AfterTheSplitCutPath.judgeParam.DefectMaxSize, "Pixel");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
        //    if ((meth_AfterTheSplitCutPath.judgeParam.JudgeMode & 0x04) != 0)
        //    {
        //        Flag = true;
        //    }
        //    else
        //    {
        //        Flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(Flag, Grainoutburst.瑕疵外接矩形长, meth_AfterTheSplitCutPath.GetBaseParam().MethType, meth_AfterTheSplitCutPath.GetBaseParam().MethName, meth_AfterTheSplitCutPath.judgeParam.RectangleWMin, meth_AfterTheSplitCutPath.judgeParam.RectangleWMax, "Pixel");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;

        //    if ((meth_AfterTheSplitCutPath.judgeParam.JudgeMode & 0x08) != 0)
        //    {
        //        Flag = true;
        //    }
        //    else
        //    {
        //        Flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(Flag, Grainoutburst.瑕疵外接矩形宽, meth_AfterTheSplitCutPath.GetBaseParam().MethType, meth_AfterTheSplitCutPath.GetBaseParam().MethName, meth_AfterTheSplitCutPath.judgeParam.RectangleHMin, meth_AfterTheSplitCutPath.judgeParam.RectangleHMax, "Pixel");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;

        //}
        //private void SetGrainoutburst(ref DataGridView dataGridView, InspectMeths.Meth_Grainoutbursh meth_Grainoutbursh)
        //{
        //    bool Flag;
        //    int rowIndex;
        //    if ((meth_Grainoutbursh.judgeParam.JudgeMode & 0x01) != 0)
        //    {
        //        Flag = true;
        //    }
        //    else
        //    {
        //        Flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(Flag, Grainoutburst.瑕疵滤除大小, meth_Grainoutbursh.GetBaseParam().MethType, meth_Grainoutbursh.GetBaseParam().MethName, meth_Grainoutbursh.judgeParam.DefectFilterSizeMin, meth_Grainoutbursh.judgeParam.DefectFilterSizeMax, "Pixel");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
        //    if ((meth_Grainoutbursh.judgeParam.JudgeMode & 0x02) != 0)
        //    {
        //        Flag = true;
        //    }
        //    else
        //    {
        //        Flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(Flag, Grainoutburst.瑕疵面积, meth_Grainoutbursh.GetBaseParam().MethType, meth_Grainoutbursh.GetBaseParam().MethName, meth_Grainoutbursh.judgeParam.DefectMinSize, meth_Grainoutbursh.judgeParam.DefectMaxSize, "Pixel");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
        //    if ((meth_Grainoutbursh.judgeParam.JudgeMode & 0x04) != 0)
        //    {
        //        Flag = true;
        //    }
        //    else
        //    {
        //        Flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(Flag, Grainoutburst.瑕疵外接矩形长, meth_Grainoutbursh.GetBaseParam().MethType, meth_Grainoutbursh.GetBaseParam().MethName, meth_Grainoutbursh.judgeParam.RectangleWMin, meth_Grainoutbursh.judgeParam.RectangleWMax, "Pixel");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;

        //    if ((meth_Grainoutbursh.judgeParam.JudgeMode & 0x08) != 0)
        //    {
        //        Flag = true;
        //    }
        //    else
        //    {
        //        Flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(Flag, Grainoutburst.瑕疵外接矩形宽, meth_Grainoutbursh.GetBaseParam().MethType, meth_Grainoutbursh.GetBaseParam().MethName, meth_Grainoutbursh.judgeParam.RectangleHMin, meth_Grainoutbursh.judgeParam.RectangleHMax, "Pixel");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;



        //}
        //private void SetBreakLineData(ref DataGridView dataGridView, InspectMeths.Meth_BreakLine meth_BreakLine)
        //{
        //    #region 断线数据设置
        //    bool flag;
        //    int rowIndex;
        //    if ((meth_BreakLine.judgeParam.JudgeMode & 0x01) != 0)
        //    {
        //        flag = true;
        //    }
        //    else
        //    {
        //        flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(flag, BreakLineAnalyzeType.断线百分比长度, meth_BreakLine.GetBaseParam().MethType, meth_BreakLine.GetBaseParam().MethName, meth_BreakLine.judgeParam.LineLengthMin, meth_BreakLine.judgeParam.LineLengthMax, "%");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
        //    if ((meth_BreakLine.judgeParam.JudgeMode & 0x02) != 0)
        //    {
        //        flag = true;
        //    }
        //    else
        //    {
        //        flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(flag, BreakLineAnalyzeType.断线个数, meth_BreakLine.GetBaseParam().MethType, meth_BreakLine.GetBaseParam().MethName, meth_BreakLine.judgeParam.LineBreakPointNumMin, meth_BreakLine.judgeParam.LineBreakPointNumMax, "个");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
        //    if ((meth_BreakLine.judgeParam.JudgeMode & 0x04) != 0)
        //    {
        //        flag = true;
        //    }
        //    else
        //    {
        //        flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(flag, BreakLineAnalyzeType.总断线长度, meth_BreakLine.GetBaseParam().MethType, meth_BreakLine.GetBaseParam().MethName, meth_BreakLine.judgeParam.BreakLengthMin, meth_BreakLine.judgeParam.BreakLengthMax, "pixel");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
        //    if ((meth_BreakLine.judgeParam.JudgeMode & 0x08) != 0)
        //    {
        //        flag = true;
        //    }
        //    else
        //    {
        //        flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(flag, BreakLineAnalyzeType.最长断线长度, meth_BreakLine.GetBaseParam().MethType, meth_BreakLine.GetBaseParam().MethName, meth_BreakLine.judgeParam.MaxBreakLengthMin, meth_BreakLine.judgeParam.MaxBreakLengthMax, "pixel");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
        //    #endregion
        //}
        //private void SetDefectBreakData(ref DataGridView dataGridView, InspectMeths.Meth_DefectBreak meth_BreakLine)
        //{
        //    #region 断线数据设置
        //    bool flag;
        //    int rowIndex;
        //    if ((meth_BreakLine.judgeParam.JudgeMode & 0x01) != 0)
        //    {
        //        flag = true;
        //    }
        //    else
        //    {
        //        flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(flag, DefectBreakAnalyzeType.断开个数, meth_BreakLine.GetBaseParam().MethType, meth_BreakLine.GetBaseParam().MethName, meth_BreakLine.judgeParam.LineBreakPointNumMin, meth_BreakLine.judgeParam.LineBreakPointNumMax, "%");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
        //    if ((meth_BreakLine.judgeParam.JudgeMode & 0x02) != 0)
        //    {
        //        flag = true;
        //    }
        //    else
        //    {
        //        flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(flag, DefectBreakAnalyzeType.总断开长度, meth_BreakLine.GetBaseParam().MethType, meth_BreakLine.GetBaseParam().MethName, meth_BreakLine.judgeParam.BreakLengthMin, meth_BreakLine.judgeParam.BreakLengthMax, "个");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
        //    if ((meth_BreakLine.judgeParam.JudgeMode & 0x04) != 0)
        //    {
        //        flag = true;
        //    }
        //    else
        //    {
        //        flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(flag, DefectBreakAnalyzeType.最长断开长度, meth_BreakLine.GetBaseParam().MethType, meth_BreakLine.GetBaseParam().MethName, meth_BreakLine.judgeParam.MaxBreakLengthMin, meth_BreakLine.judgeParam.MaxBreakLengthMax, "pixel");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
          
        //    #endregion
        //}
        //private void SetCrystalLackOfThresData(ref DataGridView dataGridView, InspectMeths.Meth_CrystalLackOfThres meth_CrystalLackOfThres)
        //{
        //    #region 磊缺数据设置
        //    bool flag;
        //    int rowIndex;

        //    if ((meth_CrystalLackOfThres.judgeParam.JudgeMode & 0x01) != 0)
        //    {
        //        flag = true;
        //    }
        //    else
        //    {
        //        flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(flag, CrystalLackOfAnalyzeType.磊缺大小, meth_CrystalLackOfThres.GetBaseParam().MethType, meth_CrystalLackOfThres.GetBaseParam().MethName, meth_CrystalLackOfThres.judgeParam.CrystalLackOfAreaMin, meth_CrystalLackOfThres.judgeParam.CrystalLackOfAreaMax, "Pixel");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
        //    if ((meth_CrystalLackOfThres.judgeParam.JudgeMode & 0x02) != 0)
        //    {
        //        flag = true;
        //    }
        //    else
        //    {
        //        flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(flag, CrystalLackOfAnalyzeType.磊缺数目, meth_CrystalLackOfThres.GetBaseParam().MethType, meth_CrystalLackOfThres.GetBaseParam().MethName, meth_CrystalLackOfThres.judgeParam.CrystalLackOfNumMin, meth_CrystalLackOfThres.judgeParam.CrystalLackOfNumMax, "个");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;

        //    #endregion
        //}
        //private void SetCrystalMoreData(ref DataGridView dataGridView, InspectMeths.Meth_CrystalMore meth_CrystalMore)
        //{
        //    bool flag;
        //    int rowIndex;
        //    #region 多晶数据设置
        //    if ((meth_CrystalMore.judgeParam.JudgeMode & 0x01) != 0)
        //    {
        //        flag = true;
        //    }
        //    else
        //    {
        //        flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(flag, CryMoreAnalyzeType.多晶高度, meth_CrystalMore.GetBaseParam().MethType, meth_CrystalMore.GetBaseParam().MethName, meth_CrystalMore.judgeParam.CryMoreHeightLengthMin, meth_CrystalMore.judgeParam.CryMoreHeightLengthMax, "Pixel");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
        //    if ((meth_CrystalMore.judgeParam.JudgeMode & 0x02) != 0)
        //    {
        //        flag = true;
        //    }
        //    else
        //    {
        //        flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(flag, CryMoreAnalyzeType.多晶宽度, meth_CrystalMore.GetBaseParam().MethType, meth_CrystalMore.GetBaseParam().MethName, meth_CrystalMore.judgeParam.CryMoreWidthLengthMin, meth_CrystalMore.judgeParam.CryMoreWidthLengthMax, "Pixel");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
        //    #endregion
        //}
        private void SetThresholdData(ref DataGridView dataGridView, InspectMeths.Meth_Threshold meth_Threshold)
        {
            //bool Flag;
            //int rowIndex;
            //#region 二值化瑕疵异常数据
            //if ((meth_Threshold.judgeParam.JudgeMode & 0x01) != 0)
            //{
            //    Flag = true;
            //}
            //else
            //{
            //    Flag = false;
            //}
            //rowIndex = dataGridView.Rows.Add(Flag, ThresholdAnalyzeType.瑕疵滤除大小, meth_Threshold.GetBaseParam().MethType, meth_Threshold.GetBaseParam().MethName, meth_Threshold.judgeParam.DefectFilterSizeMin, meth_Threshold.judgeParam.DefectFilterSizeMax,"Pixel");
            //dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
            //if ((meth_Threshold.judgeParam.JudgeMode & 0x02) != 0)
            //{
            //    Flag = true;
            //}
            //else
            //{
            //    Flag = false;
            //}
            //rowIndex = dataGridView.Rows.Add(Flag, ThresholdAnalyzeType.长度滤除大小, meth_Threshold.GetBaseParam().MethType, meth_Threshold.GetBaseParam().MethName, meth_Threshold.judgeParam.DefectStandLengthMin, meth_Threshold.judgeParam.DefectStandLengthMax, "Pixel");
            //dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;


            //if ((meth_Threshold.judgeParam.JudgeMode & 0x1000) != 0)
            //{
            //    Flag = true;
            //}
            //else
            //{
            //    Flag = false;
            //}
            //rowIndex = dataGridView.Rows.Add(Flag, ThresholdAnalyzeType.瑕疵空洞数滤除数目, meth_Threshold.GetBaseParam().MethType, meth_Threshold.GetBaseParam().MethName, meth_Threshold.judgeParam.DefectFilterHoleNumMin, meth_Threshold.judgeParam.DefectFilterHoleNumMax, "Pixel");
            //dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;


            //if ((meth_Threshold.judgeParam.JudgeMode & 0x04) != 0)
            //{
            //    Flag = true;
            //}
            //else
            //{
            //    Flag = false;
            //}
            //string unit = "";
            //switch ((InspectPlatConfig.AnalyzeUnit)Config.mAnalyzeUnit)
            //{
            //    case InspectPlatConfig.AnalyzeUnit.pixel:
            //        unit = "pixel";
            //        break;
            //    case InspectPlatConfig.AnalyzeUnit.um:
            //        unit = "um";
            //        break;
            //    default:
            //        break;
            //}
            //rowIndex = dataGridView.Rows.Add(Flag, ThresholdAnalyzeType.瑕疵大小, meth_Threshold.GetBaseParam().MethType, meth_Threshold.GetBaseParam().MethName, meth_Threshold.judgeParam.DefectMinSize, meth_Threshold.judgeParam.DefectMaxSize, unit);
            //dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;

            //if ((meth_Threshold.judgeParam.JudgeMode & 0x08) != 0)
            //{
            //    Flag = true;
            //}
            //else
            //{
            //    Flag = false;
            //}
            //rowIndex = dataGridView.Rows.Add(Flag, ThresholdAnalyzeType.瑕疵比例大小, meth_Threshold.GetBaseParam().MethType, meth_Threshold.GetBaseParam().MethName, meth_Threshold.judgeParam.DefectRatioMin, meth_Threshold.judgeParam.DefectRatioMax, "%");
            //dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
            //if ((meth_Threshold.judgeParam.JudgeMode & 0x10) != 0)
            //{
            //    Flag = true;
            //}
            //else
            //{
            //    Flag = false;
            //}
            //rowIndex = dataGridView.Rows.Add(Flag, ThresholdAnalyzeType.瑕疵数目, meth_Threshold.GetBaseParam().MethType, meth_Threshold.GetBaseParam().MethName, meth_Threshold.judgeParam.DefectNumMin, meth_Threshold.judgeParam.DefectNumMax, "个");
            //dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
            //if ((meth_Threshold.judgeParam.JudgeMode & 0x20) != 0)
            //{
            //    Flag = true;
            //}
            //else
            //{
            //    Flag = false;
            //}
            //rowIndex = dataGridView.Rows.Add(Flag, ThresholdAnalyzeType.瑕疵长度异常数目, meth_Threshold.GetBaseParam().MethType, meth_Threshold.GetBaseParam().MethName, meth_Threshold.judgeParam.DefectLengthNumMin, meth_Threshold.judgeParam.DefectLengthNumMax, "个");
            //dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
            //if ((meth_Threshold.judgeParam.JudgeMode & 0x40) != 0)
            //{
            //    Flag = true;
            //}
            //else
            //{
            //    Flag = false;
            //}
            //rowIndex = dataGridView.Rows.Add(Flag, ThresholdAnalyzeType.瑕疵长度严重异常, meth_Threshold.GetBaseParam().MethType, meth_Threshold.GetBaseParam().MethName, meth_Threshold.judgeParam.DefectSeriousLengthMin, meth_Threshold.judgeParam.DefectSeriousLengthMax, "Pixel");
            //dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
            //if ((meth_Threshold.judgeParam.JudgeMode & 0x80) != 0)
            //{
            //    Flag = true;
            //}
            //else
            //{
            //    Flag = false;
            //}
            //rowIndex = dataGridView.Rows.Add(Flag, ThresholdAnalyzeType.瑕疵最小圆度范围, meth_Threshold.GetBaseParam().MethType, meth_Threshold.GetBaseParam().MethName, meth_Threshold.judgeParam.DefectCircularityMin, meth_Threshold.judgeParam.DefectCircularityMax, "Pixel");
            //dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
            //if ((meth_Threshold.judgeParam.JudgeMode & 0x100) != 0)
            //{
            //    Flag = true;
            //}
            //else
            //{
            //    Flag = false;
            //}
            //rowIndex = dataGridView.Rows.Add(Flag, ThresholdAnalyzeType.瑕疵最多空洞数范围, meth_Threshold.GetBaseParam().MethType, meth_Threshold.GetBaseParam().MethName, meth_Threshold.judgeParam.DefectHoleNumMin, meth_Threshold.judgeParam.DefectHoleNumMax, "个");
            //dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
            //if ((meth_Threshold.judgeParam.JudgeMode & 0x200) != 0)
            //{
            //    Flag = true;
            //}
            //else
            //{
            //    Flag = false;
            //}
            //rowIndex = dataGridView.Rows.Add(Flag, ThresholdAnalyzeType.瑕疵密集占比范围, meth_Threshold.GetBaseParam().MethType, meth_Threshold.GetBaseParam().MethName, meth_Threshold.judgeParam.DefectSkeRationMin, meth_Threshold.judgeParam.DefectSkeRationMax, "Pixel");
            //dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;

            //if ((meth_Threshold.judgeParam.JudgeMode & 0x400) != 0)
            //{
            //    Flag = true;
            //}
            //else
            //{
            //    Flag = false;
            //}

            //rowIndex = dataGridView.Rows.Add(Flag, ThresholdAnalyzeType.瑕疵外接矩形宽, meth_Threshold.GetBaseParam().MethType, meth_Threshold.GetBaseParam().MethName, meth_Threshold.judgeParam.RectangleWMin, meth_Threshold.judgeParam.RectangleWMax, "Pixel");
            //dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;

            //if ((meth_Threshold.judgeParam.JudgeMode & 0x800) != 0)
            //{
            //    Flag = true;
            //}
            //else
            //{
            //    Flag = false;
            //}
            //rowIndex = dataGridView.Rows.Add(Flag, ThresholdAnalyzeType.瑕疵外接矩形高, meth_Threshold.GetBaseParam().MethType, meth_Threshold.GetBaseParam().MethName, meth_Threshold.judgeParam.RectangleHMin, meth_Threshold.judgeParam.RectangleHMax, "Pixel");
            //dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
            //if ((meth_Threshold.judgeParam.JudgeMode & 0x2000) != 0)
            //{
            //    Flag = true;
            //}
            //else
            //{
            //    Flag = false;
            //}
            //rowIndex = dataGridView.Rows.Add(Flag, ThresholdAnalyzeType.瑕疵长宽比例, meth_Threshold.GetBaseParam().MethType, meth_Threshold.GetBaseParam().MethName, meth_Threshold.judgeParam.DefectHWRationMin, meth_Threshold.judgeParam.DefectHWRationMax, "Pixel");
            //dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;


            //#endregion
        }
        //private void SetColorDiffData(ref DataGridView dataGridView, InspectMeths.Meth_ColorDiff meth_ColorDiff)
        //{
        //    bool Flag;
        //    int rowIndex;
        //    #region 二值化瑕疵异常数据
        //    if ((meth_ColorDiff.judgeParam.JudgeMode & 0x01) != 0)
        //    {
        //        Flag = true;
        //    }
        //    else
        //    {
        //        Flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(Flag, ColorDiffAnalyzeType.瑕疵滤除大小, meth_ColorDiff.GetBaseParam().MethType, meth_ColorDiff.GetBaseParam().MethName, meth_ColorDiff.judgeParam.DefectFilterSizeMin, meth_ColorDiff.judgeParam.DefectFilterSizeMax, "Pixel");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
     
        //    if ((meth_ColorDiff.judgeParam.JudgeMode & 0x04) != 0)
        //    {
        //        Flag = true;
        //    }
        //    else
        //    {
        //        Flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(Flag, ColorDiffAnalyzeType.瑕疵大小, meth_ColorDiff.GetBaseParam().MethType, meth_ColorDiff.GetBaseParam().MethName, meth_ColorDiff.judgeParam.DefectMinSize, meth_ColorDiff.judgeParam.DefectMaxSize, "Pixel");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
        //    if ((meth_ColorDiff.judgeParam.JudgeMode & 0x08) != 0)
        //    {
        //        Flag = true;
        //    }
        //    else
        //    {
        //        Flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(Flag, ColorDiffAnalyzeType.瑕疵比例大小, meth_ColorDiff.GetBaseParam().MethType, meth_ColorDiff.GetBaseParam().MethName, meth_ColorDiff.judgeParam.DefectRatioMin, meth_ColorDiff.judgeParam.DefectRatioMax, "%");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
        //    if ((meth_ColorDiff.judgeParam.JudgeMode & 0x10) != 0)
        //    {
        //        Flag = true;
        //    }
        //    else
        //    {
        //        Flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(Flag, ColorDiffAnalyzeType.瑕疵数目, meth_ColorDiff.GetBaseParam().MethType, meth_ColorDiff.GetBaseParam().MethName, meth_ColorDiff.judgeParam.DefectNumMin, meth_ColorDiff.judgeParam.DefectNumMax, "个");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
        //    if ((meth_ColorDiff.judgeParam.JudgeMode & 0x20) != 0)
        //    {
        //        Flag = true;
        //    }
        //    else
        //    {
        //        Flag = false;
        //    }
        
        //    #endregion
        //}
        //private void SetRegionCompleteData(ref DataGridView dataGridView, InspectMeths.Meth_RegionComplete meth_RegionComplete)
        //{
        //    bool flag;
        //    int rowIndex;
        //    #region 完整性数据设置
        //    if ((meth_RegionComplete.judgeParam.JudgeMode & 0x01) != 0)
        //    {
        //        flag = true;
        //    }
        //    else
        //    {
        //        flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(flag, RegionCompleteAnalyzeType.区域数目, meth_RegionComplete.GetBaseParam().MethType, meth_RegionComplete.GetBaseParam().MethName, meth_RegionComplete.judgeParam.AreaNumMin, meth_RegionComplete.judgeParam.AreaNumMax, "Pixel");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
        //    if ((meth_RegionComplete.judgeParam.JudgeMode & 0x02) != 0)
        //    {
        //        flag = true;
        //    }
        //    else
        //    {
        //        flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(flag, RegionCompleteAnalyzeType.区域面积, meth_RegionComplete.GetBaseParam().MethType, meth_RegionComplete.GetBaseParam().MethName, meth_RegionComplete.judgeParam.AreaMin, meth_RegionComplete.judgeParam.AreaMax, "Pixel");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
        //    if ((meth_RegionComplete.judgeParam.JudgeMode & 0x04) != 0)
        //    {
        //        flag = true;
        //    }
        //    else
        //    {
        //        flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(flag, RegionCompleteAnalyzeType.区域面积比例, meth_RegionComplete.GetBaseParam().MethType, meth_RegionComplete.GetBaseParam().MethName, meth_RegionComplete.judgeParam.AreaRationMin, meth_RegionComplete.judgeParam.AreaRationMax, "Pixel");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
        //    #endregion
        //}
        //private void SetLineThresholdData(ref DataGridView dataGridView, InspectMeths.Meth_LineThreshold meth)
        //{
        //    bool Flag;
        //    int rowIndex;
        //    #region 二值化瑕疵异常数据
        //    if ((meth.judgeParam.JudgeMode & 0x01) != 0)
        //    {
        //        Flag = true;
        //    }
        //    else
        //    {
        //        Flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(Flag, LineThresholdAnalyzeType.瑕疵滤除大小, meth.GetBaseParam().MethType, meth.GetBaseParam().MethName, meth.judgeParam.DefectFilterSizeMin, meth.judgeParam.DefectFilterSizeMax, "Pixel");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
        //    if ((meth.judgeParam.JudgeMode & 0x02) != 0)
        //    {
        //        Flag = true;
        //    }
        //    else
        //    {
        //        Flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(Flag, LineThresholdAnalyzeType.长度滤除大小, meth.GetBaseParam().MethType, meth.GetBaseParam().MethName, meth.judgeParam.DefectStandLengthMin, meth.judgeParam.DefectStandLengthMax, "Pixel");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
        //    if ((meth.judgeParam.JudgeMode & 0x04) != 0)
        //    {
        //        Flag = true;
        //    }
        //    else
        //    {
        //        Flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(Flag, LineThresholdAnalyzeType.瑕疵大小, meth.GetBaseParam().MethType, meth.GetBaseParam().MethName, meth.judgeParam.DefectMinSize, meth.judgeParam.DefectMaxSize, "Pixel");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
        //    if ((meth.judgeParam.JudgeMode & 0x08) != 0)
        //    {
        //        Flag = true;
        //    }
        //    else
        //    {
        //        Flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(Flag, LineThresholdAnalyzeType.瑕疵比例大小, meth.GetBaseParam().MethType, meth.GetBaseParam().MethName, meth.judgeParam.DefectRatioMin, meth.judgeParam.DefectRatioMax, "%");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
        //    if ((meth.judgeParam.JudgeMode & 0x10) != 0)
        //    {
        //        Flag = true;
        //    }
        //    else
        //    {
        //        Flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(Flag, LineThresholdAnalyzeType.瑕疵数目, meth.GetBaseParam().MethType, meth.GetBaseParam().MethName, meth.judgeParam.DefectNumMin, meth.judgeParam.DefectNumMax, "个");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
        //    if ((meth.judgeParam.JudgeMode & 0x20) != 0)
        //    {
        //        Flag = true;
        //    }
        //    else
        //    {
        //        Flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(Flag, LineThresholdAnalyzeType.瑕疵长度异常数目, meth.GetBaseParam().MethType, meth.GetBaseParam().MethName, meth.judgeParam.DefectLengthNumMin, meth.judgeParam.DefectLengthNumMax, "个");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
        //    if ((meth.judgeParam.JudgeMode & 0x40) != 0)
        //    {
        //        Flag = true;
        //    }
        //    else
        //    {
        //        Flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(Flag, LineThresholdAnalyzeType.瑕疵长度严重异常, meth.GetBaseParam().MethType, meth.GetBaseParam().MethName, meth.judgeParam.DefectSeriousLengthMin, meth.judgeParam.DefectSeriousLengthMax, "Pixel");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
        //    if ((meth.judgeParam.JudgeMode & 0x80) != 0)
        //    {
        //        Flag = true;
        //    }
        //    else
        //    {
        //        Flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(Flag, LineThresholdAnalyzeType.瑕疵最小圆度范围, meth.GetBaseParam().MethType, meth.GetBaseParam().MethName, meth.judgeParam.DefectCircularityMin, meth.judgeParam.DefectCircularityMax, "Pixel");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
        //    if ((meth.judgeParam.JudgeMode & 0x100) != 0)
        //    {
        //        Flag = true;
        //    }
        //    else
        //    {
        //        Flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(Flag, LineThresholdAnalyzeType.瑕疵最多空洞数范围, meth.GetBaseParam().MethType, meth.GetBaseParam().MethName, meth.judgeParam.DefectHoleNumMin, meth.judgeParam.DefectHoleNumMax, "个");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
        //    if ((meth.judgeParam.JudgeMode & 0x200) != 0)
        //    {
        //        Flag = true;
        //    }
        //    else
        //    {
        //        Flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(Flag, LineThresholdAnalyzeType.瑕疵密集占比范围, meth.GetBaseParam().MethType, meth.GetBaseParam().MethName, meth.judgeParam.DefectSkeRationMin, meth.judgeParam.DefectSkeRationMax, "Pixel");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
        //    #endregion
        //}
        //private void SetEdgeSizeData(ref DataGridView dataGridView, InspectMeths.Meth_EdgeSize meth_EdgeSize)
        //{
        //    bool Flag;
        //    int rowIndex;
        //    #region 二值化瑕疵异常数据
        //    if ((meth_EdgeSize.judgeParam.JudgeMode & 0x01) != 0)
        //    {
        //        Flag = true;
        //    }
        //    else
        //    {
        //        Flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(Flag, EdgeSizeAnalyzeType.边缘距离比例, meth_EdgeSize.GetBaseParam().MethType, meth_EdgeSize.GetBaseParam().MethName, meth_EdgeSize.judgeParam.EdgeDistRatoiSizeMin, meth_EdgeSize.judgeParam.EdgeDistRatoiSizeMax, "%");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
          
        //    #endregion
        //}
        //private void SetCircleRingData(ref DataGridView dataGridView, InspectMeths.Meth_CircleRing meth_CircleRing)
        //{
        //    bool Flag;
        //    int rowIndex;
        //    #region 二值化瑕疵异常数据
        //    if ((meth_CircleRing.judgeParam.JudgeMode & 0x01) != 0)
        //    {
        //        Flag = true;
        //    }
        //    else
        //    {
        //        Flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(Flag, CircleRingAnalyzeType.环大小, meth_CircleRing.GetBaseParam().MethType, meth_CircleRing.GetBaseParam().MethName, meth_CircleRing.judgeParam.CircleRingSizeMin, meth_CircleRing.judgeParam.CircleRingSizeMax, "Pixel");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
        //    if ((meth_CircleRing.judgeParam.JudgeMode & 0x02) != 0)
        //    {
        //        Flag = true;
        //    }
        //    else
        //    {
        //        Flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(Flag, CircleRingAnalyzeType.环长度, meth_CircleRing.GetBaseParam().MethType, meth_CircleRing.GetBaseParam().MethName, meth_CircleRing.judgeParam.LineLengthMin, meth_CircleRing.judgeParam.LineLengthMax, "Pixel");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
        //    if ((meth_CircleRing.judgeParam.JudgeMode & 0x04) != 0)
        //    {
        //        Flag = true;
        //    }
        //    else
        //    {
        //        Flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(Flag, CircleRingAnalyzeType.环断开数, meth_CircleRing.GetBaseParam().MethType, meth_CircleRing.GetBaseParam().MethName, meth_CircleRing.judgeParam.LineBreakPointNumMin, meth_CircleRing.judgeParam.LineBreakPointNumMax, "Pixel");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;

        //    #endregion
        //}
        //private void SetCryCrackData(ref DataGridView dataGridView, InspectMeths.Meth_CryCrack meth_CryCrack)
        //{
        //    bool Flag;
        //    int rowIndex;
        //    #region 二值化瑕疵异常数据
        //    if ((meth_CryCrack.judgeParam.JudgeMode & 0x01) != 0)
        //    {
        //        Flag = true;
        //    }
        //    else
        //    {
        //        Flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(Flag, CryCrackAnalyzeType.崩断数, meth_CryCrack.GetBaseParam().MethType, meth_CryCrack.GetBaseParam().MethName, meth_CryCrack.judgeParam.CrackNumMin, meth_CryCrack.judgeParam.CrackNumMax, "Pixel");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
        //    if ((meth_CryCrack.judgeParam.JudgeMode & 0x02) != 0)
        //    {
        //        Flag = true;
        //    }
        //    else
        //    {
        //        Flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(Flag, CryCrackAnalyzeType.崩边面积, meth_CryCrack.GetBaseParam().MethType, meth_CryCrack.GetBaseParam().MethName, meth_CryCrack.judgeParam.CrackAreaMin, meth_CryCrack.judgeParam.CrackAreaMax, "Pixel");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
          
        //    #endregion
        //}
   
        //private void SetMeasureData(ref DataGridView dataGridView, InspectMeths.Meth_Measure meth_Measure)
        //{
        //    bool Flag;
        //    int rowIndex;
        //    #region 二值化瑕疵异常数据
        //    if ((meth_Measure.judgeParam.JudgeMode & 0x01) != 0)
        //    {
        //        Flag = true;
        //    }
        //    else
        //    {
        //        Flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(Flag, MeasureAnalyzeType.测量长度, meth_Measure.GetBaseParam().MethType, meth_Measure.GetBaseParam().MethName, meth_Measure.judgeParam.DistanceMin, meth_Measure.judgeParam.DistanceMax, "Pixel");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
        //    #endregion
        //}


        //private void SetFitLCMeasureData(ref DataGridView dataGridView, InspectMeths.Meth_FitLC meth)
        //{
        //    bool Flag;
        //    int rowIndex;
        //    #region 二值化瑕疵异常数据
        //    if ((meth.judgeParam.JudgeMode & 0x01) != 0)
        //    {
        //        Flag = true;
        //    }
        //    else
        //    {
        //        Flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(Flag, FitLCMeasureAnalyzeType.长度, meth.GetBaseParam().MethType, meth.GetBaseParam().MethName, meth.judgeParam.DistanceMin, meth.judgeParam.DistanceMax, "Pixel");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
        //    #endregion
        //}
        private void SetChipOffsetData(ref DataGridView dataGridView, InspectMeths.Meth_ChipOffset meth)
        {
            bool Flag;
            int rowIndex;
            #region 偏移就散异常数据
            if ((meth.judgeParam.JudgeMode & 0x01) != 0)
            {
                Flag = true;
            }
            else
            {
                Flag = false;
            }
            rowIndex = dataGridView.Rows.Add(Flag, ChipOffsetAnalyzeType.行偏移, meth.GetBaseParam().MethType, meth.GetBaseParam().MethName, meth.judgeParam.DefectRowOffsetMin, meth.judgeParam.DefectRowOffsetMax, "Pixel");
            dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
            if ((meth.judgeParam.JudgeMode & 0x02) != 0)
            {
                Flag = true;
            }
            else
            {
                Flag = false;
            }
            rowIndex = dataGridView.Rows.Add(Flag, ChipOffsetAnalyzeType.列偏移, meth.GetBaseParam().MethType, meth.GetBaseParam().MethName, meth.judgeParam.DefectColOffsetMin, meth.judgeParam.DefectColOffsetMax, "Pixel");
            dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
            if ((meth.judgeParam.JudgeMode & 0x04) != 0)
            {
                Flag = true;
            }
            else
            {
                Flag = false;
            }
            rowIndex = dataGridView.Rows.Add(Flag, ChipOffsetAnalyzeType.角度偏移_相对于模板, meth.GetBaseParam().MethType, meth.GetBaseParam().MethName, meth.judgeParam.DefectModelAngleOffsetMin, meth.judgeParam.DefectModelAngleOffsetMax, "Pixel");
            dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
            if ((meth.judgeParam.JudgeMode & 0x08) != 0)
            {
                Flag = true;
            }
            else
            {
                Flag = false;
            }
            rowIndex = dataGridView.Rows.Add(Flag, ChipOffsetAnalyzeType.角度偏移值_相对于图片晶体均值, meth.GetBaseParam().MethType, meth.GetBaseParam().MethName, meth.judgeParam.DefectAngleOffsetMin, meth.judgeParam.DefectAngleOffsetMax, "Pixel");
            dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
            #endregion
        }
        //private void SetDeepDefectCheckData(ref DataGridView dataGridView, InspectMeths.Meth_DeepDefectCheck meth)
        //{
        //    bool Flag;
        //    int rowIndex;
        //    if ((meth.judgeParam.JudgeMode & 0x01) != 0)
        //    {
        //        Flag = true;
        //    }
        //    else
        //    {
        //        Flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(Flag, DeepDefectCheckAnalyzeType.检测瑕疵数目, meth.GetBaseParam().MethType, meth.GetBaseParam().MethName, meth.judgeParam.DeepFindNumMin, meth.judgeParam.DeepFindNumMax, "Num");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
        //}
        //private void SetMarginCheckData(ref DataGridView dataGridView, InspectMeths.Meth_MarginCheck meth)
        //{
        //    bool Flag;
        //    int rowIndex;
        //    if ((meth.judgeParam.JudgeMode & 0x01) != 0)
        //    {
        //        Flag = true;
        //    }
        //    else
        //    {
        //        Flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(Flag, MarginCheckAnalyzeType.边缘转折点数目, meth.GetBaseParam().MethType, meth.GetBaseParam().MethName, meth.judgeParam.RotatePointMin, meth.judgeParam.RotatePointMax, "个数");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
        //    if ((meth.judgeParam.JudgeMode & 0x02) != 0)
        //    {
        //        Flag = true;
        //    }
        //    else
        //    {
        //        Flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(Flag, MarginCheckAnalyzeType.边缘波动区域数目, meth.GetBaseParam().MethType, meth.GetBaseParam().MethName, meth.judgeParam.ErrorPointMin, meth.judgeParam.ErrorPointMax, "个数");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
        //    if ((meth.judgeParam.JudgeMode & 0x04) != 0)
        //    {
        //        Flag = true;
        //    }
        //    else
        //    {
        //        Flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(Flag, MarginCheckAnalyzeType.边缘波动区域最大幅度, meth.GetBaseParam().MethType, meth.GetBaseParam().MethName, meth.judgeParam.MaxDistanceDifMin, meth.judgeParam.MaxDistanceDifMax, "pixel");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
        //    if ((meth.judgeParam.JudgeMode & 0x08) != 0)
        //    {
        //        Flag = true;
        //    }
        //    else
        //    {
        //        Flag = false;
        //    }
        //    rowIndex = dataGridView.Rows.Add(Flag, MarginCheckAnalyzeType.边缘波动区域最大长度, meth.GetBaseParam().MethType, meth.GetBaseParam().MethName, meth.judgeParam.ErrorAreaLenthMin, meth.judgeParam.ErrorAreaLenthMax, "pixel");
        //    dataGridView.Rows[rowIndex].Cells["methName"].Style.BackColor = GlobalCartoon.regionParam.RegionColor;
        //}
        #endregion

        #region 参数保存
        private void UpdateJudgeParam()
        {
            for (int i = 0; i < tbc_meths.TabPages.Count; i++)
            {
                TabPage tbp_meth = tbc_meths.TabPages[i];
                if (tbp_meth.Controls.Count>0)
                {
                    if (tbp_meth.Controls[0] is SplitContainer)
                    {
                        SplitContainer sp_can = (SplitContainer)tbp_meth.Controls[0];
                        foreach (var item in GlobalCartoon.InspectMeths)
                        {
                            if (tbp_meth.Text == item.GetBaseParam().MethName)
                            {
                                if (item is InspectMeths.Meth_BreakLine)
                                {
                                    //InspectMeths.Meth_BreakLine meth_BreakLine = item as InspectMeths.Meth_BreakLine;
                                    //SaveBreakLineData((DataGridView)sp_can.Panel1.Controls[0], meth_BreakLine);
                                }
                                //else if (item is InspectMeths.Meth_DefectBreak)
                                //{
                                //    InspectMeths.Meth_DefectBreak meth = item as InspectMeths.Meth_DefectBreak;
                                //    SaveDefectBreakData((DataGridView)sp_can.Panel1.Controls[0], meth);
                                //}
                                //else if (item is InspectMeths.Meth_CrystalMore)
                                //{
                                //    InspectMeths.Meth_CrystalMore meth_CrystalMore = item as InspectMeths.Meth_CrystalMore;
                                //    SaveCrystalMoreData((DataGridView)sp_can.Panel1.Controls[0], meth_CrystalMore);
                                //}
                                //else if (item is InspectMeths.Meth_Threshold)
                                //{
                                //InspectMeths.Meth_Threshold meth_Threshold = item as InspectMeths.Meth_Threshold;
                                //SaveThresholdData((DataGridView)sp_can.Panel1.Controls[0], meth_Threshold);
                                //
                                //else if (item is InspectMeths.Meth_RegionComplete)
                                //{
                                //    InspectMeths.Meth_RegionComplete meth_RegionComplete = item as InspectMeths.Meth_RegionComplete;
                                //    SaveRegionCompleteData((DataGridView)sp_can.Panel1.Controls[0], meth_RegionComplete);
                                //}
                                //else if (item is InspectMeths.Meth_AreaClosure)
                                //{
                                //    InspectMeths.Meth_AreaClosure meth = item as InspectMeths.Meth_AreaClosure;
                                //    SaveAreaClosurehData((DataGridView)sp_can.Panel1.Controls[0], meth);
                                //}
                                //else if (item is InspectMeths.Meth_CrystalLackOfThres)
                                //{
                                //    InspectMeths.Meth_CrystalLackOfThres meth_CrystalLackOfThres = item as InspectMeths.Meth_CrystalLackOfThres;
                                //    SaveCrystalLackOfThresData((DataGridView)sp_can.Panel1.Controls[0], meth_CrystalLackOfThres);
                                //}
                                //else if (item is InspectMeths.Meth_ColorDiff)
                                //{
                                //    InspectMeths.Meth_ColorDiff meth_ColorDiff = item as InspectMeths.Meth_ColorDiff;
                                //    SaveColorDiffData((DataGridView)sp_can.Panel1.Controls[0], meth_ColorDiff);
                                //}
                                //else if (item is InspectMeths.Meth_LineThreshold)
                                //{
                                //    InspectMeths.Meth_LineThreshold meth_LineThreshold = item as InspectMeths.Meth_LineThreshold;
                                //    SaveLineThresholdData((DataGridView)sp_can.Panel1.Controls[0], meth_LineThreshold);
                                //}
                                //else if (item is InspectMeths.Meth_EdgeSize)
                                //{
                                //    InspectMeths.Meth_EdgeSize meth_EdgeSize = item as InspectMeths.Meth_EdgeSize;
                                //    SaveEdgeSizeData((DataGridView)sp_can.Panel1.Controls[0], meth_EdgeSize);
                                //}
                                //else if (item is InspectMeths.Meth_CircleRing)
                                //{
                                //    InspectMeths.Meth_CircleRing meth_CircleRing = item as InspectMeths.Meth_CircleRing;
                                //    SaveCircleRingData((DataGridView)sp_can.Panel1.Controls[0], meth_CircleRing);
                                //}
                                //else if (item is InspectMeths.Meth_CryCrack)
                                //{
                                //    InspectMeths.Meth_CryCrack meth_CryCrack = item as InspectMeths.Meth_CryCrack;
                                //    SaveCryCrackData((DataGridView)sp_can.Panel1.Controls[0], meth_CryCrack);
                                //}
                                //else if (item is InspectMeths.Meth_Measure)
                                //{
                                //    InspectMeths.Meth_Measure meth_Measure = item as InspectMeths.Meth_Measure;
                                //    SaveMeasureData((DataGridView)sp_can.Panel1.Controls[0], meth_Measure);
                                //}
                                //else if (item is InspectMeths.Meth_FitLC)
                                //{
                                //    InspectMeths.Meth_FitLC meth_FitLC = item as InspectMeths.Meth_FitLC;
                                //    SaveFicLCMeasureData((DataGridView)sp_can.Panel1.Controls[0], meth_FitLC);
                                //}
                                else if (item is InspectMeths.Meth_ChipOffset)
                                {
                                    InspectMeths.Meth_ChipOffset meth = item as InspectMeths.Meth_ChipOffset;
                                    SaveChipOffsetData((DataGridView)sp_can.Panel1.Controls[0], meth);
                                }
                                //else if (item is InspectMeths.Meth_DeepDefectCheck)
                                //{
                                //    InspectMeths.Meth_DeepDefectCheck meth = item as InspectMeths.Meth_DeepDefectCheck;
                                //    SaveDeepDefectCheckData((DataGridView)sp_can.Panel1.Controls[0], meth);
                                //}
                                //else if (item is InspectMeths.Meth_MarginCheck)
                                //{
                                //    InspectMeths.Meth_MarginCheck meth = item as InspectMeths.Meth_MarginCheck;
                                //    SaveMarginCheckData((DataGridView)sp_can.Panel1.Controls[0], meth);
                                //}
                                //else if (item is InspectMeths.Meth_Grainoutbursh)
                                //{
                                //    InspectMeths.Meth_Grainoutbursh meth_Grainoutbursh = item as InspectMeths.Meth_Grainoutbursh;
                                //    SaveGrainoutburshData((DataGridView)sp_can.Panel1.Controls[0], meth_Grainoutbursh);
                                //}
                                //else if (item is InspectMeths.Meth_Roughness)
                                //{
                                //    InspectMeths.Meth_Roughness meth_Roughness = item as InspectMeths.Meth_Roughness;
                                //    SaveRoughnessData((DataGridView)sp_can.Panel1.Controls[0], meth_Roughness);
                                //}
                                //else if(item is InspectMeths.Meth_AfterTheSplitCutPath)
                                //                  {
                                //                      InspectMeths.Meth_AfterTheSplitCutPath meth_AfterTheSplitCutPath = item as InspectMeths.Meth_AfterTheSplitCutPath;
                                //                      SaveAfterTheSplitCutPathData((DataGridView)sp_can.Panel1.Controls[0], meth_AfterTheSplitCutPath);
                                //                  }
                            }
                        }
                    }
                }
              
                
            }
        }
        //private void SaveAreaClosurehData(DataGridView dataGridView, InspectMeths.Meth_AreaClosure meth)
        //{
        //    bool Flag;
        //    for (int i = 0; i < dataGridView.Rows.Count; i++)
        //    {
        //        if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == AreaClosureAnalyzeType.区域异常个数.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth.judgeParam.JudgeMode = Flag ? meth.judgeParam.JudgeMode | (0x01) : meth.judgeParam.JudgeMode & (0x3FFFFE);
        //            meth.judgeParam.BreakRegionNumMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth.judgeParam.BreakRegionNumMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);

        //        }
        //        else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == AreaClosureAnalyzeType.区域断开总长度.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth.judgeParam.JudgeMode = Flag ? meth.judgeParam.JudgeMode | (0x02) : meth.judgeParam.JudgeMode & (0x3FFFFD);
        //            meth.judgeParam.BreakRegionLengthMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth.judgeParam.BreakRegionLengthMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //        }
        //        else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == AreaClosureAnalyzeType.区域最大断开长度.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth.judgeParam.JudgeMode = Flag ? meth.judgeParam.JudgeMode | (0x04) : meth.judgeParam.JudgeMode & (0x3FFFFB);
        //            meth.judgeParam.BreakRegionLengthMaxMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth.judgeParam.BreakRegionLengthMaxMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //        }
        //    }
        //}
        //private void SaveRoughnessData(DataGridView dataGridView, InspectMeths.Meth_Roughness meth)
        //{
        //    bool Flag;
        //    for (int i = 0; i < dataGridView.Rows.Count; i++)
        //    {
        //        if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == MethRoughnessAnalyzeType.瑕疵数目.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth.judgeParam.JudgeMode = Flag ? meth.judgeParam.JudgeMode | (0x01) : meth.judgeParam.JudgeMode & (0x3FFFFE);
        //            meth.judgeParam.DefectNumMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth.judgeParam.DefectNumMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //        }
        //        else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == MethRoughnessAnalyzeType.瑕疵密集度.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth.judgeParam.JudgeMode = Flag ? meth.judgeParam.JudgeMode | (0x02) : meth.judgeParam.JudgeMode & (0x3FFFFD);
        //            meth.judgeParam.DefectCompactnessMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth.judgeParam.DefectCompactnessMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //        }
        //    }
        //}
       
        private void SaveChipOffsetData(DataGridView dataGridView, InspectMeths.Meth_ChipOffset meth)
        {
            bool Flag;
            for (int i = 0; i < dataGridView.Rows.Count; i++)
            {
                if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == ChipOffsetAnalyzeType.行偏移.ToString())
                {
                    Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
                    meth.judgeParam.JudgeMode = Flag ? meth.judgeParam.JudgeMode | (0x01) : meth.judgeParam.JudgeMode & (0x3FFFFE);
                    meth.judgeParam.DefectRowOffsetMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
                    meth.judgeParam.DefectRowOffsetMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
                }
                else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == ChipOffsetAnalyzeType.列偏移.ToString())
                {
                    Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
                    meth.judgeParam.JudgeMode = Flag ? meth.judgeParam.JudgeMode | (0x02) : meth.judgeParam.JudgeMode & (0x3FFFFD);
                    meth.judgeParam.DefectColOffsetMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
                    meth.judgeParam.DefectColOffsetMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
                }
                else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == ChipOffsetAnalyzeType.角度偏移_相对于模板.ToString())
                {
                    Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
                    meth.judgeParam.JudgeMode = Flag ? meth.judgeParam.JudgeMode | (0x04) : meth.judgeParam.JudgeMode & (0x3FFFFB);
                    meth.judgeParam.DefectColOffsetMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
                    meth.judgeParam.DefectColOffsetMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
                }
                else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == ChipOffsetAnalyzeType.角度偏移值_相对于图片晶体均值.ToString())
                {
                    Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
                    meth.judgeParam.JudgeMode = Flag ? meth.judgeParam.JudgeMode | (0x08) : meth.judgeParam.JudgeMode & (0x3FFFF7);
                    meth.judgeParam.DefectColOffsetMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
                    meth.judgeParam.DefectColOffsetMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
                }
            }
        }
        //private void SaveBreakLineData(DataGridView dataGridView, InspectMeths.Meth_BreakLine meth_BreakLine)
        //{
        //    bool Flag;
        //    for (int i = 0; i < dataGridView.Rows.Count; i++)
        //    {
        //        if (dataGridView.Rows[i].Cells["tips"].Value.ToString()== BreakLineAnalyzeType.断线百分比长度.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth_BreakLine.judgeParam.JudgeMode = Flag ? meth_BreakLine.judgeParam.JudgeMode | (0x01) : meth_BreakLine.judgeParam.JudgeMode & (0x3FFFFE);
        //            meth_BreakLine.judgeParam.LineLengthMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth_BreakLine.judgeParam.LineLengthMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //        }
        //        else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == BreakLineAnalyzeType.断线个数.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth_BreakLine.judgeParam.JudgeMode = Flag ? meth_BreakLine.judgeParam.JudgeMode | (0x02) : meth_BreakLine.judgeParam.JudgeMode & (0x3FFFFD);
        //            meth_BreakLine.judgeParam.LineBreakPointNumMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth_BreakLine.judgeParam.LineBreakPointNumMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //        }
        //        else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == BreakLineAnalyzeType.总断线长度.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth_BreakLine.judgeParam.JudgeMode = Flag ? meth_BreakLine.judgeParam.JudgeMode | (0x04) : meth_BreakLine.judgeParam.JudgeMode & (0x3FFFFB);
        //            meth_BreakLine.judgeParam.BreakLengthMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth_BreakLine.judgeParam.BreakLengthMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //        }
        //        else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == BreakLineAnalyzeType.最长断线长度.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth_BreakLine.judgeParam.JudgeMode = Flag ? meth_BreakLine.judgeParam.JudgeMode | (0x08) : meth_BreakLine.judgeParam.JudgeMode & (0x3FFFF7);
        //            meth_BreakLine.judgeParam.MaxBreakLengthMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth_BreakLine.judgeParam.MaxBreakLengthMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //        }
        //    }
        //}

        //private void SaveDefectBreakData(DataGridView dataGridView, InspectMeths.Meth_DefectBreak meth)
        //{
        //    bool Flag;
        //    for (int i = 0; i < dataGridView.Rows.Count; i++)
        //    {
        //        if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == DefectBreakAnalyzeType.断开个数.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth.judgeParam.JudgeMode = Flag ? meth.judgeParam.JudgeMode | (0x01) : meth.judgeParam.JudgeMode & (0x3FFFFE);
        //            meth.judgeParam.LineBreakPointNumMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth.judgeParam.LineBreakPointNumMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //        }
        //        else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == DefectBreakAnalyzeType.总断开长度.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth.judgeParam.JudgeMode = Flag ? meth.judgeParam.JudgeMode | (0x02) : meth.judgeParam.JudgeMode & (0x3FFFFD);
        //            meth.judgeParam.BreakLengthMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth.judgeParam.BreakLengthMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //        }
        //        else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == DefectBreakAnalyzeType.最长断开长度.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth.judgeParam.JudgeMode = Flag ? meth.judgeParam.JudgeMode | (0x04) : meth.judgeParam.JudgeMode & (0x3FFFFB);
        //            meth.judgeParam.MaxBreakLengthMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth.judgeParam.MaxBreakLengthMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //        }
              
        //    }
        //}

        //private void SaveCrystalMoreData(DataGridView dataGridView, InspectMeths.Meth_CrystalMore meth_CrystalMore)
        //{
        //    bool Flag;
        //    for (int i = 0; i < dataGridView.Rows.Count; i++)
        //    {
        //        if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == CryMoreAnalyzeType.多晶高度.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth_CrystalMore.judgeParam.JudgeMode = Flag ? meth_CrystalMore.judgeParam.JudgeMode | (0x01) : meth_CrystalMore.judgeParam.JudgeMode & (0x3FFFFE);
        //            meth_CrystalMore.judgeParam.CryMoreHeightLengthMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth_CrystalMore.judgeParam.CryMoreHeightLengthMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);

        //        }
        //        else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == CryMoreAnalyzeType.多晶宽度.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth_CrystalMore.judgeParam.JudgeMode = Flag ? meth_CrystalMore.judgeParam.JudgeMode | (0x02) : meth_CrystalMore.judgeParam.JudgeMode & (0x3FFFFD);
        //            meth_CrystalMore.judgeParam.CryMoreWidthLengthMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth_CrystalMore.judgeParam.CryMoreWidthLengthMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //        }
        //    }
        //}
        //private void SaveThresholdData(DataGridView dataGridView, InspectMeths.Meth_Threshold meth_Threshold)
        //{
        //    //bool Flag;
        //    //for (int i = 0; i < dataGridView.Rows.Count; i++)
        //    //{
        //    //    if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == ThresholdAnalyzeType.瑕疵滤除大小.ToString())
        //    //    {
        //    //        Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //    //        meth_Threshold.judgeParam.JudgeMode = Flag ? meth_Threshold.judgeParam.JudgeMode | (0x01) : meth_Threshold.judgeParam.JudgeMode & (0x3FFFFE);
        //    //        meth_Threshold.judgeParam.DefectFilterSizeMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //    //        meth_Threshold.judgeParam.DefectFilterSizeMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);

        //    //    }
        //    //    else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == ThresholdAnalyzeType.长度滤除大小.ToString())
        //    //    {
        //    //        Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //    //        meth_Threshold.judgeParam.JudgeMode = Flag ? meth_Threshold.judgeParam.JudgeMode | (0x02) : meth_Threshold.judgeParam.JudgeMode & (0x3FFFFD);
        //    //        meth_Threshold.judgeParam.DefectStandLengthMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //    //        meth_Threshold.judgeParam.DefectStandLengthMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //    //    }
        //    //    else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == ThresholdAnalyzeType.瑕疵大小.ToString())
        //    //    {
        //    //        Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //    //        meth_Threshold.judgeParam.JudgeMode = Flag ? meth_Threshold.judgeParam.JudgeMode | (0x04) : meth_Threshold.judgeParam.JudgeMode & (0x3FFFFB);
        //    //        meth_Threshold.judgeParam.DefectMinSize = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //    //        meth_Threshold.judgeParam.DefectMaxSize = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //    //    }
        //    //    else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == ThresholdAnalyzeType.瑕疵比例大小.ToString())
        //    //    {
        //    //        Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //    //        meth_Threshold.judgeParam.JudgeMode = Flag ? meth_Threshold.judgeParam.JudgeMode | (0x08) : meth_Threshold.judgeParam.JudgeMode & (0x3FFFF7);
        //    //        meth_Threshold.judgeParam.DefectRatioMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //    //        meth_Threshold.judgeParam.DefectRatioMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //    //    }
        //    //    else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == ThresholdAnalyzeType.瑕疵数目.ToString())
        //    //    {
        //    //        Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //    //        meth_Threshold.judgeParam.JudgeMode = Flag ? meth_Threshold.judgeParam.JudgeMode | (0x10) : meth_Threshold.judgeParam.JudgeMode & (0x3FFFEF);
        //    //        meth_Threshold.judgeParam.DefectNumMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //    //        meth_Threshold.judgeParam.DefectNumMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //    //    }
        //    //    else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == ThresholdAnalyzeType.瑕疵长度异常数目.ToString())
        //    //    {
        //    //        Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //    //        meth_Threshold.judgeParam.JudgeMode = Flag ? meth_Threshold.judgeParam.JudgeMode | (0x20) : meth_Threshold.judgeParam.JudgeMode & (0x3FFFDF);
        //    //        meth_Threshold.judgeParam.DefectLengthNumMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //    //        meth_Threshold.judgeParam.DefectLengthNumMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //    //    }
        //    //    else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == ThresholdAnalyzeType.瑕疵长度严重异常.ToString())
        //    //    {
        //    //        Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //    //        meth_Threshold.judgeParam.JudgeMode = Flag ? meth_Threshold.judgeParam.JudgeMode | (0x40) : meth_Threshold.judgeParam.JudgeMode & (0x3FFFBF);
        //    //        meth_Threshold.judgeParam.DefectSeriousLengthMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //    //        meth_Threshold.judgeParam.DefectSeriousLengthMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //    //    }
        //    //    else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == ThresholdAnalyzeType.瑕疵最小圆度范围.ToString())
        //    //    {
        //    //        Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //    //        meth_Threshold.judgeParam.JudgeMode = Flag ? meth_Threshold.judgeParam.JudgeMode | (0x80) : meth_Threshold.judgeParam.JudgeMode & (0x3FFF7F);
        //    //        meth_Threshold.judgeParam.DefectCircularityMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //    //        meth_Threshold.judgeParam.DefectCircularityMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //    //    }
        //    //    else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == ThresholdAnalyzeType.瑕疵最多空洞数范围.ToString())
        //    //    {
        //    //        Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //    //        meth_Threshold.judgeParam.JudgeMode = Flag ? meth_Threshold.judgeParam.JudgeMode | (0x100) : meth_Threshold.judgeParam.JudgeMode & (0x3FFEFF);
        //    //        meth_Threshold.judgeParam.DefectHoleNumMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //    //        meth_Threshold.judgeParam.DefectHoleNumMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
                  
        //    //    }
        //    //    else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == ThresholdAnalyzeType.瑕疵密集占比范围.ToString())
        //    //    {
        //    //        Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //    //        meth_Threshold.judgeParam.JudgeMode = Flag ? meth_Threshold.judgeParam.JudgeMode | (0x200) : meth_Threshold.judgeParam.JudgeMode & (0x3FFDFF);
        //    //        meth_Threshold.judgeParam.DefectSkeRationMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //    //        meth_Threshold.judgeParam.DefectSkeRationMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //    //    }
        //    //    else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == ThresholdAnalyzeType.瑕疵外接矩形宽.ToString())
        //    //    {
        //    //        Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //    //        meth_Threshold.judgeParam.JudgeMode = Flag ? meth_Threshold.judgeParam.JudgeMode | (0x400) : meth_Threshold.judgeParam.JudgeMode & (0x3FFBFF);
        //    //        meth_Threshold.judgeParam.RectangleWMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //    //        meth_Threshold.judgeParam.RectangleWMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //    //    }
        //    //    else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == ThresholdAnalyzeType.瑕疵外接矩形高.ToString())
        //    //    {
        //    //        Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //    //        meth_Threshold.judgeParam.JudgeMode = Flag ? meth_Threshold.judgeParam.JudgeMode | (0x800) : meth_Threshold.judgeParam.JudgeMode & (0x3FF7FF);
        //    //        meth_Threshold.judgeParam.RectangleHMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //    //        meth_Threshold.judgeParam.RectangleHMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //    //    }
        //    //    else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == ThresholdAnalyzeType.瑕疵长宽比例.ToString())
        //    //    {
        //    //        Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //    //        meth_Threshold.judgeParam.JudgeMode = Flag ? meth_Threshold.judgeParam.JudgeMode | (0x2000) : meth_Threshold.judgeParam.JudgeMode & (0x3FDFFF);
        //    //        meth_Threshold.judgeParam.DefectHWRationMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //    //        meth_Threshold.judgeParam.DefectHWRationMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //    //    }
        //    //    else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == ThresholdAnalyzeType.瑕疵空洞数滤除数目.ToString())
        //    //    {
        //    //        Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //    //        meth_Threshold.judgeParam.JudgeMode = Flag ? meth_Threshold.judgeParam.JudgeMode | (0x1000) : meth_Threshold.judgeParam.JudgeMode & (0x3FEFFF);
        //    //        meth_Threshold.judgeParam.DefectFilterHoleNumMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //    //        meth_Threshold.judgeParam.DefectFilterHoleNumMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //    //    }
        //    //}
        //}
        //private void SaveRegionCompleteData(DataGridView dataGridView, InspectMeths.Meth_RegionComplete meth_RegionComplete)
        //{
        //    bool Flag;
        //    for (int i = 0; i < dataGridView.Rows.Count; i++)
        //    {
        //        if (dataGridView.Rows[i].Cells["tips"].Value.ToString() ==RegionCompleteAnalyzeType.区域数目.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth_RegionComplete.judgeParam.JudgeMode = Flag ? meth_RegionComplete.judgeParam.JudgeMode | (0x01) : meth_RegionComplete.judgeParam.JudgeMode & (0x3FFFFE);
        //            meth_RegionComplete.judgeParam.AreaNumMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth_RegionComplete.judgeParam.AreaNumMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);

        //        }
        //        else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == RegionCompleteAnalyzeType.区域面积.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth_RegionComplete.judgeParam.JudgeMode = Flag ? meth_RegionComplete.judgeParam.JudgeMode | (0x02) : meth_RegionComplete.judgeParam.JudgeMode & (0x3FFFFD);
        //            meth_RegionComplete.judgeParam.AreaMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth_RegionComplete.judgeParam.AreaMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //        }
        //        else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == RegionCompleteAnalyzeType.区域面积比例.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth_RegionComplete.judgeParam.JudgeMode = Flag ? meth_RegionComplete.judgeParam.JudgeMode | (0x04) : meth_RegionComplete.judgeParam.JudgeMode & (0x3FFFFB);
        //            meth_RegionComplete.judgeParam.AreaRationMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth_RegionComplete.judgeParam.AreaRationMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //        }
        //    }
        //}
        //private void SaveCrystalLackOfThresData(DataGridView dataGridView, InspectMeths.Meth_CrystalLackOfThres meth_CrystalLackOfThres)
        //{
        //    bool Flag;
        //    for (int i = 0; i < dataGridView.Rows.Count; i++)
        //    {
        //        if (dataGridView.Rows[i].Cells["tips"].Value.ToString() ==CrystalLackOfAnalyzeType .磊缺大小.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth_CrystalLackOfThres.judgeParam.JudgeMode = Flag ? meth_CrystalLackOfThres.judgeParam.JudgeMode | (0x01) : meth_CrystalLackOfThres.judgeParam.JudgeMode & (0x3FFFFE);
        //            meth_CrystalLackOfThres.judgeParam.CrystalLackOfAreaMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth_CrystalLackOfThres.judgeParam.CrystalLackOfAreaMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);

        //        }
        //        else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == CrystalLackOfAnalyzeType.磊缺数目.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth_CrystalLackOfThres.judgeParam.JudgeMode = Flag ? meth_CrystalLackOfThres.judgeParam.JudgeMode | (0x02) : meth_CrystalLackOfThres.judgeParam.JudgeMode & (0x3FFFFD);
        //            meth_CrystalLackOfThres.judgeParam.CrystalLackOfNumMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth_CrystalLackOfThres.judgeParam.CrystalLackOfNumMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //        }
        //    }
        //}
        //private void SaveColorDiffData(DataGridView dataGridView, InspectMeths.Meth_ColorDiff meth_ColorDiff)
        //{
        //    bool Flag;
        //    for (int i = 0; i < dataGridView.Rows.Count; i++)
        //    {
        //        if (dataGridView.Rows[i].Cells["tips"].Value.ToString() ==ColorDiffAnalyzeType. 瑕疵滤除大小.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth_ColorDiff.judgeParam.JudgeMode = Flag ? meth_ColorDiff.judgeParam.JudgeMode | (0x01) : meth_ColorDiff.judgeParam.JudgeMode & (0x3FFFFE);
        //            meth_ColorDiff.judgeParam.DefectFilterSizeMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth_ColorDiff.judgeParam.DefectFilterSizeMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);

        //        }
        //        else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == ColorDiffAnalyzeType.瑕疵大小.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth_ColorDiff.judgeParam.JudgeMode = Flag ? meth_ColorDiff.judgeParam.JudgeMode | (0x04) : meth_ColorDiff.judgeParam.JudgeMode & (0x3FFFFB);
        //            meth_ColorDiff.judgeParam.DefectMinSize = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth_ColorDiff.judgeParam.DefectMaxSize = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //        }
        //        else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == ColorDiffAnalyzeType.瑕疵比例大小.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth_ColorDiff.judgeParam.JudgeMode = Flag ? meth_ColorDiff.judgeParam.JudgeMode | (0x08) : meth_ColorDiff.judgeParam.JudgeMode & (0x3FFFF7);
        //            meth_ColorDiff.judgeParam.DefectRatioMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth_ColorDiff.judgeParam.DefectRatioMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //        }
        //        else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == ColorDiffAnalyzeType.瑕疵数目.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth_ColorDiff.judgeParam.JudgeMode = Flag ? meth_ColorDiff.judgeParam.JudgeMode | (0x10) : meth_ColorDiff.judgeParam.JudgeMode & (0x3FFFEF);
        //            meth_ColorDiff.judgeParam.DefectNumMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth_ColorDiff.judgeParam.DefectNumMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //        }
        //    }
        //}
        //private void SaveLineThresholdData(DataGridView dataGridView, InspectMeths.Meth_LineThreshold meth)
        //{
        //    bool Flag;
        //    for (int i = 0; i < dataGridView.Rows.Count; i++)
        //    {
        //        if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == LineThresholdAnalyzeType.瑕疵滤除大小.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth.judgeParam.JudgeMode = Flag ? meth.judgeParam.JudgeMode | (0x01) : meth.judgeParam.JudgeMode & (0x3FFFFE);
        //            meth.judgeParam.DefectFilterSizeMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth.judgeParam.DefectFilterSizeMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);

        //        }
        //        else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == LineThresholdAnalyzeType.长度滤除大小.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth.judgeParam.JudgeMode = Flag ? meth.judgeParam.JudgeMode | (0x02) : meth.judgeParam.JudgeMode & (0x3FFFFD);
        //            meth.judgeParam.DefectStandLengthMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth.judgeParam.DefectStandLengthMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //        }
        //        else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == LineThresholdAnalyzeType.瑕疵大小.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth.judgeParam.JudgeMode = Flag ? meth.judgeParam.JudgeMode | (0x04) : meth.judgeParam.JudgeMode & (0x3FFFFB);
        //            meth.judgeParam.DefectMinSize = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth.judgeParam.DefectMaxSize = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //        }
        //        else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == LineThresholdAnalyzeType.瑕疵比例大小.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth.judgeParam.JudgeMode = Flag ? meth.judgeParam.JudgeMode | (0x08) : meth.judgeParam.JudgeMode & (0x3FFFF7);
        //            meth.judgeParam.DefectRatioMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth.judgeParam.DefectRatioMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //        }
        //        else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == LineThresholdAnalyzeType.瑕疵数目.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth.judgeParam.JudgeMode = Flag ? meth.judgeParam.JudgeMode | (0x10) : meth.judgeParam.JudgeMode & (0x3FFFEF);
        //            meth.judgeParam.DefectNumMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth.judgeParam.DefectNumMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //        }
        //        else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == LineThresholdAnalyzeType.瑕疵长度异常数目.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth.judgeParam.JudgeMode = Flag ? meth.judgeParam.JudgeMode | (0x20) : meth.judgeParam.JudgeMode & (0x3FFFDF);
        //            meth.judgeParam.DefectLengthNumMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth.judgeParam.DefectLengthNumMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //        }
        //        else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == LineThresholdAnalyzeType.瑕疵长度严重异常.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth.judgeParam.JudgeMode = Flag ? meth.judgeParam.JudgeMode | (0x40) : meth.judgeParam.JudgeMode & (0x3FFFBF);
        //            meth.judgeParam.DefectSeriousLengthMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth.judgeParam.DefectSeriousLengthMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //        }
        //        else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == LineThresholdAnalyzeType.瑕疵最小圆度范围.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth.judgeParam.JudgeMode = Flag ? meth.judgeParam.JudgeMode | (0x80) : meth.judgeParam.JudgeMode & (0x3FFF7F);
        //            meth.judgeParam.DefectCircularityMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth.judgeParam.DefectCircularityMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //        }
        //        else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == LineThresholdAnalyzeType.瑕疵最多空洞数范围.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth.judgeParam.JudgeMode = Flag ? meth.judgeParam.JudgeMode | (0x100) : meth.judgeParam.JudgeMode & (0x3FFEFF);
        //            meth.judgeParam.DefectHoleNumMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth.judgeParam.DefectHoleNumMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);

        //        }
        //        else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == LineThresholdAnalyzeType .瑕疵密集占比范围.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth.judgeParam.JudgeMode = Flag ? meth.judgeParam.JudgeMode | (0x200) : meth  .judgeParam.JudgeMode & (0x3FFDFF);
        //            meth.judgeParam.DefectSkeRationMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth.judgeParam.DefectSkeRationMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //        }
        //    }
        //}

        //private void SaveEdgeSizeData(DataGridView dataGridView, InspectMeths.Meth_EdgeSize meth_EdgeSize)
        //{
        //    bool Flag;
        //    for (int i = 0; i < dataGridView.Rows.Count; i++)
        //    {
        //        if (dataGridView.Rows[i].Cells["tips"].Value.ToString() ==EdgeSizeAnalyzeType.边缘距离比例.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth_EdgeSize.judgeParam.JudgeMode = Flag ? meth_EdgeSize.judgeParam.JudgeMode | (0x01) : meth_EdgeSize.judgeParam.JudgeMode & (0x3FFFFE);
        //            meth_EdgeSize.judgeParam.EdgeDistRatoiSizeMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth_EdgeSize.judgeParam.EdgeDistRatoiSizeMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);

        //        }
               
        //    }
        //}
        //private void SaveCircleRingData(DataGridView dataGridView, InspectMeths.Meth_CircleRing meth_CircleRing)
        //{
        //    bool Flag;
        //    for (int i = 0; i < dataGridView.Rows.Count; i++)
        //    {
        //        if (dataGridView.Rows[i].Cells["tips"].Value.ToString() ==CircleRingAnalyzeType.环大小.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth_CircleRing.judgeParam.JudgeMode = Flag ? meth_CircleRing.judgeParam.JudgeMode | (0x01) : meth_CircleRing.judgeParam.JudgeMode & (0x3FFFFE);
        //            meth_CircleRing.judgeParam.CircleRingSizeMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth_CircleRing.judgeParam.CircleRingSizeMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);

        //        }
        //        else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == CircleRingAnalyzeType .环长度.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth_CircleRing.judgeParam.JudgeMode = Flag ? meth_CircleRing.judgeParam.JudgeMode | (0x02) : meth_CircleRing.judgeParam.JudgeMode & (0x3FFFFD);
        //            meth_CircleRing.judgeParam.LineLengthMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth_CircleRing.judgeParam.LineLengthMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //        }
        //        else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == CircleRingAnalyzeType. 环断开数.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth_CircleRing.judgeParam.JudgeMode = Flag ? meth_CircleRing.judgeParam.JudgeMode | (0x04) : meth_CircleRing.judgeParam.JudgeMode & (0x3FFFFB);
        //            meth_CircleRing.judgeParam.LineBreakPointNumMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth_CircleRing.judgeParam.LineBreakPointNumMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //        }
        //    }
        //}
        //private void SaveCryCrackData(DataGridView dataGridView, InspectMeths.Meth_CryCrack meth_CryCrack)
        //{
        //    bool Flag;
        //    for (int i = 0; i < dataGridView.Rows.Count; i++)
        //    {
        //        if (dataGridView.Rows[i].Cells["tips"].Value.ToString() ==CryCrackAnalyzeType .崩断数.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth_CryCrack.judgeParam.JudgeMode = Flag ? meth_CryCrack.judgeParam.JudgeMode | (0x01) : meth_CryCrack.judgeParam.JudgeMode & (0x3FFFFE);
        //            meth_CryCrack.judgeParam.CrackNumMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth_CryCrack.judgeParam.CrackNumMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);

        //        }
        //        else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == CryCrackAnalyzeType.崩边面积.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth_CryCrack.judgeParam.JudgeMode = Flag ? meth_CryCrack.judgeParam.JudgeMode | (0x02) : meth_CryCrack.judgeParam.JudgeMode & (0x3FFFFD);
        //            meth_CryCrack.judgeParam.CrackAreaMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth_CryCrack.judgeParam.CrackAreaMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //        }
              
        //    }
        //}
     
        //private void SaveMeasureData(DataGridView dataGridView, InspectMeths.Meth_Measure meth_Measure)
        //{
        //    bool Flag;
        //    for (int i = 0; i < dataGridView.Rows.Count; i++)
        //    {
        //        if (dataGridView.Rows[i].Cells["tips"].Value.ToString() ==MeasureAnalyzeType .测量长度.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth_Measure.judgeParam.JudgeMode = Flag ? meth_Measure.judgeParam.JudgeMode | (0x01) : meth_Measure.judgeParam.JudgeMode & (0x3FFFFE);
        //            meth_Measure.judgeParam.DistanceMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth_Measure.judgeParam.DistanceMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);

        //        }
        //    }
        //}

        //private void SaveFicLCMeasureData(DataGridView dataGridView, InspectMeths.Meth_FitLC meth_FitLC)
        //{
        //    bool Flag;
        //    for (int i = 0; i < dataGridView.Rows.Count; i++)
        //    {
        //        if (dataGridView.Rows[i].Cells["tips"].Value.ToString() ==FitLCMeasureAnalyzeType. 长度.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth_FitLC.judgeParam.JudgeMode = Flag ? meth_FitLC.judgeParam.JudgeMode | (0x01) : meth_FitLC.judgeParam.JudgeMode & (0x3FFFFE);
        //            meth_FitLC.judgeParam.DistanceMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth_FitLC.judgeParam.DistanceMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);

        //        }
               
        //    }
        //}

        //private void SaveDeepDefectCheckData(DataGridView dataGridView, InspectMeths.Meth_DeepDefectCheck meth)
        //{
        //    bool Flag;
        //    for (int i = 0; i < dataGridView.Rows.Count; i++)
        //    {
        //        if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == DeepDefectCheckAnalyzeType.检测瑕疵数目.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth.judgeParam.JudgeMode = Flag ? meth.judgeParam.JudgeMode | (0x01) : meth.judgeParam.JudgeMode & (0x3FFFFE);
        //            meth.judgeParam.DeepFindNumMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth.judgeParam.DeepFindNumMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);

        //        }
        //    }
        //}
        //private void SaveMarginCheckData(DataGridView dataGridView, InspectMeths.Meth_MarginCheck meth)
        //{
        //    bool Flag;
        //    for (int i = 0; i < dataGridView.Rows.Count; i++)
        //    {
        //        if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == MarginCheckAnalyzeType.边缘转折点数目.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth.judgeParam.JudgeMode = Flag ? meth.judgeParam.JudgeMode | (0x01) : meth.judgeParam.JudgeMode & (0x3FFFFE);
        //            meth.judgeParam.RotatePointMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth.judgeParam.RotatePointMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);

        //        }
        //        else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == MarginCheckAnalyzeType.边缘波动区域数目.ToString())
        //        {

        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth.judgeParam.JudgeMode = Flag ? meth.judgeParam.JudgeMode | (0x02) : meth.judgeParam.JudgeMode & (0x3FFFFD);
        //            meth.judgeParam.ErrorPointMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth.judgeParam.ErrorPointMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);

        //        }
        //        else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == MarginCheckAnalyzeType.边缘波动区域最大幅度.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth.judgeParam.JudgeMode = Flag ? meth.judgeParam.JudgeMode | (0x04) : meth.judgeParam.JudgeMode & (0x3FFFFB);
        //            meth.judgeParam.MaxDistanceDifMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth.judgeParam.MaxDistanceDifMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //        }
        //        else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == MarginCheckAnalyzeType.边缘波动区域最大长度.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth.judgeParam.JudgeMode = Flag ? meth.judgeParam.JudgeMode | (0x08) : meth.judgeParam.JudgeMode & (0x3FFFF7);
        //            meth.judgeParam.ErrorAreaLenthMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth.judgeParam.ErrorAreaLenthMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //        }
        //    }
        //}

        //private void SaveGrainoutburshData(DataGridView dataGridView, InspectMeths.Meth_Grainoutbursh meth_Scratch)
        //{
        //    bool Flag;
        //    for (int i = 0; i < dataGridView.Rows.Count; i++)
        //    {
        //        if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == Grainoutburst.瑕疵滤除大小.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth_Scratch.judgeParam.JudgeMode = Flag ? meth_Scratch.judgeParam.JudgeMode | (0x01) : meth_Scratch.judgeParam.JudgeMode & (0x3FFFFE);
        //            meth_Scratch.judgeParam.DefectFilterSizeMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth_Scratch.judgeParam.DefectFilterSizeMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //        }
        //        else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == Grainoutburst.瑕疵面积.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth_Scratch.judgeParam.JudgeMode = Flag ? meth_Scratch.judgeParam.JudgeMode | (0x02) : meth_Scratch.judgeParam.JudgeMode & (0x3FFFFD);
        //            meth_Scratch.judgeParam.DefectMinSize = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth_Scratch.judgeParam.DefectMaxSize = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //        }
        //        else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == Grainoutburst.瑕疵外接矩形长.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth_Scratch.judgeParam.JudgeMode = Flag ? meth_Scratch.judgeParam.JudgeMode | (0x04) : meth_Scratch.judgeParam.JudgeMode & (0x3FFFFB);
        //            meth_Scratch.judgeParam.RectangleWMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth_Scratch.judgeParam.RectangleWMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //        }
        //        else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == Grainoutburst.瑕疵外接矩形宽.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth_Scratch.judgeParam.JudgeMode = Flag ? meth_Scratch.judgeParam.JudgeMode | (0x08) : meth_Scratch.judgeParam.JudgeMode & (0x3FFFF7);
        //            meth_Scratch.judgeParam.RectangleHMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth_Scratch.judgeParam.RectangleHMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //        }

        //    }
        //}


        //private void SaveAfterTheSplitCutPathData(DataGridView dataGridView, InspectMeths.Meth_AfterTheSplitCutPath meth_AfterTheSplitCutPath)
        //{

        //    bool Flag;
        //    for (int i = 0; i < dataGridView.Rows.Count; i++)
        //    {
        //        if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == Grainoutburst.瑕疵滤除大小.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth_AfterTheSplitCutPath.judgeParam.JudgeMode = Flag ? meth_AfterTheSplitCutPath.judgeParam.JudgeMode | (0x01) : meth_AfterTheSplitCutPath.judgeParam.JudgeMode & (0x3FFFFE);
        //            meth_AfterTheSplitCutPath.judgeParam.DefectFilterSizeMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth_AfterTheSplitCutPath.judgeParam.DefectFilterSizeMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //        }
        //        else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == Grainoutburst.瑕疵面积.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth_AfterTheSplitCutPath.judgeParam.JudgeMode = Flag ? meth_AfterTheSplitCutPath.judgeParam.JudgeMode | (0x02) : meth_AfterTheSplitCutPath.judgeParam.JudgeMode & (0x3FFFFD);
        //            meth_AfterTheSplitCutPath.judgeParam.DefectMinSize = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth_AfterTheSplitCutPath.judgeParam.DefectMaxSize = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //        }
        //        else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == Grainoutburst.瑕疵外接矩形长.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth_AfterTheSplitCutPath.judgeParam.JudgeMode = Flag ? meth_AfterTheSplitCutPath.judgeParam.JudgeMode | (0x04) : meth_AfterTheSplitCutPath.judgeParam.JudgeMode & (0x3FFFFB);
        //            meth_AfterTheSplitCutPath.judgeParam.RectangleWMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth_AfterTheSplitCutPath.judgeParam.RectangleWMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //        }
        //        else if (dataGridView.Rows[i].Cells["tips"].Value.ToString() == Grainoutburst.瑕疵外接矩形宽.ToString())
        //        {
        //            Flag = (bool)dataGridView.Rows[i].Cells["use"].Value;
        //            meth_AfterTheSplitCutPath.judgeParam.JudgeMode = Flag ? meth_AfterTheSplitCutPath.judgeParam.JudgeMode | (0x08) : meth_AfterTheSplitCutPath.judgeParam.JudgeMode & (0x3FFFF7);
        //            meth_AfterTheSplitCutPath.judgeParam.RectangleHMin = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMin"].Value);
        //            meth_AfterTheSplitCutPath.judgeParam.RectangleHMax = Convert.ToDouble(dataGridView.Rows[i].Cells["paramMax"].Value);
        //        }


        //    }
        //}
        #endregion
        private void btn_setSameParam_Click(object sender, EventArgs e)
        {
            if (tbc_meths.SelectedIndex != -1)
            {
                if (A_InspectMethUpdate!=null)
                {
                    A_InspectMethUpdate(GlobalCartoon, GlobalCartoon.InspectMeths[tbc_meths.SelectedIndex]);
                }
            }
        }
    }
   
}

