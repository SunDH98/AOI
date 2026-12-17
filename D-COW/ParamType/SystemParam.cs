using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace D_AOISystem
{
    public enum ImageFormat
    {
        bmp = 0,
        hobj = 1,
        raw = 2,
    }

    public enum StationType
    {
        master,
        slave
    }
    public class SystemParam
    {
     

        [CategoryAttribute("2.相机配置"), DisplayName("主检相机索引，-1为不存在")]
        public int MainCameraIndex { get; set; } = 0;
        [CategoryAttribute("2.相机配置"), DisplayName("背面相机索引，-1为不存在")]
        public int SubCameraIndex { get; set; } = -1;
        [CategoryAttribute("2.相机配置"), DisplayName("量测相机索引，-1为不存在")]
        public int MeasureCameraIndex { get; set; } = -1;
      
        [CategoryAttribute("2.相机配置"), DisplayName("预扫角度相机索引，-1为不存在")]
        public int FingAngleCameraIndex { get; set; } = -1;
        [CategoryAttribute("2.相机配置"), DisplayName("预扫晶元相机索引，-1为不存在")]
        public int FindWaferCameraIndex { get; set; } = -1;


        [CategoryAttribute("3.检测结果路径设置"), DisplayName("离线结果文件集合路径")]
        [EditorAttribute(typeof(DTools.DirPathSelector), typeof(System.Drawing.Design.UITypeEditor))]
        public string ResultFileColDir { set; get; } = "E:\\WaferResultCol";
        [CategoryAttribute("3.检测结果路径设置"), DisplayName("检测结果路径")]
        [EditorAttribute(typeof(DTools.DirPathSelector), typeof(System.Drawing.Design.UITypeEditor))]
        public string ResultPath { set; get; } = "S:\\";
        [CategoryAttribute("3.检测结果路径设置"), DisplayName("检测图片路径")]
        [EditorAttribute(typeof(DTools.DirPathSelector), typeof(System.Drawing.Design.UITypeEditor))]
        public string ImageSavePath { set; get; } = "T:\\Image";

       
        [CategoryAttribute("4.系统参数"), DisplayName("算法线程数量")]
        public int InspThreadNum { set; get; } = 6;
        [CategoryAttribute("4.系统参数"), DisplayName("算法存图线程数")]
        public int ImageThreadNum { set; get; } = 6;

        private ImageFormat mSaveImageFormat = ImageFormat.raw;
        [CategoryAttribute("4.系统参数"), DisplayName("存图图像格式")]
        public ImageFormat SaveImageFormat
        {
            get { return mSaveImageFormat; }
            set { mSaveImageFormat = value; }
        }
        [CategoryAttribute("4.系统参数"), DisplayName("离线检测发送缓冲数"), Description("设置不小于辅机线程数目为最佳")]
        public int InspectDiffNum { get; set; } = 10;
     
        [CategoryAttribute("4.系统参数"), DisplayName("工站类型")]
        public StationType stationType { set; get; } = StationType.slave;

        [CategoryAttribute("4.系统参数"), DisplayName("检测延迟时间")]
        public int InspectDelayTime { set; get; } = 0;
        [CategoryAttribute("4.系统参数"), DisplayName("主载台是否可以转正")]
        public bool EnablePlatRotate { set; get; } = true;
        [CategoryAttribute("4.系统参数"), DisplayName("启用Secsgem通讯")]
        public bool ExitSecsGem { set; get; } = false;
        [CategoryAttribute("系统参数"), DisplayName("3-通讯掉线报警")]
        public bool IsTcpOutLineAlarm { get; set; } = true;

        [CategoryAttribute("5.机台参数"), DisplayName("料框数")]
        public int CasstesNum { get; set; } = 7;
        [CategoryAttribute("5.机台参数"), DisplayName("层数")]
        public int WaferNum { get; set; } = 21;
        [CategoryAttribute("5.机台参数"), DisplayName("机器手初始化等待时间")]
        public int RobotInitWaitTime { get; set; } = 60;
       
        [CategoryAttribute("5.机台参数"), DisplayName("收集重复检测数据")]
        public bool deleteOrmove { get; set; }

        [CategoryAttribute("6.硬件配备"), DisplayName("预准平台")]
        public bool haveRrescanPlat { set; get; } = false;
        [CategoryAttribute("6.硬件配备"), DisplayName("自动化上下料平台")]
        public bool HaveTransportPlat { set; get; } = true;
        [CategoryAttribute("6.硬件配备"), DisplayName("寻边器")]
        public bool haveAligner { set; get; } = false;
     
      

        [CategoryAttribute("6.1:硬件配备-复检平台"), DisplayName("复检工位")]
        public bool haveSubStation { set; get; } = false;
        [CategoryAttribute("6.2:硬件配备-焦距检测平台"), DisplayName("焦距检测")]
        public bool ExitFocusCheckPlat { set; get; } = false;
     
        
        [CategoryAttribute("6.3:硬件配备-OCR"), DisplayName("1:启用OCR镭刻码工位")]
        public bool haveOCRStation { set; get; } = false;
        [CategoryAttribute("6.3:硬件配备-OCR"), DisplayName("2:光源控制器索引")]
        public int OCRLightControlIndex { set; get; } = -1;
        [CategoryAttribute("6.3:硬件配备-OCR"), DisplayName("3:上相机索引，-1为不存在")]
        public int UpOCRCameraIndex { get; set; } = -1;
        [CategoryAttribute("6.3:硬件配备-OCR"), DisplayName("4:下相机索引，-1为不存在")]
        public int DownOCRCameraIndex { get; set; } = -1;
    }
}
