using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Measurement
{
    public partial class FormMatchParam : Form
    {
        public FormMatchParam()
        {
            InitializeComponent();
        }
        public FormMatchParam(CowInspectItem inspectItem)
        {
            InitializeComponent();
            globalInspectItem = inspectItem;
            globalMatchMeth = globalInspectItem.matchMeth;
            this.Text = inspectItem.InspectItemName;
        }
        CowInspectItem globalInspectItem;
        MatchMeth globalMatchMeth;
        private void FormMatchParam_Load(object sender, EventArgs e)
        {
            cbx_sortType.DataSource = Enum.GetNames(typeof(SortType));
            Init();
            LoadParam();
        }

        private void Init()
        {
           
        }

        private void LoadParam()
        {
            MatchParam matchParam = new MatchParam();
            matchParam = globalMatchMeth.matchParam;

            ckb_useSmooth.Checked = matchParam.UseMedian;
            ckb_useBinaryThreshold.Checked = matchParam.UseBinaryThreshold;
            cbx_useGrayImage.Checked = matchParam.UseGrayImage;
            cbx_useSearchRegion.Checked = matchParam.UseSearchRegion;

            txt_smoothSize.Text = matchParam.MedianSize.ToString();
            txt_matchExtendAngle.Text = matchParam.AngleExtentRad.ToString();
            txt_matchStartAngle.Text = matchParam.AngleStartRad.ToString();

      

            txt_matchLevels.Text = matchParam.NumLevels.ToString();
            txt_mathLevelMax.Text = matchParam.NumLevelMax.ToString();
            txt_matchNum.Text = matchParam.NumMatches.ToString();
            txt_matchOverlap.Text = matchParam.MaxOverlap.ToString();
            txt_matchScore.Text = matchParam.ScoreThd.ToString();
            txt_testGreediness.Text = matchParam.Greedneiss.ToString();
            cbx_subpixel.SelectedItem = matchParam.Subpixel;

            txt_MaxRowDistance.Text = matchParam.RowMaxDistance.ToString();
            txt_RowDistance.Text = matchParam.RowDistance.ToString();
            txt_RowRedundancy.Text = matchParam.HeightRedundancy.ToString();
            txt_ColRedundancy.Text = matchParam.WidthRedundancy.ToString();
            cbx_sortType.SelectedIndex = matchParam.SortType;

        }

       

        private void btn_saveParam_Click(object sender, EventArgs e)
        {
            globalMatchMeth.matchParam.UseMedian = ckb_useSmooth.Checked;
            globalMatchMeth.matchParam.UseBinaryThreshold = ckb_useBinaryThreshold.Checked;
            globalMatchMeth.matchParam.UseGrayImage = cbx_useGrayImage.Checked;
            globalMatchMeth.matchParam.UseSearchRegion = cbx_useSearchRegion.Checked;
            

            globalMatchMeth.matchParam.MedianSize = Convert.ToInt16(txt_smoothSize.Text);
            globalMatchMeth.matchParam.AngleExtentRad = Convert.ToDouble(txt_matchExtendAngle.Text);
            globalMatchMeth.matchParam.AngleStartRad = Convert.ToDouble(txt_matchStartAngle.Text);

            globalMatchMeth.matchParam.NumLevels = Convert.ToInt16(txt_matchLevels.Text);
            globalMatchMeth.matchParam.NumLevelMax = Convert.ToInt16(txt_mathLevelMax.Text);
            globalMatchMeth.matchParam.NumMatches = Convert.ToInt16(txt_matchNum.Text);
            globalMatchMeth.matchParam.MaxOverlap = Convert.ToDouble(txt_matchOverlap.Text);
            globalMatchMeth.matchParam.ScoreThd = Convert.ToDouble(txt_matchScore.Text);
            globalMatchMeth.matchParam.Greedneiss = Convert.ToDouble(txt_testGreediness.Text);
            globalMatchMeth.matchParam.Subpixel = cbx_subpixel.SelectedItem.ToString();

            globalMatchMeth.matchParam.RowMaxDistance = Convert.ToDouble(txt_MaxRowDistance.Text);
            globalMatchMeth.matchParam.RowDistance = Convert.ToDouble(txt_RowDistance.Text);
            globalMatchMeth.matchParam.WidthRedundancy = Convert.ToDouble(txt_ColRedundancy.Text);
            globalMatchMeth.matchParam.HeightRedundancy = Convert.ToDouble(txt_RowRedundancy.Text);
            globalMatchMeth.matchParam.SortType = cbx_sortType.SelectedIndex;
            globalInspectItem.matchMeth = globalMatchMeth;
            globalInspectItem.SaveParam();

            MessageBox.Show("保存成功");
        }

        private void Ckb_useBinaryThreshold_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
