using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Drawing;
using System.Runtime.InteropServices;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using System.Xml.Serialization;

namespace DataStructure
{
    [Serializable]
    public class MapFormatSetting
    {
        [Category("Prober Map")]
        [DisplayName("Map type")]
        [Description("current map type.")]
        public MapType MapType { get { return type; } set { type = value; } }

        [Category("Prober Map")]
        [DisplayName("First chip data row")]
        [Description("chip data starting row index.")]
        public int m_data_start_line_idx { get; set; }// chip data starting row index.
        [Category("Prober Map")]
        [DisplayName("X column")]
        [Description("index of row value in chip data line.")]
        public int m_x_idx { get; set; }//-1;// index of row value in chip data line.
        [Category("Prober Map")]
        [DisplayName("Y column")]
        [Description("index of column value in chip data line.")]
        public int m_y_idx { get; set; }//-1;// index of column value in chip data line.
        [Category("Prober Map")]
        [DisplayName("Bin column")]
        [Description("column index of bin value.")]
        public int m_bin_idx { get; set; }// column index of bin value

        [Category("Prober Map")]
        [DisplayName("Lot Number Row Index")]
        [Description("product model row index information .")]
        public int LotNumberRowIndex { get; set; }// column index of bin value

        [Category("Prober Map")]
        [DisplayName("Lot Number Column Index")]
        [Description("product model column index information .")]
        public int LotNumberColumnIndex { get; set; }// column index of bin value

        [Category("Prober Map")]
        [DisplayName("Lot Number ")]
        [Description("product model  information .")]
        public string LotNumber { get; set; }// column index of bin value


        [Category("Prober Map")]
        [DisplayName("Seperate symbel")]
        [Description("data values seperated with symbel.")]
        public string m_partition_symbol { get; set; }// data values seperated with symbel.

        [Category("File path")]
        [DisplayName("Prober Map folder")]
        [Description("prober file folder.")]
        [EditorAttribute(typeof(FilePathSelector), typeof(System.Drawing.Design.UITypeEditor))]
        public string m_prober_map_path { get; set; }

        [Category("File path")]
        [DisplayName("AOI Map folder")]
        [Description("AOI file folder.")]
        [EditorAttribute(typeof(FilePathSelector), typeof(System.Drawing.Design.UITypeEditor))]
        public string m_aoi_map_path { get; set; }

        [Category("File path")]
        [DisplayName("Sorter Map folder")]
        [Description("Sorter file folder.")]
        [EditorAttribute(typeof(FilePathSelector), typeof(System.Drawing.Design.UITypeEditor))]
        public string m_sorter_map_path { get; set; }


        public bool m_shift_enable = false;
        public int m_start_point_line_idx = 0;
        public int m_start_x = 0;
        public int m_start_y = 0;
        public int m_start_x_idx = 0;//-1;
        public int m_start_y_idx = 0;//-1;

        private int m_LotNumber = 0;


        private MapType type;

        [Category("Map direction")]
        public bool FlipX { get; set; }
        [Category("Map direction")]
        public bool FlipY { get; set; }


        
        List<BinColor> proberBinColors;
        [Category("Bin Colors")]
        [Browsable(true)]
        [DisplayName("Prober Bins")]
        [EditorBrowsable(EditorBrowsableState.Always)]
        public List<BinColor> ProberBinColors
        {
            get { return proberBinColors; }
            set
            {
                if (proberBinColors != value)
                {
                    proberBinColors = value;
                    proberBinColors.Sort((item1, item2) => item1.SortByBin(item2));
                }
            }
        }

        List<BinColor> aoiBinColors;
        [Category("Bin Colors")]
        [DisplayName("AOI Bins")]
        [Browsable(true)]
        [EditorBrowsable(EditorBrowsableState.Always)]
        public List<BinColor> AoiBinColors { get { return aoiBinColors; } set { aoiBinColors = value; } }

        List<BinColor> sorterBinColors;
        [Category("Bin Colors")]
        [DisplayName("Sorter Bins")]
        [Browsable(true)]
        [EditorBrowsable(EditorBrowsableState.Always)]
        public List<BinColor> SorterBinColors { get { return sorterBinColors; } set { sorterBinColors = value; } }

