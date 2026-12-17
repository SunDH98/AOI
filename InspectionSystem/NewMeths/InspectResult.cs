using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using HalconDotNet;

namespace InspectionSystem
{
    public class InspectResult
    {
        public InspectResult()
        {
            CryInspectMes = new List<CryInspectMes>();
            StageTime = new List<string>();
        }
        public InspectResult(string itemName)
        {
      
            CryInspectMes = new List<CryInspectMes>();
            StageTime = new List<string>();
            InspectItemName = itemName;
        }
        /// <summary>
        /// 清除相关的halcon变量
        /// </summary>
        public void DisposeData()
        {
          
          
            if (StageTime!=null)
            {
                StageTime.Clear();
                StageTime = null;
            }
            if (CryInspectMes!=null)
            {
                foreach (CryInspectMes item in CryInspectMes)
                {
                    item.DisposeData();
                }
                CryInspectMes.Clear();
                CryInspectMes = null;
            }
        }

        /// <summary>
        /// 该检测结果对应的检测项名称 
        /// </summary>
        public string InspectItemName = "";
        /// <summary>
        /// 该检测结果对应的检测图名称 
        /// </summary>
        public string InspectImgName = "";

        /// <summary>
        /// 该图的采集行坐标
        /// </summary>
        public int GrabRow = 0;
        /// <summary>
        /// 该图的采集列坐标
        /// </summary>
        public int GrabColumn = 0;
 

        /// <summary>
        /// 存取每个晶粒的信息
        /// </summary>
        public List<CryInspectMes> CryInspectMes;
        /// <summary>
        /// 晶粒NG原因
        /// </summary>
        public List<CryNGMes> CryNGMeses;
        /// <summary>
        /// 各阶段检测时间
        /// </summary>
        public List<string> StageTime;

        /// <summary>
        /// 每个检测图花费的时间
        /// </summary>
        public List<InspectItemTime> InspectItemTimes = new List<InspectItemTime>();
     
        /// <summary>
        /// 运行时间
        /// </summary>
        public string InspectItemTime;

        public bool IsSaveNGCryImage { get; set; } = false;
    }



    /// <summary>
    /// 单个晶粒的所有检测信息
    /// </summary>
    public class CryInspectMes
    {
        public  CryInspectMes()
        {
       
            InspectRegionImg = new RegionImg();
          
            HOperatorSet.GenEmptyObj(out CryDefectArea);
        }
        /// <summary>
        /// 定位行坐标
        /// </summary>
        public double MatchRow;
        /// <summary>
        /// 定位列坐标
        /// </summary>
        public double MatchColumn;
        /// <summary>
        /// 定位角度
        /// </summary>
        public double MatchPhi;
        /// <summary>
        /// 定位分数
        /// </summary>
        public double MatchScore;


        /// <summary>
        /// 该晶粒检测结果
        /// </summary>
        public bool Result = true;

        /// <summary>
        /// 该晶粒检测Bin值，999为检测出现异常
        /// </summary>
        public int Bin = 0;

        /// <summary>
        /// 晶粒NG原因
        /// </summary>
        public string CryNGReason = "";

        /// <summary>
        /// 晶粒在哪一区NG
        /// </summary>
        public string CryNGLoca = "";


      

        /// <summary>
        /// 晶粒对应区的瑕疵信息
        /// </summary>
        //public List<DefectRegion> defectRegions = new List<DefectRegion>();

        /// <summary>
        /// 晶粒对应区的瑕疵信息
        /// </summary>
        public List<DefectDieTypeInfo> defectDieTypeInfos = new List<DefectDieTypeInfo>();
       
        /// <summary>
        /// 晶粒瑕疵
        /// </summary>
        public HObject CryDefectArea;

        /// <summary>
        /// 晶粒在对应区域NG的颜色,ok 默认 0,64,0 颜色    检测异常颜色为黑色:0
        /// </summary>
        public int NGRegionColor= -16760832;

        /// <summary>
        /// 检测图像
        /// </summary>
        public RegionImg InspectRegionImg = new RegionImg();
        /// <summary>
        /// 晶粒检测后的信息
        /// </summary>
        public List<InspectMeths.CryInspectedInfo> cryInspectedInfos = new List<InspectMeths.CryInspectedInfo>();

