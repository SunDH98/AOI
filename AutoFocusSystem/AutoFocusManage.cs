using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using HalconDotNet;
using System.Drawing;
using System.Xml.Serialization;
using MotionCard;
using OPTC;
using CameraFactory;

/// <summary>
/// 自动对焦流程
/// 1.如果不启动匹配，则选择全图对焦或者图像中心对焦
/// 2.如果启动匹配，则先先进行移动，找到匹配点,如果走完还不能找到匹配点，则使用中心位置对焦参数完成对焦
/// 3.对焦完整流程,①先去到设置的起始点位,(起始点位应该根据上次对焦完成位置进行更新)
/// 4.②先向上/下走点位，记录清晰度最大值，(如果同一个方向连续多个点位清晰度变小，则跳出)并记录位置，如果进行匹配，则在匹配上位置后更新起始位置重进行对焦
/// 5.③向下/上走点位,记录清晰度最大值(如果同一个方向连续多个点位清晰度变小，则跳出)
/// 6.④清晰度最大值则为聚焦点,走到聚焦点，完成对焦
/// </summary>
namespace AutoFocusSystem
{
    public class AutoFocusManage
    {
        public AutoFocusManage(MotionCardDevice card,int focusAxis,OPTController lightControl,CameraBase camera)
        {
            mCard = card;
            LightConfig = lightControl;
            CameraObj = camera;
            FocusAxis = focusAxis;
        }

        #region 硬件对象
        public MotionCardDevice mCard { set; get; } = new MotionCardDevice();

        public OPTController LightConfig = new OPTController();

        int FocusAxis;

        public CameraBase CameraObj = null;

        public AutoFocusParam autoFocusParam;
        #endregion


        /// <summary>
        /// 用于记录上一次的对焦距离
        /// </summary>
        [XmlIgnore]
        public double FocusPosition = 0;

        public void UpdateRecipeParamm(AutoFocusParam focusParam)
        {
            autoFocusParam = focusParam;
        }

        //获取匹配区域
        private bool GetModelRegion(AutoFocusParam param, HObject img, out HObject Region,out HObject serachRegion)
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
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }
        //获取全图中心位置区域


