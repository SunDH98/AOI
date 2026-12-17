using HalconDotNet;
using InspectionSystem.MatchMeths;
using MeasureSystem.Enums;
using MeasureSystem.Meths;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace MeasureSystem.Models
{
    public class MeasurePlat
    {
        public string InspectPlatBasePath = "C:\\Products";
        /// <summary>
        /// 检测台路径         确认检测台路径，应该先传入 基本路径+产品档案名 的路径
        /// </summary>
        public string InspectPlatPath = "C:\\Products";

        //public string InspectPlatItemPath = "C:\\Products";
        /// <summary>
        /// 检测台名称,对应产品档,配方名
        /// </summary>
        public string PlatName = "1031X";

        /// <summary>
        /// 检测台参数文件名
        /// </summary>
        public string PlatParamName = "PlatParam.xml";

        /// <summary>
        /// 总匹配方法对象
        /// </summary>
        [XmlIgnore]
        public List<InspectionSystem.MatchMeths.MatchItem> globalMatchMeths = new List<InspectionSystem.MatchMeths.MatchItem>();

        [XmlIgnore]
        public List<MeasureItem> _MeasureItems = new List<MeasureItem>();


        public MeasurePlatParam _MeasurePlatParam = new MeasurePlatParam();

        /// <summary>
        /// 初始化时状态,记录当前的检测状态
        /// </summary>
        public InitStatus initStatus;

        /// <summary>
        /// 创建一个检测台
        /// </summary>
        /// <param name="inspectPlatbasePath">参数档主路径</param>
        /// <param name="inspectPlatName">配方名称</param>
        /// <param name="inspectPlatType">检测台类型</param>
        /// <param name="inspectPlatPosition">组别</param>
        /// <param name="InspectNum">有几道检测项，对应有几道光控，检测项数量应小于等于光控数量</param>
        public MeasurePlat(string inspectPlatbasePath, string inspectPlatName)
        {

            try
            {
                InspectPlatBasePath = inspectPlatbasePath;
                InspectPlatPath = inspectPlatbasePath + "\\" + inspectPlatName + "\\";


                PlatName = inspectPlatName;//配方名
         
                HOperatorSet.SetSystem("clip_region", "false");
               
                InitParam();

            }
            catch (Exception ex)
            {
                Log.Error("量测工作台:" + PlatName + "初始化失败" + ex.Message);
            }

        }




        /// <summary>
        /// 传入一组图像，再根据选中的检测项进行匹配
        /// </summary>
        /// <param name="imgs"></param>
        /// <param name="matchResult"></param>
        /// <returns></returns>
        public PlatRunStatus StartMatch(List<HObject> imgs, out InspectionSystem.MatchMeths.MatchResultCol matchResultCol, out string mes, string matchReusltType = "All")
        {
            mes = "";
            PlatRunStatus status = PlatRunStatus.未设定定位项;

            matchResultCol = new InspectionSystem.MatchMeths.MatchResultCol();
            try
            {
                foreach (InspectionSystem.MatchMeths.MatchItem item in globalMatchMeths)
                {
                    if (matchReusltType != "All")
                    {
                        if (matchReusltType == item.Name)
                        {
                            if (item.GetMatchParam().IsUse)
                            {
                                InspectionSystem.MatchMeths.MatchResult matchResultItem = new InspectionSystem.MatchMeths.MatchResult(item.Name);

                                MatchRunStatus matchRunStatus = item.StartMatchOnly(imgs, ref matchResultItem);
                                if (matchRunStatus!=MatchRunStatus.定位正常)
                                {
                                    mes += matchRunStatus.ToString();
                                    return PlatRunStatus.定位运行失败;
                                }
                                matchResultCol.AddMatchResult(matchResultItem);
                            }
                        }

                    }
                    else
                    {
                        if (item.GetMatchParam().IsUse)
                        {
                            InspectionSystem.MatchMeths.MatchResult matchResultItem = new InspectionSystem.MatchMeths.MatchResult(item.Name);

                            MatchRunStatus matchRunStatus = item.StartMatchOnly(imgs, ref matchResultItem);
                            if (matchRunStatus != MatchRunStatus.定位正常)
                            {
                                mes += matchRunStatus.ToString();
                                return PlatRunStatus.定位运行失败;
                            }
                            matchResultCol.AddMatchResult(matchResultItem);
                        }

                    }
                }
                matchResultCol.GetCryInspectPoints();
                status = PlatRunStatus.检测正常;
                return status;
            }
            catch (Exception ex)
            {
                Log.Error("进行定位出现异常"+ex.Message);
                return PlatRunStatus.定位运行过程异常;
            }
        }

        /// <summary>
        /// 单张检测
        /// </summary>
        /// <param name="imgs">对应组光的检测图像</param>
        /// <param name="inspectResults">返回检测结果</param>
        /// <returns></returns>
        public PlatRunStatus StartSingleInspect(List<HObject> imgs, out List<MeasureResult> inspectResults,out string mes)
        {
            mes = "";
            inspectResults = new List<MeasureResult>();
            try
            {
                PlatRunStatus status = StartMatch(imgs, out MatchResultCol matchResult, out mes);
                if (status!=PlatRunStatus.检测正常)
                {
                    return status;
                }

                //检测过程里的公共数据
                CommonDatas commonDatas = new CommonDatas();
                commonDatas.MeasureSystemScale = _MeasurePlatParam._SystemParam.MeasureSystemScale;
                commonDatas.CamerePixRatio = _MeasurePlatParam._SystemParam.CamerePixRatio;

                //根据匹配的个数生成对应个数
                for (int i = 0; i < matchResult.CryInspectPoints.Count; i++)
                {
                    commonDatas.cryCommonDatas.Add(new CommonDatas.CryCommonData());
                }


                for (int i = 0; i < _MeasureItems.Count; i++)
                {
                    if (_MeasureItems[i]._ItemParam.UseToInspect)
                    {
                        //单检测项的检测结果
                        MeasureResult inspectResultItem = new MeasureResult();

                        //根据匹配晶粒生成对应单个晶粒的信息采集
                        for (int b = 0; b < matchResult.CryInspectPoints.Count; b++)
                        {
                            CryResultMes cryInspectMes = new CryResultMes();
                            cryInspectMes.SetCryInspectPoint(matchResult.CryInspectPoints[b].Clone());
                            inspectResultItem.CryInspectMes.Add(cryInspectMes);
                        }

                        //设置当前运行检测项
                        commonDatas.CurrentInspectItemName = _MeasureItems[i].InspectItemName;
                        //命名为了后续进行追踪
                        inspectResultItem.InspectItemName = _MeasureItems[i].InspectItemName;
                        //输入的图像应该是对应光的图像
                        _MeasureItems[i].StartInspect(imgs[i],  inspectResultItem,  commonDatas, RunMode.手动模式);
                        //把每个检测项的检测结果添加到总的结果列表
                        inspectResults.Add(inspectResultItem);
                    }
                }
                //返回的inspectResult中有匹配的结果在，
            
                return PlatRunStatus.检测正常;

            }
            catch (Exception ex)
            {
                mes += ex.Message;
                Log.Error(PlatRunStatus.手动测试异常.ToString()+ex.Message);
                return PlatRunStatus.手动测试异常;
            }
        }

        /// <summary>
        /// 自动测试时使用
        /// </summary>
        /// <param name="imgs">图像集合</param>
        /// <param name="gradRow">行坐标</param>
        /// <param name="gradCol">列坐标</param>
        /// <param name="inspectResult">检测结果</param>
        public void StartAutoInspect(List<HObject> imgs, int gradRow, int gradCol, out MeasureResult inspectResult)
        {
            inspectResult = new MeasureResult();
            inspectResult.GrabRow = gradRow;
            inspectResult.GrabColumn = gradCol;
            CommonDatas commonDatas = new CommonDatas();
            commonDatas.MeasureSystemScale = _MeasurePlatParam._SystemParam.MeasureSystemScale;
            commonDatas.CamerePixRatio = _MeasurePlatParam._SystemParam.CamerePixRatio;
            string matchMes;
            PlatRunStatus status = StartMatch(imgs, out MatchResultCol matchResult, out matchMes);

            if (status == PlatRunStatus.检测正常)
            {
                //根据匹配的个数生成对应个数的晶粒公共数据对象和晶粒检测信息对象
                for (int i = 0; i < matchResult.CryInspectPoints.Count; i++)
                {
                    commonDatas.cryCommonDatas.Add(new CommonDatas.CryCommonData());

                    CryResultMes cryInspectMes = new CryResultMes();
                    cryInspectMes.SetCryInspectPoint(matchResult.CryInspectPoints[i]);
                    inspectResult.CryInspectMes.Add(cryInspectMes);

                }
                //必须设置，不然当此矩形在图像边缘的时候，生成的矩形区域将被截断，不是一个完整的区域
                HOperatorSet.SetSystem("clip_region", "false");

                //返回的inspectResult中有匹配的结果在，

                for (int i = 0; i < _MeasureItems.Count; i++)
                {
                    if (_MeasureItems[i]._ItemParam.UseToInspect)
                    {

                        //设置当前运行检测项
                        commonDatas.CurrentInspectItemName = _MeasureItems[i].InspectItemName;
                      
                        _MeasureItems[i].StartInspect(imgs[i], inspectResult, commonDatas, RunMode.手动模式);
                        //把每个检测项的检测结果添加到总的结果列表
                     
                    }
                }

            }
            commonDatas.DisposeData();
            matchResult.DisposeData();
        }

        /// <summary>
        /// 根据传入名称返回与名称一致的检测项
        /// </summary>
        /// <param name="Name"></param>
        /// <returns></returns>
        public bool GetInspectItem(string Name, out MeasureItem Inspect)
        {
            Inspect = null;
            foreach (var item in _MeasureItems)
            {
                if (item.InspectItemName == Name)
                {
                    Inspect = item;
                    return true;
                }
            }
            return false;
        }
        public HObject GetMatchShapeModelContour(string name, out int color)
        {
            InspectionSystem.MatchMeths.MatchItem matchItem = globalMatchMeths.FirstOrDefault(s => s.Name == name);
            if (matchItem != null)
            {
                color = matchItem.GetMatchParam().Color;
                return matchItem.GetShapeModelContour();
            }
            else
            {
                color = Color.DarkRed.ToArgb();
                return null;
            }
        }

        public bool GetMatchItem(string matchName, out MatchItem matchItem)
        {
            matchItem = null;
            if (globalMatchMeths.Count == 0)
            {
                return false;
            }

            matchItem = globalMatchMeths.FirstOrDefault(s => s.Name == matchName);
            if (matchItem != null)
            {
                return true; 
            }
            else
            {
                return false;
            }

        }
        public void SetSystemParam(InspectSystemParam systemParam)
        {
            _MeasurePlatParam._SystemParam = systemParam;
        }

        /// <summary>
        /// 获取定位的提取范围
        /// </summary>
        public void ShowMatchArea(List<HObject> imgs, string matchName, out HObject matchArea)
        {
            matchArea = new HObject();
            InspectionSystem.MatchMeths.MatchItem matchItem = globalMatchMeths.FirstOrDefault(s => s.Name == matchName);
            if (matchItem != null)
            {
                if (imgs.Count > matchItem.GetMatchParam().ImageIndex)
                {
                    matchArea.Dispose();
                    matchItem.ShowMatchArea(imgs[matchItem.GetMatchParam().ImageIndex], out matchArea);
                }

            }
        }

        /// <summary>
        /// 获取定位的提取范围
        /// </summary>
        public void ShowMatchSearchArea(string matchName, out HObject matchArea)
        {
            matchArea = new HObject();
            InspectionSystem.MatchMeths.MatchItem matchItem = globalMatchMeths.FirstOrDefault(s => s.Name == matchName);
            if (matchItem != null)
            {
                matchArea.Dispose();
                matchItem.ShowMatchSearchArea(out matchArea);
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
                XmlSerializer xs = new XmlSerializer(typeof(MeasurePlatParam));
                //加载检测台检测项名称，类型和数量
                if (File.Exists(InspectPlatPath + "\\" + PlatParamName))
                {
                    using (Stream stream = new FileStream(InspectPlatPath + "\\" + PlatParamName, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        _MeasurePlatParam = xs.Deserialize(stream) as MeasurePlatParam;
                        stream.Close();
                    }
                }
                else
                {
                    initStatus = InitStatus.量测台目标文件不存在;
                    return;
                }
             

                if (_MeasurePlatParam.GlobalMatchs.Count > 0)
                {
                    for (int i = 0; i < _MeasurePlatParam.GlobalMatchs.Count; i++)
                    {
                        InspectionSystem.MatchMeths.MatchItem matchItem = null;
                        switch (_MeasurePlatParam.GlobalMatchTypes[i])
                        {
                            case InspectionSystem.MatchMeths.MatchClassType.常规定位:
                                matchItem = new InspectionSystem.MatchMeths.MatchMeth(InspectPlatPath, _MeasurePlatParam.GlobalMatchs[i]);
                                break;
                            case InspectionSystem.MatchMeths.MatchClassType.模糊定位:
                                matchItem = new InspectionSystem.MatchMeths.NCCMatchMeth(InspectPlatPath, _MeasurePlatParam.GlobalMatchs[i]);
                                break;
                            default:
                                break;
                        }
                        globalMatchMeths.Add(matchItem);
                    }
                }
                else
                {
                    InspectionSystem.MatchMeths.MatchItem matchItem = new InspectionSystem.MatchMeths.MatchMeth(InspectPlatPath, "主定位");
                    matchItem.GetMatchParam().Color = Color.Red.ToArgb();
                    _MeasurePlatParam.GlobalMatchs.Add("主定位");
                    _MeasurePlatParam.GlobalMatchTypes.Add(InspectionSystem.MatchMeths.MatchClassType.常规定位);
                    globalMatchMeths.Add(matchItem);
                }



                //如果存在检测项名称，则按照名称加载检测项
                if (_MeasurePlatParam != null)
                {
                    _MeasureItems.Clear();
                    foreach (var item in _MeasurePlatParam.strl_InspectItems)
                    {
                        MeasureItem inspect = new MeasureItem(InspectPlatPath, item);
                        _MeasureItems.Add(inspect);
                    }
          
                }
            }
            catch (Exception ex)
            {
                Log.Error(PlatName + "保存参数失败");
                Log.Exception(ex);
                initStatus = InitStatus.量测台初始化异常;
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
                XmlSerializer xs = new XmlSerializer(typeof(MeasurePlatParam));
                if (!Directory.Exists(InspectPlatPath))
                {
                    Directory.CreateDirectory(InspectPlatPath);
                }
                using (Stream stream = new FileStream(InspectPlatPath + "\\" + PlatParamName, FileMode.Create, FileAccess.Write, FileShare.Read))
                {
                    xs.Serialize(stream, _MeasurePlatParam);
                    stream.Close();
                }
              
                foreach (var item in _MeasureItems)
                {
                    item.SaveParam();
                }
                foreach (var item in globalMatchMeths)
                {
                    item.SaveParam();
                }
                return true;

            }
            catch (Exception ex)
            {
                Log.Error(PlatParamName .ToString() + "保存参数失败");
                Log.Exception(ex);

                return false;
            }

        }


        public static void GenCrossRegion(HTuple centerRow, HTuple centerCol, out HObject crossRegion)
        {
            crossRegion = new HObject();
            HObject crossXLD = new HObject();
            HObject itemCrossRegion = new HObject();
            HTuple Rows = new HTuple(), Cols = new HTuple();

            HOperatorSet.GenEmptyObj(out crossXLD);
            HOperatorSet.GenEmptyObj(out crossRegion);
            HOperatorSet.GenEmptyObj(out itemCrossRegion);

            for (int i = 0; i < centerRow.Length; i++)
            {
                crossXLD.Dispose();
                HOperatorSet.GenCrossContourXld(out crossXLD, centerRow[i], centerCol[i], 5, 0.785398);
                Rows.Dispose(); Cols.Dispose();
                HOperatorSet.GetContourXld(crossXLD, out Rows, out Cols);
                itemCrossRegion.Dispose();
                HOperatorSet.GenRegionPolygon(out itemCrossRegion, Rows, Cols);
                HObject tran;
                HOperatorSet.Union2(crossRegion, itemCrossRegion, out tran);
                crossRegion.Dispose();
                crossRegion = tran;
            }


            Rows.Dispose();
            Cols.Dispose();
            crossXLD.Dispose();
            itemCrossRegion.Dispose();
        }
 

        public void DisposeData()
        {
            foreach (MeasureItem item in _MeasureItems)
            {
                item.DisposeData();
            }
            foreach (MatchItem item in globalMatchMeths)
            {
                item?.DisposeData();
            }
        }
    }

    public class MeasurePlatParam
    {
        /// <summary>
        /// 存取着所有检测项的名称，用来检索
        /// </summary>
        public List<string> strl_InspectItems = new List<string>();
        /// <summary>
        /// 存取着所有定位的名称，用来检索
        /// </summary>
        public List<string> GlobalMatchs = new List<string>();
        /// <summary>
        /// 存取着所有定位的名称，用来检索
        /// </summary>
        public List<InspectionSystem.MatchMeths.MatchClassType> GlobalMatchTypes = new List<InspectionSystem.MatchMeths.MatchClassType>();

        public InspectSystemParam _SystemParam = new InspectSystemParam();
    }

    public class InspectSystemParam
    {
        [System.ComponentModel.ReadOnly(true)]
        [System.ComponentModel.CategoryAttribute("检测系统参数"), System.ComponentModel.DisplayName("系统分辨率")]
        public double CamerePixRatio { get; set; } = 0.00017;
        [System.ComponentModel.ReadOnly(true)]
        [System.ComponentModel.CategoryAttribute("检测系统参数"), System.ComponentModel.DisplayName("系统比率")]
        public double MeasureSystemScale { get; set; } = 1;
    }
}
