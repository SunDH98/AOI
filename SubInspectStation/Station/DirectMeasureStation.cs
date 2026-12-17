
using DTools;
using HalconDotNet;
using InspectDataSummary;
using InspectionSystem;
using SubInspectStation.Models;
using SubInspectStation.Param;
using SubInspectStation.Parma;
using SubInspectStation.Result;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace SubInspectStation.Station
{
    public class DirectMeasureStation : MeasureStation
    {
        public DirectMeasureStation() { }
        public DirectMeasureStation(string name):base(name) { }

        [XmlIgnore]
        public Models.PlatRotate _PlatRotate;

        DirectMeasureWorkParam _DirectMeasureWorkParam = new DirectMeasureWorkParam();

        public override bool Run(WaferStatue waferStatue,WorkerParam workerParam,Models.RunProcessData runProcessData, out WorkedResult resultData, out string mes)
        {
            mes = "";
            resultData = new WorkedResult();
            try
            {
                DateTime startTime = DateTime.Now;
                DirectMeasureWorkParam directMeasureWorkParam;
                if (workerParam is DirectMeasureWorkParam)
                {
                    directMeasureWorkParam = workerParam as DirectMeasureWorkParam;
                }
                else
                {
                    mes += "传入的工作参数类型不正确，不能运行!!" + workerParam.GetType();
                    return false;
                }
                if (!_PlatRotate.AutoCorrect(directMeasureWorkParam._PlatRotateParam, directMeasureWorkParam._MatchWorker, directMeasureWorkParam.MainLightConfigs, directMeasureWorkParam.MainFocusAxisValue, _StationParam.MainWorkAxisRow, _StationParam.MainWorkAxisCol, out mes))
                {
                    return false;
                }
               
                int SampleNum = 1;//抽N个点,取所有晶粒行列中间的值
                int PointNum = directMeasureWorkParam._DirectWorkPoints.Count;//组别的选点数
                                                                         //第一次遍历时进来计算完 所有的检测区域的晶粒值，后面就不在进入
                _DevicesCol.mCard._Card.MoveAxisToAbsolute(2, directMeasureWorkParam.MainFocusAxisValue, 50);

                double fVelMovePoint = 50;
                List<WorkPoint>[] sapleWorkPoint = new List<WorkPoint>[PointNum];
                double ImgHeightZoomFactor = 1;
                double ImgWidthZoomFactor = 1;
                if (ImageConvertCenter.ImageConvertHelper.Instance.GetParam(_DevicesCol.MainCamera.config.CameraIndex).ImgZoom)
                {
                    ImgHeightZoomFactor = ImageConvertCenter.ImageConvertHelper.Instance.GetParam(_DevicesCol.MainCamera.config.CameraIndex).ImgHeightZoomFactor;
                    ImgWidthZoomFactor = ImageConvertCenter.ImageConvertHelper.Instance.GetParam(_DevicesCol.MainCamera.config.CameraIndex).ImgWidthZoomFactor;
                }
                double ImgHeight = _DevicesCol.MainCamera.config.ImageHeight;
                double ImgWidth = _DevicesCol.MainCamera.config.ImageWidth;
                double PixelRate = _DevicesCol.MainCamera.config.PixelRate;

                int rowDirect = (int)_DevicesCol.mCard.RowAxisImageDirection;
                int colDirect = (int)_DevicesCol.mCard.ColumnAxisImageDirection;
                if  (directMeasureWorkParam._DirectWorkPoints.Count == 0)
                {
                    mes += "未设置需要抽检的点位,量测流程退出!!";
                    return false;
                }


                for (int index = 0; index < directMeasureWorkParam._DirectWorkPoints.Count; index++)
                {
                    double rowPointAxis = _StationParam.MainWorkAxisRow - (directMeasureWorkParam._DirectWorkPoints[index].WaferRowAxis * rowDirect);
                    double colPointAxis = _StationParam.MainWorkAxisCol - (directMeasureWorkParam._DirectWorkPoints[index].WaferColumnAxis * colDirect);

                    _DevicesCol.mCard._Card.MoveMultiAxisToAbsolute(new int[] { _StationParam.RowAxisIndex, _StationParam.ColAxisIndex }, new double[] { rowPointAxis, colPointAxis }, fVelMovePoint);
                    _DevicesCol.mCard._Card.WaitAllAxisStop(30000);

                   
                    bool pointState = _DevicesCol.mCard.CheckPosition(new int[] { _StationParam.RowAxisIndex, _StationParam.ColAxisIndex, _StationParam.FocusAxisIndex }, new double[] { rowPointAxis, colPointAxis, directMeasureWorkParam.MainFocusAxisValue }, ref mes);
                    if (pointState != true)
                    {
                        Log.Error("量测Error::未能到达抽检位置,请检查轴驱动器是否报警_" + mes);
                        return false;
                    }

                    List<HObject> imgs = new List<HObject>();


                    if (!_DevicesCol._MainCameraOperator.CameraSoftTriggers(directMeasureWorkParam.MainLightConfigs.ToList(), out imgs, out mes))
                    {
                        return false;
                    }

                    InspectionSystem.MatchMeths.MatchResultCol matchResult = new InspectionSystem.MatchMeths.MatchResultCol();
                    directMeasureWorkParam._MatchWorker.StartMatch(imgs, out matchResult, out mes);
                    List<WorkPoint> points = new List<WorkPoint>();
                    if (matchResult.CryInspectPoints.Count > 0)
                    {
                        int In = 0;
                        foreach (CryInspectPoint item in matchResult.CryInspectPoints)
                        {
                            CryMatchPoint cryMatchPoint = item.GetSelectMatchData(directMeasureWorkParam.MatchResultName);
                            In++;
                            double actImgRow = cryMatchPoint.Row / ImgHeightZoomFactor;
                            double actImgCol = cryMatchPoint.Col / ImgWidthZoomFactor;

                            //图像中心的偏移量
                            double rowOffset = (actImgRow - ImgHeight / 2) * PixelRate;
                            double colOffset = (actImgCol - ImgWidth / 2) * PixelRate;
                            WorkPoint workPoint = new WorkPoint(In, index, In, cryMatchPoint.Row, cryMatchPoint.Col);
                            //机械位置
                            workPoint.WaferRowAxis = rowPointAxis -( rowOffset*rowDirect);
                            workPoint.WaferColumnAxis = colPointAxis -( colOffset*colDirect);


                            points.Add(workPoint);
                        }
                    }
                    else
                    {
                        Log.Error("量测Error::未获取到定位晶粒" + mes);
                        continue;
                    }
                    sapleWorkPoint[index] = points;

                    #region 存图
                    if (_StationParam.SaveWorkImage)
                    {
                        try
                        {
                            int imgIndex = 0;
                            foreach (HObject item in imgs)
                            {
                                if (item != null)
                                {
                                    imgIndex++;
                                    string strFilePath = _StationParam.SaveImageDir + "\\WorkSample\\";
                                    if (!Directory.Exists(strFilePath))
                                    {
                                        Directory.CreateDirectory(strFilePath);
                                    }
                                    string strFileFullPath = strFilePath + "MeasurePos_" + rowPointAxis.ToString("f2") + "_" + colPointAxis.ToString("f2") + "_" + imgIndex.ToString() + ".bmp";
                                    HOperatorSet.WriteImage(item, "bmp", 0, strFileFullPath);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            Log.Error("量测抽检存图异常");
                            Log.Exception(ex);
                        }
                    }
                    #endregion

                    foreach (HObject item in imgs)
                    {
                        item.Dispose();
                    }
                    imgs.Clear();
                    matchResult.DisposeData();
                }
                double focusValue = 0;

                foreach (List<WorkPoint> item in sapleWorkPoint)
                {
                    if (item.Count > 0)
                    {
                        item.OrderBy(s => PointToCenter(s.WaferImageRow, s.WaferImageColumn, ImgHeight / 2, ImgWidth / 2));
                        WorkPoint curPoint = null;

                        CryMeasureResult measureCryResult = new CryMeasureResult(item[0].WaferRow, item[0].WaferCol);

                        foreach (CryWorkFuctionParam fuctionParam in directMeasureWorkParam._CryWorkFuctionParams)
                        {
                            int count = 0;
                            do
                            {
                                if (count > item.Count)
                                {
                                    curPoint = item[0];
                                }
                                else
                                {
                                    curPoint = item[count];
                                }
                                focusValue = directMeasureWorkParam._CryWorkFuctionParams[0].FocusAxis;

                                if (!PointWork(ref focusValue, curPoint, _DirectMeasureWorkParam, fuctionParam, _StationParam, runProcessData, out CryMeasureFuctionResultData cryMeasureFuctionResultData, out mes))
                                {
                                    return false;
                                }

                                if (cryMeasureFuctionResultData.GetState(out mes))
                                {
                                    measureCryResult.cryMeasureItemResultDatas.Add(cryMeasureFuctionResultData);
                                    break;
                                }
                                else
                                {
                                    if (count != fuctionParam.SnapNum)
                                    {
                                        cryMeasureFuctionResultData.DisposeData();
                                        Log.Debug(mes);
                                        Log.Debug("当前晶粒结果不通过,抽下颗" + count);
                                        count++;
                                        continue;
                                    }
                                    else
                                    {
                                        measureCryResult.cryMeasureItemResultDatas.Add(cryMeasureFuctionResultData);
                                        break;
                                    }
                                }

                            } while (count<fuctionParam.SnapNum+1);
                        }

                        resultData.cryResults.Add(measureCryResult);
                    }
                    else
                    {
                        Log.Error("不存在抽检晶粒");
                    }
                }

                _DevicesCol.lightConfig.TurnOffAll();

                DateTime endTime = DateTime.Now;//结束时间
                resultData.InspectStartTime = startTime;
                resultData.InspectEndTime = endTime;
                TimeSpan timeSpan = endTime - startTime;
                resultData.InspectTime = timeSpan.TotalMilliseconds.ToString();
                resultData.InspectedTime = timeSpan;
                resultData.CassertteNo = waferStatue.CassertteNo;
                resultData.CassetID = waferStatue.CassetID;
                resultData.inspectMode = 2;
                resultData.LayerNo = waferStatue.LayerNo;
                resultData.RecipeName = waferStatue.RecipeName;
                resultData.WaferID = waferStatue.WaferID;
                resultData.WaferProcess = waferStatue.WaferProcess;
                resultData.WaferStation = waferStatue.WaferStation;
                resultData.OperatorName = waferStatue.OperatorID;
                resultData.MachineName = waferStatue.MachineID;

                return true;
            }
            catch (Exception ex)
            {
                mes += Name + "运转出现异常" + ex.Message;
                return false;
            }
          


        }



        public double PointToCenter(double pointRow, double pointCol, double centerRow, double centerCol)
        {
            double Row = pointRow - centerRow;
            double Col = pointCol - centerCol;
            return Math.Sqrt(Row * Row + Col * Col);
        }

        public override UserControl GetStationForm()
        {
            View.DirectMeasureStationView measureStationView = new View.DirectMeasureStationView(this);
            measureStationView.Dock = DockStyle.Fill;
            measureStationView.Show();
            return measureStationView;
        }
        public override WorkerParam LoadWorkParam(string paramDir, string recipeName)
        {
            string recipeDir = paramDir + "\\" + recipeName + "\\SubStation\\" + Name + "\\";
            string paramFilePath = recipeDir + WorkerParam.ParamFileName;
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(DirectMeasureWorkParam));
            if (File.Exists(paramFilePath))
            {
                DirectMeasureWorkParam param = null;
                using (FileStream fs = new FileStream(paramFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    param = xmlSerializer.Deserialize(fs) as DirectMeasureWorkParam;

                }
             
                param.RecipeDir = paramDir;
                param.ParamFilePath = paramFilePath;
                param.ParamFileDir = recipeDir;
                param.RecipeName=recipeName;
                param.InitParam(recipeDir, recipeName);
                return param;
            }
            else
            {
                DirectMeasureWorkParam measureWorkerParam = new DirectMeasureWorkParam();
                measureWorkerParam.RecipeDir = paramDir;
                measureWorkerParam.ParamFileDir = recipeDir;
                measureWorkerParam.ParamFilePath = paramFilePath;
                measureWorkerParam.RecipeName = recipeName;
                measureWorkerParam.InitParam(recipeDir, recipeName);
                return measureWorkerParam;
            }

        }
        public override void SetWorkParam(string paramDir, string recipeName)
        {
            WorkerParam workerParam = LoadWorkParam(paramDir, recipeName);
            if (workerParam is DirectMeasureWorkParam)
            {
                _DirectMeasureWorkParam = (DirectMeasureWorkParam)workerParam;
            }
        }
        public override WorkerParam GetWorkParam()
        {
            return _DirectMeasureWorkParam;
        }

        public override void SetDeviceCol(DevicesCol deviceCol)
        {

            base.SetDeviceCol(deviceCol);
            _PlatRotate = new PlatRotate(_StationParam, deviceCol.mCard, deviceCol.lightConfig, deviceCol._MainCameraOperator);
        }

      
    }

}
