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
using System.Text.RegularExpressions;
using DTools;
using OcrNS.Common;
using System.IO;

namespace OcrNS
{
    public partial class FormVision : Form
    {
        public FormVision()
        {
            InitializeComponent();
        }
        public FormVision(Ocr pOcr)
        {
            InitializeComponent();
            ocr = pOcr;

            propertyGrid1.ExpandAllGridItems();
        }
        public HWindow hwindow;

        Ocr ocr = null;

        HObject oriImage = new HObject();
        HObject currentImage = new HObject();
        int imageShowIndex = 0;
        private void FormVision_Load(object sender, EventArgs e)
        {

            hwindow = hWindow_Final1.HalconWindow;

            //输入路径
            if (null == ocr)
                ocr = new Ocr();


            propertyGrid1.SelectedObject = ocr.MethParam;

            //propertyGrid1.CollapseAllGridItems();
            propertyGrid1.ExpandAllGridItems();

            //数据绑定
            dataGridView_Rst.DataSource = ocr.WordScoreList;

        }
        public void RecipeChange(OcrMethParam param)
        {
            ocr.MethParam = param;
            propertyGrid1.SelectedObject = ocr.MethParam;
        }
        public void ImageChage(CameraFactory.ImageStruct image, bool iscontinue)
        {
            if (image == null)
                return;
            if (imageShowIndex > 5)
            {
                string mes;
                HObject img;
                ImageConvertCenter.ImageConvertHelper.Instance.CameraImageConvert(image.CameraIndex, image, out img, out mes);
                oriImage.Dispose();
                oriImage = img;
                hWindow_Final1.DispImage(oriImage);
                imageShowIndex = 0;
            }
            imageShowIndex++;
            image.Using = false;
        }
        public void ImageChage(HObject image)
        {
            if (image == null)
                return;

            oriImage.Dispose();
            oriImage = image.Clone();
            hWindow_Final1.DispImage(oriImage);

        }
        public void ImageShow(HObject img)
        {
            if (img != null)
                if (img.IsInitialized() == true)
                    hWindow_Final1.DispImage(img);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            hWindow_Final1.Focus();
            hWindow_Final1.DrawModel = true;
            HTuple row1, row2, col1, col2;
            HOperatorSet.DrawRectangle1(hwindow, out row1, out col1, out row2, out col2);

            HObject rect;
            HOperatorSet.GenRectangle1(out rect, row1, col1, row2, col2);

            hwindow.SetDraw("margin");
            HOperatorSet.DispObj(rect, hwindow);

            ocr.MethParam.rectRow1 = row1.D;
            ocr.MethParam.rectCol1 = col1.D;
            ocr.MethParam.rectRow2 = row2.D;
            ocr.MethParam.rectCol2 = col2.D;

            propertyGrid1.Refresh();
            hWindow_Final1.DrawModel = false;
        }


        string[] colors = new string[] { "red", "green", "blue", "cyan", "magenta", "yellow", "dim gray", "gray", "light gray", "medium slate blue", "coral", "slate blue", "spring green", "orange red", "orange", "dark olive green", "pink", "cadet blue" };



