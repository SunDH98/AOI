using CameraFactory;
using HalconDotNet;
using MotionCard;
using OPTC;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using PublicFuctionMeth;
using System.Threading;
using ScannerFactory;
using System.Xml.Linq;
using InspectionSystem.MatchMeths;

namespace PrescanPlat
{
    public enum ImageType
    {
        原图 = 0,
        红 = 1,
        绿 = 2,
        蓝 = 3,
        黑白 = 4,
    }
    public enum DecviceType
    {
        控制卡,
        光控集合,
        主检相机,
        预扫相机,
        转正相机,
        扫码枪,
    }
    public class PrescanHelper
    {
        [XmlIgnore]
        public DeviceCol globalDeviceCol = new DeviceCol();

        [XmlIgnore]
        public PrescanParam globalPrescanParam;

        public PrescanHelperParam globalPrescanHelperParam = new PrescanHelperParam();

        public PrescanRecipeData globalPrescanRecipeData = new PrescanRecipeData();
        public void SetDevice(DecviceType deviceType, object device)
        {
            switch (deviceType)
            {
                case DecviceType.控制卡:
                    if (device is MotionCardDevice)
                    {
                        globalDeviceCol.mCard = device as MotionCardDevice;
                    }
                    break;
                case DecviceType.光控集合:
                    if (device is List< OPTController>)
                    {
                        globalDeviceCol.SetLightControls(device as List<OPTController>);
                    }
                    break;
             
                case DecviceType.预扫相机:
                    if (device is CameraBase)
                    {
                        globalDeviceCol.FindWaferCamera = device as CameraBase;
                    }
                    break;
                case DecviceType.主检相机:
                    if (device is CameraBase)
                    {
                        globalDeviceCol.MainCamera = device as CameraBase;
                    }
                    break;
                case DecviceType.转正相机:
                    if (device is CameraBase)
                    {
                        globalDeviceCol.FindAngleCamera = device as CameraBase;
                    }
                    break;
                case DecviceType.扫码枪:
                    if (device is ScannerManager)
                    {
                        globalDeviceCol.CodeScanner = device as ScannerManager;
                    }
                    break;
                default:
                    break;
            }
        }


        public void UpdateRecipeConfig(PrescanParam prescanParam)
        {
            if (globalPrescanParam!=null)
            {
                globalPrescanParam.Dispose();
            }
            globalPrescanParam = prescanParam;

        }

        public void GetPublicDeviceParam(int axisRowID,int axisColumnID, double mainAxisRow, double mainAxisCol,double pix)
        {
            globalPrescanHelperParam.MainAxisRow = mainAxisRow;
            globalPrescanHelperParam.MainAxisColumn = mainAxisCol;
            globalPrescanHelperParam.PreScanPixel = pix;
            globalPrescanHelperParam.AxisRowIndex = axisRowID;
            globalPrescanHelperParam.AxisColumnIndex = axisColumnID;
        }
        public void SetPrescanRecipeData(PrescanRecipeData data)
        {
            globalPrescanRecipeData = data;
        }
        #region 功能方法执行
      
