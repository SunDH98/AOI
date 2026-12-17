using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using HalconDotNet;
using System.Drawing;

namespace InspectionSystem
{
    public class VisionInspectDieType
    {

        public VisionInspectDieType(string platPath, string dieTypeName)
        {
            try
            {
                InspectDieTypeBasePath = platPath;
                InspectDieTypePath = platPath + "\\" + dieTypeName;
                DieTypeName = dieTypeName;

                InitParam();


                if (inspectDieTypeParam.Dies != null)
                {
                    for (int i = 0; i < inspectDieTypeParam.Dies.Count; i++)
                    {
                        Dies.Add(new VisionInspectDie(InspectDieTypePath, inspectDieTypeParam.Dies[i]));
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
        public VisionInspectDieType(string platPath, string dieTypeName,int width,int height)
        {
            try
            {
                InspectDieTypeBasePath = platPath;
                InspectDieTypePath = platPath + "\\" + dieTypeName;
                DieTypeName = dieTypeName;

                InitParam();
                inspectDieTypeParam.CartImageWidth = width;
                inspectDieTypeParam.CartImageHeight = height;

                if (inspectDieTypeParam.Dies != null)
                {
                    if (VisionInspectPlat.MuiltFuction)
                    {
                        for (int i = 0; i < inspectDieTypeParam.Dies.Count; i++)
                        {
                            Dies.Add(new VisionInspectDie(InspectDieTypePath, inspectDieTypeParam.Dies[i]));
                        }
                    }
                    else
                    {
                        Dies.Add(new VisionInspectDie(InspectDieTypePath, "Die0", width, height));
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
        public VisionInspectDieType(string platPath, string dieTypeName,Color color)
        {
            try
            {
                InspectDieTypeBasePath = platPath;
                InspectDieTypePath = platPath + "\\" + dieTypeName;
                DieTypeName = dieTypeName;

                InitParam();
                inspectDieTypeParam.RegionColor = color;

                if (inspectDieTypeParam.Dies != null)
                {
                    if (VisionInspectPlat.MuiltFuction)
                    {
                        Dies.Add(new VisionInspectDie(InspectDieTypePath, "Die0"));
                    }
                    else
                    {
                        for (int i = 0; i < inspectDieTypeParam.Dies.Count; i++)
                        {
                            Dies.Add(new VisionInspectDie(InspectDieTypePath, inspectDieTypeParam.Dies[i]));
                        }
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
        /// 档案基础路径
        /// </summary>
        public string InspectDieTypeBasePath = "C:\\Recipe\\Products\\L1\\DieType1";
        /// <summary>
        /// 检测台路径         确认检测台路径，应该先传入 基本路径+产品档案名 的路径
        /// </summary>
        public string InspectDieTypePath = "C:\\Products";
   
        /// <summary>
        /// 检测台参数文件名称
        /// </summary>
        string DieParamName = "DieParam.xml";
        /// <summary>
        /// 初始化时状态
        /// </summary>
        public InitStatus initStatus;
        /// <summary>
        /// 检测台参数
        /// </summary>
        public InspectDieTypeParam inspectDieTypeParam = new InspectDieTypeParam();

        [XmlIgnore]
        public HObject DieTypeArea = new HObject();
        [XmlIgnore]
        public HObject DieSetArea = new HObject();


        public List<VisionInspectDie> Dies = new List<VisionInspectDie>();


        public string DieTypeName;


        public void StartDieTypeInspect(List<HObject> globalImgs, ref InspectResult inspectResult, ref CommonDatas commonDatas, RunMode runMode)
        {
            //启用检测
            if (inspectDieTypeParam.IsUseToInspect)
            {
                foreach (VisionInspectDie item in Dies)
                {
                    InspectDieTime dieTime = new InspectDieTime(item.DieName);
                    if (runMode == RunMode.测试模式)
                    {
                        string itemName = commonDatas.CurrentInspectItemName;
                        InspectItemTime itemTime = inspectResult.InspectItemTimes.Find(s => s.Name.Equals(itemName));
                        if (itemTime != null)
                        {
                            InspectDieTypeTime dieTypeTime = itemTime.ColTimes.Find(s => s.Name.Equals(DieTypeName));
                            if (dieTypeTime != null)
                            {
                                dieTypeTime.DieTime.Add(dieTime);
                            }
                        }
                    }
                    string dieTypeName = commonDatas.CurrentInspectDieTypeName;
                    foreach (CryInspectMes mes in inspectResult.CryInspectMes)
                    {
                        DefectDieTypeInfo dieType = mes.defectDieTypeInfos.Find(s => s.Name.Equals(dieTypeName));
                        dieType.DieInspectInfos.Add(new DefectDieInfo(item.DieName));

                        CryDieTypeResult dietypeResult = mes.cryDieTypeResults.Find(s => s.Name.Equals(dieTypeName));
                        dietypeResult.cryDieResults.Add(new CryDieResult(item.DieName, item.inspectDieParam.DieRow, item.inspectDieParam.DieColumn));
                    }

                    commonDatas.CurrentInspectDieName = item.DieName;
                    foreach (CartoonRegion regionItem in item.regions)
                    {
                        InspectRegionTime regionTime = new InspectRegionTime(regionItem.RegionName);
                        if (runMode==RunMode.测试模式)
                        {
                            dieTime.regionTime.Add(regionTime);
                        }
                        if (runMode == RunMode.单颗模式)
                        {
                            foreach (CryInspectMes mes in inspectResult.CryInspectMes)
                            {
                                DefectDieTypeInfo dieType = mes.defectDieTypeInfos.Find(s => s.Name.Equals(dieTypeName));
                                if (dieType != null)
                                {
                                    DefectDieInfo die = dieType.DieInspectInfos.FirstOrDefault(s => s.Name.Equals(item.DieName));
                                    if (die != null)
                                    {
                                        die.RegionInspectInfos.Add(new DefectRegion(regionItem.RegionName));
                                    }
                                }
                            }
                        }
                        commonDatas.CurrentInspectRegionName = regionItem.RegionName;
                        regionItem.StartDieInspect(globalImgs, ref inspectResult, ref commonDatas, runMode);

                        if (runMode==RunMode.测试模式)
                        {
                            regionTime.SetTime();
                        }
                    }

                    if (runMode == RunMode.测试模式)
                    {
                        dieTime.SetTime();
                    }
                }
            }
        }
        public bool ExitDeepMeth()
        {
            foreach (VisionInspectDie item in Dies)
            {
                if (item.ExistDeepMeth())
                {
                    return true;
                }
            }
            return false;
        }
        /// <summary>
        /// 更新检测
        /// </summary>
        /// <param name="newRegionPath"></param>
        public void UpdateInspectMethPath(string newRegionPath)
        {
            foreach (var item in Dies)
            {
                item.UpdateInspectMethPath(newRegionPath + item.DieName);
            }
        }
        public VisionInspectDie GetDie( string name)
        {
           
            try
            {
                foreach (var item in Dies)
                {
                    if (item.DieName==name)
                    {
                        return item;
                    }
                }
                return null;
            }
            catch (Exception)
            {
                return null;
            }
        }
        public InitStatus GetInitStatus()
        {
            if (initStatus == InitStatus.初始化完成)
            {
                foreach (var item in Dies)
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
        /// <summary>
        /// 初始化检测台的参数
        /// </summary>
        /// <returns></returns>
        private void InitParam()
        {
            try
            {
                XmlSerializer xs = new XmlSerializer(typeof(InspectDieTypeParam));
                if (!Directory.Exists(InspectDieTypePath))
                {
                    Directory.CreateDirectory(InspectDieTypePath);
                }
                if (File.Exists(InspectDieTypePath + "\\" + DieParamName))
                {
                    Stream stream = new FileStream(InspectDieTypePath + "\\" + DieParamName, FileMode.Open, FileAccess.Read, FileShare.Read);
                    inspectDieTypeParam = xs.Deserialize(stream) as InspectDieTypeParam;
                    stream.Close();
                }
                else
                {
                    initStatus = InitStatus.检测台目标文件不存在;
                    return;
                }
              

            }
            catch (Exception ex)
            {
                Log.Error("保存参数失败");
                Log.Exception(ex);
                initStatus = InitStatus.检测台初始化异常;
            }
        }
        /// <summary>
        /// 保存参数
        /// </summary>
        /// <returns></returns>
        public bool SaveParam()
        {
            try
            {
                XmlSerializer xs = new XmlSerializer(typeof(InspectDieTypeParam));
                if (!Directory.Exists(InspectDieTypePath))
                {
                    Directory.CreateDirectory(InspectDieTypePath);
                }
                using (Stream stream = new FileStream(InspectDieTypePath + "\\" + DieParamName, FileMode.Create, FileAccess.Write, FileShare.Read))
                {
                    xs.Serialize(stream, inspectDieTypeParam);
                    stream.Close();
                }
                foreach (var item in Dies)
                {
                    item.SaveParam();
                }
                return true;
            }
            catch (Exception ex)
            {
                Log.Error("保存参数失败");
                Log.Exception(ex);
                return false;
            }

        }

        public void DisposeData()
        {
            if (DieTypeArea.IsInitialized())
            {
                DieTypeArea.Dispose();
            }
            if (DieSetArea.IsInitialized())
            {
                DieSetArea.Dispose();

            }
            foreach (VisionInspectDie item in Dies)
            {
                item.DisposeData();
            }
            Dies.Clear();
        }
    }

    public class InspectDieTypeParam
    {
        /// <summary>
        /// 类型检测启用
        /// </summary>
        public bool IsUseToInspect { get; set; } = true;

        /// <summary>
        /// 卡通图宽度
        /// </summary>
        public int CartImageWidth = 0;
        /// <summary>
        /// 卡通图高度
        /// </summary>
        public int CartImageHeight = 0;

        public double AreaWidth = -99;
        public double AreaHeight = -99;
        public List<string> Dies = new List<string>();


        public int RowScanCount { get; set; } = 1;

        public int ColumnScanCount { get; set; } = 1;

        /// <summary>
        /// 该检测区域的颜色
        /// </summary>
        [XmlIgnore]
        public Color RegionColor
        {
            get { return Color.FromArgb(_RegionColor); }
            set { _RegionColor = value.ToArgb(); }
        }

        [XmlElement("RegionColor")]
        public int _RegionColor= -32513;
    }
}
