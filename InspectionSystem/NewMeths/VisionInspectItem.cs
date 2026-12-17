using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HalconDotNet;
using System.Drawing;
using System.Xml.Serialization;
using System.IO;

namespace InspectionSystem
{
    public class VisionInspectItem
    {
        public VisionInspectItem(string platPath,string inspectItemName)
        {
            try
            {
                InspectItemPath = platPath + "\\" + inspectItemName;
                InspectItemName = inspectItemName;

                InitParam();
               
              
                if (inspectItemParam.UseVariationCompare)
                {
                    foreach (string item in inspectItemParam.VariationModelNames)
                    {
                        VariationModelMeth Model = new VariationModelMeth(InspectItemPath, item, inspectItemParam.CartImageWidth, inspectItemParam.CartImageHeight);
                        VaritionModels.Add(Model);
                    }
                }
                else
                {
                    foreach (string item in inspectItemParam.VariationModelNames)
                    {
                        VariationModelMeth Model = new VariationModelMeth(InspectItemPath, item, false, inspectItemParam.CartImageWidth, inspectItemParam.CartImageHeight);
                        VaritionModels.Add(Model);
                    }
                }

                if (inspectItemParam.DieTypes != null)
                {
                    if (VisionInspectPlat.MuiltFuction)
                    {
                        for (int i = 0; i < inspectItemParam.DieTypes.Count; i++)
                        {
                            dieTypes.Add(new VisionInspectDieType(InspectItemPath, inspectItemParam.DieTypes[i]));
                        }
                    }
                    else
                    {
                        dieTypes.Add(new VisionInspectDieType(InspectItemPath, "Default", inspectItemParam.CartImageWidth, inspectItemParam.CartImageHeight));
                    }
                }

                initStatus = InitStatus.初始化完成;
            }
            catch(Exception ex)
            {
                Log.Error(inspectItemName + "初始化异常");
                Log.Exception(ex);
                initStatus = InitStatus.检测项初始化异常;
            }
        }
        public VisionInspectItem(string platPath, string inspectItemName,int cryWidth, int cryHeight)
        {
            try
            {
                InspectItemPath = platPath + "\\" + inspectItemName;
                InspectItemName = inspectItemName;

                InitParam();

                if (inspectItemParam.UseVariationCompare)
                {
                    foreach (string item in inspectItemParam.VariationModelNames)
                    {
                        VariationModelMeth Model = new VariationModelMeth(InspectItemPath, item, inspectItemParam.CartImageWidth, inspectItemParam.CartImageHeight);
                        VaritionModels.Add(Model);
                    }
                }
                else
                {
                    foreach (string item in inspectItemParam.VariationModelNames)
                    {
                        VariationModelMeth Model = new VariationModelMeth(InspectItemPath, item, false, inspectItemParam.CartImageWidth, inspectItemParam.CartImageHeight);
                        VaritionModels.Add(Model);
                    }
                }
                inspectItemParam.CartImageHeight = cryHeight;
                inspectItemParam.CartImageWidth = cryWidth;
                if (inspectItemParam.DieTypes != null)
                {
                    if (VisionInspectPlat.MuiltFuction)
                    {
                        for (int i = 0; i < inspectItemParam.DieTypes.Count; i++)
                        {
                            dieTypes.Add(new VisionInspectDieType(InspectItemPath, inspectItemParam.DieTypes[i]));
                        }
                    }
                    else
                    {
                        dieTypes.Add(new VisionInspectDieType(InspectItemPath, "Default", cryWidth, cryHeight));
                    }
                }

                initStatus = InitStatus.初始化完成;
            }
            catch (Exception ex)
            {
                Log.Error(inspectItemName + "初始化异常");
                Log.Exception(ex);
                initStatus = InitStatus.检测项初始化异常;
            }
        }
        /// <summary>
        /// 检测项参数
        /// </summary>
        public InspectItemParam inspectItemParam = new InspectItemParam();

        /// <summary>
        /// 当前检测项名称
        /// </summary>
        public string InspectItemName = "第几道光";

        /// <summary>
        /// 当前检测项路径
        /// </summary>
        public string InspectItemPath;




        /// <summary>
        /// 差异模板对象
        /// </summary>
        [XmlIgnore]
        public List<VariationModelMeth> VaritionModels = new List<VariationModelMeth>();
  

