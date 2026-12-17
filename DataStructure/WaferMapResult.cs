
namespace DataStructure
{
    using System;
    using System.Collections.Generic;

    public class WaferMapResult
    {
        private int m_Good;
        private int m_NG;
        private int m_Total;
        private double m_Yield;
        /// <summary>
        /// 键代表Bin值，键值代表该Bin值的个数
        /// </summary>
        private Dictionary<int, int> m_BinDistribution;
        public WaferMapResult()
        {
            m_BinDistribution = new Dictionary<int, int>();
        }
        public bool Checked = false;
        public void Reset()
        {
            m_Good = 0;
            m_NG = 0;
            m_Total = 0;
            m_Yield = 0;
            m_BinDistribution.Clear();
            Checked = false; 

        }
        /// <summary>
        /// 判断是什么类型的结果数据，例如点测还是AOI检测，汇总结果，NG，OK个数,周飞写
        /// </summary>
        /// <param name="map"></param>
        /// <param name="setting"></param>
        public void ZCalculate(WaferMap map, MapFormatSetting setting)
        {
            if (map == null) return;
            Reset();
            var obj = map.m_wafer_chipdata;
            m_Total = obj.Count;
            List<BinColor> arr=null;
            foreach (var item in obj)
            {
                if(map.MapType== MapType.AoiMap)
                {
                    if (!m_BinDistribution.ContainsKey(item.m_AoiBin)) 
                    {
                        m_BinDistribution.Add(item.m_AoiBin, 0);
                    }
                    m_BinDistribution[item.m_AoiBin]++;
                    if (arr == null) arr = setting.AoiBinColors;
                }
                else if(map.MapType == MapType.SorterMap)
                {
                    if (!m_BinDistribution.ContainsKey(item.m_Bin))
                    {
                        m_BinDistribution.Add(item.m_Bin, 0);
                    }
                    m_BinDistribution[item.m_Bin]++;
                    if (arr == null) arr = setting.SorterBinColors;

                }
                else
                {
                    if (!m_BinDistribution.ContainsKey(item.m_ProbeBin))
                    {
                        m_BinDistribution.Add(item.m_ProbeBin, 0);
                    }
                    m_BinDistribution[item.m_ProbeBin]++;
                    if (arr == null) arr = setting.ProberBinColors;
                }
            }
            foreach (var item in arr)
            {
                if (!item.IsOKBin && m_BinDistribution.ContainsKey(item.Bin)) 
                    m_NG += m_BinDistribution[item.Bin]; 
            }
            Checked = true;
        }


        /// <summary>
        /// 判断是什么类型的结果数据，例如点测还是AOI检测，汇总结果，NG，OK个数,ZYH改的
        /// </summary>
        /// <param name="map"></param>
        /// <param name="setting"></param>
        public void Calculate(WaferMap map, MapFormatSetting setting)
        {
            if (map == null) return;
            Reset();
            map.MapType = setting.MapType;
            var obj = map.m_wafer_chipdata;
            m_Total = obj.Count;
            List<BinColor> arr = null;
            foreach (var item in obj)
            {
                if (map.MapType == MapType.AoiMap)
                {
                    if (!m_BinDistribution.ContainsKey(item.m_AoiBin))
                    {
                        m_BinDistribution.Add(item.m_AoiBin, 0);
                    }
                    m_BinDistribution[item.m_AoiBin]++;
                    if (arr == null) arr = setting.AoiBinColors;
                }
                else if (map.MapType == MapType.SorterMap)
                {
                    if (!m_BinDistribution.ContainsKey(item.m_Bin))
                    {
                        m_BinDistribution.Add(item.m_Bin, 0);
                    }
                    m_BinDistribution[item.m_Bin]++;
                    if (arr == null) arr = setting.SorterBinColors;

                }
                else
                {
                    if (!m_BinDistribution.ContainsKey(item.m_ProbeBin))
                    {
                        m_BinDistribution.Add(item.m_ProbeBin, 0);
                    }
                    m_BinDistribution[item.m_ProbeBin]++;
                    if (arr == null) arr = setting.ProberBinColors;
                }
            }
            foreach (var item in arr)
            {
                if (!item.IsOKBin && m_BinDistribution.ContainsKey(item.Bin))
                    m_NG += m_BinDistribution[item.Bin];
            }
            Checked = true;
        }

        public Dictionary<int, int> GetBinDistribution()
        {
            if(!Checked)return null;
            return m_BinDistribution;
        }
        public StatisticsResult GetStatistics()
        {
            return new StatisticsResult()
            {
                total = m_Total,
                failed = m_NG,
            };
        }

        public int Good {
            get { return m_Total - m_NG; }
        }

        public int NG {
            get{return this.m_NG;}}

        public int Total {
            get{return this.m_Total;}}

        public double Yield{
            get { return 1 - (double)m_NG / m_Total; }
        }
    }


    public struct StatisticsResult
    {
        public long total;
        public long failed;
        public long passed { get { return total - failed; } }
        public float yeild { get { if (total == 0)return 0; return 1 - failed / total; } }
    }
}
