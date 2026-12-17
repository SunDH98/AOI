using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HalconDotNet;

namespace InspectionSystem
{
    /// <summary>
    /// 用来存储检测过程中检测项之间需要用到的数据
    /// </summary>
    public class CommonDatas
    {
        public int SnapRow { get; set; }
        public int SnapCol { get; set; }

        public List<CryCommonData> cryCommonDatas = new List<CryCommonData>();

        public int CurrentInspectItemIndex = 0;
        /// <summary>
        /// 检测台类型
        /// </summary>
        public string CurrentInspectPlatType = "";
        public string CurPlatRecipeName { get; set; } = "";
        /// <summary>
        /// 当前检测处于哪一检测项阶段
        /// </summary>
        public string CurrentInspectItemName = "";
        /// <summary>
        /// 当前检测处于哪一检测区域阶段
        /// </summary>
        public string CurrentInspectRegionName = "";

        /// <summary>
        /// 当前检测处于哪一检测区域阶段
        /// </summary>
        public string CurrentInspectDieTypeName = "";
        /// <summary>
        /// 当前检测处于哪一检测方法阶段
        /// </summary>
        public string CurrentInspectDieName = "";
        /// <summary>
        /// 当前检测处于哪一检测方法阶段
        /// </summary>
        public string CurrentInspectMethName = "";
        /// <summary>
        /// 当前道次
        /// </summary>
        public int CurrentLightIndex = -1;

        /// <summary>
        /// 当前检测处于哪一检测方法阶段
        /// </summary>
        public string FollowMatchName = "";

        public string BaseWaferPath { get; set; } = "";
        /// <summary>
        /// 当前处于正面或背面的检测结果
        /// </summary>
        public ResultDataType CurrentResultDataType = ResultDataType.正面;

        /// <summary>
        /// 像素大小
        /// </summary>
        public double PixelSize = 0;

        /// <summary>
        /// 统计瑕疵数据(像素\um)
        /// </summary>
        public InspectPlatConfig.AnalyzeUnit mAnalyzeUnit = InspectPlatConfig.AnalyzeUnit.pixel;

        public bool CryDefectRecord = false;
        public InspectMode mInspectMode = InspectMode.单晶元;

       
        public void DisposeData()
        {
            foreach (CryCommonData cryCommonData in this.cryCommonDatas)
            {
                foreach (InspectItemCommonData inspectItemCommonData in cryCommonData.inspectItemCommonDatas)
                {
                    foreach (InspectDieTypeCommonData dietype in inspectItemCommonData.dieTypeCommonDatas)
                    {
                        foreach (InspectDieCommonData dieCommonData in dietype.inspectDieCommonDatas)
                        {
                            foreach (InspectRegionCommonData regionCommonData in dieCommonData.inspectRegionCommonDatas)
                            {
                                foreach (InspectMethCommonData inspectMethCommonData in regionCommonData.inspectMethCommonDatas)
                                {
                                    inspectMethCommonData.ClipRegion.Dispose();
                                }
                                regionCommonData.inspectMethCommonDatas.Clear();
                                regionCommonData.inspectMethCommonDatas = null;
                            }
                            if (inspectItemCommonData.VariationArea != null)
                            {
                                inspectItemCommonData.VariationArea.Dispose();
                            }
                            foreach (VaritionItemResult item in inspectItemCommonData.varitionItemResults)
                            {
                                item.ResultRegion.Dispose();

                            }
                        }

                       
                    }
                 
                    inspectItemCommonData.varitionItemResults.Clear();
                    inspectItemCommonData.varitionItemResults = null;
                    inspectItemCommonData.dieTypeCommonDatas.Clear();
                    inspectItemCommonData.dieTypeCommonDatas = null;
                }
                cryCommonData.inspectItemCommonDatas.Clear();
                cryCommonData.inspectItemCommonDatas = null;
            }
            this.cryCommonDatas.Clear();
            this.cryCommonDatas = null;

        }

        public void AddCommonData(string itemName, string dieTypeName, string dieName, string regionName)
        {

            foreach (CryCommonData item in cryCommonDatas)
            {
                InspectItemCommonData itemCommon = item.inspectItemCommonDatas.Find(s => s.InspectItemName.Equals(itemName));
                if (itemCommon == null)
                {
                    itemCommon = new InspectItemCommonData(itemName);
                    item.inspectItemCommonDatas.Add(itemCommon);
                }
                InspectDieTypeCommonData c_dietype = itemCommon.dieTypeCommonDatas.Find(s => s.Name.Equals(dieTypeName));
                if (c_dietype == null)
                {
                    c_dietype = new InspectDieTypeCommonData(dieTypeName);
                    itemCommon.dieTypeCommonDatas.Add(c_dietype);
                }
                InspectDieCommonData c_die = c_dietype.inspectDieCommonDatas.Find(s => s.Name.Equals(dieName));
                if (c_die == null)
                {
                    c_die = new InspectDieCommonData(dieName);
                    c_dietype.inspectDieCommonDatas.Add(c_die);
                }
                InspectRegionCommonData c_region = c_die.inspectRegionCommonDatas.Find(s => s.InspectRegionName.Equals(regionName));
                if (c_region == null)
                {
                    c_region = new InspectRegionCommonData(regionName);
                    c_die.inspectRegionCommonDatas.Add(c_region);
                }
             
            }

        }


    }


    /// <summary>
    /// 单颗晶粒的公共信息
    /// </summary>
    public class CryCommonData
    {
        public List<InspectItemCommonData> inspectItemCommonDatas = new List<InspectItemCommonData>();

    }

    /// <summary>
    /// 单检测项的数据
    /// </summary>
    public class InspectItemCommonData
    {
        public InspectItemCommonData(string InspectItemName)
        {
            this.InspectItemName = InspectItemName;
        }

        /// <summary>
        /// 检测项名称
        /// </summary>
        public string InspectItemName = "";

        public HObject VariationArea ;
     
        public List<VaritionItemResult> varitionItemResults = new List<VaritionItemResult>();

        public List<InspectDieTypeCommonData> dieTypeCommonDatas = new List<InspectDieTypeCommonData>();
      
    }

    /// <summary>
    /// 单检测区域的数据
    /// </summary>
    public class InspectDieTypeCommonData
    {
        public InspectDieTypeCommonData(string Name)
        {
            this.Name = Name;
        }
        public string Name = "";

        public List<InspectDieCommonData> inspectDieCommonDatas = new List<InspectDieCommonData>();
    }
    /// <summary>
    /// 单检测区域的数据
    /// </summary>
    public class InspectDieCommonData
    {
        public InspectDieCommonData(string Name)
        {
            this.Name = Name;
        }
        public string Name = "";

        public List<InspectRegionCommonData> inspectRegionCommonDatas = new List<InspectRegionCommonData>();
    }
    /// <summary>
    /// 单检测区域的数据
    /// </summary>
    public class InspectRegionCommonData
    {
        public InspectRegionCommonData(string InspectRegionName)
        {
            this.InspectRegionName = InspectRegionName;
        }
        public string InspectRegionName = "";

        public List<InspectMethCommonData> inspectMethCommonDatas = new List<InspectMethCommonData>();
    }
    /// <summary>
    /// 单项检测方法数据
    /// </summary>
    public class InspectMethCommonData
    {
        public InspectMethCommonData(string InspectMethName)
        {
            this.InspectMethName = InspectMethName;
            HOperatorSet.GenEmptyObj(out ClipRegion);
        }
        public string InspectMethName = "";

        public HObject ClipRegion;
    }
}
