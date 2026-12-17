using CameraFactory;
using HalconDotNet;
using MotionCard;
using OPTC;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;
using ViewWindow;
using WaferDisp;

namespace DualCameraCalibration
{
    public partial class FormDoubleCameraJudge : Form
    {
        public FormDoubleCameraJudge(CameraBase camera1, CameraBase camera2,MotionCardDevice motionCard,OPTController lightControl,Action<double,double> getCameraAxisDiff)
        {
            InitializeComponent();
        
       
            Camera1 = camera1;
            Camera2 = camera2;

            _MainCameraWorkOperator = new CameraWorkOperator.CameraWorkOperator(Camera1, lightControl);
            _SubCameraWorkOperator = new CameraWorkOperator.CameraWorkOperator(Camera2, lightControl);
            _MainCameraWorkOperator.SubscribeDisplay(DispImage1);
            _SubCameraWorkOperator.SubscribeDisplay(DispImage2);
            MotionCard = motionCard;
            LightControl = lightControl;

            RowAxis = MotionCard.ImageRowAxis;
            ColAxis = MotionCard.ImageColumnAxis;
            RowImageAxisDir = (int)MotionCard.RowAxisImageDirection;
            ColumnImageAxisDir = (int)MotionCard.ColumnAxisImageDirection;

            GetCameraAxisDiff += getCameraAxisDiff;

            singleLightConfig = new FormSingleLightConfig(lightControl, new LightConfig());
            singleLightConfig.TopLevel = false;
            singleLightConfig.FormBorderStyle = FormBorderStyle.None;
            singleLightConfig.Dock = DockStyle.Fill;
            pnl_lightForm.Controls.Add(singleLightConfig);
            singleLightConfig.Show();


            MotionCard.FormMove formMove = new MotionCard.FormMove();
            formMove.SetCardObj(motionCard);
            formMove.Dock = DockStyle.Fill;
            formMove.Show();
            pnl_move.Controls.Add(formMove);
        }

        public FormDoubleCameraJudge(CameraWorkOperator.CameraWorkOperator camera1, CameraWorkOperator.CameraWorkOperator camera2, MotionCardDevice motionCard, OPTController lightControl, Action<double, double> getCameraAxisDiff)
        {
            InitializeComponent();



            _MainCameraWorkOperator = camera1;
            _SubCameraWorkOperator = camera2;

            Camera1 = _MainCameraWorkOperator.GetCamera();
            Camera2 = _SubCameraWorkOperator.GetCamera();
            _MainCameraWorkOperator.SubscribeDisplay(DispImage1);
            _SubCameraWorkOperator.SubscribeDisplay(DispImage2);
            MotionCard = motionCard;
            LightControl = lightControl;

            RowAxis = MotionCard.ImageRowAxis;
            ColAxis = MotionCard.ImageColumnAxis;
            RowImageAxisDir = (int)MotionCard.RowAxisImageDirection;
            ColumnImageAxisDir = (int)MotionCard.ColumnAxisImageDirection;

            GetCameraAxisDiff += getCameraAxisDiff;

            singleLightConfig = new FormSingleLightConfig(lightControl, new LightConfig());
            singleLightConfig.TopLevel = false;
            singleLightConfig.FormBorderStyle = FormBorderStyle.None;
            singleLightConfig.Dock = DockStyle.Fill;
            pnl_lightForm.Controls.Add(singleLightConfig);
            singleLightConfig.Show();


            MotionCard.FormMove formMove = new MotionCard.FormMove();
            formMove.SetCardObj(motionCard);
            formMove.Dock = DockStyle.Fill;
            formMove.Show();
            pnl_move.Controls.Add(formMove);
        }

        public Action<double, double> GetCameraAxisDiff;

        CameraFactory.CameraBase Camera1;
        CameraFactory.CameraBase Camera2;

        CameraWorkOperator.CameraWorkOperator _MainCameraWorkOperator;
        CameraWorkOperator.CameraWorkOperator _SubCameraWorkOperator;