        private void button5_Click(object sender, EventArgs e)
        {
            //currentImage = oriImage;//使用原图进行
            string words = ocr.AllRun(oriImage, ocr.MethParam);


            if (ocr.MethParam.IsDeepOcr)
            {
                //hwindow.SetColor("white");

                //hWindow_Final1.DispImage(ocr.ImageRst);

                //hWindow_Final1.DispImage(ocr.ImageRotate);


                //显示结果
                if (ocr.MethParam.IsShowOriImage)
                {
                    ocr.ShowDeepRst(hWindow_Final1.HalconWindow, ocr.ImageRotate);
                }
                else
                {
                    ocr.ShowDeepRst(hWindow_Final1.HalconWindow, ocr.ImageRst);
                }


                //显示结果分析
                ocr.GetWordScore();
                ////绑定显示
                //dataGridView_Rst.DataSource = null;
                //dataGridView_Rst.DataSource = ocr.WordScoreList;

                //画出识别框
                HObject rect;
                HOperatorSet.GenRectangle1(out rect, ocr.MethParam.rectRow1, ocr.MethParam.rectCol1, ocr.MethParam.rectRow2, ocr.MethParam.rectCol2);
                hWindow_Final1.DispObj(rect);

                HOperatorSet.WriteString(hwindow, words);
                //hwindow.SetColor("blue");



                return;
            }

            hWindow_Final1.ClearROI();
            hWindow_Final1.HalconWindow.SetColor("red");
            hWindow_Final1.HalconWindow.SetDraw("fill");
            hWindow_Final1.DispImage(ocr.ImageRst);
            //hwindow.DispObj(ocr.CharRegions);
            if (ocr.CharRegions.IsInitialized() == false)
            {
                return;
            }
            for (int i = 0; i < ocr.CharRegions.CountObj(); i++)
            {
                string color = colors[i % 5].ToString().ToLower();
                HOperatorSet.SetColor(hwindow, color);
                HObject part = ocr.CharRegions.SelectObj(i + 1);
                hWindow_Final1.DispObj(part, color);
            }

            hWindow_Final1.HalconWindow.SetColor("red");

            if (ocr.CharResult.Length != 0 && ocr.CharRegions != null && ocr.CharRegions.CountObj() == ocr.CharResult.Length)
            {
                string font = hwindow.GetFont();

                Regex regex = new Regex(@"(\w+?-\w+?-)\d+");

                Match match = regex.Match(font);

                font = match.Groups[1] + "15";

                //hwindow.SetFont(font);

                //显示字符
                HTuple row1, col1, row2, col2;
                HObject hoRect;
                HOperatorSet.SmallestRectangle1(ocr.CharRegions, out row1, out col1, out row2, out col2);
                hWindow_Final1.HalconWindow.SetDraw("margin");
                HOperatorSet.GenRectangle1(out hoRect, ocr.MethParam.rectRow1, ocr.MethParam.rectCol1, ocr.MethParam.rectRow2, ocr.MethParam.rectCol2);
                hWindow_Final1.DispObj(hoRect);
                //HOperatorSet.SetTposition (hwindow, row2 + 4, col1);
                HOperatorSet.DispText(hwindow, ocr.CharResult, "image", row2 + 4, col1, "black", "box", "true");
            }
            else
            {
                MessageBox.Show("结果有错误");
            }
        }
        public void dispOCRResult(string strSymbolName, HObject hoImage, HObject hoCharRegion)
        {
            hwindow.ClearWindow();
            hwindow.SetColor("red");
            hwindow.SetDraw("fill");
            if (null != hoImage)
                if (true == hoImage.IsInitialized())
                    hWindow_Final1.DispImage(hoImage);
            //hwindow.DispObj(ocr.CharRegions);
            if (null != hoCharRegion)
            {
                if (true == hoCharRegion.IsInitialized())
                {
                    for (int i = 0; i < hoCharRegion.CountObj(); i++)
                    {
                        string color = colors[i % 5].ToString().ToLower();
                        HOperatorSet.SetColor(hwindow, color);
                        HObject part = hoCharRegion.SelectObj(i + 1);
                        hWindow_Final1.DispObj(part, color);
                    }
                }
            }


            hwindow.SetColor("red");

            if (strSymbolName != null && hoCharRegion != null)
            {
                string font = hwindow.GetFont();

                Regex regex = new Regex(@"(\w+?-\w+?-)\d+");

                Match match = regex.Match(font);

                font = match.Groups[1] + "15";

                hwindow.SetFont(font);


                //显示字符
                HTuple row1, col1, row2, col2;
                HOperatorSet.SmallestRectangle1(hoCharRegion, out row1, out col1, out row2, out col2);
                HOperatorSet.DispText(hwindow, strSymbolName, "image", row2 + 4, col1, "black", "box", "true");
            }
            else
            {
                MessageBox.Show("结果有错误");
            }
        }


