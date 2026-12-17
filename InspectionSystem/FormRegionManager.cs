using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using HalconDotNet;

namespace InspectionSystem
{
    public partial class FormRegionManager : Form
    {
        private enum RegionModifyModel
        {
            增加,
            删除,
            无
        }

        public FormRegionManager(HObject managerRegion, VisionInspectItem item)
        {
            InitializeComponent();
            ManagerRegion = managerRegion;
            this.globalInspectItem = item;
            Init();
        }
        protected override void OnClosing(CancelEventArgs e)
        {
      
            base.OnClosing(e);
        }

        public bool DrawingShapeRegion { get; set; } = false;
        public bool DrawingMagicWand { get; set; } = false;

        public HObject ManagerRegion;
        VisionInspectItem globalInspectItem;

        HObject ho_ThRegion;


        HObject p_circle;
        HObject singleRegion;
        HObject ho_SelectRegion;

        RegionModifyModel modifyModel = RegionModifyModel.无;


        HObject img = new HObject();
        HObject imgH = new HObject();
        HObject imgS = new HObject();
        HObject imgV = new HObject();
        HObject imgR = new HObject();
        HObject imgG = new HObject();
        HObject imgB = new HObject();
        HObject imgGray = new HObject();
        HObject curImg = new HObject();

        public HObject GetManagerRegion()
        {
            return ho_SelectRegion.Clone();
        }

