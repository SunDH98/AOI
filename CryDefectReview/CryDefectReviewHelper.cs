using DataStructure;
using InspectionSystem;
using LogNetD;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;
using WaferDisp;

namespace CryDefectReview
{
    public enum ReviewMapType
    {
        AOI,
        AOICombine,
    }
    public class CryDefectReviewHelper
    {
    
      

        public string ParamFilePath = AppDomain.CurrentDomain.BaseDirectory + "\\Param\\CryDefectReviewHelperParam.xml";
        public string ParamFileDir = AppDomain.CurrentDomain.BaseDirectory;
        public string ParamFileName = "CryDefectReviewHelperParam.xml";

        public CryDefectReviewHelperParam cryDefectReviewHelperParam = new CryDefectReviewHelperParam();

        public DeepClassicMeth DeepClassicMeth = new DeepClassicMeth();

        public CryDefectReviewHelper(string paramFileDir, string recipeName)
        {
            ParamFilePath = paramFileDir + "\\" + ParamFileName;
            ParamFileDir = paramFileDir;
       

            ReadParam();
        }

        public CryDefectReviewHelper()
        {
            ReadParam();
        }

        #region 参数操作
        bool ReadParam()
        {
            if (!Directory.Exists(ParamFileDir))
            {
                Directory.CreateDirectory(ParamFileDir);
            }
            if (File.Exists(ParamFilePath))
            {
                cryDefectReviewHelperParam = XMLSerializer<CryDefectReviewHelperParam>.Load(ParamFilePath);
            }
            else
            {
                cryDefectReviewHelperParam = new CryDefectReviewHelperParam();
            }

            return true;
        }
        public bool SaveParam()
        {
            if (!Directory.Exists(ParamFileDir))
            {
                Directory.CreateDirectory(ParamFileDir);
            }
            return XMLSerializer<CryDefectReviewHelperParam>.Save(cryDefectReviewHelperParam, ParamFilePath);
        }


        #endregion

        public void Dispose()
        {
            DeepClassicMeth.Dispose();
        }
    }
    public class CryDefectReviewHelperParam
    {
        [System.ComponentModel.CategoryAttribute("复检数据路径"), System.ComponentModel.DisplayName("配方路径")]
        public string RecipeParamPath { get; set; } = "E:\\RecipeParam";
        [System.ComponentModel.CategoryAttribute("复检数据路径"), System.ComponentModel.DisplayName("检测路径")]
        public string ImagePath { get; set; } = "T:\\Image";
        [System.ComponentModel.CategoryAttribute("复检数据路径"), System.ComponentModel.DisplayName("配方模板路径")]
        public string RecipeModelPath { get; set; } = "";
        [System.ComponentModel.CategoryAttribute("复检数据路径"), System.ComponentModel.DisplayName("原始数据路径")]
        public string OriPath { get; set; } = "D:\\Data";
        [System.ComponentModel.CategoryAttribute("复检数据路径"), System.ComponentModel.DisplayName("收集数据路径")]
        public string ResultColPath { get; set; } = "E:\\WaferResultCol";
        /// <summary>
        /// 瑕疵数据
        /// </summary>
        public BindingList<DefectCategory> DefectCategorys = new BindingList<DefectCategory>();

        /// <summary>
        /// 主map图设置数据
        /// </summary>
        public MapFormatSetting mMapFormatSettingAOI = new MapFormatSetting();

        /// <summary>
        /// 最大瑕疵展示数目
        /// </summary>
        [CategoryAttribute("复检参数"), System.ComponentModel.DisplayName("最大瑕疵展示数目"),Description("每颗晶粒最多展示瑕疵数目")]
        public int DisPlayNum { get; set; } = 5;
        /// <summary>
        /// 瑕疵排序类型
        /// </summary>
        [CategoryAttribute("复检参数"), System.ComponentModel.DisplayName("瑕疵排序类型")]
        public DefectSortType SortType { get; set; } = DefectSortType.Area;
        [CategoryAttribute("复检参数"), System.ComponentModel.DisplayName("回看MAP类型")]
        public ReviewMapType ReviewMapType { get; set; } = ReviewMapType.AOI;
        [CategoryAttribute("复检参数"), System.ComponentModel.DisplayName("复判NG瑕疵位置放大")]
        public bool ZoomDefectArea { get; set; } = false;
    