        public bool StartFindWaferWork(FindWaferMeth waferMeth, LightConfig lightParams, PrescanRecipeData prescanRecipeData, string saveImageDir,List<ScanShotPoint> shotPoint,out string mes, out ShotLocaMes shotlocalMes)
        {
            shotlocalMes = new ShotLocaMes();
            HObject Image;
            List<FindWaferData> data = new List<FindWaferData>();
            mes = "";
            try
            {

                shotlocalMes.CameraPixelMM = globalDeviceCol.FindWaferCamera.config.PixelRate;
                shotlocalMes.MainAxisRow = globalPrescanHelperParam.MainAxisRow;
                shotlocalMes.MainAxisCol = globalPrescanHelperParam.MainAxisColumn;
                shotlocalMes.AxisRowIndex = globalPrescanHelperParam.AxisRowIndex;
                shotlocalMes.AxisColumnIndex = globalPrescanHelperParam.AxisColumnIndex;
                shotlocalMes.PreScanAxisRow = globalPrescanHelperParam.PreScanAxisRow;
                shotlocalMes.PreScanAxisCol = globalPrescanHelperParam.PreScanAxisColumn;
                shotlocalMes.AxisDiffRow = globalPrescanHelperParam.AxisDiffRow;
                shotlocalMes.AxisDiffCol = globalPrescanHelperParam.AxisDiffColumn;

                shotlocalMes.WaferPlatCenterRow = globalPrescanHelperParam.PlatCenterRow;
                shotlocalMes.WaferPlatCenterCol = globalPrescanHelperParam.PlatCenterCol;
                shotlocalMes.mainRowStepMM = prescanRecipeData.MainRowStepMM;
                shotlocalMes.mainColStepMM = prescanRecipeData.MainColStepMM;
                shotlocalMes.mainHeightMM = prescanRecipeData.MainHeightMM;
                shotlocalMes.mainWidthMM = prescanRecipeData.MainWidthMM;
                shotlocalMes.EnableSavePrescanDealImage = globalPrescanHelperParam.SavePrescanDealImage;
                if (!MoveToPrescanPoint(out mes))
                {
                    return false;
                }
                //判断相机是否为
                CameraShotPhoto(globalDeviceCol.FindWaferCamera,globalPrescanHelperParam.FindWaferLightControlIndex, lightParams, LightGroupType.预扫定位, out Image);
                waferMeth.Work(Image, ref shotlocalMes, out data);
                if (globalPrescanHelperParam.SavePrescanImage)
                {
                    if (!Directory.Exists(saveImageDir))
                    {
                        Directory.CreateDirectory(saveImageDir);
                    }
                    HOperatorSet.WriteImage(Image, "bmp", 0, saveImageDir + "PrescanImage.bmp");
                    shotlocalMes.SavePreScanImage = saveImageDir + "PrescanImage.bmp";
                }
                bool ret = false;
                ret = shotlocalMes.CalShotPoints(shotPoint, out mes);
                if (globalPrescanHelperParam.SavePrescanDealImage)
                {
                    HObject coverRegion;
                    HObject emptyRegion;
                    shotlocalMes.ManagerShotPointsRegion(shotPoint, out coverRegion, out emptyRegion);
                    shotlocalMes.SaveDealImage(Image, coverRegion, saveImageDir, shotPoint);
                }
                Image.Dispose();
                return ret;
            }
            catch (Exception ex)
            {
                Log.Error("预扫流程异常" + ex.Message);
                return false;
            }
      
        }

        public bool MoveToPrescanPoint(out string mes)
        {
            mes = "";
            globalDeviceCol.mCard._Card.MoveAxisToAbsolute(globalPrescanHelperParam.AxisRowIndex, globalPrescanHelperParam.PreScanAxisRow, globalDeviceCol.mCard.CenterPointAixs0MoveVel);
            globalDeviceCol.mCard._Card.MoveAxisToAbsolute(globalPrescanHelperParam.AxisColumnIndex, globalPrescanHelperParam.PreScanAxisColumn, globalDeviceCol.mCard.CenterPointAixs1MoveVel);

            globalDeviceCol.mCard._Card.WaitAllAxisStop(20000);
            Thread.Sleep(100);
            if (!globalDeviceCol.mCard.CheckPosition(new int[] { globalPrescanHelperParam.AxisRowIndex, globalPrescanHelperParam.AxisColumnIndex }, new double[] { globalPrescanHelperParam.PreScanAxisRow, globalPrescanHelperParam.PreScanAxisColumn }, ref mes))
            {
                mes += ("未到达预扫拍摄位置，请检查驱动器是否报警" + mes);
                return false;
            }
            return true;
        }

        public bool ScanCodeWorking(out string scanMes, out string mes)
        {
            mes = "";
            scanMes = "";
            try
            {
                bool ret = false;
                if (globalDeviceCol.mCard.SetWaferPlatCylinderWork(true, 1000,ref mes))
                {
                    int runCount = 0;
                    do
                    {
                        if (globalPrescanHelperParam.PreScanAxis == -1)
                        {
                            return false;
                        }
                        globalDeviceCol.mCard._Card.MoveAxisToReletive(globalPrescanHelperParam.PreScanAxis, globalPrescanHelperParam.PreScanAxisStep, globalPrescanHelperParam.PreScanAxisVel);
                        globalDeviceCol.mCard._Card.WaitAllAxisStop(20000);
                        Thread.Sleep(10);
                        runCount++;
                    } while (!globalDeviceCol.CodeScanner.ScanerWorking(out scanMes, out mes) && runCount < globalPrescanHelperParam.ScanRotateCount);
                    if (runCount == globalPrescanHelperParam.ScanRotateCount)
                    {
                        mes += "扫描次数超时";
                        ret = false;
                    }
                    else
                    {
                        ret = true;
                    }

                    globalDeviceCol.mCard._Card.MoveAxisToReletive(globalPrescanHelperParam.PreScanAxis, globalPrescanHelperParam.PreScanAxisStepOffset, globalPrescanHelperParam.PreScanAxisVel);
                    globalDeviceCol.mCard._Card.WaitAllAxisStop(20000);
                    Thread.Sleep(100);

                    if (!globalDeviceCol.mCard.SetWaferPlatCylinderWork(false, 1000,ref mes))
                    {
                        ret = false;
                    }
                    return ret;
                } 
                else
                {
                    return false;
                }
              
            }
            catch (Exception ex)
            {
                mes = "扫码枪扫码异常" + ex.Message;
                return false;
            }
        }

