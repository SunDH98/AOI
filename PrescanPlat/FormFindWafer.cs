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
    public partial class FormFindWafer : Form
    {
        public FormFindWafer(PrescanHelper preScanHelper)
        {
            InitializeComponent();
            globalPreScanHelper = preScanHelper;
            globalFindWafer = preScanHelper.globalPrescanParam.globalFindWafer;
            Init();
        }

        HObject DispImage = new HObject();

        PrescanHelper globalPreScanHelper;
        FormSingleLightConfig singleLightConfig;
        FindWaferMeth globalFindWafer;
        /// <summary>
        /// 当前显示的瑕疵区域
        /// </summary>
        HObject SelectDefectRegion = new HObject();
        List<FindWaferData> globalFindWaferData = new List<FindWaferData>();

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
            SelectDefectRegion?.Dispose();

            foreach (FindWaferData item in globalFindWaferData)
            {
                item.Dispose();
            }
            globalFindWaferData.Clear();
        }

        public void Init()
        {
            if (globalFindWafer!=null)
            {
                ppgt_param.SelectedObject = globalFindWafer.param;

                singleLightConfig = new FormSingleLightConfig(globalPreScanHelper.globalDeviceCol.GetLightControl(globalPreScanHelper.globalPrescanHelperParam.FindWaferLightControlIndex), globalFindWafer.param.lightConfig);
                singleLightConfig.TopLevel = false;
                singleLightConfig.FormBorderStyle = FormBorderStyle.None;
                singleLightConfig.Dock = DockStyle.Fill;
                pnl_lightForm.Controls.Add(singleLightConfig);
                singleLightConfig.Show();
            }
           
        }

        public void UpdateConfig()
        {
            if (globalPreScanHelper.globalPrescanParam != null)
            {
                ppgt_param.SelectedObject = globalPreScanHelper.globalPrescanParam.globalFindWafer.param;
                singleLightConfig.RecipeChange(globalPreScanHelper.globalPrescanParam.globalFindWafer.param.lightConfig);
            }

        }
     
        public void DispImg(HObject img)
        {
            DispImage.Dispose();
            DispImage = img;
            hWindow_main.DispImage(img);
        }
        private void btn_continue_Click(object sender, EventArgs e)
        {
            if (btn_continue.Text == "连续采图")
            {
                if (globalPreScanHelper.FindWaferCameraContinueShotControl(true))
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
                if (globalPreScanHelper.FindWaferCameraContinueShotControl(false))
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
            if (globalPreScanHelper.IsFindWaferCameraContinueShotFont())
            {
                MessageBox.Show("预扫相机连续采图中，无法取单帧");
                return;
            }
            DispImage.Dispose();
            globalPreScanHelper.CameraShotPhoto(globalPreScanHelper.globalDeviceCol.FindWaferCamera, globalPreScanHelper.globalPrescanHelperParam.FindWaferLightControlIndex, globalPreScanHelper.globalPrescanParam.globalFindWafer.param.lightConfig, OPTC.LightGroupType.预扫定位, out DispImage);
            hWindow_main.DispImage(DispImage);
        }

        private void btn_getWafer_Click(object sender, EventArgs e)
        {
           
            List<FindWaferData> findWaferDatas = new List<FindWaferData>();
            ShotLocaMes localmes = new ShotLocaMes();

            localmes.CameraPixelMM = globalPreScanHelper.globalDeviceCol.FindWaferCamera.config.PixelRate;
            localmes.MainAxisRow = globalPreScanHelper.globalPrescanHelperParam.MainAxisRow;
            localmes.MainAxisCol = globalPreScanHelper.globalPrescanHelperParam.MainAxisColumn;
            localmes.AxisRowIndex = globalPreScanHelper.globalPrescanHelperParam.AxisRowIndex;
            localmes.AxisColumnIndex = globalPreScanHelper.globalPrescanHelperParam.AxisColumnIndex;
            localmes.PreScanAxisRow = globalPreScanHelper.globalPrescanHelperParam.PreScanAxisRow;
            localmes.PreScanAxisCol = globalPreScanHelper.globalPrescanHelperParam.PreScanAxisColumn;
            localmes.AxisDiffRow = globalPreScanHelper.globalPrescanHelperParam.AxisDiffRow;
            localmes.AxisDiffCol = globalPreScanHelper.globalPrescanHelperParam.AxisDiffColumn;

            localmes.WaferPlatCenterRow = globalPreScanHelper.globalPrescanHelperParam.PlatCenterRow;
            localmes.WaferPlatCenterCol = globalPreScanHelper.globalPrescanHelperParam.PlatCenterCol;
            localmes.mainRowStepMM = globalPreScanHelper.globalPrescanRecipeData.MainRowStepMM;
            localmes.mainColStepMM = globalPreScanHelper.globalPrescanRecipeData.MainColStepMM;


            globalFindWafer.Work(DispImage, ref localmes, out findWaferDatas);

            tvw_Data.Nodes.Clear();
            foreach (var defect in findWaferDatas)
            {
                TreeNode treeNode = new TreeNode(defect.Name);
                tvw_Data.Nodes.Add(treeNode);
            }
            if (globalFindWaferData != null)
            {
                foreach (var item in globalFindWaferData)
                {
                    if (item.Region != null)
                    {
                        item.Region.Dispose();
                    }
                }
                globalFindWaferData.Clear();
            }

            globalFindWaferData = findWaferDatas;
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
                    int ImgWidth = ImageConvertCenter.ImageConvertHelper.Instance.GetParam(globalPreScanHelper.globalDeviceCol.FindWaferCamera.config.CameraIndex).ImgWidth;
                    int ImgHeight = ImageConvertCenter.ImageConvertHelper.Instance.GetParam(globalPreScanHelper.globalDeviceCol.FindWaferCamera.config.CameraIndex).ImgHeight;
                    if (!ImageConvertCenter.ImageConvertHelper.Instance.CameraImageConvert(globalPreScanHelper.globalDeviceCol.FindWaferCamera.config.CameraIndex, bytes, ImgWidth, ImgHeight, out DispImage, out errMsg))
                    {
                        MessageBox.Show(errMsg);
                        return;
                    }
                }

                hWindow_main.DispImage(DispImage);
            }
        }

        private void tvw_Data_AfterCheck(object sender, TreeViewEventArgs e)
        {
            TreeView treeView = (TreeView)sender;
            TreeNode treeNode = e.Node;

            TreeNode parent_node = treeNode.Parent;
            if (parent_node == null)
            {
                ShowFirstDefectRegion(treeView);
            }
        }

        private void ShowFirstDefectRegion(TreeView parent_node)
        {
            HOperatorSet.GenEmptyObj(out SelectDefectRegion);
            HTuple num;
            HObject selectRegion = new HObject();
            selectRegion.GenEmptyObj();
            hWindow_main.ClearROI();

            for (int i = 0; i < parent_node.Nodes.Count; i++)
            {
                if (parent_node.Nodes[i].Checked)
                {
                    FindWaferData defect = globalFindWaferData.Find(s => s.Name.Equals(parent_node.Nodes[i].Text));
                    if (defect.Region != null)
                    {
                        if (defect.Region.IsInitialized())
                        {
                            HTuple s = defect.Region.GetObjClass();
                            if (s.Length > 0 && s == "xld_cont")
                            {
                                HOperatorSet.CountObj(defect.Region, out num);
                                for (int a = 0; a < num; a++)
                                {
                                    HOperatorSet.SelectObj(defect.Region, out selectRegion, a + 1);
                                    hWindow_main.DispObj(selectRegion);
                                }
                            }
                            else
                            {
                                HOperatorSet.Union2(SelectDefectRegion, defect.Region, out SelectDefectRegion);
                            }
                        }
                       

                    }
                }
            }
            hWindow_main.DispObj(SelectDefectRegion);
        }
     

        private void btn_getPlatCenter_Click(object sender, EventArgs e)
        {
            HTuple row, col, radius;
            hWindow_main.DrawModel = true;
            HOperatorSet.DrawCircle(hWindow_main.HalconWindow, out row, out col, out radius);
            hWindow_main.Focus();
            hWindow_main.DrawModel = false;

            globalPreScanHelper.globalPrescanHelperParam.PlatCenterRow = row;
            globalPreScanHelper.globalPrescanHelperParam.PlatCenterCol = col;

            row.Dispose();
            col.Dispose();
            radius.Dispose();
        }

        private void btn_moveToPrescan_Click(object sender, EventArgs e)
        {
            string mes;
            if (!globalPreScanHelper.MoveToPrescanPoint(out mes))
            {
                MessageBox.Show(mes);
            } 
        }

        private void btn_cal_Click(object sender, EventArgs e)
        {
            List<FindWaferData> findWaferDatas = new List<FindWaferData>();
            ShotLocaMes localmes = new ShotLocaMes();
            string mes = "";

            localmes.CameraPixelMM = globalPreScanHelper.globalDeviceCol.FindWaferCamera.config.PixelRate;
            localmes.MainAxisRow = globalPreScanHelper.globalPrescanHelperParam.MainAxisRow;
            localmes.MainAxisCol = globalPreScanHelper.globalPrescanHelperParam.MainAxisColumn;
            localmes.AxisRowIndex = globalPreScanHelper.globalPrescanHelperParam.AxisRowIndex;
            localmes.AxisColumnIndex = globalPreScanHelper.globalPrescanHelperParam.AxisColumnIndex;
            localmes.PreScanAxisRow = globalPreScanHelper.globalPrescanHelperParam.PreScanAxisRow;
            localmes.PreScanAxisCol = globalPreScanHelper.globalPrescanHelperParam.PreScanAxisColumn;
            localmes.AxisDiffRow = globalPreScanHelper.globalPrescanHelperParam.AxisDiffRow;
            localmes.AxisDiffCol = globalPreScanHelper.globalPrescanHelperParam.AxisDiffColumn;

            localmes.WaferPlatCenterRow = globalPreScanHelper.globalPrescanHelperParam.PlatCenterRow;
            localmes.WaferPlatCenterCol = globalPreScanHelper.globalPrescanHelperParam.PlatCenterCol;
            localmes.mainRowStepMM = globalPreScanHelper.globalPrescanRecipeData.MainRowStepMM;
            localmes.mainColStepMM = globalPreScanHelper.globalPrescanRecipeData.MainColStepMM;

            globalFindWafer.Work(DispImage, ref localmes, out findWaferDatas);

            if (!localmes.CalShotPoints(globalPreScanHelper.globalPrescanRecipeData.ShotPoints, out mes))
            {
                MessageBox.Show(mes);
                return;
            } 

            HObject coverRegion,emptyRegion;
            localmes.ManagerShotPointsRegion(globalPreScanHelper.globalPrescanRecipeData.ShotPoints, out coverRegion,out emptyRegion);

            hWindow_main.DispObj(coverRegion, Color.Green);
            hWindow_main.DispObj(emptyRegion, Color.Red);

            //string text;
            //foreach (var item in globalPreScanHelper.globalPrescanRecipeData.ShotPoints)
            //{
            //    if (item.Use)
            //    {
            //        text = "Index:" + item.Index + "||R:" + item.Row + "||C:" + item.Col;
            //        hWindow_main.DispText(text, "image","blue", item.ImageRowPre, item.ImageColPre-50, 15, "mono", "false", "false", false);
            //    }
            //}


            tvw_Data.Nodes.Clear();
            foreach (var defect in findWaferDatas)
            {
                TreeNode treeNode = new TreeNode(defect.Name);
                tvw_Data.Nodes.Add(treeNode);
            }
            if (globalFindWaferData != null)
            {
                foreach (var item in globalFindWaferData)
                {
                    if (item.Region != null)
                    {
                        item.Region.Dispose();
                    }
                }
                globalFindWaferData.Clear();
            }

            globalFindWaferData = findWaferDatas;
        }

        private void FormFindWafer_FormClosing(object sender, FormClosingEventArgs e)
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
          
        }
    }
}