        /// <summary>
        /// 定位点
        /// </summary>
        public CryInspectPoint mCryInspectPoint;

        /// <summary>
        /// 瑕疵信息记录
        /// </summary>
        public CryRecordData CryDefectRecord;


        /// <summary>
        /// 该晶粒检测结果
        /// </summary>
        public bool FontResult = true;
        public int FontNGRegionColor = -16760832;
        public string FontCryNGLoca = "";
        public int FontBin = 0;
        public string FontCryNGReason = "";
        /// <summary>
        /// 排序后优先级
        /// </summary>
        public List<MethPriorityManager.Priority> FontSortCryNGMes = new List<MethPriorityManager.Priority>();

        /// <summary>
        /// 该晶粒检测结果
        /// </summary>
        public bool BackResult = true;
        public int BackNGRegionColor = -16760832;
        public string BackCryNGLoca = "";
        public int BackBin = 0;
        public string BackCryNGReason = "";
        /// <summary>
        /// 排序后优先级
        /// </summary>
        public List<MethPriorityManager.Priority> BackSortCryNGMes = new List<MethPriorityManager.Priority>();


        /// <summary>
        /// 进行差异比对后的单颗图片,存储每道光的原图
        /// </summary>
        public List<VariaCryImage> CryImages = new List<VariaCryImage>();
        /// <summary>
        /// 过渡图像存储,用于
        /// </summary>
        public List<HObject> TranCryImages = new List<HObject>();


        public List<CryNGItemResult> CryNGItemResults = new List<CryNGItemResult>();

        /// <summary>
        /// 原始优先级
        /// </summary>
        public List<CryNGMes> CryNGMes = new List<CryNGMes>();
        /// <summary>
        /// 排序后优先级
        /// </summary>
        public List<MethPriorityManager.Priority> SortCryNGMes = new List<MethPriorityManager.Priority>();

        public void SetCryInspectPoint(CryInspectPoint cryInspectPoint)
        {
            mCryInspectPoint = cryInspectPoint;
            MatchRow = cryInspectPoint.cryMatchPoints[0].Row;
            MatchColumn = cryInspectPoint.cryMatchPoints[0].Col;
            MatchPhi = cryInspectPoint.cryMatchPoints[0].Angle;
            MatchScore = cryInspectPoint.cryMatchPoints[0].Score;
        }

        public void AddNGMes(CommonDatas commonData, string errorLocal, string errorReason, int bin, int ngColor, ResultDataType dataType)
        {
            if (false)// commonData.mInspectMode == InspectMode.单晶元)
            {
                CryNGMes.Add(new CryNGMes(errorLocal, errorReason, bin, ngColor, dataType));
            }
            else
            {
                HoldON:
                CryNGItemResult item = CryNGItemResults.FirstOrDefault(s => s.ItemName.Equals(commonData.CurrentInspectItemName));
                if (item != null)
                {
                    CryNGItemResult.DieTypeResult dieType = item.dieTypeResults.FirstOrDefault(s => s.DieTypeName.Equals(commonData.CurrentInspectDieTypeName));
                    if (dieType != null)
                    {
                        CryNGItemResult.DieResult die = dieType.dieResults.FirstOrDefault(s => s.DieName.Equals(commonData.CurrentInspectDieName));
                        if (die!=null)
                        {
                            die.cryNGMes.Add(new CryNGMes(errorLocal, errorReason, bin, ngColor, dataType));
                        }
                        else
                        {
                            die = new CryNGItemResult.DieResult(commonData.CurrentInspectDieName);
                            dieType.dieResults.Add(die);
                            die.cryNGMes.Add(new CryNGMes(errorLocal, errorReason, bin, ngColor, dataType));
                        }
                    }
                    else
                    {
                        dieType = new CryNGItemResult.DieTypeResult(commonData.CurrentInspectDieTypeName);
                        item.dieTypeResults.Add(dieType);
                        goto HoldON;
                    }
                }
                else
                {
                    item = new CryNGItemResult(commonData.CurrentInspectItemName);
                    CryNGItemResults.Add(item);
                    goto HoldON;
                }
            }
        }


