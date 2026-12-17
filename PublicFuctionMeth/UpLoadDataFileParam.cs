using DataStructure;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;
using WaferEditor;

namespace PublicFuctionMeth
{
    public enum FileType
    {
        Report,
        Probe,
        OCRImg,
        Measure,
        MeasureReoprt,
        //下方枚举顺序不能改动，与显示Map有关
        AOIMapImg,
        CombineMapImg,
        CombineOKMapImg,
        OriMapImg,
        FilterCombineMapImg,
    }

    public enum FileDataType
    {
        批号,
        站点,
        工序,
        品名,
        机台ID,
        操作员ID,
    }
    public class UpLoadDataFileParam
    {
        public enum UploadNGCryType
        {
            常规上传,
            压缩上传,
            并行上传
        }

        [XmlIgnore]
        private static string paramFileName = "UpLoadDataFileParam.xml";
        [CategoryAttribute("保存文件配置"), DisplayName("参数文件名")]
        public static string ParamFileName
        {
            get
            {
                return paramFileName;
            }
        }

        [CategoryAttribute("基本参数"), DisplayName("盒料层数")]
        public int CassetWaferNum { get; set; } = 25;
        [CategoryAttribute("基本参数"), DisplayName("顺序比对")]
        public bool OrderCompare { get; set; } = true;
        [CategoryAttribute("基本参数"), DisplayName("匹配ID")]
        public bool FindMatchID { get; set; } = false;


        [CategoryAttribute("进站抛文件设置"), DisplayName("启用抛文件进站")]
        public bool WriteFileToEnterStation { get; set; } = false;
        [CategoryAttribute("进站抛文件设置"), DisplayName("进站文件后缀名")]
        public string EnterFileSuffix { get; set; } = ".txt";
        [CategoryAttribute("进站抛文件设置"), DisplayName("路径")]
        public string WriteFileToEnterStationPath { get; set; } = "C:\\";
        [CategoryAttribute("进站抛文件设置"), DisplayName("进站文件内容")]
        public List<FileDataType> EnterFilefileDataTypes { get; set; } = new List<FileDataType>();




        [CategoryAttribute("出站抛文件设置"), DisplayName("启用抛文件出站")]
        public bool WriteFileToOutStation { get; set; } = false;
        [CategoryAttribute("出站抛文件设置"), DisplayName("出站文件后缀名")]
        public string OutFileSuffix { get; set; } = ".txt";
        [CategoryAttribute("出站抛文件设置"), DisplayName("路径")]
        public string WriteFileToOutStationPath { get; set; } = "C:\\";
        [CategoryAttribute("出站抛文件设置"), DisplayName("出站文件内容")]
        public List<FileDataType> OutFilefileDataTypes { get; set; } = new List<FileDataType>();
        [CategoryAttribute("出站抛文件设置"), DisplayName("出站文件延迟输出(s)")]
        public int OutFileDelay { get; set; } = 10;


        [Category("1-抽料片检测功能设置")]
        [DisplayName("开启抽检料层功能")]
        public bool UseInspectControl { get; set; } = false;
        /// <summary>
        /// 抽检料片点位设置
        /// </summary>
        public List<string> InspectLoca = new List<string>();
        [Category("1-抽料片检测功能设置")]
        [DisplayName("抽检料层片点位")]
        public string InspectLocaDisp
        {
            get
            {
                string s = "";
                foreach (string item in InspectLoca)
                {
                    s += item;
                }
                return s;
            }
        }


        [Category("2-单片点位抽检功能设置")]
        [DisplayName("是否进行抽检")]
        public bool IsUseSpotCheck { get; set; } = false;
        /// <summary>
        /// 默认初始化9个值
        /// </summary>
        [Browsable(false)]
        public List<WaferEditor.CParamSpotCheck> SpotCheckLoca { get; set; } = new List<WaferEditor.CParamSpotCheck>();

        [Category("2-单片点位抽检功能设置")]
        [DisplayName("抽检料片点位信息")]
        public List<WaferEditor.CParamSpotCheck> SpotChecksDisp
        {
            get
            {
                List<WaferEditor.CParamSpotCheck> SpotChecks = new List<WaferEditor.CParamSpotCheck>();
                foreach (WaferEditor.CParamSpotCheck item in SpotCheckLoca)
                {
                    SpotChecks.Add(item);
                }
                return SpotChecks;
            }
        }

