using HalconDotNet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace InspectionSystem.InspectMeths
{
    public enum RelocaMethType
    {
        纠偏,
        重提取,
        外轮廓提取,
    }
    /// <summary>
    /// 区域二次定位
    /// </summary>
    public abstract class Re_RegionLoca : Re_Threshold
    {
    

        public Re_RegionLoca(string regionDir, string methName, InspectMethType inspectMethType) : base(regionDir, methName, inspectMethType)
        {
            RegionLocaParamFilePath= regionDir + "\\" + inspectMethType + "_" + methName + "\\" + "RegionLocaParam.xml";
        }
        /// <summary>
        /// 区域二次定位参数
        /// </summary>
        public RegionLocaParam regionLocaParam = new RegionLocaParam();
        /// <summary>
        /// 检测参数文件路径
        /// </summary>
        public string RegionLocaParamFilePath;
        /// <summary>
        /// 进行区域的二次定位
        /// </summary>
        /// <param name="defectInfo"></param>
        /// <param name="commonDatas"></param>
        /// <param name="runMode"></param>
        /// <param name="ho_ThresholdRegion"></param>
        public void FindRegionLoca(List<HObject> Imgs, RegionImg cryImgs, HObject affineRegion, DefectInfo defectInfo, RunMode runMode, string regionName, out HObject ho_ThresholdRegion)
        {
            HOperatorSet.GenEmptyObj(out ho_ThresholdRegion);

            HTuple regionNum = new HTuple();
            HTuple itemArea = new HTuple(), itemRow = new HTuple(), itemColumn = new HTuple(), itemWidth = new HTuple(), itemHeight = new HTuple(), itemRatio = new HTuple();
            HTuple area = new HTuple(), row = new HTuple(), column = new HTuple();
            HTuple isEqual = new HTuple();

            HObject InspectArea;
            HObject MissRegion;
            HObject itemRegion;
            HObject itemGetRegion;
            HObject AimRegion;
            HObject tranRegion;
            HObject tranRegion2;
            HObject pauseMatchRegion;
            HObject emptyRegion;

            HOperatorSet.GenEmptyObj(out InspectArea);
            HOperatorSet.GenEmptyObj(out MissRegion);
            HOperatorSet.GenEmptyObj(out itemRegion);
            HOperatorSet.GenEmptyObj(out itemGetRegion);
            HOperatorSet.GenEmptyObj(out AimRegion);
            HOperatorSet.GenEmptyObj(out tranRegion);
            HOperatorSet.GenEmptyObj(out tranRegion2);
            HOperatorSet.GenEmptyObj(out pauseMatchRegion);
            HOperatorSet.GenEmptyRegion(out emptyRegion);

            InspectArea.Dispose();
            HOperatorSet.DilationCircle(affineRegion, out InspectArea, regionLocaParam.ZoomSize);

            if (runMode == RunMode.单颗模式)
            {
                isEqual.Dispose();
                HOperatorSet.TestEqualRegion(InspectArea, emptyRegion, out isEqual);
                if (isEqual.Length > 0 && isEqual != 1)
                {
                    defectInfo.AddNodeDefect("提取区域范围", InspectArea.Clone());
                }
            }

            DefectInfo defectInfoThres = new DefectInfo("阈值提取结果");
            ho_ThresholdRegion.Dispose();
            Thresholding(Imgs, cryImgs, InspectArea, defectInfoThres, runMode, regionName, regionLocaParam.ThresholdParams, out ho_ThresholdRegion);
            isEqual.Dispose();
            HOperatorSet.TestEqualRegion(ho_ThresholdRegion, emptyRegion, out isEqual);
            if (isEqual.Length > 0 && isEqual != 1)
            {
                if (runMode == RunMode.单颗模式)
                {
                    defectInfoThres.AddDefectRegion(ho_ThresholdRegion);
                    defectInfo.AddNodeDefect(defectInfoThres);
                }
                switch (regionLocaParam.relocaMethType)
                {
                    case RelocaMethType.纠偏:
                        {
                            #region 纠偏
                            tranRegion.Dispose();
                            HOperatorSet.Connection(ho_ThresholdRegion, out tranRegion);
                            tranRegion2.Dispose();
                            HOperatorSet.SelectShape(tranRegion, out tranRegion2, "area", "and", regionLocaParam.FirstFilterSize, 9999999999999999);

                            if (runMode == RunMode.单颗模式)
                            {
                                isEqual.Dispose();
                                HOperatorSet.TestEqualRegion(tranRegion2, emptyRegion, out isEqual);
                                if (isEqual.Length > 0 && isEqual != 1)
                                {
                                    defectInfo.AddNodeDefect("区域初筛", tranRegion2.Clone());
                                }
                            }
                            ho_ThresholdRegion.Dispose();
                            HOperatorSet.Union1(tranRegion2, out ho_ThresholdRegion);

                            #region 移动定位
                            //分割小区域
                            tranRegion.Dispose();
                            HOperatorSet.PartitionRectangle(affineRegion, out tranRegion, regionLocaParam.ScanSize, regionLocaParam.ScanSize);
                            itemRegion.Dispose();
                            HOperatorSet.SelectShape(tranRegion, out itemRegion, "area", "and", 2, 9999999999);
                            regionNum.Dispose();
                            HOperatorSet.CountObj(itemRegion, out regionNum);
                            int moveDist = 1;
                            double bestMatch = 0;
                            double matchScore = 0;
                            for (int i = 0; i < regionNum; i++)
                            {

                                moveDist = 1;
                                bestMatch = 0;
                                matchScore = 0;

                                itemGetRegion.Dispose();
                                HOperatorSet.SelectObj(itemRegion, out itemGetRegion, i + 1);
                                itemArea.Dispose(); itemRow.Dispose(); itemColumn.Dispose();
                                HOperatorSet.AreaCenter(itemGetRegion, out itemArea, out itemRow, out itemColumn);
                                tranRegion2.Dispose();
                                HOperatorSet.Intersection(itemGetRegion, ho_ThresholdRegion, out tranRegion2);
                                tranRegion.Dispose();
                                HOperatorSet.Union1(tranRegion2, out tranRegion);
                                area.Dispose(); row.Dispose(); column.Dispose();
                                HOperatorSet.AreaCenter(tranRegion, out area, out row, out column);
                                if (area.Length > 0)
                                {
                                    matchScore = (area.D / itemArea.D);
                                }
                                else
                                {
                                    matchScore = 0;
                                }
                                if (matchScore > regionLocaParam.matchScore)
                                {
                                    HObject tran;
                                    HOperatorSet.Union2(AimRegion, itemGetRegion, out tran);
                                    AimRegion.Dispose();
                                    AimRegion = tran;
                                }
                                else
                                {
                                    bestMatch = matchScore;
                                    pauseMatchRegion.Dispose();
                                    pauseMatchRegion = itemGetRegion.Clone();

                                    //位置不对多次移动取最佳
                                    itemHeight.Dispose(); itemWidth.Dispose(); itemRatio.Dispose();
                                    HOperatorSet.HeightWidthRatio(itemGetRegion, out itemHeight, out itemWidth, out itemRatio);

                                //移动列
                                ReMove:
                                    if (itemHeight > itemWidth)//移动列
                                    {
                                        #region 移动列

                                        HObject moveRegion;
                                        HOperatorSet.MoveRegion(itemGetRegion, out moveRegion, 0, moveDist);
                                        tranRegion2.Dispose();
                                        HOperatorSet.Intersection(moveRegion, ho_ThresholdRegion, out tranRegion2);
                                        tranRegion.Dispose();
                                        HOperatorSet.Union1(tranRegion2, out tranRegion);
                                        area.Dispose(); row.Dispose(); column.Dispose();
                                        HOperatorSet.AreaCenter(tranRegion, out area, out row, out column);
                                        if (area.Length > 0)
                                        {
                                            matchScore = area.D / itemArea.D;
                                        }
                                        else
                                        {
                                            matchScore = 0;
                                        }
                                        if (matchScore > regionLocaParam.matchScore && matchScore > bestMatch)
                                        {
                                            HObject tran;
                                            HOperatorSet.Union2(AimRegion, moveRegion, out tran);
                                            moveRegion.Dispose();
                                            AimRegion.Dispose();
                                            AimRegion = tran;
                                        }
                                        else
                                        {
                                            if (matchScore > bestMatch)
                                            {
                                                bestMatch = matchScore;
                                                pauseMatchRegion.Dispose();
                                                pauseMatchRegion = moveRegion;
                                            }
                                            else
                                            {
                                                moveRegion.Dispose();
                                            }
                                            if (moveDist > 0)
                                            {
                                                moveDist = moveDist * -1;
                                                goto ReMove;
                                            }
                                            else if (Math.Abs(moveDist) > regionLocaParam.ScanCount)
                                            {
                                                HObject tran;
                                                HOperatorSet.Union2(AimRegion, pauseMatchRegion, out tran);
                                                AimRegion.Dispose();
                                                AimRegion = tran;
                                            }
                                            else
                                            {
                                                moveDist = moveDist * -1;
                                                moveDist++;
                                                goto ReMove;
                                            }
                                        }

                                        #endregion
                                    }
                                    else if (true)
                                    {
                                        #region 移动行

                                        HObject moveRegion;
                                        HOperatorSet.MoveRegion(itemGetRegion, out moveRegion, moveDist, 0);
                                        tranRegion2.Dispose();
                                        HOperatorSet.Intersection(moveRegion, ho_ThresholdRegion, out tranRegion2);
                                        tranRegion.Dispose();
                                        HOperatorSet.Union1(tranRegion2, out tranRegion);
                                        area.Dispose(); row.Dispose(); column.Dispose();
                                        HOperatorSet.AreaCenter(tranRegion, out area, out row, out column);
                                        if (area.Length > 0)
                                        {
                                            matchScore = area.D / itemArea.D;
                                        }
                                        else
                                        {
                                            matchScore = 0;
                                        }

                                        if (matchScore > regionLocaParam.matchScore && matchScore > bestMatch)
                                        {
                                            HObject tran;
                                            HOperatorSet.Union2(AimRegion, moveRegion, out tran);
                                            moveRegion.Dispose();
                                            AimRegion.Dispose();
                                            AimRegion = tran;
                                        }
                                        else
                                        {
                                            if (matchScore > bestMatch)
                                            {
                                                bestMatch = matchScore;
                                                pauseMatchRegion.Dispose();
                                                pauseMatchRegion = moveRegion;
                                            }
                                            else
                                            {
                                                moveRegion.Dispose();
                                            }

                                            if (moveDist > 0)
                                            {
                                                moveDist = moveDist * -1;
                                                goto ReMove;
                                            }
                                            else if (Math.Abs(moveDist) > regionLocaParam.ScanCount)
                                            {
                                                HObject tran;
                                                HOperatorSet.Union2(AimRegion, pauseMatchRegion, out tran);
                                                AimRegion.Dispose();
                                                AimRegion = tran;
                                            }
                                            else
                                            {
                                                moveDist = moveDist * -1;
                                                moveDist++;
                                                goto ReMove;
                                            }
                                        }

                                        #endregion
                                    }

                                }
                            }
                            tranRegion.Dispose();
                            HOperatorSet.Union1(AimRegion, out tranRegion);
                            ho_ThresholdRegion.Dispose();
                            HOperatorSet.ClosingRectangle1(tranRegion, out ho_ThresholdRegion, 5, 5);
                            #endregion
                            #endregion
                        }
                        break;
                    case RelocaMethType.重提取:
                        {
                            #region 区域重提取
                            HObject partitionRegion;
                            HObject selectRegion;
                            HObject closingRegion;
                            HObject defectRegion;

                            HOperatorSet.GenEmptyObj(out selectRegion);
                            HOperatorSet.GenEmptyObj(out partitionRegion);
                            HOperatorSet.GenEmptyObj(out closingRegion);
                            HOperatorSet.GenEmptyObj(out defectRegion);

                            HTuple clipNum = new HTuple();

                            partitionRegion.Dispose();
                            HOperatorSet.PartitionRectangle(ho_ThresholdRegion, out partitionRegion, regionLocaParam.ClipRecSize, regionLocaParam.ClipRecSize);
                            clipNum.Dispose();
                            HOperatorSet.CountObj(partitionRegion, out clipNum);
                            #region 显示切割范围
                            //if (runMode == RunMode.单颗模式)
                            //{
                            //    isEqual.Dispose();
                            //    HOperatorSet.TestEqualRegion(partitionRegion, emptyRegion, out isEqual);
                            //    if (isEqual.Length > 0 && isEqual != 1)
                            //    {
                            //        for (int i = 0; i < clipNum; i++)
                            //        {
                            //            HObject obj;
                            //            HOperatorSet.SelectObj(partitionRegion, out obj, i + 1);
                            //            DefectRegion defectRegion = cryInspectMes.defectRegions.Find(s => { return s.Name.Equals(regionName); });
                            //            if (defectRegion != null)
                            //            {
                            //                defectRegion.defectRegionInfos.Add(new DefectRegionInfo(MethName + item.Name + "_Gain切割范围" + i, obj.Clone()));
                            //            }
                            //            obj.Dispose();
                            //        }

                            //    }
                            //}
                            #endregion
                         
                            #endregion
                        }
                        break;
                    case RelocaMethType.外轮廓提取:
                        {
                            #region 外轮廓提取
                            tranRegion.Dispose();
                            HOperatorSet.FillUpShape(ho_ThresholdRegion, out tranRegion, "area",0, regionLocaParam.FillUpSize);
                            itemRegion.Dispose();
                            HOperatorSet.FillUp(InspectArea, out itemRegion);

                            MissRegion.Dispose();
                            HOperatorSet.Difference(itemRegion, tranRegion, out MissRegion);
                            AimRegion.Dispose();
                            HOperatorSet.FillUp(MissRegion, out AimRegion);
                            if (runMode == RunMode.单颗模式)
                            {
                                defectInfo.AddNodeDefect("闭合区", AimRegion.Clone());
                            }
                            tranRegion2.Dispose();
                            HOperatorSet.ErosionCircle(AimRegion, out tranRegion2, regionLocaParam.ContourWidth);
                            ho_ThresholdRegion.Dispose();
                            HOperatorSet.Difference(AimRegion, tranRegion2, out ho_ThresholdRegion);
                            if (runMode == RunMode.单颗模式)
                            {
                                defectInfo.AddNodeDefect("目标区", ho_ThresholdRegion.Clone());
                            }

                            #region 纠偏

                            #region 移动定位
                            AimRegion.Dispose();
                            AimRegion.GenEmptyObj();
                            //分割小区域
                            tranRegion.Dispose();
                            HOperatorSet.PartitionRectangle(affineRegion, out tranRegion, regionLocaParam.ScanSize, regionLocaParam.ScanSize);
                            if (runMode == RunMode.单颗模式)
                            {
                                defectInfo.AddNodeDefect("分割区", tranRegion.Clone());
                            }
                            itemRegion.Dispose();
                            HOperatorSet.SelectShape(tranRegion, out itemRegion, "area", "and", 2, 9999999999);
                            regionNum.Dispose();
                            HOperatorSet.CountObj(itemRegion, out regionNum);
                            int moveDist = 1;
                            double bestMatch = 0;
                            double matchScore = 0;
                            for (int i = 0; i < regionNum; i++)
                            {

                                moveDist = 1;
                                bestMatch = 0;
                                matchScore = 0;

                                itemGetRegion.Dispose();
                                HOperatorSet.SelectObj(itemRegion, out itemGetRegion, i + 1);
                                itemArea.Dispose(); itemRow.Dispose(); itemColumn.Dispose();
                                HOperatorSet.AreaCenter(itemGetRegion, out itemArea, out itemRow, out itemColumn);
                                tranRegion2.Dispose();
                                HOperatorSet.Intersection(itemGetRegion, ho_ThresholdRegion, out tranRegion2);
                                tranRegion.Dispose();
                                HOperatorSet.Union1(tranRegion2, out tranRegion);
                                area.Dispose(); row.Dispose(); column.Dispose();
                                HOperatorSet.AreaCenter(tranRegion, out area, out row, out column);
                                if (area.Length > 0)
                                {
                                    matchScore = (area.D / itemArea.D);
                                }
                                else
                                {
                                    matchScore = 0;
                                }
                                if (matchScore > regionLocaParam.matchScore)
                                {
                                    HObject tran;
                                    HOperatorSet.Union2(AimRegion, itemGetRegion, out tran);
                                    AimRegion.Dispose();
                                    AimRegion = tran;
                                }
                                else
                                {
                                    bestMatch = matchScore;
                                    pauseMatchRegion.Dispose();
                                    pauseMatchRegion = itemGetRegion.Clone();

                                    //位置不对多次移动取最佳
                                    itemHeight.Dispose(); itemWidth.Dispose(); itemRatio.Dispose();
                                    HOperatorSet.HeightWidthRatio(itemGetRegion, out itemHeight, out itemWidth, out itemRatio);

                                //移动列
                                ReMove:
                                    if (itemHeight > itemWidth)//移动列
                                    {
                                        #region 移动列

                                        HObject moveRegion;
                                        HOperatorSet.MoveRegion(itemGetRegion, out moveRegion, 0, moveDist);
                                        tranRegion2.Dispose();
                                        HOperatorSet.Intersection(moveRegion, ho_ThresholdRegion, out tranRegion2);
                                        tranRegion.Dispose();
                                        HOperatorSet.Union1(tranRegion2, out tranRegion);
                                        area.Dispose(); row.Dispose(); column.Dispose();
                                        HOperatorSet.AreaCenter(tranRegion, out area, out row, out column);
                                        if (area.Length > 0)
                                        {
                                            matchScore = area.D / itemArea.D;
                                        }
                                        else
                                        {
                                            matchScore = 0;
                                        }
                                        if (matchScore > regionLocaParam.matchScore && matchScore > bestMatch)
                                        {
                                            HObject tran;
                                            HOperatorSet.Union2(AimRegion, moveRegion, out tran);
                                            moveRegion.Dispose();
                                            AimRegion.Dispose();
                                            AimRegion = tran;
                                        }
                                        else
                                        {
                                            if (matchScore > bestMatch)
                                            {
                                                bestMatch = matchScore;
                                                pauseMatchRegion.Dispose();
                                                pauseMatchRegion = moveRegion;
                                            }
                                            else
                                            {
                                                moveRegion.Dispose();
                                            }
                                            if (moveDist > 0)
                                            {
                                                moveDist = moveDist * -1;
                                                goto ReMove;
                                            }
                                            else if (Math.Abs(moveDist) > regionLocaParam.ScanCount)
                                            {
                                                HObject tran;
                                                HOperatorSet.Union2(AimRegion, pauseMatchRegion, out tran);
                                                AimRegion.Dispose();
                                                AimRegion = tran;
                                            }
                                            else
                                            {
                                                moveDist = moveDist * -1;
                                                moveDist++;
                                                goto ReMove;
                                            }
                                        }

                                        #endregion
                                    }
                                    else if (true)
                                    {
                                        #region 移动行

                                        HObject moveRegion;
                                        HOperatorSet.MoveRegion(itemGetRegion, out moveRegion, moveDist, 0);
                                        tranRegion2.Dispose();
                                        HOperatorSet.Intersection(moveRegion, ho_ThresholdRegion, out tranRegion2);
                                        tranRegion.Dispose();
                                        HOperatorSet.Union1(tranRegion2, out tranRegion);
                                        area.Dispose(); row.Dispose(); column.Dispose();
                                        HOperatorSet.AreaCenter(tranRegion, out area, out row, out column);
                                        if (area.Length > 0)
                                        {
                                            matchScore = area.D / itemArea.D;
                                        }
                                        else
                                        {
                                            matchScore = 0;
                                        }

                                        if (matchScore > regionLocaParam.matchScore && matchScore > bestMatch)
                                        {
                                            HObject tran;
                                            HOperatorSet.Union2(AimRegion, moveRegion, out tran);
                                            moveRegion.Dispose();
                                            AimRegion.Dispose();
                                            AimRegion = tran;
                                        }
                                        else
                                        {
                                            if (matchScore > bestMatch)
                                            {
                                                bestMatch = matchScore;
                                                pauseMatchRegion.Dispose();
                                                pauseMatchRegion = moveRegion;
                                            }
                                            else
                                            {
                                                moveRegion.Dispose();
                                            }

                                            if (moveDist > 0)
                                            {
                                                moveDist = moveDist * -1;
                                                goto ReMove;
                                            }
                                            else if (Math.Abs(moveDist) > regionLocaParam.ScanCount)
                                            {
                                                HObject tran;
                                                HOperatorSet.Union2(AimRegion, pauseMatchRegion, out tran);
                                                AimRegion.Dispose();
                                                AimRegion = tran;
                                            }
                                            else
                                            {
                                                moveDist = moveDist * -1;
                                                moveDist++;
                                                goto ReMove;
                                            }
                                        }

                                        #endregion
                                    }

                                }
                            }
                            tranRegion.Dispose();
                            HOperatorSet.Union1(AimRegion, out tranRegion);
                            if (runMode == RunMode.单颗模式)
                            {
                                defectInfo.AddNodeDefect("提取结果区", tranRegion.Clone());
                            }
                            ho_ThresholdRegion.Dispose();
                            HOperatorSet.ClosingRectangle1(tranRegion, out ho_ThresholdRegion, 5, 5);
                            #endregion
                            #endregion



                            #endregion
                        }
                        break;
                    default:
                        break;
                }
           
            }

            InspectArea.Dispose();
            MissRegion.Dispose();
            itemRegion.Dispose();
            itemGetRegion.Dispose();
            AimRegion.Dispose();
            tranRegion.Dispose();
            tranRegion2.Dispose();
            pauseMatchRegion.Dispose();
            emptyRegion.Dispose();

            regionNum.Dispose();
            itemArea.Dispose();
            itemRow.Dispose();
            itemColumn.Dispose();
            itemWidth.Dispose();
            itemHeight.Dispose();
            itemRatio.Dispose();
            area.Dispose();
            row.Dispose();
            column.Dispose();
            isEqual.Dispose();

            cryImgs.DispData();
        }

        private void GetAreaPoint(double centerRow, double centerCol, int areaSize, out HTuple areaRows, out HTuple areaCols)
        {


            areaRows = new HTuple(centerRow);
            areaCols = new HTuple(centerCol);
      
            for (int i = 0; i < areaSize; i++)
            {
                HTuple tran;
                HOperatorSet.TupleConcat(areaRows, centerRow + i + 1, out tran);
                areaRows.Dispose();
                areaRows = tran;
                HTuple tran1;
                HOperatorSet.TupleConcat(areaCols, centerCol, out tran1);
                areaCols.Dispose();
                areaCols = tran1;
                HTuple tran3;
                HOperatorSet.TupleConcat(areaRows, centerRow - i - 1, out tran3);
                areaRows.Dispose();
                areaRows = tran3;
                HTuple tran4;
                HOperatorSet.TupleConcat(areaCols, centerCol, out tran4);
                areaCols.Dispose();
                areaCols = tran4;


                HTuple tran5;
                HOperatorSet.TupleConcat(areaRows, centerRow, out tran5);
                areaRows.Dispose();
                areaRows = tran5;
                HTuple tran6;
                HOperatorSet.TupleConcat(areaCols, centerCol + i + 1, out tran6);
                areaCols.Dispose();
                areaCols = tran6;
                HTuple tran7;
                HOperatorSet.TupleConcat(areaRows, centerRow, out tran7);
                areaRows.Dispose();
                areaRows = tran7;
                HTuple tran8;
                HOperatorSet.TupleConcat(areaCols, centerCol - i - 1, out tran8);
                areaCols.Dispose();
                areaCols = tran8;

                HTuple tran9;
                HOperatorSet.TupleConcat(areaRows, centerRow + i + 1, out tran9);
                areaRows.Dispose();
                areaRows = tran9;
                HTuple tran10;
                HOperatorSet.TupleConcat(areaCols, centerCol + i + 1, out tran10);
                areaCols.Dispose();
                areaCols = tran10;
                HTuple tran11;
                HOperatorSet.TupleConcat(areaRows, centerRow - i - 1, out tran11);
                areaRows.Dispose();
                areaRows = tran11;
                HTuple tran12;
                HOperatorSet.TupleConcat(areaCols, centerCol - i - 1, out tran12);
                areaCols.Dispose();
                areaCols = tran12;


                HTuple tran13;
                HOperatorSet.TupleConcat(areaRows, centerRow - i - 1, out tran13);
                areaRows.Dispose();
                areaRows = tran13;
                HTuple tran14;
                HOperatorSet.TupleConcat(areaCols, centerCol + i + 1, out tran14);
                areaCols.Dispose();
                areaCols = tran14;
                HTuple tran15;
                HOperatorSet.TupleConcat(areaRows, centerRow + i + 1, out tran15);
                areaRows.Dispose();
                areaRows = tran15;
                HTuple tran16;
                HOperatorSet.TupleConcat(areaCols, centerCol - i - 1, out tran16);
                areaCols.Dispose();
                areaCols = tran16;

            }
        }


        public override bool InitParam()
        {
            if (!base.InitParam())
            {
                return false;
            }

            XmlSerializer xsInspect = new XmlSerializer(typeof(RegionLocaParam));
            if (!Directory.Exists(RegionLocaParamFilePath.Substring(0, ThresParamFilePath.LastIndexOf("\\"))))
            {
                Directory.CreateDirectory(RegionLocaParamFilePath.Substring(0, ThresParamFilePath.LastIndexOf("\\")));
            }
            if (File.Exists(RegionLocaParamFilePath))
            {
                using (Stream stream = new FileStream(RegionLocaParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    regionLocaParam = xsInspect.Deserialize(stream) as RegionLocaParam;
                    stream.Close();
                }
                return true;
            }
            else
            {
                return false;
            }

        }

        public override bool SaveParam()
        {
            base.SaveParam();
            XmlSerializer xsInspect = new XmlSerializer(typeof(RegionLocaParam));
            using (Stream stream = new FileStream(RegionLocaParamFilePath, FileMode.Create, FileAccess.Write, FileShare.Read))
            {
                xsInspect.Serialize(stream, this.regionLocaParam);
                stream.Close();
            }
            return true;
        }

    }

    public class RegionLocaParam
    {
        /// <summary>
        /// 检测区域放大
        /// </summary>
        [CategoryAttribute("基本参数"), DisplayName("检测区域放大")]
        public double ZoomSize { get; set; } = 1.5;
        /// <summary>
        /// 检测区域放大
        /// </summary>
        [CategoryAttribute("基本参数"), DisplayName("提取方式")]
        public RelocaMethType relocaMethType { get; set; }

        /// <summary>
        /// 初步筛选
        /// </summary>
        [CategoryAttribute("纠偏参数"), DisplayName("瑕疵初筛")]
        public double FirstFilterSize { get; set; } = 5;

        /// <summary>
        /// 分割为多少个小块
        /// </summary>
        [CategoryAttribute("纠偏参数"), DisplayName("扫描大小")]
        public double ScanSize { get; set; } = 20;

        /// <summary>
        /// 扫描移动的距离
        /// </summary>
        [CategoryAttribute("纠偏参数"), DisplayName("扫描距离")]
        public double ScanCount { get; set; } = 3;
        /// <summary>
        /// 扫描移动的距离
        /// </summary>
        [CategoryAttribute("纠偏参数"), DisplayName("最佳匹配位")]
        public double matchScore { get; set; } = 0.93;

        /// <summary>
        /// 扫描移动的距离
        /// </summary>
        [CategoryAttribute("1.重提取参数"), DisplayName("切割大小")]
        public double ClipRecSize { get; set; } = 3;
        /// <summary>
        /// 扫描移动的距离
        /// </summary>
        [CategoryAttribute("1.重提取参数"), DisplayName("连接大小")]
        public double ConactSize { get; set; } = 5;


        [CategoryAttribute("1.外轮廓提取参数"), DisplayName("线大小")]
        public double ContourWidth { get; set; } = 2;
        [CategoryAttribute("1.外轮廓提取参数"), DisplayName("最大空缺面积")]
        public double FillUpSize { get; set; } = 500;


        [CategoryAttribute("找线参数"), DisplayName("线范围")]
        public int FindLineScanSize { get; set; } = 10;
      
        [CategoryAttribute("找线参数"), DisplayName("线宽")]
        public int FindLineWidth { get; set; } = 10;

        [CategoryAttribute("找线参数"), DisplayName("忽略数")]
        public int FindLineIgnoreNum { get; set; } = 10;

        [CategoryAttribute("找线参数"), DisplayName("图像通道")]
        public ImageType FindLineInspectImageType { get; set; } = ImageType.黑白;

        [CategoryAttribute("找线参数"), DisplayName("安全值")]
        public int FindLineGrayValueArea { get; set; } = 5;

        /// <summary>
        /// 提取区域的参数
        /// </summary>
        public List<ThresholdParam> ThresholdParams = new List<ThresholdParam>();
    }

}