        public void AppendNGMes(List<CryNGItemResult> cryNGItemResults)
        {
            foreach (CryNGItemResult item in cryNGItemResults)
            {
                CryNGItemResults.Add(item);
            }
        }
        public List<CryNGMes> GetCryNGMes()
        {
            List<CryNGMes> NGMes = new List<CryNGMes>();

            foreach (CryNGItemResult item in CryNGItemResults)
            {
                foreach (CryNGItemResult.DieTypeResult dietype in item.dieTypeResults)
                {
                    foreach (CryNGItemResult.DieResult die in dietype.dieResults)
                    {
                        NGMes.AddRange(die.cryNGMes);
                    }
                }
            }
            return NGMes;
        }

        public List<CryDieTypeResult> cryDieTypeResults = new List<CryDieTypeResult>();

        public void AnalyzeCryResult()
        {
            foreach (CryDieTypeResult dietype in cryDieTypeResults)
            {
                List<CryNGMes> ngMes = CryNGMes.FindAll(s => s.CryNGLoca.Contains(dietype.Name));
                List<MethPriorityManager.Priority> sortMes = SortCryNGMes.FindAll(s => s.MainMeth.Contains(dietype.Name));
                foreach (CryDieResult die in dietype.cryDieResults)
                {
                    die.GetNGMes(ngMes, sortMes);
                }
            }
        }
        public void DisposeTranImg()
        {
            foreach (HObject item in TranCryImages)
            {
                item.Dispose();
            }

            TranCryImages.Clear();
        }

        public void DisposeData()
        {
      
            DisposeTranImg();
            CryDefectArea.Dispose();
       
            CryNGMes.Clear();
            SortCryNGMes.Clear();
            FontSortCryNGMes.Clear();
            BackSortCryNGMes.Clear();
            //AffineRegion.Dispose();
            InspectRegionImg.DispData();
            cryInspectedInfos.Clear();

            foreach (DefectDieTypeInfo dieTye in defectDieTypeInfos)
            {
                foreach (DefectDieInfo die in dieTye.DieInspectInfos)
                {
                    foreach (DefectRegion defectRegion in die.RegionInspectInfos)
                    {
                        foreach (DefectInfo info in defectRegion.defectRegionInfos)
                        {
                            info.DefectRegion.Dispose();
                            foreach (DefectInfo subInfo in info.subDefectInfos)
                            {
                                subInfo.DefectRegion.Dispose();
                            }
                            info.subDefectInfos.Clear();
                            info.subDefectInfos = null;
                        }
                        defectRegion.defectRegionInfos.Clear();
                        defectRegion.defectRegionInfos = null;
                    }
                    die.RegionInspectInfos.Clear();
                }
                dieTye.DieInspectInfos.Clear();
            }
            defectDieTypeInfos.Clear();


     

            foreach (InspectMeths.CryInspectedInfo item in cryInspectedInfos)
            {
                item.DisposeData();
            }
            cryInspectedInfos.Clear();
            if (CryDefectRecord!=null)
            {
                CryDefectRecord.DisposeData();
            }
            foreach (VariaCryImage item in CryImages)
            {
                item.Dispose(); 
            }
            CryImages.Clear();
            CryImages = null;
        }
    }


    public class CryDieTypeResult
    {
        public CryDieTypeResult(string name,int color,int rowCount,int columnCount)
        {
            Name = name;
            Color = color;
            RowCount = rowCount;
            ColumnCount = columnCount;
        }
        public string Name { get; set; }

        public int Color { get; set; }

        public int RowCount { get; set; }
        public int ColumnCount { get; set; }

        public List<CryDieResult> cryDieResults = new List<CryDieResult>();
    }

    public class CryDieResult
    {
        public CryDieResult(string name)
        {
            Name = name;
        }
        public CryDieResult(string name,int mapRow,int mapColumn)
        {
            Name = name;
            MapRow = mapRow;
            MapColumn = mapColumn;
  
        }
        public string Name { get; set; }
        public int MapRow { get; set; }
        public int MapColumn { get; set; }

        /// <summary>
        /// 该晶粒检测结果
        /// </summary>
        public bool Result = true;

        /// <summary>
        /// 该晶粒检测Bin值，999为检测出现异常
        /// </summary>
        public int Bin = 1;

        /// <summary>
        /// 晶粒在哪一区NG
        /// </summary>
        public string CryNGLoca = "";

        public int NGColor { get; set; }= -16760832;

