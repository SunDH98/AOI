using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;
using HalconDotNet;
using System.Xml.Serialization;
using System.IO;

namespace InspectionSystem
{
    /// <summary>
    /// 卡通图区域
    /// </summary>
    public class CartoonRegion
    {
        #region 构造
        public CartoonRegion(string inspectItemPath, string regionName)
        {
            try
            {
                RegionName = regionName;
                RegionDir = inspectItemPath + "\\" + regionName + "\\";

           

                if (InitParam())
                {
                  
                    initStatus = InitStatus.初始化完成;
                }
                else
                {

                }
                regionParam.RegionName = regionName;
            }
            catch (Exception ex)
            {
                initStatus = InitStatus.检测区域初始化异常;
                Log.Error(regionName + "初始化异常");
                Log.Exception(ex);
            }
        }
        /// <summary>
        /// 新建一个新检测区域对象时使，默认初始化完成
        /// </summary>
        /// <param name="inspectItemPath"></param>
        /// <param name="regionName"></param>
        /// <param name="regionColor"></param>
        /// <param name="logNet"></param>
        /// <param name="regionIndex"></param>
        public CartoonRegion(string inspectItemPath, string regionName, Color regionColor,  int regionIndex = 0)
        {
            try
            {
             

                RegionName = regionName;
                RegionDir = inspectItemPath + "\\" + regionName;

                InitParam();

                regionParam.RegionColor = regionColor;

                if (regionIndex != 0)
                {
                    regionParam.RegionIndex = regionIndex;

                }

                for (int i = 0; i < regionParam.inspectMethsType.Count; i++)
                {
                    AddNewInspectMeth(regionParam.inspectMethsType[i], regionParam.inspectMethsName[i]);
                }
                initStatus = InitStatus.初始化完成;
            }
            catch (Exception ex)
            {
                initStatus = InitStatus.检测区域初始化异常;
               
                    Log.Error(regionName + "初始化异常");
                    Log.Exception(ex);
                
            }
        }
        #endregion
        /// <summary>
        /// 该区域命名,不可直接修改名称
        /// </summary>
        public string RegionName;

        /// <summary>
        /// 该区域路径
        /// </summary>
        public string RegionDir;

        /// <summary>
        /// 绘制的卡通图区域
        /// </summary>
        public HObject CartRegion;

        /// <summary>
        /// 根据绘制的卡通图区域，并且通过缩放后的大小
        /// </summary>
        public HObject ModifyCartRegion;

        public HObject InspectCartRegion=new HObject();

        /// <summary>
        /// 区域参数
        /// </summary>
        public RegionParam regionParam = new RegionParam();

        /// <summary>
        /// 初始化状态
        /// </summary>
        public InitStatus initStatus;
        
     

        /// <summary>
        /// 检测方法的集合
        /// </summary>
        public List<InspectMeths.ICOTInspectMeth> InspectMeths = new List<InspectMeths.ICOTInspectMeth>();

        #region old
        //public void StartColorInspect(List<HObject> imgs, MatchMeths.MatchResult matchResult, ref InspectResult inspectResult, ref CommonDatas commonDatas, RunMode runMode)
        //{
        //    //启用检测
        //    if (regionParam.IsUseToInspect)
        //    {
        //        DateTime dateTime = DateTime.Now;
        //        #region 过渡
        //        List<HObject> inspectImgs = new List<HObject>();
        //        HObject moveRegion;
        //        HObject transRegion1;
        //        HObject transRegion2;
        //        HObject emptyRegion;

        //        HOperatorSet.GenEmptyObj(out moveRegion);
        //        HOperatorSet.GenEmptyObj(out transRegion1);
        //        HOperatorSet.GenEmptyObj(out transRegion2);
        //        HOperatorSet.GenEmptyRegion(out emptyRegion);

        //        HTuple isEqual = new HTuple();
        //        #endregion


        //        //进行中值滤波
        //        if ((regionParam.FuctionMode & 0x01) != 0)
        //        {
        //            for (int i = 0; i < imgs.Count; i++)
        //            {
        //                HObject InspectImg;
        //                HOperatorSet.MedianRect(imgs[i], out InspectImg, regionParam.MedianSize * 2 + 1, regionParam.MedianSize * 2 + 1);
        //                inspectImgs.Add(InspectImg);
        //            }
        //        }
        //        else
        //        {
        //            inspectImgs = imgs;
        //        }

        //        //该区域是不是次要的区域
        //        if (!regionParam.IsMinorRegion)
        //        {
        //            //使用分割区域
        //            if (regionParam.IsUseClipRegion)
        //            {
        //                #region 使用分割区域
        //                regionParam.clipRegionShapeParams.Clear();
        //                HTuple clipRegionArea = new HTuple(), clipRegionLength = new HTuple(), clipRegionNum = new HTuple();


