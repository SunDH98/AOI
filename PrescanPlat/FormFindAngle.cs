using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HalconDotNet;
using OPTC;

namespace PrescanPlat
{
    public partial class FormFindAngle : Form
    {
        public FormFindAngle(PrescanHelper preScanHelper)
        {
            InitializeComponent();
            globalPreScanHelper = preScanHelper;

           
            globalFindAngle = preScanHelper.globalPrescanParam.globalAngleWafer;
            Init();
        }
        PrescanHelper globalPreScanHelper;
        FormSingleLightConfig singleLightConfig;
        FindAngleMeth globalFindAngle;
        /// <summary>
        /// 展示图片
        /// </summary>
        HObject DispImage = new HObject();
        public void DisposeData()
        {
            if (globalPreScanHelper.IsFindWaferCameraContinueShotFont())
            {
                if (globalPreScanHelper.FindWaferCameraContinueShotControl(false))
                {
                    btn_continue.Text = "采图中";
                }
                else
                {
                    btn_continue.Text = "连续采图";
                }
            }

            DispImage?.Dispose();
       
        }
        public void Init()
        {
            if (globalFindAngle!=null)
            {
                if (globalPreScanHelper.globalDeviceCol.GetLightControl(globalPreScanHelper.globalPrescanHelperParam.FindAngleLightControlIndex)!=null)
                {
                    singleLightConfig = new FormSingleLightConfig(globalPreScanHelper.globalDeviceCol.GetLightControl(globalPreScanHelper.globalPrescanHelperParam.FindAngleLightControlIndex), globalFindAngle.param.lightConfig);
                    singleLightConfig.TopLevel = false;
                    singleLightConfig.FormBorderStyle = FormBorderStyle.None;
                    singleLightConfig.Dock = DockStyle.Fill;
                    pnl_lightForm.Controls.Add(singleLightConfig);
                    singleLightConfig.Show();
                }
            

                ppgt_param.SelectedObject = globalFindAngle.param;

            }
          

        }
        public void UpdateConfig()
        {
            globalFindAngle = globalPreScanHelper.globalPrescanParam.globalAngleWafer;
            singleLightConfig.RecipeChange(globalPreScanHelper.globalPrescanParam.globalAngleWafer.param.lightConfig);
        }
      

        private void btn_continue_Click(object sender, EventArgs e)
        {

            if (btn_continue.Text == "连续采图")
            {
                if (globalPreScanHelper.FindAngleCameraContinueShotControl(true))
                {
                    btn_continue.Text = "采图中";
                }
                else
                {
                    btn_continue.Text = "连续采图";
                }
            }
            else
            {
                if (globalPreScanHelper.FindAngleCameraContinueShotControl(false))
                {
                    btn_continue.Text = "采图中";
                }
                else
                {
                    btn_continue.Text = "连续采图";
                }
            }

        }

        private void btn_snap_Click(object sender, EventArgs e)
        {
            if (globalPreScanHelper.IsFindAngleCameraContinueShotFont())
            {
                MessageBox.Show("转正相机连续采图中，无法取单帧");
                return;
            }
            DispImage.Dispose();
            globalPreScanHelper.CameraShotPhoto(globalPreScanHelper.globalDeviceCol.FindAngleCamera, globalPreScanHelper.globalPrescanHelperParam.FindAngleLightControlIndex, globalPreScanHelper.globalPrescanParam.globalAngleWafer.param.lightConfig, OPTC.LightGroupType.预扫定位, out DispImage);
            hWindow_main.DispImage(DispImage);
        }

        public void DispImg(HObject img)
        {
            hWindow_main.DispImage(img);
        }

     

