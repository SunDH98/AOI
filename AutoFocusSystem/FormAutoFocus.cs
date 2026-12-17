using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using HalconDotNet;

namespace AutoFocusSystem
{
    public partial class FormAutoFocusPlat : Form
    {
        public FormAutoFocusPlat(AutoFocusManage focus, CameraWorkOperator.CameraWorkOperator cameraWorkOperator,double rotateValue, double focusValue, Action<double> getFocusValue)
        {
            InitializeComponent();
            FocusManage = focus;
            FocusParam = focus.autoFocusParam;
            RotateValue = rotateValue;
            FocusValue = focusValue;
            GetFocusValue += getFocusValue;
            mCameraWorkOperator = cameraWorkOperator;
            mCameraWorkOperator.SubscribeDisplay(DispImg);

            Init();
        }


        AutoFocusParam FocusParam = new AutoFocusParam ();
        AutoFocusManage FocusManage = null;

        Focuser _Focuser;

        CameraWorkOperator.CameraWorkOperator mCameraWorkOperator;

        double RotateValue;
        double FocusValue;
        Action<double> GetFocusValue;
        public void Init()
        {

            List<MotionCard.FormMoveFocusInfo> focusInfos = new List<MotionCard.FormMoveFocusInfo>();
            focusInfos.Add(new MotionCard.FormMoveFocusInfo("主镜头高度", FocusValue));

            MotionCard.FormMove formMove = new MotionCard.FormMove();
            formMove.SetCardObj(FocusManage.mCard, RotateValue, focusInfos, (a, b) =>
            {
                if (GetFocusValue != null)
                {
                    GetFocusValue(b);
                }

            });
            formMove.Dock = DockStyle.Fill;
            formMove.Show();
            tbp_cardMove.Controls.Add(formMove);


            OPTC.FormSingleLightConfig singleLightConfig = new OPTC.FormSingleLightConfig(FocusManage.LightConfig, FocusParam.config);
            singleLightConfig.TopLevel = false;
            singleLightConfig.FormBorderStyle = FormBorderStyle.None;
            singleLightConfig.Dock = DockStyle.Fill;
            tbp_lightControl.Controls.Add(singleLightConfig);
            singleLightConfig.Show();

            ppgt_param.SelectedObject = FocusParam;
        }
        public void SetMainFocusValue(double value)
        {
            if (GetFocusValue != null)
            {
                GetFocusValue(value);
            }
        }
     
        bool StartRun=true;
        private void AutoFocusButton_Click(object sender, EventArgs e)
        {
            if (StartRun)
            {
                if (mCameraWorkOperator.IsFontCameraContinueShot())
                {
                    mCameraWorkOperator.CameraContinueShotControl(false);
                    Thread.Sleep(1000);
                }
                Task.Factory.StartNew(new Action(() =>
                    {
                        StartRun = false;
                        DateTime sDate = DateTime.Now;

                        if (FocusManage != null)
                        {
                            if (FocusParam.StartPointPosition == 0)
                            {
                                double startPoint = RecipeLibrary.RecipeData.Instance.recipeBasic.MeasureFocusPos;
                                FocusManage.AutoFocus(FocusParam, startPoint, hWindow_Final1);
                            }
                            else
                            {
                                double startPoint = FocusParam.StartPointPosition;
                                FocusManage.AutoFocus(FocusParam, startPoint, hWindow_Final1);
                            }

                        }
                        StartRun = true;
                        DateTime eDate = DateTime.Now;
                        MessageBox.Show("自动对焦时间:" + (eDate - sDate).TotalMilliseconds.ToString());
                    }));
            }
        }

        private void button_Model_Click(object sender, EventArgs e)
        {
            InspectionSystem.FormSimpleMatchForm formModel = new InspectionSystem.FormSimpleMatchForm(FocusParam.matchMeth.matchParamDir, FocusParam.matchMeth, FocusParam.mMatchClassType);
            formModel.A_UpdateMatchClassType += UpdateMatchClassType;
            formModel.ShowDialog();
        }
        public void UpdateMatchClassType(InspectionSystem.MatchMeths.MatchItem item, InspectionSystem.MatchMeths.MatchClassType type)
        {
            FocusParam.mMatchClassType = type;
            if (FocusParam.matchMeth != item)
            {
                FocusParam.matchMeth = item;
            }

            FocusParam.matchMeth.SaveParam();
        }
        private void btn_save_Click(object sender, EventArgs e)
        {
            FocusParam.SaveParam();
        }