        //                try
        //                {
        //                    for (int i = 0; i < commonDatas.cryCommonDatas.Count; i++)
        //                    {
        //                        InspectMethCommonData inspectMethCommonData = ((commonDatas.cryCommonDatas[i].
        //                              inspectItemCommonDatas.Find(s => { return s.InspectItemName.Equals(regionParam.ClipInspectItemName); })).
        //                              regionCommonDatas.Find(s => { return s.InspectRegionName.Equals(regionParam.ClipInspectRegionName); })).
        //                              inspectMethCommonDatas.Find(s => { return s.InspectMethName.Equals(regionParam.ClipInspectMethName); });
        //                        if (inspectMethCommonData!=null)
        //                        {
        //                            HObject clipRegion = inspectMethCommonData.ClipRegion;
        //                            HOperatorSet.TestEqualRegion(clipRegion, emptyRegion, out isEqual);
        //                            if (isEqual.Length > 0 && isEqual != 1)
        //                            {
        //                                #region 提取区不为空
        //                                foreach (var item in matchResult.matchLocations)
        //                                {
        //                                    if (item.InspectItemName == commonDatas.CurrentInspectItemName)
        //                                    {
        //                                        moveRegion.Dispose();
        //                                        HOperatorSet.MoveRegion(clipRegion, out moveRegion, item.MatchRowMakeUpValue, item.MatchColMakeUpValue);
        //                                        break;
        //                                    }
        //                                }
        //                                ClipRegionShapeParam clipRegionShapeParam = new ClipRegionShapeParam();
        //                                clipRegionArea.Dispose();
        //                                HOperatorSet.RegionFeatures(moveRegion, "area", out clipRegionArea);

        //                                transRegion1.Dispose();
        //                                HOperatorSet.Skeleton(moveRegion, out transRegion1);
        //                                clipRegionLength.Dispose();
        //                                HOperatorSet.Contlength(transRegion1, out clipRegionLength);
        //                                HTuple clipRegionLengthTemp;
        //                                HOperatorSet.TupleSum(clipRegionLength, out clipRegionLengthTemp);
        //                                clipRegionLength.Dispose();
        //                                clipRegionLength = clipRegionLengthTemp;
        //                                transRegion2.Dispose();
        //                                HOperatorSet.Connection(transRegion1, out transRegion2);
        //                                clipRegionNum.Dispose();
        //                                HOperatorSet.CountObj(transRegion2, out clipRegionNum);
        //                                clipRegionShapeParam.RegionStandArea = clipRegionArea.D;
        //                                clipRegionShapeParam.RegionNum = clipRegionNum.D;
        //                                clipRegionShapeParam.RegionSkeletonLength = clipRegionLength.D;

        //                                HObject finalRegion = new HObject();
        //                                HOperatorSet.GenEmptyObj(out finalRegion);
        //                                //对卡通区域进行内缩
        //                                if ((regionParam.FuctionMode & 0x02) != 0)
        //                                {
        //                                    if (regionParam.ZoomSize > 0)
        //                                    {
        //                                        transRegion1.Dispose();
        //                                        HOperatorSet.DilationRectangle1(moveRegion, out finalRegion, regionParam.ZoomSize * 2 + 1, regionParam.ZoomSize * 2 + 1);
        //                                    }
        //                                    else if (regionParam.ZoomSize < 0)
        //                                    {
        //                                        int a = Math.Abs(regionParam.ZoomSize);
        //                                        transRegion1.Dispose();
        //                                        HOperatorSet.ErosionRectangle1(moveRegion, out finalRegion, a * 2 + 1, a * 2 + 1);
        //                                    }
        //                                }
        //                                else
        //                                {
        //                                    finalRegion.Dispose();
        //                                    finalRegion = moveRegion.Clone();
        //                                }
        //                                inspectResult.CryInspectMes[i].AffineRegion.Dispose();
        //                                inspectResult.CryInspectMes[i].AffineRegion = finalRegion;
        //                                inspectResult.CryInspectMes[i].InspectRegionImg.DispData();

        //                                regionParam.clipRegionShapeParams.Add(clipRegionShapeParam);