        public bool RotateWafer(FindAngleMeth angleMeth, LightConfig lightParams,string ID, out string mes,string path = "")
        {
            HObject Image = new HObject();

            int num = 0;
            bool ret = true;
            mes = "";

            double findPosition = 0;
            try
            {
                if (globalDeviceCol.mCard.SetWaferPlatCylinder(true, 1000, ref mes))
                {
                    DateTime dateTime = DateTime.Now;
                    CameraTriggerMode camTriggerModel = CameraTriggerMode.ExternalTrigger;
                    double dCamTriggerModel = 0;
                    globalDeviceCol.FindAngleCamera.GetProperty(CameraProperty.TriggerMode, ref dCamTriggerModel, ref camTriggerModel);
                    if (camTriggerModel != CameraTriggerMode.SoftTrigger)
                    {
                        globalDeviceCol.FindAngleCamera.SetProperty(CameraProperty.TriggerMode, dCamTriggerModel, CameraTriggerMode.SoftTrigger);
                    }
                    OPTController oPTController = globalDeviceCol.GetLightControl(globalPrescanHelperParam.FindAngleLightControlIndex);
                    if (oPTController != null)
                    {
                        if (!oPTController.SoftTrigger(lightParams, out mes))
                        {
                            Log.Error("触发光控失败");

                            ret = false;
                        }
                        else
                        {
                            if (angleMeth.param.FontAngleOffset != 0)
                            {
                                globalDeviceCol.mCard._Card.MoveAxisToReletive(globalPrescanHelperParam.PreScanAxis, angleMeth.param.FontAngleOffset, globalPrescanHelperParam.PreScanAxisVel);
                                globalDeviceCol.mCard.WaitMutlAxisStop(new int[] { globalPrescanHelperParam.PreScanAxis }, 10000);
                            }

                            while (num < angleMeth.param.RoatateCount)
                            {
                                num++;


                                ImageStruct img = globalDeviceCol.FindAngleCamera.TakePhoto();
                                string errorMes;
                                Image.Dispose();
                                if (!ImageConvertCenter.ImageConvertHelper.Instance.CameraImageConvert(globalDeviceCol.FindAngleCamera.config.CameraIndex, img, out Image, out errorMes))
                                {
                                    Log.Error(errorMes);
                                    mes += errorMes;
                                    return false;
                                }
                                img.bytes = null;

                                MatchResult matchResult = new MatchResult();
                                angleMeth.globalMatchMeth.StartMatchOnly(Image, ref matchResult, "All", angleMeth.param.StartAngle, angleMeth.param.StepAngle, angleMeth.param.MatchNum, angleMeth.param.MatchScore);

                                bool re;
                                if (matchResult.Phis.Length > 0)
                                {
                                    HTuple sortAngles = matchResult.Phis.TupleSort();
                                    //取中值
                                    double angle = sortAngles.TupleMedian();
                                    sortAngles.Dispose();
                                    HOperatorSet.TupleDeg(angle, out sortAngles);

                                    if (globalPrescanHelperParam.SaveFindAngleImage)
                                    {
                                        string fileDir = globalPrescanHelperParam.SaveFindAngleImageDir + "\\" + ID + "\\";
                                        if (!Directory.Exists(fileDir))
                                        {
                                            Directory.CreateDirectory(fileDir);
                                        }
                                        string name = num + "Angle_" + sortAngles.D.ToString("f4") + ".bmp";
                                        try
                                        {
                                            HOperatorSet.WriteImage(Image, "bmp", 0, fileDir + "\\" + name);
                                        }
                                        catch (Exception ex)
                                        {
                                            Log.Error("保存预转正图片异常" + ex.Message + "-path:" + fileDir + "\\" + name);
                                        }

                                    }
                                    re = globalDeviceCol.mCard._Card.MoveAxisToReletive(globalPrescanHelperParam.PreScanAxis, -sortAngles, globalPrescanHelperParam.PreScanAxisVel);
                                    globalDeviceCol.mCard.WaitMutlAxisStop(new int[] { globalPrescanHelperParam.PreScanAxis }, 10000);
                                    Thread.Sleep(globalPrescanHelperParam.RotateDelayTime);
                                    if (Math.Abs(sortAngles.D) < angleMeth.param.RoatateAllowOffset)
                                    {
                                        //角度已经满足要求退出
                                        Log.Info("最后图片角度为:" + sortAngles.D);
                                    
                                        if (globalPrescanHelperParam.SaveFindAngleImage)
                                        {
                                            string fileDir = globalPrescanHelperParam.SaveFindAngleImageDir + "\\" + ID + "\\";
                                            if (!Directory.Exists(fileDir))
                                            {
                                                Directory.CreateDirectory(fileDir);
                                            }
                                            string name = num + "FinalAngle_" + sortAngles.D.ToString("f4") + ".bmp";
                                            try
                                            {
                                                HOperatorSet.WriteImage(Image, "bmp", 0, fileDir + "\\" + name);
                                            }
                                            catch (Exception ex)
                                            {
                                                Log.Error("保存预转正图片异常" + ex.Message + "-path:" + fileDir + "\\" + name);
                                            }

                                        }

                                        globalDeviceCol.mCard._Card.GetAxisPosition(globalPrescanHelperParam.PreScanAxis, ref findPosition);
                                        goto RotateFinish;
                                    }
                                    Thread.Sleep(200);
                                    if (re)
                                    {
                                        Log.Info("角度:" + sortAngles.D);
                                    }
                                    else
                                    {
                                        Log.Error("转轴移动失败:请检测驱动器是否异常");
                                        ret = false;
                                        goto RotateFinish;
                                    }
                                }
                                else
                                {
                                    if (globalPrescanHelperParam.SaveFindAngleImage)
                                    {
                                        if (!Directory.Exists(globalPrescanHelperParam.SaveFindAngleImageDir + "\\" + dateTime.ToString("yyyyMMddHHmmss") + "\\"))
                                        {
                                            Directory.CreateDirectory(globalPrescanHelperParam.SaveFindAngleImageDir + "\\" + dateTime.ToString("yyyyMMddHHmmss") + "\\");
                                        }
                                        string name = num + "Angle_NoValue.bmp";

                                        HOperatorSet.WriteImage(Image, "bmp", 0, globalPrescanHelperParam.SaveFindAngleImageDir + "\\" + dateTime.ToString("yyyyMMddHHmmss") + "\\" + name);

                                    }
                                }
                            }

                            if (num == angleMeth.param.RoatateCount)
                            {
                                mes = "预准转正次数超出";
                                ret = false;
                            }
                        }
                    }
                    else
                    {
                        Log.Error("预准台光控对象为空！!" + globalPrescanHelperParam.FindAngleLightControlIndex);
                        ret = false;
                    }


                RotateFinish:
                    if (angleMeth.param.AngleOffset != 0)
                    {
                        globalDeviceCol.mCard._Card.MoveAxisToReletive(globalPrescanHelperParam.PreScanAxis, angleMeth.param.AngleOffset, globalPrescanHelperParam.PreScanAxisVel);
                        globalDeviceCol.mCard.WaitMutlAxisStop(new int[] { globalPrescanHelperParam.PreScanAxis }, 10000);
                    }

                    if (globalPrescanHelperParam.PublcFindAngleOffset != 0)
                    {
                        globalDeviceCol.mCard._Card.MoveAxisToReletive(globalPrescanHelperParam.PreScanAxis, globalPrescanHelperParam.PublcFindAngleOffset, globalPrescanHelperParam.PreScanAxisVel);
                        globalDeviceCol.mCard.WaitMutlAxisStop(new int[] { globalPrescanHelperParam.PreScanAxis }, 10000);
                    }

                    oPTController.TurnOffAll();
                }
                else
                {
                    mes += "打开载台真空失败,请检测负压表数值！！";
                    globalDeviceCol.mCard.SetWaferPlatCylinder(false, 1000, ref mes);
                    ret = false;

                }
            }
            catch (Exception ex)
            {
                mes += "预准台转正流程出现异常" + ex.Message;
                return false;
            }
            finally
            {
                Image.Dispose();
            }
            return ret;
        }