        private void btn_ContinueDetect_Click(object sender, EventArgs e)
        {
            if (FocusManage.CameraObj==null)
            {
                MessageBox.Show("对焦相机对象为空");
                return;
            }

           
            if (btn_ContinueDetect.Text == "连续取图")
            {
                if (mCameraWorkOperator.CameraContinueShotControl(true))
                {
                    btn_ContinueDetect.Text = "采图中";
                }
                else
                {
                    btn_ContinueDetect.Text = "连续取图";
                }
            }
            else if (btn_ContinueDetect.Text == "采图中")
            {
                if (mCameraWorkOperator.CameraContinueShotControl(false))
                {
                    btn_ContinueDetect.Text = "采图中";
                }
                else
                {
                    btn_ContinueDetect.Text = "连续取图";
                }
              
            }

        }








        //#region 主检相机连续取图
        ///// <summary>
        ///// 主相机连续取图线程
        ///// </summary>
        //Task task_FontCameraGetImg;
        ///// <summary>
        ///// 主相机连续取图取消Token
        ///// </summary>
        //CancellationTokenSource canceltokenSourceFontCamera = new CancellationTokenSource();

        ///// <summary>
        ///// 正检相机连续取图状态
        ///// </summary>
        //bool CameraContinueShotFont = false;
        //public void StartFontContinueShot()
        //{
        //    if (CameraContinueShotFont)
        //    {
        //        Log.Info("正检相机连续采集中");
        //        return;
        //    }
        //    try
        //    {
        //        if (task_FontCameraGetImg != null)
        //        {
        //            task_FontCameraGetImg.Dispose();
        //        }

        //        canceltokenSourceFontCamera.Dispose();
        //        canceltokenSourceFontCamera = new CancellationTokenSource();
        //        task_FontCameraGetImg = new Task(new Action(() => FontCameraContinueShotFont(canceltokenSourceFontCamera.Token)), canceltokenSourceFontCamera.Token);
        //        task_FontCameraGetImg.Start();
        //        CameraContinueShotFont = true;
        //    }
        //    catch (Exception ex)
        //    {
        //        CameraContinueShotFont = false;
        //        Log.Info("开启正检相机连续采集中异常");
        //        Log.Exception(ex);
        //    }


        //}
        //public void EndFontContinueShot()
        //{
        //    try
        //    {
        //        if (canceltokenSourceFontCamera != null)
        //        {
        //            canceltokenSourceFontCamera.Cancel();
        //        }
        //        Thread.Sleep(100);
        //        FocusManage.LightConfig.SetWorkMode(2);
        //        FocusManage.CameraObj.SetProperty(CameraFactory.CameraProperty.TriggerMode, 0, CameraFactory.CameraTriggerMode.ExternalTrigger);
        //        Thread.Sleep(150);
        //        CameraContinueShotFont = false;
        //    }
        //    catch (Exception ex)
        //    {
        //        Log.Info("关闭正检相机连续采集中异常");
        //        Log.Exception(ex);

        //    }


        //}
        //public void FontCameraContinueShotFont(CancellationToken ct)
        //{
        //    while (true)
        //    {
        //        //task取消
        //        if (ct.IsCancellationRequested)
        //        {
        //            return;
        //        }
        //        CameraFactory.ImageStruct imageStruct = FocusManage.CameraObj.TakePhoto();
        //        HObject img;
        //        string errMsg = string.Empty;

        //        ImageConvertCenter.ImageConvertHelper.Instance.CameraImageConvert(FocusManage.CameraObj.config.CameraIndex, imageStruct, out img, out errMsg);
        //        if (errMsg != string.Empty)
        //        {
        //            Log.Error(errMsg);
        //        }
        //        hWindow_Final1.DispImage(img);
        //        img.Dispose();
        //    }
        //}
        //public bool IsFontCameraContinueShotFont()
        //{
        //    return CameraContinueShotFont;
        //}


        //#endregion

        public void DispImg(HObject img)
        {
            hWindow_Final1.DispImage(img);
        }

        private void btn_SnapDetect_Click(object sender, EventArgs e)
        {

            if (mCameraWorkOperator.IsFontCameraContinueShot())
            {
                mCameraWorkOperator.CameraContinueShotControl(false);
            }

            Thread.Sleep(100);
            mCameraWorkOperator.CameraReadyToSingleShot();
            if (mCameraWorkOperator.CameraSoftTrigger(FocusParam.config, out HObject img, out string mes))
            {
                hWindow_Final1.DispImage(img);
                img.Dispose();
            }
            else
            {
                MessageBox.Show(mes);
            }
        }

        private void btn_preFocus_Click(object sender, EventArgs e)
        {

        }

        private void FormAutoFocusPlat_FormClosed(object sender, FormClosedEventArgs e)
        {
            mCameraWorkOperator.UnsubscribeDisplay(DispImg);
        }
    }
}
