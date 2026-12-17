using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using HalconDotNet;
using System.Diagnostics;

namespace Inspection_COW
{

    #region 枚举定义
    public enum InspectPlatType
    {
        正检,
    }

    public enum Region_Color
    {
        black,
        green,
        red,
        blue,
        yellow,
        cyan,
        pink,
        white,
        coral,
        orange,
        gray
    }
    public enum RunMode
    {
        自动模式,
        手动模式,
        测试模式,
        单颗模式,
    }
    public enum InspectRunStatus
    {
        检测正常,
        匹配数目为空,
        未设定匹配项,
        手动测试异常,
        检测图像为空,
        匹配异常,
        匹配边缘剔除异常,
        匹配排序异常,
        中值滤波异常,
        图像切除异常,
        卡通图内缩异常,
        Gain值计算异常,
        阈值瑕疵判定异常,
        阈值瑕疵数据计算异常
          
    }
    public enum PolarityType
    {
        None,
        亮,
        暗
    }
    public enum RegionType
    {
        正常区,
        特殊区
    }
    public enum CryNG
    {
        晶粒正常,
        瑕疵过小,
        瑕疵过大,
        瑕疵比例过小,
        瑕疵比例过大,
        瑕疵数目过少,
        瑕疵数目过多,
        瑕疵长度异常严重,
        瑕疵长度异常数目过少,
        瑕疵长度异常数目过多,
        断开数目过少,
        断开数目过多,
        断线百分比长度过短,
        断线百分比长度过长,
        磊缺面积过小,
        磊缺面积过大,
        磊缺数量过少,
        磊缺数量过多,
        多晶高度异常,
        多晶宽度异常,
        完整性检测数目过多,
        完整性检测数目过少,
        完整性检测面积过多,
        完整性检测面积过少,
        完整性检测面积比例过多,
        完整性检测面积比例过少,
        区域阶段异常,
        检测过程异常,
    }
    public enum InspectMethType
    {
        断线检测,
        阈值瑕疵检测,
        磊缺检测,
        阈值磊缺检测,
        多晶检测,
        检测区域分割,
        完整性检测
    }
    public enum InitStatus
    {
        初始化完成,

        检测台目标文件不存在,
        检测项未进行匹配参数设置,

        检测项定位部分未创建,
        检测区域未进行定义,
        
        检测项参数文件不存在,
        检测项定位参数文件不存在,
        检测项卡通图区域文件不存在,
        检测区域参数文件不存在,

        检测台初始化异常,
        检测项初始化异常,
        检测区域初始化异常,
        检测方法初始化异常,
        检测项定位部分初始化异常,
        
        方法检测参数文件不存在,
        方法基础参数文件不存在,
        方法判断参数文件不存在,
        区域切割方法所需区域未定义或文件不存在
    }
    #endregion

    public class COTInspectPlat
    {
        /// <summary>
        /// 创建一个检测台
        /// </summary>
        /// <param name="inspectPlatPath">参数档主路径</param>
        /// <param name="inspectPlatName">配方名称</param>
        /// <param name="inspectPlatType">检测台类型</param>
        /// <param name="InspectNum">有几道检测项，对应有几道光控，检测项数量应小于等于光控数量</param>
        public COTInspectPlat(string inspectPlatPath, string inspectPlatName, InspectPlatType inspectPlatType, LogNetD.ILogNet logNet = null)
        {
            if (logNet != null)
            {
                this.logNet = logNet;
            }
            try
            {
                InspectPlatPath = inspectPlatPath + "\\" + inspectPlatName + "\\" + inspectPlatType.ToString() + "\\";
                InspectPlatName = inspectPlatName;
                HOperatorSet.SetSystem("clip_region", "false");
                InitParam();
                inspectPlatParam.InspectPlatType = inspectPlatType;
            }
            catch (Exception ex)
            {
                if (this.logNet!=null)
                {
                    this.logNet.WriteError(inspectPlatType + InspectPlatName + "初始化失败");
                    this.logNet.WriteException(ex);
                }
            }
       
        }

        /// <summary>
        /// 日志写入对象
        /// </summary>
        public LogNetD.ILogNet logNet;

        /// <summary>
        /// 检测时间
        /// </summary>
        public Stopwatch SW_time = new Stopwatch();

