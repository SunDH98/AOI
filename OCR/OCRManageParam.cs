using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace OcrNS
{
    public class OCRManageParam
    {
        public OCRManageParam()
        { }

        [Category("ManageParam"), DisplayName("是否离线")]
        public bool isOffLine { get; set; } = false;
        [Category("ManageParam"), DisplayName("是否开启OCR")]
        public bool isEnable { get; set; } = true;

        [Category("ManageParam"), DisplayName("是否使用时间作为默认ID"),
         Description("不启用OCR时生效，如果为True,则使用时间作为默认ID,否则不修改ID")]
        public bool isUseTimeID { get; set; } = false;

        [Category("ManageParam"), DisplayName("启用长度识别")]
        public bool isEnableCodeLength { get; set; } = true;
        [Category("ManageParam"), DisplayName("识别长度")]
        public int ShorterCodeLength { get; set; } = 4;

        [Category("上相机参数"), DisplayName("启用上相机")]
        public bool IsEnableOCRUp { get; set; } = true;
    

        [Category("上相机参数"), DisplayName("是否存图")]
        public bool IsSaveImageUp { get; set; } = false;
        [Category("上相机参数"), DisplayName("存图路径")]
        public string StrSaveImageFileUp { get; set; } = "";

        [Category("下相机参数"), DisplayName("启用下相机")]
        public bool IsEnableOCRDown { get; set; } = true;

        [Category("下相机参数"), DisplayName("是否存图")]
        public bool IsSaveImageDown { get; set; } = false;
        [Category("下相机参数"), DisplayName("存图路径")]
        public string StrSaveImageFileDown { get; set; } = "";

        [Category("系统参数"), DisplayName("缓存数量")]
        public int RecordNum { get; set; } = 50;
        [Category("系统参数"), DisplayName("是否对比缓存")]
        public bool IsCompareRecordCode { get; set; } = true;
        [Category("系统参数"), DisplayName("剔除特殊字符")]
        public bool RemoveSpecialSymbol { get; set; } = true;
        [Category("系统参数"), DisplayName("字母O改数字0")]
        public bool ReplaceOTo0 { get; set; } = true;
        [Category("系统参数"), DisplayName("长度过长切除")]
        public int LengthCutCount { get; set; } = 15;



        public OcrNS.OcrMethParam UpOCRMethParam = new OcrNS.OcrMethParam();
        public OcrNS.OcrMethParam DownOCRMethParam = new OcrNS.OcrMethParam();
    }
    public class CRecordCode
    {
        public CRecordCode()
        { }
        public CRecordCode(string cassetName, string code)
        {
            this.cassetName = cassetName;
            this.ocrCode = code;
        }
        public string cassetName = "DefaultCasset";

        public string ocrCode = "";
    }

    ////使用哪个相机的镭刻码
    //public enum IdUseType
    //{
    //    UseIdUp,
    //    UseIdDown,
    //}
}
