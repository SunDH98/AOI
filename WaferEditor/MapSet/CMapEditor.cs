using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataStructure;
using WaferDisp;
using WaferEditor.Common;

namespace WaferEditor
{
    public class CMapEditor
    {
        //public CMapEditor(LogNetD.ILogNet logNet = null)
        //{
        //    mlogNet = logNet;
        //}
        //public CMapEditor (List<ChipInfo> chips, LogNetD.ILogNet logNet = null)
        //{
        //    mlistOriChip = chips;
        //    mlogNet = logNet;
        //}
        public CMapEditor(string filePath, string recipe, LogNetD.ILogNet logNet = null)
        {
            mFilePath = filePath;
            mRecipeName = recipe;
            mlogNet = logNet;
            Init();
        }

        private List<ChipInfo> mlistOriChip = new List<ChipInfo>();
        private List<ChipInfo> mlistMeasureChip = new List<ChipInfo>();

        private LogNetD.ILogNet mlogNet = null;
        private string mFilePath = "C:\\Product";
        private string mRecipeName = "Default";

        //public MapParam m_EditParam { get; set; } = new MapParam();

        public bool RecipeChage(string filePath, string recipeName)
        {
            mFilePath = filePath;
            mRecipeName = recipeName;
            Init();
            return true;
        }
        public void Init()
        {
            bool  bret = LoadChip(mFilePath, mRecipeName);
            if(bret != true)
            {
                if(mlogNet != null)
                {
                    mlogNet.WriteError("MapEditor::初始化异常");
                }
            }
            return;
        }
        /// <summary>
        /// 更新Chip值
        /// </summary>
        /// <param name="chips"></param>
        /// <returns></returns>
        public bool UpdateOriChip(List<ChipInfo> chips)
        {
            try
            {
                if (mlistOriChip != null)
                {
                    mlistOriChip.Clear();
                }
                else
                {
                    mlistOriChip = new List<ChipInfo>();
                }
                foreach(ChipInfo item in chips)
                {
                    if(item != null)
                        mlistOriChip.Add(item);
                }
            }
            catch(Exception ex)
            {
                if(mlogNet != null)
                {
                    mlogNet.WriteException(ex);
                }
                return false;
            }
            return true;
        }
        /// <summary>
        /// 更新Chip值
        /// </summary>
        /// <param name="chips"></param>
        /// <returns></returns>
        public bool UpdateMeasureChip(List<ChipInfo> chips)
        {
            try
            {
                if (mlistMeasureChip != null)
                {
                    mlistMeasureChip.Clear();
                }
                else
                {
                    mlistMeasureChip = new List<ChipInfo>();
                }
                foreach (ChipInfo item in chips)
                {
                    if (item != null)
                        mlistMeasureChip.Add(item);
                }
            }
            catch (Exception ex)
            {
                if (mlogNet != null)
                {
                    mlogNet.WriteException(ex);
                }
                return false;
            }
            return true;
        }
        //更新值
        public bool UpdateOriChip(List<DataStructureBase.ChipInfoBase> chipBaseData)
        {
            try
            {
                if(mlistOriChip!= null)
                {
                    mlistOriChip.Clear();
                }
                else
                {
                    mlistOriChip = new List<ChipInfo>();
                }
                foreach (DataStructureBase.ChipInfoBase item in chipBaseData)
                {
                    if(item == null || item.m_Bin == 0)
                    {
                        continue;
                    }
                    ChipInfo chipori = new ChipInfo().AutoCopyChip(item);
                    mlistOriChip.Add(chipori);
                }
            }
            catch(Exception ex)
            {
                if(mlogNet != null)
                {
                    mlogNet.WriteError("CMapEditor::UpdateChip::异常");
                    mlogNet.WriteException(ex);
                }
                return false;
            }
            return true;
        }

        //更新值
        public bool UpdateMeasureChip(List<DataStructureBase.ChipInfoBase> chipBaseData)
        {
            try
            {
                if (mlistMeasureChip != null)
                {
                    mlistMeasureChip.Clear();
                }
                else
                {
                    mlistMeasureChip = new List<ChipInfo>();
                }
                foreach (DataStructureBase.ChipInfoBase item in chipBaseData)
                {
                    if (item == null || item.m_Bin == 0)
                    {
                        continue;
                    }
                    ChipInfo chipori = new ChipInfo().AutoCopyChip(item);
                    mlistMeasureChip.Add(chipori);
                }
            }
            catch (Exception ex)
            {
                if (mlogNet != null)
                {
                    mlogNet.WriteError("CMapEditor::UpdateChip::异常");
                    mlogNet.WriteException(ex);
                }
                return false;
            }
            return true;
        }
        //获取值
        public List<ChipInfo> GetOriChipInfo()
        {
            List<ChipInfo> listChip = new List<ChipInfo>();
            foreach (ChipInfo item in mlistOriChip)
            {
                listChip.Add(item);
            }
            return listChip;
        }
        public List<ChipInfo> GetMeasureChipInfo()
        {
            List<ChipInfo> listChip = new List<ChipInfo>();
            foreach (ChipInfo item in mlistMeasureChip)
            {
                listChip.Add(item);
            }
            return listChip;
        }
        public bool SaveChip(string filePath, string recipe)
        {
            bool ret = MapFileOperator.WriteChipInfoList(filePath, recipe, mlistOriChip);
            ret &= MapFileOperator.WriteMeasureChipInfoList(filePath, recipe, mlistMeasureChip);
            return ret;
        }
        public bool LoadChip(string filePath, string recipe)
        {
            bool bret = MapFileOperator.ReadChipInfoList(filePath, recipe, out mlistOriChip);
            bret &= MapFileOperator.ReadMeasureChipInfoList(filePath, recipe, out mlistMeasureChip);
            return bret;
        }
        //使用当前设置路径和配方保存
        public bool SaveChip()
        {
            bool ret = MapFileOperator.WriteChipInfoList(mFilePath, mRecipeName, mlistOriChip);
            ret &= MapFileOperator.WriteMeasureChipInfoList(mFilePath, mRecipeName, mlistMeasureChip);
            if (ret == true)
            {
                if (mlogNet != null)
                {
                    mlogNet.WriteInfo("Map档保存成功");
                }
            }
            else
            {
                if (mlogNet != null)
                {
                    mlogNet.WriteInfo("Map档保存失败");
                }
            }
            return ret;
        }
        public bool LoadChip()
        {
            bool bret = MapFileOperator.ReadChipInfoList(mFilePath, mRecipeName, out mlistOriChip);
            bret &= MapFileOperator.ReadMeasureChipInfoList(mFilePath, mRecipeName, out mlistMeasureChip);
            return bret;
        }
       
    }

    public class MapParam
    {
        public  MapFormatSetting m_mapFormatSetting = new MapFormatSetting();

    }
}
