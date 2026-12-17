using DataStructureBase;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using WaferDisp;

namespace DataStructure
{

    [Serializable]
    public class ChipInfo : ChipInfoBase
    {

        /// <summary>
        /// 晶粒的角度
        /// </summary>
        public double AngleValue;

        //晶粒实际的物理坐标
        public double m_AxisRowWorld = 0.0;
        public double m_AxisColWorld = 0.0;


        public string ImagePath = "";
    
        public string WaferErrorLoca = "";
        public string WaferErrorReason = "";
     

        //是否已经外扩
        public bool isExpand = false;
        //外扩晶粒标记位
        public int ExpandLabel = 0;

        public int FontBin = 1;
        public string FontWaferErrorLoca = "";
        public int FontNGRegionColor = 0;
     
        public int BackBin = 1;
        public string BackWaferErrorLoca = "";
        public int BackNGRegionColor = 0;

        public List<string> WaferErrorLocaItem = new List<string>();


        public List<string> WaferErrorLocaBin = new List<string>();
        /// <summary>
        /// 是否进行复检判断过
        /// </summary>
        public bool IsReview { get; set; } = false;

        public List<DieTypeChipInfoCol> dieTypeChipCols = new List<DieTypeChipInfoCol>();

        public ChipInfo()
        {
            this.m_waferrow = 0;
            this.m_wafercol = 0;
            this.m_Bin = 0;
        }
        public ChipInfo(int row, int col)
            : this()
        {
            this.m_waferrow = row;
            this.m_wafercol = col;
        }
        public ChipInfo(TwoDIndex corrd, MapType type, int bin) : this()
        {
            this.m_waferrow = corrd.row;
            this.m_wafercol = corrd.col;

            this.m_Bin = bin;
        }
        public ChipInfo(int row, int col, List<string> errorItem, List<string> errorItemBin)
      : this()
        {
            this.m_waferrow = row;
            this.m_wafercol = col;
            foreach (string item in errorItem)
            {
                this.WaferErrorLocaItem.Add(item);
            }
            foreach (string item in errorItemBin)
            {
                this.WaferErrorLocaBin.Add(item);
            }
        }
        /// <summary>
        /// Clone拷贝函数，增加变量后需要在此处增加拷贝值
        /// </summary>
        /// <returns></returns>
        public new ChipInfo Clone()
        {
               
            ChipInfo chip = new ChipInfo();
            chip.Mcol_Pos = this.Mcol_Pos;
            chip.Mrow_Pos = this.Mrow_Pos;
         
            chip.m_AxisCollocal = this.m_AxisCollocal;
            chip.m_AxisRowlocal = this.m_AxisRowlocal;
            chip.m_Bin = this.m_Bin;
            chip.m_IsSortOK = this.m_IsSortOK;
         
            chip.m_wafercol = this.m_wafercol;
            chip.m_waferrow = this.m_waferrow;
            chip.NGRegionColor = this.NGRegionColor;
            chip.m_RowIndex = this.m_RowIndex;
            chip.m_ColIndex = this.m_ColIndex;
            chip.m_row_Image = this.m_row_Image;
            chip.m_col_Image = this.m_col_Image;
            chip.AngleValue = this.AngleValue;
            chip.m_AxisRowWorld = this.m_AxisRowWorld;
            chip.m_AxisColWorld = this.m_AxisColWorld;
            chip.ImagePath = this.ImagePath;
            chip.WaferErrorLoca = this.WaferErrorLoca;
            chip.WaferErrorReason = this.WaferErrorReason;
		    chip.isExpand=this.isExpand;

            //chip.FontBin = this.FontBin;
            //chip.FontWaferErrorLoca = this.FontWaferErrorLoca;
            //chip.FontNGRegionColor = this.FontNGRegionColor;

            //chip.BackBin = this.BackBin;
            //chip.BackWaferErrorLoca = this.BackWaferErrorLoca;
            //chip.BackNGRegionColor = this.BackNGRegionColor;

            foreach (string item in this.WaferErrorLocaItem)
            {
                chip.WaferErrorLocaItem.Add(item);
            }
            foreach (string item in this.WaferErrorLocaBin)
            {
                chip.WaferErrorLocaBin.Add(item);
            }
            foreach (DieTypeChipInfoCol item in dieTypeChipCols)
            {
               chip.dieTypeChipCols.Add(item);

            }
            return chip;
        }

        public override string ToString()
        {
            return string.Format("[{0},{1}] {2}", m_waferrow, m_wafercol, m_Bin);
        }
        public ChipInfo AutoCopyChip(DataStructureBase.ChipInfoBase chipBase)
        {
            ChipInfo chip = new ChipInfo();
            chip.Mcol_Pos = chipBase.Mcol_Pos;
            chip.Mrow_Pos = chipBase.Mrow_Pos;
            chip.m_AxisCollocal = chipBase.m_AxisCollocal;
            chip.m_AxisRowlocal = chipBase.m_AxisRowlocal;
            chip.m_Bin = chipBase.m_Bin;
            chip.m_IsSortOK = chipBase.m_IsSortOK;
            chip.m_wafercol = chipBase.m_wafercol;
            chip.m_waferrow = chipBase.m_waferrow;
            chip.NGRegionColor = chipBase.NGRegionColor;
            chip.m_RowIndex = chipBase.m_RowIndex;
            chip.m_ColIndex = chipBase.m_ColIndex;
            chip.m_row_Image = chipBase.m_row_Image;
            chip.m_col_Image = chipBase.m_col_Image;
  		    chip.isExpand = isExpand;
            return chip;
        }

        public void DisposeData()
        {
            WaferErrorLocaItem.Clear();
            WaferErrorLocaBin.Clear();
        }
        public void GetChipLocal(ChipInfo chipInfo)
        {
            this.m_RowIndex = chipInfo.m_RowIndex;
            this.m_ColIndex = chipInfo.m_ColIndex;
            this.m_row_Image = chipInfo.m_row_Image;
            this.m_col_Image = chipInfo.m_col_Image;
        }

    }

    public class DieTypeChipInfoCol
    {
        public DieTypeChipInfoCol() { }
        public  DieTypeChipInfoCol(string name,int color,int rowCount,int columnCount)
        {
            Name = name;
            Color = color;
            DieTypeRowCount = rowCount;
            DieTypeColumnCount = columnCount;
        }
        public string Name { get; set; }
        public int Color { get; set; }

        public int DieTypeRowCount { get; set; }
        public int DieTypeColumnCount { get; set; }

        public List<ChipInfo> Dies { get; set; } = new List<ChipInfo>();
    }
  
}
