using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using HalconDotNet;
using System.IO;
using System.Drawing;

namespace InspectionSystem
{
    public class VisionInspectDie
    {
        public VisionInspectDie(string platPath, string dieName)
        {
            try
            {
                InspectDiePath = platPath + "\\" + dieName;
                DieName = dieName;

                InitParam();

                if (inspectDieParam.Regions != null)
                {
                    for (int i = 0; i < inspectDieParam.Regions.Count; i++)
                    {
                        regions.Add(new CartoonRegion(InspectDiePath, inspectDieParam.Regions[i]));
                    }
                }

                initStatus = InitStatus.初始化完成;
            }
            catch (Exception ex)
            {
                Log.Exception(ex);
                initStatus = InitStatus.检测项初始化异常;
            }
        }

        public VisionInspectDie(string platPath, string dieName,int width,int height)
        {
            try
            {
                InspectDiePath = platPath + "\\" + dieName;
                DieName = dieName;

                InitParam();
                DieArea.Dispose();
                HOperatorSet.GenRectangle1(out DieArea, 0, 0, height - 1, width - 1);

                inspectDieParam.DieCenterRow = height / 2;
                inspectDieParam.DieCenterColumn = width / 2;
                inspectDieParam.DieCenterPhi = 0;
                inspectDieParam.DieLength1 = width / 2;
                inspectDieParam.DieLength2 = height / 2;
              
                if (inspectDieParam.Regions != null)
                {
                    for (int i = 0; i < inspectDieParam.Regions.Count; i++)
                    {
                        regions.Add(new CartoonRegion(InspectDiePath, inspectDieParam.Regions[i]));
                    }
                }

                initStatus = InitStatus.初始化完成;
            }
            catch (Exception ex)
            {
                Log.Exception(ex);
                initStatus = InitStatus.检测项初始化异常;
            }
        }

        /// <summary>
        /// 检测台路径         确认检测台路径，应该先传入 基本路径+产品档案名 的路径
        /// </summary>
        public string InspectDiePath = "C:\\Products";

     
        /// <summary>
        /// 初始化时状态
        /// </summary>
        public InitStatus initStatus;
        /// <summary>
        /// 检测台参数
        /// </summary>
        public InspectDieParam inspectDieParam = new InspectDieParam();


        public string DieName;

        [XmlIgnore]
        public HObject DieArea = new HObject();
        /// <summary>
        /// 
        /// 各个检测区域对象
        /// </summary>
        [XmlIgnore]
        public List<CartoonRegion> regions = new List<CartoonRegion>();
        /// <summary>
        /// 更新检测
        /// </summary>
        /// <param name="newRegionPath"></param>
        public void UpdateInspectMethPath(string newRegionPath)
        {
            InspectDiePath = newRegionPath;
            foreach (var item in regions)
            {
                item.UpdateInspectMethPath(newRegionPath + item.RegionName);
            }
        }
        /// <summary>
        /// 更新检测
        /// </summary>
        /// <param name="newRegionPath"></param>
        public bool ExistDeepMeth()
        {
            foreach (CartoonRegion item in regions)
            {
                if (item.ExistDeepMeth())
                {
                    return true;
                }
            }
            return false;
        }
        /// <summary>
        /// 根据区域颜色返回区域项。
        /// </summary>
        /// <param name="regionColor"></param>
        /// <returns></returns>
        public CartoonRegion GetRegionItem(Color regionColor)
        {
            foreach (var item in regions)
            {
                if (item.regionParam.RegionColor == regionColor)
                {
                    return item;
                }
            }
            return null;
        }

        /// <summary>
        /// 根据区域名称获取区域
        /// </summary>
        /// <param name="regionIndex"></param>
        /// <returns></returns>
        public CartoonRegion GetRegionItem(string name)
        {
            foreach (var item in regions)
            {
                if (item.RegionName == name)
                {
                    return item;
                }
            }
            return null;
        }
     