        /// <summary>
        /// 各个检测区域对象
        /// </summary>
        [XmlIgnore]
        public List<VisionInspectDieType> dieTypes = new List<VisionInspectDieType>();


        /// <summary>
        /// 初始化状态
        /// </summary>
        [XmlIgnore]
        public InitStatus initStatus;


        #region 匹配
        ///// <summary>
        ///// 进行匹配,轮廓匹配直接在彩图上进行匹配
        ///// </summary>
        ///// <param name="img">检测图像</param>
        ///// <param name="matchResult">匹配结果</param>
        ///// <returns></returns>
        //public InspectRunStatus StartMatch(HObject img, ref MatchMeths.MatchResult matchResult, string matchResultType = "All")
        //{
        //    if (matchMeth.StartMatch(img, InspectItemName, ref matchResult, matchResultType)!=MatchMeths.MatchRunStatus.定位正常)
        //    {
        //        return InspectRunStatus.定位失败;
        //    }
        //    else
        //    {
        //        return InspectRunStatus.检测正常;
        //    }
        //}

        ///// <summary>
        ///// 进行匹配,轮廓匹配直接在彩图上进行匹配
        ///// </summary>
        ///// <param name="img">检测图像</param>
        ///// <param name="matchResult">匹配结果</param>
        ///// <returns></returns>
        //public bool ShowMatchArea(HObject img, out HObject area)
        //{
        //    return matchMeth.ShowMatchArea(img, InspectItemName, out area);
        //}
        //public bool ShowMatchSearchArea(out HObject area)
        //{
        //    return matchMeth.ShowMatchSearchArea(out area);
        //}
        ///// <summary>
        ///// 只进行匹配，不进行剔除，排序等阶段
        ///// </summary>
        ///// <param name="img">检测图像</param>
        ///// <param name="matchResult">匹配结果</param>
        ///// <returns></returns>
        //public InspectRunStatus StartMatchOnly(HObject img, ref MatchMeths.MatchResult matchResult,double AngleStartRad=0,double AngleExtentRad=0,double numMatches=0,double score=0, string matchResultType = "All")
        //{
        //    if (matchMeth.StartMatchOnly(img, ref matchResult, matchResultType, AngleStartRad, AngleExtentRad, numMatches, score)!=MatchMeths.MatchRunStatus.定位正常)
        //    {
        //        return InspectRunStatus.定位失败;
        //    }
        //    else
        //    {
        //        return InspectRunStatus.检测正常;
        //    }
           
        //}

        //public bool GetDealImage(HObject img ,out HObject dealImage)
        //{
        //    dealImage = new HObject();
        //    if (matchMeth.DealImage(img, matchMeth.GetMatchParam(), out dealImage))
        //    {
        //        return true;
        //    } 
        //    else
        //    {
        //        return false;
        //    }
          
        //}
        #endregion

        #region old
        ///// <summary>
        ///// 进行检测
        ///// </summary>
        ///// <param name="img"></param>
        ///// <param name="matchResult"></param>
        ///// <param name="inspectResult"></param>
        ///// <param name="runMode"></param>
        ///// <returns></returns>
        //public void StartInspect(HObject img, MatchMeths.MatchResult matchResult, ref InspectResult inspectResult, ref CommonDatas commonDatas, RunMode runMode)
        //{
        //    List<HObject> inspectImgs = new List<HObject>();

        //    HObject emptyRegion;
        //    HOperatorSet.GenEmptyObj(out emptyRegion);


        //    HTuple isEmpty = new HTuple();
        //    HTuple imgChannel = new HTuple();
        //    /// 该检测项的匹配原点
        //    MatchMeths.MatchLocation matchLocation = new MatchMeths.MatchLocation();


        //    if (inspectItemParam.SubInspectItem)
        //    {
        //        commonDatas.CurrentResultDataType = ResultDataType.背面;
        //    }
        //    else
        //    {
        //        commonDatas.CurrentResultDataType = ResultDataType.正面;
        //    }
        //    //确认该道光的模板原点坐标
        //    foreach (MatchMeths.MatchLocation item in matchResult.matchLocations)
        //    {
        //        if (item.InspectItemName == InspectItemName)
        //        {
        //            matchLocation = item;
        //            break;
        //        }
        //    }