        /// <summary>
        /// 原始优先级
        /// </summary>
        public List<CryNGMes> CryNGMes = new List<CryNGMes>();
        /// <summary>
        /// 排序后优先级
        /// </summary>
        public List<MethPriorityManager.Priority> SortCryNGMes = new List<MethPriorityManager.Priority>();

        public void GetNGMes(List<CryNGMes> ngMes, List<MethPriorityManager.Priority> sortMes)
        {
            CryNGMes = ngMes.FindAll(s => s.CryNGLoca.Contains(Name));
            SortCryNGMes = sortMes.FindAll(s => s.MainMeth.Contains(Name));

            if (SortCryNGMes.Count>0)
            {
                CryNGLoca = SortCryNGMes.First().MainMeth;
                Bin = Convert.ToInt32(SortCryNGMes.First().Bin);
                Result = false;
                
            }
        }
    }

    public class CryNGItemResult
    {
        public CryNGItemResult(string name) { ItemName = name; }
        public string ItemName { get; set; } = "";

        public List<DieTypeResult> dieTypeResults = new List<DieTypeResult>();



        public class DieTypeResult
        {
            public DieTypeResult(string name) { DieTypeName = name; }
            public string DieTypeName { get; set; } = "";
            public List<DieResult> dieResults = new List<DieResult>();
        }

        public class DieResult
        {
            public DieResult(string name) { DieName = name; }
            public string DieName { get; set; } = "";
            public List<CryNGMes> cryNGMes = new List<CryNGMes>();
        }
    }




    public class VariaCryImage
    {
       
        public VariaCryImage(string name, List<HObject> imgs,HObject realImage)
        {
            ItemName = name;
            CryImages = imgs;
            RealImage.Dispose();
            RealImage = realImage;
        }
        public VariaCryImage(string name, List<HObject> imgs)
        {
            ItemName = name;
            CryImages = imgs;
         
        }
        public string ItemName { get; set; }
      
        public List<HObject> CryImages = new List<HObject>();
        public HObject RealImage = new HObject();
        public void Dispose()
        {
            RealImage.Dispose();
            foreach (HObject item in CryImages)
            {
                item.Dispose();
            }
        }
    }
    public class CryNGMes
    {

        public CryNGMes(string cryNGLoca, string cryNGReason, int bin, int color, ResultDataType resultDataType)
        {
            this.CryNGLoca = cryNGLoca;
            this.CryNGReason = cryNGReason;
            this.Bin = bin;
            this.NGRegionColor = color;
            this.ResultDataType = resultDataType;
        }
        /// <summary>
        /// 晶粒NG原因
        /// </summary>
        public string CryNGReason = "";

        /// <summary>
        /// 晶粒在哪一区NG
        /// </summary>
        public string CryNGLoca = "";
        /// <summary>
        /// 晶粒在对应区域NG的颜色,ok 默认 0,64,0 颜色    检测异常颜色为黑色:0
        /// </summary>
        public int NGRegionColor = -16760832;
        /// <summary>
        /// 该晶粒检测Bin值，999为检测出现异常
        /// </summary>
        public int Bin = 0;

        /// <summary>
        /// 正面还是背面检测结果
        /// </summary>
        public ResultDataType ResultDataType = ResultDataType.正面;
      }
    /// <summary>
    /// 用于存每个检测区域里使用的检测图像
    /// </summary>
    public class RegionImg
    {
        List<ChannelImg> channelImgs = new List<ChannelImg>();

        /// <summary>
        /// 获取对应通道图像
        /// </summary>
        /// <param name="imgs"></param>
        /// <param name="imageType"></param>
        /// <param name="AfffineRegion"></param>
        /// <returns></returns>
        public HObject GetChannelRegion(List<HObject> imgs,ImageType imageType,HObject AfffineRegion)
        {
            ChannelImg channelImg = channelImgs.Find(s => s.ChannelName.Equals(imageType));
            if (channelImg != null)
            {
                return channelImg.RegionImg;
            }
            else
            {
                HObject tran;
                HOperatorSet.ReduceDomain(imgs[(int)imageType], AfffineRegion, out tran);
                channelImgs.Add(new ChannelImg(imageType, tran));
                return tran;

            }

        }
        /// <summary>
        /// 释放图像
        /// </summary>
        public void DispData()
        {
            foreach (ChannelImg item in channelImgs)
            {
                item.RegionImg?.Dispose();
            }
            channelImgs.Clear();
            channelImgs = null;
        }

