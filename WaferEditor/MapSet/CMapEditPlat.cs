using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WaferDisp;

namespace WaferEditor
{
    public class CMapEditPlat
    {
        public CMapEditPlat(string filePath, string recipe, CPlatParam platParam, LogNetD.ILogNet logNet = null)
        {
            mPlatPlat = filePath;
            mRecipeName = recipe;
            mlogNet = logNet;
            mMapEditor = new CMapEditor(filePath, recipe, logNet);
            mMapSpotCheck = new CMapSpotCheck(platParam.spotCheckParam);
            mPlatParam = platParam;
        }
        string mPlatPlat = "C:\\Product";
        string mRecipeName = "Default";
        LogNetD.ILogNet mlogNet = null;

        public CMapEditor mMapEditor;
        public CMapSpotCheck mMapSpotCheck;
        public CPlatParam mPlatParam;

        public List<CParamSpotCheck> GetSpotChekGroup()
        {
            List<CParamSpotCheck> listParamSpotCheck = new List<CParamSpotCheck>();
            if (mMapSpotCheck != null)
            {
                foreach(CParamSpotCheck item in mMapSpotCheck.GetSpotGroup())
                {
                    listParamSpotCheck.Add(item);
                }                
            }
            return listParamSpotCheck;
        }

    }
    public class CPlatParam
    {
        public List<CParamSpotCheck> spotCheckParam = new List<CParamSpotCheck>();
        public CParamSysRecipe sysRecipeParam = new CParamSysRecipe();
        public MapFormatSetting mapOriSet = new MapFormatSetting();
        public MapFormatSetting mapSpotEditSet = new MapFormatSetting();

    }

    //传入界面的系统参数值，配方的值，拍照中心坐标，相机参数信息
    public class CParamSysRecipe
    {
        public int Aixs0Orientation = 1;
        public int Aixs1Orientation = 1;
        public int ImageHeight = 5120;
        public int ImageWidth = 5120;
        public double ImageHeightMM = 7.65;
        public double ImageWidthMM = 7.65;
        public double PixelRate = 0.0015;
        public int ChipRowDis = 10;
        public int ChipColDis = 10;
        public double ChipOverLap = 1;
        public double WaferSize = 4;
        public double EnlargeRate = 1;
        public double CenterPointAixs0 = 50;
        public double CenterPointAixs1 = 50;

        //public CParamSysRecipe Clone()
        //{
        //    CParamSysRecipe param = new CParamSysRecipe();

        //    param.Aixs0Orientation = this.Aixs0Orientation;
        //    param.Aixs1Orientation = this.Aixs1Orientation;
        //    param.ImageHeight = this.ImageHeight;
        //    param.ImageWidth = this.ImageWidth;
        //    param.ImageHeightMM = this.ImageHeightMM;
        //    param.ImageWidthMM = this.ImageWidthMM;
        //    param.PixelRate = this.PixelRate;
        //    param.ChipRowDis = this.ChipRowDis;
        //    param.ChipColDis = this.ChipColDis;
        //    param.ChipOverLap = this.ChipOverLap;
        //    param.WaferSize = this.WaferSize;
        //    param.EnlargeRate = this.EnlargeRate;
        //    param.CenterPointAixs0 = this.CenterPointAixs0;
        //    param.CenterPointAixs1 = this.CenterPointAixs1;
        //    return param;
        //}

    }
}
