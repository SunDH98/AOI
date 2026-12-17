using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeasureSystem.Models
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
        /// 当前检测处于哪一检测项阶段
        /// </summary>
        public string CurrentInspectItemName = "";
        /// <summary>
        /// 当前检测处于哪一检测方法阶段
        /// </summary>
        public string CurrentInspectMethName = "";

        public double CamerePixRatio = 0.0017;

        public double MeasureSystemScale = 1000;

        public void DisposeData()
        {
            foreach (CryCommonData item in cryCommonDatas)
            {
                item.DisposeData();
            }
            cryCommonDatas.Clear();
        }


        /// <summary>
        /// 单颗晶粒的公共信息
        /// </summary>
        public class CryCommonData
        {
            //每一颗晶粒的检测项数据
            public List<InspectItemCommonData> inspectItemCommonDatas = new List<InspectItemCommonData>();

            public void DisposeData()
            {
                foreach (InspectItemCommonData item in inspectItemCommonDatas)
                {
                    item.DisposeData();
                }
                inspectItemCommonDatas.Clear();
            }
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
            //每个检测项内，每个检测区域的数据
            public List<InspectMethCommonData> MethCommonDatas = new List<InspectMethCommonData>();

            public void DisposeData()
            {
                foreach (InspectMethCommonData item in MethCommonDatas)
                {
                    item.DisposeData();
                }
                MethCommonDatas.Clear();
            }
        }


        /// <summary>
        /// 单项检测方法数据
        /// </summary>
        public class InspectMethCommonData
        {
            public InspectMethCommonData(string InspectMethName)
            {
                this.InspectMethName = InspectMethName;
                ClipRegion.Dispose();
                ClipRegion.GenEmptyObj();
            }
            //检测方法名
            public string InspectMethName = "";
            //检测区域
            public HObject ClipRegion = new HObject();

            public void DisposeData()
            {
                ClipRegion?.Dispose();
            }
        }
    }
}
