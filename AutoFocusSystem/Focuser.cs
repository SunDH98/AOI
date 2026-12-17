using CameraFactory;
using CameraWorkOperator;
using HalconDotNet;
using MotionCard;
using OPTC;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AutoFocusSystem
{
    public class Focuser
    {
        #region 硬件对象
        public MotionCardDevice mCard { set; get; } = new MotionCardDevice();

        public OPTController LightConfig = new OPTController();

        int FocusAxis;

        public CameraBase CameraObj = null;

        public AutoFocusParam AutoFocusParam;

        public CameraWorkOperator.CameraWorkOperator CameraWorkOperator;
        #endregion

        public double FocusPosition { get; set; }



        public void SetDeviceObj(MotionCardDevice card, CameraBase cameraObj, OPTController controller, int focusAxis, CameraWorkOperator.CameraWorkOperator cameraWorkOperator)
        {
            mCard = card;
            CameraObj = cameraObj;
            LightConfig = controller;
            FocusAxis = focusAxis;
            CameraWorkOperator = cameraWorkOperator;
        }
        public void SetFocusParam(AutoFocusParam autoFocusParam)
        {
            AutoFocusParam = autoFocusParam;
        }

        public bool AutoFocus(AutoFocusParam param, double startPoint,out string mes, ViewWindow.HWindow_Final hwindow = null)
        {
            mes = "";
            switch (param.mFocusType)
            {
                case AutoFocusParam.FocusType.快速对焦:
                    {
                        if (!AutoFocusFast(param, startPoint, out mes, hwindow))
                        {
                            return false;
                        }
                    }
                    break;
                case AutoFocusParam.FocusType.趋势对焦:
                    {
                        if (!AutoFocusTrend(param, startPoint, out mes, hwindow))
                        {
                            return false;
                        }
                    }
                    break;
                default:
                    break;
            }
            return true;
        }



        public bool AutoFocusFast(AutoFocusParam param, double startPoint,out string mes, ViewWindow.HWindow_Final hwindow = null, bool isTest = false)
        {
            mes = "";
            int PointCount = param.PointCount;

            double axisSub = param.AxisSub;
            double axisMoveVel = param.MoveVel;
            double PointIntervalValue = param.PointIntervalValue / 1000;
            double GenerFocusValue = param.GenerFocusValue;
            bool bSaveImage = param.SaveImage;
            string SaveImageDir = param.SaveImageDir;
            int m_nconPointLesserNum = param.CntPointLesser;

            double axisDiffValue = mCard.config.AxisParams[2].AxisDiffValue;

            bool isGetFocusArea = false;
            bool IsInAxis = false;

            HTuple num = new HTuple();
            HObject ho_FocusRegion = new HObject();

            FocusPointCalculator focusCalculator = new FocusPointCalculator();
            try
            {
                if (!LightConfig.SoftTrigger(param.config, out mes))
                {
                    mes += "触发光控失败,请检查光控配置—" + mes;
                    return false;
                }


                double StartPointPosition = startPoint - (PointIntervalValue * PointCount);
                double curPosition = 0;
                for (int i = 0; i < PointCount * 2; i++)
                {
                    curPosition = StartPointPosition + (PointIntervalValue * i);
                    //移动到预设的对焦高度
                    mCard._Card.MoveMultiAxisToAbsolute(new int[] { FocusAxis }, new double[] { curPosition - axisDiffValue }, axisMoveVel);
                    mCard._Card.WaitAxisStop(FocusAxis, 10000);
                    Thread.Sleep((int)param.CameraShotDelay);

                    FocusPoint point = new FocusPoint();

                    if (!CameraWorkOperator.CameraSingleShot(out point.Img, out mes))
                    {
                        mes += "对焦点位取图失败:" + i + mes;
                        return false;
                    }


                    point.SetAxisParam(i, curPosition);

                    //存图
                    int imgindex = 0;
                    if (param.SaveImage)
                    {
                        if (!Directory.Exists(param.SaveImageDir))
                        {
                            Directory.CreateDirectory(param.SaveImageDir);
                        }
                        imgindex++;
                        HOperatorSet.WriteImage(point.Img, "jpg", 0, param.SaveImageDir + "\\" + "上_第" + i + "点" + imgindex + ".jpg");
                    }

                    //显示
                    if (hwindow != null)
                    {
                        HOperatorSet.SetDraw(hwindow.HalconWindow, "margin");
                        hwindow.DispImage(point.Img);
                        hwindow.DispText("往上对焦第" + i.ToString() + "个点位", "image", "blue", 10, 10, 20, "mono", "true", "false", true);

                    }
                    if (!IsInAxis)
                    {
                        PublicFuctionMeth.ImageAutoFocus.GetFocusValue(point.Img, PublicFuctionMeth.AutoFocusType.Sobel, 3, 3, ref point.GlobalFocusValue);
                        if (point.GlobalFocusValue > param.GenerFocusValue)
                        {
                            IsInAxis = true;
                        }
                        else
                        {
                            //显示
                            if (hwindow != null)
                            {
                                hwindow.DispText("轴位置:" + point.AxisLoca + "||全局评价值:" + point.GlobalFocusValue, "image", "blue", 80, 10, 20, "mono", "true", "false", true);
                                i += 5;
                            }
                        }
                    }
                    IsInAxis = true;

                    if (IsInAxis)
                    {
                        if (!isGetFocusArea)
                        {
                            ho_FocusRegion.Dispose();
                            switch (param.mFocusMode)
                            {
                                case AutoFocusParam.FocusMode.全图对焦:
                                    {
                                        HOperatorSet.GetDomain(point.Img, out ho_FocusRegion);
                                        isGetFocusArea = true;
                                    }
                                    break;
                                case AutoFocusParam.FocusMode.中心对焦:
                                    {
                                        HTuple width, height;
                                        HOperatorSet.GetImageSize(point.Img, out width, out height);
                                        HOperatorSet.GenRectangle2(out ho_FocusRegion, height / 2, width / 2, 0, (width / 4), (height / 4));
                                        isGetFocusArea = true;
                                    }
                                    break;
                                case AutoFocusParam.FocusMode.指定区域对焦:
                                    {
                                        if (hwindow != null)
                                        {
                                            hwindow.DispText("确定指定对焦位置中···", "image", "blue", 80, 10, 20, "mono", "true", "false", true);
                                        }

                                        HObject searchArea;
                                        if (!GetModelRegion(param, point.Img, out ho_FocusRegion, out searchArea))
                                        {
                                            if (hwindow != null)
                                            {
                                                hwindow.DispObj(searchArea);
                                            }

                                            continue;
                                        }
                                        else
                                        {
                                            if (hwindow != null)
                                            {
                                                hwindow.DispObj(searchArea);
                                            }
                                            isGetFocusArea = true;
                                        }
                                        searchArea.Dispose();
                                    }
                                    break;
                                default:
                                    break;
                            }
                        }

                        PublicFuctionMeth.ImageAutoFocus.GetFocusValue(point.Img, param.AutoFocusType, 3, 3, ref point.FocusValue, ho_FocusRegion);
                        //显示
                        if (hwindow != null)
                        {
                            HOperatorSet.SetDraw(hwindow.HalconWindow, "margin");
                            hwindow.DispText("轴位置:" + point.AxisLoca + "||评价值:" + point.FocusValue, "image", "blue", 150, 10, 20, "mono", "true", "false", true);
                            hwindow.DispObj(ho_FocusRegion, "red");
                        }
                    }
                    focusCalculator.AddFocusPoint(point, param.GenerFocusValue);
                    if (focusCalculator.JudgeFocusPoint(param.CntPointLesser))
                    {
                        break;
                    }
                }

                FocusPoint bestPoint = focusCalculator.GetBestFocusPoint();
                if (bestPoint != null)
                {
                    bestPoint.AxisLoca -= axisDiffValue;
                    mCard._Card.MoveAxisToAbsolute(2, bestPoint.AxisLoca + axisSub, 200);//移动到聚焦点加上补偿值sunDH
                    mCard._Card.WaitAxisStop(FocusAxis, 30000);//等待z轴定位完成
                    Thread.Sleep(500);
                    Log.Info("Info::对焦后坐标为::" + bestPoint.AxisLoca + "||补偿位置:" + axisSub.ToString() + "||最佳评价值:" + bestPoint.FocusValue.ToString());
                    FocusPosition = bestPoint.AxisLoca;

                    if (hwindow != null)
                    {
                        string mes1 = "";
                        if (!focusCalculator.JudgeFindAxis())
                        {
                            mes += "未找到合适对焦高度！！！";
                            return false;
                        }
                        else
                        {
                            mes1 += "Info::对焦后坐标为::" + bestPoint.AxisLoca + "||补偿位置:" + axisSub.ToString() + "||最佳评价值:" + bestPoint.FocusValue.ToString();
                            if (isTest)
                            {
                                param.StadnardFocusValue = bestPoint.FocusValue;
                                param.GenerFocusValue = param.StadnardFocusValue * 0.6;
                            }
                        }

                        if (CameraWorkOperator.CameraSoftTrigger(param.config, out HObject ho_Image, out mes, true))
                        {
                            Log.Error("最终对焦点位取图失败:");

                        }
                        HOperatorSet.SetDraw(hwindow.HalconWindow, "margin");
                        hwindow.DispImage(ho_Image);
                        hwindow.DispText(mes1, "image", "blue", 10, 10, 20, "mono", "true", "false", true);
                        hwindow.DispObj(ho_FocusRegion, "red");
                        ho_Image.Dispose();
                       
                    }
                }
                else
                {
                    mes += "未获取到最佳的对焦位置,建议设置更多对焦参数,或将重新设置对焦起始高度";
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                mes += "对焦出现异常！！" + ex.Message;
                return false;
            }
            finally
            {
                focusCalculator.DisposeData();
                ho_FocusRegion.Dispose();
                num.Dispose();
            }
        
        }



        public bool AutoFocusTrend(AutoFocusParam param, double startPoint,out string mes, ViewWindow.HWindow_Final hwindow = null, bool isTest = false)
        {
            mes = "";
            int PointCount = param.PointCount;

            double axisSub = param.AxisSub;
            double axisMoveVel = param.MoveVel;
            double PointIntervalValue = param.PointIntervalValue / 1000;
            double axisDiffValue = mCard.config.AxisParams[2].AxisDiffValue;


            HTuple num = new HTuple();
            HObject ho_FocusRegion = new HObject();
            HObject searchRegion = new HObject();
            double StartPointPosition = startPoint - (PointIntervalValue * PointCount);
            List<FocusPoint> points = new List<FocusPoint>();
            for (int i = 0; i < (PointCount * 2); i++)
            {
                points.Add(new FocusPoint() { Index = i, AxisLoca = StartPointPosition + (PointIntervalValue * i) });
            }
            FocusPointCalculator focusCalculator = new FocusPointCalculator();
            try
            {
                if (!LightConfig.SoftTrigger(param.config, out mes))
                {
                    mes += "对焦光控开启失败:" + mes;
                    return false;
                }

                int count = 0;
                int processNum = 5;
                int start = points.Count / 2 - processNum;
                int end = points.Count / 2 + processNum;
                bool isEnd = false;
                do
                {
                    if (count != 0)
                    {
                        int trend = focusCalculator.JudgeTrend();
                        if (trend > 0)
                        {
                            start = end;
                            end += (processNum * 2);
                            if (end > points.Count)
                            {
                                end = points.Count;
                                isEnd = true;
                            }
                        }
                        else
                        {
                            end = start;
                            start -= (processNum * 2);
                            if (start < 0)
                            {
                                start = 0;
                                isEnd = true;
                            }

                        }
                    }
                    for (int i = start; i < end; i++)
                    {
                        //移动到预设的对焦高度
                        mCard._Card.MoveMultiAxisToAbsolute(new int[] { FocusAxis }, new double[] { points[i].AxisLoca - axisDiffValue }, axisMoveVel);
                        mCard._Card.WaitAxisStop(FocusAxis, 10000);
                        Thread.Sleep((int)param.CameraShotDelay);
                        if (!CameraWorkOperator.CameraSingleShot(out points[i].Img, out mes))
                        {
                            mes += "对焦点位取图失败:" + i + mes;
                            return false;
                        }
                        //存图
                        int imgindex = 0;
                        if (param.SaveImage)
                        {
                            if (!Directory.Exists(param.SaveImageDir))
                            {
                                Directory.CreateDirectory(param.SaveImageDir);
                            }
                            imgindex++;
                            HOperatorSet.WriteImage(points[i].Img, "jpg", 0, param.SaveImageDir + "\\" + "第" + i + "点" + imgindex + ".jpg");
                        }
                        //显示
                        if (hwindow != null)
                        {
                            HOperatorSet.SetDraw(hwindow.HalconWindow, "margin");
                            hwindow.DispImage(points[i].Img);
                            hwindow.DispText("对焦第" + i.ToString() + "个点位", "image", "blue", 10, 10, 20, "mono", "true", "false", true);
                        }

                        switch (param.mFocusMode)
                        {
                            case AutoFocusParam.FocusMode.中心对焦:
                                {
                                    HTuple width, height;
                                    HOperatorSet.GetImageSize(points[i].Img, out width, out height);
                                    HOperatorSet.GenRectangle2(out ho_FocusRegion, height / 2, width / 2, 0, (width / 4), (height / 4));
                                }
                                break;
                            default:
                                HOperatorSet.GetDomain(points[i].Img, out ho_FocusRegion);
                                break;
                        }

                        PublicFuctionMeth.ImageAutoFocus.GetFocusValue(points[i].Img, PublicFuctionMeth.AutoFocusType.Sobel, 3, 3, ref points[i].FocusValue, ho_FocusRegion);
                        //显示
                        if (hwindow != null)
                        {
                            hwindow.DispText("轴位置:" + points[i].AxisLoca + "||全局评价值:" + points[i].FocusValue, "image", "blue", 80, 10, 20, "mono", "true", "false", true);
                            hwindow.DispObj(ho_FocusRegion, "red");
                        }
                        focusCalculator.AddFocusPoint(points[i]);
                    }
                    count++;
                } while (!focusCalculator.CheckMaxPoint(out FocusPoint matchPoint)&&!isEnd);

                if (focusCalculator.CheckMaxPoint(out FocusPoint matchPoint1))
                {
                    if (matchPoint1 != null)
                    {
                        if (param.mFocusMode == AutoFocusSystem.AutoFocusParam.FocusMode.指定区域对焦)
                        {
                            ho_FocusRegion.Dispose(); searchRegion.Dispose();
                            if (!GetModelRegion(param, matchPoint1.Img, out ho_FocusRegion, out searchRegion))
                            {
                                mes += "指定区域对焦获取定位结果失败";
                                return false;
                            }
                            else
                            {
                                GetModelRegionFocusz(points, param, focusCalculator, ho_FocusRegion, out mes, out matchPoint1, hwindow);
                            }

                        }


                        matchPoint1.AxisLoca -= axisDiffValue;
                        mCard._Card.MoveAxisToAbsolute(2, matchPoint1.AxisLoca + axisSub, 200);//移动到聚焦点加上补偿值sunDH
                        mCard._Card.WaitAxisStop(FocusAxis, 30000);//等待z轴定位完成
                        Thread.Sleep(100);
                        Log.Info("Info::对焦后坐标为::" + matchPoint1.AxisLoca + "||补偿位置:" + axisSub.ToString() + "||最佳评价值:" + matchPoint1.FocusValue.ToString());
                        FocusPosition = matchPoint1.AxisLoca;

                        if (hwindow != null)
                        {
                            string mes1 = "";

                            mes1 += "Info::对焦后坐标为::" + matchPoint1.AxisLoca + "||补偿位置:" + axisSub.ToString() + "||最佳评价值:" + matchPoint1.FocusValue.ToString();
                            if (isTest)
                            {
                                param.StadnardFocusValue = matchPoint1.FocusValue;
                                param.GenerFocusValue = param.StadnardFocusValue * 0.6;
                            }


                            if (!CameraWorkOperator.CameraSoftTrigger(param.config, out HObject ho_Image, out mes, true))
                            {
                                mes += "最终对焦点位取图失败:";
                                return false;

                            }
                            HOperatorSet.SetDraw(hwindow.HalconWindow, "margin");
                            hwindow.DispImage(ho_Image);
                            hwindow.DispText(mes1, "image", "blue", 10, 10, 20, "mono", "true", "false", true);
                            hwindow.DispObj(ho_FocusRegion, "red");
                            ho_Image.Dispose();
                        }
                    }
                    else
                    {
                        mes += "未获取到最佳的对焦位置,建议设置更多对焦参数,或将重新设置对焦起始高度";
                        return false;
                    }
                }
                else
                {
                    mes += "未获取到最佳的对焦位置,建议设置更多对焦参数,或将重新设置对焦起始高度";
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                mes += "对焦出现异常！！" + ex.Message;
                return false;
            }
            finally
            {
                focusCalculator.DisposeData();
                ho_FocusRegion.Dispose();
                num.Dispose();
            }
        
          
        }

        //获取匹配区域
        private bool GetModelRegion(AutoFocusParam param, HObject img, out HObject Region, out HObject serachRegion)
        {
            HOperatorSet.GenEmptyObj(out Region);
            HOperatorSet.GenEmptyObj(out serachRegion);
            if (img == null && img.IsInitialized() == false)
                return false;
            try
            {
                InspectionSystem.MatchMeths.MatchResult matchResult = new InspectionSystem.MatchMeths.MatchResult();
                InspectionSystem.MatchMeths.MatchRunStatus state = param.matchMeth.StartMatchOutAffineRegion(img, ref matchResult, "All", out Region);
                param.matchMeth.ShowMatchSearchArea(out serachRegion);
                if (state != InspectionSystem.MatchMeths.MatchRunStatus.定位正常)
                {
                    return false;
                }
                matchResult.DisposeData();
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }
        private bool GetModelRegionFocusz(List<FocusPoint> oriPoints , AutoFocusParam param, FocusPointCalculator focusCalculator, HObject focusRegion, out string mes,out FocusPoint bestMatchPoint, ViewWindow.HWindow_Final hwindow = null)
        {
            mes = "";
            bestMatchPoint = null;
            double axisMoveVel = param.MoveVel;
            double axisDiffValue = mCard.config.AxisParams[2].AxisDiffValue;
            focusCalculator.CheckMaxPoint(out FocusPoint matchPoint);

            foreach (FocusPoint item in oriPoints)
            {
                item.InitValue();
            }

          
            FocusPointCalculator focusCalculator1 = new FocusPointCalculator(focusCalculator.a_FocusPoint.Length);
            if (matchPoint != null)
            {
                int count = 0;
                int processNum = 5;
                int start = matchPoint.Index - processNum;
                int end = matchPoint.Index + processNum;

                do
                {
                    if (count != 0)
                    {
                        int trend = focusCalculator1.JudgeTrend();
                        if (trend > 0)
                        {
                            start = end;
                            end += (processNum * 2);
                            if (end > oriPoints.Count)
                            {
                                end = oriPoints.Count;
                            }
                        }
                        else
                        {
                            end = start;
                            start -= (processNum * 2);
                            if (start < 0)
                            {
                                start = 0;
                            }

                        }
                    }
                    for (int i = start; i < end; i++)
                    {
                        //移动到预设的对焦高度
                        mCard._Card.MoveMultiAxisToAbsolute(new int[] { FocusAxis }, new double[] { oriPoints[i].AxisLoca - axisDiffValue }, axisMoveVel);
                        mCard._Card.WaitAxisStop(FocusAxis, 10000);
                        Thread.Sleep((int)param.CameraShotDelay);
                        if (oriPoints[i].Img == null)
                        {
                            if (!CameraWorkOperator.CameraSingleShot(out oriPoints[i].Img, out mes))
                            {
                                Log.Error("对焦点位取图失败:" + i);
                                continue;
                            }
                            //存图
                            int imgindex = 0;
                            if (param.SaveImage)
                            {
                                if (!Directory.Exists(param.SaveImageDir))
                                {
                                    Directory.CreateDirectory(param.SaveImageDir);
                                }
                                imgindex++;
                                HOperatorSet.WriteImage(oriPoints[i].Img, "jpg", 0, param.SaveImageDir + "\\" + "第" + i + "点" + imgindex + ".jpg");
                            }
                            //显示
                            if (hwindow != null)
                            {
                                HOperatorSet.SetDraw(hwindow.HalconWindow, "margin");
                                hwindow.DispImage(oriPoints[i].Img);
                                hwindow.DispText("对焦第" + i.ToString() + "个点位", "image", "blue", 10, 10, 20, "mono", "true", "false", true);
                            }
                        }

                        PublicFuctionMeth.ImageAutoFocus.GetFocusValue(oriPoints[i].Img, param.AutoFocusType, 3, 3, ref oriPoints[i].FocusValue, focusRegion);
                        //显示
                        if (hwindow != null)
                        {
                            HOperatorSet.SetDraw(hwindow.HalconWindow, "margin");
                            hwindow.DispText("轴位置:" + oriPoints[i].AxisLoca + "||评价值:" + oriPoints[i].FocusValue, "image", "blue", 150, 10, 20, "mono", "true", "false", true);
                            hwindow.DispObj(focusRegion, "red");
                        }
                        focusCalculator1.AddFocusPoint(oriPoints[i]);
                    }
                    count++;
                } while (!focusCalculator1.CheckMaxPoint(out bestMatchPoint));

            }

            focusCalculator1.DisposeData();
            return true;
        }
    }
}
