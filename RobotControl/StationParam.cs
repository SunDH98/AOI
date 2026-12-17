using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainFlow
{
    public class StationParam
    {
        public enum PutWaferErrorFuction
        {
            流程正常运行,
            流程停止,
            流程暂停,
        }

        public enum inspectMode
        {
            原始Map=1,
            正检,
            量测,
            正量测,
        }

        [CategoryAttribute("流程设置"), DisplayName("单片管理模式")]
        public bool SingleManager { get; set; } = false;

        [CategoryAttribute("流程设置"), DisplayName("流程中允许调档更新配方")]
        public bool AllowChangeRecipe { get; set; } = true;
        [CategoryAttribute("流程设置"), DisplayName("料盒取料异常暂停")]
        public PutWaferErrorFuction mPutWaferErrorFuction { get; set; } = PutWaferErrorFuction.流程停止;
        [CategoryAttribute("流程设置"), DisplayName("料盒取料异常换下一片")]
        public bool TakeCassetWaferErrorGetNext { get; set; } = false;
        [CategoryAttribute("流程设置"), DisplayName("流程暂停时取走载台料片")]
        public bool TakeWaferWhenPause { get; set; } = false;
        [CategoryAttribute("流程设置"), DisplayName("载台转正异常不停机并继续")]
        public bool RotateErrorNoAlarm { get; set; } = false;
        [CategoryAttribute("流程设置"), DisplayName("自动流程载台无料判断时间")]
        public int PlatJudgeTime { get; set; } = 500;
        [CategoryAttribute("流程设置"), DisplayName("自动流程设置")]
        public inspectMode mInspectMode { get; set; } = inspectMode.正量测;



        [CategoryAttribute("1.流程功能"), DisplayName("进行料框Mapping扫描")]
        public bool ScanMode { get; set; }
        [CategoryAttribute("1.流程功能"), DisplayName("进行OCR识别")]
        public bool OCRMode { get; set; }
        [CategoryAttribute("1.流程功能"), DisplayName("进行预准仪寻边")]
        public bool FindLineMode { get; set; }
        [CategoryAttribute("1.流程功能"), DisplayName("进行扫描数目判断")]
        public bool JudgeScanNum { get; set; }
        [CategoryAttribute("1.流程功能"), DisplayName("进行扫码枪扫码")]
        public bool ScanCode { get; set; }


    
        [CategoryAttribute("流程特殊项功能"), DisplayName("有无预扫平台")]
        public bool ScanCodeInPlat { get; set; } = false;


        [CategoryAttribute("手臂功能"), DisplayName("允许机械手配方切换")]
        public bool IsChangeRobotRecipe { get; set; } = false;
        [CategoryAttribute("手臂功能"), DisplayName("允许上手臂运行")]
        public bool AllowUpRobotCatch { get; set; } = true;
        [CategoryAttribute("手臂功能"), DisplayName("允许下手臂运行")]
        public bool AllowDownRobotCatch { get; set; } = true;

        [CategoryAttribute("流程数据"), DisplayName("站点模板")]
        public BindingList<string> StandardStations { get; set; } = new BindingList<string>();
        [CategoryAttribute("流程数据"), DisplayName("回料盒寻边")]
        public bool ReturnAligner { get; set; } = false;
        [CategoryAttribute("流程数据"), DisplayName("回料盒寻边角度")]
        public double ReturnAlignerAngle { get; set; } = 0;

        [CategoryAttribute("料盒判断设置"), DisplayName("各料框IO设置")]
        public List<CassetStateMes> cassetStateMes { get; set; } = new List<CassetStateMes>();
        [CategoryAttribute("料盒判断设置"), DisplayName("感应器感应时状态")]
        public SensorWorkType mSensorWorkType { get; set; } = SensorWorkType.常亮;
        [CategoryAttribute("料盒判断设置"), DisplayName("料盒料片突出检测")]
        public bool OuterCheck { get; set; } = false;
        [CategoryAttribute("料盒判断设置"), DisplayName("料盒IO检测启用")]
        public bool EnableCassetIO { get; set; } = true;
        public enum SensorWorkType
        {
            常暗,
            常亮,
        }
    }


    public class CassetStateMes
    {
        public CassetStateMes() { }
        public CassetStateMes(int no)
        {
            Name = no + "号料框";
            CassetNo = no;
        }
        public string Name { get; set; }
        public int CassetNo { get; set; } = 0;

        public int CassetLock { get; set; } = 0;

        public List<StateIO> StateIOs { get; set; } = new List<StateIO>();

        public class StateIO
        {

            [Category("IO配置"), DisplayName("IO点")]
            public int IO { get; set; } = -1;
            [Category("IO配置"), DisplayName("突出感应器IO")]
            public int OuterIO { get; set; } = -1;
            [DisplayName("料框类型")]
            public string IOType { get; set; } = "未定义";
            [DisplayName("尺寸")]
            public int WaferSize { get; set; }
            [DisplayName("手臂配方")]
            public string RecipeRobotType { get; set; }

        }
    }
}
