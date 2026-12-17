using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using HalconDotNet;

namespace InspectionSystem
{

    public partial class FormImgReduced : Form
    {
        public FormImgReduced()
        {
            InitializeComponent();
         
          

            lbx_imgs.DataSource = ImageInfos;
            lbx_imgs.DisplayMember = "Name";
            ImgRoateHom2D.Dispose();
            HOperatorSet.HomMat2dIdentity(out ImgRoateHom2D);
        }

        public FormImgReduced(BindingList<PublicFuctionMeth.ImageInfo> imgs)
        {
            InitializeComponent();
            ImageInfos = imgs;


            lbx_imgs.DataSource = ImageInfos;
            lbx_imgs.DisplayMember = "Name";
            ImgRoateHom2D.Dispose();
            HOperatorSet.HomMat2dIdentity(out ImgRoateHom2D);

        }
        public string  ImageFromPath { get; set; }
        //List<FileInfo> fileInfos = new List<FileInfo>();
     
        BindingList<PublicFuctionMeth.ImageInfo> cryReducedImageInfos = new BindingList<PublicFuctionMeth.ImageInfo>();
        BindingList<PublicFuctionMeth.ImageInfo> ImageInfos = new BindingList<PublicFuctionMeth.ImageInfo>();
        BindingList<PublicFuctionMeth.ImageInfo> DealImageInfos = new BindingList<PublicFuctionMeth.ImageInfo>();
        HObject RecArea=new HObject();


        HTuple ImgRoateHom2D = new HTuple();
        HTuple RowCenter = new HTuple(0);
        HTuple ColCenter = new HTuple(0);

        public BindingList<PublicFuctionMeth.ImageInfo> GetCryReducedInfo()
        {
            return cryReducedImageInfos;
        }
        private void btn_loadImg_Click(object sender, EventArgs e)
        {
            string selectFolderPath = "";
            folderBrowserDialog1.Description = "请选择图像文件夹";
            List<FileInfo> fileInfos = null;
            if (DialogResult.OK == folderBrowserDialog1.ShowDialog())
            {
                selectFolderPath = folderBrowserDialog1.SelectedPath;

                DirectoryInfo directoryInfo = new DirectoryInfo(selectFolderPath);
                ImageFromPath = selectFolderPath;
                fileInfos = new List<FileInfo>();
                if (directoryInfo.Exists)
                {
                    fileInfos.AddRange(directoryInfo.GetFiles("*.bmp").ToList());
                    fileInfos.AddRange(directoryInfo.GetFiles("*.hobj").ToList());
                }
            }
            RowCenter = new HTuple(0);
            ColCenter = new HTuple(0);
            //ImageInfos.Clear();
            foreach (FileInfo item in fileInfos)
            {
                if (File.Exists(item.FullName))
                {
                    HObject img;
                    HOperatorSet.ReadImage(out img, item.FullName);

                    HTuple width, height;
                    HOperatorSet.GetImageSize(img, out width, out height);
                    if (RowCenter == 0 || ColCenter == 0)
                    {
                        RowCenter = height / 2;
                        ColCenter = width / 2;
                    }
                    else
                    {
                        double a = height / 2;
                        double b = width / 2;

                        if (RowCenter != a || ColCenter != b)
                        {
                            MessageBox.Show("读取的图像组大小不一致，功能无法运行，请检测文件中图像宽高是否一致！！");
                            foreach (var data in ImageInfos)
                            {
                                data.Image.Dispose();
                            }
                            return;
                        }
                    }

                    DealImageInfos.Add(new PublicFuctionMeth.ImageInfo(item.Name, item.FullName, img));
                    ImageInfos.Add(new PublicFuctionMeth.ImageInfo(item.Name, item.FullName, img));
                    img.Dispose();
                }
            }

        }

        private void lbx_imgs_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = lbx_imgs.SelectedIndex;

            if (index< DealImageInfos.Count&&index!=-1)
            {
                hWindow_Final1.DispImage(DealImageInfos[index].Image);
                hWindow_Final1.DispObj(RecArea, Color.Red);
            }
           
        }