        //    isEmpty.Dispose();
        //    HOperatorSet.TestEqualObj(img, emptyRegion, out isEmpty);
        //    if (isEmpty != 1)
        //    {
        //        imgChannel.Dispose();
        //        HOperatorSet.CountChannels(img, out imgChannel);

        //        inspectImgs.Add(img);
        //        //是否彩色图
        //        if (imgChannel == 3)
        //        {
        //            HObject imgRed;
        //            HObject imgGreen;
        //            HObject imgBlue;
        //            HObject imgGray;
        //            RgbToGray(img, out imgRed, out imgGreen, out imgBlue, out imgGray);

        //            inspectImgs.Add(imgRed);
        //            inspectImgs.Add(imgGreen);
        //            inspectImgs.Add(imgBlue);
        //            inspectImgs.Add(imgGray);
        //        }

        //        for (int i = 0; i < inspectResult.CryInspectMes.Count; i++)
        //        {
        //            inspectResult.CryInspectMes[i].Homat2D.Dispose();
        //            //获得该检测项的模板原点后进行计算，得到每个晶粒的变换矩阵,并生成每个晶粒的信息集合类
        //            HOperatorSet.VectorAngleToRigid(matchLocation.MatchLocaRow, matchLocation.MatchLocaCol, matchLocation.MatchLocaPhi,
        //            inspectResult.CryInspectMes[i].MatchRow, inspectResult.CryInspectMes[i].MatchColumn, inspectResult.CryInspectMes[i].MatchPhi, out inspectResult.CryInspectMes[i].Homat2D);

        //            inspectResult.CryInspectMes[i].BackHomat2D.Dispose();
        //            //获得该检测项的模板原点后进行计算，得到每个晶粒的变换矩阵,并生成每个晶粒的信息集合类
        //            HOperatorSet.VectorAngleToRigid(inspectResult.CryInspectMes[i].MatchRow, inspectResult.CryInspectMes[i].MatchColumn, inspectResult.CryInspectMes[i].MatchPhi, 
        //                matchLocation.MatchLocaRow, matchLocation.MatchLocaCol, matchLocation.MatchLocaPhi, out inspectResult.CryInspectMes[i].BackHomat2D);

        //            foreach (CryMatchPoint item in inspectResult.CryInspectMes[i].MatchPoint.subMatchPoint)
        //            {
        //                HTuple hom2D;
        //                HOperatorSet.VectorAngleToRigid(matchLocation.MatchLocaRow, matchLocation.MatchLocaCol, matchLocation.MatchLocaPhi, item.Row, item.Col, item.Angle, out hom2D);
        //                inspectResult.CryInspectMes[i].Homat2Ds.Add(hom2D);
        //            }
        //        }

        //        inspectResult.MatchLocalRow = matchLocation.MatchLocaRow;
        //        inspectResult.MatchLocalColumn = matchLocation.MatchLocaCol;
        //        inspectResult.MatchLocalAngle = matchLocation.MatchLocaPhi;
        //        if (inspectItemParam.UseVariationCompare)
        //        {
        //            DateTime dateTime1 = DateTime.Now;
        //            InspectRegionTime inspectRegionTime = new InspectRegionTime(InspectItemName + "_差异耗时");
        //            inspectResult.InspectRegionTimes.Add(inspectRegionTime);
        //            foreach (VariationModelMeth item in VaritionModels)
        //            {
        //                if (item.VaritionParam.Use)
        //                {
        //                    item.StartVariationCompare(inspectImgs, ref inspectResult, ref commonDatas, runMode);
        //                }
        //            }
        //            inspectResult.StageTime.Add(InspectItemName + "_差异耗时:" + (DateTime.Now - dateTime1).TotalMilliseconds.ToString("f3"));
        //            inspectRegionTime.Time = (DateTime.Now - dateTime1).TotalMilliseconds.ToString("f3");
        //        }


        //        string curInspectItem;
        //        foreach (CartoonRegion item in regions)
        //        {
        //            InspectRegionTime inspectRegionTime = new InspectRegionTime(item.RegionName);
        //            inspectResult.InspectRegionTimes.Add(inspectRegionTime);
        //            DateTime dateTime = DateTime.Now;
        //            //设置当前检测区域
        //            commonDatas.CurrentInspectRegionName = item.RegionName;
        //            curInspectItem = commonDatas.CurrentInspectItemName;