        private void propertyGrid1_PropertyValueChanged(object s, PropertyValueChangedEventArgs e)
        {
            if (ocr == null)
                return;
        }


        private void button_UpdateFont_Click(object sender, EventArgs e)
        {
            ocr.Init();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            hWindow_Final1.Focus();

            hWindow_Final1.DrawModel = true;
            //HObject region;
            HTuple row11, row21, col11, col21;
            HOperatorSet.DrawRectangle1(hwindow, out row11, out col11, out row21, out col21);
            hWindow_Final1.DrawModel = false;

            //HOperatorSet.GenRectangle1(out region, row1, col1, row2, col2);
            HOperatorSet.SetDraw(hwindow, "margin");
            HOperatorSet.DispRectangle1(hwindow, row11, col11, row21, col21);
            int width = (int)(col21.D - col11.D);
            ocr.MethParam.RecogntionImageWidth = width;
        }

        private void button7_Click_1(object sender, EventArgs e)
        {
            string words = ocr.DeepOcrM(oriImage, ocr.MethParam);

            hWindow_Final1.DispImage(oriImage);

            //显示结果
            ocr.ShowDeepRst(hWindow_Final1.HalconWindow, oriImage);

            //显示结果分析
            ocr.GetWordScore();
            ////绑定显示
            //dataGridView_Rst.DataSource = null;
            //dataGridView_Rst.DataSource = ocr.WordScoreList;

            //画出识别框
            HObject rect;
            HOperatorSet.GenRectangle1(out rect, ocr.MethParam.rectRow1, ocr.MethParam.rectCol1, ocr.MethParam.rectRow2, ocr.MethParam.rectCol2);
            hWindow_Final1.DispObj(rect);

            HOperatorSet.WriteString(hwindow, words);


        }

        private void button14_Click(object sender, EventArgs e)
        {
            if (oriImage == null) return;
            currentImage.Dispose();
            currentImage = ocr.PreProcess(oriImage, ocr.MethParam);

            hWindow_Final1.DispObj(currentImage);
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            if (oriImage == null) return;

            HObject image;
            HOperatorSet.RotateImage(oriImage, out image, ocr.MethParam.ImageRotateAngle, "constant");

            if (ocr.MethParam.XMirror)
            {
                HOperatorSet.MirrorImage(image, out image, "column");
            }

            if (ocr.MethParam.YMirror)
            {
                HOperatorSet.MirrorImage(image, out image, "row");
            }

            if (ocr.MethParam.Isinverse)
            {
                HOperatorSet.InvertImage(image, out image);
            }

            HOperatorSet.ZoomImageFactor(image, out image, new HTuple(ocr.MethParam.ScaleNo), new HTuple(ocr.MethParam.ScaleNo), "constant");

            hWindow_Final1.DispImage(image);
        }


        private void button3_Click_1(object sender, EventArgs e)
        {

            SaveFileDialog svf = new SaveFileDialog();
            if (svf.ShowDialog() == DialogResult.OK)
            {
                DTools.SerializeHelper.SaveXML<Ocr>(ocr, svf.FileName);
            }


        }

        private void button10_Click_1(object sender, EventArgs e)
        {
            string path = "";
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                path = ofd.FileName;

                ocr = DTools.SerializeHelper.LoadXML<Ocr>(path);

                propertyGrid1.SelectedObject = ocr;
            }
        }

        private void button15_Click(object sender, EventArgs e)
        {
            string path = "";
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                path = ofd.FileName;

                HOperatorSet.ReadImage(out currentImage, path);
                HOperatorSet.ReadImage(out oriImage, path);

                hWindow_Final1.DispImage(oriImage);
            }
        }
    }
}