        /// <summary>
        /// 一个COTInspect对象负责一道光检测,检测方法都放里面//默认三道光
        /// </summary>
        public List<COTInspectItem> InspectItems = new List<COTInspectItem>();

        /// <summary>
        /// 检测台路径         确认检测台路径，应该先传入 基本路径+产品档案名 的路径
        /// </summary>
        public string InspectPlatPath = "C:\\Products";

        /// <summary>
        /// 检测台名称,对应产品档
        /// </summary>
        public string InspectPlatName = "1031X";

        /// <summary>
        /// 检测台参数文件名称
        /// </summary>
        public string PlatParamName = "PlatParam.xml";

        /// <summary>
        /// 检测台参数
        /// </summary>
        public InspectPlatParam inspectPlatParam = new InspectPlatParam();

        /// <summary>
        /// 初始化时状态
        /// </summary>
        public InitStatus initStatus;

        /// <summary>
        /// 整个初始化是否成功，能否进行正常检测使用
        /// </summary>
        public bool isInitSuccessful;
        /// <summary>
        /// 单晶粒信息存储对象
        /// </summary>
        CryInspectMes cryInspectMes;
        /// <summary>
        /// 匹配数据
        /// </summary>
        MatchMeths.MatchResult matchResult;
        /// <summary>
        /// 公共数据
        /// </summary>
        CommonDatas commonDatas;

        /// <summary>
        /// 进行手动测试，即不共用一个inspectResult检测结果，并且手动测试返回每一道光的检测数据
        /// </summary>
        /// <param name="imgs"></param>
        /// <param name="matchResult"></param>
        /// <param name="inspectResult">返回每一道光的检测结果集合，根据检测项名称进行获取</param>
        /// <returns></returns>
        public InspectRunStatus StartManualInspect(List<HObject> imgs, ref MatchMeths.MatchResult matchResult, out List<InspectResult> inspectResults)
        {
            inspectResults = new List<InspectResult>();
            try
            {
                string mathchMes;
                //必须设置，不然当此矩形在图像边缘的时候，生成的矩形区域将被截断，不是一个完整的区域
                HOperatorSet.SetSystem("clip_region", "false");
   
                InspectRunStatus status = StartMatch(imgs, ref matchResult,out mathchMes);
                //检测过程里的公共数据
                CommonDatas commonDatas = new CommonDatas();
          
                if (status == InspectRunStatus.检测正常)
                {
                    //根据匹配的个数生成对应个数
                    for (int i = 0; i < matchResult.DRows.Count; i++)
                    {
                        commonDatas.cryCommonDatas.Add(new CryCommonData());
                    }

                    //返回的inspectResult中有匹配的结果在，
                    foreach (COTInspectItem item in InspectItems)
                    {
                        //该检测项有没有进行检测
                        if (item.inspectItemParam.UseToInspect)
                        {
                            InspectResult inspectResultItem = new InspectResult();

                            //根据匹配晶粒生成对应单个晶粒的信息采集
                            for (int i = 0; i < matchResult.Rows.Length; i++)
                            {
                                cryInspectMes = new CryInspectMes();
                                cryInspectMes.MatchRow = matchResult.Rows[i];
                                cryInspectMes.MatchColumn = matchResult.Columns[i];
                                cryInspectMes.MatchPhi = matchResult.Phis[i];
                                cryInspectMes.MatchScore = matchResult.Scores[i];
                                inspectResultItem.CryInspectMes.Add(cryInspectMes);
                            }

                            //设置当前运行检测项
                            commonDatas.CurrentInspectItemName = item.InspectItemName;

                            //命名为了后续进行追踪
                            inspectResultItem.InspectItemName = item.InspectItemName;


                            //输入的图像应该是对应光的图像
                            item.StartInspect(imgs[item.inspectItemParam.ImageIndex], matchResult, ref inspectResultItem, ref commonDatas, RunMode.测试模式);

                            inspectResults.Add(inspectResultItem);
                        }
                  
                    }
                    return InspectRunStatus.检测正常;
                }
                else
                {
                    return status;
                }
            }
            catch (Exception ex)
            {
                if (logNet != null)
                {
                    logNet.WriteError(InspectRunStatus.手动测试异常.ToString());
                    logNet.WriteException(ex);
                }
                return InspectRunStatus.手动测试异常;
            }
        }