        //            if (runMode == RunMode.单颗模式)
        //            {
        //                foreach (CryInspectMes mes in inspectResult.CryInspectMes)
        //                {
        //                    mes.defectRegions.Add(new DefectRegion(item.RegionName));
        //                }
        //            }
        //            //输入的图像应该是对应光的图像
        //            item.StartColorInspect(inspectImgs, matchResult, ref inspectResult, ref commonDatas, runMode);
        //            inspectRegionTime.Time = (DateTime.Now - dateTime).TotalMilliseconds.ToString("f3");
        //        }
        //    }
        //    else
        //    {
        //        //如果图像为空
        //        for (int i = 0; i < matchResult.Rows.Length; i++)
        //        {
        //            //新建每个晶粒检测信息存储对象
        //            CryInspectMes cryInspectMes = new CryInspectMes();
        //            cryInspectMes.MatchRow = matchResult.Rows[i];
        //            cryInspectMes.MatchColumn = matchResult.Columns[i];
        //            cryInspectMes.MatchPhi = matchResult.Phis[i];
        //            cryInspectMes.MatchScore = matchResult.Scores[i];
        //            //获得该检测项的模板原点后进行计算，得到每个晶粒的变换矩阵,并生成每个晶粒的信息集合类
        //            HOperatorSet.VectorAngleToRigid(matchLocation.MatchLocaRow, matchLocation.MatchLocaCol, matchLocation.MatchLocaPhi,
        //               cryInspectMes.MatchRow, cryInspectMes.MatchColumn, cryInspectMes.MatchPhi, out cryInspectMes.Homat2D);

        //            cryInspectMes.Result = false;
        //            cryInspectMes.Bin = "999";
        //            cryInspectMes.CryNGReason = InspectRunStatus.检测图像为空.ToString() + ":" + InspectItemName;
        //            inspectResult.CryInspectMes.Add(cryInspectMes);
        //        }
        //    }
        //    emptyRegion.Dispose();
        //    isEmpty.Dispose();
        //    imgChannel.Dispose();
        //    for (int i = 0; i < inspectImgs.Count; i++)
        //    {
        //        if (i==(int)ImageType.原图)
        //        {
        //            continue;
        //        }
        //        inspectImgs[i].Dispose();
        //    }
        //    inspectImgs.Clear();
        //    inspectImgs = null;
        //}
        #endregion