        [Editor("System.Windows.Forms.Design.ListControlStringCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(System.Drawing.Design.UITypeEditor))]
        [CategoryAttribute("复检参数"), System.ComponentModel.DisplayName("复判 Bin")]
        public List<string> ReviewBin { get; set; } = new List<string>();

        public bool OnlyShowAOING { get; set; } = false;
        [System.ComponentModel.CategoryAttribute("检测系统参数"), System.ComponentModel.DisplayName("系统分辨率")]
        public double CamerePixRatio { get; set; } = 0.00017;
        [System.ComponentModel.CategoryAttribute("检测系统参数"), System.ComponentModel.DisplayName("系统比率")]
        public double MeasureSystemScale { get; set; } = 1;
        [System.ComponentModel.CategoryAttribute("检测系统参数"), System.ComponentModel.DisplayName("截图大小显示")]
        public int screenImageShowSize { get; set; } = 300;

        public Color FindDefectColor(string name)
        {
            DefectCategory defect= DefectCategorys.FirstOrDefault(s => s.DefectName.Equals(name)); ;
            if (defect!=null)
            {
                return defect.DefectColor;
            }
            else
            {
                return Color.DarkRed;
            }
        }

        public string ModelFilePath { get; set; } = "";
        public int ReviewThreadNum { get; set; } = 5;

        public double ConfidenceScore = 0.8;
    }
    public class ReviewCombineData
    {
        public List<ChipInfo> Chip;
        public string WaferID;
        public string CassetID;
        public string Recipe;
        public string Station;

    }

    public class UploadFileConfig
    {
        /// <summary>
        /// 上传路径
        /// </summary>
        public string UpPath { get; set; }



    }


    public class DefectCategory
    {
        [System.ComponentModel.DisplayName("Bin")]
        public string Bin { get; set; } = "";
        [System.ComponentModel.DisplayName("瑕疵名称")]
        public string DefectName { get; set; }
        [System.ComponentModel.DisplayName("瑕疵优先级")]
        public int Priority { get; set; }
        [System.ComponentModel.DisplayName("快捷键")]
        public Keys KeyValue { get; set; }

        public int mColor;
        [XmlIgnore]
        [System.ComponentModel.DisplayName("颜色")]
        public Color DefectColor
        {
            get { return Color.FromArgb(mColor); }
            set { mColor = value.ToArgb(); }
        }
    }

    public class WaferInspectMesCol
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private void NotifyPropertyChanged(string propertyName = "")
        {
            try
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
            catch (Exception ex)
            {

            }
        }

        public string WaferID;
        public string CassetID;
        public string Station;
        public int lightCount;
        public string RecipeName;
        public bool IsAlign;
        public string RecipeModelName;
        //public string RecipeModelPath;
        public string MachineID;
        /// <summary>
        /// 是否允许检测
        /// </summary>
        public bool UnAllowInspect;

        public int MainCombineRow;
        public int MainCombineColumn;
        public RotateType RotateType = RotateType.None;


        /// <summary>
        /// 纯AOIMap
        /// </summary>
        public List<ChipInfo> InspectAOIMap = new List<ChipInfo>();


        /// <summary>
        /// 晶粒总数
        /// </summary>
        public List<ChipInfo> InspectMap=new List<ChipInfo>();

        public List<DataStructureBase.ChipInfoBase> InspectBaseMap=new List<DataStructureBase.ChipInfoBase>();

        public BindingList<CryRecordData> CryDefectRecordDatas = new BindingList<CryRecordData>();

        public ChipsMesCol ChipsMes = new ChipsMesCol();

        public VisionInspectPlat globalInspectPlat;


        public BindingList<CryDefectData> FilterDefectList = new BindingList<CryDefectData>();

   
        public CMeasureResult resultdata = new CMeasureResult();//记录所有晶粒量测结果

      

        public void GetAllCryDefectData(BindingList<CryDefectData> DefectList, BindingList<CryDefectData> oriDefectList)
        {
            foreach (CryRecordData item in CryDefectRecordDatas)
            {
                foreach (CryDefectData defect in item.DefectDatas)
                {
                    ChipDefectRecord record = ChipsMes.ChipsDefectRecord.FirstOrDefault(s => s.Name.Equals(defect.DefectName));
                    if (record == null)
                    {
                        ChipsMes.ChipsDefectRecord.Add(new ChipDefectRecord(defect.DefectName, 1));
                    }
                    else
                    {
                        record.Num++;
                    }
                    DefectList.Add(defect);
                    oriDefectList.Add(defect);
                }
            }
            ChipsMes.DefectNum = DefectList.Count;
            foreach (var item in ChipsMes.ChipsDefectRecord)
            {
                item.CalRation(ChipsMes.DefectNum);
            }
      
            return;
        }

        public void DisposeData()
        {
            foreach (ChipInfo item in InspectMap)
            {
                item.DisposeData();
            }
            InspectMap.Clear();
            InspectBaseMap.Clear();
            foreach (CryRecordData item in CryDefectRecordDatas)
            {
                item.DisposeData();
            }
            ChipsMes.DisposeData();
            if (globalInspectPlat!=null)
            {
                globalInspectPlat.DisposeData();
            }
        }

    }
    public class ChipsMesCol : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private void NotifyPropertyChanged(string propertyName = "")
        {
            try
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
            catch (Exception ex)
            {

            }
        }
        double allNum;
        public double AllNum
        {
            get { return allNum; }
            set
            {
                allNum = value;
                NotifyPropertyChanged("AllNum");
            }
        }
        double okNum;
        public double OKNum
        {
            get { return okNum; }
            set
            {
                okNum = value;
                NotifyPropertyChanged("OKNum");
            }
        }
        double ngNum;
        public double NGNum
        {
            get { return ngNum; }
            set
            {
                ngNum = value;
                NotifyPropertyChanged("NGNum");
            }
        }
        string ration;
        public string Ration
        {
            get { return ((okNum/ allNum)*100).ToString("f4"); }
            set
            {
                ration = value;
                NotifyPropertyChanged("Ration");
            }
        }
        double defectNum;
        public double DefectNum
        {
            get { return defectNum; }
            set
            {
                defectNum = value;
                NotifyPropertyChanged("DefectNum");
            }
        }