        private void Init()
        {
            HOperatorSet.GenEmptyObj(out ho_SelectRegion);
            //HOperatorSet.GenEmptyObj(out ManagerRegion);
            HOperatorSet.GenEmptyObj(out p_circle);
         

            hWindow_Final1.DrawModel = true;
         

            HObject emptyImage = new HObject();
            emptyImage.GenEmptyObj();
            HOperatorSet.GenImageConst(out emptyImage, "byte", globalInspectItem.inspectItemParam.CartImageWidth, globalInspectItem.inspectItemParam.CartImageHeight);

            hWindow_Final1.DispImage(emptyImage);

            HOperatorSet.Union2(ho_SelectRegion, ManagerRegion, out ho_SelectRegion);
            hWindow_Final1.DispObj(ManagerRegion, ViewWindow.iColor.red);


            hWindow_Final1.hWindowControl.HMouseMove += HWindowControl_HMouseMove;

            ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem();

            toolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem.Name = "tsmi_drawRectangle";
            toolStripMenuItem.Text = "画矩形";
            toolStripMenuItem.Click += new System.EventHandler(this.tsmi_drawRectangle_Clik);
            hWindow_Final1.hv_MenuStrip.Items.Add(toolStripMenuItem);

            toolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem.Name = "tsmi_DrawCircle";
            toolStripMenuItem.Text = "画圆形";
            toolStripMenuItem.Click += new System.EventHandler(this.tsmi_drawCircle_Clik);
            hWindow_Final1.hv_MenuStrip.Items.Add(toolStripMenuItem);
        }
        private void tsmi_drawRectangle_Clik(object sender, EventArgs e)
        {
            try
            {
                if (!(sender as ToolStripMenuItem).Checked)
                {
                    DrawingShapeRegion = true;
                    hWindow_Final1.DrawModel = true;
                    UIEnableChange(false);
                    HTuple row1, col1, row2, col2;
                    HOperatorSet.DrawRectangle1(hWindow_Final1.HalconWindow, out row1, out col1, out row2, out col2);
                    HObject rectangle;
                    HOperatorSet.GenRectangle1(out rectangle, row1, col1, row2, col2);
                    if (modifyModel != RegionModifyModel.无)
                    {
                        if (modifyModel == RegionModifyModel.增加)
                        {
                            HOperatorSet.Union2(ho_SelectRegion, rectangle, out ho_SelectRegion);
                            hWindow_Final1.ClearROI();
                            hWindow_Final1.DispObj(ho_SelectRegion);
                        }
                        else if (modifyModel == RegionModifyModel.删除)
                        {

                            HOperatorSet.Difference(ho_SelectRegion, rectangle, out ho_SelectRegion);
                            hWindow_Final1.ClearROI();
                            hWindow_Final1.DispObj(ho_SelectRegion);
                        }
                    }
                    hWindow_Final1.DrawModel = false;
                    UIEnableChange(true);
                    rectangle.Dispose();
                    row1.Dispose();
                    col1.Dispose();
                    row2.Dispose();
                    col2.Dispose();
                    DrawingShapeRegion = false;
                }
                else
                {
                    (sender as ToolStripMenuItem).Checked = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void tsmi_ZoomMove_Clik(object sender, EventArgs e)
        {
            try
            {
                if (!(sender as ToolStripMenuItem).Checked)
                {
                    hWindow_Final1.DrawModel = false;
                    (sender as ToolStripMenuItem).Checked = true;
                }
                else
                {
                    (sender as ToolStripMenuItem).Checked = false;
                    hWindow_Final1.DrawModel = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void tsmi_drawCircle_Clik(object sender, EventArgs e)
        {
            try
            {
                if (!(sender as ToolStripMenuItem).Checked)
                {
                    DrawingShapeRegion = true;
                    hWindow_Final1.DrawModel = true;
                    UIEnableChange(false);
                    HTuple row1, col1, radius;
                    HOperatorSet.DrawCircle(hWindow_Final1.HalconWindow, out row1, out col1, out radius);
                    HObject rectangle;
                    HOperatorSet.GenCircle(out rectangle, row1, col1, radius);
                    if (modifyModel != RegionModifyModel.无)
                    {
                        if (modifyModel == RegionModifyModel.增加)
                        {
                            HOperatorSet.Union2(ho_SelectRegion, rectangle, out ho_SelectRegion);
                            hWindow_Final1.ClearROI();
                            hWindow_Final1.DispObj(ho_SelectRegion);
                        }
                        else if (modifyModel == RegionModifyModel.删除)
                        {

                            HOperatorSet.Difference(ho_SelectRegion, rectangle, out ho_SelectRegion);
                            hWindow_Final1.ClearROI();
                            hWindow_Final1.DispObj(ho_SelectRegion);
                        }
                    }
                    hWindow_Final1.DrawModel = false;
                    UIEnableChange(true);
                    rectangle.Dispose();
                    row1.Dispose();
                    col1.Dispose();
                    radius.Dispose();
                    DrawingShapeRegion = false;
                }
                else
                {
                    (sender as ToolStripMenuItem).Checked = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void UIEnableChange(bool use)
        {

            gbx_mutiChannel.Enabled = use;
            gbx_fuction.Enabled = use;

        }


        private void HWindowControl_HMouseMove(object sender, HMouseEventArgs e)
        {
            if (DrawingShapeRegion)
            {
                return;
            }
            //简易版魔术棒实现
            if (DrawingMagicWand)
            {
                if (e.Button == MouseButtons.Left)
                {
                    HObject ho_ConnectionRegion, ho_ClosingRegion, ho_SelectRegion;

                    HTuple hv_GrayValue, hv_ThMin, hv_ThMax, hv_RegionNum;


                    HTuple hv_Index = null;
                    HTuple hv_Row = (int)e.Y;
                    HTuple hv_Column = (int)e.X;
                    HTuple W, H;


                    HOperatorSet.GetImageSize(curImg, out W, out H);
                    if ((hv_Row >= 0) && (hv_Row < H) && (hv_Column >= 0) && (hv_Column < W))
                    {
                        HOperatorSet.GetGrayval(curImg, hv_Row, hv_Column, out hv_GrayValue);
                        hv_ThMin = hv_GrayValue - Convert.ToInt32(nud_relation.Value);
                        hv_ThMax = hv_GrayValue + Convert.ToInt32(nud_relation.Value);
                        HOperatorSet.Threshold(curImg, out ho_ThRegion, hv_ThMin, hv_ThMax);
                        HOperatorSet.ClosingCircle(ho_ThRegion, out ho_ClosingRegion, Convert.ToInt16(nud_ClosingValue.Value));
                        if (checkBox_ThConnect.Checked)
                        {
                            HOperatorSet.Connection(ho_ClosingRegion, out ho_ConnectionRegion);
                            HOperatorSet.CountObj(ho_ConnectionRegion, out hv_RegionNum);
                            for (int i = 1; i <= hv_RegionNum.I; i++)
                            {
                                HOperatorSet.SelectObj(ho_ConnectionRegion, out ho_SelectRegion, i);
                                HOperatorSet.GetRegionIndex(ho_SelectRegion, hv_Row, hv_Column, out hv_Index);
                                if (hv_Index.Length > 0)
                                {
                                    hWindow_Final1.DrawModel = false;
                                    hWindow_Final1.ClearROI();

                                    hWindow_Final1.DispObj(ho_SelectRegion, Color.Red);
                                    ho_ThRegion = ho_SelectRegion;
                                    break;
                                }
                            }
                        }
                        else
                        {
                            ho_ThRegion = ho_ClosingRegion;
                        }




                    }
                }
                return;
            }
            if (modifyModel != RegionModifyModel.无)
            {
                if (modifyModel == RegionModifyModel.增加)
                {
                    if (e.Button == MouseButtons.Left)
                    {
                        HOperatorSet.GenCircle(out p_circle, e.Y, e.X, Convert.ToInt16(nud_Size.Value));
                        HOperatorSet.Union2(ho_SelectRegion, p_circle, out ho_SelectRegion);
                        hWindow_Final1.ClearROI();
                        hWindow_Final1.DispObj(ho_SelectRegion);
                    }
                }
                else if (modifyModel == RegionModifyModel.删除)
                {
                    if (e.Button == MouseButtons.Left)
                    {
                        HOperatorSet.GenCircle(out p_circle, e.Y, e.X, Convert.ToInt16(nud_Size.Value));
                        HOperatorSet.Difference(ho_SelectRegion, p_circle, out ho_SelectRegion);
                        hWindow_Final1.ClearROI();
                        hWindow_Final1.DispObj(ho_SelectRegion);
                    }
                }
            }
        }

        private void btn_addRegion_Click(object sender, EventArgs e)
        {
            if (btn_addRegion.BackColor == Color.Green)
            {
                modifyModel = RegionModifyModel.增加;
                btn_addRegion.BackColor = Color.Red;
            }
            else if (btn_addRegion.BackColor == Color.Red)
            {
                modifyModel = RegionModifyModel.无;
                btn_addRegion.BackColor = Color.Green;
            }
        }

        private void btn_delRegion_Click(object sender, EventArgs e)
        {
            if (btn_delRegion.BackColor == Color.Green)
            {
                modifyModel = RegionModifyModel.删除;
                btn_delRegion.BackColor = Color.Red;
            }
            else if (btn_delRegion.BackColor == Color.Red)
            {
                modifyModel = RegionModifyModel.无;
                btn_delRegion.BackColor = Color.Green;
            }
        }

        private void btn_loadImg_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            if (DialogResult.OK == openFileDialog.ShowDialog())
            {
                HObject img = new HObject();
                img.GenEmptyObj();
                string path = openFileDialog.FileName;
                HOperatorSet.ReadImage(out img, path);
                hWindow_Final1.DrawModel = false;
                hWindow_Final1.DispImage(img);
                hWindow_Final1.DispObj(ho_SelectRegion, Color.Red);

            }
        }

        private void btn_reback_Click(object sender, EventArgs e)
        {
            ho_SelectRegion = ManagerRegion.Clone();
            hWindow_Final1.ClearROI();
            hWindow_Final1.DispObj(ho_SelectRegion);
        }

        private void ckb_fillRegion_CheckedChanged(object sender, EventArgs e)
        {
            if (ckb_fillRegion.Checked)
            {
                HOperatorSet.SetDraw(hWindow_Final1.HalconWindow, "fill");
                hWindow_Final1.Repaint();
            }
            else
            {
                HOperatorSet.SetDraw(hWindow_Final1.HalconWindow, "margin");
                hWindow_Final1.Repaint();
            }
        }

        private void ckb_drawModel_CheckedChanged(object sender, EventArgs e)
        {
            if (ckb_drawModel.Checked)
            {
                hWindow_Final1.DrawModel = false;
            }
            else
            {
                hWindow_Final1.DrawModel = true;
            }
        }

        private void FormRegionManager_FormClosing(object sender, FormClosingEventArgs e)
        {
            ManagerRegion = ho_SelectRegion;
        }

        private void btn_showImgOri_Click(object sender, EventArgs e)
        {
            curImg = img;
            hWindow_Final1.DrawModel = false;
            hWindow_Final1.DispImage(img);
            hWindow_Final1.DispObj(ho_SelectRegion, Color.Red);
        }

        private void btn_showImgH_Click(object sender, EventArgs e)
        {
            try
            {
                HObject imgH, imgS, imgV;
                HOperatorSet.TransFromRgb(imgR, imgG, imgB, out imgH, out imgS, out imgV, "hsv");
                hWindow_Final1.DrawModel = false;
                curImg = imgH;
                hWindow_Final1.DispImage(imgH);
                hWindow_Final1.DispObj(ho_SelectRegion, Color.Red);
                //CurDispImg = imgH;
                imgS.Dispose();
                imgV.Dispose();
            }
            catch (Exception ex)
            {

            }
        }

        private void btn_showImgS_Click(object sender, EventArgs e)
        {
            try
            {
                HObject imgH, imgS, imgV;
                HOperatorSet.TransFromRgb(imgR, imgG, imgB, out imgH, out imgS, out imgV, "hsv");
                hWindow_Final1.DrawModel = false;
                curImg = imgS;
                hWindow_Final1.DispImage(imgS);
                hWindow_Final1.DispObj(ho_SelectRegion, Color.Red);
                //CurDispImg = imgH;
                imgH.Dispose();
                imgV.Dispose();
            }
            catch (Exception ex)
            {

            }
        }

        private void btn_showImgV_Click(object sender, EventArgs e)
        {
            try
            {
                HObject imgH, imgS, imgV;
                HOperatorSet.TransFromRgb(imgR, imgG, imgB, out imgH, out imgS, out imgV, "hsv");
                hWindow_Final1.DrawModel = false;
                curImg = imgV;
                hWindow_Final1.DispImage(imgV);
                hWindow_Final1.DispObj(ho_SelectRegion, Color.Red);
                //CurDispImg = imgH;
                imgS.Dispose();
                imgH.Dispose();
            }
            catch (Exception ex)
            {

            }
        }

        private void btn_showImgR_Click(object sender, EventArgs e)
        {
            HTuple channelNum;
            HOperatorSet.CountChannels(img, out channelNum);

            if (channelNum >= 3)
            {
                curImg = imgR;
                hWindow_Final1.DrawModel = false;
                hWindow_Final1.DispImage(imgR);
                hWindow_Final1.DispObj(ho_SelectRegion, Color.Red);

            }
        }

        private void btn_showImgG_Click(object sender, EventArgs e)
        {
            HTuple channelNum;
            HOperatorSet.CountChannels(img, out channelNum);

            if (channelNum >= 3)
            {
                curImg = imgR;
                hWindow_Final1.DrawModel = false;
                hWindow_Final1.DispImage(imgG);
                hWindow_Final1.DispObj(ho_SelectRegion, Color.Red);

            }
        }

        private void btn_showImgB_Click(object sender, EventArgs e)
        {
            HTuple channelNum;
            HOperatorSet.CountChannels(img, out channelNum);

            if (channelNum >= 3)
            {
                curImg = imgB;
                hWindow_Final1.DrawModel = false;
                hWindow_Final1.DispImage(imgB);
                hWindow_Final1.DispObj(ho_SelectRegion, Color.Red);

            }
        }

        private void btn_showImgGray_Click(object sender, EventArgs e)
        {
            HTuple channelNum;
            HOperatorSet.CountChannels(img, out channelNum);

            if (channelNum >= 3)
            {
                curImg = imgGray;
                hWindow_Final1.DrawModel = false;
                hWindow_Final1.DispImage(imgGray);
                hWindow_Final1.DispObj(ho_SelectRegion, Color.Red);

            }
        }

        private void btn_dila_Click(object sender, EventArgs e)
        {
            try
            {
                HObject tran;
                HObject tran2;
                HObject inner;
                HOperatorSet.FillUp(ho_SelectRegion, out tran);
                HOperatorSet.Difference(tran, ho_SelectRegion, out inner);
                HOperatorSet.DilationCircle(tran, out tran2, Convert.ToDouble(nud_countorSize.Value) + 0.5);
                ho_SelectRegion.Dispose();
                HOperatorSet.Difference(tran2, inner, out ho_SelectRegion);
                hWindow_Final1.ClearROI();
                hWindow_Final1.DispObj(ho_SelectRegion);
                tran.Dispose();
                tran2.Dispose();
                inner.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show("外轮廓放大异常" + ex.ToString());
            }

        }

        private void btn_ero_Click(object sender, EventArgs e)
        {
            try
            {
                HObject tran;
                HObject tran2;
                HObject inner;
                HOperatorSet.FillUp(ho_SelectRegion, out tran);
                HOperatorSet.Difference(tran, ho_SelectRegion, out inner);
                HOperatorSet.ErosionCircle(tran, out tran2, Convert.ToDouble(nud_countorSize.Value) + 0.5);
                ho_SelectRegion.Dispose();
                HOperatorSet.Difference(tran2, inner, out ho_SelectRegion);
                hWindow_Final1.ClearROI();
                hWindow_Final1.DispObj(ho_SelectRegion);
                tran.Dispose();
                tran2.Dispose();
                inner.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show("外轮廓缩小异常" + ex.ToString());
            }
        }

        private void btn_innerDila_Click(object sender, EventArgs e)
        {
            try
            {
                HObject tran;
                HObject tran2;
                HObject inner;
                HOperatorSet.FillUp(ho_SelectRegion, out tran);
                HOperatorSet.Difference(tran, ho_SelectRegion, out inner);
                HOperatorSet.DilationCircle(inner, out tran2, Convert.ToDouble(nud_innerConuntorSize.Value) + 0.5);
                ho_SelectRegion.Dispose();
                HOperatorSet.Difference(tran, tran2, out ho_SelectRegion);
                hWindow_Final1.ClearROI();
                hWindow_Final1.DispObj(ho_SelectRegion);
                tran.Dispose();
                tran2.Dispose();
                inner.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show("内轮廓放大异常" + ex.ToString());
            }
        }

        private void btn_innerEro_Click(object sender, EventArgs e)
        {
            try
            {
                HObject tran;
                HObject tran2;
                HObject inner;
                HOperatorSet.FillUp(ho_SelectRegion, out tran);
                HOperatorSet.Difference(tran, ho_SelectRegion, out inner);
                HOperatorSet.ErosionCircle(inner, out tran2, Convert.ToDouble(nud_innerConuntorSize.Value) + 0.5);
                ho_SelectRegion.Dispose();
                HOperatorSet.Difference(tran, tran2, out ho_SelectRegion);
                hWindow_Final1.ClearROI();
                hWindow_Final1.DispObj(ho_SelectRegion);
                tran.Dispose();
                tran2.Dispose();
                inner.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show("内轮廓缩小异常" + ex.ToString());
            }
        }

        private void btn_ClearRoi_Click(object sender, EventArgs e)
        {
            HOperatorSet.GenEmptyObj(out ho_SelectRegion);
            hWindow_Final1.ClearROI();
        }

        private void btn_loadImg_Click_1(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            if (DialogResult.OK == openFileDialog.ShowDialog())
            {
                string path = openFileDialog.FileName;
                HOperatorSet.ReadImage(out img, path);
                HTuple channelNum;
                HOperatorSet.CountChannels(img, out channelNum);

                if (channelNum >= 3)
                {
                    imgR.Dispose(); imgG.Dispose(); imgB.Dispose(); imgGray.Dispose();
                    globalInspectItem.RgbToGray(img, out imgR, out imgG, out imgB, out imgGray);
                    hWindow_Final1.DrawModel = false;
                    hWindow_Final1.DispImage(img);
                    hWindow_Final1.DispObj(ho_SelectRegion, Color.Red);
                }
                else
                {
                    hWindow_Final1.DrawModel = false;
                    hWindow_Final1.DispImage(img);
                    hWindow_Final1.DispObj(ho_SelectRegion, Color.Red);
                }

            }
        }

        private void rbtn_maskEdit_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton radioButton = (RadioButton)sender;
            if (radioButton.Text == RegionModifyModel.增加.ToString())
            {
                if (radioButton.Checked)
                {
                    modifyModel = RegionModifyModel.增加;
                }
            }
            else if (radioButton.Text == RegionModifyModel.删除.ToString())
            {
                if (radioButton.Checked)
                {
                    modifyModel = RegionModifyModel.删除;
                }
            }
        }

        private void checkBox_MagicWand_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox_MagicWand.Checked)
            {
                DrawingMagicWand = true;
            }
            else
            {
                DrawingMagicWand = false;
            }
        }

        private void btn_ConnectRegion_Click(object sender, EventArgs e)
        {
            HOperatorSet.Union2(ho_SelectRegion, ho_ThRegion, out ho_SelectRegion);
            hWindow_Final1.ClearROI();
            hWindow_Final1.DispObj(ho_SelectRegion);
        }

        private void btn_DisConnectRegion_Click(object sender, EventArgs e)
        {
            HOperatorSet.Difference(ho_SelectRegion, ho_ThRegion, out ho_SelectRegion);
            hWindow_Final1.ClearROI();
            hWindow_Final1.DispObj(ho_SelectRegion);
        }

        private void btn_closeForm_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void ckb_drawModel_CheckedChanged_1(object sender, EventArgs e)
        {
            if (ckb_drawModel.Checked)
            {
                hWindow_Final1.DrawModel = false;
            }
            else
            {
                hWindow_Final1.DrawModel = true;
            }
        }
    }
}