        public void MoveRotatePlat(double position)
        {
            globalDeviceCol.mCard._Card.MoveAxisToReletive(globalPrescanHelperParam.PreScanAxis, position, globalPrescanHelperParam.PreScanAxisVel);
            globalDeviceCol.mCard._Card.WaitAllAxisStop(20000);
            Thread.Sleep(100);
        }
        #endregion


        #region 相机操作
        public void CameraShotPhoto(CameraBase Camera,int lightControlIndex, LightConfig LightConfig, LightGroupType lightType, out HObject Image)
        {
            Image = new HObject();
            //判断相机是否为
            CameraTriggerMode camTriggerModel = CameraTriggerMode.ExternalTrigger;
            double dCamTriggerModel = 0;
            Camera.GetProperty(CameraProperty.TriggerMode, ref dCamTriggerModel, ref camTriggerModel);
            if (camTriggerModel != CameraTriggerMode.SoftTrigger)
            {
                Camera.SetProperty(CameraProperty.TriggerMode, dCamTriggerModel, CameraTriggerMode.SoftTrigger);
            }
            string mes = "";
            OPTController oPTController = globalDeviceCol.GetLightControl(lightControlIndex);
            if (oPTController!=null)
            {
                if (oPTController.SoftTrigger(LightConfig, out mes))
                {
                    ImageStruct img = Camera.TakePhoto();
                    string errorMes;
                    if (!ImageConvertCenter.ImageConvertHelper.Instance.CameraImageConvert(Camera.config.CameraIndex, img, out Image, out errorMes))
                    {
                        Log.Error(errorMes);
                        return;
                    }
                    img.bytes = null;
                }
                else
                {
                    Log.Error("触发光控失败");
                }
                //Thread.Sleep(300);
                oPTController.TurnOffAll();
            }
            else
            {
                Log.Error("光控组数量不足：" + lightControlIndex);
            }
         
        }
        #region 相机操作