        /// <summary>
        /// 单晶粒检测,不进行匹配，用传过来的单颗晶粒匹配信息使用
        /// </summary>
        /// <param name="imgs">对应组光的检测图像</param>
        /// <param name="matchResult">单颗晶粒的匹配结果，注意处理成单颗</param>
        /// <param name="inspectResults">返回检测结果</param>
        /// <returns></returns>
        public InspectRunStatus StartSingleInspect(List<HObject> imgs, ref MatchMeths.MatchResult matchResult, out List<InspectResult> inspectResults)
        {
            inspectResults = new List<InspectResult>();
            try
            {
                //必须设置，不然当此矩形在图像边缘的时候，生成的矩形区域将被截断，不是一个完整的区域
                HOperatorSet.SetSystem("clip_region", "false");

                //检测过程里的公共数据
                CommonDatas commonDatas = new CommonDatas();
                CryInspectMes cryInspectMes;

                //根据匹配的个数生成对应个数
                commonDatas.cryCommonDatas.Add(new CryCommonData());


                //返回的inspectResult中有匹配的结果在，
                foreach (COTInspectItem item in InspectItems)
                {
                    if (item.inspectItemParam.UseToInspect)
                    {
                        //单检测项的检测结果
                        InspectResult inspectResultItem = new InspectResult();

                        //根据匹配晶粒生成对应单个晶粒的信息采集
                        for (int i = 0; i < matchResult.Rows.Length; i++)
                        {
                            cryInspectMes = new CryInspectMes();
                            cryInspectMes.MatchRow = matchResult.Rows[i];
                            cryInspectMes.MatchColumn = matchResult.Columns[i];
                            cryInspectMes.MatchPhi = matchResult.Phis[i];
                            cryInspectMes.MatchScore = matchResult.Scores[i];
                            inspectResultItem.CryInspectMes.Add(cryInspectMes);
                        }

                        //设置当前运行检测项
                        commonDatas.CurrentInspectItemName = item.InspectItemName;

                        //命名为了后续进行追踪
                        inspectResultItem.InspectItemName = item.InspectItemName;


                        //输入的图像应该是对应光的图像
                        item.StartInspect(imgs[item.inspectItemParam.ImageIndex], matchResult, ref inspectResultItem, ref commonDatas, RunMode.单颗模式);

                        inspectResults.Add(inspectResultItem);
                    }
              
                }
                return InspectRunStatus.检测正常;

            }
            catch (Exception ex)
            {
                if (logNet != null)
                {
                    logNet.WriteError(InspectRunStatus.手动测试异常.ToString());
                    logNet.WriteException(ex);
                }
                return InspectRunStatus.手动测试异常;
            }
        }