        /// <summary>
        /// 参数初始化
        /// </summary>
        private bool InitParam()
        {
            try
            {
                XmlSerializer xs = new XmlSerializer(typeof(InspectDieParam));
                if (!Directory.Exists(InspectDiePath))
                {
                    Directory.CreateDirectory(InspectDiePath);
                }
                if (File.Exists(InspectDiePath + "\\" + "Param.xml"))
                {
                    using (Stream stream = new FileStream(InspectDiePath + "\\" + "Param.xml", FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        inspectDieParam = xs.Deserialize(stream) as InspectDieParam;
                        stream.Close();
                    }

                    DieArea.Dispose();
                    HOperatorSet.GenRectangle2(out DieArea, inspectDieParam.DieCenterRow, inspectDieParam.DieCenterColumn, inspectDieParam.DieCenterPhi, inspectDieParam.DieLength1, inspectDieParam.DieLength2);
                    return true;
                }
                else
                {
                    initStatus = InitStatus.检测项参数文件不存在;
                    return false;
                }
            }
            catch (Exception ex)
            {
                initStatus = InitStatus.检测项初始化异常;
                Log.Exception(ex);
                return false;
            }
        }

        /// <summary>
        /// 保存检测项参数，以及匹配参数
        /// </summary>
        public void SaveParam()
        {
            try
            {
                try
                {
                    XmlSerializer xs = new XmlSerializer(typeof(InspectDieParam));

                    using (Stream stream = new FileStream(InspectDiePath + "\\" + "Param.xml", FileMode.Create, FileAccess.Write, FileShare.Read))
                    {
                        xs.Serialize(stream, inspectDieParam);
                        stream.Close();
                    }
                }
                catch (FileNotFoundException) { }

                foreach (var item in regions)
                {
                    item.SaveParam();
                }

            }
            catch (Exception ex)
            {
                Log.Exception(ex);
            }
        }
        public InitStatus GetInitStatus()
        {
            if (initStatus == InitStatus.初始化完成)
            {
                foreach (var item in regions)
                {
                    initStatus = item.GetInitStatus();
                }

                return initStatus;
            }
            else
            {
                return initStatus;
            }

        }
        public void DisposeData()
        {
            if (DieArea.IsInitialized())
            {
                DieArea.Dispose();
            }
            foreach (var item in regions)
            {
                item.DisposeData();
            }
        }
        public bool GetRegionByColor(Color regionColor, out HObject inspectRegion)
        {
            HOperatorSet.GenEmptyObj(out inspectRegion);
            try
            {

                foreach (var item in regions)
                {
                    if (item.regionParam.RegionColor == regionColor)
                    {
                        inspectRegion = item.CartRegion.Clone();
                        return true;
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                Log.Error(DieName + "获取区域Region异常");
                Log.Exception(ex);
                return false;
            }

        }
        public void RemoveRegionObj(string regionName)
        {
            CartoonRegion region = regions.FirstOrDefault(s => s.RegionName.Equals(regionName));
            if (region != null)
            {
                regions.Remove(region);
                inspectDieParam.Regions.Remove(regionName);
                region.DisposeData();
            }
        }
        public bool AddRegionObj(string regionName, Color regionColor, out string mes)
        {
            mes = "";
            foreach (var item in regions)
            {
                if (item.RegionName == regionName)
                {
                    mes += "已有同名区域，请重新命名";
                    return false;
                }
                if (regionColor == item.regionParam.RegionColor)
                {
                    mes += "该颜色已被使用，请使用其他颜色";
                    return false;
                }
            }
            regions.Add(new CartoonRegion(InspectDiePath, regionName, regionColor));
            inspectDieParam.Regions.Add(regionName);
            return true;
        }
    }



    public class InspectDieParam
    {
        /// <summary>
        /// 类型检测启用
        /// </summary>
        public bool IsUseToInspect { get; set; }

        public double DieCenterRow;
        public double DieCenterColumn;
        public double DieCenterPhi;
        public double DieLength1;
        public double DieLength2;


        public int DieRow { get; set; }
        public int DieColumn { get; set; }
        /// <summary>
        /// 该检测项有哪些区域。
        /// </summary>
        public List<string> Regions = new List<string>();
    }
}
