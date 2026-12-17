using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OPTC;
using HalconDotNet;
using RecipeLibrary;
using CameraFactory;
using System.Threading;
using System.Reflection;
using System.IO;

namespace D_AOISystem
{
    public partial class FormImageDisp : UserControl
    {
        public Action<List<PublicFuctionMeth.ImageInfo>> A_ImageList;
    
        /// <summary>
        /// 正检图像索引
        /// </summary>
        public int FontImgIndex = 0;

        private bool ContinueShot { get; set; } = false;
        public bool IsSaveImage { get; set; } = false;
        /// <summary>
        /// 单张采集显示
        /// </summary>
        List<PublicFuctionMeth.ImageInfo> imageInfoList = new List<PublicFuctionMeth.ImageInfo>();
        CameraWorkOperator.CameraWorkOperator mCameraWorkOperator;
        //Machine MC;
        public FormImageDisp(CameraWorkOperator.CameraWorkOperator cameraWorkOperator)
        {
            InitializeComponent();
            mCameraWorkOperator = cameraWorkOperator;
            mCameraWorkOperator.SubscribeDisplay(DispImage);

            ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem.Name = "tsmI_showImgGray";
            toolStripMenuItem.Text = "显示灰度图";
            toolStripMenuItem.Click += ToolStripMenuItem_Click_showGrayImg;
            hWindow_Final1.hv_MenuStrip.Items.Add(toolStripMenuItem);
            //缩放卡通图显示
            toolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem.Name = "tsmI_showImgRed";
            toolStripMenuItem.Text = "显示R通道图";
            toolStripMenuItem.Click += ToolStripMenuItem_Click_showRedImg;
            hWindow_Final1.hv_MenuStrip.Items.Add(toolStripMenuItem);
            toolStripMenuItem = new ToolStripMenuItem();
            //位置校正
            toolStripMenuItem.Name = "tsmI_showImgGreen";
            toolStripMenuItem.Text = "显示G通道图";
            toolStripMenuItem.Click += ToolStripMenuItem_Click_showGreenImg;
            hWindow_Final1.hv_MenuStrip.Items.Add(toolStripMenuItem);
            toolStripMenuItem = new ToolStripMenuItem();
            //单晶粒
            toolStripMenuItem.Name = "tsmI_showImgBlue";
            toolStripMenuItem.Text = "显示B通道图";
            toolStripMenuItem.Click += ToolStripMenuItem_Click_showBlueImg;
            hWindow_Final1.hv_MenuStrip.Items.Add(toolStripMenuItem);
            //单晶粒
            toolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem.Name = "tsmp_fMoveToAxis";
            toolStripMenuItem.Text = "图像移动";
            toolStripMenuItem.Tag = true;
            toolStripMenuItem.Click += tsmp_fMoveToAxis_Click; ;
            hWindow_Final1.hv_MenuStrip.Items.Add(toolStripMenuItem);
        }

        #region 公共方法
        public List<PublicFuctionMeth.ImageInfo> GetImageList()
        {

            if (mCameraWorkOperator.CameraContinueShotControl(false))
            {
                tsbtn_continueFont.Text = "采图中";
            }
            else
            {
                tsbtn_continueFont.Text = "连续采图";
            }

            List<PublicFuctionMeth.ImageInfo> imgs = new List<PublicFuctionMeth.ImageInfo>();
            foreach (var item in imageInfoList)
            {
                imgs.Add(item);
            }



            return imgs;
        }
    
     