        [Category("3-多档合一功能设置")]
        [DisplayName("开启多档合一功能")]
        public bool UseCombinesControl { get; set; } = false;
        [Category("3-多档合一功能设置")]
        [DisplayName("合档站点集合")]
        public List<CombineStationMes> combineStationMes { get; set; } = new List<CombineStationMes>();
        [Category("3-多档合一功能设置")]
        [DisplayName("启动延时(5)")]
        public int StartDelay { get; set; } = 5;


        #region 上传配置
        //[CategoryAttribute("上传配置"), DisplayName("整批上传")]
        //public bool IsUploadWhenAll { get; set; } = false;
        //[CategoryAttribute("上传配置"), DisplayName("判断抽测数")]
        //public bool IsJudgeInspectNum { get; set; } = false;
        //[CategoryAttribute("上传配置"), DisplayName("判断量测数")]
        //public bool IsJudgeAlignNum { get; set; } = false;
        //[CategoryAttribute("上传配置"), DisplayName("是否上传")]
        //public bool IsUpload { get; set; } = false;

        [CategoryAttribute("上传配置"), DisplayName("文件上传标志")]
        public List<NeedFile> NeedFiles { get; set; } = new List<NeedFile>();

        [CategoryAttribute("上传配置"), DisplayName("NG时部分文件上传标志")]
        public List<NeedFile> NGNeedFiles { get; set; } = new List<NeedFile>();
        [CategoryAttribute("上传配置"), DisplayName("上传文件寻找数")]
        public int UploadFileFindCount { get; set; } = 5;

        [CategoryAttribute("NG晶粒小图"), DisplayName("是否上传")]
        public bool IsUploadNGCryImg { get; set; } = false;
        [CategoryAttribute("NG晶粒小图"), DisplayName("上传路径")]
        public string UploadNGCryImgPath { get; set; } = "D:\\CryNGImg";
        [CategoryAttribute("NG晶粒小图"), DisplayName("上传方式")]
        public UploadNGCryType mUploadNGCryType { get; set; } = UploadNGCryType.常规上传;
        [CategoryAttribute("NG晶粒小图"), DisplayName("NG筛选仅合档后来源OKAOING")]
        public bool FilterImgWhenCombine { get; set; } = false;
        [CategoryAttribute("卡控报表上传"), DisplayName("是否卡控")]
        public bool IsJudgeReportToUpload { get; set; } = false;
        [CategoryAttribute("卡控报表上传"), DisplayName("卡控项")]
        public List<JudgeReportFileParam> JudgeReportFileParams { get; set; } = new List<JudgeReportFileParam>();
        #endregion

        public class JudgeReportFileParam
        {
            public JudgeReportFileParam() { }
            [CategoryAttribute("卡控参数"), DisplayName("卡控报表类型")]
            public FileType JudgeFileType { get; set; } = FileType.Report;
            [CategoryAttribute("卡控参数"), DisplayName("卡控报表标志位")]
            public string JudgeFileFlag { get; set; } = "ReportFlag1";
            [CategoryAttribute("卡控报表项"), DisplayName("卡控报表数据项")]
            public List<JudgeReportData> JudgeDatas { get; set; } = new List<JudgeReportData>();
            [CategoryAttribute("卡控报表项"), DisplayName("不上抛报表项")]
            public List<UnUploadFile> UnUploadFiles { get; set; } = new List<UnUploadFile>();

            public class JudgeReportData
            {
                [CategoryAttribute("报表项"), DisplayName("卡控数据行")]
                public int Row { get; set; } = 0;
                [CategoryAttribute("报表项"), DisplayName("卡控数据列")]
                public int Col { get; set; } = 0;
                [CategoryAttribute("报表项"), DisplayName("是否卡控数据整列")]
                public bool IsAllCol { get; set; } = false;
                [CategoryAttribute("报表项"), DisplayName("卡控方式")]
                public JudgeType judgeType { get; set; } = JudgeType.小于;
                [CategoryAttribute("报表项"), DisplayName("卡控范围")]
                public double JudgeRange { get; set; } = 0;
                [CategoryAttribute("报表项"), DisplayName("卡控字符")]
                public string JudgeChar { get; set; } = "";
                //public double JudgeString { get; set; } 
            }
            public enum JudgeType
            {
                大于,
                大于等于,
                小于,
                小于等于,
                等于,
                字符型包含,
                字符型等于,
            }