        //                                #endregion
        //                            }
        //                            else
        //                            {
        //                                inspectResult.CryInspectMes[i].AffineRegion.Dispose();
        //                                inspectResult.CryInspectMes[i].AffineRegion = ModifyCartRegion.Clone();
        //                                //inspectResult.CryInspectMes[i].InspectRegionImg.DispData();
        //                            }
        //                        }
        //                        else
        //                        {
        //                            inspectResult.CryInspectMes[i].AffineRegion.Dispose();
        //                            inspectResult.CryInspectMes[i].AffineRegion = ModifyCartRegion.Clone();
        //                            //inspectResult.CryInspectMes[i].InspectRegionImg.DispData();
        //                        }
        //                        clipRegionArea.Dispose();
        //                        clipRegionLength.Dispose();
        //                        clipRegionNum.Dispose();
        //                    }
        //                }
        //                catch (Exception ex)
        //                {
        //                    for (int i = 0; i < inspectResult.CryInspectMes.Count; i++)
        //                    {
        //                        inspectResult.CryInspectMes[i].Result = false;
        //                        inspectResult.CryInspectMes[i].Bin = "999";
        //                        inspectResult.CryInspectMes[i].NGRegionColor = regionParam._RegionColor;
        //                        inspectResult.CryInspectMes[i].CryNGReason = CryNG.区域阶段异常 + ":" + RegionName + ex.ToString();
        //                        inspectResult.CryInspectMes[i].CryNGLoca = commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName;
        //                    }
        //                }
        //                finally
        //                {
        //                    transRegion1.Dispose();
        //                }
        //                #endregion
        //            }
        //            else
        //            {
        //                try
        //                {
        //                    foreach (var item in matchResult.matchLocations)
        //                    {
        //                        if (item.InspectItemName == commonDatas.CurrentInspectItemName)
        //                        {
        //                            moveRegion.Dispose();
        //                            HOperatorSet.MoveRegion(ModifyCartRegion, out moveRegion, item.MatchRowMakeUpValue * 2, item.MatchColMakeUpValue * 2);
        //                            break;
        //                        }
        //                    }
        //                    //进行仿射变换，将img经过区域分割，并获取每个晶粒变换过去的区域
        //                    for (int i = 0; i < inspectResult.CryInspectMes.Count; i++)
        //                    {
        //                        inspectResult.CryInspectMes[i].AffineRegion.Dispose();
        //                        if (regionParam.UseSubMatch)
        //                        {
        //                            if (inspectResult.CryInspectMes[i].Homat2Ds.Count >= regionParam.SubModelIndex)
        //                            {
        //                                HOperatorSet.AffineTransRegion(moveRegion, out inspectResult.CryInspectMes[i].AffineRegion, inspectResult.CryInspectMes[i].Homat2Ds[regionParam.SubModelIndex - 1], "nearest_neighbor");
        //                            }
        //                            else
        //                            {
        //                                HOperatorSet.AffineTransRegion(moveRegion, out inspectResult.CryInspectMes[i].AffineRegion, inspectResult.CryInspectMes[i].Homat2D, "nearest_neighbor");
        //                            }
        //                        }
        //                        else
        //                        {
        //                            HOperatorSet.AffineTransRegion(moveRegion, out inspectResult.CryInspectMes[i].AffineRegion, inspectResult.CryInspectMes[i].Homat2D, "nearest_neighbor");
        //                        }

        //                    }
        //                }
        //                catch (Exception ex)
        //                {
        //                    for (int i = 0; i < inspectResult.CryInspectMes.Count; i++)
        //                    {
        //                        inspectResult.CryInspectMes[i].Result = false;
        //                        inspectResult.CryInspectMes[i].NGRegionColor = regionParam._RegionColor;
        //                        inspectResult.CryInspectMes[i].Bin = "999";
        //                        inspectResult.CryInspectMes[i].CryNGReason = CryNG.区域阶段异常 + ":" + RegionName + ex.ToString();
        //                    }
        //                }
        //            }
        //        }
        //        InspectRegionTime inspectRegionTime = inspectResult.InspectRegionTimes.Find(s => s.Name.Equals(RegionName));
        //        //进行检测
        //        foreach (InspectMeths.ICOTInspectMeth item in InspectMeths)
        //        {
        //            InspectMethTime inspectMethTime = new InspectMethTime(item.GetBaseParam().MethName);
        //            inspectRegionTime.inspectMethTimes.Add(inspectMethTime);
        //            DateTime dateTime1 = DateTime.Now;
        //            //设置当前检测方法
        //            commonDatas.CurrentInspectMethName = item.GetBaseParam().MethName;
        //            item.StartColorInspect(inspectImgs, matchResult, regionParam, ref inspectResult, ref inspectResult.CryInspectMes, ref commonDatas, runMode);
        //            inspectMethTime.methTime.Add(commonDatas.CurrentInspectMethName + ":" + (DateTime.Now - dateTime1).TotalMilliseconds.ToString("f3"));
        //            //inspectResult.StageTime.Add(item.GetBaseParam().MethName+":"+ (DateTime.Now - dateTime1).TotalMilliseconds.ToString("f3"));
        //        }
        //        inspectRegionTime.Time = (DateTime.Now - dateTime).TotalMilliseconds.ToString("f3");

        //        moveRegion.Dispose();
        //        transRegion1.Dispose();
        //        transRegion2.Dispose();
        //        emptyRegion.Dispose();
        //        isEqual.Dispose();
        //        //开启过平滑，需要释放掉图像资源
        //        if ((regionParam.FuctionMode & 0x01) != 0)
        //        {
        //            foreach (HObject item in inspectImgs)
        //            {
        //                item.Dispose();
        //            }
        //            inspectImgs.Clear();
        //            inspectImgs = null;
        //        }
        //    }
        //}
        #endregion