        /// <summary>
        /// 自动测试时使用
        /// </summary>
        /// <param name="imgs">图像集合</param>
        /// <param name="gradRow">行坐标</param>
        /// <param name="gradCol">列坐标</param>
        /// <param name="inspectResult">检测结果</param>
        public void StartAutoInspect(List<HObject> imgs,int gradRow,int gradCol, out InspectResult inspectResult)
        {
            matchResult = new MatchMeths.MatchResult();
            inspectResult = new InspectResult();
            inspectResult.CryInspectMes.Clear();
            inspectResult.GrabRow = gradRow;
            inspectResult.GrabColumn = gradCol;
            commonDatas = new CommonDatas();

            string matchMes;
            //必须设置，不然当此矩形在图像边缘的时候，生成的矩形区域将被截断，不是一个完整的区域
            HOperatorSet.SetSystem("clip_region", "false");
            SW_time.Restart();
            InspectRunStatus status = StartMatch(imgs, ref matchResult, out matchMes);
            inspectResult.StageTime.Add("总匹配耗时:" + SW_time.ElapsedMilliseconds.ToString());

            if (status == InspectRunStatus.检测正常)
            {
                //根据匹配的个数生成对应个数的晶粒公共数据对象和晶粒检测信息对象
                for (int i = 0; i < matchResult.DRows.Count; i++)
                {
                    commonDatas.cryCommonDatas.Add(new CryCommonData());

                    cryInspectMes = new CryInspectMes();
                    cryInspectMes.MatchRow = matchResult.Rows[i];
                    cryInspectMes.MatchColumn = matchResult.Columns[i];
                    cryInspectMes.MatchPhi = matchResult.Phis[i];
                    cryInspectMes.MatchScore = matchResult.Scores[i];
                    inspectResult.CryInspectMes.Add(cryInspectMes);

                }
         
                //根据匹配晶粒生成对应单个晶粒的信息采集
                commonDatas.CurrentInspectPlatType = inspectPlatParam.InspectPlatType.ToString();

                SW_time.Restart();
                //返回的inspectResult中有匹配的结果在，
                foreach (COTInspectItem item in InspectItems)
                {
                    if (item.inspectItemParam.UseToInspect)
                    {
                        //设置当前运行检测项
                        commonDatas.CurrentInspectItemName = item.InspectItemName;
                        //输入的图像应该是对应光的图像，返回当前
                        item.StartInspect(imgs[item.inspectItemParam.ImageIndex], matchResult, ref inspectResult, ref commonDatas, RunMode.自动模式);
                    }
                }
                inspectResult.StageTime.Add("检测耗时:" + SW_time.ElapsedMilliseconds.ToString());
                inspectResult.StageTime.AddRange(matchResult.StageTime);
                SW_time.Stop();
                //根据检测结果保存晶粒小图
                if (inspectPlatParam.isSaveNGCryImg)
                {
                    InspectResult inspectResult1 = new InspectResult();
                    List<HObject> imgsFor = new List<HObject>();

                    string basePath = commonDatas.ImgSavePath + "\\CryNGImg\\" + gradRow + "_" + gradCol;

                    if (inspectResult != null)
                    {
                        try
                        {
                            using (MemoryStream ms = new MemoryStream())
                            {
                                XmlSerializer xs = new XmlSerializer(typeof(InspectResult));
                                xs.Serialize(ms, inspectResult);
                                ms.Seek(0, SeekOrigin.Begin);
                                inspectResult1 = (InspectResult)xs.Deserialize(ms);
                                ms.Close();
                            }
                        }
                        catch (FileNotFoundException) { }
                    }

                    foreach (HObject item in imgs)
                    {
                        imgsFor.Add(item.Clone());
                    }

                    Task task = Task.Factory.StartNew(() =>
                    {
                        HObject cryNGRec = new HObject();
                        cryNGRec.GenEmptyObj();
                        HObject imgReduced = new HObject();
                        imgReduced.GenEmptyObj();

                        if (!Directory.Exists(basePath))
                        {
                            Directory.CreateDirectory(basePath);
                        }

                        foreach (CryInspectMes item in inspectResult1.CryInspectMes)
                        {
                            if (!item.Result)
                            {
                                HOperatorSet.GenRectangle2(out cryNGRec, item.MatchRow, item.MatchColumn, item.MatchPhi,
                                    (inspectPlatParam.CryImgWidth / 2) + 30, (inspectPlatParam.CryImgHeight / 2) + 30);

                                for (int i = 0; i < imgsFor.Count; i++)
                                {
                                    HOperatorSet.ReduceDomain(imgsFor[i], cryNGRec, out imgReduced);
                                    HOperatorSet.CropDomain(imgReduced, out imgReduced);
                                    HOperatorSet.WriteImage(imgReduced, "hobj", 0, basePath + "\\" + item.MatchRow + "_" + item.MatchColumn + "_" + i.ToString());
                                }
                            }
                        }

                        foreach (var item in imgsFor)
                        {
                            item.Dispose();
                        }
                    });

               
                }
            }
        }

        /// <summary>
        /// 传入一组图像，再根据选中的检测项进行匹配
        /// </summary>
        /// <param name="imgs"></param>
        /// <param name="matchResult"></param>
        /// <returns></returns>
        public InspectRunStatus StartMatch(List<HObject> imgs, ref MatchMeths.MatchResult matchResult,out string mes)
        {
            int width = 0, height = 0;
            mes = "";
            InspectRunStatus status = InspectRunStatus.未设定匹配项;
            SW_time.Restart();
            foreach (COTInspectItem item in InspectItems)
            {
                if (item.inspectItemParam.UseToMatch)
                {
                    width = item.inspectItemParam.CartImageWidth;
                    height = item.inspectItemParam.CartImageHeight;
                    status = item.StartMatch(imgs[item.inspectItemParam.ImageIndex], ref matchResult);
                    break;
                }
            }
            matchResult.StageTime.Insert(0, "匹配部分:" + SW_time.ElapsedMilliseconds);
            if (status== InspectRunStatus.检测正常)
            { 
                //启用定位补偿,启用时需保证每道光都做过定位模板
                if (inspectPlatParam.LocationMakeUpParam.UseLocationMakeUp)
                {
                    SW_time.Restart();
                    if (matchResult.DRows.Count > 0)
                    {
                        CalLocaDiff(imgs, width, height, ref matchResult, out mes);
                    }
                    matchResult.StageTime.Insert(1, "匹配定位补偿:" + SW_time.ElapsedMilliseconds);
                }
            }
          
            return status;
        }
        