        [Category("Chip dimension")]
        [DisplayName("Width")]
        [Description("Phisical dimension of a chip.(mil)")]
        public float m_chipWidth { get; set; }
        [Category("Chip dimension")]
        [DisplayName("Height")]
        [Description("Phisical dimension of a chip.(mil)")]
        public float m_chipHeight { get; set; }

        public float GetChipLengthRatio()
        {
            return m_chipHeight / m_chipWidth;
        }

        public MapFormatSetting()
        {
            m_data_start_line_idx = 9;// chip data starting row index.
            m_x_idx = 1;//-1;// index of row value in chip data line.
            m_y_idx = 0;//-1;// index of column value in chip data line.
            m_bin_idx = 2;// column index of bin value
            m_partition_symbol = "\t";// data values seperated with symbel.
            m_chipWidth = 1f;
            m_chipHeight = 1f;
            FlipX = false;
            FlipY = false;
            aoiBinColors = new List<BinColor>();
            proberBinColors = new List<BinColor>();
            sorterBinColors = new List<BinColor>();
        }

        public Color GetColorByBin(MapType type, int bin)
        {
            switch (type)
            {
                case MapType.ProbeMap:
                    var obj = ProberBinColors.Find(item => item.Bin == bin);
                    if (obj == null) 
                        return Color.White; 
                        return obj.m_Color;
                case MapType.AoiMap:
                    //根据AOI的bin特征，对bin值进行二次处理
                    if (bin > 100 && bin < 150)
                    {
                        int Ones = bin % 10;//求个位数
                        bin = 100 + Ones;//bin值变为100-109，分别代表10,1，2，3,4,5,6,7,8,9区
                    }

                    var obj1 = AoiBinColors.Find(item => item.Bin == bin);
                    if (obj1 == null) 
                        return Color.White; 
                        return obj1.m_Color;
                case MapType.SorterMap:
                    var obj2 = SorterBinColors.Find(item => item.Bin == bin);
                    if (obj2 == null) 
                        return Color.White; 
                        return obj2.m_Color;
                default:
                    break;
            }
            return Color.White;
        }
    }

    [Serializable]//, StructLayout(LayoutKind.Sequential)]//, TypeConverter(typeof(ColorConverter)), DebuggerDisplay("{Bin and colors}")]
    public class BinColor
    {
        public int Bin { get; set; }
        [XmlIgnore()]
        public Color m_Color { 
            get { return StringToColor(colorString); } 
            set { colorString = ColorToString(value); } }
        public string colorString;
        [DisplayName("OK Bin")]
        public bool IsOKBin { get; set; }
        public BinColor()
        {
            colorString = "255,255,255,255";
            IsOKBin = true;
        }
        public override string ToString()
        {
            return string.Format("Bin# {0}:{1}", Bin, m_Color.Name);
        }
        public int SortByBin(BinColor b)
        {
            if(this.Bin > b.Bin)return 1;
            else if(this.Bin == b.Bin) return 0;
            else return -1;
        }



        public  string ColorToString(Color clr)
        {
            return string.Format("{0},{1},{2},{3}", clr.A, clr.R, clr.G, clr.B);
        }
        public  Color StringToColor(string clr)
        {
            int a, r, g, b;
            string[] pieces = clr.Split(new char[] { ',' });
            a = int.Parse(pieces[0]);
            r = int.Parse(pieces[1]);
            g = int.Parse(pieces[2]);
            b = int.Parse(pieces[3]);
            return Color.FromArgb(a, r, g, b);
        }
    }


    public class FilePathSelector : UITypeEditor
    {
        public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
        {
            return UITypeEditorEditStyle.Modal;
        }
        public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
        {
            var obj = provider.GetService(typeof(IWindowsFormsEditorService));
            if (obj != null)
            {
                FolderBrowserDialog dialog = new FolderBrowserDialog();                
                if (dialog.ShowDialog().Equals(DialogResult.OK))
                {
                    return dialog.SelectedPath;
                }
            }
            return value;
        }
    }
}