        public void StartDieInspect(List<HObject> globalImgs, ref InspectResult inspectResult, ref CommonDatas commonDatas, RunMode runMode)
        {
            //启用检测
            if (regionParam.IsUseToInspect)
            {
                DateTime dateTime = DateTime.Now;
                #region 过渡

                HObject transRegion1;
                HObject transRegion2;
                HObject emptyRegion;

                HOperatorSet.GenEmptyObj(out transRegion1);
                HOperatorSet.GenEmptyObj(out transRegion2);
                HOperatorSet.GenEmptyRegion(out emptyRegion);

                HTuple isEqual = new HTuple();
                #endregion

                //进行中值滤波
                if ((regionParam.FuctionMode & 0x01) != 0)
                {

                    foreach (CryInspectMes item in inspectResult.CryInspectMes)
                    {
                        item.DisposeTranImg();

                        for (int i = 0; i < item.CryImages[commonDatas.CurrentInspectItemIndex].CryImages.Count; i++)
                        {
                            HObject InspectImg;
                            HOperatorSet.MeanImage(item.CryImages[commonDatas.CurrentInspectItemIndex].CryImages[i], out InspectImg, regionParam.MedianSize * 2 + 1, regionParam.MedianSize * 2 + 1);
                            item.TranCryImages.Add(InspectImg);
                        }
                    }
                }

                #region
                ////使用分割区域
                //if (regionParam.IsUseClipRegion)
                //{
                //    #region 使用分割区域
                //    regionParam.clipRegionShapeParams.Clear();
                //    HTuple clipRegionArea = new HTuple(), clipRegionLength = new HTuple(), clipRegionNum = new HTuple();
                //    HObject inspectRegion = new HObject();
                //    HOperatorSet.GenEmptyObj(out inspectRegion);
                //    try
                //    {
                //        for (int i = 0; i < commonDatas.cryCommonDatas.Count; i++)
                //        {
                //            InspectMethCommonData inspectMethCommonData = ((commonDatas.cryCommonDatas[i].
                //                  inspectItemCommonDatas.Find(s => { return s.InspectItemName.Equals(regionParam.ClipInspectItemName); })).
                //                  dieTypeCommonDatas.Find(s => { return s.Name.Equals(regionParam.ClipInspectDieTypeName); }).
                //                  inspectDieCommonDatas.Find(s => { return s.Name.Equals(regionParam.ClipInspectDieName); }).
                //                  inspectRegionCommonDatas.Find(s => { return s.InspectRegionName.Equals(regionParam.ClipInspectRegionName); })).
                //                  inspectMethCommonDatas.Find(s => { return s.InspectMethName.Equals(regionParam.ClipInspectMethName); });
                //            if (inspectMethCommonData != null)
                //            {
                //                HOperatorSet.TestEqualRegion(inspectMethCommonData.ClipRegion, emptyRegion, out isEqual);
                //                if (isEqual.Length > 0 && isEqual != 1)
                //                {
                //                    #region 提取区不为空

                //                    ClipRegionShapeParam clipRegionShapeParam = new ClipRegionShapeParam();
                //                    clipRegionArea.Dispose();
                //                    HOperatorSet.RegionFeatures(inspectMethCommonData.ClipRegion, "area", out clipRegionArea);

                //                    transRegion1.Dispose();
                //                    HOperatorSet.Skeleton(inspectMethCommonData.ClipRegion, out transRegion1);
                //                    clipRegionLength.Dispose();
                //                    HOperatorSet.Contlength(transRegion1, out clipRegionLength);
                //                    HTuple clipRegionLengthTemp;
                //                    HOperatorSet.TupleSum(clipRegionLength, out clipRegionLengthTemp);
                //                    clipRegionLength.Dispose();
                //                    clipRegionLength = clipRegionLengthTemp;
                //                    transRegion2.Dispose();
                //                    HOperatorSet.Connection(transRegion1, out transRegion2);
                //                    clipRegionNum.Dispose();
                //                    HOperatorSet.CountObj(transRegion2, out clipRegionNum);
                //                    clipRegionShapeParam.RegionStandArea = clipRegionArea.D;
                //                    clipRegionShapeParam.RegionNum = clipRegionNum.D;
                //                    clipRegionShapeParam.RegionSkeletonLength = clipRegionLength.D;

                //                    HObject finalRegion = new HObject();
                //                    HOperatorSet.GenEmptyObj(out finalRegion);
                //                    //对卡通区域进行内缩
                //                    if ((regionParam.FuctionMode & 0x02) != 0)
                //                    {
                //                        if (regionParam.ZoomSize > 0)
                //                        {
                //                            transRegion1.Dispose();
                //                            HOperatorSet.DilationRectangle1(inspectMethCommonData.ClipRegion, out finalRegion, regionParam.ZoomSize * 2 + 1, regionParam.ZoomSize * 2 + 1);
                //                        }
                //                        else if (regionParam.ZoomSize < 0)
                //                        {
                //                            int a = Math.Abs(regionParam.ZoomSize);
                //                            transRegion1.Dispose();
                //                            HOperatorSet.ErosionRectangle1(inspectMethCommonData.ClipRegion, out finalRegion, a * 2 + 1, a * 2 + 1);
                //                        }
                //                    }
                //                    else
                //                    {
                //                        finalRegion.Dispose();
                //                        finalRegion = inspectMethCommonData.ClipRegion.Clone();
                //                    }


                //                    regionParam.clipRegionShapeParams.Add(clipRegionShapeParam);

                //                    #endregion
                //                }
                //                else
                //                {

                //                    finalRegion = ModifyCartRegion.Clone();

                //                }
                //            }
                //            else
                //            {
                //                inspectResult.CryInspectMes[i].AffineRegion.Dispose();
                //                inspectResult.CryInspectMes[i].AffineRegion = ModifyCartRegion.Clone();
                //                //inspectResult.CryInspectMes[i].InspectRegionImg.DispData();
                //            }
                //            clipRegionArea.Dispose();
                //            clipRegionLength.Dispose();
                //            clipRegionNum.Dispose();
                //        }
                //    }
                //    catch (Exception ex)
                //    {
                //        for (int i = 0; i < inspectResult.CryInspectMes.Count; i++)
                //        {
                //            inspectResult.CryInspectMes[i].Result = false;

                //            inspectResult.CryInspectMes[i].AddNGMes(commonDatas,
                //            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName,
                //            CryNG.区域阶段异常 + ":" + RegionName + ex.Message,
                //            999,
                //            regionParam.RegionColor.ToArgb(),
                //            commonDatas.CurrentResultDataType);
                //        }
                //    }
                //    finally
                //    {
                //        transRegion1.Dispose();
                //    }
                //    #endregion
                //}
                #endregion
                //进行检测
                foreach (InspectMeths.ICOTInspectMeth item in InspectMeths)
                {
                    InspectMethTime inspectMethTime = new InspectMethTime(item.GetBaseParam().MethName);
                    if (runMode == RunMode.测试模式)
                    {
                        string itemName = commonDatas.CurrentInspectItemName;
                        string dietypeName = commonDatas.CurrentInspectDieTypeName;
                        string dieName = commonDatas.CurrentInspectDieName;

                        InspectItemTime itemTime = inspectResult.InspectItemTimes.Find(s => s.Name.Equals(itemName));
                        if (itemTime != null)
                        {
                            InspectDieTypeTime dieTypeTime = itemTime.ColTimes.Find(s => s.Name.Equals(dietypeName));
                            if (dieTypeTime != null)
                            {
                                InspectDieTime dieTime = dieTypeTime.DieTime.Find(s => s.Name.Equals(dieName));
                                if (dieTime != null)
                                {
                                    InspectRegionTime regionTime = dieTime.regionTime.Find(s => s.Name.Equals(RegionName));
                                    if (regionTime != null)
                                    {
                                        regionTime.inspectMethTimes.Add(inspectMethTime);
                                    }
                                }
                            }
                        }
                    }
                    //设置当前检测方法
                    commonDatas.CurrentInspectMethName = item.GetBaseParam().MethName;

                    if ((regionParam.FuctionMode & 0x01) != 0)
                    {
                        item.StartDieInspect(globalImgs, ModifyCartRegion, regionParam, ref inspectResult, ref inspectResult.CryInspectMes, ref commonDatas, runMode, true);
                    }
                    else
                    {
                        item.StartDieInspect(globalImgs, ModifyCartRegion, regionParam, ref inspectResult, ref inspectResult.CryInspectMes, ref commonDatas, runMode);
                    }

                    if (runMode == RunMode.测试模式)
                    {
                        inspectMethTime.SetTime();
                    }
                }

                foreach (CryInspectMes item in inspectResult.CryInspectMes)
                {
                    item.DisposeTranImg();
                }

                transRegion1.Dispose();
                transRegion2.Dispose();
                emptyRegion.Dispose();
                isEqual.Dispose();


            }
        }

