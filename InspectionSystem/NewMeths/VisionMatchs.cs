using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace InspectionSystem
{
    public class VisionMatchWorker
    {
        /// <summary>
        /// 创建一个检测台
        /// </summary>
        /// <param name="inspectPlatPath">参数档主路径</param>
        /// <param name="inspectPlatName">配方名称</param>
        /// <param name="inspectPlatType">检测台类型</param>
        /// <param name="InspectNum">有几道检测项，对应有几道光控，检测项数量应小于等于光控数量</param>
        public VisionMatchWorker(string inspectPlatPath)
        {
            try
            {
              
                MatchWorkerPath = inspectPlatPath + "\\";
                HOperatorSet.SetSystem("clip_region", "false");
                InitParam();
          
            }
            catch (Exception ex)
            {
                initStatus = InitStatus.检测台初始化异常;
                Log.Error(inspectPlatPath + "初始化定位台失败");
                Log.Exception(ex);
            }

        }


   
        /// <summary>
        /// 检测台路径         确认检测台路径，应该先传入 基本路径+产品档案名 的路径
        /// </summary>
        public string MatchWorkerPath = "C:\\Products";


        /// <summary>
        /// 检测台参数文件名称
        /// </summary>
        public string ParamName = "MatchWorkerParam.xml";
        /// <summary>
        /// 总匹配方法对象
        /// </summary>
        [XmlIgnore]
        public List<MatchMeths.MatchItem> globalMatchMeths = new List<MatchMeths.MatchItem>();

        public MatchWorkerParam _MatchWorkerParam = new MatchWorkerParam();

        /// <summary>
        /// 初始化时状态
        /// </summary>
        public InitStatus initStatus;


        #region 定位方法
        /// <summary>
        /// 传入一组图像，再根据选中的检测项进行匹配
        /// </summary>
        /// <param name="imgs"></param>
        /// <param name="matchResult"></param>
        /// <returns></returns>
        public InspectRunStatus StartMatch(List<HObject> imgs, out MatchMeths.MatchResultCol matchResultCol, out string mes, string matchReusltType = "All")
        {
            mes = "";
            InspectRunStatus status = InspectRunStatus.未设定定位项;
            matchResultCol = new MatchMeths.MatchResultCol();
            matchResultCol.CryWidth = _MatchWorkerParam.CryImgWidth;
            matchResultCol.CryHeight = _MatchWorkerParam.CryImgHeight;

            try
            {
                foreach (MatchMeths.MatchItem item in globalMatchMeths)
                {
                    if (matchReusltType != "All")
                    {
                        if (matchReusltType == item.Name)
                        {
                            if (item.GetMatchParam().IsUse)
                            {
                                MatchMeths.MatchResult matchResultItem = new MatchMeths.MatchResult(item.Name);

                                item.StartMatch(imgs, ref matchResultItem);
                                matchResultCol.AddMatchResult(matchResultItem);
                            }
                        }

                    }
                    else
                    {
                        if (item.GetMatchParam().IsUse)
                        {
                            MatchMeths.MatchResult matchResultItem = new MatchMeths.MatchResult(item.Name);

                            item.StartMatch(imgs, ref matchResultItem);
                            matchResultCol.AddMatchResult(matchResultItem);
                        }

                    }
                }

                matchResultCol.GetCryInspectPoints();
         
                status = InspectRunStatus.检测正常;


                return status;
            }
            catch (Exception ex)
            {
                Log.Error("进行定位出现异常");
                Log.Exception(ex);
                return InspectRunStatus.定位失败;
            }
        }

        /// <summary>
        /// 传入一组图像，再根据选中的检测项进行匹配
        /// </summary>
        /// <param name="imgs"></param>
        /// <param name="matchResult"></param>
        /// <returns></returns>
        public InspectRunStatus StartSingleImgMatch(HObject img, out MatchMeths.MatchResultCol matchResultCol, out string mes, string matchName = "", double AngleStartRad = 0, double AngleExtentRad = 0, double numMatches = 0, double score = 0)
        {
            mes = "";
            InspectRunStatus status = InspectRunStatus.未设定定位项;
            matchResultCol = new MatchMeths.MatchResultCol();
            try
            {
                MatchMeths.MatchItem item = null;
                if (matchName == string.Empty)
                {
                    item = globalMatchMeths[0];
                }
                else
                {
                    item = globalMatchMeths.FirstOrDefault(s => s.Name == matchName);
                }

                if (item != null)
                {
                    if (item.GetMatchParam().IsUse)
                    {
                        MatchMeths.MatchResult matchResultItem = new MatchMeths.MatchResult(item.Name);

                        item.StartSingleImageMatch(img, ref matchResultItem);
                        matchResultCol.AddMatchResult(matchResultItem);
                        matchResultCol.GetCryInspectPoints();
                    }
                }
                else
                {
                    status = InspectRunStatus.定位项名称不存在;
                }

                status = InspectRunStatus.检测正常;


                return status;
            }
            catch (Exception ex)
            {
                Log.Error("StartMatch()异常");
                Log.Exception(ex);
                return InspectRunStatus.定位失败;
            }
        }


        /// <summary>
        /// 传入一组图像，再根据选中的检测项进行匹配
        /// </summary>
        /// <param name="imgs"></param>
        /// <param name="matchResult"></param>
        /// <returns></returns>
        public InspectRunStatus StartSingleImgMatch(HObject img, out MatchMeths.MatchResult matchResult, out string mes, string matchName = "", double AngleStartRad = 0, double AngleExtentRad = 0, double numMatches = 0, double score = 0)
        {
            mes = "";
            InspectRunStatus status = InspectRunStatus.未设定定位项;
            matchResult = null;
            try
            {
                MatchMeths.MatchItem item = null;
                if (matchName == string.Empty)
                {
                    item = globalMatchMeths[0];
                }
                else
                {
                    item = globalMatchMeths.FirstOrDefault(s => s.Name == matchName);
                }

                if (item != null)
                {
                    if (item.GetMatchParam().IsUse)
                    {
                        matchResult = new MatchMeths.MatchResult(item.Name);

                        item.StartSingleImageMatch(img, ref matchResult);

                    }
                }
                else
                {
                    status = InspectRunStatus.定位项名称不存在;
                }

                status = InspectRunStatus.检测正常;


                return status;
            }
            catch (Exception ex)
            {
                Log.Error("StartMatch()异常");
                Log.Exception(ex);
                return InspectRunStatus.定位失败;
            }
        }

        public MatchMeths.MatchRunStatus StartMatchOnly(List<HObject> imgs, out MatchMeths.MatchResult matchResult, string matchReultType, double AngleStartRad = 0, double AngleExtentRad = 0, int numMatches = 0, double score = 0)
        {

            MatchMeths.MatchRunStatus status = MatchMeths.MatchRunStatus.定位正常;
            matchResult = new MatchMeths.MatchResult();

            try
            {

                MatchMeths.MatchItem matchItem = globalMatchMeths.FirstOrDefault(s => s.GetMatchParam().IsUse);
                if (matchItem != null)
                {
                    status = matchItem.StartMatchOnly(imgs[matchItem.GetMatchParam().ImageIndex], ref matchResult, matchReultType, AngleStartRad, AngleExtentRad, numMatches, score);
                }
                else
                {
                    status = MatchMeths.MatchRunStatus.未设定定位项;
                }

                return status;
            }
            catch (Exception ex)
            {
                Log.Error("StartMatchOnly()异常");
                Log.Exception(ex);
                return MatchMeths.MatchRunStatus.定位异常;
            }
        }


        public HObject GetMatchShapeModelContour(string name, out int color)
        {
            MatchMeths.MatchItem matchItem = globalMatchMeths.FirstOrDefault(s => s.Name == name);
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

        public bool GetMatchModelImageIndex(out int imageIndex, string matchName = "")
        {
            imageIndex = -1;
            if (globalMatchMeths.Count == 0)
            {
                return false;
            }
            if (matchName == "")
            {
                imageIndex = globalMatchMeths[0].GetMatchParam().ImageIndex;
                return true;
            }
            else
            {
                MatchMeths.MatchItem matchItem = globalMatchMeths.FirstOrDefault(s => s.Name == matchName);
                if (matchItem != null)
                {
                    imageIndex = matchItem.GetMatchParam().ImageIndex;
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        #endregion



        /// <summary>
        /// 初始化检测台的参数
        /// </summary>
        /// <returns></returns>
        private void InitParam()
        {
            try
            {
                XmlSerializer xs = new XmlSerializer(typeof(MatchWorkerParam));
          
                if (File.Exists(MatchWorkerPath + "\\" + ParamName))
                {
                    Stream stream = new FileStream(MatchWorkerPath + "\\" + ParamName, FileMode.Open, FileAccess.Read, FileShare.Read);
                    _MatchWorkerParam = xs.Deserialize(stream) as MatchWorkerParam;
                    stream.Close();
                }
                else
                {
                    initStatus = InitStatus.检测台目标文件不存在;
                    return;
                }

                if (_MatchWorkerParam != null)
                {
                  
                    if (_MatchWorkerParam.GlobalMatchs.Count > 0)
                    {
                        for (int i = 0; i < _MatchWorkerParam.GlobalMatchs.Count; i++)
                        {
                            MatchMeths.MatchItem matchItem = null;
                            switch (_MatchWorkerParam.GlobalMatchTypes[i])
                            {
                                case MatchMeths.MatchClassType.常规定位:
                                    matchItem = new MatchMeths.MatchMeth(MatchWorkerPath, _MatchWorkerParam.GlobalMatchs[i]);
                                    break;
                                case MatchMeths.MatchClassType.模糊定位:
                                    matchItem = new MatchMeths.NCCMatchMeth(MatchWorkerPath, _MatchWorkerParam.GlobalMatchs[i]);
                                    break;
                                default:
                                    break;
                            }
                            globalMatchMeths.Add(matchItem);
                        }
                    }
                    else
                    {
                        MatchMeths.MatchItem matchItem = new MatchMeths.MatchMeth(MatchWorkerPath, "主定位");
                        matchItem.GetMatchParam().Color = Color.Red.ToArgb();
                        _MatchWorkerParam.GlobalMatchs.Add("主定位");
                        _MatchWorkerParam.GlobalMatchTypes.Add(MatchMeths.MatchClassType.常规定位);
                        globalMatchMeths.Add(matchItem);
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error("定位工作台加载参数失败");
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
                XmlSerializer xs = new XmlSerializer(typeof(MatchWorkerParam));
                if (!Directory.Exists(MatchWorkerPath))
                {
                    Directory.CreateDirectory(MatchWorkerPath);
                }
                using (Stream stream = new FileStream(MatchWorkerPath + "\\" + ParamName, FileMode.Create, FileAccess.Write, FileShare.Read))
                {
                    xs.Serialize(stream, _MatchWorkerParam);
                    stream.Close();
                }
              
                foreach (MatchMeths.MatchItem item in globalMatchMeths)
                {
                    item.SaveParam();
                }
       
                return true;

            }
            catch (Exception ex)
            {
                Log.Error("定位工作台保存参数失败");
                Log.Exception(ex);

                return false;
            }

        }

        public void DisposeData()
        {
            foreach (var item in globalMatchMeths)
            {
                item.DisposeData();
            }
            globalMatchMeths.Clear();
        }
    }

    public class MatchWorkerParam
    {   
        
        /// <summary>
        /// 晶粒宽度
        /// </summary>
        public int CryImgWidth = 0;

        /// <summary>
        /// 晶粒高度
        /// </summary>
        public int CryImgHeight = 0;
        /// <summary>
        /// 存取着所有定位的名称，用来检索
        /// </summary>
        public List<string> GlobalMatchs = new List<string>();
        /// <summary>
        /// 存取着所有定位的名称，用来检索
        /// </summary>
        public List<MatchMeths.MatchClassType> GlobalMatchTypes = new List<MatchMeths.MatchClassType>();
    }
}