        /// <summary>
        /// 进行检测
        /// </summary>
        /// <param name="img"></param>
        /// <param name="matchResult"></param>
        /// <param name="inspectResult"></param>
        /// <param name="runMode"></param>
        /// <returns></returns>
        public void StartDieItemInspect(HObject img, ref InspectResult inspectResult, ref CommonDatas commonDatas, RunMode runMode)
        {

            if (inspectItemParam.SubInspectItem)
            {
                commonDatas.CurrentResultDataType = ResultDataType.背面;
            }
            else
            {
                commonDatas.CurrentResultDataType = ResultDataType.正面;
            }
            HObject emptyRegion;
            HObject realImage;
            HObject tran;
            HOperatorSet.GenEmptyObj(out emptyRegion);
            HOperatorSet.GenEmptyObj(out tran);
            HOperatorSet.GenEmptyObj(out realImage);
            HTuple isEmpty = new HTuple();
            HTuple imgChannel = new HTuple();

         
            bool colorImage = false;
            imgChannel.Dispose();
            HOperatorSet.CountChannels(img, out imgChannel);
            if (imgChannel == 3)
            {
                colorImage = true;
            }
            bool existDeep = ExistDeepMeth();

            if (existDeep)
            {
                tran.Dispose();
                HOperatorSet.ConvertImageType(img, out tran, "real");
                realImage.Dispose();
                HOperatorSet.ScaleImage(tran, out realImage, 1, -127);
            }


            InspectDieTypeTime dieTypeCropImgTime = new InspectDieTypeTime(InspectItemName + "_获取晶粒图耗时");
            CryMatchPoint cryMatchPoint;
            for (int i = 0; i < inspectResult.CryInspectMes.Count; i++)
            {
                cryMatchPoint= inspectResult.CryInspectMes[i].mCryInspectPoint.GetSelectMatchData(inspectItemParam.FollowMatchName);
                if (cryMatchPoint!=null)
                {
                    List<HObject> cryChannelImage = new List<HObject>();
                    HObject oriImg;
                    HOperatorSet.AffineTransImageSize(img, out oriImg, cryMatchPoint.GetHomat2D(), "constant", inspectItemParam.CartImageWidth, inspectItemParam.CartImageHeight);
             
                    cryChannelImage.Add(oriImg);
                    //是否彩色图
                    if (colorImage)
                    {
                        HObject red, green, blue, gray;
                        VisionInspectPlat.RgbToGray(oriImg, out red, out green, out blue, out gray);
                        cryChannelImage.Add(red);
                        cryChannelImage.Add(green);
                        cryChannelImage.Add(blue);
                        cryChannelImage.Add(gray);
                    }
                    if (existDeep)
                    {
                        HObject tran3;
                        HOperatorSet.AffineTransImageSize(realImage, out tran3, cryMatchPoint.GetHomat2D(), "constant", inspectItemParam.CartImageWidth, inspectItemParam.CartImageHeight);
                        inspectResult.CryInspectMes[i].CryImages.Add(new VariaCryImage(commonDatas.CurrentInspectItemName, cryChannelImage, tran3));
                    }
                    else
                    {
                        inspectResult.CryInspectMes[i].CryImages.Add(new VariaCryImage(commonDatas.CurrentInspectItemName, cryChannelImage));
                    }
                  
                }
                else
                {
                    inspectResult.CryInspectMes[i].Result = false;
                    inspectResult.CryInspectMes[i].CryNGReason = "未获取到晶粒定位信息";
                }
            }
            if (runMode == RunMode.测试模式)
            {
                dieTypeCropImgTime.SetTime();
                InspectItemTime itemTime = inspectResult.InspectItemTimes.Find(s => s.Name.Equals(InspectItemName));
                if (itemTime != null)
                {
                    itemTime.ColTimes.Add(dieTypeCropImgTime);
                }

            }
            inspectResult.StageTime.Add(InspectItemName + "_获取晶粒图耗时:" + (DateTime.Now - dieTypeCropImgTime.StartDate).TotalMilliseconds.ToString("f3"));

            if (inspectItemParam.UseVariationCompare)
            {
                InspectDieTypeTime dieTypeTime = new InspectDieTypeTime(InspectItemName + "_差异耗时");

                foreach (VariationModelMeth item in VaritionModels)
                {
                    if (item.VaritionParam.ReTrainModelWhenInspect)
                    {
                        if (runMode != RunMode.单颗模式)
                        {
                            item.TrainTemporaryModel(inspectResult.CryInspectMes, commonDatas.CurrentInspectItemIndex);
                        }
                        item.StartVariationCompare(commonDatas.CurrentInspectItemIndex, ref inspectResult, ref commonDatas, runMode);
                    }
                    else
                    {
                        item.StartVariationCompare(commonDatas.CurrentInspectItemIndex, ref inspectResult, ref commonDatas, runMode);
                    }

                }

                if (runMode == RunMode.测试模式)
                {
                    dieTypeTime.SetTime();
                    InspectItemTime itemTime = inspectResult.InspectItemTimes.Find(s => s.Name.Equals(InspectItemName));
                    if (itemTime != null)
                    {
                        itemTime.ColTimes.Add(dieTypeTime);
                    }

                }
                inspectResult.StageTime.Add(InspectItemName + "_差异耗时:" + (DateTime.Now - dieTypeTime.StartDate).TotalMilliseconds.ToString("f3"));

            }

            List<HObject> globalImages = new List<HObject>();
            globalImages.Add(img);
            if (colorImage)
            {
                HObject red, green, blue, gray;
                VisionInspectPlat.RgbToGray(img, out red, out green, out blue, out gray);
                globalImages.Add(red);
                globalImages.Add(green);
                globalImages.Add(blue);
                globalImages.Add(gray);
            }
           

            string curInspectItem;
            foreach (VisionInspectDieType item in dieTypes)
            {
                InspectDieTypeTime dieTypeTime = new InspectDieTypeTime(item.DieTypeName);
                if (runMode == RunMode.测试模式)
                {
                    InspectItemTime itemTime = inspectResult.InspectItemTimes.Find(s => s.Name.Equals(InspectItemName));
                    if (itemTime != null)
                    {
                        itemTime.ColTimes.Add(dieTypeTime);
                    }

                }
                foreach (CryInspectMes mes in inspectResult.CryInspectMes)
                {
                    mes.defectDieTypeInfos.Add(new DefectDieTypeInfo(item.DieTypeName));
                    mes.cryDieTypeResults.Add(new CryDieTypeResult(item.DieTypeName, item.inspectDieTypeParam._RegionColor, item.inspectDieTypeParam.RowScanCount, item.inspectDieTypeParam.ColumnScanCount));
                }

                curInspectItem = commonDatas.CurrentInspectItemName;
                commonDatas.CurrentInspectDieTypeName = item.DieTypeName;

                //输入的图像应该是对应光的图像
                item.StartDieTypeInspect(globalImages,ref inspectResult, ref commonDatas, runMode);
                if (runMode == RunMode.测试模式)
                {
                    dieTypeTime.SetTime();
                }
                inspectResult.StageTime.Add(item.DieTypeName + "_耗时:" + (DateTime.Now - dieTypeTime.StartDate).TotalMilliseconds.ToString());

            }

            emptyRegion.Dispose();
            isEmpty.Dispose();
            imgChannel.Dispose();
            realImage.Dispose();
            tran.Dispose();
            for (int i = 1; i < globalImages.Count; i++)
            {
                globalImages[i].Dispose();
            }
            globalImages.Clear();
        }



