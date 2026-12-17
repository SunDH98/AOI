using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;

namespace InspectionSystem
{
    public enum DefectSortType
    {
        None,
        Area,
        Width,
        Height
    }
    public enum ReviewMapType
    {
        AOI,
        AOICombine,
    }
    public interface IDefectRecord
    {
        void AnalyzeDefect(CryInspectMes cryInspectMes, int regionNum, HObject defectJudgeRegion, CommonDatas commonDatas,InspectResult inspectResult);
    }

    public class CryRecordData
    {
        public CryRecordData() { }
        public CryRecordData(double matchRow,double matchColumn,double matchPhi)
        {
            this.MatchRow = matchRow;
            this.MatchColumn = matchColumn;
            this.MatchPhi = matchPhi;
        }
        public double MatchRow { get; set; }
        public double MatchColumn { get; set; }
        public double MatchPhi { get; set; }

        public int ShotRow { get; set; }
        public int ShotColumn { get; set; }
      
        public double WaferRow { get; set; }
   
        public double WaferCol { get; set; }

        public double WaferImageRow { get; set; }

        public double WaferImageCol { get; set; }


        public double CryAxisRow { get; set; }

        public double CryAxisCol { get; set; }

        public string FileName { get; set; } = "";

        public string RecipeName { get; set; } = "";

        public List<int> cameraIndexs = new List<int>();
        /// <summary>
        /// 晶粒瑕疵
        /// </summary>
        public List<CryDefectData> DefectDatas = new List<CryDefectData>();
        /// <summary>
        /// 过滤后晶粒瑕疵列表
        /// </summary>
        public List<CryDefectData> FilterDefectDatas = new List<CryDefectData>();

        [System.Xml.Serialization.XmlIgnore]
        public List<ColorPriority> ColorPrioritys = new List<ColorPriority>();
        public void DefectDataDeal(int displayNum, DefectSortType sortType)
        {
            switch (sortType)
            {
                case DefectSortType.None:
                    break;
                case DefectSortType.Area:
                    DefectDatas.Sort((x, y) =>
                    {
                        if (x.DefectArea > y.DefectArea)
                        {
                            return -1;
                        }
                        else
                        {
                            return 1;
                        }
                    });
                    break;
                case DefectSortType.Width:
                    DefectDatas.Sort((x, y) =>
                    {
                        if (x.DefectWidth > y.DefectWidth)
                        {
                            return -1;
                        }
                        else
                        {
                            return 1;
                        }
                    });
                    break;
                case DefectSortType.Height:
                    DefectDatas.Sort((x, y) =>
                    {
                        if (x.DefectHeight > y.DefectHeight)
                        {
                            return -1;
                        }
                        else
                        {
                            return 1;
                        }
                    });
                    break;
                default:
                    break;
            }
            if (displayNum < DefectDatas.Count)
            {
                List<CryDefectData> Defects = DefectDatas.GetRange(displayNum, DefectDatas.Count- displayNum);
                FilterDefectDatas.AddRange(Defects);
                foreach (CryDefectData item in Defects)
                {
                    ColorPriority p_color = ColorPrioritys.Find(s => s.DefectName.Equals(item.DefectName));
                    if (p_color!=null)
                    {
                        ColorPrioritys.Remove(p_color);
                    }
                }
                DefectDatas.RemoveRange(displayNum, DefectDatas.Count - displayNum);
            }
        }

        public void SetWaferPoint(int waferRow,int waferColumn)
        {
            this.WaferRow = waferRow;
            this.WaferCol = waferColumn;
            foreach (CryDefectData item in DefectDatas)
            {
                item.SetWaferPoint(waferRow, waferColumn);
            }
        }

        public void SetWaferImagePoint(double Row, double Column)
        {
            this.WaferImageRow = Row;
            this.WaferImageCol = Column;
           
        }
        public void SetCryAxisPoint(double Row, double Column)
        {
            CryAxisRow = Row;
            CryAxisCol = Column;

        }

        public void SetDefectColor(int color,int priority,string bin)
        {
            ColorPrioritys.Clear();
            foreach (CryDefectData item in DefectDatas)
            {
                ColorPrioritys.Add(new ColorPriority(color, priority, bin, item.DefectName));
            }
        }
       
        public void DisposeData()
        {
            cameraIndexs.Clear();
            DefectDatas.Clear();
        }