        OPTController LightControl;
        MotionCardDevice MotionCard;
        FormSingleLightConfig singleLightConfig;

        double Camera1Row;
        double Camera1Col;
      
        double Camera2Row;
        double Camera2Col;

        double CameraRowDiff;
        double CameraColDiff;

        int RowAxis = 0;
        int ColAxis = 0;
        int RowImageAxisDir = 1;
        int ColumnImageAxisDir = -1;
        public void DispImage1(HObject img)
        {
            hWindow_win1.DispImage(img);
        }
        public void DispImage2(HObject img)
        {
            hWindow_win2.DispImage(img);
        }
        #region MyRegion
        //#region 相机1连续取图
        ///// <summary>
        ///// 相机连续取图状态
        ///// </summary>
        //[XmlIgnore]
        //bool Camera1Continue = false;
        //public bool Camera1ContinueShotControl(bool isContinue)
        //{
        //    bool isShot = false;
        //    try
        //    {

        //        if (IsCamera1ContinueShotFont())
        //        {
        //            isShot = true;
        //        }

        //        if (!isContinue)
        //        {

        //            Camera1.SetProperty(CameraProperty.TriggerMode, 0, CameraTriggerMode.ExternalTrigger);
        //            EndCamera1ContinueShot();

        //            Log.Info("相机1已关闭连续采集.");
        //            Camera1Continue = false;
        //            return false;
        //        }
        //        if (isContinue && isShot)
        //        {
        //            Camera1.SetProperty(CameraProperty.TriggerMode, 0, CameraTriggerMode.ExternalTrigger);
        //            EndCamera1ContinueShot();
        //            Log.Info("相机1已关闭连续采集.");
        //            Camera1Continue = false;
        //            return false;
        //        }
        //        else
        //        {
        //            if (IsCamera1ContinueShotFont())
        //            {
        //                Camera1.SetProperty(CameraProperty.TriggerMode, 0, CameraTriggerMode.ExternalTrigger);
        //                EndCamera1ContinueShot();
        //            }
        //            else
        //            {
        //                LightControl.SetWorkMode(1);
        //                StartCamera1ContinueShot();
        //            }

        //            Log.Info("已开启相机1连续采集.");
        //            Camera1Continue = true;
        //            return true;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Log.Info("开启/关闭相机1连续采集异常." + ex.Message);
        //        Camera1Continue = false;
        //        return false;
        //    }

        //}
        //[XmlIgnore]
        //public Action<HObject> A_Camera1DispImg;
        ///// <summary>
        ///// 主相机连续取图线程
        ///// </summary>
        //[XmlIgnore]
        //Task task_Camera1GetImg;
        ///// <summary>
        ///// 主相机连续取图取消Token
        ///// </summary>
        //[XmlIgnore]
        //CancellationTokenSource canceltokenSourceCamera1 = new CancellationTokenSource();


        //public void StartCamera1ContinueShot()
        //{
        //    if (Camera1Continue)
        //    {
        //        Log.Info("相机1连续采集中");
        //        return;
        //    }
        //    try
        //    {
        //        if (task_Camera1GetImg != null)
        //        {
        //            task_Camera1GetImg.Dispose();
        //        }

        //        canceltokenSourceCamera1.Dispose();
        //        canceltokenSourceCamera1 = new CancellationTokenSource();
        //        task_Camera1GetImg = new Task(new Action(() => Camera1ContinueShotFont(canceltokenSourceCamera1.Token)), canceltokenSourceCamera1.Token);
        //        task_Camera1GetImg.Start();
        //        Camera1Continue = true;
        //    }
        //    catch (Exception ex)
        //    {
        //        Camera1Continue = false;
        //        Log.Info("相机1连续采集中异常");
        //        Log.Exception(ex);
        //    }


