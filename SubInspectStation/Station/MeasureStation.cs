using DataStructure;
using DataStructureBase;
using HalconDotNet;
using InspectDataSummary;
using SubInspectStation.Models;
using SubInspectStation.Param;
using SubInspectStation.Parma;
using SubInspectStation.Result;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Resources;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;
using WaferDisp;
using MeasureSystem;
using CryMeasureResult = SubInspectStation.Result.CryMeasureResult;
using MeasureSystem.Enums;
using MeasureSystem.Models;

namespace SubInspectStation.Station
{
    public class MeasureStation : Station
    {
        public MeasureStation() { }
        public MeasureStation(string name):base(name) { }

       public  MeasureWorkerParam _MeasureWokerParam;
      
        Stopwatch measureStopWatch = new Stopwatch();


        public bool PointWork(ref double focusAxisValue,WorkPoint point,WorkerParam workerParam, CryWorkFuctionParam fuctionParam, StationParam workStationParam,RunProcessData runProcessData ,out CryMeasureFuctionResultData cryMeasureFuctionResultData, out string mes)
        {
            cryMeasureFuctionResultData = null;
            mes = "";
            if (!fuctionParam._AutoFocusParam.IsUseLastStartPoint)//是否使用上一对焦高度
            {
                focusAxisValue = fuctionParam.FocusAxis;
            }
         
           
            if (MoveLocation(point, fuctionParam, workStationParam))
            {
                if (!Focuser.AutoFocus(fuctionParam._AutoFocusParam, focusAxisValue, out mes))
                {
                    return false;
                } 
                focusAxisValue = Focuser.FocusPosition;
            }
            else
            {
                mes += "移动至指定位置复检位置失败";
                return false;
            }

            if (!_DevicesCol._SubCameraOperator.CameraSoftTriggers(fuctionParam._LightConfigs.ToList(), out List<HObject> img, out mes,true))
            {
                return false;
            }
            if (workStationParam.SaveWorkImage)
            {
                DateTime dateTime = DateTime.Now;
                //保存原图
              
                for (int i = 0; i < img.Count; i++)
                {

                    string strFileFullPath = runProcessData.DataBaseDir + "\\MeasureImg\\" + point.WaferRow.ToString() + "_" + point.WaferCol.ToString() + "_" + i.ToString() + "_" + fuctionParam.Name + "_" + dateTime.ToString("yyMMddHHmmss") + ".bmp";
                    StorageImage(img[i], strFileFullPath);
                }
            }
            if (!InspectWork(img, point, workStationParam, workerParam, fuctionParam, out MeasureSystem.Models.MeasureResult result, out mes))
            {
                return false;
            }
      
            
            DealResult(img, point, fuctionParam, result,out cryMeasureFuctionResultData);
            result.DisposeData();
            return true;
        }