        private void btn_loadImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "图像文件(*.bmp)|*.bmp|图像文件(*.raw)|*.raw";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                System.IO.FileInfo file = new System.IO.FileInfo(ofd.FileName);
                if (file.Extension == ".bmp")
                {
                    DispImage.Dispose();
                    HOperatorSet.ReadImage(out DispImage, file.FullName);
                }
                else if (file.Extension == ".raw")
                {
                    byte[] bytes = null;
                    int nLength = 0;
                    string errMsg = string.Empty;
                    if (!ImageConvertCenter.ImageConvertHelper.Instance.ReadBytes(ref bytes, ref nLength, file.FullName, out errMsg))
                    {
                        MessageBox.Show(errMsg);
                        return;
                    }

                    DispImage.Dispose();
                    int ImgWidth = ImageConvertCenter.ImageConvertHelper.Instance.GetParam(globalPreScanHelper.globalDeviceCol.FindAngleCamera.config.CameraIndex).ImgWidth;
                    int ImgHeight = ImageConvertCenter.ImageConvertHelper.Instance.GetParam(globalPreScanHelper.globalDeviceCol.FindAngleCamera.config.CameraIndex).ImgHeight;
                    if (!ImageConvertCenter.ImageConvertHelper.Instance.CameraImageConvert(globalPreScanHelper.globalDeviceCol.FindAngleCamera.config.CameraIndex, bytes, ImgWidth, ImgHeight, out DispImage, out errMsg))
                    {
                        MessageBox.Show(errMsg);
                        return;
                    }
                }

                hWindow_main.DispImage(DispImage);
            }
        }

        private void btn_config_Click(object sender, EventArgs e)
        {
            InspectionSystem.FormSimpleMatchForm formModel = new InspectionSystem.FormSimpleMatchForm(globalFindAngle.globalMatchMeth.matchParamDir, globalFindAngle.globalMatchMeth, globalFindAngle.param.mMatchClassType);
            formModel.A_UpdateMatchClassType += UpdateMatchClassType;
            formModel.ShowDialog();
        }
        public void UpdateMatchClassType(InspectionSystem.MatchMeths.MatchItem item, InspectionSystem.MatchMeths.MatchClassType type)
        {
            globalFindAngle.param.mMatchClassType = type;
            if (globalFindAngle.globalMatchMeth != item)
            {
                globalFindAngle.globalMatchMeth = item;
            }

            globalFindAngle.globalMatchMeth.SaveParam();
        }

        private void btn_loca_Click(object sender, EventArgs e)
        {
            InspectionSystem.MatchMeths.MatchResult matchResult = new InspectionSystem.MatchMeths.MatchResult();
            globalFindAngle.globalMatchMeth.StartMatchOnly(DispImage, ref matchResult, "All");
            HObject countor = globalFindAngle.globalMatchMeth.GetShapeModelContour();
            HObject cryRegion = new HObject();

            string mes = "";
            HTuple mat2d = new HTuple();
            for (int i = 0; i < matchResult.matchPoint.Count; i++)
            {
                mat2d.Dispose();
                HOperatorSet.HomMat2dIdentity(out mat2d);
                HOperatorSet.HomMat2dRotate(mat2d, matchResult.matchPoint[i].Angle, 0, 0, out mat2d);
                HOperatorSet.HomMat2dTranslate(mat2d, matchResult.matchPoint[i].Row, matchResult.matchPoint[i].Col, out mat2d);
                cryRegion.Dispose();
                HOperatorSet.AffineTransContourXld(countor, out cryRegion, mat2d);
                hWindow_main.DispObj(cryRegion, Color.Red);
                mes += "Row:" + matchResult.matchPoint[i].Row + "\r\nCol:" + matchResult.matchPoint[i].Col + "\r\nAngle:" + matchResult.matchPoint[i].Angle.ToString("f3");
                hWindow_main.DispText(mes, "image", "red", matchResult.matchPoint[i].Row, matchResult.matchPoint[i].Col, 15, "mono", "true", "false", true);
            }

        }

        private void btn_rotate_Click(object sender, EventArgs e)
        {
            if (globalPreScanHelper.IsFindAngleCameraContinueShotFont())
            {
                if (globalPreScanHelper.FindAngleCameraContinueShotControl(false))
                {
                    btn_continue.Text = "采图中";
                }
                else
                {
                    btn_continue.Text = "连续采图";
                }
            }
            string mes;
            if (!globalPreScanHelper.RotateWafer(globalFindAngle, globalFindAngle.param.lightConfig,"TestID", out  mes))
            {
                MessageBox.Show(mes);
            }  
        }

        private void FormFindAngle_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (globalPreScanHelper.IsFindAngleCameraContinueShotFont())
            {
                if (globalPreScanHelper.FindAngleCameraContinueShotControl(false))
                {
                    btn_continue.Text = "采图中";
                }
                else
                {
                    btn_continue.Text = "连续采图";
                }
            }
        }
    }
}