        //}
        //public void EndCamera1ContinueShot()
        //{
        //    try
        //    {
        //        if (canceltokenSourceCamera1 != null)
        //        {
        //            canceltokenSourceCamera1.Cancel();
        //        }
        //        Thread.Sleep(100);
        //        LightControl.SetWorkMode(2);
        //        Camera1.SetProperty(CameraProperty.TriggerMode, 0, CameraTriggerMode.ExternalTrigger);
        //        Thread.Sleep(150);
        //        Camera1Continue = false;
        //    }
        //    catch (Exception ex)
        //    {
        //        Log.Info("关闭相机1连续采集中异常");
        //        Log.Exception(ex);

        //    }


        //}
        //public void Camera1ContinueShotFont(CancellationToken ct)
        //{
        //    while (true)
        //    {
        //        Thread.Sleep(300);
        //        //task取消
        //        if (ct.IsCancellationRequested)
        //        {
        //            return;
        //        }
        //        ImageStruct imageStruct = Camera1.TakePhoto();
        //        HObject img;
        //        string errMsg = string.Empty;

        //        ImageConvertCenter.ImageConvertHelper.Instance.CameraImageConvert(Camera1.config.CameraIndex, imageStruct, out img, out errMsg);
        //        if (errMsg != string.Empty)
        //        {
        //            Log.Error(errMsg);
        //        }
        //        if (A_Camera1DispImg != null)
        //        {
        //            A_Camera1DispImg(img);
        //        }

        //        img.Dispose();
        //    }
        //}
        //public bool IsCamera1ContinueShotFont()
        //{
        //    return Camera1Continue;
        //}
        //#endregion

        //#region 相机2连续取图
        ///// <summary>
        ///// 相机连续取图状态
        ///// </summary>
        //[XmlIgnore]
        //bool Camera2Continue = false;
        //public bool Camera2ContinueShotControl(bool isContinue)
        //{
        //    bool isShot = false;
        //    try
        //    {

        //        if (IsCamera2ContinueShotFont())
        //        {
        //            isShot = true;
        //        }

        //        if (!isContinue)
        //        {

        //            Camera2.SetProperty(CameraProperty.TriggerMode, 0, CameraTriggerMode.ExternalTrigger);
        //            EndCamera2ContinueShot();

        //            Log.Info("相机2已关闭连续采集.");
        //            Camera2Continue = false;
        //            return false;
        //        }
        //        if (isContinue && isShot)
        //        {
        //            Camera2.SetProperty(CameraProperty.TriggerMode, 0, CameraTriggerMode.ExternalTrigger);
        //            EndCamera2ContinueShot();
        //            Log.Info("相机2已关闭连续采集.");
        //            Camera2Continue = false;
        //            return false;
        //        }
        //        else
        //        {
        //            if (IsCamera2ContinueShotFont())
        //            {
        //                Camera2.SetProperty(CameraProperty.TriggerMode, 0, CameraTriggerMode.ExternalTrigger);
        //                EndCamera2ContinueShot();
        //            }
        //            else
        //            {
        //                LightControl.SetWorkMode(1);
        //                StartCamera2ContinueShot();
        //            }

        //            Log.Info("已开启相机2连续采集.");
        //            Camera2Continue = true;
        //            return true;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Log.Info("开启/关闭相机2连续采集异常." + ex.Message);
        //        Camera2Continue = false;
        //        return false;
        //    }

        //}
        //[XmlIgnore]
        //public Action<HObject> A_Camera2DispImg;
        ///// <summary>
        ///// 主相机连续取图线程
        ///// </summary>
        //[XmlIgnore]
        //Task task_Camera2GetImg;
        ///// <summary>
        ///// 主相机连续取图取消Token
        ///// </summary>
        //[XmlIgnore]
        //CancellationTokenSource canceltokenSourceCamera2 = new CancellationTokenSource();


        //public void StartCamera2ContinueShot()
        //{
        //    if (Camera2Continue)
        //    {
        //        Log.Info("相机2连续采集中");
        //        return;
        //    }
        //    try
        //    {
        //        if (task_Camera2GetImg != null)
        //        {
        //            task_Camera2GetImg.Dispose();
        //        }

