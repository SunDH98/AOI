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
using D_AOISystem.Function.CreateModel;
/// <summary>
/// 自动对焦流程
/// 1.如果不启动匹配，则选择全图对焦或者图像中心对焦
/// 2.如果启动匹配，则先先进行移动，找到匹配点,如果走完还不能找到匹配点，则使用中心位置对焦参数完成对焦
/// 3.对焦完整流程,①先去到设置的起始点位,(起始点位应该根据上次对焦完成位置进行更新)
/// 4.②先向上/下走点位，记录清晰度最大值，(如果同一个方向连续多个点位清晰度变小，则跳出)并记录位置，如果进行匹配，则在匹配上位置后更新起始位置重进行对焦
/// 5.③向下/上走点位,记录清晰度最大值(如果同一个方向连续多个点位清晰度变小，则跳出)
/// 6.④清晰度最大值则为聚焦点,走到聚焦点，完成对焦
/// </summary>
namespace D_AOISystem
{
    public class MeasureAutoFocusManage
    {
        public MeasureAutoFocusManage() 
        {
           
        }
        public MeasureAutoFocusManage(double startPoint)
        {
            FocusParam.StartPointPosition = startPoint;
        }
        public FocusParamMeasure FocusParam = new FocusParamMeasure ();

        [XmlIgnore]
        public CModelManage m_ModelManage = new CModelManage ();

        //单方向清晰度连续变小计数
        [XmlIgnore]
        int m_nCntPointLesser = 0;
        //单方向清晰度变小容许点,（清晰度连续变小转向的数量[清晰度变小说明远离聚焦点]）
        [XmlIgnore]
        int m_nconPointLesserNum = 2;
        [XmlIgnore]
        bool isSuccessFindModel = false;
        [XmlIgnore]
        public static double FocusPosition = 0;
        [XmlIgnore]
        RecipeLibrary.RecipeData m_recipedata = null;

