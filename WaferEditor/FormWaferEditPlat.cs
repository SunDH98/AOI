using DataStructure;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WaferEditor
{
    public partial class FormWaferEditPlat : Form
    {
        public FormWaferEditPlat(CMapEditPlat plat)
        {
            InitializeComponent();
            //WaferDisp.WaferGrid waferGrid = new WaferDisp.WaferGrid();
            mPlat = plat;
        }
        CMapEditPlat mPlat = null;
        //配方路径
        //private string mPlatPath = "C:\\Products";     
        ////配方名
        //private string mRecipeName = "Default";
        public Action<List<WaferEditor.CParamSpotCheck>> A_UpdateSpotCheck;
        private List<ChipInfo> mListChips = new List<ChipInfo>();
        private void Button_OriWaferEditor_Click(object sender, EventArgs e)
        {
            FormWaferEditor DlgEditor = new FormWaferEditor(mPlat.mMapEditor, mPlat.mPlatParam.mapOriSet);
            DlgEditor.Show();
 
        }

        private void Button_SpotCheck_Click(object sender, EventArgs e)
        {
            FormWaferSpotCheckEdit DlgSpot = new FormWaferSpotCheckEdit(mPlat.mMapEditor.GetOriChipInfo(), mPlat.mPlatParam.mapSpotEditSet, mPlat.mPlatParam.sysRecipeParam, mPlat.mMapSpotCheck);
            DlgSpot.ShowDialog();
            List<CParamSpotCheck> param =  mPlat.mMapSpotCheck.GetSpotGroup();
        }

        private void FormWaferEditPlat_FormClosing(object sender, FormClosingEventArgs e)
        {
            List<ChipInfo> listChip = new List<ChipInfo>();
            listChip = mPlat.mMapEditor.GetOriChipInfo();
            List<CParamSpotCheck> listSpot = mPlat.mMapSpotCheck.GetSpotGroup();
            if (A_UpdateSpotCheck != null)
                A_UpdateSpotCheck(mPlat.mMapSpotCheck.GetSpotGroup());
            this.DialogResult = DialogResult.OK;

            this.Dispose();
        }
        private void FormWaferEditPlat_Load(object sender, EventArgs e)
        {

        }
    }
}