        #region 寻边连续取图
        /// <summary>
        /// 相机连续取图状态
        /// </summary>
        [XmlIgnore]
        bool CameraContinueFindAngle = false;
        public bool FindAngleCameraContinueShotControl(bool isContinue)
        {
            bool isShot = false;
            try
            {

                if (IsFindAngleCameraContinueShotFont())
                {
                    isShot = true;
                }

                if (!isContinue)
                {

                    globalDeviceCol.FindAngleCamera.SetProperty(CameraProperty.TriggerMode, 0, CameraTriggerMode.ExternalTrigger);
                    EndFindAngleContinueShot();

                    Log.Info("预扫台寻边相机已关闭连续采集.");
                    CameraContinueFindAngle = false;
                    return false;
                }
                if (isContinue && isShot)
                {
                    globalDeviceCol.FindAngleCamera.SetProperty(CameraProperty.TriggerMode, 0, CameraTriggerMode.ExternalTrigger);
                    EndFindAngleContinueShot();
                    Log.Info("预扫台寻边相机已关闭连续采集.");
                    CameraContinueFindAngle = false;
                    return false;
                }
                else
                {
                    if (IsFindAngleCameraContinueShotFont())
                    {
                        globalDeviceCol.FindAngleCamera.SetProperty(CameraProperty.TriggerMode, 0, CameraTriggerMode.ExternalTrigger);
                        EndFindAngleContinueShot();
                    }
                    else
                    {
                        OPTController oPTController = globalDeviceCol.GetLightControl(globalPrescanHelperParam.FindAngleLightControlIndex);
                        if (oPTController != null)
                        {
                            oPTController.SetWorkMode(1);
                        }
                        StartFindAngleContinueShot();
                    }

                    Log.Info("已开启相机连续采集.");
                    CameraContinueFindAngle = true;
                    return true;
                }
            }
            catch (Exception ex)
            {
                Log.Info("开启/关闭相机连续采集异常." + ex.Message);
                CameraContinueFindAngle = false;
                return false;
            }

        }
        [XmlIgnore]
        public Action<HObject> A_FindAngleDispImg;
        /// <summary>
        /// 主相机连续取图线程
        /// </summary>
        [XmlIgnore]
        Task task_FindAngleCameraGetImg;
        /// <summary>
        /// 主相机连续取图取消Token
        /// </summary>
        [XmlIgnore]
        CancellationTokenSource canceltokenSourceFindAngleCamera = new CancellationTokenSource();

