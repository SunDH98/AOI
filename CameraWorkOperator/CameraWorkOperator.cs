using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CameraFactory;
using OPTC;
using HalconDotNet;

namespace CameraWorkOperator
{
    public class CameraWorkOperator
    {
        public CameraWorkOperator(CameraBase cameraBase,OPTController lightController)
        {
            mCameraBase = cameraBase;
            mLightController = lightController;
        }
        public string Name { get; set; }

        bool IsChangeConfigParamWithOtherRoad { get; set; } = false;


        CameraBase mCameraBase;
        OPTController mLightController;
        CameraAppendParamSet mCameraAppendParamSet;
        Action<HObject> DisplayImage;
        public void SubscribeDisplay(Action<HObject> action)
        {
            DisplayImage += action;
        }
       
        public void UnsubscribeDisplay(Action<HObject> action)
        {
            DisplayImage -= action;
        }
        public CameraBase GetCamera()
        {
            return mCameraBase;
        }

        /// <summary>
        /// 相机连续取图状态
        /// </summary>
        bool CameraContinueShot = false;

        public bool CameraContinueShotControl(bool isContinue,int lightValue=-1,int lightIndex=-1)
        {
            bool isShot = false;
            try
            {
                if (IsFontCameraContinueShotFont())
                {
                    isShot = true;
                }
                if (JudgeCameraConfigState())
                {
                    if (!SetCameraOffsetConfigParam(out string mes, mCameraAppendParamSet, true))
                    {
                        Log.Info(mes);
                        return false;
                    }  
                }

                if (!isContinue)
                {

                    mCameraBase.SetProperty(CameraProperty.TriggerMode, 0, CameraTriggerMode.ExternalTrigger);
                    EndFontContinueShot();

                    Log.Info(Name + "已关闭连续采集.");
                    CameraContinueShot = false;
                    return false;
                }
                if (isContinue && isShot)
                {
                    mCameraBase.SetProperty(CameraProperty.TriggerMode, 0, CameraTriggerMode.ExternalTrigger);
                    EndFontContinueShot();

                    Log.Info(Name + "已关闭连续采集.");
                    CameraContinueShot = false;
                    return false;
                }
                else
                {

                    if (IsFontCameraContinueShotFont())
                    {
                        mCameraBase.SetProperty(CameraProperty.TriggerMode, 0, CameraTriggerMode.ExternalTrigger);
                        EndFontContinueShot();
                    }
                    else
                    {
                        if (lightValue!=-1&&lightIndex!=-1)
                        {
                            mLightController.SoftTrigger(lightValue ,lightIndex);
                        }
                        else
                        {
                            mLightController.SoftTrigger(OPTC.LightGroupType.正检, 1);
                        }
                        
                        StartFontContinueShot(lightValue,lightIndex);
                    }

                    Log.Info(Name+"已开启连续采集.");
                    CameraContinueShot = true;
                    return true;
                }
            }
            catch (Exception ex)
            {
                Log.Info(Name+"开启/关闭相机连续采集异常." + ex.Message);
                CameraContinueShot = false;
                return false;
            }

        }
        public bool IsFontCameraContinueShot()
        {
            return CameraContinueShot;
        }

  
        #region 主检相机连续取图
        /// <summary>
        /// 主相机连续取图线程
        /// </summary>
        Task task_FontCameraGetImg;
        /// <summary>
        /// 主相机连续取图取消Token
        /// </summary>
        CancellationTokenSource canceltokenSourceFontCamera = new CancellationTokenSource();

