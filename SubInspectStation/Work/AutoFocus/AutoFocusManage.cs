using HalconDotNet;
using PublicFuctionMeth;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using OPTC;

namespace SubInspectStation.Work.AutoFocus
{
    public class AutoFocusManage
    {
        public AutoFocusManage(OPTController lightConfig, MotionCard.MotionCardDevice mCard, CameraFactory.CameraBase FocusCamera)
        {
            this.lightConfig = lightConfig;
            this.mCard = mCard;
            this.FocusCamera = FocusCamera;
        }
        OPTController lightConfig;
        MotionCard.MotionCardDevice mCard;
        CameraFactory.CameraBase FocusCamera;
   
       
        //获取全图中心位置区域
        private bool GetImageCenterRegion(HObject img, out HObject Region)
        {
            HOperatorSet.GenEmptyObj(out Region);
            if (img == null && img.IsInitialized() == false)
                return false;
            try
            {
                HTuple hv_Width, hv_Height;
                HOperatorSet.GetImageSize(img, out hv_Width, out hv_Height);
                HTuple hv_CenterRow, hv_CenterCol;
                hv_CenterRow = hv_Height / 2;
                hv_CenterCol = hv_Width / 2;
                HTuple hv_Row1, hv_Col1, hv_Row2, hv_Col2;
                hv_Row1 = hv_CenterRow - 250;
                hv_Col1 = hv_CenterCol - 250;
                hv_Row2 = hv_CenterRow + 250;
                hv_Col2 = hv_CenterCol + 250;
                if (hv_Row1 >= hv_Row2 || hv_Col1 >= hv_Col2)
                {
                    Region.Dispose();
                    HOperatorSet.GenRectangle1(out Region, 0, 0, hv_Height - 1, hv_Width - 1);
                    return false;
                }

                if (hv_Row1 < 0)
                    hv_Row1 = 0;
                if (hv_Col1 < 0)
                    hv_Col1 = 0;
                if (hv_Row2 >= hv_Height)
                    hv_Row2 = hv_Height - 1;
                if (hv_Col2 >= hv_Width)
                    hv_Col2 = hv_Width - 1;
                Region.Dispose();
                HOperatorSet.GenRectangle1(out Region, hv_Row1, hv_Col1, hv_Row2, hv_Col2);
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }
        //获取全图区域
        private bool GetImageRegion(HObject img, out HObject Region)
        {
            HOperatorSet.GenEmptyObj(out Region);
            if (img == null)
            {
                return false;
            }
            try
            {
                Region.Dispose();
                HOperatorSet.GetDomain(img, out Region);
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }

        public double AutoFocus(double startPoint, CameraFocusParam FocusParam, Work.MatchModel.CModelParam m_modelParam, HWindow hwindow = null, int imgIndex = 0)
        {
            if (FocusParam.IsUseAutoFocus == false)
                return 0;

            int CameraID = FocusParam.CameraID;
            int AxisID = FocusParam.AxisID;
            int PointCount = FocusParam.PointCount;
            int LightTime = FocusParam.LightTime;
            double StartPointPosition = startPoint;
            double PointIntervalValue = FocusParam.PointIntervalValue;
            PublicFuctionMeth.AutoFocusType autoFocusType = FocusParam.AutoFocusType;
            bool bSaveImage = FocusParam.SaveImage;
            string SaveImageDir = FocusParam.SaveImageDir;


            //单方向清晰度连续变小计数

            int m_nCntPointLesser = 0;
            //单方向清晰度变小容许点,（清晰度连续变小转向的数量[清晰度变小说明远离聚焦点]）

            const int m_nconPointLesserNum = 2;

            bool isSuccessFindModel = false;

            bool isExistFocusRegion = false;


            HTuple w = new HTuple(), h = new HTuple(), num = new HTuple();
            HObject ho_Image = new HObject();
            HObject ho_FocusRegion = new HObject();

            double FocusValue = 0;
            double FocusValueMax = 0;
            int FocusIndex = 0;
            double BestZAixLoca = StartPointPosition;

            int axisMoveVel = 20;

            if (lightConfig.ResSeq())
            {
                Log.Error("光控重置异常");
            }

            bool isModelFirst = false;

            try
            {
                //如果开启模板定位,则需要遍历两次，第一次找模板，第二次聚焦
                int nLoopNum = 1;
                if (FocusParam.UseMode == 2)
                {
                    nLoopNum = 2;
                }
                //外圈循环，如果使用了匹配模式就需要遍历两次，保证找到模板
                for (int m = 0; m < nLoopNum; m++)
                {
                    if (m == 0 && FocusParam.UseMode == 2)
                        isModelFirst = true;
                    else
                        isModelFirst = false;
                    //移动到预设的对焦高度
                    mCard._Card.MoveMultiAxisToAbsolute(new int[] { AxisID }, new double[] { StartPointPosition }, axisMoveVel);
                    mCard._Card.WaitAxisStop(AxisID, 10000);
                    for (int i = 1; i < PointCount + 1; i++)
                    {
                        mCard._Card.MoveAxisToReletive(AxisID, PointIntervalValue, axisMoveVel);
                        mCard._Card.WaitAxisStop(AxisID, 5000);

                        ho_Image.Dispose();
                        if (!GetImage(out ho_Image, LightTime))
                        {
                            //读取失败,对焦走下一个点位
                            continue;
                        }
                        num.Dispose();
                        HOperatorSet.CountObj(ho_Image, out num);
                        if (num == 0)
                        {
                            //图片数量为0,对焦走下一个点位
                            continue;
                        }

                        //获取聚焦区域位置
                        if (isExistFocusRegion == false)//判断是否已经获取对焦区域,如果已经获取则不再进去获取区域
                        {
                            if (FocusParam.UseMode == 2)
                            {
                                if (isSuccessFindModel == false)
                                {
                                    ho_FocusRegion.Dispose();
                                    isSuccessFindModel = m_modelParam.GetModelRegion(ho_Image, out ho_FocusRegion);
                                    if (isSuccessFindModel == true)
                                    {
                                        //找到模板，则跳出当前对焦流程，以模板位置为区域和起点,重新进行对位
                                        double positionValue = StartPointPosition;
                                        mCard._Card.GetAxisPosition(AxisID, ref positionValue);
                                        StartPointPosition = positionValue;
                                        isExistFocusRegion = true;
                                        //更换区域需要重置清晰度
                                        FocusValueMax = 0;
                                        break;
                                    }
                                    else
                                    {
                                        ho_FocusRegion.Dispose();
                                        GetImageCenterRegion(ho_Image, out ho_FocusRegion);
                                    }
                                }
                            }
                            else if (FocusParam.UseMode == 1)
                            {
                                ho_FocusRegion.Dispose();
                                isExistFocusRegion = GetImageCenterRegion(ho_Image, out ho_FocusRegion);//图像中心对焦
                            }
                            else
                            {
                                ho_FocusRegion.Dispose();
                                isExistFocusRegion = GetImageRegion(ho_Image, out ho_FocusRegion);//全图对焦
                            }
                        }
                        ImageAutoFocus.GetFocusValue(ho_Image, ho_FocusRegion, autoFocusType, 3, 3, ref FocusValue);//获取当前区域的焦点值
                        //显示
                        if (hwindow != null)
                        {
                            if (hwindow.IsInitialized() == true)
                            {
                                HOperatorSet.SetDraw(hwindow, "margin");
                                w.Dispose(); h.Dispose();
                                HOperatorSet.GetImageSize(ho_Image, out w, out h);
                                HOperatorSet.SetPart(hwindow, 0, 0, h, w);
                                HOperatorSet.DispImage(ho_Image, hwindow);
                                HOperatorSet.SetColor(hwindow, "blue");
                                HOperatorSet.SetTposition(hwindow, 10, 10);
                                HOperatorSet.WriteString(hwindow, "往上对焦第" + i.ToString() + "个点位");
                                HOperatorSet.DispObj(ho_FocusRegion, hwindow);
                            }
                        }
                        if (FocusValueMax < FocusValue)
                        {
                            FocusValueMax = FocusValue;
                            FocusIndex = i;
                            BestZAixLoca = StartPointPosition + (i * PointIntervalValue);
                            m_nCntPointLesser = 0;
                        }
                        else
                        {
                            m_nCntPointLesser++;
                        }
                        //存图
                        int imgindex = 0;
                        if (FocusParam.SaveImage)
                        {
                            if (!Directory.Exists(FocusParam.SaveImageDir))
                            {
                                Directory.CreateDirectory(FocusParam.SaveImageDir);
                            }
                            imgindex++;
                            HOperatorSet.WriteImage(ho_Image, "jpg", 0, FocusParam.SaveImageDir + "\\" + "上_第" + i + "点" + imgindex + ".jpg");
                        }

                        //如果连续点位清晰度变小，则跳出循环
                        if (m_nCntPointLesser >= m_nconPointLesserNum && isModelFirst != true)
                        {
                            m_nCntPointLesser = 0;
                            break;
                        }
                    }
                    //开始向下对焦
                    m_nCntPointLesser = 0;
                    //HW.Instance.lightConfig.ResSeq();
                    mCard._Card.MoveAxisToAbsolute(AxisID, StartPointPosition, axisMoveVel);//回到开始位置
                    mCard._Card.WaitAxisStop(AxisID, 5000);
                    for (int i = 1; i < PointCount + 1; i++)
                    {
                        mCard._Card.MoveAxisToReletive(AxisID, -1 * PointIntervalValue, axisMoveVel);
                        mCard._Card.WaitAxisStop(AxisID, 5000);

                        ho_Image.Dispose();
                        if (!GetImage(out ho_Image, LightTime))
                        {
                            continue;
                        }
                        num.Dispose();
                        HOperatorSet.CountObj(ho_Image, out num);
                        if (num == 0)
                        {
                            continue;
                        }
                        //获取聚焦区域位置
                        if (isExistFocusRegion == false)
                        {
                            if (FocusParam.UseMode == 2)//使用模板
                            {
                                if (isSuccessFindModel == false)
                                {
                                    ho_FocusRegion.Dispose();
                                    isSuccessFindModel = m_modelParam.GetModelRegion(ho_Image, out ho_FocusRegion);
                                    if (isSuccessFindModel == true)
                                    {
                                        //找到模板，则跳出当前对焦流程，以模板位置为区域和起点,重新进行对位
                                        double positionValue = StartPointPosition;
                                        mCard._Card.GetAxisPosition(AxisID, ref positionValue);
                                        StartPointPosition = positionValue;
                                        isExistFocusRegion = true;
                                        //更换区域需要重置清晰度
                                        FocusValueMax = 0;
                                        break;
                                    }
                                    else
                                    {
                                        ho_FocusRegion.Dispose();
                                        GetImageCenterRegion(ho_Image, out ho_FocusRegion);
                                    }
                                }
                            }
                            else if (FocusParam.UseMode == 1)
                            {
                                ho_FocusRegion.Dispose();
                                isExistFocusRegion = GetImageCenterRegion(ho_Image, out ho_FocusRegion);
                            }
                            else
                            {
                                ho_FocusRegion.Dispose();
                                isExistFocusRegion = GetImageRegion(ho_Image, out ho_FocusRegion);
                            }
                        }
                        ImageAutoFocus.GetFocusValue(ho_Image, ho_FocusRegion, autoFocusType, 3, 3, ref FocusValue);

                        if (hwindow != null)
                        {
                            if (hwindow.IsInitialized() == true)
                            {
                                w.Dispose(); h.Dispose();
                                HOperatorSet.GetImageSize(ho_Image, out w, out h);
                                HOperatorSet.SetPart(hwindow, 0, 0, h, w);
                                HOperatorSet.DispImage(ho_Image, hwindow);
                                HOperatorSet.SetColor(hwindow, "blue");
                                HOperatorSet.SetTposition(hwindow, 10, 10);
                                HOperatorSet.WriteString(hwindow, "往下对焦第" + i.ToString() + "个点位");
                                HOperatorSet.DispObj(ho_FocusRegion, hwindow);
                            }
                        }

                        if (FocusValueMax < FocusValue)
                        {
                            FocusValueMax = FocusValue;
                            FocusIndex = i;
                            BestZAixLoca = StartPointPosition - (i * PointIntervalValue);
                        }
                        else
                        {
                            m_nCntPointLesser++;//记录焦点变小的点数
                        }
                        //存图
                        int imgindex = 0;
                        if (FocusParam.SaveImage)
                        {
                            if (!Directory.Exists(FocusParam.SaveImageDir))
                            {
                                Directory.CreateDirectory(FocusParam.SaveImageDir);
                            }

                            imgindex++;
                            HOperatorSet.WriteImage(ho_Image, "jpg", 0, FocusParam.SaveImageDir + "\\" + "下_第" + i + "点" + imgindex + ".jpg");

                        }

                        //如果连续点位清晰度变小，则跳出循环
                        if (m_nCntPointLesser >= m_nconPointLesserNum && isModelFirst != true)
                        {
                            m_nCntPointLesser = 0;
                            break;
                        }
                    }
                }

                mCard._Card.MoveAxisToAbsolute(AxisID, BestZAixLoca, 100);//移动到聚焦点
                mCard._Card.WaitAxisStop(AxisID, 3000);//等待z轴定位完成
                Log.Info("Info::对焦后坐标为::" + BestZAixLoca);
                ho_Image.Dispose();
                GetImage(out ho_Image, LightTime);
                if (hwindow != null)
                {
                    if (hwindow.IsInitialized() == true)
                    {
                        w.Dispose(); h.Dispose();
                        HOperatorSet.GetImageSize(ho_Image, out w, out h);
                        HOperatorSet.SetPart(hwindow, 0, 0, h, w);
                        HOperatorSet.DispImage(ho_Image, hwindow);
                        HOperatorSet.SetColor(hwindow, "green");
                        HOperatorSet.SetTposition(hwindow, 100, 100);
                        HOperatorSet.WriteString(hwindow, "对焦后位置:" + BestZAixLoca.ToString());
                    }
                }

                ho_Image.Dispose();
                ho_FocusRegion.Dispose();
                w.Dispose();
                h.Dispose();
                num.Dispose();

                return BestZAixLoca;
            }
            catch (Exception ex)
            {
               
                Log.Error("Error::对焦异常" + ex.ToString());
                return 0;
            }
        }

        public bool GetImage(out HObject img, int lightTime = 1)
        {
            img = new HObject();
            try
            {
                //判断相机是否为
                CameraFactory.CameraTriggerMode camTriggerModel = CameraFactory.CameraTriggerMode.ExternalTrigger;
                double dCamTriggerModel = 0;
                FocusCamera.GetProperty(CameraFactory.CameraProperty.TriggerMode, ref dCamTriggerModel, ref camTriggerModel);
                if (camTriggerModel != CameraFactory.CameraTriggerMode.SoftTrigger)
                {
                    FocusCamera.SetProperty(CameraFactory.CameraProperty.TriggerMode, dCamTriggerModel, CameraFactory.CameraTriggerMode.SoftTrigger);
                }
                List<LightGroupParam> lightGroupParams = lightConfig.lightGroupParams;

                lightConfig.SoftTrigger(OPTC.LightGroupType.量测, lightGroupParams, lightTime);//触发第一道光控

                CameraFactory.ImageStruct ImageData = new CameraFactory.ImageStruct();

                for (int i = 0; i < 3; i++)
                {
                    ImageData = FocusCamera.TakePhoto();
                    if (ImageData.DataLength > 0)
                    {
                        break;
                    }
                }

                string errMsg = string.Empty;
                bool bret = ImageConvertCenter.ImageConvertHelper.Instance.CameraImageConvert(FocusCamera.config.CameraIndex, ImageData, out img, out errMsg);
                if (bret != true)
                {
                    Log.Error(errMsg);
                }
                lightConfig.TurnOffAll();
                return true;

            }
            catch (Exception ex)
            {
                Log.Error("MeasureAuto::取图异常");
                Log.Exception(ex);
                return false;
            }

        }
    }

}