        /// <summary>
        /// 各检测项定位误差计算
        /// </summary>
        /// <param name="imgs">定位图像集合</param>
        /// <param name="width">宽度param>
        /// <param name="height">高</param>
        /// <param name="matchResult">检测结果</param>
        /// <param name="mes">信息</param>
        private void CalLocaDiff(List<HObject> imgs, int width, int height, ref MatchMeths.MatchResult matchResult,out string mes)
        {
     
            mes = "";
            HObject aimRegion;
            HOperatorSet.GenEmptyObj(out aimRegion);
            HObject PointRegion;
            HOperatorSet.GenEmptyObj(out PointRegion);
            HObject aimImg;
            HOperatorSet.GenEmptyObj(out aimImg);

            StringBuilder stringBuilder;
            try
            {
                foreach (COTInspectItem item in InspectItems)
                {
                    stringBuilder = new StringBuilder();
                    stringBuilder.Append(item.InspectItemName + ":\r\n");
                    int iteraNum = 0;
                    if (item.inspectItemParam.UseToMatch == false)
                    {
                        if (item.inspectItemParam.UseToInspect == true)
                        {

                            MatchMeths.MatchLocation matchLocation = new MatchMeths.MatchLocation();
                            foreach (var matchLoca in matchResult.matchLocations)
                            {
                                if (matchLoca.InspectItemName == item.InspectItemName)
                                {
                                    matchLocation = matchLoca;
                                    break;
                                }
                            }

                        CalLocaDiff:
                            iteraNum++;
                            //随机点数
                            Random random = new Random();
                            int[] num = new int[inspectPlatParam.LocationMakeUpParam.MakeUpInspectNum];
                            if (matchResult.DRows.Count > 1)
                            {
                                for (int i = 0; i < inspectPlatParam.LocationMakeUpParam.MakeUpInspectNum; i++)
                                {
                                    num[i] = random.Next(matchResult.DRows.Count - 1);
                                }
                            }
                            else
                            {
                                for (int i = 0; i < inspectPlatParam.LocationMakeUpParam.MakeUpInspectNum; i++)
                                {
                                    num[i] = 0;
                                }
                            }


                            List<double> rowDiffs = new List<double>();
                            List<double> colDiffs = new List<double>();

                            double matchLocaRowDiff = matchLocation.MatchLocaRow - item.matchMeth.matchParam.MatchBaseLocaRow + matchLocation.MatchLocaRowDiff;
                            double matchLocaColDiff = matchLocation.MatchLocaCol - item.matchMeth.matchParam.MatchBaseLocaCol + matchLocation.MatchLocaColDiff;

                            MatchMeths.MatchResult matchResultDiffTest = new MatchMeths.MatchResult();

                            double rowDiff, colDiff;


                            for (int i = 0; i < inspectPlatParam.LocationMakeUpParam.MakeUpInspectNum; i++)
                            {
                                HOperatorSet.GenRectangle2(out PointRegion, matchResult.DRows[num[i]], matchResult.DColumns[num[i]], matchResult.DPhis[num[i]], (width / 2) + inspectPlatParam.LocationMakeUpParam.DilaSize, (height / 2) + inspectPlatParam.LocationMakeUpParam.DilaSize);
                                HOperatorSet.ReduceDomain(imgs[item.inspectItemParam.ImageIndex], PointRegion, out aimImg);
                                item.StartMatchOnly(aimImg, ref matchResultDiffTest, 0, 0, 1);
                                //获取两个匹配点的行列偏差

                                if (matchResultDiffTest.Rows.Length > 0)
                                {
                                    rowDiff = matchResultDiffTest.Rows[0] - matchResult.DRows[num[i]];
                                    colDiff = matchResultDiffTest.Columns[0] - matchResult.DColumns[num[i]];

                                    rowDiffs.Add(rowDiff + matchLocaRowDiff);
                                    colDiffs.Add(colDiff + matchLocaColDiff);
                                }

                            }

                            if (rowDiffs.Count > 0)
                            {
                                double DiffMin = rowDiffs.Min();
                                double DiffMax = rowDiffs.Max();
                                double rowDiffrange = DiffMax - DiffMin;

                                DiffMin = colDiffs.Min();
                                DiffMax = colDiffs.Max();
                                double colDiffrange = DiffMax - DiffMin;


                                if (-inspectPlatParam.LocationMakeUpParam.RowAllowDiifRange < rowDiffrange && rowDiffrange < inspectPlatParam.LocationMakeUpParam.RowAllowDiifRange)
                                {
                                    if (-inspectPlatParam.LocationMakeUpParam.ColAllowDiifRange < colDiffrange && colDiffrange < inspectPlatParam.LocationMakeUpParam.ColAllowDiifRange)
                                    {

                                        matchLocation.MatchLocaRow += rowDiffs.Average();
                                        matchLocation.MatchLocaCol += colDiffs.Average();

                                        matchLocation.MatchColMakeUpValue = colDiffs.Average();
                                        matchLocation.MatchRowMakeUpValue = rowDiffs.Average();
                                        stringBuilder.Append("第" + iteraNum + "次迭代计算成功:\r\n" + "行补偿:" + rowDiffs.Average() + "\r\n" + "列补偿:" + colDiffs.Average() + "\r\n");
                                    }
                                    else
                                    {
                                        if (iteraNum <= inspectPlatParam.LocationMakeUpParam.IteraCount)
                                        {
                                            stringBuilder.Append("第" + iteraNum + "次迭代,列偏差超范围:\r\n" + "行偏差:" + rowDiffrange + "\r\n" + "列偏差:" + colDiffrange + "\r\n");
                                            goto CalLocaDiff;
                                        }
                                    }
                                }
                                else
                                {
                                    if (iteraNum <= inspectPlatParam.LocationMakeUpParam.IteraCount)
                                    {
                                        stringBuilder.Append("第" + iteraNum + "次迭代,行偏差超范围:\r\n" + "行偏差:" + rowDiffrange + "\r\n" + "列偏差:" + colDiffrange + "\r\n");
                                        goto CalLocaDiff;
                                    }
                                }
                            }
                            else
                            {
                                stringBuilder.Append("第" + iteraNum + "次迭代,未匹配到晶粒\r\n");
                                if (iteraNum <= inspectPlatParam.LocationMakeUpParam.IteraCount)
                                {
                                    goto CalLocaDiff;
                                }
                            }
                            mes += stringBuilder.ToString();
                        }
                    }
                }
                aimRegion.Dispose();
                aimImg.Dispose();
                PointRegion.Dispose();
            }
            catch (Exception ex)
            {
                if (logNet!=null)
                {
                    logNet.WriteError("定位补偿功能异常" + ex.ToString());
                }
                System.Windows.Forms.MessageBox.Show("定位补偿功能异常" + ex.ToString());
            }

         
        }
    