        public void StopContinueShot()
        {
            if (ContinueShot)
            {
                tsbtn_continueFont_Click(null, null);
            }
        }
        public void DispImage(HObject img)
        {
            hWindow_Final1.DispImage(img);
        }
        public void DispSubImage(HObject img)
        {
            hWindow_Final2.DispImage(img);
        }
        public void DispRegion(HObject region)
        {
            hWindow_Final1.DispObj(region);
        }
        public void ShowImageAndRegion(List<HObject> imgs, HObject region)
        {
            foreach (PublicFuctionMeth.ImageInfo item in imageInfoList)
            {
                item.Image.Dispose();
            }
            imageInfoList.Clear();

            foreach (HObject item in imgs)
            {
                imageInfoList.Add(new PublicFuctionMeth.ImageInfo("图像" + imageInfoList.Count(), item));
            }
            hWindow_Final1.DispImage(imageInfoList[FontImgIndex].Image);

            if (region != null)
            {
                hWindow_Final1.DispObj(region);
            }
        }
        public bool CanScanImage()
        {
            return ckb_fontImgScan.Checked;
        }
        public void SetImageList(List<HObject> imgs)
        {
            foreach (PublicFuctionMeth.ImageInfo item in imageInfoList)
            {
                item.Image.Dispose();
            }
            imageInfoList.Clear();

            foreach (HObject item in imgs)
            {
                imageInfoList.Add(new PublicFuctionMeth.ImageInfo("图像" + imageInfoList.Count(), item));
            }
        }
        #endregion
        private void tsmp_fMoveToAxis_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem toolStripMenuItem = (ToolStripMenuItem)sender;
            FormImageMove formImageMove = null;
            formImageMove = new FormImageMove((bool)toolStripMenuItem.Tag ? 0 : 1, (bool)toolStripMenuItem.Tag, HW.Instance.lightConfig.GetLightCount(LightGroupType.正检), HW.Instance.mCard.ImageRowAxis,HW.Instance.mCard.ImageColumnAxis,(int)HW.Instance.mCard.RowAxisImageDirection,(int)HW.Instance.mCard.ColumnAxisImageDirection, mCameraWorkOperator);
            formImageMove.Show();
        }
        private void ToolStripMenuItem_Click_showGrayImg(object sender, EventArgs e)
        {
            if (imageInfoList.Count >= HW.Instance.lightConfig.GetLightCount(LightGroupType.正检))
            {
                HTuple channelNum;
                HOperatorSet.CountChannels(imageInfoList[FontImgIndex].Image, out channelNum);
                if (channelNum >= 3)
                {
                    HObject imgGray;

                    HOperatorSet.Rgb1ToGray(imageInfoList[FontImgIndex].Image, out imgGray);
                    hWindow_Final1.DispImage(imgGray.Clone());
                    imgGray.Dispose();
                }
                else
                {
                    MessageBox.Show("不是多通道图像");
                }
                channelNum.Dispose();

            }
            else
            {
                MessageBox.Show("图像不足或数目为空:" + imageInfoList.Count);
            }
        }
        private void ToolStripMenuItem_Click_showRedImg(object sender, EventArgs e)
        {
            if (imageInfoList.Count >= HW.Instance.lightConfig.GetLightCount(LightGroupType.正检))
            {
                HTuple channelNum;
                HOperatorSet.CountChannels(imageInfoList[FontImgIndex].Image, out channelNum);
                if (channelNum >= 3)
                {
                    HObject imgRed, imgGreen, imgBlue;
                    HOperatorSet.Decompose3(imageInfoList[FontImgIndex].Image, out imgRed, out imgGreen, out imgBlue);
                    hWindow_Final1.DispImage(imgRed.Clone());
                    imgRed.Dispose();
                    imgGreen.Dispose();
                    imgBlue.Dispose();
                }
                else
                {
                    MessageBox.Show("不是多通道图像");
                }
                channelNum.Dispose();
            }
            else
            {
                MessageBox.Show("图像不足或数目为空:" + imageInfoList.Count);
            }
        }
        private void ToolStripMenuItem_Click_showGreenImg(object sender, EventArgs e)
        {
            if (imageInfoList.Count >= HW.Instance.lightConfig.GetLightCount(LightGroupType.正检))
            {
                HTuple channelNum;
                HOperatorSet.CountChannels(imageInfoList[FontImgIndex].Image, out channelNum);
                if (channelNum >= 3)
                {
                    HObject imgRed, imgGreen, imgBlue;
                    HOperatorSet.Decompose3(imageInfoList[FontImgIndex].Image, out imgRed, out imgGreen, out imgBlue);
                    hWindow_Final1.DispImage(imgGreen.Clone());
                    imgRed.Dispose();
                    imgGreen.Dispose();
                    imgBlue.Dispose();
                }
                else
                {
                    MessageBox.Show("不是多通道图像");
                }
                channelNum.Dispose();
            }
            else
            {
                MessageBox.Show("图像不足或数目为空:" + imageInfoList.Count);
            }

        }
        private void ToolStripMenuItem_Click_showBlueImg(object sender, EventArgs e)
        {
            if (imageInfoList.Count >= HW.Instance.lightConfig.GetLightCount(LightGroupType.正检))
            {
                HTuple channelNum;
                HOperatorSet.CountChannels(imageInfoList[FontImgIndex].Image, out channelNum);
                if (channelNum >= 3)
                {
                    HObject imgRed, imgGreen, imgBlue;
                    HOperatorSet.Decompose3(imageInfoList[FontImgIndex].Image, out imgRed, out imgGreen, out imgBlue);
                    hWindow_Final1.DispImage(imgBlue.Clone());
                    imgRed.Dispose();
                    imgGreen.Dispose();
                    imgBlue.Dispose();
                }
                else
                {
                    MessageBox.Show("不是多通道图像");
                }
                channelNum.Dispose();
            }
            else
            {
                MessageBox.Show("图像不足或数目为空:" + imageInfoList.Count);
            }

        }
        public void FontLightTimesChange(object sender, ListChangedEventArgs e)
        {
            gbx_fontImg.Controls.Clear();
            int locaX = 10;
            int locaY = 15;

            for (int i = 0; i < HW.Instance.lightConfig.GetLightCount(LightGroupType.正检); i++)
            {
                RadioButton radioButton = new RadioButton();
                radioButton.Text = i.ToString();
                radioButton.Size = new Size(70, 30);
                radioButton.Location = new Point(locaX + radioButton.Width * i, locaY);
                radioButton.TabIndex = i;
                radioButton.CheckedChanged += FontImgChange;
                gbx_fontImg.Controls.Add(radioButton);
            }
        }
        private void FontImgChange(object sender, EventArgs e)
        {
            RadioButton radioButton = (RadioButton)sender;
            if (radioButton.Checked)
            {
                FontImgIndex = radioButton.TabIndex;
                if (imageInfoList.Count >= HW.Instance.lightConfig.GetLightCount(LightGroupType.正检))
                {
                    hWindow_Final1.DispImage(imageInfoList[FontImgIndex].Image);
                }
            }
        }
        private void tsbtn_inWork_Click(object sender, EventArgs e)
        {
            string mes = "";
            bool haveWafer;
            if (!HW.Instance.mCard.SetCylinder(true, 1000, -1, ref mes, out haveWafer))
            {
                MessageBox.Show("打开真空失败" + mes);
                return;
            }
            if (!HW.Instance.mCard.CheckCenterPos())
            {
                if (RecipeData.Instance.recipeBasic.RotateTypeValue > 0)
                {
                    HW.Instance.mCard.MoveToCentrePosition(80, 80, 80, RecipeData.Instance.recipeBasic.RotateTypeValue);
                }
                else
                {
                    HW.Instance.mCard.MoveToCentrePosition(80, 80, 80, HW.Instance.mCard.CenterPointAixs3);
                }
                HW.Instance.mCard.WaitMutlAxisStop(new int[] { 0, 1, 3 }, 15000);
            }
            HW.Instance.mCard._Card.MoveAxisToAbsolute(2, RecipeData.Instance.recipeBasic.FocusPos, 5);
            HW.Instance.mCard.WaitMutlAxisStop(new int[] { 2 }, 15000);
            Thread.Sleep(1000);
            HW.Instance.mCard.UpdatePos();
            if (tsbtn_continueFont.Text == "连续采图")
            {
                tsbtn_continueFont_Click(null, null);
            }
        }
        private void tsbtn_outWork_Click(object sender, EventArgs e)
        {
           
            string mes;
            if (!HW.Instance.mCard.CheckTakePutPos(out mes))
            {
                //Log.Info(mes);
                if (!HW.Instance.mCard.MoveToTakePutPosition(200, 200, 80, out mes))
                {
                    Log.Error(mes);
                }

                HW.Instance.mCard.WaitMutlAxisStop(new int[] { 0, 1, 3 }, 15000);
            }
            if (!HW.Instance.mCard.SetCylinder(false, 1000))
            {
                MessageBox.Show("关闭真空失败");
                return;
            }
            if (tsbtn_continueFont.Text == "采图中")
            {
                tsbtn_continueFont_Click(null, null);
            }
            Thread.Sleep(1000);
            HW.Instance.mCard.UpdatePos();
        }
        private void tsbtn_continueFont_Click(object sender, EventArgs e)
        {
            if (mCameraWorkOperator!=null)
            {
                if (tsbtn_continueFont.Text == "连续采图")
                {
                    if (mCameraWorkOperator.CameraContinueShotControl(true))
                    {
                        tsbtn_continueFont.Text = "采图中";
                    }
                    else
                    {
                        tsbtn_continueFont.Text = "连续采图";
                    }
                }
                else
                {
                    if (mCameraWorkOperator.CameraContinueShotControl(false))
                    {
                        tsbtn_continueFont.Text = "采图中";
                    }
                    else
                    {
                        tsbtn_continueFont.Text = "连续采图";
                    }
                }
            }
            
        }
        private void tsbtn_SingleCaptureFont_Click(object sender, EventArgs e)
        {
            if (mCameraWorkOperator.IsFontCameraContinueShot())
            {
                MessageBox.Show("连续采图中，无法取单帧");
                return;
            }
            mCameraWorkOperator?.CameraReadyToSingleShot();
            Thread.Sleep(100);
            DataCenter.ClearData();


            HW.Instance.mCard.TriggerCamera(HW.Instance.lightConfig.GetLightCount(OPTC.LightGroupType.正检), HW.Instance.lightConfig.GetLightType(OPTC.LightGroupType.正检));

            Thread.Sleep(900);//增加触发时间，硬触发延时来不及加入图形队列

            foreach (var item in imageInfoList)
            {
                item.Image.Dispose();
            }
            imageInfoList.Clear();
            HObject image;
            string errMsg = string.Empty;
            for (int i = 0; i < HW.Instance.lightConfig.GetLightCount(LightGroupType.正检); i++)
            {
                if (Common.ImageDataOperator.GenDataCenterImage(HW.Instance.lightConfig.GetLightType(LightGroupType.正检)[i], out image, ref errMsg))
                {
                    imageInfoList.Add(new PublicFuctionMeth.ImageInfo("图像" + i, "", image));
                    image.Dispose();
                }
            }
            if (imageInfoList.Count != HW.Instance.lightConfig.GetLightCount(LightGroupType.正检) || imageInfoList.Count <= 0)
            {
                MessageBox.Show("采集图像数目异常:" + imageInfoList.Count + "_" + errMsg + ":请排查触发线,相机及相机触发源是否正常");
                return;
            }
            try
            {
                if (imageInfoList[FontImgIndex] != null)
                {
                    hWindow_Final1.DispImage(imageInfoList[FontImgIndex].Image);
                }
            }
            catch (Exception)
            {
                Log.Error("展示图像异常:" + FontImgIndex);
                FontImgIndex = 0;
            }
        }
        private void tsbtn_SaveImage_Click(object sender, EventArgs e)
        {
            if (DialogResult.OK == MessageBox.Show("存取正检图？", "tips", MessageBoxButtons.OKCancel))
            {
                if (imageInfoList.Count > 0)
                {
                    SaveFileDialog sfd = new SaveFileDialog();

                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        sfd.Filter = "bmp图|*.bmp";
                        string fileName = sfd.FileName;
                        string Dir = fileName.Substring(0, fileName.LastIndexOf('\\') + 1);
                        string fontName= fileName.Substring(fileName.LastIndexOf('\\') + 1);
                        for (int i = 0; i < imageInfoList.Count; i++)
                        {
                            HOperatorSet.WriteImage(imageInfoList[i].Image, "bmp", 0, Dir + fontName + "_" + i.ToString()+".bmp");
                            imageInfoList[i].SetPath(Dir + fontName + "_" + i.ToString() + ".bmp", true, fontName + "_" + i.ToString() + ".bmp");
                        }
                      
                    }
                }
                else
                {
                    MessageBox.Show("没有可以存取的正检图");
                }
            }
        }

        private void tsbtn_LoadGroupImage_Click(object sender, EventArgs e)
        {
            if (mCameraWorkOperator.IsFontCameraContinueShot())
            {
                MessageBox.Show("连续采图中,载入图像");
                return;
            }

            string selectFolderPath = "";
            folderBrowserDialog1.Description = "请选择图像文件夹";
            List<FileInfo> fileInfos = null;
            if (DialogResult.OK == folderBrowserDialog1.ShowDialog())
            {
                selectFolderPath = folderBrowserDialog1.SelectedPath;

                DirectoryInfo directoryInfo = new DirectoryInfo(selectFolderPath);
               
                fileInfos = new List<FileInfo>();
                if (directoryInfo.Exists)
                {
                    fileInfos.AddRange(directoryInfo.GetFiles("*.bmp").ToList());
                    fileInfos.AddRange(directoryInfo.GetFiles("*.hobj").ToList());
                }
                if (fileInfos.Count != HW.Instance.lightConfig.GetLightCount(LightGroupType.正检))
                {
                    MessageBox.Show("载入图像数目与检测道次数目不一致,加载失败");
                    return;
                }
                foreach (FileInfo item in fileInfos)
                {
                    if (File.Exists(item.FullName))
                    {
                        HObject img;
                        HOperatorSet.ReadImage(out img, item.FullName);
                 

                        imageInfoList.Add(new PublicFuctionMeth.ImageInfo(item.Name, item.FullName, img));
                        
                        img.Dispose();
                    }
                }
            }
           
        }
    }
}
