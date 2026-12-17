/**********************************************

      类 名 称:BasicParam
      命名空间:D_COW.DataInfo
      创建时间:2021/5/4 17:31:12
      作    者:DingHW
      描    述：
      修改时间:
      修 改 人:
      版 本 号:v1.0.0

**********************************************/

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace D_AOISystem
{


    public class BasicParam
    {
        [CategoryAttribute("机台参数"), DisplayName("操作员名称")]
        public string OperatorName { set; get; } = "HANSER";

        [CategoryAttribute("机台参数"), DisplayName("机台名称")]
        public string MachineName { set; get; } = "HANSAOI";

        [CategoryAttribute("运行参数"), DisplayName("流程进度条")]
        public bool ProcessBarTips { set; get; } = true;
        [CategoryAttribute("运行参数"), DisplayName("检测延迟时间(s)")]
        public int InspectDelayTime { set; get; } = 0;

        [CategoryAttribute("运行参数"), DisplayName("NG晶元颜色一致化")]
        public bool UnifyNGColor { get; set; } = false;

        public int ngColor = System.Drawing.Color.Red.ToArgb();
        [CategoryAttribute("运行参数"), DisplayName("NG晶元颜色")]
        [System.Xml.Serialization.XmlIgnore]
        public System.Drawing.Color NGColor
        {
            get
            {
                return System.Drawing.Color.FromArgb(ngColor);
            }
            set
            {
                ngColor = value.ToArgb();
            }
        }

        [CategoryAttribute("图像清晰度参数"), DisplayName("开启图像清晰度检测")]
        public bool WaitImageDefinition { get; set; } = false;

        public PublicFuctionMeth.AutoFocusType mAutoFocusType = PublicFuctionMeth.AutoFocusType.Sobel;
        [CategoryAttribute("图像清晰度参数"), DisplayName("清晰度检测类型")]
        public PublicFuctionMeth.AutoFocusType AutoFocusType
        {
            get
            {
                return mAutoFocusType;
            }
            set
            {
                mAutoFocusType = value;
            }
        }

        [CategoryAttribute("图像清晰度参数"), DisplayName("清晰度允许值")]
        public double PassFocusValue { get; set; }
        [CategoryAttribute("图像清晰度参数"), DisplayName("单次清晰等待时间")]
        public int WaitTime { get; set; } = 5000;
        [CategoryAttribute("图像清晰度参数"), DisplayName("清晰检测次数")]
        public int DefinitionCount { get; set; } = 3;
    }
}