        //        canceltokenSourceCamera2.Dispose();
        //        canceltokenSourceCamera2 = new CancellationTokenSource();
        //        task_Camera2GetImg = new Task(new Action(() => Camera2ContinueShotFont(canceltokenSourceCamera2.Token)), canceltokenSourceCamera2.Token);
        //        task_Camera2GetImg.Start();
        //        Camera2Continue = true;
        //    }
        //    catch (Exception ex)
        //    {
        //        Camera2Continue = false;
        //        Log.Info("相机2连续采集中异常");
        //        Log.Exception(ex);
        //    }


        //}
        //public void EndCamera2ContinueShot()
        //{
        //    try
        //    {
        //        if (canceltokenSourceCamera2 != null)
        //        {
        //            canceltokenSourceCamera2.Cancel();
        //        }
        //        Thread.Sleep(100);
        //        LightControl.SetWorkMode(2);
        //        Camera2.SetProperty(CameraProperty.TriggerMode, 0, CameraTriggerMode.ExternalTrigger);
        //        Thread.Sleep(150);
        //        Camera2Continue = false;
        //    }
        //    catch (Exception ex)
        //    {
        //        Log.Info("关闭相机2连续采集中异常");
        //        Log.Exception(ex);

        //    }


        //}
        //public void Camera2ContinueShotFont(CancellationToken ct)
        //{
        //    while (true)
        //    {
        //        Thread.Sleep(300);
        //        //task取消
        //        if (ct.IsCancellationRequested)
        //        {
        //            return;
        //        }
        //        ImageStruct imageStruct = Camera2.TakePhoto();
        //        HObject img;
        //        string errMsg = string.Empty;

        //        ImageConvertCenter.ImageConvertHelper.Instance.CameraImageConvert(Camera2.config.CameraIndex, imageStruct, out img, out errMsg);
        //        if (errMsg != string.Empty)
        //        {
        //            Log.Error(errMsg);
        //        }
        //        if (A_Camera2DispImg != null)
        //        {
        //            A_Camera2DispImg(img);
        //        }

        //        img.Dispose();
        //    }
        //}
        //public bool IsCamera2ContinueShotFont()
        //{
        //    return Camera2Continue;
        //}
        //#endregion
        #endregion


        private void btn_continue1_Click(object sender, EventArgs e)
        {
            if (_MainCameraWorkOperator != null)
            {
                if (btn_continue1.Text == "连续采图")
                {
                    if (_MainCameraWorkOperator.CameraContinueShotControl(true))
                    {
                        btn_continue1.Text = "采图中";
                    }
                    else
                    {
                        btn_continue1.Text = "连续采图";
                    }
                }
                else
                {
                    if (_MainCameraWorkOperator.CameraContinueShotControl(false))
                    {
                        btn_continue1.Text = "采图中";
                    }
                    else
                    {
                        btn_continue1.Text = "连续采图";
                    }
                }
            }

        }

