using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WaferEditor
{
    static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            string solutionPath = "C:\\RecipeParam\\Solutions";
            string productPath = "C:\\RecipeParam\\Products";
            string recipeName = "QZSA-T4";
            CPlatParam platParam = new CPlatParam();
            platParam.spotCheckParam = new List<CParamSpotCheck> { new CParamSpotCheck(), new CParamSpotCheck(), new CParamSpotCheck(),
                new CParamSpotCheck(), new CParamSpotCheck(), new CParamSpotCheck(),
                new CParamSpotCheck(), new CParamSpotCheck(), new CParamSpotCheck()
            };
            platParam.sysRecipeParam = new CParamSysRecipe();
            platParam.sysRecipeParam.CenterPointAixs0 = 150;
            platParam.sysRecipeParam.CenterPointAixs1 = 151;
            platParam.sysRecipeParam.Aixs0Orientation = 1;
            platParam.sysRecipeParam.Aixs1Orientation = -1;
            platParam.sysRecipeParam.ChipColDis = 40;
            platParam.sysRecipeParam.ChipRowDis = 60;
            platParam.sysRecipeParam.ChipOverLap = 1.1;
            platParam.sysRecipeParam.EnlargeRate = 1;
            platParam.sysRecipeParam.ImageHeight = 5120;
            platParam.sysRecipeParam.ImageWidth = 5120;
            platParam.sysRecipeParam.ImageHeightMM = 5120 * 0.00149;
            platParam.sysRecipeParam.ImageWidthMM = 5120 * 0.00149;
            platParam.sysRecipeParam.WaferSize = 4;
            platParam.sysRecipeParam.PixelRate = 0.00149;

            platParam.mapSpotEditSet = new WaferDisp.MapFormatSetting();
            platParam.mapOriSet = new WaferDisp.MapFormatSetting();        


            CMapEditPlat plat = new CMapEditPlat(productPath, recipeName, platParam, null);
            Application.Run(new FormWaferEditPlat(plat));
        }
    }
}