        private void btn_drawRec2_Click(object sender, EventArgs e)
        {
            hWindow_Final1.Focus();
            HTuple row, col, phi, len1, len2;
            HOperatorSet.GenEmptyObj(out RecArea);
            hWindow_Final1.DrawModel = true;
            hWindow_Final1.ClearROI();
            HOperatorSet.DrawRectangle2(hWindow_Final1.HalconWindow, out row, out col, out phi, out len1, out len2);
            HOperatorSet.GenRectangle2(out RecArea, row, col, phi, len1, len2);
            hWindow_Final1.DispObj(RecArea, Color.Red);
            hWindow_Final1.DrawModel = false;
        }

        private void btn_drawRec1_Click(object sender, EventArgs e)
        {
            hWindow_Final1.Focus();
            HTuple row, col, row2, col2;
            HOperatorSet.GenEmptyObj(out RecArea);
            hWindow_Final1.DrawModel = true;
            hWindow_Final1.ClearROI();
            HOperatorSet.DrawRectangle1(hWindow_Final1.HalconWindow, out row, out col, out row2, out col2);
            HOperatorSet.GenRectangle1(out RecArea, row, col, row2, col2);
            hWindow_Final1.DispObj(RecArea, Color.Red);
            hWindow_Final1.DrawModel = false;
        }

        private void btn_imgReduce_Click(object sender, EventArgs e)
        {
            try
            {
                HObject imgReduced;
                HOperatorSet.GenEmptyObj(out imgReduced);
                HTuple imgChannel;
                foreach (var item in cryReducedImageInfos)
                {
                    item.Image.Dispose();
                }
                cryReducedImageInfos.Clear();
                for (int i = 0; i < DealImageInfos.Count; i++)
                {
                    HOperatorSet.ReduceDomain(DealImageInfos[i].Image, RecArea, out imgReduced);
                    string cryDir = DealImageInfos[i].GetDirectory() + "\\CryImg\\";
                    if (!Directory.Exists(cryDir))
                    {
                        Directory.CreateDirectory(cryDir);
                    }
                    HOperatorSet.CountChannels(imgReduced, out imgChannel);
                    if (imgChannel == 3)
                    {
                        HOperatorSet.CropDomain(imgReduced, out imgReduced);
                        HObject imgR, imgG, imgB, imgGray;
                        HOperatorSet.Decompose3(imgReduced, out imgR, out imgG, out imgB);
                        HOperatorSet.Rgb1ToGray(imgReduced, out imgGray);

                        HOperatorSet.WriteImage(imgReduced, "bmp", 0, cryDir + "\\small_Ori_" + DealImageInfos[i].Name);
                        cryReducedImageInfos.Add(new PublicFuctionMeth.ImageInfo("Ori_" + DealImageInfos[i].Name, cryDir + "\\small_Ori_" + DealImageInfos[i].Name, imgReduced));
                        HOperatorSet.WriteImage(imgR, "bmp", 0, cryDir + "\\small_R_" + DealImageInfos[i].Name);
                        cryReducedImageInfos.Add(new PublicFuctionMeth.ImageInfo("R_" + DealImageInfos[i].Name, cryDir + "\\small_R_" + DealImageInfos[i].Name, imgR));
                        HOperatorSet.WriteImage(imgG, "bmp", 0, cryDir + "\\small_G_" + DealImageInfos[i].Name);
                        cryReducedImageInfos.Add(new PublicFuctionMeth.ImageInfo("G_" + DealImageInfos[i].Name, cryDir + "\\small_G_" + DealImageInfos[i].Name, imgG));
                        HOperatorSet.WriteImage(imgB, "bmp", 0, cryDir + "\\small_B_" + DealImageInfos[i].Name);
                        cryReducedImageInfos.Add(new PublicFuctionMeth.ImageInfo("B_" + DealImageInfos[i].Name, cryDir + "\\small_B_" + DealImageInfos[i].Name, imgB));
                        HOperatorSet.WriteImage(imgGray, "bmp", 0, cryDir + "\\small_Gray_" + DealImageInfos[i].Name);
                        cryReducedImageInfos.Add(new PublicFuctionMeth.ImageInfo("Gray_" + DealImageInfos[i].Name, cryDir + "\\small_Gray_" + DealImageInfos[i].Name, imgGray));
                        imgR.Dispose();
                        imgG.Dispose();
                        imgB.Dispose();
                        imgGray.Dispose();
                    }
                    else
                    {
                        HOperatorSet.CropDomain(imgReduced, out imgReduced);
                        HOperatorSet.WriteImage(imgReduced, "bmp", 0, cryDir + "\\small" + DealImageInfos[i].Name);
                        cryReducedImageInfos.Add(new PublicFuctionMeth.ImageInfo("Ori_" + DealImageInfos[i].Name, cryDir + "\\small" + DealImageInfos[i].Name, imgReduced));

                    }
                    imgReduced.Dispose();
                }
                MessageBox.Show("生成成功");
            }
            catch (Exception ex)
            {
                MessageBox.Show("生成小图失败！！请检测绘制区域以及是否再图像范围内！");
            }
    
        }

