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

namespace D_AOISystem
{
    public partial class FormNightPointFocus : Form
    {
        public FormNightPointFocus()
        {
            InitializeComponent();
        }
        public FormNightPointFocus(Machine mc)
        {
            InitializeComponent();
            this.MC = mc;
            MC.dispImage += DispImage;
            MC.dispImageSub += DispImageSub;
        }
        public FormNightPointFocus(CameraWorkOperator.CameraWorkOperator opera)
        {
            InitializeComponent();
            Opera = opera;
            Opera.SubscribeDisplay(DispImage);
        }
        Machine MC;
        CameraWorkOperator.CameraWorkOperator Opera;

        public void DispImage(HObject himage)
        {
            int areaSize = 450;
            HObject areaRectangle = new HObject();
            HObject areaMovceRectangle = new HObject();
            HObject areaImage = new HObject();
            HObject dispImage = new HObject();
            HObject tran = new HObject();

            HOperatorSet.GenEmptyObj(out areaRectangle);
            HOperatorSet.GenEmptyObj(out areaMovceRectangle);
            HOperatorSet.GenEmptyObj(out areaImage);
            HOperatorSet.GenEmptyObj(out dispImage);
            HOperatorSet.GenEmptyObj(out tran);

            //图像宽高
            HTuple imgWidth=new HTuple(), imgHeight=new HTuple(),channel=new HTuple();

            try
            {
                imgWidth.Dispose();imgHeight.Dispose();
                HOperatorSet.GetImageSize(himage, out imgWidth, out imgHeight);
                if (cbx_gray.Checked)
                {
                    channel.Dispose();
                    HOperatorSet.CountChannels(himage, out channel);
                    if (channel.D > 2)
                    {
                        dispImage.Dispose();
                        HOperatorSet.Rgb1ToGray(himage, out dispImage);
                    }
                    else
                    {
                        dispImage = himage.Clone();
                    }

                }
                else
                {
                    dispImage = himage.Clone();
                }
                //生成可视范围
                areaRectangle.Dispose();
                HOperatorSet.GenRectangle2(out areaRectangle, imgHeight / 2, imgWidth / 2, 0, areaSize, areaSize);
                //中
                areaImage.Dispose();
                HOperatorSet.ReduceDomain(dispImage, areaRectangle, out areaImage);
                tran.Dispose();
                HOperatorSet.CropDomain(areaImage, out tran);
                hw_middle.DispImage(tran);

                //上
                areaMovceRectangle.Dispose();
                HOperatorSet.MoveRegion(areaRectangle, out areaMovceRectangle, -(imgHeight / 2 - areaSize), 0);
                areaImage.Dispose();
                HOperatorSet.ReduceDomain(dispImage, areaMovceRectangle, out areaImage);
                tran.Dispose();
                HOperatorSet.CropDomain(areaImage, out tran);
                hw_up.DispImage(tran);

                //下
                areaMovceRectangle.Dispose();
                HOperatorSet.MoveRegion(areaRectangle, out areaMovceRectangle, (imgHeight / 2 - areaSize), 0);
                areaImage.Dispose();
                HOperatorSet.ReduceDomain(dispImage, areaMovceRectangle, out areaImage);
                tran.Dispose();
                HOperatorSet.CropDomain(areaImage, out tran);
                hw_down.DispImage(tran);

                //左
                areaMovceRectangle.Dispose();
                HOperatorSet.MoveRegion(areaRectangle, out areaMovceRectangle, 0, -(imgWidth / 2 - areaSize));
                areaImage.Dispose();
                HOperatorSet.ReduceDomain(dispImage, areaMovceRectangle, out areaImage);
                tran.Dispose();
                HOperatorSet.CropDomain(areaImage, out tran);
                hw_left.DispImage(tran);

                //右
                areaMovceRectangle.Dispose();
                HOperatorSet.MoveRegion(areaRectangle, out areaMovceRectangle, 0, (imgWidth / 2 - areaSize));
                areaImage.Dispose();
                HOperatorSet.ReduceDomain(dispImage, areaMovceRectangle, out areaImage);
                tran.Dispose();
                HOperatorSet.CropDomain(areaImage, out tran);
                hw_right.DispImage(tran);

                //左上
                areaMovceRectangle.Dispose();
                HOperatorSet.MoveRegion(areaRectangle, out areaMovceRectangle, -(imgHeight / 2 - areaSize), -(imgWidth / 2 - areaSize));
                areaImage.Dispose();
                HOperatorSet.ReduceDomain(dispImage, areaMovceRectangle, out areaImage);
                tran.Dispose();
                HOperatorSet.CropDomain(areaImage, out tran);
                hw_leftUp.DispImage(tran);

                //右上
                areaMovceRectangle.Dispose();
                HOperatorSet.MoveRegion(areaRectangle, out areaMovceRectangle, -(imgHeight / 2 - areaSize), (imgWidth / 2 - areaSize));
                areaImage.Dispose();
                HOperatorSet.ReduceDomain(dispImage, areaMovceRectangle, out areaImage);
                tran.Dispose();
                HOperatorSet.CropDomain(areaImage, out tran);
                hw_rightUp.DispImage(tran);

                //左下
                areaMovceRectangle.Dispose();
                HOperatorSet.MoveRegion(areaRectangle, out areaMovceRectangle, (imgHeight / 2 - areaSize), -(imgWidth / 2 - areaSize));
                areaImage.Dispose();
                HOperatorSet.ReduceDomain(dispImage, areaMovceRectangle, out areaImage);
                tran.Dispose();
                HOperatorSet.CropDomain(areaImage, out tran);
                hw_leftDown.DispImage(tran);

                //右下
                areaMovceRectangle.Dispose();
                HOperatorSet.MoveRegion(areaRectangle, out areaMovceRectangle, (imgHeight / 2 - areaSize), (imgWidth / 2 - areaSize));
                areaImage.Dispose();
                HOperatorSet.ReduceDomain(dispImage, areaMovceRectangle, out areaImage);
                tran.Dispose();
                HOperatorSet.CropDomain(areaImage, out tran);
                hw_rightDown.DispImage(tran);
            }
            catch (Exception ex)
            {
                Log.Error("九视角窗体显示图像异常");
                Log.Exception(ex);
            }
          


            areaImage.Dispose();
            areaRectangle.Dispose();
            areaMovceRectangle.Dispose();
            tran.Dispose();
            dispImage.Dispose();

            imgWidth.Dispose();
            imgHeight.Dispose();

        }
        public void DispImageSub(HObject himage)
        {
            int areaSize = 450;
            HObject areaRectangle = new HObject();
            HObject areaMovceRectangle = new HObject();
            HObject areaImage = new HObject();
            HObject dispImage = new HObject();
            HObject tran = new HObject();

            HOperatorSet.GenEmptyObj(out areaRectangle);
            HOperatorSet.GenEmptyObj(out areaMovceRectangle);
            HOperatorSet.GenEmptyObj(out areaImage);
            HOperatorSet.GenEmptyObj(out dispImage);
            HOperatorSet.GenEmptyObj(out tran);

            //图像宽高
            HTuple imgWidth = new HTuple(), imgHeight = new HTuple(), channel = new HTuple();

            try
            {
                imgWidth.Dispose(); imgHeight.Dispose();
                HOperatorSet.GetImageSize(himage, out imgWidth, out imgHeight);
                if (cbx_gray.Checked)
                {
                    channel.Dispose();
                    HOperatorSet.CountChannels(himage, out channel);
                    if (channel.D > 2)
                    {
                        dispImage.Dispose();
                        HOperatorSet.Rgb1ToGray(himage, out dispImage);
                    }
                    else
                    {
                        dispImage = himage.Clone();
                    }

                }
                else
                {
                    dispImage = himage.Clone();
                }
                //生成可视范围
                areaRectangle.Dispose();
                HOperatorSet.GenRectangle2(out areaRectangle, imgHeight / 2, imgWidth / 2, 0, areaSize, areaSize);
                //中
                areaImage.Dispose();
                HOperatorSet.ReduceDomain(dispImage, areaRectangle, out areaImage);
                tran.Dispose();
                HOperatorSet.CropDomain(areaImage, out tran);
                hw_subMiddle.DispImage(tran);

                //上
                areaMovceRectangle.Dispose();
                HOperatorSet.MoveRegion(areaRectangle, out areaMovceRectangle, -(imgHeight / 2 - areaSize), 0);
                areaImage.Dispose();
                HOperatorSet.ReduceDomain(dispImage, areaMovceRectangle, out areaImage);
                tran.Dispose();
                HOperatorSet.CropDomain(areaImage, out tran);
                hw_subUp.DispImage(tran);

                //下
                areaMovceRectangle.Dispose();
                HOperatorSet.MoveRegion(areaRectangle, out areaMovceRectangle, (imgHeight / 2 - areaSize), 0);
                areaImage.Dispose();
                HOperatorSet.ReduceDomain(dispImage, areaMovceRectangle, out areaImage);
                tran.Dispose();
                HOperatorSet.CropDomain(areaImage, out tran);
                hw_subDown.DispImage(tran);

                //左
                areaMovceRectangle.Dispose();
                HOperatorSet.MoveRegion(areaRectangle, out areaMovceRectangle, 0, -(imgWidth / 2 - areaSize));
                areaImage.Dispose();
                HOperatorSet.ReduceDomain(dispImage, areaMovceRectangle, out areaImage);
                tran.Dispose();
                HOperatorSet.CropDomain(areaImage, out tran);
                hw_subLeft.DispImage(tran);

                //右
                areaMovceRectangle.Dispose();
                HOperatorSet.MoveRegion(areaRectangle, out areaMovceRectangle, 0, (imgWidth / 2 - areaSize));
                areaImage.Dispose();
                HOperatorSet.ReduceDomain(dispImage, areaMovceRectangle, out areaImage);
                tran.Dispose();
                HOperatorSet.CropDomain(areaImage, out tran);
                hw_subRight.DispImage(tran);

                //左上
                areaMovceRectangle.Dispose();
                HOperatorSet.MoveRegion(areaRectangle, out areaMovceRectangle, -(imgHeight / 2 - areaSize), -(imgWidth / 2 - areaSize));
                areaImage.Dispose();
                HOperatorSet.ReduceDomain(dispImage, areaMovceRectangle, out areaImage);
                tran.Dispose();
                HOperatorSet.CropDomain(areaImage, out tran);
                hw_subLeftUp.DispImage(tran);

                //右上
                areaMovceRectangle.Dispose();
                HOperatorSet.MoveRegion(areaRectangle, out areaMovceRectangle, -(imgHeight / 2 - areaSize), (imgWidth / 2 - areaSize));
                areaImage.Dispose();
                HOperatorSet.ReduceDomain(dispImage, areaMovceRectangle, out areaImage);
                tran.Dispose();
                HOperatorSet.CropDomain(areaImage, out tran);
                hw_subRightUp.DispImage(tran);

                //左下
                areaMovceRectangle.Dispose();
                HOperatorSet.MoveRegion(areaRectangle, out areaMovceRectangle, (imgHeight / 2 - areaSize), -(imgWidth / 2 - areaSize));
                areaImage.Dispose();
                HOperatorSet.ReduceDomain(dispImage, areaMovceRectangle, out areaImage);
                tran.Dispose();
                HOperatorSet.CropDomain(areaImage, out tran);
                hw_subLeftDown.DispImage(tran);

                //右下
                areaMovceRectangle.Dispose();
                HOperatorSet.MoveRegion(areaRectangle, out areaMovceRectangle, (imgHeight / 2 - areaSize), (imgWidth / 2 - areaSize));
                areaImage.Dispose();
                HOperatorSet.ReduceDomain(dispImage, areaMovceRectangle, out areaImage);
                tran.Dispose();
                HOperatorSet.CropDomain(areaImage, out tran);
                hw_subRightDown.DispImage(tran);
            }
            catch (Exception ex)
            {
                Log.Error("九视角窗体显示图像异常");
                Log.Exception(ex);
            }



            areaImage.Dispose();
            areaRectangle.Dispose();
            areaMovceRectangle.Dispose();
            tran.Dispose();
            dispImage.Dispose();

            imgWidth.Dispose();
            imgHeight.Dispose();

        }

        private void FormNightPointFocus_FormClosing(object sender, FormClosingEventArgs e)
        {
            //MC.dispImage -= DispImage;
            // MC.dispImageSub -= DispImageSub;
            Opera?.UnsubscribeDisplay(DispImage);
            this.Dispose();


            //this.Dispose();
        }

        private void FormNightPointFocus_Load(object sender, EventArgs e)
        {

        }
    }
}