        /// <summary>
        /// 正检相机连续取图状态
        /// </summary>
        [XmlIgnore]
        bool CameraContinueFindAngleFont = false;
        public void StartFindAngleContinueShot()
        {
            if (CameraContinueFindAngleFont)
            {
                Log.Info("预扫台寻边相机连续采集中");
                return;
            }
            try
            {
                if (task_FindAngleCameraGetImg != null)
                {
                    task_FindAngleCameraGetImg.Dispose();
                }

                canceltokenSourceFindAngleCamera.Dispose();
                canceltokenSourceFindAngleCamera = new CancellationTokenSource();
                task_FindAngleCameraGetImg = new Task(new Action(() => FindAngleCameraContinueShotFont(canceltokenSourceFindAngleCamera.Token)), canceltokenSourceFindAngleCamera.Token);
                task_FindAngleCameraGetImg.Start();
                CameraContinueFindAngleFont = true;
            }
            catch (Exception ex)
            {
                CameraContinueFindAngleFont = false;
                Log.Info("预扫台寻边相机连续采集中异常");
                Log.Exception(ex);
            }


        }
        public void EndFindAngleContinueShot()
        {
            try
            {
                if (canceltokenSourceFindAngleCamera != null)
                {
                    canceltokenSourceFindAngleCamera.Cancel();
                }
                Thread.Sleep(1000);
                OPTController oPTController = globalDeviceCol.GetLightControl(globalPrescanHelperParam.FindAngleLightControlIndex);
                if (oPTController!=null)
                {
                    oPTController.SetWorkMode(2);
                }
                globalDeviceCol.FindAngleCamera.SetProperty(CameraProperty.TriggerMode, 0, CameraTriggerMode.ExternalTrigger);
                Thread.Sleep(150);
                CameraContinueFindAngleFont = false;
            }
            catch (Exception ex)
            {
                Log.Info("关闭预扫台寻边相机连续采集中异常");
                Log.Exception(ex);

            }


        }
        public void FindAngleCameraContinueShotFont(CancellationToken ct)
        {
            while (true)
            {
                //task取消
                if (ct.IsCancellationRequested)
                {
                    return;
                }
                ImageStruct imageStruct = globalDeviceCol.FindAngleCamera.TakePhoto();
                HObject img;
                string errMsg = string.Empty;

                ImageConvertCenter.ImageConvertHelper.Instance.CameraImageConvert(globalDeviceCol.FindAngleCamera.config.CameraIndex, imageStruct, out img, out errMsg);
                if (errMsg != string.Empty)
                {
                    Log.Error(errMsg);
                }
                if (A_FindAngleDispImg != null)
                {
                    A_FindAngleDispImg(img);
                }

                img.Dispose();
            }
        }
        public bool IsFindAngleCameraContinueShotFont()
        {
            return CameraContinueFindAngleFont;
        }
        #endregion

        #region 找晶元连续取图
        /// <summary>
        /// 相机连续取图状态
        /// </summary>
        [XmlIgnore]
        bool CameraContinueFindWafer = false;
        public bool FindWaferCameraContinueShotControl(bool isContinue)
        {
            bool isShot = false;
            try
            {

                if (IsFindWaferCameraContinueShotFont())
                {
                    isShot = true;
                }

                if (!isContinue)
                {

                    globalDeviceCol.FindWaferCamera.SetProperty(CameraProperty.TriggerMode, 0, CameraTriggerMode.ExternalTrigger);
                    EndFindWaferContinueShot();

                    Log.Info("预扫台寻边相机已关闭连续采集.");
                    CameraContinueFindWafer = false;
                    return false;
                }
                if (isContinue && isShot)
                {
                    globalDeviceCol.FindWaferCamera.SetProperty(CameraProperty.TriggerMode, 0, CameraTriggerMode.ExternalTrigger);
                    EndFindWaferContinueShot();
                    Log.Info("预扫台寻边相机已关闭连续采集.");
                    CameraContinueFindWafer = false;
                    return false;
                }
                else
                {
                    if (IsFindWaferCameraContinueShotFont())
                    {
                        globalDeviceCol.FindWaferCamera.SetProperty(CameraProperty.TriggerMode, 0, CameraTriggerMode.ExternalTrigger);
                        EndFindWaferContinueShot();
                    }
                    else
                    {
                        OPTController oPTController = globalDeviceCol.GetLightControl(globalPrescanHelperParam.FindWaferLightControlIndex);
                        if (oPTController != null)
                        {
                            oPTController.SetWorkMode(1);
                        }
                     
                        StartFindWaferContinueShot();
                    }

                    Log.Info("已开启相机连续采集.");
                    CameraContinueFindWafer = true;
                    return true;
                }
            }
            catch (Exception ex)
            {
                Log.Info("开启/关闭相机连续采集异常." + ex.Message);
                CameraContinueFindWafer = false;
                return false;
            }

        }
        [XmlIgnore]
        public Action<HObject> A_FindWaferDispImg;
        /// <summary>
        /// 主相机连续取图线程
        /// </summary>
        [XmlIgnore]
        Task task_FindWaferCameraGetImg;
        /// <summary>
        /// 主相机连续取图取消Token
        /// </summary>
        [XmlIgnore]
        CancellationTokenSource canceltokenSourceFindWaferCamera = new CancellationTokenSource();

   
        public void StartFindWaferContinueShot()
        {
            if (CameraContinueFindWafer)
            {
                Log.Info("预扫台寻边相机连续采集中");
                return;
            }
            try
            {
                if (task_FindWaferCameraGetImg != null)
                {
                    task_FindWaferCameraGetImg.Dispose();
                }

                canceltokenSourceFindWaferCamera.Dispose();
                canceltokenSourceFindWaferCamera = new CancellationTokenSource();
                task_FindWaferCameraGetImg = new Task(new Action(() => FindWaferCameraContinueShotFont(canceltokenSourceFindWaferCamera.Token)), canceltokenSourceFindWaferCamera.Token);
                task_FindWaferCameraGetImg.Start();
                CameraContinueFindWafer = true;
            }
            catch (Exception ex)
            {
                CameraContinueFindWafer = false;
                Log.Info("预扫台寻边相机连续采集中异常");
                Log.Exception(ex);
            }


        }
        public void EndFindWaferContinueShot()
        {
            try
            {
                if (canceltokenSourceFindWaferCamera != null)
                {
                    canceltokenSourceFindWaferCamera.Cancel();
                }
                Thread.Sleep(1000);
                OPTController oPTController = globalDeviceCol.GetLightControl(globalPrescanHelperParam.FindWaferLightControlIndex);
                if (oPTController != null)
                {
                    oPTController.SetWorkMode(2);
                }
                globalDeviceCol.FindWaferCamera.SetProperty(CameraProperty.TriggerMode, 0, CameraTriggerMode.ExternalTrigger);
                Thread.Sleep(150);
                CameraContinueFindAngleFont = false;
            }
            catch (Exception ex)
            {
                Log.Info("关闭预扫台寻边相机连续采集中异常");
                Log.Exception(ex);

            }


        }
        public void FindWaferCameraContinueShotFont(CancellationToken ct)
        {
            while (true)
            {
                Thread.Sleep(300);
                //task取消
                if (ct.IsCancellationRequested)
                {
                    return;
                }
                ImageStruct imageStruct = globalDeviceCol.FindWaferCamera.TakePhoto();
                HObject img;
                string errMsg = string.Empty;

                ImageConvertCenter.ImageConvertHelper.Instance.CameraImageConvert(globalDeviceCol.FindWaferCamera.config.CameraIndex, imageStruct, out img, out errMsg);
                if (errMsg != string.Empty)
                {
                    Log.Error(errMsg);
                }
                if (A_FindWaferDispImg != null)
                {
                    A_FindWaferDispImg(img);
                }

                img.Dispose();
                imageStruct.bytes = null;
            }
        }
        public bool IsFindWaferCameraContinueShotFont()
        {
            return CameraContinueFindWafer;
        }
        #endregion
        #endregion