        public ColorPriority SetPriorityColor()
        {
            ColorPrioritys.Sort((a, b) =>
            {
                if (a.PriorityIndex > b.PriorityIndex)
                {
                    return 1;
                }
                else if(a.PriorityIndex <b.PriorityIndex)
                {
                    return -1;
                }
                else
                {
                    return 0;
                }
            });

            ColorPriority color = ColorPrioritys.FirstOrDefault();
            return color;
        }
        public void RemovePriorityColor(int color)
        {
            ColorPriority priority = ColorPrioritys.FirstOrDefault(s => s.Color == color);
            if (priority != null)
            {
                ColorPrioritys.Remove(priority);
            }
        }

        public void AddPriorityColor(int color, int priority,string bin,string defectName)
        {
            ColorPrioritys.Add(new ColorPriority(color, priority, bin, defectName));
        }

        public class ColorPriority
        {
            public ColorPriority() { }
            public ColorPriority(int color, int priority,string bin,string name)
            {
                Color = color;
                PriorityIndex = priority;
                Bin = bin;
                DefectName = name;
            }
            public int Color;
            public int PriorityIndex;
            public string Bin;
            public string DefectName;
        }

    }
    public class CryDefectData:INotifyPropertyChanged
    {
        public CryDefectData() { }
        public  CryDefectData(double centerRow,double centerColumn,string lightIndexName)
        {
            this.CenterRow = centerRow;
            this.CenterColumn = centerColumn;
            this.LightIndexName = lightIndexName;
        }
        [CategoryAttribute("基本参数"), DisplayName("晶粒行")]
        public int WaferRow { get; set; } = -1;
        [CategoryAttribute("基本参数"), DisplayName("晶粒列")]
        public int WaferColumn { get; set; } = -1;
        [CategoryAttribute("基本参数"), DisplayName("预判")]
        public bool IsCheck { get; set; } = false;

        public string mdefectName;
        [CategoryAttribute("基本参数"), DisplayName("瑕疵名称")]
        public string DefectName
        {
            get
            {
                return mdefectName;
            }
            set
            {
                mdefectName = value;
                NotifyPropertyChanged("DefectName");
            }
        } 


        [CategoryAttribute("基本参数"), DisplayName("瑕疵宽度")]
        public double DefectWidth { get; set; }
        [CategoryAttribute("基本参数"), DisplayName("瑕疵高度")]
        public double DefectHeight { get; set; }
        [CategoryAttribute("基本参数"), DisplayName("瑕疵面积")]
        public double DefectArea { get; set; }
        [CategoryAttribute("基本参数"), DisplayName("图像中心行坐标")]
        public double CenterRow { get; set; }
        [CategoryAttribute("基本参数"), DisplayName("图像中心列坐标")]
        public double CenterColumn { get; set; }
        [CategoryAttribute("基本参数"), DisplayName("物理中心行坐标")]
        public double DefectAxisRow { get; set; }
        [CategoryAttribute("基本参数"), DisplayName("物理中心列坐标")]
        public double DefectAxisColumn { get; set; }
        [CategoryAttribute("基本参数"), DisplayName("异常道次")]
        public int LightIndex { get; set; }
        [CategoryAttribute("基本参数"), DisplayName("异常道次名称")]
        public string LightIndexName { get; set; } = "";
        [CategoryAttribute("基本参数"), DisplayName("分类后瑕疵名")]
        public string ClassifyDefectName { get; set; } = "Bad";
        [CategoryAttribute("基本参数"), DisplayName("晶粒中心行坐标")]
        public double CryCenterRow { get; set; }
        [CategoryAttribute("基本参数"), DisplayName("晶粒中心列坐标")]
        public double CryCenterColumn { get; set; }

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

        public void SetDefectData(double width,double height,double area,int lightIndex)
        {
            this.DefectWidth = width;
            this.DefectHeight = height;
            this.DefectArea = area;
            this.LightIndex = lightIndex;
        }
        public void SetDefectCryPostion(double row, double col)
        {
            CryCenterRow = row;
            CryCenterColumn = col;
        }
        public void SetAxisData(double axisRow,double axisColumn)
        {
            this.DefectAxisRow = axisRow;
            this.DefectAxisColumn = axisColumn;
        }
        public void SetWaferPoint(int waferRow, int waferColumn)
        {
            this.WaferRow = waferRow;
            this.WaferColumn = waferColumn;
        }


    }
}
