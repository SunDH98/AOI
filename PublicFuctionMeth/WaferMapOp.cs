/**********************************************

      类 名 称:WaferMapOp
      命名空间:D_COW.Function
      创建时间:2021/5/6 17:31:59
      作    者:DingHW
      描    述：
      修改时间:
      修 改 人:
      版 本 号:v1.0.0

**********************************************/

using DataStructure;
using DataStructureBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WaferDisp;

namespace PublicFuctionMeth
{
    public class WaferMapOp
    {
        /// <summary>
        /// 对所有的晶元数据处理，生成对应的Map图
        /// </summary>
        /// <param name="WaferResultData"></param>
        /// <returns></returns>
        public static WaferMap UpdateWaterMap(List<ChipInfo> ChipInfoResultData, MapFormatSetting mMapFormatSetting)
        {


            WaferMap map = new WaferMap();
            try
            {
                //数量格式转换
                foreach (var mChipInfo in ChipInfoResultData)
                {
                    map.m_wafer_chipdata.Add(new ChipInfoBase(mChipInfo.m_waferrow, mChipInfo.m_wafercol, mChipInfo.m_Bin,mChipInfo.NGRegionColor));
                }

                //整理数据
                map.ArrangWaferPieBinArray(mMapFormatSetting.IsZero);

            }
            catch (Exception ex)
            {
            
            }
            return map;
        }

        /// <summary>
        /// 将晶粒列表转为带坐标的二维数组，并计算数目
        /// </summary>
        /// <param name="m_wafer_chipdata"></param>
        /// <param name="WaferChipinfoArray"></param>
        /// <param name="AOINum"></param>
        /// <param name="AOINGNum"></param>
        /// <param name="AOIOKNum"></param>
        public static void AddWaferPieBinArray(List<ChipInfo> m_wafer_chipdata, ref ChipInfo[,] WaferChipinfoArray,out double AOINum, out double AOINGNum, out double AOIOKNum)
        {
            AOINum = 0;
            AOINGNum = 0;
            AOIOKNum = 0;
            int m_wafer_min_row;
            int m_wafer_min_col;
            int m_wafer_max_row;
            int m_wafer_max_col;
        
            //Point originIndex = new Point();
            try
            {
                if (m_wafer_chipdata.Count < 1) return ;

                m_wafer_max_row = m_wafer_chipdata.Select(item => item.m_waferrow).Max();
                m_wafer_max_col = m_wafer_chipdata.Select(item => item.m_wafercol).Max();
                m_wafer_min_row = m_wafer_chipdata.Select(item => item.m_waferrow).Min();
                m_wafer_min_col = m_wafer_chipdata.Select(item => item.m_wafercol).Min();

                int Width = m_wafer_max_col - m_wafer_min_col + 1;
                int Height = m_wafer_max_row - m_wafer_min_row + 1;

                WaferChipinfoArray = new ChipInfo[Height, Width];

                int r, c;
              
                for (int i = 0; i < m_wafer_chipdata.Count; i++)
                {
                    r = m_wafer_chipdata[i].m_waferrow - m_wafer_min_row; //代表列
                    c = m_wafer_chipdata[i].m_wafercol - m_wafer_min_col; //da
              
                    //总数++
                    if (WaferChipinfoArray[r, c] == null)
                    {
                        WaferChipinfoArray[r, c] = m_wafer_chipdata[i];
                   
                        AOINum++;

                        if (WaferChipinfoArray[r, c].WaferErrorLoca != string.Empty)
                        {
                            AOINGNum++;
                        }
                        else
                        {
                            AOIOKNum++;
                        }
                    }
                    else
                    {
                        m_wafer_chipdata.RemoveAt(i);
                        i--;
                    }
                }
            }
            catch (Exception ex)
            {
            }
        }

        /// <summary>
        /// 统计Chips内的数目,并排除掉相同的晶粒
        /// </summary>
        /// <param name="m_wafer_chipdata"></param>
        /// <param name="WaferChipinfoArray"></param>
        /// <param name="AOINum"></param>
        /// <param name="AOINGNum"></param>
        /// <param name="AOIOKNum"></param>
        public static void AnalyzeWaferNum(List<ChipInfo> m_wafer_chipdata, out double AOINum, out double AOINGNum, out double AOIOKNum)
        {
            AOINum = 0;
            AOINGNum = 0;
            AOIOKNum = 0;
            int m_wafer_min_row;
            int m_wafer_min_col;
            int m_wafer_max_row;
            int m_wafer_max_col;
            if (m_wafer_chipdata.Count < 1) return;

            m_wafer_max_row = m_wafer_chipdata.Select(item => item.m_waferrow).Max();
            m_wafer_max_col = m_wafer_chipdata.Select(item => item.m_wafercol).Max();
            m_wafer_min_row = m_wafer_chipdata.Select(item => item.m_waferrow).Min();
            m_wafer_min_col = m_wafer_chipdata.Select(item => item.m_wafercol).Min();

            int Width = m_wafer_max_col - m_wafer_min_col + 1;
            int Height = m_wafer_max_row - m_wafer_min_row + 1;

            int[,] WaferChipinfoArray = new int[Height, Width];

            try
            {
                int r, c;

                for (int i = 0; i < m_wafer_chipdata.Count; i++)
                {
                    r = m_wafer_chipdata[i].m_waferrow - m_wafer_min_row; //代表列
                    c = m_wafer_chipdata[i].m_wafercol - m_wafer_min_col; //da

                    //总数++
                    if (WaferChipinfoArray[r, c] == 0)
                    {
                        WaferChipinfoArray[r, c] = 1;

                        AOINum++;

                        if (m_wafer_chipdata[i].WaferErrorLoca != string.Empty)
                        {
                            AOINGNum++;
                        }
                        else
                        {
                            AOIOKNum++;
                        }
                    }
                    else
                    {
                        m_wafer_chipdata.RemoveAt(i);
                        i--;
                    }
                }

            }
            catch (Exception ex)
            {
            }
        }


        /// <summary>
        /// 将边缘点的Bin值设为780
        /// </summary>
        /// <param name="WaferArray"></param>
        /// <param name="ChipInfoListList"></param>
        /// <param name="BorderRemove"></param>
        /// <param name="BorderBin"></param>
        public static void GenListWaferPieBinArray(ChipInfo[,] WaferArray, int BorderRemove, string BorderBin)
        {

            List<List<ChipInfo>> ChipInfoListList = new List<List<ChipInfo>>();
            for (int i = 0; i < WaferArray.GetLength(0); i++)
            {
                List<ChipInfo> ChipInfoList = new List<ChipInfo>();
                for (int j = 0; j < WaferArray.GetLength(1); j++)
                {
                    if (WaferArray[i, j] != null)
                        ChipInfoList.Add(WaferArray[i, j]);
                }
                ChipInfoListList.Add(ChipInfoList); //加入每一行数据
            }

            for (int i = 0; i < ChipInfoListList.Count; i++)
                for (int j = 0; j < ChipInfoListList[i].Count; j++)
                {
                    if (i < BorderRemove || i > ChipInfoListList.Count - 1 - BorderRemove || j < BorderRemove || j > ChipInfoListList[i].Count - 1 - BorderRemove) //将边缘点设为780
                    {
                        ChipInfoListList[i][j].m_Bin = int.Parse(BorderBin);
                        //ManageFlow.WaferNGCount++; //NG个数
                    }

                }
        }
    
    }
}