            public class UnUploadFile
            {
                [CategoryAttribute("不上抛参数"), DisplayName("文件类型")]
                public FileType fileType { get; set; } = FileType.Probe;
                [CategoryAttribute("不上抛参数"), DisplayName("文件标志位")]
                public string fileFlag { get; set; } = "Probe";
            }
        }


        [TypeConverter(typeof(NeedFileListConvertor))]
        public class NeedFile : INotifyPropertyChanged
        {
            public enum UploadFileEncodingType
            {
                UTF7,
                BigEndianUnicode,
                Unicode,
                Default,
                ASCII,
                UTF8,
                UTF32,
                UTF8_BOM
            }
            public NeedFile() { }
            public NeedFile(string fileFlag)
            {
                this.FileFlag = fileFlag;
            }

            [CategoryAttribute("基本参数"), DisplayName("文件需上传")]
            public bool NeedUpload { get; set; } = false;

            [CategoryAttribute("基本参数"), DisplayName("属于量测文件")]
            public bool CanExitSkip { get; set; } = false;

            [CategoryAttribute("基本参数"), DisplayName("统一文件数据")]
            public bool SaveOnSameFile { get; set; } = false;

            [CategoryAttribute("上传参数"), DisplayName("上传路径")]
            public List<FileUploadMes> UploadPaths { get; set; } = new List<FileUploadMes>();
            //[CategoryAttribute("上传参数"), DisplayName("NG上传路径")]
            //public List<FileUploadMes> NGUploadPaths { get; set; } = new List<FileUploadMes>();
            [CategoryAttribute("上传参数"), DisplayName("上传时添加进已有文件")]
            public bool AppendTofile { get; set; } = false;
            [CategoryAttribute("上传参数"), DisplayName("压缩后上传")]
            public bool UploadFileAferZIP { get; set; } = false;



            private bool hignSetting = false;
            [CategoryAttribute("更多"), DisplayName("高级设置")]
            [XmlIgnore]
            public bool HighSetting
            {
                get { return hignSetting; }
                set
                {
                    hignSetting = value;
                    OnPropertyChange("HighSetting");
                }
            }



            [CategoryAttribute("文件操作参数"), DisplayName("类型文件")]

            public FileType FileType { get; set; }

            [CategoryAttribute("文件操作参数"), DisplayName("文件匹对标志")]
            public string FileFlag { get; set; } = "Flag";



            public UploadFileEncodingType uploadFileEncodingType = UploadFileEncodingType.Default;



            [CategoryAttribute("文件操作参数"), DisplayName("修改文件编码格式")]
            public UploadFileEncodingType UploadFileEncodingTypes
            {
                get { return uploadFileEncodingType; }
                set
                {
                    uploadFileEncodingType = value;
                }
            }


            [CategoryAttribute("文件操作参数"), DisplayName("文件名包含WaferID")]
            public bool NameContainWaferID { get; set; } = false;

            [CategoryAttribute("文件操作参数"), DisplayName("搜寻次数")]
            public int FindFileNum { get; set; } = 3;

            [CategoryAttribute("文件操作参数"), DisplayName("文件名使用过渡ID")]
            public bool NameContainTranWaferID { get; set; } = false;

            [CategoryAttribute("文件操作参数"), DisplayName("文件中包含WaferID数据的位置")]
            public List<WaferIDDataLoca> waferIDDataLocas { get; set; } = new List<WaferIDDataLoca>();


            public class WaferIDDataLoca
            {
                public WaferIDDataLoca() { }
                public WaferIDDataLoca(int rowIndex, int columnIndex)
                {
                    this.RowIndex = rowIndex;
                    this.ColumnIndex = columnIndex;
                }
                [DisplayName("片号ID行索引")]
                public int RowIndex { get; set; }
                [DisplayName("片号ID列索引")]
                public int ColumnIndex { get; set; }
                [DisplayName("替换过渡ID")]
                public bool InstallTranID { get; set; }
                [DisplayName("修改所有行")]
                public bool ChangeAllColumn { get; set; }
                [DisplayName("存在芯片刻号")]
                public bool IsExitICChipID { get; set; }
                [DisplayName("芯片刻号行索引")]
                public int ChipIDRowIndex { get; set; }
                [DisplayName("芯片刻号列索引")]
                public int ChipIDColIndex { get; set; }
            }
            public class FileUploadMes
            {
                public enum AppendType
                {
                    片号,
                    站点,
                    品名,
                    批号,
                    年月,
                    年月日,
                    机台号,

                }

