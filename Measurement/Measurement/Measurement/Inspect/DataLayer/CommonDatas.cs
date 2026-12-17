using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HalconDotNet;

namespace Measurement
{
    /// <summary>
    /// 用来存储检测项之间需要用到的数据
    /// </summary>
    public class CommonDatas
    {

        public List<CryCommonData> cryCommonDatas = new List<CryCommonData>();
        /// <summary>
        /// 保存图像的基础路径
        /// </summary>
        public string ImgSavePath = "";
        /// <summary>
        /// 检测台类型
        /// </summary>
        public string CurrentInspectPlatType = "";
        /// <summary>
        /// 当前检测处于哪一检测项阶段
        /// </summary>
        public string CurrentInspectItemName = "";
        /// <summary>
        /// 当前检测处于哪一检测区域阶段
        /// </summary>
        public string CurrentInspectRegionName = "";
        /// <summary>
        /// 当前检测处于哪一检测方法阶段
        /// </summary>
        public string CurrentInspectMethName = "";
    }


    /// <summary>
    /// 单颗晶粒的公共信息
    /// </summary>
    public class CryCommonData
    {
        //每一颗晶粒的检测项数据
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
            regionCommonDatas.Clear();
        }

        /// <summary>
        /// 检测项名称
        /// </summary>
        public string InspectItemName = "";
        //每个检测项内，每个检测区域的数据
        public List<InspectRegionCommonData> regionCommonDatas = new List<InspectRegionCommonData>();
    }

    /// <summary>
    /// 单检测区域的数据
    /// </summary>
    public class InspectRegionCommonData
    {
        public InspectRegionCommonData(string InspectRegionName)
        {
            this.InspectRegionName = InspectRegionName;
            inspectMethCommonDatas.Clear();
        }
        //检测区域名
        public string InspectRegionName = "";
        //每个检测区域内，每个检测方法数据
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
            ClipRegion.GenEmptyObj();
        }
        //检测方法名
        public string InspectMethName = "";
        //检测区域
        public HObject ClipRegion = new HObject();
    }
}
