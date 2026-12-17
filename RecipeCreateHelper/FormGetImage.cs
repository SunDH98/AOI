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
using RecipeLibrary;

namespace RecipeCreateHelper
{
    public partial class FormGetImage : Form
    {
        RecipeData Recipe;
        public FormGetImage(UserControl imageDisp, OPTC.OPTCForm lightForm, MotionCard.MotionCardDevice cardDevice, RecipeData recipeData)
        {
            InitializeComponent();
            Recipe = recipeData;
            FormPlatMove platMove = new FormPlatMove(cardDevice, recipeData);
            platMove.Dock = DockStyle.Fill;
            platMove.Show();
            gbx_platMove.Controls.Add(platMove);
            lightForm.SetLightParam(recipeData.lightConfig.lightGroupParams);
            gbx_lightControl.Controls.Add(lightForm);
            gbx_imageDisp.Controls.Add(imageDisp);
        }

        private void FormGetImage_FormClosing(object sender, FormClosingEventArgs e)
        {
            gbx_lightControl.Controls.Clear();
            gbx_imageDisp.Controls.Clear();
        }
    }
}