        #endregion

    

   
    }

    public class PrescanHelperParam
    {
        public enum RotateType
        {
            扫码枪转正,
            相机转正,
        }

        [Category("基础参数"), DisplayName("运转轴ID")]
        public int PreScanAxis { get; set; } = -1;
     
        [Category("基础参数"), DisplayName("预扫相机光控索引")]
        public int FindWaferLightControlIndex { get; set; } = 0;
        [Category("基础参数"), DisplayName("转正相机光控索引")]
        public int FindAngleLightControlIndex { get; set; } = 1;
        [Category("基础参数"), DisplayName("预准台旋转角度比例")]
        public double PrescanDegreeRate { get; set; }



        [Category("基础参数"), DisplayName("载台中心图像坐标Row"), ReadOnly(true)]
        public double PlatCenterRow { get; set; } = -1;
        [Category("基础参数"), DisplayName("载台中心图像坐标Column"), ReadOnly(true)]
        public double PlatCenterCol { get; set; } = -1;

        [Category("基础参数"), DisplayName("主检拍摄坐标Row"), ReadOnly(true)]
        public double MainAxisRow { get; set; } = 0;
        [Category("基础参数"), DisplayName("主检拍摄坐标Column"), ReadOnly(true)]
        public double MainAxisColumn { get; set; } = 0;
        [Category("基础参数"), DisplayName("图像Row轴ID"), ReadOnly(true)]
        public int AxisRowIndex { get; set; } = 0;
        [Category("基础参数"), DisplayName("图像Column轴ID"), ReadOnly(true)]
        public int AxisColumnIndex { get; set; } = 0;

        
        [Category("扫码旋转设置"), DisplayName("搜寻次数")]
        public int ScanRotateCount { get; set; } = 30;
        [Category("扫码旋转设置"), DisplayName("转正后延时时间")]
        public int RotateDelayTime { get; set; } = 100;
        [Category("扫码旋转设置"), DisplayName("旋转步距")]
        public double PreScanAxisStep { get; set; } = 90;
        [Category("扫码旋转设置"), DisplayName("旋转速度")]
        public double PreScanAxisVel { get; set; } = 90;
        [Category("扫码旋转设置"), DisplayName("回正补偿")]
        public double PreScanAxisStepOffset { get; set; } = 90;
        [Category("扫码旋转设置"), DisplayName("公共相机转正角度补偿")]
        public double PublcFindAngleOffset { get; set; } = 90;



