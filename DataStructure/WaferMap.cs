using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DataStructure
{
    public class WaferMap : IDisposable//<T> where T : struct,IComparable
    {   
        public void ResetMap()
        {
            binArray = new int[m_WaferPieBinArrayHeight, m_WaferPieBinArrayWidth];
        }

        private MapType type;
        public MapType MapType { get { return type; } set { type = value; } }


        public List<ChipInfo> m_wafer_chipdata = new List<ChipInfo>();
        public bool m_shift_active = false;

        public string m_load_filename;

        public int[] m_WaferPieBinArray = null;

        private int[,] binArray;
        public int[,] BinArray { get { return binArray; } }


        public int m_shift_x = 0;
        public int m_shift_y = 0;

        
        public int m_wafer_min_x;
        public int m_wafer_min_y;
        public int m_wafer_max_x;
        public int m_wafer_max_y;

        public int m_WaferPieBinArrayHeight;
        public int Rows { get { return m_WaferPieBinArrayHeight; } }

        public int m_WaferPieBinArrayWidth;
        public int Columns { get { return m_WaferPieBinArrayWidth; } }

        int MaxSize = 2000;



        public string WaferID { get; set; }
        public string LotID { get; set; }
        public string NullBin { get; set; }//FF

        public DateTime CreateDate { get; set; }
        private TwoDIndex originIndex = new TwoDIndex();
        public TwoDIndex OriginIndex { get { return originIndex; } set { originIndex = value; } }
        //public TwoDIndex OriginIdx { get; set; }



        public WaferMapResult GetMapStatisticsResult()
        {
            //WaferMapResult rlt = new WaferMapResult();
            int total, ok, fail;
            total = this.m_wafer_chipdata.Count;
            return null;
        }
        public bool CheckBoundary(TwoDIndex indx)
        {
            if(indx.x<m_wafer_min_x || indx.x>m_wafer_max_x || indx.y< m_wafer_min_y|| indx.y> m_wafer_max_y)
            {
                return false;
            }
            return true;
        }

        public void ArrangWaferPieBinArray()
        {
            try
            {
                if (m_wafer_chipdata.Count < 1) return;

                this.m_wafer_max_x = m_wafer_chipdata.Select(item => item.m_waferrow).Max();
                this.m_wafer_max_y = m_wafer_chipdata.Select(item => item.m_wafercol).Max();
                this.m_wafer_min_x = m_wafer_chipdata.Select(item => item.m_waferrow).Min();
                this.m_wafer_min_y = m_wafer_chipdata.Select(item => item.m_wafercol).Min();

                originIndex.x = -m_wafer_min_x;
                originIndex.y = -m_wafer_min_y;


                this.m_WaferPieBinArrayHeight = (this.m_wafer_max_x - this.m_wafer_min_x) + 1;
                this.m_WaferPieBinArrayWidth = (this.m_wafer_max_y - this.m_wafer_min_y) + 1;

                binArray = new int[MaxSize, MaxSize];

                int r, c;
                for (int i = 0; i < m_wafer_chipdata.Count; i++)
                {
                    r = m_wafer_chipdata[i].m_waferrow + originIndex.x; //代表列
                    c = m_wafer_chipdata[i].m_wafercol + originIndex.y; //da
                    //if (type == MapType.AoiMap)
                    //     binArray[r,c] = m_wafer_chipdata[i].m_AoiBin;
                    //else if (type == MapType.ProbeMap)
                    //     binArray[r,c] = m_wafer_chipdata[i].m_ProbeBin;
                    //else
                    binArray[r, c] = m_wafer_chipdata[i].m_Bin;                   

                }
                originIndex.x = 0;
                originIndex.y = 0;
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        ~WaferMap()
        {

            this.m_wafer_min_x = Int32.MaxValue;
            this.m_wafer_min_y = Int32.MaxValue;
            this.m_wafer_max_x = Int32.MinValue;
            this.m_wafer_max_y = Int32.MinValue;

            this.m_shift_x = 0;
            this.m_shift_y = 0;
            this.m_wafer_chipdata.Clear();
            if (this.m_WaferPieBinArray != null)
            {
                Array.Clear(this.m_WaferPieBinArray, 0, this.m_WaferPieBinArray.Length);
                this.m_WaferPieBinArray = null;
            }
        }

        public ChipInfo GetLEDInfo(int idx)
        {
            ChipInfo info = new ChipInfo();
            info = (ChipInfo)this.m_wafer_chipdata[idx].Clone();
            if (this.m_shift_active)
            {
                info.m_waferrow -= this.m_shift_x;
                info.m_wafercol -= this.m_shift_y;
            }
            return info;
        }
        public int GetLEDBin(TwoDIndex idx)
        {
            int c = idx.x + originIndex.x;
            int r = idx.y + originIndex.y;
            return binArray[r,c];
        }

        public ChipInfo GetLEDInfo(int shift_x, int shift_y)
        {
            Predicate<ChipInfo> match = null;
            Predicate<ChipInfo> predicate2 = null;
            ChipInfo info = null;
            if (this.m_shift_active)
            {
                if (match == null)
                {
                    match = item => ((item.m_waferrow - this.m_shift_x) == shift_x) && ((item.m_wafercol - this.m_shift_y) == shift_y);
                }
                int num = this.m_wafer_chipdata.FindIndex(match);
                if (num >= 0)
                {
                    info = (ChipInfo)this.m_wafer_chipdata[num].Clone();
                }
            }
            else
            {
                if (predicate2 == null)
                {
                    predicate2 = item => (item.m_waferrow == shift_x) && (item.m_wafercol == shift_y);
                }
                int num2 = this.m_wafer_chipdata.FindIndex(predicate2);
                if (num2 >= 0)
                {
                    info = (ChipInfo)this.m_wafer_chipdata[num2].Clone();
                }
            }
            if ((info != null) && this.m_shift_active)
            {
                info.m_waferrow -= this.m_shift_x;
                info.m_wafercol -= this.m_shift_y;
            }
            return info;
        }

        public int GetLEDCount()
        {
            return this.m_wafer_chipdata.Count;
        }



        public bool LoadDefault()
        {
            this.m_wafer_min_x = Int32.MaxValue;
            this.m_wafer_min_y = Int32.MaxValue;
            this.m_wafer_max_x = Int32.MinValue;
            this.m_wafer_max_y = Int32.MinValue;
            this.m_shift_active = false;
            this.m_shift_x = 0;
            this.m_shift_y = 0;
            if (this.m_WaferPieBinArray != null)
            {
                Array.Clear(this.m_WaferPieBinArray, 0, this.m_WaferPieBinArray.Length);
                this.m_WaferPieBinArray = null;
            }
            if (this.m_wafer_chipdata != null)
            {
                this.m_wafer_chipdata.Clear();
            }
            this.m_wafer_chipdata = new List<ChipInfo>();
            return true;
        }



        public bool MirrorMap(bool bMirrowX, bool bMirrowY)
        {
            if (!bMirrowX && !bMirrowY)
            {
                return true;
            }
            try
            {
                int num = 1;
                int num2 = 1;
                if (bMirrowX)
                {
                    num = -1;
                }
                if (bMirrowY)
                {
                    num2 = -1;
                }
                for (int i = 0; i < this.m_wafer_chipdata.Count; i++)
                {
                    ChipInfo local1 = this.m_wafer_chipdata[i];
                    local1.m_waferrow *= num;
                    ChipInfo local2 = this.m_wafer_chipdata[i];
                    local2.m_wafercol *= num2;
                }
                this.RecalculateLedInfo();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public void RecalculateLedInfo()
        {
            this.m_wafer_min_x = Int32.MaxValue;
            this.m_wafer_min_y = Int32.MaxValue;
            this.m_wafer_max_x = Int32.MinValue;
            this.m_wafer_max_y = Int32.MinValue;

            foreach (ChipInfo info in this.m_wafer_chipdata)
            {
                if (info.m_waferrow < this.m_wafer_min_x)
                {
                    this.m_wafer_min_x = info.m_waferrow;
                }
                if (info.m_wafercol < this.m_wafer_min_y)
                {
                    this.m_wafer_min_y = info.m_wafercol;
                }
                if (info.m_waferrow > this.m_wafer_max_x)
                {
                    this.m_wafer_max_x = info.m_waferrow;
                }
                if (info.m_wafercol > this.m_wafer_max_y)
                {
                    this.m_wafer_max_y = info.m_wafercol;
                }

            }
            this.ArrangWaferPieBinArray();
        }

        

        public bool RotateMap(int nRotateType)
        {
            if (nRotateType == 0)
            {
                return true;
            }
            try
            {
                int x = 0;
                int y = 0;
                for (int i = 0; i < this.m_wafer_chipdata.Count; i++)
                {
                    x = this.m_wafer_chipdata[i].m_waferrow;
                    y = this.m_wafer_chipdata[i].m_wafercol;
                    switch (nRotateType)
                    {
                        case 1:
                            this.m_wafer_chipdata[i].m_waferrow = -y;
                            this.m_wafer_chipdata[i].m_wafercol = x;
                            break;

                        case 2:
                            this.m_wafer_chipdata[i].m_waferrow = -x;
                            this.m_wafer_chipdata[i].m_wafercol = -y;
                            break;

                        case 3:
                            this.m_wafer_chipdata[i].m_waferrow = y;
                            this.m_wafer_chipdata[i].m_wafercol = -x;
                            break;
                    }
                }
                this.RecalculateLedInfo();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public void Dispose()
        {
            binArray = null;
            GC.SuppressFinalize(this);
        }
    }
    public struct TwoDIndex
    {
        public int x;
        public int y;

        public static TwoDIndex Empty()
        {
            return new TwoDIndex();
        }
        public TwoDIndex(int _x,int _y)
        {
            x=_x; y=_y;
        }
        public override string ToString()
        {
            return string.Format("{0},{1}", x, y);
        }
    }
}