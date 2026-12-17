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
    public partial class FormFocuer : Form
    {
        public FormFocuer(Focuser focus,AutoFocusParam autoFocusParam, CameraWorkOperator.CameraWorkOperator cameraWorkOperator,double rotateValue, double focusValue, Action<double> getFocusValue)
        {
            InitializeComponent();
            _Focuser = focus;
            FocusParam=autoFocusParam;
            RotateValue = rotateValue;
            FocusValue = focusValue;
            GetFocusValue += getFocusValue;
            mCameraWorkOperator = cameraWorkOperator;
            mCameraWorkOperator.SubscribeDisplay(DispImg);

            Init();
        }

        AutoFocusParam FocusParam = new AutoFocusParam ();
        Focuser _Focuser = null;

        CameraWorkOperator.CameraWorkOperator mCameraWorkOperator;

        double RotateValue;
        double FocusValue;
        Action<double> GetFocusValue;
        public void Init()
        {
            List<MotionCard.FormMoveFocusInfo> focusInfos = new List<MotionCard.FormMoveFocusInfo>();
            focusInfos.Add(new MotionCard.FormMoveFocusInfo("主镜头高度", FocusValue));

            MotionCard.FormMove formMove = new MotionCard.FormMove();
            formMove.SetCardObj(_Focuser.mCard, RotateValue, focusInfos, (a, b) =>
            {
                if (GetFocusValue != null)
                {
                    GetFocusValue(b);
                }

            });
            formMove.Dock = DockStyle.Fill;
            formMove.Show();
            tbp_cardMove.Controls.Add(formMove);


            OPTC.FormSingleLightConfig singleLightConfig = new OPTC.FormSingleLightConfig(_Focuser.LightConfig, FocusParam.config);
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

                        if (_Focuser != null)
                        {
                            if (FocusParam.StartPointPosition == 0)
                            {
                                double startPoint = RecipeLibrary.RecipeData.Instance.recipeBasic.MeasureFocusPos;
                                _Focuser.AutoFocus(FocusParam, startPoint,out string mes, hWindow_Final1);
                            }
                            else
                            {
                                double startPoint = FocusParam.StartPointPosition;
                                _Focuser.AutoFocus(FocusParam, startPoint,out string mes, hWindow_Final1);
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
            if (_Focuser.CameraObj==null)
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