        class ChannelImg
        {
            public ChannelImg(ImageType channelName,HObject regionImg)
            {
                ChannelName = channelName;
                RegionImg = regionImg;
            }

            public ImageType ChannelName;
            public HObject RegionImg = new HObject();
        }
    }
  

    public class DefectDieInfo
    {
        public DefectDieInfo(string name)
        {
            Name = name;
        }
        public string Name = "";


        public List<DefectRegion> RegionInspectInfos = new List<DefectRegion>();
    }

    public class DefectDieTypeInfo
    {

        public DefectDieTypeInfo(string name)
        {
            Name = name;
        }
        public string Name = "";


        public List<DefectDieInfo> DieInspectInfos = new List<DefectDieInfo>();
    }

    /// <summary>
    /// 区域对应的瑕疵
    /// </summary>
    public class DefectRegion
    {
        public DefectRegion(string name)
        {
            Name = name;
            defectRegionInfos = new List<DefectInfo>();
        }
        public string Name = "";

        public List<DefectInfo> defectRegionInfos;

        public List<DefectMethInfo> methInspectInfos = new List<DefectMethInfo>();//对应每个方法的瑕疵
    }
    /// <summary>
    /// 检测方法的瑕疵信息(统合单个方法的所有瑕疵区域信息)
    /// </summary>
    public class DefectMethInfo
    {
        public DefectMethInfo(string name)
        {
            Name = name;
        }
        public string Name = "";
        public List<DefectInfo> defectInfos = new List<DefectInfo>();
    }

    /// <summary>
    /// 检测出的瑕疵信息
    /// </summary>
    public class DefectInfo
    {
        public DefectInfo(string name,HObject defect)
        {
            Name = name;
            HOperatorSet.GenEmptyObj(out DefectRegion);
            DefectRegion.Dispose();
            DefectRegion = defect;
        }
        public DefectInfo(string name)
        {
            Name = name;
        }
        public string Name = "";
        public HObject DefectRegion = new HObject();
        public List<DefectInfo> subDefectInfos = new List<DefectInfo>();

        public void AddDefectRegion(HObject defectRegion)
        {
            if (DefectRegion!=null)
            {
                DefectRegion.Dispose();
                DefectRegion = defectRegion.Clone();
            }
            else
            {
                HOperatorSet.GenEmptyObj(out DefectRegion);
                DefectRegion.Dispose();
                DefectRegion = defectRegion.Clone();
            }
        }
        public void AddNodeDefect(DefectInfo info)
        {
            subDefectInfos.Add(info);
        }
        public void AddNodeDefect(string name, HObject defect)
        {
            subDefectInfos.Add(new DefectInfo(name,defect));
        }
        public void Dispose()
        {
            if (DefectRegion != null)
            {
                DefectRegion.Dispose();
            }
            foreach (DefectInfo item in subDefectInfos)
            {
                item.Dispose();
            }
        }

    }

    public class InspectRegionTime
    {
        public InspectRegionTime(string name)
        {
            this.Name = name;

            StartDate = DateTime.Now;
        }

        public void SetTime()
        {
            Time = (DateTime.Now - StartDate).TotalMilliseconds.ToString("f3");
        }
        public DateTime StartDate;

        public string Name;
        public string Time;
        public List<InspectMethTime> inspectMethTimes = new List<InspectMethTime>();


        public void Dispose()
        {
            inspectMethTimes.Clear();
            inspectMethTimes = null;
        }
    }
    public class InspectMethTime
    {
        public InspectMethTime(string name)
        {
            this.Name = name;
            StartDate = DateTime.Now;
        }
        public string Name;
        public DateTime StartDate;
        public string Time;
        public void SetTime()
        {
            Time = (DateTime.Now - StartDate).TotalMilliseconds.ToString("f3");
        }
    }
    public class InspectDieTypeTime
    {
        public InspectDieTypeTime(string name)
        {
            this.Name = name;
            StartDate = DateTime.Now;
        }

        public void SetTime()
        {
            Time = (DateTime.Now - StartDate).TotalMilliseconds.ToString("f3");
        }
        public DateTime StartDate;