        /// <summary>
        /// 进行匹配，并且获得匹配时进行过处理的图像
        /// </summary>
        /// <param name="imgs">图像</param>
        /// <param name="dealImages">预处理图像</param>
        /// <param name="matchResult">匹配结果</param>
        /// <param name="mes">消息</param>
        /// <returns></returns>
        public InspectRunStatus GetMatchDealImage(List<HObject> imgs,out List<HObject> dealImages,ref MatchMeths.MatchResult matchResult,out string mes)
        {
            int width = 0, height = 0;
            mes = "";
            dealImages = new List<HObject>();
            InspectRunStatus status = InspectRunStatus.未设定匹配项;
            foreach (var item in imgs)
            {
                dealImages.Add(item.Clone());
            }
            foreach (COTInspectItem item in InspectItems)
            {
                if (item.inspectItemParam.UseToMatch)
                {
                    width = item.inspectItemParam.CartImageWidth;
                    height = item.inspectItemParam.CartImageHeight;
                    status = item.StartMatch(imgs[item.inspectItemParam.ImageIndex], ref matchResult);
                    break;
                }
            }

            HObject dealImg;
            HOperatorSet.GenEmptyObj(out dealImg);

            foreach (COTInspectItem item in InspectItems)
            {
               
                if (item.inspectItemParam.UseToInspect)
                {
                    dealImg = dealImages[item.inspectItemParam.ImageIndex].Clone();
                    if (item.matchMeth.matchParam.UseMedian)
                    {
                        item.matchMeth.MedianImg(ref dealImg);
                    }
                    if (item.matchMeth.matchParam.UseBinaryThreshold)
                    {
                        item.matchMeth.BinaryThresholdImg(ref dealImg);
                    }
                    dealImages.Insert(item.inspectItemParam.ImageIndex, dealImg.Clone());
                    dealImages.RemoveAt(item.inspectItemParam.ImageIndex + 1);
                }
          
            }

            //启用定位补偿,启用时需保证每道光都做过定位模板
            if (inspectPlatParam.LocationMakeUpParam.UseLocationMakeUp)
            {
                CalLocaDiff(imgs, width, height, ref matchResult, out mes);
            }
            return status;
        }

