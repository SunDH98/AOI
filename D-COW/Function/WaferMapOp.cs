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

namespace D_AOISystem
{
    public class WaferMapOp
    {
        /// <summary>
        /// 对所有的晶元数据处理，生成对应的Map图
        /// </summary>
        /// <param name="WaferResultData"></param>
        /// <returns></returns>
        public WaferMap UpdateWaterMap(List<ChipInfo> ChipInfoResultData)
        {


            WaferMap map = new WaferMap();
            try
            {
                //数量格式转换
                foreach (var mChipInfo in ChipInfoResultData)
                {
                    map.m_wafer_chipdata.Add(new ChipInfoBase(mChipInfo.m_waferrow, mChipInfo.m_wafercol, mChipInfo.m_Bin, mChipInfo.NGRegionColor)
                    { Mcol_Pos = mChipInfo.Mcol_Pos, Mrow_Pos = mChipInfo.Mrow_Pos, m_AxisRowlocal = mChipInfo.m_AxisRowlocal, m_AxisCollocal = mChipInfo.m_AxisCollocal,
                      m_RowIndex = mChipInfo.m_RowIndex, m_ColIndex = mChipInfo.m_ColIndex, m_row_Image = mChipInfo.m_row_Image, m_col_Image = mChipInfo.m_col_Image});
                }

                //整理数据
                map.ArrangWaferPieBinArray(HW.Instance.mMapFormatSetting1.IsZero);

            }
            catch (Exception ex)
            {
                Log.Error("生成map异常");
                Log.Exception(ex);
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
        public void AddWaferPieBinArray(List<ChipInfo> m_wafer_chipdata, ref ChipInfo[,] WaferChipinfoArray,out double AOINum, out double AOINGNum, out double AOIOKNum)
        {
            AOINum = 0;
            AOINGNum = 0;
            AOIOKNum = 0;
            int m_wafer_min_row;
            int m_wafer_min_col;
            int m_wafer_max_row;
            int m_wafer_max_col;
            //int BorderRemove = HW.Instance.combainFileParm.BorderRemove;
            //int BorderBin = HW.Instance.combainFileParm.BorderBin;
            //Point originIndex = new Point();
            try
            {
                if (m_wafer_chipdata.Count < 1) return ;

                m_wafer_max_row = m_wafer_chipdata.Select(item => item.m_waferrow).Max();
                m_wafer_max_col = m_wafer_chipdata.Select(item => item.m_wafercol).Max();
                m_wafer_min_row = m_wafer_chipdata.Select(item => item.m_waferrow).Min();
                m_wafer_min_col = m_wafer_chipdata.Select(item => item.m_wafercol).Min();

                //originIndex.X = -m_wafer_min_x;
                //originIndex.Y = -m_wafer_min_y;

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
                        //WaferChipinfoArray[r, c].m_waferrow = r;
                        //WaferChipinfoArray[r, c].m_wafercol = c;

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

                //GenListWaferPieBinArray(WaferChipinfoArray, BorderRemove, BorderBin); //将边缘点的Bin值设为780
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
            }
        }



        /// <summary>
        /// 将边缘点的Bin值设为780
        /// </summary>
        /// <param name="WaferArray"></param>
        /// <param name="ChipInfoListList"></param>
        /// <param name="BorderRemove"></param>
        /// <param name="BorderBin"></param>
        public static void GenListWaferPieBinArray(ChipInfo[,] WaferArray, int BorderRemove, int BorderBin)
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
                        ChipInfoListList[i][j].m_Bin = BorderBin;
                        //ManageFlow.WaferNGCount++; //NG个数
                    }

                }
        }
    
    }
}