        object obj = new object();
        public void AutoFocus(AutoFocusParam param, double startPoint, ViewWindow.HWindow_Final hwindow = null,bool isTest=false)
        {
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

            string mes;
            if (!LightConfig.SoftTrigger(param.config, out mes))
            {
                Log.Error("触发光控失败,请检查光控配置—" + mes);
                return;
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

                FocusPoint point;
                if (!GetImage(out point))
                {
                    Log.Error("对焦点位取图失败:" + i);
                    continue;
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
                            i+=5;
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
                                    HOperatorSet.GenRectangle2(out ho_FocusRegion, height / 2, width / 2, 0, (width/4), (height/4));
                                    isGetFocusArea = true;
                                }
                                break;
                            case AutoFocusParam.FocusMode.指定区域对焦:
                                {
                                    if (hwindow!=null)
                                    {
                                        hwindow.DispText("确定指定对焦位置中···", "image", "blue", 80, 10, 20, "mono", "true", "false", true);
                                    }
                                  
                                    HObject searchArea;
                                    if (!GetModelRegion(param, point.Img, out ho_FocusRegion,out searchArea))
                                    {
                                        if (hwindow!=null)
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
                focusCalculator.AddFocusPoint(point,param.GenerFocusValue);
                if (focusCalculator.JudgeFocusPoint(param.CntPointLesser))
                {
                    break;
                }
            }
           
            FocusPoint bestPoint = focusCalculator.GetBestFocusPoint();
            if (bestPoint!=null)
            {
                bestPoint.AxisLoca -= axisDiffValue;
                mCard._Card.MoveAxisToAbsolute(2, bestPoint.AxisLoca+ axisSub, 200);//移动到聚焦点加上补偿值sunDH
                mCard._Card.WaitAxisStop(FocusAxis, 30000);//等待z轴定位完成
                Thread.Sleep(500);
                Log.Info("Info::对焦后坐标为::" + bestPoint.AxisLoca + "||补偿位置:" + axisSub.ToString() + "||最佳评价值:" + bestPoint.FocusValue.ToString());
                FocusPosition = bestPoint.AxisLoca;

                if (hwindow != null)
                {
                    string mes1 = "";
                    if (!focusCalculator.JudgeFindAxis())
                    {
                        mes1 += "未找到合适对焦高度！！！";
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
                    HObject ho_Image = GetImage();
                    HOperatorSet.SetDraw(hwindow.HalconWindow, "margin");
                    hwindow.DispImage(ho_Image);
                    hwindow.DispText(mes1, "image", "blue", 10, 10, 20, "mono", "true", "false", true);
                    hwindow.DispObj(ho_FocusRegion, "red");
                    ho_Image.Dispose();
                }
            }
            else
            {
                Log.Debug("未获取到最佳的对焦位置,建议设置更多对焦参数,或将重新设置对焦起始高度");
            }
            focusCalculator.DisposeData();
            ho_FocusRegion.Dispose();
            num.Dispose();
        }


        public void CloseLight()
        {
            LightConfig.TurnOffAll();
        }
        public HObject GetImage()
        {
            HObject img = null;
            try
            {
                //判断相机是否为
                CameraFactory.CameraTriggerMode camTriggerModel = CameraFactory.CameraTriggerMode.ExternalTrigger;
                double dCamTriggerModel = 0;
                CameraObj.GetProperty(CameraFactory.CameraProperty.TriggerMode, ref dCamTriggerModel, ref camTriggerModel);
                if (camTriggerModel != CameraFactory.CameraTriggerMode.SoftTrigger)
                {
                    CameraObj.SetProperty(CameraFactory.CameraProperty.TriggerMode, dCamTriggerModel, CameraFactory.CameraTriggerMode.SoftTrigger);
                }
                CameraFactory.ImageStruct ImageData = new CameraFactory.ImageStruct();
                if (CameraObj != null)
                {
                    for (int i = 0; i < 3; i++)
                    {
                        ImageData = CameraObj.TakePhoto();
                        if (ImageData.DataLength > 0)
                        {
                            break;
                        }
                    }
                }
                string errMsg = string.Empty;
                bool bret = ImageConvertCenter.ImageConvertHelper.Instance.CameraImageConvert(CameraObj.config.CameraIndex, ImageData, out img, out errMsg);
                if (bret != true)
                {
                    Log.Error(errMsg);
                }

            }
            catch (Exception ex)
            {
                Log.Error("自动对焦::取图异常" + ex.Message);
                Log.Exception(ex);
            }
            return img;
        }

        public bool GetImage(out FocusPoint point)
        {
            point = new FocusPoint();
            try
            {
                //判断相机是否为
                CameraFactory.CameraTriggerMode camTriggerModel = CameraFactory.CameraTriggerMode.ExternalTrigger;
                double dCamTriggerModel = 0;
                CameraObj.GetProperty(CameraFactory.CameraProperty.TriggerMode, ref dCamTriggerModel, ref camTriggerModel);
                if (camTriggerModel != CameraFactory.CameraTriggerMode.SoftTrigger)
                {
                    CameraObj.SetProperty(CameraFactory.CameraProperty.TriggerMode, dCamTriggerModel, CameraFactory.CameraTriggerMode.SoftTrigger);
                }
                CameraFactory.ImageStruct ImageData = new CameraFactory.ImageStruct();
                if (CameraObj != null)
                {
                    for (int i = 0; i < 3; i++)
                    {
                        ImageData = CameraObj.TakePhoto();
                        if (ImageData.DataLength > 0)
                        {
                            break;
                        }
                    }
                }
                string errMsg = string.Empty;
                bool bret = ImageConvertCenter.ImageConvertHelper.Instance.CameraImageConvert(CameraObj.config.CameraIndex, ImageData, out point.Img, out errMsg);
                if (bret != true)
                {
                    Log.Error("自动对焦图像转码失败" + errMsg);
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                Log.Error("自动对焦::取图异常" + ex.Message);
                Log.Exception(ex);
                return false;
            }
            
        }

  
    }


    public class FocusPointCalculator
    {
        public FocusPointCalculator() { }
        public FocusPointCalculator(int count)
        {
            a_FocusPoint = new FocusPoint[count];
        }
        public List<FocusPoint> FocusPoint = new List<FocusPoint>();

        bool IsFindAxis = false;

        int m_nCntPointLesser = 0;

        double maxFocusValue = 0;


        FocusPoint bestFocusPoint = null;

        #region 快速模式
        public void AddFocusPoint(FocusPoint point, double generValue)
        {
            if (point.FocusValue > generValue)
            {
                if (maxFocusValue < point.FocusValue)
                {
                    maxFocusValue = point.FocusValue;
                    bestFocusPoint = point;
                    m_nCntPointLesser = 0;
                }
                else
                {
                    m_nCntPointLesser++;
                }
                FocusPoint.Add(point);
            }
        }
        public bool JudgeFocusPoint(int lessNum)
        {
            if (m_nCntPointLesser > lessNum)
            {
                IsFindAxis = true;
                return true;
            }
            else
            {
                return false;
            }
        }
        public bool JudgeFindAxis()
        {
            return IsFindAxis;
        }
        #endregion

        #region 全局模式
        public FocusPoint[] a_FocusPoint = new FocusPoint[300];

        public void AddFocusPoint(FocusPoint point)
        {
            a_FocusPoint[point.Index] = point;
        }



        #endregion

        public FocusPoint GetBestFocusPoint()
        {
            return bestFocusPoint;
        }
        /// <summary>
        /// 查找极值点（峰值和谷底）
        /// </summary>
        public bool CheckExtremaPoint(double threshold, out FocusPoint focusPoint)
        {
            focusPoint = null;
            for (int i = 1; i < FocusPoint.Count - 1; i++)
            {
                double prevY = FocusPoint[i - 1].FocusValue;
                double currY = FocusPoint[i].FocusValue;
                double nextY = FocusPoint[i + 1].FocusValue;
                // 检测峰值
                if (currY > prevY && currY > nextY &&
                    Math.Abs(currY - prevY) > threshold &&
                    Math.Abs(currY - nextY) > threshold)
                {
                    FocusPoint[i].ExtraPoint = true;
                }
            }
            IEnumerable<FocusPoint> extraPionts = FocusPoint.Where(s => s.ExtraPoint);
            if (extraPionts.Count() > 0)
            {
                if (extraPionts.Count() == 1)
                {
                    focusPoint = extraPionts.First();
                }
                else
                {
                    focusPoint = extraPionts.OrderByDescending(s => s.FocusValue).First();
                }
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool CheckMaxPoint(out FocusPoint bestPoint)
        {

            IEnumerable<FocusPoint> points = a_FocusPoint.Where(s=>s!=null);

            bestPoint = points.OrderByDescending(s => s.FocusValue).First();
            
            if (bestPoint != null)
            {
                int index = points.ToList().IndexOf(bestPoint);

                if (index > 5 && index < points.Count() - 5)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        public void InitAllValue()
        {
            foreach (FocusPoint item in FocusPoint)
            {
                item.InitValue();
                
            }
        }

        public int JudgeTrend()
        {
            // 计算首尾点斜率
            double firstY = a_FocusPoint.Where(s => s != null).First().FocusValue;
            double lastY = a_FocusPoint.Where(s => s != null).Last().FocusValue;


            return firstY < lastY ? 1 : -1;
        }
        public void DisposeData()
        {
            foreach (FocusPoint item in FocusPoint)
            {
                item.Dispose();
            }
            FocusPoint.Clear();
            bestFocusPoint = null;
        }
    }
    public class FocusPoint
    {
        public HObject Img;
        public int Index;
        public double AxisLoca;
        public double FocusValue;
        public double GlobalFocusValue;
        //极值点
        public bool ExtraPoint = false;
        public void SetAxisParam(int index,double axisLoca)
        {
            Index = index;
            AxisLoca = axisLoca;
        }
        public void SetFocusValue(double value)
        {
            FocusValue = value;
        }
        public void InitValue()
        {
            FocusValue = 0;
        }
        public void Dispose()
        {
            Img?.Dispose();
        }
    }
}