        //获取匹配区域
        private bool GetModelRegion(HObject img, out HObject Region)
        {
            HOperatorSet.GenEmptyObj(out Region);
            if (img == null && img.IsInitialized() == false)
                return false;
            try
            {
                HTuple rows, cols, phis, scores;
                bool bret = m_ModelManage.FindModel(img, out rows, out cols, out phis, out scores);
                List<HObject> list_Region;
                if (bret != true && rows.Length <= 0)
                {
                    m_ModelManage.GetPreInstallRegion(out list_Region);
                    if (list_Region.Count > 0)
                        Region = list_Region[0];
                    return false;
                }
                HObject ho_Region;

                m_ModelManage.GetPreInstallRegion(out list_Region);
                if (list_Region.Count > 0)
                    ho_Region = list_Region[0];
                else
                    m_ModelManage.GetModelRegion(out ho_Region);

                if (ho_Region != null && ho_Region.IsInitialized() == true)
                {
                    HTuple hv_Hom2dMatric;
                    HObject AffineRegion;
                    m_ModelManage.GenHomMatrix(rows[0], cols[0], phis[0], out hv_Hom2dMatric);
                    HOperatorSet.AffineTransRegion(ho_Region, out AffineRegion, hv_Hom2dMatric, "nearest_neighbor");
                    Region = AffineRegion;
                    //ho_Region.Dispose ();
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show (ex.ToString ());
                return false;
            }
            return true;
        }
        //获取全图中心位置区域
        private bool GetImageCenterRegion(HObject img , out HObject Region)
        {
            HOperatorSet.GenEmptyObj (out Region);
            if (img == null && img.IsInitialized () == false)
                return false;
            try {
                HTuple hv_Width, hv_Height;
                HOperatorSet.GetImageSize (img, out hv_Width, out hv_Height);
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
                    Region.Dispose ();
                    HOperatorSet.GenRectangle1 (out Region, 0, 0, hv_Height-1, hv_Width-1);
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
                Region.Dispose ();
                HOperatorSet.GenRectangle1 (out Region, hv_Row1, hv_Col1, hv_Row2, hv_Col2);
            }
            catch(Exception ex)
            {
                return false;
            }
            return true;
        }
        //获取全图区域
        private bool GetImageRegion(HObject img, out HObject Region)
        {
            HOperatorSet.GenEmptyObj (out Region);
            if(img == null)
            {
                return false;
            }
            try
            {
                Region.Dispose ();
                HOperatorSet.GetDomain (img, out Region);
            }
            catch(Exception ex)
            {
                return false;
            }
            return true;
        }

        public void AutoFocus(double startPoint, RecipeLibrary.RecipeData recipeData, HWindow hwindow = null,  int imgIndex = 0)
        {
            if (FocusParam.IsUseAutoFocus == false)
                return;
            int CameraID = FocusParam.CameraID;
            int AxisID = FocusParam.AxisID;
            int PointCount = FocusParam.PointCount;
            int LightTime = FocusParam.LightTime;
            double axisSub = FocusParam.AxisSub;
            double StartPointPosition = startPoint;
            double PointIntervalValue = FocusParam.PointIntervalValue;
            PublicFuctionMeth.AutoFocusType autoFocusType = FocusParam.AutoFocusType;
            bool bSaveImage = FocusParam.SaveImage;
            string SaveImageDir = FocusParam.SaveImageDir;
            m_nconPointLesserNum = FocusParam.CntPointLesser;
            isSuccessFindModel = false;
           
            bool isExistFocusRegion = false;
            m_nCntPointLesser = 0;

            HTuple w = new HTuple(), h = new HTuple(), num = new HTuple();
            HObject ho_Image = new HObject();
            HObject ho_FocusRegion = new HObject();

            double FocusValue = 0;
            double FocusValueMax = 0;
            int FocusIndex = 0;
            double BestZAixLoca = StartPointPosition;

            int axisMoveVel = 20;

            //if (!HW.Instance.lightConfig.ResSeq ())
            //{
            //    Log.Error ("光控重置异常");
            //}
            bool isModelFirst = false;

            try
            {
                //如果开启模板定位,则需要遍历两次，第一次找模板，第二次聚焦
                int nLoopNum = 1;
                if(FocusParam.UseMode == 2)
                {
                    nLoopNum = 2;
                }
                //外圈循环，如果使用了匹配模式就需要遍历两次，保证找到模板
                for(int m = 0; m < nLoopNum; m++)
                {
                    if (m == 0 && FocusParam.UseMode == 2)
                        isModelFirst = true;
                    else
                        isModelFirst = false;
                    //移动到预设的对焦高度
                    HW.Instance.mCard._Card.MoveMultiAxisToAbsolute (new int[] { AxisID }, new double[] { StartPointPosition }, axisMoveVel);
                    HW.Instance.mCard._Card.WaitAxisStop (AxisID, 10000);
                    List<OPTC.LightGroupParam> lightGroupParams = new List<OPTC.LightGroupParam>();
                    if (recipeData != null)
                    {
                        lightGroupParams = recipeData.lightConfig.lightGroupParams;
                    }
                    else
                    {
                        lightGroupParams = HW.Instance.lightConfig_2.lightGroupParams;
                    }

                    if (lightGroupParams.Count >= LightTime)
                    {
                        HW.Instance.lightConfig.SoftTrigger(OPTC.LightGroupType.量测, lightGroupParams, LightTime);//触发第一道光控
                    }
                    else
                    {
                        HW.Instance.lightConfig.SoftTrigger(OPTC.LightGroupType.量测, lightGroupParams, 1);//触发第一道光控
                    }



                    for (int i = 1; i < PointCount + 1; i++)
                    {
                        HW.Instance.mCard._Card.MoveAxisToReletive (AxisID, PointIntervalValue, axisMoveVel);
                        HW.Instance.mCard._Card.WaitAxisStop (AxisID, 5000);
                    
                        ho_Image.Dispose();
                        ho_Image = GetImage (false, 1, recipeData, LightTime);

                        if (!ho_Image.IsInitialized())
                        {
                            //图像为NULL，对焦走下一个点位
                            continue;
                        }
                        num.Dispose();
                        HOperatorSet.CountObj (ho_Image, out num);
                        if (num == 0)
                        {
                            //图片数量为0,对焦走下一个点位
                            continue;
                        }
                                             
                        //HOperatorSet.WriteImage(ho_Image, "bmp", 0, Directory.GetCurrentDirectory() + "\\" + DateTime.Now.ToString("yyyymmddHHmmssffff"));
                        //获取聚焦区域位置
                        if (isExistFocusRegion == false)//判断是否已经获取对焦区域,如果已经获取则不再进去获取区域
                        {
                            if (FocusParam.UseMode == 2)
                            {
                                if (isSuccessFindModel == false)
                                {
                                    ho_FocusRegion.Dispose();
                                    isSuccessFindModel = GetModelRegion(ho_Image, out ho_FocusRegion);
                                    if (isSuccessFindModel == true)
                                    {
                                        //找到模板，则跳出当前对焦流程，以模板位置为区域和起点,重新进行对位
                                        double positionValue = StartPointPosition;
                                        HW.Instance.mCard._Card.GetAxisPosition(AxisID, ref positionValue);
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
                            else if(FocusParam.UseMode == 1)
                            {
                                ho_FocusRegion.Dispose();
                                isExistFocusRegion = GetImageCenterRegion (ho_Image, out ho_FocusRegion);//图像中心对焦
                            }
                            else
                            {
                                ho_FocusRegion.Dispose();
                                isExistFocusRegion = GetImageRegion (ho_Image, out ho_FocusRegion);//全图对焦
                            }
                        }

                        ImageAutoFocus.GetFocusValue (ho_Image, ho_FocusRegion, autoFocusType, 3, 3, ref FocusValue);//获取当前区域的焦点值
                        //HOperatorSet.WriteImage(ho_Image, "jpg", 0, FocusParam.SaveImageDir + "\\1.jpg");
                        //显示
                        if (hwindow != null )
                        {   
                            if(hwindow.IsInitialized() == true)
                            {
                                HOperatorSet.SetDraw(hwindow, "margin");
                                w.Dispose();h.Dispose();
                                HOperatorSet.GetImageSize (ho_Image, out w, out h);
                                HOperatorSet.SetPart (hwindow, 0, 0, h, w);
                                HOperatorSet.DispImage (ho_Image, hwindow);
                                HOperatorSet.SetColor (hwindow, "blue");
                                HOperatorSet.SetTposition (hwindow, 10, 10);
                                HOperatorSet.WriteString (hwindow, "往上对焦第" + i.ToString () + "个点位");
                                HOperatorSet.DispObj (ho_FocusRegion, hwindow);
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
                            if (!Directory.Exists (FocusParam.SaveImageDir))
                            {
                                Directory.CreateDirectory (FocusParam.SaveImageDir);
                            }               
                            imgindex++;
                            HOperatorSet.WriteImage (ho_Image, "jpg", 0, FocusParam.SaveImageDir + "\\" + "上_第" + i + "点" + imgindex + ".jpg");                            
                        }
                        //foreach (var item in imgs)
                        //{
                        //    if(item != null)
                        //        item.Dispose ();
                        //}
                        //if (ho_Image != null)
                        //    ho_Image.Dispose ();
                        //if (ho_FocusRegion != null)
                        //    ho_FocusRegion.Dispose();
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
                    HW.Instance.mCard._Card.MoveAxisToAbsolute (AxisID, StartPointPosition, axisMoveVel);//回到开始位置
                    HW.Instance.mCard._Card.WaitAxisStop (AxisID, 5000);
                    for (int i = 1; i < PointCount + 1; i++)
                    {
                        HW.Instance.mCard._Card.MoveAxisToReletive (AxisID, -1 * PointIntervalValue, axisMoveVel);
                        HW.Instance.mCard._Card.WaitAxisStop (AxisID, 5000);

                        
                        ho_Image.Dispose();
                        ho_Image = GetImage (false, 1, recipeData, LightTime);
                        if(!ho_Image.IsInitialized())
                        {
                            continue;
                        }
                        num.Dispose();
                        HOperatorSet.CountObj (ho_Image, out num);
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
                                    isSuccessFindModel = GetModelRegion (ho_Image, out ho_FocusRegion);
                                    if (isSuccessFindModel == true)
                                    {
                                        //找到模板，则跳出当前对焦流程，以模板位置为区域和起点,重新进行对位
                                        double positionValue = StartPointPosition;
                                        HW.Instance.mCard._Card.GetAxisPosition (AxisID, ref positionValue);
                                        StartPointPosition = positionValue;
                                        isExistFocusRegion = true;
                                        //更换区域需要重置清晰度
                                        FocusValueMax = 0;
                                        break;
                                    }
                                    else
                                    {
                                        ho_FocusRegion.Dispose();
                                        GetImageCenterRegion (ho_Image, out ho_FocusRegion);
                                    }
                                }
                            }
                            else if(FocusParam.UseMode == 1)
                            {
                                ho_FocusRegion.Dispose();
                                isExistFocusRegion = GetImageCenterRegion (ho_Image, out ho_FocusRegion);
                            }
                            else
                            {
                                ho_FocusRegion.Dispose();
                                isExistFocusRegion = GetImageRegion (ho_Image, out ho_FocusRegion);
                            }
                        }
                        else
                        {
                            if (FocusParam.UseMode == 2 && m == 0)//使用模板
                            {
                                break;
                            }
                        }
                        ImageAutoFocus.GetFocusValue (ho_Image, ho_FocusRegion, autoFocusType, 3, 3, ref FocusValue);

                        if(hwindow != null )
                        {
                            if(hwindow.IsInitialized() == true)
                            {
                                w.Dispose(); h.Dispose();
                                HOperatorSet.GetImageSize (ho_Image, out w, out h);
                                HOperatorSet.SetPart (hwindow, 0, 0, h, w);
                                HOperatorSet.DispImage(ho_Image, hwindow);
                                HOperatorSet.SetColor (hwindow, "blue");
                                HOperatorSet.SetTposition (hwindow, 10, 10);
                                HOperatorSet.WriteString (hwindow, "往下对焦第" + i.ToString () + "个点位");
                                HOperatorSet.DispObj (ho_FocusRegion, hwindow);
                            }                            
                        }
                        //HOperatorSet.WriteImage(ho_Image, "bmp", 0, Directory.GetCurrentDirectory() + "\\" + DateTime.Now.ToString("yyyymmddHHmmssffff"));
                      
                        if (FocusValueMax < FocusValue)
                        {
                            FocusValueMax = FocusValue;
                            FocusIndex = i;
                            BestZAixLoca = StartPointPosition - (i * PointIntervalValue);
                        }
                        else {
                            m_nCntPointLesser++;//记录焦点变小的点数
                        }
                        //存图
                        int imgindex = 0;
                        if (FocusParam.SaveImage)
                        {
                            if (!Directory.Exists (FocusParam.SaveImageDir))
                            {
                                Directory.CreateDirectory (FocusParam.SaveImageDir);
                            }
   
                                imgindex++;
                                HOperatorSet.WriteImage (ho_Image, "jpg", 0, FocusParam.SaveImageDir + "\\" + "下_第" + i + "点" + imgindex + ".jpg");
                           
                        }
                      
                        //如果连续点位清晰度变小，则跳出循环
                        if (m_nCntPointLesser >= m_nconPointLesserNum && isModelFirst != true)
                        {
                            m_nCntPointLesser = 0;
                            break;
                        }
                    }
                }
                double axis = BestZAixLoca + axisSub;
                HW.Instance.mCard._Card.MoveAxisToAbsolute (AxisID, axis, 100);//移动到聚焦点
                HW.Instance.mCard._Card.WaitAxisStop (AxisID, 3000);//等待z轴定位完成
                Log.Info ("Info::对焦后坐标为::" + axis + "||实际对焦位置:" + BestZAixLoca.ToString() + "||补偿位置:" + axisSub.ToString());
                ho_Image.Dispose();
                ho_Image = GetImage(false, 1, recipeData, LightTime);
                if (hwindow != null)
                {
                    if(hwindow.IsInitialized() == true)
                    {
                        w.Dispose();h.Dispose();
                        HOperatorSet.GetImageSize(ho_Image, out w, out h);
                        HOperatorSet.SetPart(hwindow, 0, 0, h, w);
                        HOperatorSet.DispImage(ho_Image, hwindow);
                        HOperatorSet.SetColor (hwindow, "green");
                        HOperatorSet.SetTposition (hwindow, 100, 100);
                        HOperatorSet.WriteString(hwindow, "对焦后位置:" + axis.ToString() + "||实际对焦位置:" + BestZAixLoca.ToString() + "||补偿位置:" + axisSub.ToString());
                    }                  
                }


                ho_Image.Dispose();

                ho_FocusRegion.Dispose();
                w.Dispose();
                h.Dispose();
                num.Dispose();
            }
            catch (Exception ex)
            {
                Log.Error("Error::对焦异常" + ex.ToString());
            }

        }
        public HObject GetImage(bool isOffLine, int CameraIndex, RecipeLibrary.RecipeData recipeData, int lightTime = 1,  int overTime = 2000)
        {
            HObject img = null;
            try
            {
                if (isOffLine == false)
                {
                    if (HW.Instance.CameraM.CameraList.Count <= CameraIndex)
                        return img;
                    //默认使用第二个相机
                    CameraFactory.CameraBase CameraObj = HW.Instance.CameraM.CameraList[CameraIndex];
                    //OPTC.OPTController LightObj = HW.Instance.lightConfig;
                  
                    //判断相机是否为
                    CameraFactory.CameraTriggerMode camTriggerModel = CameraFactory.CameraTriggerMode.ExternalTrigger;
                    double dCamTriggerModel = 0;
                    CameraObj.GetProperty (CameraFactory.CameraProperty.TriggerMode, ref dCamTriggerModel, ref camTriggerModel);
                    if (camTriggerModel != CameraFactory.CameraTriggerMode.SoftTrigger)
                    {
                        CameraObj.SetProperty (CameraFactory.CameraProperty.TriggerMode, dCamTriggerModel, CameraFactory.CameraTriggerMode.SoftTrigger);
                    }
                 
                    
                    CameraFactory.ImageStruct ImageData = new CameraFactory.ImageStruct ();
                    if (CameraObj != null)
                    {
                        for(int i = 0; i< 3; i++)
                        {
                            ImageData = CameraObj.TakePhoto ();
                            if(ImageData.DataLength > 0 )
                            {
                                break;
                            }
                        }                        
                    }                        
                    string errMsg = string.Empty;
                    bool bret = Common.ImageDataOperator.GenSoftTriggetImage (ImageData, out img, ref errMsg);
                    if(bret != true)
                    {
                        Log.Error(errMsg);
                    }
                    //LightObj.TurnOffAll ();
                }
                else
                {
                    //离线不允许
                }
            }
            catch (Exception ex)
            {
                Log.Error ("MeasureAuto::取图异常");
                Log.Exception (ex);
            }
            return img;
        }

        public bool Save(string strFilePath, string index)
        {
            try {
                string strAutoFocusPath = strFilePath + "\\AutoFocus";

                if (!Directory.Exists(strAutoFocusPath))
                    Directory.CreateDirectory(strAutoFocusPath);
                int nRetSum = 0;
                string paramSaveFullName = strAutoFocusPath + "\\" + "MeasureAutoFocusParam_" + index + ".xml";
                bool bret = XMLSerializer<MeasureAutoFocusManage>.Save (this, paramSaveFullName);
                nRetSum += bret == true ? 0 : 1;
                bret = m_ModelManage.Save (strAutoFocusPath, index);
                nRetSum += bret == true ? 0 : 1;
                if (nRetSum == 0)
                    return true;
                else
                    return false;
            }
            catch(Exception ex)
            {
                return false;
            }
        }
        public bool Load(string strFilePath, string index)
        {
            try
            {
                string strAutoFocusPath = strFilePath + "\\AutoFocus";
                if (File.Exists (strAutoFocusPath))
                {
                    return false;
                }
                MeasureAutoFocusManage obj = null;
                int nRetSum = 0;
                string paramLoadFullName = strAutoFocusPath + "\\" + "MeasureAutoFocusParam_" + index + ".xml";
                obj = XMLSerializer<MeasureAutoFocusManage>.Load (paramLoadFullName);
                if (obj == null)
                    return false;
                bool bret = obj.m_ModelManage.Load (strAutoFocusPath, index);
                this.m_ModelManage = obj.m_ModelManage;
                this.m_nCntPointLesser = obj.m_nCntPointLesser;
                this.isSuccessFindModel = obj.isSuccessFindModel;
                this.FocusParam = obj.FocusParam;

                nRetSum += bret == true ? 0 : 1;
                if (nRetSum == 0)
                    return true;
                else
                    return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                return false;
            }
        }

        public bool DisposeData()
        {
            if (m_ModelManage != null)
            {
                m_ModelManage.DisposeData();
            }
                
            return true;
        }
    }
}
