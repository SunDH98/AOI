using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PublicFuctionMeth;

namespace RecipeCreateHelper
{
    public partial class FormRecipeDataShow : Form
    {
        RecipeLibrary.RecipeData mRecipeData;
        OPTC.OPTCForm mLightForm;
        public FormRecipeDataShow(OPTC.OPTCForm lightForm,RecipeLibrary.RecipeData recipeData)
        {
            InitializeComponent();
            mLightForm = lightForm;
            tbp_lightControlParam.Controls.Add(lightForm);
            mRecipeData = recipeData;
            tbp_waferParam.Controls.Clear();
            EasySettingForm settingForm = new EasySettingForm(recipeData, "配方参数");
            settingForm.TopLevel = false;
            settingForm.FormBorderStyle = FormBorderStyle.None;
            settingForm.Dock = DockStyle.Fill;
            settingForm.Show();
            tbp_waferParam.Controls.Add(settingForm);
        }

        private void tsmi_save_Click(object sender, EventArgs e)
        {
            mRecipeData.lightConfig.lightGroupParams = mLightForm.GetLightParam();
            string mes = "";
            if (RecipeLibrary.RecipeData.SaveItemRecipeData(mRecipeData, out mes))
            {
                MessageBox.Show("保存成功");
                FinishWork = true;
            }
            else
            {
                MessageBox.Show("保存失败:" + mes);
                FinishWork = false;
            }
        }
        private bool FinishWork { get; set; } = false;
        public bool GetWorkState()
        {
            return FinishWork;
        }
        public void ResetWorkState()
        {
            FinishWork = false;
        }
    }
}