                public FileUploadMes()
                {

                }
                public FileUploadMes(string describe, string path)
                {
                    Describe = describe;
                    UploadPath = path;
                }
                [DisplayName("路径描述")]
                public string Describe { get; set; } = "路径描述";
                [DisplayName("上传路径")]
                public string UploadPath { get; set; } = "D:\\";

                [DisplayName("文件层配置")]
                public List<AppendType> appTypes { get; set; } = new List<AppendType>();

                [DisplayName("路径增加文件层")]
                public bool AddDayTime { get; set; } = false;

                public override string ToString()
                {
                    return Describe + "||" + UploadPath;
                }

            }
            public override string ToString()
            {
                return "Type:" + FileType.ToString() + "||FLAG:" + FileFlag;
            }

            public event PropertyChangedEventHandler PropertyChanged;
            public void OnPropertyChange(string name)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
            }
        }


        public class NeedFileListConvertor:TypeConverter
        {
            public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes)
            {
                 NeedFile needFiles=value as NeedFile;

                if (needFiles==null)
                {
                    return base.GetProperties(context, value, attributes);
                }

                var properties = TypeDescriptor.GetProperties(value, attributes);

                NeedFile file = value as NeedFile;

                var filterProperty = new List<PropertyDescriptor>();

                foreach (PropertyDescriptor item in properties)
                {
                    if (item.Name==nameof(NeedFile.NeedUpload)||
                        item.Name==nameof(NeedFile.HighSetting)||
                        item.Name==nameof(NeedFile.UploadPaths)
                        )
                    {
                        filterProperty.Add(item);
                    }
                    else if (file.HighSetting)
                    {
                        filterProperty.Add(item);
                    }
                }

                return new PropertyDescriptorCollection(filterProperty.ToArray());

            }
            public override bool GetPropertiesSupported(ITypeDescriptorContext context)
            {
                return true;
            }
        }
       

        public class CombineStationMes
        {
            [DisplayName("站点名")]
            public string StationName { get; set; } = "AOI";
        }
        
   
        public bool SaveParam(UpLoadDataFileParam upLoadDataFileParam,string path)
        {
            string paramFilePath = path + "\\" + paramFileName;
         
            return XMLSerializer<UpLoadDataFileParam>.Save(upLoadDataFileParam, paramFilePath);
        }
        public static bool Load(string fileDir, out UpLoadDataFileParam item,out string mes)
        {
            item = null;
            mes = "";
            try
            {
                string  paramFilePath = fileDir + "\\" + paramFileName;
            
                XmlSerializer xs = new XmlSerializer(typeof(UpLoadDataFileParam));
                if (File.Exists(paramFilePath))
                {
                    Stream stream = new FileStream(paramFilePath, FileMode.Open, FileAccess.Read, FileShare.Read);
                    item = xs.Deserialize(stream) as UpLoadDataFileParam;
                    stream.Close();
                }
                else
                {
                    mes += "加载上传参数文件路径不存在，位置:" + fileDir;
                    return false;
                }
           
                return true;
            }
            catch (Exception ex)
            {
                mes += "加载上传参数文件异常，加载位置:" + fileDir +"|||"+ ex.Message;
                return false;
            }
        
        }
        public static UpLoadDataFileParam Load(string fileDir)
        {
            try
            {
            
                string paramFilePath = fileDir + "\\" + paramFileName;

                XmlSerializer xs = new XmlSerializer(typeof(UpLoadDataFileParam));
                UpLoadDataFileParam item = null;
                if (File.Exists(paramFilePath))
                {
                    Stream stream = new FileStream(paramFilePath, FileMode.Open, FileAccess.Read, FileShare.Read);
                    item = xs.Deserialize(stream) as UpLoadDataFileParam;
                    stream.Close();
                }
                else
                {
                    System.Windows.Forms.MessageBox.Show("加载上传参数文件路径不存在，位置:" + fileDir);
                    item = new UpLoadDataFileParam();
                }

                return item;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("加载上传参数文件异常，加载位置:" + fileDir);
                System.Windows.Forms.MessageBox.Show("加载上传参数文件异常" + ex.ToString());
                return null;
            }

        }
    }
}