        public bool ExistDeepMeth()
        {
            foreach (InspectMeths.ICOTInspectMeth item in InspectMeths)
            {
                if (item is InspectMeths.IDeepDefectMeth)
                {
                    return true;
                }
            }

            return false;
        }
        protected bool InitParam()
        {
        
            HOperatorSet.GenEmptyObj(out ModifyCartRegion);
            HOperatorSet.GenEmptyObj(out CartRegion);

            XmlSerializer xs = new XmlSerializer(typeof(RegionParam));

            if (!Directory.Exists(RegionDir))
            {
                Directory.CreateDirectory(RegionDir);
            }
            if (File.Exists(RegionDir + "\\" + "Param.xml"))
            {
                using (Stream stream = new FileStream(RegionDir + "\\" + "Param.xml", FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    regionParam = xs.Deserialize(stream) as RegionParam;
                    stream.Close();
                }
                for (int i = 0; i < regionParam.inspectMethsType.Count; i++)
                {
                    AddNewInspectMeth(regionParam.inspectMethsType[i], regionParam.inspectMethsName[i]);
                }
            }
            else
            {
                initStatus = InitStatus.检测区域参数文件不存在;
                return false;
            }
            //加载区域
            if (File.Exists(RegionDir + "\\" + "InspectRegion.hobj"))
            {
                CartRegion.Dispose();
                HOperatorSet.ReadRegion(out CartRegion, RegionDir + "\\" + "InspectRegion.hobj");
                ModifyCartRegion.Dispose();
                HOperatorSet.ReadRegion(out ModifyCartRegion, RegionDir + "\\" + "InspectRegion.hobj");

                HObject tranRegion;
                HOperatorSet.Union1(CartRegion, out tranRegion);
                CartRegion.Dispose();
                CartRegion = tranRegion;

                HObject tranRegion2;
                HOperatorSet.Union1(ModifyCartRegion, out tranRegion2);
                ModifyCartRegion.Dispose();
                ModifyCartRegion = tranRegion2;

                //卡通图进行缩放
                if ((regionParam.FuctionMode & 0x02) != 0)
                {
                    if (regionParam.ZoomSize > 0)
                    {
                        ModifyCartRegion.Dispose();
                        HOperatorSet.DilationRectangle1(CartRegion, out ModifyCartRegion, regionParam.ZoomSize * 2 + 1, regionParam.ZoomSize * 2 + 1);
                    }
                    else if (regionParam.ZoomSize < 0)
                    {
                        int a = Math.Abs(regionParam.ZoomSize);
                        ModifyCartRegion.Dispose();
                        HOperatorSet.ErosionRectangle1(CartRegion, out ModifyCartRegion, a * 2 + 1, a * 2 + 1);
                    }
                }
            }
            else
            {
                initStatus = InitStatus.检测区域未进行定义;
                return false;
            }
            return true;
        }
        public  void SaveParam()
        {
            try
            {
                try
                {
                    XmlSerializer xs = new XmlSerializer(typeof(RegionParam));
                 
                    if (!Directory.Exists(RegionDir))
                    {
                        Directory.CreateDirectory(RegionDir);
                    }
                    using (Stream stream = new FileStream(RegionDir + "\\" + "Param.xml", FileMode.Create, FileAccess.Write, FileShare.Read))
                    {
                        xs.Serialize(stream, regionParam);
                        stream.Close();
                    }


                }
                catch (FileNotFoundException) { }

                foreach (var item in InspectMeths)
                {
                    item.SaveParam();
                }

            }
            catch (Exception ex)
            {

            }
        }

        /// <summary>
        /// 添加新的检测方法
        /// </summary>
        /// <param name="inspectMethType"></param>
        public InspectMeths.ICOTInspectMeth AddNewInspectMeth(InspectMethType inspectMethType,string methName)
        {
            InspectMeths.ICOTInspectMeth item;
            
            try
            {
                switch (inspectMethType)
                {
                    case InspectMethType.瑕疵断开检测:
                        InspectMeths.Meth_DefectBreak meth_DefectBreak = new InspectMeths.Meth_DefectBreak(RegionDir, methName);
                        item = meth_DefectBreak;
                        break;
                    case InspectMethType.断线检测:
                        InspectMeths.Meth_BreakLine meth_BreakLine = new InspectMeths.Meth_BreakLine(RegionDir, methName);
                        item = meth_BreakLine;
                        break;
                    case InspectMethType.阈值瑕疵检测:
                        InspectMeths.Meth_Threshold meth_DarkThreshold = new InspectMeths.Meth_Threshold(RegionDir, methName);
                        item = meth_DarkThreshold;
                        break;
                    case InspectMethType.多晶检测:
                        InspectMeths.Meth_CrystalMore meth_CtystalMore = new InspectMeths.Meth_CrystalMore(RegionDir, methName);
                        item = meth_CtystalMore;
                        break;
                    case InspectMethType.检测区域分割:
                        InspectMeths.Meth_RegionCilp meth_RegionCilp = new InspectMeths.Meth_RegionCilp(RegionDir, methName);
                        item = meth_RegionCilp;
                        break;
                    case InspectMethType.完整性检测:
                        InspectMeths.Meth_RegionComplete meth_RegionComplete = new InspectMeths.Meth_RegionComplete(RegionDir, methName);
                        item = meth_RegionComplete;
                        break;
                    case InspectMethType.阈值磊缺检测:
                        InspectMeths.Meth_CrystalLackOfThres meth_CrystalLackOfThres = new InspectMeths.Meth_CrystalLackOfThres(RegionDir, methName);
                        item = meth_CrystalLackOfThres;
                        break;
                    case InspectMethType.色差检测:
                        InspectMeths.Meth_ColorDiff meth_ColorDiff = new InspectMeths.Meth_ColorDiff(RegionDir, methName);
                        item = meth_ColorDiff;
                        break;
                    //case InspectMethType.线状区域检测:
                    //    InspectMeths.Meth_LineThreshold meth_LineThreshold = new InspectMeths.Meth_LineThreshold(RegionDir, methName);
                    //    item = meth_LineThreshold;
                    //    break;
                    case InspectMethType.大小边检测:
                        InspectMeths.Meth_EdgeSize meth_EdgeSize = new InspectMeths.Meth_EdgeSize(RegionDir, methName);
                        item = meth_EdgeSize;
                        break;
                    //case InspectMethType.环检测:
                    //    InspectMeths.Meth_CircleRing meth_CircleRing = new InspectMeths.Meth_CircleRing(RegionDir, methName);
                    //    item = meth_CircleRing;
                    //    break;
                    case InspectMethType.崩边检测:
                        InspectMeths.Meth_CryCrack meth_CryCrack = new InspectMeths.Meth_CryCrack(RegionDir, methName);
                        item = meth_CryCrack;
                        break;
                    case InspectMethType.测量检测:
                        InspectMeths.Meth_Measure meth_Measure = new InspectMeths.Meth_Measure(RegionDir, methName);
                        item = meth_Measure;
                        break;
                    case InspectMethType.拟合线圆环检测:
                        InspectMeths.Meth_FitLC meth_FitLC = new InspectMeths.Meth_FitLC(RegionDir, methName);
                        item = meth_FitLC;
                        break;
                    case InspectMethType.晶粒偏移检测:
                        InspectMeths.Meth_ChipOffset meth_ChipOffset = new InspectMeths.Meth_ChipOffset(RegionDir, methName);
                        item = meth_ChipOffset;
                        break;
                    case InspectMethType.深度AI瑕疵检测:
                        InspectMeths.Meth_DeepDefectCheck meth_DeepDefectCheck = new InspectMeths.Meth_DeepDefectCheck(RegionDir, methName);
                        item = meth_DeepDefectCheck;
                        break;
                    case InspectMethType.边缘检测:
                        InspectMeths.Meth_MarginCheck meth_MarginCheck = new InspectMeths.Meth_MarginCheck(RegionDir, methName);
                        item = meth_MarginCheck;
                        break;
                    case InspectMethType.区域闭合检测:
                        InspectMeths.Meth_AreaClosure meth_AreaClosure = new InspectMeths.Meth_AreaClosure(RegionDir, methName);
                        item = meth_AreaClosure;
                        break;
                    //case InspectMethType.晶粒完整性检测:
                    //    InspectMeths.Meth_Grainoutbursh meth_Grainoutburst = new InspectMeths.Meth_Grainoutbursh(RegionDir, methName);
                    //    item = meth_Grainoutburst;
                    //    break;
                    //case InspectMethType.表面粗糙检测:
                    //    InspectMeths.Meth_Roughness meth_Roughness = new InspectMeths.Meth_Roughness(RegionDir, methName);
                    //    item = meth_Roughness;
                    //    break;
		        	//case InspectMethType.划裂后切割道检测:
           //             InspectMeths.Meth_AfterTheSplitCutPath meth_AfterTheSplitCutPath = new InspectMeths.Meth_AfterTheSplitCutPath(RegionDir, methName);
           //             item = meth_AfterTheSplitCutPath;
           //             break;
                    default:
                        System.Windows.Forms.MessageBox.Show("生成方法对象,不存在方法:" + inspectMethType.ToString());
                        item = null;
                        break;
                }
                InspectMeths.Add(item);
                return item;

            }
            catch (Exception ex)
            {

                Log.Error("添加方法:" + inspectMethType.ToString() + "_" + methName + "失败");
                Log.Exception(ex);

                return null;
            }

        }
        /// <summary>
        /// 根据名称返回检测方法
        /// </summary>
        /// <param name="name"></param>
        public InspectMeths.ICOTInspectMeth GetInspectMethByName(string name)
        {
            foreach (var item in InspectMeths)
            {
                if (item.GetBaseParam().MethName == name)
                {
                    return item;
                }
            }
            return null;
        }
        public InitStatus GetInitStatus()
        {
            return initStatus;
        }

        /// <summary>
        /// 保存检测区域
        /// </summary>
        /// <returns></returns>
        public bool UpdateInspectRegion(HObject updateRegion)
        {
            try
            {
                HObject EmptyObj;
                HObject unionRegion;
                HObject ho_Skeleton;
                HObject regionTemp;

                HOperatorSet.GenEmptyRegion(out EmptyObj);
                HOperatorSet.GenEmptyObj(out ho_Skeleton);
                HOperatorSet.GenEmptyObj(out unionRegion);
                HOperatorSet.GenEmptyObj(out regionTemp);

                HTuple hv_IsEqual = new HTuple();
                HTuple hv_RegionArea = new HTuple();
                HTuple hv_RegionSkeletonContLength = new HTuple();
                HTuple hv_RegionNumber = new HTuple();
                
                hv_IsEqual.Dispose();
                HOperatorSet.TestEqualObj(updateRegion, EmptyObj, out hv_IsEqual);

                if (hv_IsEqual.Length > 0 && hv_IsEqual != 1)
                {
                    CartRegion.Dispose();
                    CartRegion = updateRegion.Clone();
                }
                else
                {
                  
                    CartRegion = updateRegion.Clone();
                    regionParam.RegionStandArea = 0;
                    regionParam.RegionNum = 0;
                    regionParam.RegionSkeletonLength = 0;
                    return true;
                }
                //卡通图进行缩放
                if ((regionParam.FuctionMode & 0x02) != 0)
                {
                    if (regionParam.ZoomSize > 0)
                    {
                        ModifyCartRegion.Dispose();
                        HOperatorSet.DilationRectangle1(CartRegion, out ModifyCartRegion, regionParam.ZoomSize * 2 + 1, regionParam.ZoomSize * 2 + 1);
                    }
                    else if (regionParam.ZoomSize < 0)
                    {
                        int a = Math.Abs(regionParam.ZoomSize);
                        ModifyCartRegion.Dispose();
                        HOperatorSet.ErosionRectangle1(CartRegion, out ModifyCartRegion, a * 2 + 1, a * 2 + 1);
                    }
                }
                else
                {
                    ModifyCartRegion.Dispose();
                    ModifyCartRegion = updateRegion.Clone();
                }

                HObject tran;
                HOperatorSet.Union1(ModifyCartRegion, out tran);
                ModifyCartRegion.Dispose();
                ModifyCartRegion = tran;
                HObject tran1;
                HOperatorSet.Union1(CartRegion, out tran1);
                CartRegion.Dispose();
                CartRegion = tran1;

                unionRegion.Dispose();
                HOperatorSet.Union1(CartRegion, out unionRegion);
                hv_RegionArea.Dispose();
                HOperatorSet.RegionFeatures(unionRegion, "area", out hv_RegionArea);
                ho_Skeleton.Dispose();
                HOperatorSet.Skeleton(unionRegion, out ho_Skeleton);
                unionRegion.Dispose();
                HOperatorSet.GenContoursSkeletonXld(ho_Skeleton, out unionRegion, 1, "filter");
                hv_RegionSkeletonContLength.Dispose();
                HOperatorSet.LengthXld(unionRegion, out hv_RegionSkeletonContLength);
                hv_RegionSkeletonContLength.Dispose();
                HOperatorSet.TupleSum(hv_RegionSkeletonContLength, out hv_RegionSkeletonContLength);
                regionTemp.Dispose();
                HOperatorSet.Connection(CartRegion, out regionTemp);

                HOperatorSet.CountObj(regionTemp, out hv_RegionNumber);
                regionParam.RegionStandArea = hv_RegionArea.D;
                regionParam.RegionNum = hv_RegionNumber.D;
                regionParam.RegionSkeletonLength = hv_RegionSkeletonContLength.D;

                EmptyObj.Dispose();
                unionRegion.Dispose();
                ho_Skeleton.Dispose();
                regionTemp.Dispose();

                hv_IsEqual.Dispose();
                hv_RegionArea.Dispose();
                hv_RegionSkeletonContLength.Dispose();
                hv_RegionNumber.Dispose();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        /// <summary>
        /// 保存检测区域
        /// </summary>
        /// <returns></returns>
        public bool SaveInspectRegion()
        {
            try
            {
                if (!Directory.Exists(RegionDir))
                {
                    Directory.CreateDirectory(RegionDir);
                }

                if (File.Exists(RegionDir + "\\InspectRegion.hobj"))
                {
                    File.Delete(RegionDir + "\\InspectRegion.hobj");
                }
                HOperatorSet.WriteRegion(CartRegion, RegionDir + "\\InspectRegion.hobj");

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        /// <summary>
        /// 更新检测
        /// </summary>
        /// <param name="newRegionPath"></param>
        public void UpdateInspectMethPath(string newRegionPath)
        {
            foreach (var item in InspectMeths)
            {
                item.UpdateInspectMethPath(newRegionPath);
            }
        }

        public void DisposeData()
        {
            CartRegion.Dispose();
            ModifyCartRegion.Dispose();
            foreach (InspectMeths.ICOTInspectMeth item in InspectMeths)
            {
                item.DisposeData();
            }
           
        }
    }

    public class RegionParam
    {

        /// <summary>
        /// 该区域是否启用区检测
        /// </summary>
        public bool IsUseToInspect;

  

        /// <summary>
        /// 该区域是否使用分割区域
        /// </summary>
        public bool IsUseClipRegion;

        public string ClipInspectItemName;
        public string ClipInspectDieTypeName;
        public string ClipInspectDieName;
        public string ClipInspectRegionName;
        public string ClipInspectMethName;

        /// <summary>
        /// 使用切割完的区域时，区域的特征都会改变，需要重新计算
        /// </summary>
        [XmlIgnore]
        public ClipRegionShapeParam clipRegionShapeParams = new ClipRegionShapeParam();


        /// <summary>
        /// 区域名称，为了给检测使用，应与外部的区域名称保持一致,不主动改动
        /// </summary>
        public string RegionName;

        /// <summary>
        /// 开启的功能
        /// </summary>
        public int FuctionMode;

        /// <summary>
        /// 均值
        /// </summary>
        public int MedianSize;

        /// <summary>
        /// 缩放大小
        /// </summary>
        public int ZoomSize = 0;

        /// <summary>
        /// 内缩大小
        /// </summary>
        public int EroSize = 0;

        /// <summary>
        /// 放大大小
        /// </summary>
        public int DilaSize = 0;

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
        public int _RegionColor;

        /// <summary>
        /// 该区域NG时Bin值
        /// </summary>
        public int NGBin = 66;

        /// <summary>
        /// 第几区,不代表实际检测的顺序
        /// </summary>
        public int RegionIndex;

        /// <summary>
        /// 检测方法类型
        /// </summary>
        public List<InspectMethType> inspectMethsType = new List<InspectMethType>();

        /// <summary>
        /// 检测方法名称  应与上述检测方法名保存一致
        /// </summary>
        public List<string> inspectMethsName = new List<string>();

        /// <summary>
        /// 检测区域所对应的图像宽
        /// </summary>
        public double ImgWidth;

        /// <summary>
        /// 检测区域所对应的图像高
        /// </summary>
        public double ImgHeight;


        /// <summary>
        /// 切割出来的卡通图大小
        /// </summary>
        public double RegionStandArea;

        /// <summary>
        /// 区域骨骼长度
        /// </summary>
        public double RegionSkeletonLength;

        /// <summary>
        /// 区域的数目
        /// </summary>
        public double RegionNum;
    }
    public class ClipRegionShapeParam
    {
        /// <summary>
        /// 切割出来的卡通图大小
        /// </summary>
        public double RegionStandArea = 0;

        /// <summary>
        /// 区域骨骼长度
        /// </summary>
        public double RegionSkeletonLength = 0;

        /// <summary>
        /// 区域的数目
        /// </summary>
        public double RegionNum = 0;
    }
}