        /// <summary>
        /// 初始化检测台的参数
        /// </summary>
        /// <returns></returns>
        private void InitParam()
        {
            try
            {
                XmlSerializer xs = new XmlSerializer(typeof(InspectPlatParam));
                if (!Directory.Exists(InspectPlatPath))
                {
                    Directory.CreateDirectory(InspectPlatPath);
                }
                if (File.Exists(InspectPlatPath + "\\" + PlatParamName))
                {
                    Stream stream = new FileStream(InspectPlatPath + "\\" + PlatParamName, FileMode.Open, FileAccess.Read, FileShare.Read);
                    inspectPlatParam = xs.Deserialize(stream) as InspectPlatParam;
                    stream.Close();
                }
                else
                {
                    initStatus = InitStatus.检测台目标文件不存在;
                    return;
                }
             
                if (inspectPlatParam != null)
                {
                    foreach (var item in inspectPlatParam.InspectItems)
                    {
                        COTInspectItem inspect = new COTInspectItem(InspectPlatPath, item);
                        InspectItems.Add(inspect);
                    }
                }
              
            }
            catch(Exception ex)
            {
                if (logNet != null)
                {
                    logNet.WriteError(inspectPlatParam.InspectPlatType.ToString() + "保存参数失败");
                    logNet.WriteException(ex);
                }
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
                XmlSerializer xs = new XmlSerializer(typeof(InspectPlatParam));
                if (!Directory.Exists(InspectPlatPath))
                {
                    Directory.CreateDirectory(InspectPlatPath);
                }
                using (Stream stream = new FileStream(InspectPlatPath + "\\" + PlatParamName, FileMode.Create, FileAccess.Write, FileShare.Read))
                {
                    xs.Serialize(stream, inspectPlatParam);
                    stream.Close();
                }

                foreach (var item in InspectItems)
                {
                    item.SaveParam();
                }

                return true;

            }
            catch (Exception ex)
            {
                if (logNet!=null)
                {
                    logNet.WriteError(inspectPlatParam.InspectPlatType.ToString() + "保存参数失败");
                    logNet.WriteException(ex);
                }
                return false;
            }
       
        }