        public BindingList<ChipBinRecord> ChipsBinRecord = new BindingList<ChipBinRecord>();
        public BindingList<ChipDefectRecord> ChipsDefectRecord = new BindingList<ChipDefectRecord>();

        public void DisposeData()
        {
            ChipsBinRecord.Clear();
            ChipsDefectRecord.Clear();
        }
    }
    public class ChipBinRecord : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private void NotifyPropertyChanged(string propertyName = "")
        {
            try
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
            catch (Exception ex)
            {

            }
        }
        public ChipBinRecord(string bin, int num)
        {
            Bin = bin;
            Num = num;
        }

        string bin;
        [System.ComponentModel.DisplayName("BIN")]
        public string Bin
        {
            get
            {
                return bin;
            }
            set
            {
                bin = value;
                NotifyPropertyChanged("Bin");
            }
        }
        int num;
        [System.ComponentModel.DisplayName("数目")]
        public int Num
        {
            get { return num; }
            set
            {
                num = value;
                NotifyPropertyChanged("Num");
            }
        }
        string ration;
        [System.ComponentModel.DisplayName("比例")]
        public string Ration
        {
            get { return ration; }
            set
            {
                ration = value;
                NotifyPropertyChanged("Ration");
            }
        }
        public void CalRation(double num)
        {
            Ration = ((Num / num) * 100).ToString("f4");
        }
    }
    public class ChipDefectRecord : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private void NotifyPropertyChanged(string propertyName = "")
        {
            try
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
            catch (Exception ex)
            {

            }
        }
        public ChipDefectRecord(string name, int num)
        {
            Name = name;
            Num = num;
        }
        string name;
        [System.ComponentModel.DisplayName("名称")]
        public string Name
        {
            get { return name; }
            set
            {
                name = value;
                NotifyPropertyChanged("Name");
            }
        }

        int num;
        [System.ComponentModel.DisplayName("数目")]
        public int Num
        {
            get { return num; }
            set
            {
                num = value;
                NotifyPropertyChanged("Num");
            }
        }
        string ration;
        [System.ComponentModel.DisplayName("比例")]
        public string Ration
        {
            get { return ration; }
            set
            {
                ration = value;
                NotifyPropertyChanged("Ration");
            }
        }
        public void CalRation(double num)
        {
            Ration = ((Num / num) * 100).ToString("f4");
        }

        public Color color;
    }
}