        /// <summary>
        /// 正检相机连续取图状态
        /// </summary>
        bool CameraContinueShotFont = false;
         void StartFontContinueShot(int lightValue=-1,int lightIndex=-1)
        {
            if (CameraContinueShotFont)
            {
                Log.Info(Name+ "相机连续采集中");
                return;
            }
            try
            {
                if (task_FontCameraGetImg != null)
                {
                    task_FontCameraGetImg.Dispose();
                }
                canceltokenSourceFontCamera.Dispose();
                canceltokenSourceFontCamera = new CancellationTokenSource();
                task_FontCameraGetImg = new Task(new Action(() => FontCameraContinueShotFont(canceltokenSourceFontCamera.Token)), canceltokenSourceFontCamera.Token);
                task_FontCameraGetImg.Start();
                CameraContinueShotFont = true;
            }
            catch (Exception ex)
            {
                CameraContinueShotFont = false;
                Log.Info("开启"+ Name + "相机连续采集中异常");
                Log.Exception(ex);
            }


        }
         void EndFontContinueShot()
        {
            try
            {
                if (canceltokenSourceFontCamera != null)
                {
                    canceltokenSourceFontCamera.Cancel();
                }
                Thread.Sleep(100);
                mLightController.SetWorkMode(2);
                mCameraBase.SetProperty(CameraProperty.TriggerMode, 0, CameraTriggerMode.ExternalTrigger);
                Thread.Sleep(150);
                CameraContinueShotFont = false;
            }
            catch (Exception ex)
            {
                Log.Info("关闭"+ Name + "相机连续采集中异常");
                Log.Exception(ex);

            }


        }
         void FontCameraContinueShotFont(CancellationToken ct)
        {
            while (true)
            {
                //task取消
                if (ct.IsCancellationRequested)
                {
                    return;
                }
                ImageStruct imageStruct = mCameraBase.TakePhoto();
                if (imageStruct.bytes.Length == 0)
                {
                    Log.Error(mCameraBase.config.CameraName + "软触发图像数据为空！！");
                    Thread.Sleep(3000);
                    continue;
                }
                HObject img;
                string errMsg = string.Empty;
               
                ImageConvertCenter.ImageConvertHelper.Instance.CameraImageConvert(mCameraBase.config.CameraIndex, imageStruct, out img, out errMsg);
                if (errMsg != string.Empty)
                {
                    Log.Error(errMsg);
                }
                if (DisplayImage != null)
                {
                    DisplayImage(img);
                }

                img.Dispose();


            }
        }
        public bool IsFontCameraContinueShotFont()
        {
            return CameraContinueShotFont;
        }
        #endregion


        public void CameraReadyToSingleShot()
        {
            mCameraBase.SetProperty(CameraProperty.TriggerMode, 1, CameraTriggerMode.ExternalTrigger);
            mLightController.SetWorkMode(2);
            mLightController.ResSeq();
        }

        public bool CameraSoftTrigger(LightConfig lightConfig, out HObject image, out string mes, bool turnOffLight = false)
        {
            mes = "";
            image = null;
            try
            {
                if (JudgeCameraConfigState())
                {
                    if (!SetCameraOffsetConfigParam(out mes, mCameraAppendParamSet, true))
                    {
                        return false;
                    }

                }


                if (!mLightController.SoftTrigger(lightConfig, out mes))
                {
                    Log.Error(mCameraBase.config.CameraName + "光控触发失败" + "||" + mes);
                    return false;

                }
                ImageStruct imageStruct = mCameraBase.TakePhoto();

                if (turnOffLight)
                {
                    mLightController.TurnOffAll();
                }
                if (imageStruct.bytes.Length == 0)
                {
                    mes += mCameraBase.config.CameraName + "软触发获取图像数据为空";
                    return false;
                }

                string errMsg = string.Empty;
                if (!ImageConvertCenter.ImageConvertHelper.Instance.CameraImageConvert(mCameraBase.config.CameraIndex, imageStruct, out image, out errMsg))
                {
                    mes += mCameraBase.config.CameraName + "转码失败" + errMsg;
                }

                return true;
            }
            catch (Exception ex)
            {
                mes += mCameraBase.config.CameraName + "软触发出现异常" + ex.Message;
                return false;
            }

        }