        /// <summary>
        /// 根据传入名称返回与名称一致的检测项
        /// </summary>
        /// <param name="Name"></param>
        /// <returns></returns>
        public bool GetInspectItem(string Name,out COTInspectItem Inspect)
        {
            Inspect = null;
            foreach (var item in InspectItems)
            {
                if (item.InspectItemName == Name)
                {
                    Inspect = item;
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 判断是否初始化完成
        /// </summary>
        /// <returns></returns>
        public bool IsInitFinish(out string InitMes)
        {
            bool isInitOK = true;
            InitMes = "";
            StringBuilder strb_initMes = new StringBuilder();
            try
            {
                if (initStatus!=InitStatus.初始化完成)
                {
                    strb_initMes.Append(InspectPlatName + ":" + initStatus.ToString()+"\r\n");
                    isInitOK = false;
                }
                else
                {
                    #region 判断各检测是否初始化完成
                    foreach (var inspectItem in InspectItems)
                    {
                        if (inspectItem.GetInitStatus() != InitStatus.初始化完成)
                        {
                            strb_initMes.Append(inspectItem.InspectItemName + ":" + inspectItem.GetInitStatus().ToString() + "\r\n");
                            isInitOK = false;
                        }
                        else
                        { 
                            #region 判断各检测项的各个区域是否初始化完成
                            foreach (var region in inspectItem.regions)
                            {
                                if (region.GetInitStatus() != InitStatus.初始化完成)
                                {
                                    strb_initMes.Append(inspectItem.InspectItemName + "_" + region.RegionName + ":" + region.GetInitStatus().ToString() + "\r\n");
                                    isInitOK = false;
                                }
                                else
                                {
                                    #region 判断各区域里检测方法是否初始化完成
                                    if (region is CartoonRegion)
                                    {
                                        CartoonRegion cartoonRegion = region as CartoonRegion;
                                        foreach (var meth in cartoonRegion.InspectMeths)
                                        {
                                            if (meth.GetInitStatus() != InitStatus.初始化完成)
                                            {
                                                strb_initMes.Append(inspectItem.InspectItemName + "_" + region.RegionName + "_" + meth.GetBaseParam().MethName + ":" + meth.GetInitStatus().ToString() + "\r\n");
                                                isInitOK = false;
                                            }
                                        }
                                    }
                                    #endregion
                                }
                            }
                            #endregion
                        }
                    }
                    #endregion
                }

                InitMes = strb_initMes.ToString();
                if (isInitOK)
                {
                    isInitSuccessful = true;
                }
                else
                {
                    isInitSuccessful = false;
                }
                return isInitOK;
            }
            catch (Exception ex)
            {
                InitMes = ex.ToString();
                return false;
            }
        }

        /// <summary>
        /// 获取该检测台有的检测方法名称列表。
        /// </summary>
        /// <returns></returns>
        public List<string> GetInspectMethList()
        {
            List<string> InspectMeths = new List<string>();
            foreach (var inspectItem in InspectItems)
            {
                foreach (var region in inspectItem.regions)
                {
                    if (region is CartoonRegion)
                    {
                        CartoonRegion cartoonRegion = region as CartoonRegion;
                        foreach (var meth in cartoonRegion.InspectMeths)
                        {
                            InspectMeths.Add(inspectPlatParam.InspectPlatType + "&" + inspectItem.InspectItemName + "&" + region.RegionName + "&" + meth.GetBaseParam().MethName);
                        }
                    }
                }
            }
            return InspectMeths;
        }
    }
    public class InspectPlatParam
    {
        /// <summary>
        /// 存取着所有检测项的名称，用来检索
        /// </summary>
        public List<string> InspectItems=new List<string>();

        /// <summary>
        /// 用于检测的数量
        /// </summary>
        public int InspectItemNum = 3;

        /// <summary>
        /// 检测台类型
        /// </summary>
        public InspectPlatType InspectPlatType = InspectPlatType.正检;

        /// <summary>
        /// 晶粒宽度
        /// </summary>
        public double CryImgWidth = 0;
        
        /// <summary>
        /// 晶粒高度
        /// </summary>
        public double CryImgHeight = 0;


        /// <summary>
        /// 保存晶粒NG图
        /// </summary>
        public bool isSaveNGCryImg = false;

        /// <summary>
        /// 定位误差计算设置
        /// </summary>
        public LocationMakeUpParam LocationMakeUpParam = new LocationMakeUpParam(); 
    }


    public class LocationMakeUpParam
    {
        /// <summary>
        /// 启用定位补偿
        /// </summary>
        public bool UseLocationMakeUp = false;
        /// <summary>
        /// 补偿检测数目
        /// </summary>
        public int MakeUpInspectNum = 5;
        /// <summary>
        /// 扩大范围
        /// </summary>
        public int DilaSize = 15;
        /// <summary>
        /// 行偏差范围
        /// </summary>
        public double RowAllowDiifRange = 10;
        /// <summary>
        /// 列偏差范围
        /// </summary>
        public double ColAllowDiifRange = 10;
        /// <summary>
        /// 忽略数目
        /// </summary>
        public int ErrorIgnoreNum = 2;
        /// <summary>
        /// 迭代数目
        /// </summary>
        public int IteraCount = 3;
    }
}