        public bool ExistDeepMeth()
        {
            foreach (VisionInspectDieType item in dieTypes)
            {
                if (item.ExitDeepMeth())
                {
                    return true;
                }
            }
            return false;
        }
        /// <summary>
        /// 参数初始化
        /// </summary>
        private bool InitParam()
        {
            try
            {

                XmlSerializer xs = new XmlSerializer(typeof(InspectItemParam));

                if (File.Exists(InspectItemPath + "\\" + "InspectItemParam.xml"))
                {
                    using (Stream stream = new FileStream(InspectItemPath + "\\" + "InspectItemParam.xml", FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        inspectItemParam = xs.Deserialize(stream) as InspectItemParam;
                        stream.Close();
                    }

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
                Log.Error(InspectItemName + "初始化参数异常");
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
                    XmlSerializer xs = new XmlSerializer(typeof(InspectItemParam));

                    if (!Directory.Exists(InspectItemPath))
                    {
                        Directory.CreateDirectory(InspectItemPath);
                    }

                    using (Stream stream = new FileStream(InspectItemPath + "\\" + "InspectItemParam.xml", FileMode.Create, FileAccess.Write, FileShare.Read))
                    {
                        xs.Serialize(stream, inspectItemParam);
                        stream.Close();
                    }
                }
                catch (FileNotFoundException) { }

                foreach (VariationModelMeth item in VaritionModels)
                {
                    item.SaveParam();
                }
               
                foreach (var item in dieTypes)
                {
                    item.SaveParam();
                }

            }
            catch (Exception ex)
            {
                Log.Error(InspectItemName + "保存参数异常");
                Log.Exception(ex);
            }
        }

     
        ///// <summary>
        ///// 根据区域颜色返回区域项。
        ///// </summary>
        ///// <param name="regionColor"></param>
        ///// <returns></returns>
        //public CartoonRegion GetRegionItem(Color regionColor)
        //{
        //    foreach (var item in regions)
        //    {
        //        if (item.regionParam.RegionColor == regionColor)
        //        {
        //            return item;
        //        }
        //    }
        //    return null;
        //}
        //public bool GetRegionByColor(Color regionColor, out HObject inspectRegion)
        //{
        //    HOperatorSet.GenEmptyObj(out inspectRegion);
        //    try
        //    {

        //        foreach (var item in regions)
        //        {
        //            if (item.regionParam.RegionColor == regionColor)
        //            {
        //                inspectRegion = item.CartRegion.Clone();
        //                return true;
        //            }
        //        }
        //        return false;
        //    }
        //    catch (Exception ex)
        //    {
        //        Log.Error(InspectItemName + "获取区域Region异常");
        //        Log.Exception(ex);
        //        return false;
        //    }

        //}
        public VisionInspectDieType GetInspectDieType(string dieTypeName)
        {
            foreach (var item in dieTypes)
            {
                if (item.DieTypeName == dieTypeName)
                {
                    return item;
                }
            }
            return null;
        }

        /// <summary>
        /// 彩图转三通道，灰度图
        /// </summary>
        /// <param name="rgbImg">彩色图</param>
        /// <param name="imgRed"></param>
        /// <param name="imgGreen"></param>
        /// <param name="imgBlue"></param>
        /// <param name="imgGray"></param>
        public void RgbToGray(HObject rgbImg,out HObject imgRed,out HObject imgGreen,out HObject imgBlue,out HObject imgGray)
        {
            HOperatorSet.GenEmptyObj(out imgRed);
            HOperatorSet.GenEmptyObj(out imgGreen);
            HOperatorSet.GenEmptyObj(out imgBlue);
            HOperatorSet.GenEmptyObj(out imgGray);

            imgRed.Dispose(); imgGreen.Dispose(); imgBlue.Dispose();
            HOperatorSet.Decompose3(rgbImg, out imgRed, out imgGreen, out imgBlue);
            imgGray.Dispose();
            HOperatorSet.Rgb1ToGray(rgbImg, out imgGray);
        }
      
        //public void RemoveRegionObj(string regionName)
        //{
        //    CartoonRegion region = regions.FirstOrDefault(s => s.RegionName.Equals(regionName));
        //    if (region != null)
        //    {
        //        regions.Remove(region);
        //        inspectItemParam.Regions.Remove(regionName);
        //        region.DisposeData();
        //    }
        //}

        //public bool AddRegionObj(string regionName,Color regionColor,out string mes)
        //{
        //    mes = "";
        //    foreach (var item in regions)
        //    {
        //        if (item.RegionName == regionName)
        //        {
        //            mes += "已有同名区域，请重新命名";
        //            return false;
        //        }
        //        if (regionColor == item.regionParam.RegionColor)
        //        {
        //            mes += "该颜色已被使用，请使用其他颜色";
        //            return false;
        //        }
        //    }
        //    regions.Add(new CartoonRegion(InspectItemPath, regionName, regionColor));
        //    inspectItemParam.Regions.Add(regionName);
        //    return true;
        //}

        public InitStatus GetInitStatus()
        {
            if (initStatus == InitStatus.初始化完成)
            {
                foreach (var item in dieTypes)
                {
                    initStatus= item.GetInitStatus();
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
            foreach (VisionInspectDieType item in dieTypes)
            {
                item.DisposeData();
            }
         
        }
    }
   
    public class InspectItemParam
    {
        public MatchMeths.MatchClassType mMatchClassType { get; set; }


        /// <summary>
        /// 使用定位模板名称
        /// </summary>
        public string FollowMatchName="主定位";
        
        /// <summary>
        /// 该检测项是否进行检测
        /// </summary>
        public bool UseToInspect;


        /// <summary>
        /// 该道光是否进行差异对比
        /// </summary>
        public bool UseVariationCompare;


        /// <summary>
        /// 独自定位
        /// </summary>
        public bool BaseMatch = false;



        public int ItemIndex { get; set; } = 1;
        /// <summary>
        /// 设置背部检测项
        /// </summary>
        public bool SubInspectItem { get; set; } = false;

        /// <summary>
        /// 该检测项有哪些区域。
        /// </summary>
        public List<string> Regions = new List<string>();

        /// <summary>
        /// 该检测项有哪些区域。
        /// </summary>
        public List<string> DieTypes = new List<string>();

        ///// <summary>
        ///// 卡通图区域
        ///// </summary>
        //[XmlIgnore]
        //public HObject CartoonRegion = new HObject();

        /// <summary>
        /// 卡通图宽度
        /// </summary>
        public int CartImageWidth = 0;
        /// <summary>
        /// 卡通图高度
        /// </summary>
        public int CartImageHeight = 0;

        /// <summary>
        /// 差异模板对象
        /// </summary>
        public List<string> VariationModelNames = new List<string>();
    }
   
}
