using InspectionSystem.MatchMeths;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HalconDotNet;

namespace InspectionSystem.InspectParamForm
{
    public partial class FormMatchInspectParam : UserControl
    {
        public FormMatchInspectParam(MatchItem matchParam)
        {
            InitializeComponent();
            globalMatchItem = matchParam;
            globalMatchParam = matchParam.GetMatchParam();
            string[] type = Enum.GetNames(typeof(InspectionSystem.ImageType));
            cbx_imgChannel.DataSource = type;
            Path = matchParam.matchParamDir;
            LoadParam();
        }
        MatchItemParam globalMatchParam;
        MatchItem globalMatchItem;
        string Path;
        private void LoadParam()
        {
            cbx_use.Checked = globalMatchParam.IsUse;
      

            txt_matchExtendAngle.Text = globalMatchParam.AngleExtentRad.ToString();
            txt_matchStartAngle.Text = globalMatchParam.AngleStartRad.ToString();


            ckb_useSmooth.Checked = globalMatchParam.UseMedian;
            nud_meanSize.Value = globalMatchParam.MedianSize;

            nud_meanNum.Value = globalMatchParam.ScaleMult;
            nud_add.Value = Convert.ToDecimal(globalMatchParam.ScaleAdd);
            cbx_useScaleImage.Checked = globalMatchParam.UseScaleImage;

            cbx_enableGauss.Checked = globalMatchParam.UseGauss;
            nud_gaussSize.Value = Convert.ToInt16(globalMatchParam.GaussSize);

            cbx_enableEmphasize.Checked = globalMatchParam.UseEmphasize;
            nud_emphasizeArea.Value = Convert.ToInt16(globalMatchParam.EmphasizeArea);
            nud_emphasizeFactor.Value = Convert.ToInt16(globalMatchParam.EmphasizeFactor);

            cbx_autoNumLevels.Checked = globalMatchParam.UseAutoFindNumlevels;

            txt_matchLevels.Text = globalMatchParam.NumLevels.ToString();
            txt_mathLevelMax.Text = globalMatchParam.NumLevelMax.ToString();
            txt_matchNum.Text = globalMatchParam.NumMatches.ToString();
            txt_matchOverlap.Text = globalMatchParam.MaxOverlap.ToString();
            nud_matchScore.Value = (decimal)globalMatchParam.ScoreThd;
            txt_testGreediness.Text = globalMatchParam.Greedneiss.ToString();
            cbx_subpixel.SelectedItem = globalMatchParam.Subpixel;
          
            cbx_ScoreFilter.Checked = globalMatchParam.UseScoreFilter;
            nud_scoreFilterValue.Value = (decimal)globalMatchParam.ScoreFilterValue;

            nud_imageIndex.Value = globalMatchParam.ImageIndex;
            cbx_imgChannel.SelectedIndex = (int)globalMatchParam.ImageType;

            txt_RowRedundancy.Text = globalMatchParam.HeightRedundancy.ToString();
            txt_ColRedundancy.Text = globalMatchParam.WidthRedundancy.ToString();


            if (File.Exists(Path + "\\OriMatchImage.bmp"))
            {
                HObject img;
                HOperatorSet.ReadImage(out img, Path + "\\OriMatchImage.bmp");
                hWindow_main.DispImage(img);
                img.Dispose();
            }
            else if (File.Exists(Path + "\\" + globalMatchItem.Name + " OriMatchImage.bmp"))
            {
                HObject img;
                HOperatorSet.ReadImage(out img, Path + "\\" + globalMatchItem.Name + " OriMatchImage.bmp");
                hWindow_main.DispImage(img);
                img.Dispose();
            }

        }
        public void SaveParam()
        {
            globalMatchParam.UseMedian = ckb_useSmooth.Checked;
            globalMatchParam.MedianSize = Convert.ToInt16(nud_meanSize.Value);

            globalMatchParam.UseScaleImage = cbx_useScaleImage.Checked;
            globalMatchParam.ScaleMult = Convert.ToInt16(nud_meanNum.Value);
            globalMatchParam.ScaleAdd = Convert.ToDouble(nud_add.Value);
            globalMatchParam.UseAutoFindNumlevels = cbx_autoNumLevels.Checked;

            globalMatchParam.UseGauss = cbx_enableGauss.Checked;
            globalMatchParam.GaussSize = Convert.ToInt16(nud_gaussSize.Value);

            globalMatchParam.UseEmphasize = cbx_enableEmphasize.Checked;
            globalMatchParam.EmphasizeArea = Convert.ToInt16(nud_emphasizeArea.Value);
            globalMatchParam.EmphasizeFactor = Convert.ToInt16(nud_emphasizeFactor.Value);

            if (globalMatchParam.UseMedian || globalMatchParam.UseScaleImage || globalMatchParam.UseGauss || globalMatchParam.UseEmphasize)
            {
                globalMatchParam.StartDealFuction = true;
            }
            else
            {
                globalMatchParam.StartDealFuction = false;
            }

            globalMatchParam.IsUse = cbx_use.Checked;
            globalMatchParam.AngleExtentRad = Convert.ToDouble(txt_matchExtendAngle.Text);
            globalMatchParam.AngleStartRad = Convert.ToDouble(txt_matchStartAngle.Text);
            globalMatchParam.NumLevels = Convert.ToInt16(txt_matchLevels.Text);
            globalMatchParam.NumLevelMax = Convert.ToInt16(txt_mathLevelMax.Text);
            globalMatchParam.NumMatches = Convert.ToInt32(txt_matchNum.Text);
            globalMatchParam.MaxOverlap = Convert.ToDouble(txt_matchOverlap.Text);
            globalMatchParam.ScoreThd = Convert.ToDouble(nud_matchScore.Text);
            globalMatchParam.Greedneiss = Convert.ToDouble(txt_testGreediness.Text);
            globalMatchParam.Subpixel = cbx_subpixel.SelectedItem.ToString();
         
            globalMatchParam.ImageType = cbx_imgChannel.SelectedIndex;
            globalMatchParam.UseScoreFilter = cbx_ScoreFilter.Checked;
            globalMatchParam.ScoreFilterValue = Convert.ToDouble(nud_scoreFilterValue.Text);

            globalMatchParam.ImageIndex = Convert.ToInt32(nud_imageIndex.Value.ToString());

            globalMatchParam.HeightRedundancy = Convert.ToDouble(txt_RowRedundancy.Text);
            globalMatchParam.WidthRedundancy = Convert.ToDouble(txt_ColRedundancy.Text);

            HOperatorSet.SetGenericShapeModelParam(globalMatchParam.ModelID, "angle_start", new HalconDotNet.HTuple(globalMatchParam.AngleStartRad).TupleRad());
            HOperatorSet.SetGenericShapeModelParam(globalMatchParam.ModelID, "angle_end", new HalconDotNet.HTuple(globalMatchParam.AngleExtentRad).TupleRad());
            HOperatorSet.SetGenericShapeModelParam(globalMatchParam.ModelID, "min_score", globalMatchParam.ScoreThd);
            HOperatorSet.SetGenericShapeModelParam(globalMatchParam.ModelID, "max_overlap", globalMatchParam.MaxOverlap);
            HOperatorSet.SetGenericShapeModelParam(globalMatchParam.ModelID, "greediness", globalMatchParam.Greedneiss);
            HOperatorSet.SetGenericShapeModelParam(globalMatchParam.ModelID, "subpixel", globalMatchParam.Subpixel);
            HOperatorSet.SetGenericShapeModelParam(globalMatchParam.ModelID, "num_matches", globalMatchParam.NumMatches);

            if (globalMatchParam.UseAutoFindNumlevels)
            {
                HOperatorSet.SetGenericShapeModelParam(globalMatchParam.ModelID, "pyramid_level_lowest", 1);
                HOperatorSet.SetGenericShapeModelParam(globalMatchParam.ModelID, "pyramid_level_highest", "auto");
            }
            else
            {
                HOperatorSet.SetGenericShapeModelParam(globalMatchParam.ModelID, "pyramid_level_lowest", globalMatchParam.NumLevelMax);
                HOperatorSet.SetGenericShapeModelParam(globalMatchParam.ModelID, "pyramid_level_highest", globalMatchParam.NumLevels);

            }


            globalMatchItem.SaveModelID();
        }
    }

}
