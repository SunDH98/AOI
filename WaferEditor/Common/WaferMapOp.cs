using DataStructure;
using DataStructureBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WaferDisp;

namespace WaferEditor.Common
{
    public class WaferMapOp
    {
        public WaferMapOp( LogNetD.ILogNet logNet = null)
        {
            mlogNet = logNet;
        }
        LogNetD.ILogNet mlogNet = null;
       
        public WaferMap UpdateWaterMap(List<ChipInfo> ChipInfoResultData, MapFormatSetting mapFormatSetting)
        {
            WaferMap map = new WaferMap();
            try
            {
                //数量格式转换
                foreach (var mChipInfo in ChipInfoResultData)
                {
                    map.m_wafer_chipdata.Add(new ChipInfoBase(mChipInfo.m_waferrow, mChipInfo.m_wafercol, mChipInfo.m_Bin, mChipInfo.NGRegionColor)
                    {
                        Mcol_Pos = mChipInfo.Mcol_Pos,
                        Mrow_Pos = mChipInfo.Mrow_Pos,
                        m_AxisRowlocal = mChipInfo.m_AxisRowlocal,
                        m_AxisCollocal = mChipInfo.m_AxisCollocal,
                        m_RowIndex = mChipInfo.m_RowIndex,
                        m_ColIndex = mChipInfo.m_ColIndex,
                        m_row_Image = mChipInfo.m_row_Image,
                        m_col_Image = mChipInfo.m_col_Image
                    });
                }
                //整理数据
                map.ArrangWaferPieBinArray(mapFormatSetting.IsZero);
            }
            catch (Exception ex)
            {
                if(mlogNet != null)
                {
                    mlogNet.WriteError("生成map异常"); 
                    mlogNet.WriteException("", "生成map异常", ex);
                }
            }
            return map;
        }
      
    }
}
