using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OcrNS
{
    public class OcrMethParam
    {
        [Category("A图片参数"), DisplayName("图片旋转角度"),
      Description("运行时图片旋转角度")]
        public double ImageRotateAngle { get; set; } = 0;

        [Category("A图片参数")]
        [DisplayName("X镜像")]
        public bool XMirror { set; get; } = false;

        [Category("A图片参数")]
        [DisplayName("Y镜像")]
        public bool YMirror { set; get; } = false;

        [Category("A图片参数"), DisplayName("替换字符集合"),
        Description("替换字符集合")]
        public List<Ocr.ReplaceChar> ReplaceCharList { get; set; } = new List<Ocr.ReplaceChar>();

        [Category("A图片参数"), DisplayName("是否全大写"),
        Description("是否全大写")]
        public bool IsAllBig { get; set; } = true;

        [Category("A图片参数"), DisplayName("仅识别数字和字母"),
        Description("仅识别数字和字符")]
        public bool IsDigOrLetter { set; get; } = false;

        [Category("A图片参数"), DisplayName("重复识别次数"),
        Description("重复识别次数")]
        public int RepeatTime { set; get; } = 1;

        [Category("A图片参数"), DisplayName("是否反色"),
        Description("是否反色")]
        public bool Isinverse { get; set; } = false;

        [Category("A图片参数"), DisplayName("图片缩放"),
        Description("缩放")]
        public double ScaleNo { get; set; } = 1;

        [Category("A图片参数"), DisplayName("字符膨胀"),
        Description("黑色字体膨胀")]
        public double DilationNo { get; set; } = 0;

        [Category("A图片参数"), DisplayName("字符腐蚀"),
        Description("黑色字体腐蚀")]
        public double ErosionNo { get; set; } = 0;

        [Category("A图片参数"), DisplayName("结果显示原图"),
        Description("黑色字体腐蚀")]
        public bool IsShowOriImage { get; set; } = true;

        [Category("A图片参数"), DisplayName("使用新模型"),
       Description("使用新模型")]
        public bool UseNewModel { get; set; } = true;




        [Category("灰度值滤波参数"),
     DisplayName("是否开启滤波,true为开启,反之关闭")]
        public bool IsGrayFilter { set; get; } = false;

        [Category("灰度值滤波参数"),
        DisplayName("滤波Mask宽度")]
        public int GrayMaskWidth { set; get; } = 7;
        [Category("灰度值滤波参数"),
        DisplayName("滤波Mask高度")]
        public int GrayMaskHeight { set; get; } = 7;
        [Category("灰度值滤波参数"),
        Description("滤波器类型,0_开运算,1_闭运算,2_膨胀,3_腐蚀,4_中值滤波")]
        [DisplayName("噪声是否为黑色")]
        public int IsBackNoticeType { set; get; } = 1;
        [Category("灰度值滤波参数"),
        Description("滤波次数")]
        public int GrayFilterNum { get; set; } = 1;




        [Category("噪声滤波参数"),
  DisplayName("是否开启噪声滤除,true为开启,反之关闭")]
        public bool IsNoiseFilter { set; get; } = true;
        [Category("噪声滤波参数"),
        DisplayName("提取噪声阈值")]
        public int MinFactor { set; get; } = 500;
        [Category("噪声滤波参数"),
        DisplayName("噪声包括范围大小")]
        public int SFactor { set; get; } = 2;
        [Category("噪声滤波参数"),
         DisplayName("噪声滤除范围大小")]
        public int ReserveFactor { set; get; } = 30;
        [Category("噪声滤波参数"),
        Description("值为1时滤除背景纹路，0时为高通滤波")]
        public int nIsTextureFilter { set; get; } = 0;


        public double rectRow1 = 251;

        public double rectCol1 = 274;

        public double rectRow2 = 660;

        public double rectCol2 = 1200;
        [Category("C深度学习参数")]
        [DisplayName("是否使用深度学习定位")]
        public Ocr.DeepOcrMode OcrMode { set; get; } = Ocr.DeepOcrMode.All;

        [Browsable(false)]
        public Ocr.DeepOcrMode OcrModeOld { set; get; } = Ocr.DeepOcrMode.All;

        [Category("C深度学习参数")]
        [DisplayName("是否使用深度学习识别")]
        public bool IsDeepOcr { set; get; } = true;



        [Category("C深度学习识别参数")]
        [DisplayName("BatchSize")]
        public int BatchSize { set; get; } = 2;

        //public int RecogntionImageHeight { set; get; } = 32;
        [Category("C深度学习识别参数")]
        [DisplayName("识别区域宽度")]
        public int RecogntionImageWidth { set; get; } = 120;
        [Category("C深度学习识别参数")]
        [DisplayName("字符个数")]
        public int CharNum { set; get; } = 9;



        [Category("C深度学习检测参数")]
        [DisplayName("检测区域高")]
        [Browsable(false)]
        public int DetectImageHeight { get { return (int)(rectRow2 - rectRow1); } }

        [Category("C深度学习检测参数")]
        [DisplayName("检测区域宽")]
        [Browsable(false)]
        public int DetectImageWidth { get { return (int)(rectCol2 - rectCol1); } }

        [Category("C深度学习检测参数")]
        [DisplayName("最小字符分数")]
        public Double MinCharScore { set; get; } = 0.5;

        [Category("C深度学习检测参数")]
        [DisplayName("最小单词分数")]
        public Double MinWordScore { set; get; } = 0.7;

        [Category("C深度学习检测参数")]
        [DisplayName("最小连接分数")]
        public double MinLinkScore { set; get; } = 0.3;

        [Category("C深度学习检测参数")]
        [DisplayName("最小单词面积")]
        public int MinWordArea { set; get; } = 10;
    }
}