        private void btn_continue2_Click(object sender, EventArgs e)
        {
            if (_SubCameraWorkOperator != null)
            {
                if (btn_continue2.Text == "连续采图")
                {
                    if (_SubCameraWorkOperator.CameraContinueShotControl(true))
                    {
                        btn_continue2.Text = "采图中";
                    }
                    else
                    {
                        btn_continue2.Text = "连续采图";
                    }
                }
                else
                {
                    if (_SubCameraWorkOperator.CameraContinueShotControl(false))
                    {
                        btn_continue2.Text = "采图中";
                    }
                    else
                    {
                        btn_continue2.Text = "连续采图";
                    }
                }
            }

        }
        bool moveing = false;
        private void hWindow_win1_SignalClick(object sender, HMouseEventArgs e)
        {
            //Y row, X col
            Point clickPos = new Point((int)e.Y, (int)e.X);
            HTuple width = new HTuple();
            HTuple height = new HTuple();
            if (!moveing)
            {
                moveing = true;
                this.BeginInvoke(new Action(() =>
                {
                    if (e.Button == MouseButtons.Left)
                    {
                        try
                        {
                            width.Dispose(); height.Dispose();
                            hWindow_win1.Image.GetImageSize(out width, out height);
                            double distX, distY;
                            distX = clickPos.X - (height / 2);
                            distY = clickPos.Y - (width / 2);


                            double pixelSize = Camera1.config.PixelRate;
                            MotionCard._Card.MoveAxisToReletive(RowAxis, -RowImageAxisDir * distX * pixelSize, 20);
                            MotionCard._Card.MoveAxisToReletive(ColAxis, -ColumnImageAxisDir * distY * pixelSize, 20);
                            MotionCard._Card.WaitAllAxisStop(100000);

                            Thread.Sleep(500);
                            double pos = 0;
                            MotionCard._Card.GetAxisPosition(RowAxis, ref pos);
                            Camera1Row = pos;
                            lbl_camera1Row.Text = "RowAxis:" + pos.ToString();
                            MotionCard._Card.GetAxisPosition(ColAxis, ref pos);
                            Camera1Col = pos;
                            lbl_camera1Col.Text = "ColAxis:" + pos.ToString();

                            moveing = false;
                        }
                        catch
                        {
                            moveing = false;
                        }
                    }
                    moveing = false;
                }));
            }
            width.Dispose();
            height.Dispose();
        }

        private void hWindow_win2_SignalClick(object sender, HMouseEventArgs e)
        {
            //Y row, X col
            Point clickPos = new Point((int)e.Y, (int)e.X);
            HTuple width = new HTuple();
            HTuple height = new HTuple();
            if (!moveing)
            {
                moveing = true;
                this.BeginInvoke(new Action(() =>
                {
                    if (e.Button == MouseButtons.Left)
                    {
                        try
                        {
                            width.Dispose(); height.Dispose();
                            hWindow_win2.Image.GetImageSize(out width, out height);
                            double distX, distY;
                            distX = clickPos.X - (height / 2);
                            distY = clickPos.Y - (width / 2);


                            double pixelSize = Camera2.config.PixelRate;
                            MotionCard._Card.MoveAxisToReletive(RowAxis, -RowImageAxisDir * distX * pixelSize,50);
                            MotionCard._Card.MoveAxisToReletive(ColAxis, -ColumnImageAxisDir * distY * pixelSize, 50);
                            MotionCard._Card.WaitAllAxisStop(100000);
                            Thread.Sleep(500);
                            double pos = 0;
                            MotionCard._Card.GetAxisPosition(RowAxis, ref pos);
                            Camera2Row = pos;
                            lbl_camera2Row.Text = "RowAxis:" + pos.ToString();
                            MotionCard._Card.GetAxisPosition(ColAxis, ref pos);
                            Camera2Col=pos;
                            lbl_camera2Col.Text = "ColAxis:" + pos.ToString();

                            moveing = false;
                        }
                        catch
                        {
                            moveing = false;
                        }
                    }
                    moveing = false;
                }));
            }
            width.Dispose();
            height.Dispose();
        }

        private void btn_getDiff_Click(object sender, EventArgs e)
        {
            CameraRowDiff = (Camera2Row - Camera1Row);
            CameraColDiff = (Camera2Col - Camera1Col);

            lbl_diffRow.Text = CameraRowDiff.ToString();
            lbl_diffCol.Text = CameraColDiff.ToString();

            if (GetCameraAxisDiff!=null)
            {
                GetCameraAxisDiff(CameraRowDiff, CameraColDiff);
            }
        }

        private void FormDoubleCameraJudge_FormClosing(object sender, FormClosingEventArgs e)
        {
            _MainCameraWorkOperator.CameraContinueShotControl(false);
            _SubCameraWorkOperator.CameraContinueShotControl(false);
            _MainCameraWorkOperator.UnsubscribeDisplay(DispImage1);
            _SubCameraWorkOperator.UnsubscribeDisplay(DispImage2);
            Thread.Sleep(100);
        }
    }
}