        [Category("预扫参数"), DisplayName("预扫拍摄坐标Row"), ReadOnly(true)]
        public double PreScanAxisRow
        {
            get
            {
                return MainAxisRow - AxisDiffRow;
            }
        }
        [Category("预扫参数"), DisplayName("预扫拍摄坐标Column"), ReadOnly(true)]
        public double PreScanAxisColumn
        {
            get
            {
                return MainAxisColumn - AxisDiffColumn;
            }

        } 
        [Category("预扫参数"), DisplayName("主检与预扫坐标差Row"), ReadOnly(true)]
        public double AxisDiffRow { get; set; } = 172.4;
        [Category("预扫参数"), DisplayName("主检与预扫坐标差Column"), ReadOnly(true)]
        public double AxisDiffColumn { get; set; } = 37.61;
        [Category("预扫参数"), DisplayName("预扫相机像素大小(mm)"), ReadOnly(true)]
        public double PreScanPixel { get; set; } = 0;



        [Category("保存数据参数"), DisplayName("保存预准转正图片")]
        public bool SaveFindAngleImage { get; set; } = true;
        [Category("保存数据参数"), DisplayName("预准转正图片路径")]
        public string SaveFindAngleImageDir { get; set; } = "D:\\FindAngleImage";
        [Category("保存数据参数"), DisplayName("保存预扫图片")]
        public bool SavePrescanImage { get; set; } = true;
        [Category("保存数据参数"), DisplayName("保存预扫处理结果图片")]
        public bool SavePrescanDealImage { get; set; } = true;

        [Category("功能设置"), DisplayName("启用转正失败，载台旋转补偿")]
        public bool AddMainPlatRotate { get; set; } = false;

    }
    
    public class PrescanParam
    {  
        /// <summary>
        /// 记录当前配方的路径
        /// </summary>
        [XmlIgnore]
        public string curRecipePath = "";
 
        /// <summary>
        /// 预扫晶元对象
        /// </summary>
        public FindWaferMeth globalFindWafer = new FindWaferMeth();

        /// <summary>
        /// 预扫晶元对象
        /// </summary>
        public FindAngleMeth globalAngleWafer = new FindAngleMeth();
        public void Dispose()
        {
            globalAngleWafer.globalMatchMeth?.DisposeData();
        }

        void InitMatch(string filePath)
        {
            globalAngleWafer.InitMatch(filePath);
        }

        void SaveMatch()
        {
            globalAngleWafer?.SaveMatch();
        }

        public static PrescanParam LoadParam(string filePath)
        {
            PrescanParam Param = XmlSerializer<PrescanParam>.Load(filePath + "\\PrescanPlatParam.xml");
            if (Param != null)
            {
                Param.InitMatch(filePath+"\\预扫\\");
            }
            else
            {
                Param = new PrescanParam();
            }
            Param.curRecipePath = filePath + "\\PrescanPlatParam.xml";
            return Param;
        }


        public void SaveParam()
        {
            this.SaveMatch();
            XmlSerializer<PrescanParam>.Save(this, this.curRecipePath);
        }
    }

    public class DeviceCol
    {
        /// <summary>
        /// 运动控制卡封装
        /// </summary>
        public MotionCardDevice mCard;
        /// <summary>
        /// 寻边相机
        /// </summary>
        public CameraBase FindAngleCamera;
        /// <summary>
        /// 预扫相机
        /// </summary>
        public CameraBase FindWaferCamera;
        /// <summary>
        /// 预扫相机
        /// </summary>
        public CameraBase MainCamera;
        /// <summary>
        /// 扫码枪
        /// </summary>
        public ScannerManager CodeScanner { set; get; } = new ScannerManager();

        List<OPTController> LightCongtrols = new List<OPTController>();

        public OPTController GetLightControl(int index)
        {
            if (LightCongtrols.Count>index)
            {
                return LightCongtrols[index];
            }
            else
            {
                return null;
            }
        }
        public void SetLightControls(List<OPTController> lightCongtrols)
        {
            LightCongtrols = lightCongtrols;
        }
    }

    public class PrescanRecipeData
    {

        [Category("基础参数"), DisplayName("主检行步距(mm)"), ReadOnly(true)]
        public double MainRowStepMM { get; set; } = 0;
        [Category("基础参数"), DisplayName("主检列步距(mm)"), ReadOnly(true)]
        public double MainColStepMM { get; set; } = 0;
        [Category("基础参数"), DisplayName("主检视野高度(mm)"), ReadOnly(true)]
        public double MainHeightMM { get; set; } = 0;
        [Category("基础参数"), DisplayName("主检视野宽度(mm)"), ReadOnly(true)]
        public double MainWidthMM { get; set; } = 0;

        public double MainInspectRotateAxis { get; set; } = 0;


        /// <summary>
        /// 配方扫描点
        /// </summary>
        public List<PublicFuctionMeth.ScanShotPoint> ShotPoints;
    }
   
}