        public string Name;
        public string Time;
        public List<InspectDieTime> DieTime = new List<InspectDieTime>();
    }
    public class InspectDieTime
    {
        public InspectDieTime(string name)
        {
            this.Name = name;
            StartDate = DateTime.Now;
        }
        public void SetTime()
        {
            Time = (DateTime.Now - StartDate).TotalMilliseconds.ToString("f3");
        }
        public DateTime StartDate;

        public string Name;
        public string Time;
        public List<InspectRegionTime> regionTime = new List<InspectRegionTime>();
    }

    public class InspectItemTime
    {
        public InspectItemTime(string name)
        {
            this.Name = name;
            StartDate = DateTime.Now;
        }

        public void SetTime()
        {
            Time = (DateTime.Now - StartDate).TotalMilliseconds.ToString("f3");
        }
        public DateTime StartDate;

        public string Name;
        public string Time;
        public List<InspectDieTypeTime> ColTimes = new List<InspectDieTypeTime>();


      
    }

    public class CryInspectPoint
    {

        public List<CryMatchPoint> cryMatchPoints = new List<CryMatchPoint>();

        public CryMatchPoint GetCryPointLocal()
        {
            if (cryMatchPoints.Count>0)
            {
                return cryMatchPoints[0];
            }
            else
            {
                return null;
            }    
        }


        public CryMatchPoint GetSelectMatchData(string name="")
        {
            if (name!=string.Empty)
            {
                CryMatchPoint point = cryMatchPoints.FirstOrDefault(s => s.Name == name);
                if (point != null)
                {
                    return point;
                }
                else
                {
                    return cryMatchPoints[0];
                }
            }
            else
            {
                return cryMatchPoints[0];
            }
           
        }

        public void AddMatchPoint(CryMatchPoint cryMatchPoint)
        {
            
            cryMatchPoints.Add(cryMatchPoint);
        }

        public void DisposeData()
        {
            foreach (CryMatchPoint item in cryMatchPoints)
            {
                item.DisposeData();
            }
            cryMatchPoints.Clear();
        }

        public CryInspectPoint Clone()
        {
            CryInspectPoint point = new CryInspectPoint();
            foreach (CryMatchPoint  item in cryMatchPoints)
            {
                point.AddMatchPoint(item.Clone());
            }
            return point;
        }
    }


    public class CryMatchPoint
    {
        public CryMatchPoint(double row, double col, double angle, double score,double modelLocalRow, double modelLocalCol, double modelLocalAngle, string name = "主定位")
        {
            Name = name;
            Row = row;
            Col = col;
            Angle = angle;
            Score = score;

            ModelLocalRow = modelLocalRow;
            ModelLocalCol = modelLocalCol;
            ModelLocalAngle = modelLocalAngle;


        }
        public string Name = "主定位";
        public double Row = 0;
        public double Col = 0;
        public double Angle = 0;
        public double Score = 0;
        public double area = 30;

        public double ModelLocalRow = 0;
        public double ModelLocalCol = 0;
        public double ModelLocalAngle = 0;


        bool HaveCalHomat2d = false;
    
        /// <summary>
        /// 晶粒背面变换矩阵
        /// </summary>
        public HTuple Homat2D = new HTuple();


        public HTuple GetHomat2D()
        {
            if (!HaveCalHomat2d)
            {
                Homat2D.Dispose();
                //获得该检测项的模板原点后进行计算，得到每个晶粒的变换矩阵,并生成每个晶粒的信息集合类
                HOperatorSet.VectorAngleToRigid(Row, Col, Angle, ModelLocalRow, ModelLocalCol, ModelLocalAngle, out Homat2D);
                HaveCalHomat2d = true;
            }
            return Homat2D;

        }
        public void GetCryHomat2D(out HTuple hom2d)
        {
            //获得该检测项的模板原点后进行计算，得到每个晶粒的变换矩阵,并生成每个晶粒的信息集合类
            HOperatorSet.VectorAngleToRigid(ModelLocalRow, ModelLocalCol, ModelLocalAngle, Row, Col, Angle, out hom2d);
        }

        public void DisposeData()
        {
            Homat2D?.Dispose();
        }
        public CryMatchPoint Clone()
        {
            CryMatchPoint point = new CryMatchPoint(Row, Col, Angle, Score, ModelLocalRow, ModelLocalCol, ModelLocalAngle, Name);
            return point;
        }
    }
}
