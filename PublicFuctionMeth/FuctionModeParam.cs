using DataStructure;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;

namespace PublicFuctionMeth
{
    public class FuctionModeParam
    {
        private static string paramFileName = "FuctionModeParam.xml";
   
        private static string paramFileDir = "D:\\";

        public static string paramFilePath = "D:\\";


        [Category("功能设置")]
        [DisplayName("衬底角度检测功能")]
        public bool AngleCheck { get; set; } = false;


        [Category("功能设置")]
        [DisplayName("是否进行转正")]
        public bool IsUseRotateWafer { get; set; } = true;

        [Category("功能设置")]
        [DisplayName("转正值,0为定位转正,其余值为固定转正距离")]
        public double RotateTypeValue { get; set; } = 0;

        public bool SaveParam(FuctionModeParam upLoadDataFileParam)
        {
            return XMLSerializer<FuctionModeParam>.Save(upLoadDataFileParam, paramFilePath);
        }
        public static FuctionModeParam Load(string fileDir)
        {
            paramFileDir = fileDir;
            paramFilePath = paramFileDir + "\\" + paramFileName;
            if (File.Exists(paramFilePath))
            {
                return XMLSerializer<FuctionModeParam>.Load(paramFilePath);
            }
            else
            {
                return new FuctionModeParam();
            }
        }
    }
}
