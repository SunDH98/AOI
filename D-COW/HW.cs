using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OPTC;
using DataStructure;
using CameraFactory;
using NetWorkHelper.TCP;
using System.IO;
using System.Xml.Serialization;
using LogNetD;
using System.Windows.Forms;
using WaferDisp;
using RecipeManager;
using System.ComponentModel;
using MotionCard;

namespace D_AOISystem
{
    /// <summary>
    /// 设备硬件管理
    /// </summary>
    public class HW
    {
        static string filePath = AppDomain.CurrentDomain.BaseDirectory + "\\Param\\MainConfig.xml";

        private static HW instance = null;

        public static HW Instance
        {
            get
            {
                if (instance == null)
                {
                    Load();
                }

                return instance;
            }
        }

        private HW() { }

        [DisplayName("基础设置")]
        /// <summary>
        /// 基本设置
        /// </summary>
        public BasicParam basicParam { set; get; } = new BasicParam();



        [DisplayName("相机设置")]
        /// <summary>
        /// 相机设置
        /// </summary>
        public CameraManager CameraM { set; get; } = new CameraManager();

        [DisplayName("扫码枪设置")]
        /// <summary>
        /// 相机设置
        /// </summary>
        public ScannerFactory.ScannerManager scannerManager { set; get; } = new ScannerFactory.ScannerManager();

        [DisplayName("运动控制卡")]
        /// <summary>
        /// 运动控制卡封装
        /// </summary>
        public MotionCardDevice mCard { set; get; } = new MotionCardDevice();

        [DisplayName("TCP服务器")]
        /// <summary>
        /// TCP服务器
        /// </summary>
        public TcpServer TcpServer { set; get; } = new TcpServer();

        [DisplayName("TCP客户端")]
        /// <summary>
        /// TCP客户端
        /// </summary>
        public ITcpClient TcpClient { set; get; } = new ITcpClient();

        [DisplayName("机械手服务器")]
        public TcpServer TcpServerRobot { set; get; } = new TcpServer();

        [DisplayName("离线文件操作窗体")]
        public TcpServer TcpServerOutLineResult { set; get; } = new TcpServer();

        /// <summary>
        /// 文件删除
        /// </summary>
        [DisplayName("文件删除清理配置")]
        public PublicFuctionMeth.FileDelete.FileDeleteManager FileDeleteManager { get; set; } = new PublicFuctionMeth.FileDelete.FileDeleteManager();


        //[DisplayName("寻边器串口配置")]
        //public CommunicationSerial.CSerialManage m_AlignerSerial { set; get; } = new CommunicationSerial.CSerialManage();


        [DisplayName("调试参数")]
        public DebugParam debugParam { set; get; } = new DebugParam();

        [DisplayName("系统参数")]
        public SystemParam systemParam { set; get; } = new SystemParam();

        [DisplayName("流程参数")]
        public MainFlow.StationParam stationParam { set; get; } = new MainFlow.StationParam();

        [DisplayName("文件读取助手")]
        public IntranetReader.ReaderManager readerManager { set; get; } = new IntranetReader.ReaderManager();

        [XmlIgnore]
        public bool machineHelper = false;

        [XmlIgnore]
        [DisplayName("机台运行状态")]
        public MachineRunState.MachineStateHelper machineStateHelper { set; get; }

      
        public Aligner.CAlignerManage AlignerManager=new Aligner.CAlignerManage();

        [XmlIgnore]
        public Aligner.Aligner1 Aligner;

        //[DisplayName("OCR参数")]
        //[Browsable (false)]//不在属性表里显示
        public OcrNS.OCRManage ocrManage { get; set; } = new OcrNS.OCRManage();
        /// <summary>
        /// 预扫平台助手
        /// </summary>
        public PrescanPlat.PrescanHelper PrescanHelper = new PrescanPlat.PrescanHelper();
        /// <summary>
        /// 保存原图参数
        /// </summary>
        public InspectDataSummary.SaveWaferImgParam SaveWaferImgParam { get; set; } = new InspectDataSummary.SaveWaferImgParam();
        /// <summary>
        /// 正检图像移动参数
        /// </summary>
        public ImageMoveParam FontImageMoveParam { get; set; } = new ImageMoveParam();



        public LightControlerManager LightControlerManager { get; set; } = new LightControlerManager();

        /// <summary>
        /// opt主检光控
        /// </summary>
        public OPTController lightConfig = new OPTController();


     


        /// <summary>
        /// 对焦检测
        /// </summary>
        [XmlIgnore]
        public FocusPointAutoCheck.FoucsPointAutoCheckHelper FoucsPointAutoCheckHelper;