        //保存图片
        protected bool StorageImage(HObject img, string strSaveFile)
        {
            try
            {
                string savePath = strSaveFile.Substring(0, strSaveFile.LastIndexOf("\\"));
                if (savePath != null && savePath != "")
                {
                    if (!Directory.Exists(savePath))
                    {
                        Directory.CreateDirectory(savePath);
                    }
                }
                if (img != null)
                {
                    if (img.IsInitialized() != false)
                    {
                        HOperatorSet.WriteImage(img, "bmp", 0, strSaveFile);
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error("量测存图失败");
                Log.Exception(ex);
            }
            return true;
        }
        public bool MoveLocation(WorkPoint workPoint, CryWorkFuctionParam fuctionParam, StationParam workStationParam)
        {
            double RowAxis = workPoint.WaferRowAxis + workStationParam.pRowOffset + fuctionParam._FinalOffsetRow;
            double ColumnAxis = workPoint.WaferColumnAxis + workStationParam.pColOffset + fuctionParam._FinalOffsetCol;
            double Angle = fuctionParam._FinalOffsetAngle;
            _DevicesCol.mCard._Card.MoveAxisToAbsolute(workStationParam.RowAxisIndex, RowAxis, 100);
            _DevicesCol.mCard._Card.MoveAxisToAbsolute(workStationParam.ColAxisIndex, ColumnAxis, 100);
            _DevicesCol.mCard._Card.MoveAxisToReletive(workStationParam.AngleAxisIndex, Angle, 5);

            _DevicesCol.mCard._Card.WaitAllAxisStop(60000);
            Thread.Sleep(100);//等待100ms等轴停稳定，这里不可能没停稳定
            double curRow = 0, curCol = 0, curZ = 0, curA = 0;
            _DevicesCol.mCard._Card.GetAxisPosition(workStationParam.RowAxisIndex, ref curRow);
            _DevicesCol.mCard._Card.GetAxisPosition(workStationParam.ColAxisIndex, ref curCol);
            _DevicesCol.mCard._Card.GetAxisPosition(workStationParam.FocusAxisIndex, ref curZ);
            _DevicesCol.mCard._Card.GetAxisPosition(workStationParam.AngleAxisIndex, ref curA);
            Log.Info("||目标晶粒：R_" + workPoint.WaferRow + "||C_" + workPoint.WaferCol + "\r\n" +
               "修正值X::" + fuctionParam._FinalOffsetRow.ToString() + "\r\n" +
               "修正值Y::" + fuctionParam._FinalOffsetCol + "\r\n" +
               "移动坐标Row::" + RowAxis + "_" + "移动坐标Col::" + ColumnAxis + "移动坐标A::" + Angle +
               "当前坐标Row::" + curRow + "_" + "当前坐标Col::" + curCol + "当前坐标Z::" + curZ + "当前坐标A:" + curA);

            //判断轴是否走到位
            string mes = "";
            if (!_DevicesCol.mCard.CheckPosition(new int[] { workStationParam.RowAxisIndex, workStationParam.ColAxisIndex }, new double[] { RowAxis, ColumnAxis }, ref mes))
            {
                //轴没走到位
                //异常不再进行下步动作
                Log.Error("量测ERROR::未移动到指定位置请检查驱动器是否报警_" + mes);
                return false;
            }

            return true;
        }

        protected void DealResult(List<HObject> imgs, WorkPoint item, CryWorkFuctionParam fuctionParam, MeasureSystem.Models.MeasureResult result, out CryMeasureFuctionResultData cryMeasureItemResultData)
        {
            string InspectItemName = result.InspectItemName;
            cryMeasureItemResultData = new CryMeasureFuctionResultData(item.WaferRow, item.WaferCol, fuctionParam.Name);
            cryMeasureItemResultData._Cscreenshot.SetImage(imgs);
            #region 截图数据
            try
            {
                for (int m = 0; m < result.CryInspectMes.Count; m++)
                {
                    foreach (MeasureSystem.CryResultInfo.CryResultInfo info in result.CryInspectMes[m].cryInspectedInfos)
                    {

                        foreach (DefectRegionInfo item1 in info.MethDefect.defectRegionInfos)
                        {
                            if (item1 != null && item1.ObjName == (ProcessRegionMes.结果区域))
                            {
                                if (item1.DefectRegion != null)
                                {
                                    screenShotParam screenShotParam = new screenShotParam();
                                    screenShotParam.region = item1.DefectRegion.Clone();
                                    screenShotParam.InspectMethor = item1.Name;
                                    screenShotParam.FuctionName = fuctionParam.Name;
                                    HTuple hv_Row = new HTuple(0), hv_Col = new HTuple(0), hv_Area = new HTuple(), objClass = new HTuple();
                                    objClass.Dispose();
                                    HOperatorSet.GetObjClass(item1.DefectRegion, out objClass);

                                    if (objClass[0] == "xld_cont")
                                    {
                                        HObject region = new HObject();
                                        HTuple count;
                                        HOperatorSet.CountObj(item1.DefectRegion, out count);
                                        if (count.Length > 0 && count == 1)
                                        {
                                            region.Dispose();
                                            HOperatorSet.GenRegionContourXld(item1.DefectRegion, out region, "filled");
                                            hv_Area.Dispose(); hv_Row.Dispose(); hv_Col.Dispose();
                                            HOperatorSet.AreaCenter(region, out hv_Area, out hv_Row, out hv_Col);
                                        }


                                        region.Dispose();
                                        count.Dispose();
                                    }
                                    else
                                    {
                                        hv_Area.Dispose(); hv_Row.Dispose(); hv_Col.Dispose();
                                        HOperatorSet.AreaCenter(item1.DefectRegion, out hv_Area, out hv_Row, out hv_Col);
                                    }
                                    screenShotParam.ImageRow = hv_Row.D;
                                    screenShotParam.ImageCol = hv_Col.D;
                                    screenShotParam.list_OutputData.AddRange(info.list_OutputData);
                                    cryMeasureItemResultData._Cscreenshot.screenShotParams.Add(screenShotParam);
                                    hv_Row.Dispose();
                                    hv_Col.Dispose();
                                    hv_Area.Dispose();
                                    objClass.Dispose();

                                }
                            }
                        }
                      
                        cryMeasureItemResultData.MesOutDatas.AddRange(info.list_OutputData);
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error("生成量测截图数据异常");
                Log.Exception(ex);
                //获取截图数据异常
            }
            #endregion
        }

        protected bool InspectWork(List<HObject> img,WorkPoint workPoint, StationParam workStationParam,WorkerParam workerParam, CryWorkFuctionParam fuctionParam, out MeasureSystem.Models.MeasureResult result,out string mes)
        {
            mes = "";
            result = new MeasureSystem.Models.MeasureResult();
            MeasureSystem.Models.InspectSystemParam sysParam = new MeasureSystem.Models.InspectSystemParam();
            if (workerParam._UseSetCameraPixel)
            {
                sysParam.CamerePixRatio = workerParam._CurCameraPixel;
            }
            else
            {
                if (fuctionParam.LenAdapterIndex != -1)
                {
                    if (_DevicesCol._LenAdapter.GetParam()._AdapterLenDifs.Count > fuctionParam.LenAdapterIndex)
                    {
                        sysParam.CamerePixRatio = _DevicesCol._LenAdapter.GetParam()._AdapterLenDifs[fuctionParam.LenAdapterIndex].LensPixels;
                    }
                    else
                    {
                        mes += "获取物镜切换器信息失败,请检测是否配置物镜信息！";
                        return false;
                    }
                }
                else
                {
                    sysParam.CamerePixRatio = _DevicesCol.SubCamera.config.PixelRate;
                }
            }
            sysParam.MeasureSystemScale = workStationParam.MeasureSystemScale;
            fuctionParam._VisionInspectPlat.SetSystemParam(sysParam);
            fuctionParam._VisionInspectPlat.StartAutoInspect(img, workPoint.WaferRow, workPoint.WaferCol, out result);
            return true;
        }

        public async Task<bool> ChipInfoCombine(List<ChipInfo> inspectChips, StationParam workStationParam,MeasureWorkerParam measureWorkerParam)
        {
            //直接使用正检的数据和原始档案的数据，计算正面数据与原始档案的偏差,使用矫正偏差后的队列来进行操作
            List<ChipInfo> list_FinishChip = new List<ChipInfo>();
            List<ChipInfo> list_OriChip = new List<ChipInfo>();

            if (inspectChips == null || inspectChips.Count <= 0)
            {
                Log.Error("未获取到检测的MAP数据,排查主检是否输出结果");  //没有检测后的合档Map点数据
                return false;
            }
            TwoDIndex TwoIndex = new TwoDIndex(0, 0);

            bool isRet = true;
            try
            {
                //计算出原点偏移了多少行列
                TwoDIndex Offset = new TwoDIndex();

                //判断合档是否超时
                using (var ct = new CancellationTokenSource((int)workStationParam.pCombineTimeOut))
                {
                    try
                    {
                        Func<bool> combineF = () =>
                        {
                            if (measureWorkerParam._Chips.Count<1|| inspectChips.Count<1)
                            {
                                Log.Error("合档偏移计算晶粒数目过少::主Map数量--" + inspectChips.Count + "副Map数量--" + measureWorkerParam._Chips.Count);
                                return false;
                            }
                            switch (measureWorkerParam.CombineMode)
                            {
                                case CombineMode.空洞点:
                                    try
                                    {
                                        if (!WaferAlignment.AlignmentByMark(inspectChips.Cast<ChipInfoBase>().ToList(), measureWorkerParam._Chips.Cast<ChipInfoBase>().ToList(), out Offset.row, out Offset.col, false))
                                        {
                                            Log.Error("合档算法计算偏移失败::主Map数量--" + inspectChips.Count + "副Map数量--" + measureWorkerParam._Chips.Count);
                                            return false;
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        Log.Error("合档算法出现异常::主Map数量--" + inspectChips.Count + "副Map数量--" + measureWorkerParam._Chips.Count);
                                        Log.Error(ex.Message);
                                        return false;
                                    }
                                    break;
                                case CombineMode.边缘与空洞:
                                    try
                                    {
                                        if (!WaferAlignment.Execute(inspectChips.Cast<ChipInfoBase>().ToList(), measureWorkerParam._Chips.Cast<ChipInfoBase>().ToList(), out Offset.row, out Offset.col))
                                        {
                                            Log.Error("合档算法计算偏移失败::主Map数量--" + inspectChips.Count + "副Map数量--" + measureWorkerParam._Chips.Count);
                                            return false;
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        Log.Error("合档算法出现异常::主Map数量--" + inspectChips.Count + "副Map数量--" + measureWorkerParam._Chips.Count);
                                        Log.Error(ex.Message);
                                        return false;
                                    }
                                    break;
                                default:
                                    break;
                            }
                            return true;
                        };

                        isRet = await Task.Run(combineF, ct.Token);
                    }
                    catch (Exception ex)
                    {
                        Log.Error("量测合档异常：超时停止"+ ex.Message);
                        return false;
                    }
                }
                ChipsFindHelper desHelper = new ChipsFindHelper(inspectChips.Cast<ChipInfoBase>().ToList());

                foreach (WorkPoint item in measureWorkerParam._WorkPoints)
                {
                    ChipInfoBase chipInfoBase = desHelper.Find(item.WaferRow - Offset.row, item.WaferCol - Offset.col);
                    if (chipInfoBase != null)
                    {
                        item.WaferRowAxis = ((ChipInfo)chipInfoBase).m_AxisRowWorld;
                        item.WaferColumnAxis = ((ChipInfo)chipInfoBase).m_AxisColWorld;

                        item.WaferImageColumn = chipInfoBase.m_col_Image;
                        item.WaferImageRow = chipInfoBase.m_row_Image;
                    }
                    else
                    {
                        Log.Error("目标晶粒:R_" + item.WaferRow + "||C_" + item.WaferCol + "为空,替换附近晶粒");
                        if (GetChipInfoNeighbor(inspectChips, item.WaferRow - Offset.row, item.WaferCol - Offset.col, 24, out ChipInfo chip))
                        {
                            item.WaferRow = chip.m_waferrow + Offset.row;
                            item.WaferCol = chip.m_wafercol + Offset.col;
                            item.WaferColumnAxis = chip.m_AxisColWorld;
                            item.WaferRowAxis = chip.m_AxisRowWorld;
                            item.WaferImageColumn = chip.m_col_Image;
                            item.WaferImageRow = chip.m_row_Image;
                        }

                    }

                }

            }
            catch (Exception ex)
            {
                Log.Exception(ex);
                isRet = false;
                return isRet;
            }
            return isRet;

        }


        /// <summary>
        /// 获取当前点相邻的最近点
        /// </summary>
        /// <param name="array"></param>
        /// <param name="row"></param>
        /// <param name="col"></param>
        /// <param name="Range"></param>
        /// <param name="info"></param>
        /// <returns></returns>
        private bool GetChipInfoNeighbor(List<ChipInfo> array, int row, int col, int Range, out ChipInfo info)
        {
            info = null;
            try
            {
                //记录存在的邻近点信息
                List<ChipInfo> list_neighborPoint = new List<ChipInfo>();

                list_neighborPoint = array.FindAll(s => s.m_waferrow >= (row - Range) && s.m_waferrow <= (row + Range) && s.m_wafercol >= (col - Range) && s.m_wafercol <= (col + Range));
                if (list_neighborPoint.Count > 0)
                {
                    ChipInfo tmp = null;
                    int nMinDist = Range;
                    for (int i = 0; i < list_neighborPoint.Count; i++)
                    {
                        int R = list_neighborPoint[i].m_waferrow;
                        int C = list_neighborPoint[i].m_wafercol;
                        int Dist = Math.Abs(R - row) + Math.Abs(C - col);
                        if (Dist < nMinDist)
                        {
                            tmp = list_neighborPoint[i];
                        }
                    }
                    info = tmp;
                }
                else
                {
                    return false;
                }

            }
            catch (Exception)
            {

                return false;
            }
            return true;
        }
        //生成截图
   

        public override void SetDeviceCol(DevicesCol deviceCol)
        {
            _DevicesCol = deviceCol;
            Focuser = new AutoFocusSystem.Focuser();
            Focuser.SetDeviceObj(deviceCol.mCard, deviceCol.SubCamera, deviceCol.lightConfig, _StationParam.FocusAxisIndex, deviceCol._SubCameraOperator);
        }

        public override bool Run(WaferStatue waferStatue, WorkerParam workerParam,RunProcessData runProcessData, out WorkedResult resultdata, out string mes)
        {
            resultdata = new WorkedResult();
            mes = "";
            MeasureWorkerParam workParam;
            if (workerParam is MeasureWorkerParam)
            {
                workParam = workerParam as MeasureWorkerParam;
            }
            else
            {
                mes += "传入的工作参数类型不正确，不能运行!!" + workerParam.GetType();
                return false;
            }
            List<ChipInfo> chipInfos = waferStatue.GetInspectChips();
            if (chipInfos.Count < 1)
            {
                mes += "检测数据晶粒过少!!";
                return false;
            }
            measureStopWatch.Restart();

            if (!ChipInfoCombine(chipInfos, _StationParam, workParam).Result)
            {
                mes += "合档确认晶粒位置失败!!";
                return false;
            }
            double focusAxis = workParam._CryWorkFuctionParams[0].FocusAxis;
            if (workParam._WorkPoints.Count == 0)
            {
                mes += "未设置需要抽检的点位,量测流程退出!!";
                return false;
            }
            foreach (WorkPoint item in workParam._WorkPoints)
            {
                CryMeasureResult measureResult = new CryMeasureResult(item.WaferRow, item.WaferCol);
                foreach (CryWorkFuctionParam fuctionParam in workParam._CryWorkFuctionParams)
                {
                    if (!PointWork(ref focusAxis, item, _MeasureWokerParam, fuctionParam, _StationParam,runProcessData,out CryMeasureFuctionResultData cryMeasureFuctionResultData, out mes))
                    {
                        return false;
                    }
                    measureResult.cryMeasureItemResultDatas.Add(cryMeasureFuctionResultData);
                }
                resultdata.cryResults.Add(measureResult);
            }
            return true;
          
        }

        public override DevicesCol GetDeviceCol()
        {
            return _DevicesCol;
        }

        public override WorkerParam GetWorkParam()
        {
            return _MeasureWokerParam;
        }

        public override UserControl GetStationForm()
        {
            View.MeasureStationView measureStationView = new View.MeasureStationView(this);
            measureStationView.Dock = DockStyle.Fill;
            measureStationView.Show();
            return measureStationView;
        }

        public override WorkerParam LoadWorkParam(string paramDir, string recipeName)
        {
            string recipeDir = paramDir + "\\" + recipeName + "\\SubStation\\" + Name + "\\";
            string paramFilePath = recipeDir + WorkerParam.ParamFileName;
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(MeasureWorkerParam));
            if (File.Exists(paramFilePath))
            {
                MeasureWorkerParam param = null;
                using (FileStream fs = new FileStream(paramFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    param = xmlSerializer.Deserialize(fs) as MeasureWorkerParam;

                }
                _StationSystemParam = new StationSystemParam();
                _StationSystemParam.MeasureSystemScale = _StationParam.MeasureSystemScale;
                _StationSystemParam.MeasureCameraPixel = _DevicesCol.SubCamera.config.PixelRate;
                param.RecipeDir = paramDir;
                param.ParamFilePath = paramFilePath;
                param.RecipeName=recipeName;
                param.ParamFileDir = recipeDir;
                param.LoadChips();
                param.InitParam(recipeDir, recipeName);
                return param;
            }
            else
            {
                MeasureWorkerParam measureWorkerParam = new MeasureWorkerParam();

                _StationSystemParam = new StationSystemParam();
                _StationSystemParam.MeasureSystemScale = _StationParam.MeasureSystemScale;
                _StationSystemParam.MeasureCameraPixel = _DevicesCol.SubCamera.config.PixelRate;

                measureWorkerParam.RecipeDir = paramDir;
                measureWorkerParam.ParamFilePath = paramFilePath;
                measureWorkerParam.RecipeName = recipeName;
                measureWorkerParam.ParamFileDir = recipeDir;
                measureWorkerParam.LoadChips();
                measureWorkerParam.InitParam(recipeDir, recipeName);
                return measureWorkerParam;
            }

        }

        public override void SetWorkParam(string paramDir, string recipeName)
        {
            WorkerParam workerParam = LoadWorkParam(paramDir, recipeName);
            if (workerParam is MeasureWorkerParam)
            {
                _MeasureWokerParam = (MeasureWorkerParam)workerParam;
            }
        }
      
    }
}
