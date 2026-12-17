using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SubInspectStation.Station;
using SubInspectStation.Models;
using SubInspectStation.Param;
using MotionCard;
using HalconDotNet;
using OPTC;
using System.Threading;

namespace SubInspectStation.View
{
    public partial class ReviewStationView : UserControl
    {
        public ReviewStationView(ReviewStation station)
        {
            InitializeComponent();
            _Station = station;
            _DevicesCol = _Station.GetDeviceCol();
            _WorkerParam = station.GetWorkParam() as ReviewWorkerParam;
            Init();
        }
        ReviewStation _Station;
        DevicesCol _DevicesCol;
        ReviewWorkerParam _WorkerParam;
        FormSingleLightConfig _FormSingleLightConfig;
       

        List<FormMoveFocusInfo> _FormMoveFocusInfos = new List<FormMoveFocusInfo>();

        BindingList<PublicFuctionMeth.ImageInfo> _MainImages = new BindingList<PublicFuctionMeth.ImageInfo>();
      
        FormMove formMove;
  
        void Init()
        {
            formMove = new FormMove();


            formMove.Dock = DockStyle.Fill;

            _FormMoveFocusInfos.Clear();
            _FormMoveFocusInfos.Add(new FormMoveFocusInfo("主相机高度", _WorkerParam.MainFocusAxisValue));

            formMove.SetCardObj(_Station.GetDeviceCol().mCard, 0, _FormMoveFocusInfos, (a, b) =>
            {
                _WorkerParam.MainFocusAxisValue = b;
            });

            formMove.Show();
            tbp_move.Controls.Add(formMove);

            _FormSingleLightConfig = new FormSingleLightConfig(_DevicesCol.lightConfig, _WorkerParam._MainLightConfigs);
            _FormSingleLightConfig.TopLevel = false;
            _FormSingleLightConfig.FormBorderStyle = FormBorderStyle.None;
            _FormSingleLightConfig.Dock = DockStyle.Fill;
            tbp_lightControl.Controls.Add(_FormSingleLightConfig);
            _FormSingleLightConfig.Show(); 

            _DevicesCol._SubCameraOperator.SubscribeDisplay(DispSubImage);

            ppgt_cryFuctionParam.SelectedObject = _WorkerParam;

        }
        public void DispSubImage(HObject img)
        {
            hw_sub.DispImage(img);
        }

        private void Btn_continueMain_Click(object sender, EventArgs e)
        {
            if (_DevicesCol._SubCameraOperator != null)
            {
                if (btn_continueMain.Text == "连续采图")
                {
                    if (_DevicesCol._SubCameraOperator.CameraContinueShotControl(true))
                    {
                        btn_continueMain.Text = "采图中";
                    }
                    else
                    {
                        btn_continueMain.Text = "连续采图";
                    }
                }
                else
                {
                    if (_DevicesCol._SubCameraOperator.CameraContinueShotControl(false))
                    {
                        btn_continueMain.Text = "采图中";
                    }
                    else
                    {
                        btn_continueMain.Text = "连续采图";
                    }
                }
            }
        }

        private void Btn_snapMain_Click(object sender, EventArgs e)
        {

            if (_DevicesCol._SubCameraOperator.IsFontCameraContinueShot())
            {
                _DevicesCol._SubCameraOperator.CameraContinueShotControl(false);
            }

            Thread.Sleep(100);
            _DevicesCol._SubCameraOperator.CameraReadyToSingleShot();
            if (_DevicesCol._SubCameraOperator.CameraSoftTrigger(_WorkerParam._MainLightConfigs, out HObject img, out string mes, true))
            {

                hw_sub.DispImage(img);
                img.Dispose();
            }
            else
            {
                MessageBox.Show(mes);
            }

        }

        private void Btn_focusSet_Click(object sender, EventArgs e)
        {
            AutoFocusSystem.FormFocuer FocusForm = new AutoFocusSystem.FormFocuer(_Station.Focuser, _WorkerParam._AutoFocusParam, _Station.GetDeviceCol()._SubCameraOperator, 0, _WorkerParam.MainFocusAxisValue, (value) =>
            {
                _WorkerParam.MainFocusAxisValue = value;
            }); ;
            FocusForm.Show();
            FocusForm.Dock = DockStyle.Fill;
        }
    }
}