        private void FormImgReduced_Load(object sender, EventArgs e)
        {

        }

        private void FormImgReduced_FormClosing(object sender, FormClosingEventArgs e)
        {
            //HOperatorSet.HIOCancelDraw();
            foreach (var item in ImageInfos)
            {
                item.Image.Dispose();

            }
            foreach (var item in DealImageInfos)
            {
                item.Image.Dispose();

            }
            foreach (var item in cryReducedImageInfos)
            {
                item.Image.Dispose();
            }
            RecArea.Dispose();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (ImageInfos.Count > 0)
            {
                HTuple hom2d;
                HOperatorSet.HomMat2dRotate(ImgRoateHom2D, new HTuple(-((double)nud_angle.Value)).TupleRad(), ColCenter, RowCenter, out hom2d);
                ImgRoateHom2D.Dispose();
                ImgRoateHom2D = hom2d;

                for (int i = 0; i < ImageInfos.Count; i++)
                {
                    HObject tran;
                    HOperatorSet.AffineTransImage(ImageInfos[i].Image, out tran, ImgRoateHom2D, "constant", "true");
                    DealImageInfos[i].Image.Dispose();
                    DealImageInfos[i].Image = tran;
                }

                hWindow_Final1.DispImage(DealImageInfos[0].Image);
                hWindow_Final1.DispObj(RecArea, Color.Red);
            }
        }

        private void btn_right_Click(object sender, EventArgs e)
        {
            if (ImageInfos.Count > 0)
            {
                HTuple hom2d;
                HOperatorSet.HomMat2dRotate(ImgRoateHom2D, new HTuple((double)nud_angle.Value).TupleRad(), ColCenter, RowCenter, out hom2d);
                ImgRoateHom2D.Dispose();
                ImgRoateHom2D = hom2d;

                for (int i = 0; i < ImageInfos.Count; i++)
                {
                    HObject tran;
                    HOperatorSet.AffineTransImage(ImageInfos[i].Image, out tran, ImgRoateHom2D, "constant", "true");
                    DealImageInfos[i].Image.Dispose();
                    DealImageInfos[i].Image = tran;
                }

                hWindow_Final1.DispImage(DealImageInfos[0].Image);
                hWindow_Final1.DispObj(RecArea, Color.Red);
            }
        }

        private void btn_reset_Click(object sender, EventArgs e)
        {
            foreach (var item in DealImageInfos)
            {
                item.Image.Dispose();
            }
            foreach (var item in ImageInfos)
            {
                DealImageInfos.Add(new PublicFuctionMeth.ImageInfo(item.Name, item.FilePath, item.Image));
            }
            hWindow_Final1.DispImage(DealImageInfos[0].Image);
            hWindow_Final1.DispObj(RecArea, Color.Red);
            ImgRoateHom2D.Dispose();
            ImgRoateHom2D = new HTuple();
        }
    }
 
}