        /// <summary>
        /// 相机工作助手
        /// </summary>
        [XmlIgnore]
        public CameraWorkOperator.CameraWorkOperator MainCameraWorkOperators; 

     

        /// <summary>
        /// 配方参数
        /// </summary>
        public RecipeM RecipeParam { set; get; } = new RecipeM();


        /// <summary>
        /// 主map图设置数据
        /// </summary>
        public MapFormatSetting mMapFormatSetting1 { set; get; } = new MapFormatSetting();
        /// <summary>
        /// 辅map图设置数据
        /// </summary>
        public MapFormatSetting mMapFormatSettingBack { set; get; } = new MapFormatSetting();
        /// <summary>
        /// 原始档案map图设置参数
        /// </summary>
        public MapFormatSetting mMapFormatSettingOri { set; get; } = new MapFormatSetting();
        /// <summary>
        /// 抽检档Map图设置参数
        /// </summary>
        public MapFormatSetting mMapFormatSettionSpotCheck { set; get; } = new MapFormatSetting();

        /// <summary>
        /// 合档map图设置参数
        /// </summary>
        public MapFormatSetting mMapFormatSettingCombine { set; get; } = new MapFormatSetting();

        /// <summary>
        /// 合档map图设置参数
        /// </summary>
        public PublicFuctionMeth.MapSettingCol MapSetCol { set; get; } = new PublicFuctionMeth.MapSettingCol();
        public static bool Save()
        {
            if (instance.systemParam.stationType == StationType.master)
            {
                if (Instance.machineStateHelper != null)
                {
                    Instance.machineStateHelper.Save();
                }
                instance.FoucsPointAutoCheckHelper?.SaveParam();
            }
            return XMLSerializer<HW>.Save(Instance, filePath);
        }

        public static bool Load()
        {
            HW temp = XMLSerializer<HW>.Load(filePath);

            if (temp == null)
            {
                temp = new HW();

                instance = temp;
                return false;
            }

            instance = temp;
            if (instance.systemParam.stationType == StationType.master)
            {
                Instance.FoucsPointAutoCheckHelper = new FocusPointAutoCheck.FoucsPointAutoCheckHelper(filePath.Substring(0, filePath.LastIndexOf("\\")));

                if (Instance.mCard.config.AxisParams.Count > 2)
                {
                    if (Instance.FoucsPointAutoCheckHelper.focusPointAutoCheckParam.EnableAutoFocusValueCheck)
                    {
                        switch (Instance.FoucsPointAutoCheckHelper.focusPointAutoCheckParam.OffsetType)
                        {

                            case FocusPointAutoCheck.FocusPointAutoCheckParam.校准方式.添加补偿:
                                {
                                    Log.Info("Z轴焦距偏差初始值:" + Instance.FoucsPointAutoCheckHelper.focusPointAutoCheckParam.CurFocusValueOffset);
                                    Instance.mCard.config.AxisParams[2].AxisDiffValue = Instance.FoucsPointAutoCheckHelper.focusPointAutoCheckParam.CurFocusValueOffset;
                                }
                                break;
                            default:
                                break;
                        }
                    }
                }
                Instance.machineStateHelper = new MachineRunState.MachineStateHelper();

              

                if (instance.lightConfig != null)
                {
                    if (instance.LightControlerManager.GetLightControl(instance.lightConfig.Name) == null)
                    {
                        instance.LightControlerManager.GetLightControl().Add(instance.lightConfig);
                    }
                    else
                    {
                        instance.lightConfig = instance.LightControlerManager.GetLightControl(instance.lightConfig.Name);
                    }
                }


            }
            Instance.readerManager.SetRecipes(Instance.RecipeParam.RecipeList);

            return true;
        }


      
        public void SetCameraConfig(RecipeLibrary.RecipeData recipeData, bool isRecipeChange = false)
        {
            if (recipeData.recipeBasic.cameraAppendParamSets.Count > 0)
            {
                foreach (var item in recipeData.recipeBasic.cameraAppendParamSets)
                {
                    if (item.CameraIndex == HW.instance.systemParam.MainCameraIndex)
                    {
                        if (MainCameraWorkOperators!=null)
                        {
                            if (!MainCameraWorkOperators.SetCameraOffsetConfigParam(out string mes, item, isRecipeChange))
                            {
                                Log.Error(mes);
                            }
                        }
                      
                     
                    }

                }
            }
            else
            {
                MainCameraWorkOperators?.SetCameraOffsetConfigParam(out string mes,null, isRecipeChange);
            }
       
        }
    }

}