        public bool CameraSingleShot(out HObject image, out string mes, bool turnOffLight = false)
        {
            mes = "";
            image = null;
            try
            {
                if (JudgeCameraConfigState())
                {
                    if (!SetCameraOffsetConfigParam(out mes, mCameraAppendParamSet, true))
                    {
                        return false;
                    }

                }
        
                ImageStruct imageStruct = mCameraBase.TakePhoto();

                if (turnOffLight)
                {
                    mLightController.TurnOffAll();
                }
                if (imageStruct.bytes.Length == 0)
                {
                    mes += mCameraBase.config.CameraName + "软触发获取图像数据为空";
                    return false;
                }

                string errMsg = string.Empty;
                if (!ImageConvertCenter.ImageConvertHelper.Instance.CameraImageConvert(mCameraBase.config.CameraIndex, imageStruct, out image, out errMsg))
                {
                    mes += mCameraBase.config.CameraName + "转码失败" + errMsg;
                }

                return true;
            }
            catch (Exception ex)
            {
                mes += mCameraBase.config.CameraName + "软触发出现异常" + ex.Message;
                return false;
            }

        }


        public bool CameraSoftTriggers(List<LightConfig> lightConfig, out List<HObject> image, out string mes, bool turnOffLight = false)
        {
            mes = "";
            image = new List<HObject>();
            try
            {
                if (JudgeCameraConfigState())
                {
                    if (!SetCameraOffsetConfigParam(out mes, mCameraAppendParamSet, true))
                    {
                        return false;
                    }

                }

                foreach (LightConfig item in lightConfig)
                {
                    if (!mLightController.SoftTrigger(item, out mes))
                    {
                        Log.Error(mCameraBase.config.CameraName + "光控触发失败" + "||" + mes);
                        return false;

                    }
                    ImageStruct imageStruct = mCameraBase.TakePhoto();

                
                    if (imageStruct.bytes.Length == 0)
                    {
                        mes += mCameraBase.config.CameraName + "软触发获取图像数据为空";
                        return false;
                    }
                    HObject img;
                    string errMsg = string.Empty;
                    if (!ImageConvertCenter.ImageConvertHelper.Instance.CameraImageConvert(mCameraBase.config.CameraIndex, imageStruct, out img, out errMsg))
                    {
                        mes += mCameraBase.config.CameraName + "转码失败" + errMsg;
                    }
                    image.Add(img);
                }
                if (turnOffLight)
                {
                    mLightController.TurnOffAll();
                }
                if (image.Count!= lightConfig.Count)
                {
                    mes += "采集到的图像数目不对！" + image.Count;
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                mes += mCameraBase.config.CameraName + "软触发出现异常" + ex.Message;
                return false;
            }

        }
        public bool SetCameraOffsetConfigParam(out string mes, CameraAppendParamSet cameraAppendParamSet = null, bool isRecipeChange = false)
        {
            mes = "";
     
            if (mCameraBase is IAppendConfigSet)
            {
                if (cameraAppendParamSet!=null)
                {
                    if (cameraAppendParamSet.Enable)
                    {

                        if (!((IAppendConfigSet)mCameraBase).AppendConfigSet(AppendParam.增益, cameraAppendParamSet.AppendGainValue, out mes))
                        {
                            return false;
                        }


                        if (!((IAppendConfigSet)mCameraBase).AppendConfigSet(AppendParam.曝光, cameraAppendParamSet.AppendExposureValue, out mes))
                        {
                            return false;
                        }
                        Log.Debug("相机参数进行改动:" + "增益_" + cameraAppendParamSet.AppendGainValue + "||曝光:" + cameraAppendParamSet.AppendExposureValue);
                    }
                    else
                    {
                        if (!((IAppendConfigSet)mCameraBase).InitConfigSet(out mes))
                        {
                            return false;
                        }
                        Log.Debug("相机参数初始化");
                    }
                }
                else
                {
                    if (!((IAppendConfigSet)mCameraBase).InitConfigSet(out mes))
                    {
                        return false;
                    }
                    Log.Debug("相机参数初始化");
                }
                
            }
            else
            {
                Log.Error(mCameraBase.config.CameraType + "未实现相机参数补偿功能");
            }
            if (isRecipeChange)
            {
                mCameraAppendParamSet = cameraAppendParamSet;
                IsChangeConfigParamWithOtherRoad = false;
            }
            else
            {
                IsChangeConfigParamWithOtherRoad = true;
            }
            return true;
        }
        public bool JudgeCameraConfigState()
        {
            return IsChangeConfigParamWithOtherRoad;
        }
    }
}
