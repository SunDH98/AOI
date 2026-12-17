using HalconDotNet;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace InspectionSystem
{
    public partial class FormCartRegionManager : Form
    {
        public enum DrawMaskType
        {
            任意,
            矩形,
            圆形
        }
        private enum RegionModifyModel
        {
            增加,
            删除,
            无
        }

        //public FormCartRegionManager(string regionName, VisionInspectItem inspectItem)
        //{
        //    InitializeComponent();
        //    globalInspectItem = inspectItem;
        //    ModifyRegion = inspectItem.GetRegionItem(regionName);
        //    OriRegion = ModifyRegion.CartRegion.Clone();
        //    Init();
        //}
        public FormCartRegionManager(string regionName,VisionInspectPlat plat, VisionInspectItem inspectItem,VisionInspectDie die)
        {
            InitializeComponent();
            globalInspectItem = inspectItem;
            globalInspectDie = die;
            globalInspectPlat = plat;
            ModifyRegion = globalInspectDie.GetRegionItem(regionName);
            OriRegion = ModifyRegion.CartRegion.Clone();
            Init();
        }
        public FormCartRegionManager(HObject region, VisionInspectPlat plat, VisionInspectItem inspectItem, VisionInspectDie die)
        {
            InitializeComponent();
            globalInspectItem = inspectItem;
            globalInspectPlat = plat;
            globalInspectDie = die;
            OriRegion = region;
            Init();
        }

        public bool DrawingShapeRegion { get; set; } = false;
        public bool DrawingMagicWand { get; set; } = false;
        HObject singleRegion;
        /// <summary>
        /// 编辑区域
        /// </summary>
        HObject ho_SelectRegion;


        HObject OriRegion;

        HObject ho_ThRegion;

        CartoonRegion ModifyRegion;
        VisionInspectPlat globalInspectPlat;
        VisionInspectItem globalInspectItem;
        VisionInspectDie globalInspectDie;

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
            HOperatorSet.GenEmptyObj(out p_circle);
            HOperatorSet.GenEmptyObj(out ho_ThRegion);
         
            int locaX = 10;
            int locaY = 20;
            int num = 0;
          
            
            hWindow_Final1.DrawModel = true;

            string[] value = Enum.GetNames(typeof(DrawMaskType));
           

            int count = 0;
            foreach (var item in globalInspectDie.regions)
            {
                if (ModifyRegion == null || item.RegionName != ModifyRegion.RegionName)
                {
                    CheckBox checkBox = new CheckBox();
                    checkBox.Text = item.RegionName;
                    checkBox.BackColor = item.regionParam.RegionColor;
                    checkBox.Size = new Size(100, 30);
                    checkBox.Location = new Point(locaX, locaY + 30 * count);
                    checkBox.CheckedChanged += new EventHandler(CheckedChangedRegion);
                    gbx_regions.Controls.Add(checkBox);
                    count++;
                }
                else
                {
                    lbl_modiRegionName.Text = ModifyRegion.RegionName;
                    lbl_modiRegionName.BackColor = ModifyRegion.regionParam.RegionColor;
                }
            }


            MatchMeths.MatchItem matchItem = globalInspectPlat.globalMatchMeths.FirstOrDefault(s => s.Name == globalInspectItem.inspectItemParam.FollowMatchName);
            if (matchItem!=null)
            {
                //HObject emptyImage = new HObject();
                if (System.IO.File.Exists(matchItem.matchParamDir + "\\OriMatchImage.bmp"))
                {
                    HOperatorSet.ReadImage(out img, matchItem.matchParamDir + "\\OriMatchImage.bmp");

                    HTuple channelNum;
                    HOperatorSet.CountChannels(img, out channelNum);

                    if (channelNum >= 3)
                    {
                        imgR.Dispose(); imgG.Dispose(); imgB.Dispose(); imgGray.Dispose();
                        globalInspectItem.RgbToGray(img, out imgR, out imgG, out imgB, out imgGray);

                    }
                }
                else
                {
                    img.GenEmptyObj();
                    HOperatorSet.GenImageConst(out img, "byte", globalInspectItem.inspectItemParam.CartImageWidth, globalInspectItem.inspectItemParam.CartImageHeight);

                }
            }
     

            curImg = img;
            hWindow_Final1.DispImage(img);

            HOperatorSet.Union2(ho_SelectRegion, OriRegion, out ho_SelectRegion);
            hWindow_Final1.DispObj(ho_SelectRegion, ViewWindow.iColor.red);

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
            gbx_regions.Enabled = use;

        }
       

        private void HWindowControl_HMouseMove(object sender, HMouseEventArgs e)
        {
            if (DrawingShapeRegion)
            {
                return;
            }
            //简易版魔术棒实现
            if(DrawingMagicWand)
            {
                if (e.Button == MouseButtons.Left)
                {
                    HObject ho_ConnectionRegion, ho_ClosingRegion, ho_SelectRegion;

                    HTuple hv_GrayValue,hv_ThMin,hv_ThMax,hv_RegionNum;
                    
                    
                    HTuple hv_Index = null;
                    HTuple hv_Row = (int)e.Y;
                    HTuple hv_Column = (int)e.X;
                    HTuple W, H;


                    HOperatorSet.GetImageSize(curImg, out  W, out  H);
                    if ((hv_Row >= 0) && (hv_Row < H) && (hv_Column >= 0) && (hv_Column < W))
                    {
                        HOperatorSet.GetGrayval(curImg, hv_Row, hv_Column, out hv_GrayValue);
                        hv_ThMin = hv_GrayValue - Convert.ToInt32(nud_relation.Value);
                        hv_ThMax = hv_GrayValue + Convert.ToInt32(nud_relation.Value);
                        HOperatorSet.Threshold(curImg, out ho_ThRegion, hv_ThMin, hv_ThMax);
                        HOperatorSet.ClosingCircle(ho_ThRegion, out ho_ClosingRegion, Convert.ToInt16(nud_ClosingValue.Value));
                        if(checkBox_ThConnect.Checked)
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

        HObject p_circle = new HObject();

        private void RadioButtonChangedRegion(object sender, EventArgs e)
        {
            HTuple num;
            HOperatorSet.GenEmptyObj(out singleRegion);

            RadioButton radioButton1 = (RadioButton)sender;
            if (globalInspectDie != null)
            {
                if (radioButton1.Checked)
                {
                    globalInspectDie.GetRegionByColor(radioButton1.BackColor, out singleRegion);
                    HOperatorSet.CountObj(singleRegion, out num);
                    if (num > 0)
                    {
                        HOperatorSet.ConcatObj(ho_SelectRegion, singleRegion, out ho_SelectRegion);
                    }
                }
                else
                {
                    globalInspectDie.GetRegionByColor(radioButton1.BackColor, out singleRegion);
                    HOperatorSet.CountObj(singleRegion, out num);
                    if (num > 0)
                    {
                        HOperatorSet.Difference(ho_SelectRegion, singleRegion, out ho_SelectRegion);
                    }
                }

                HTuple Region_Area = null;
                HOperatorSet.RegionFeatures(ho_SelectRegion, "area", out Region_Area);
                HOperatorSet.TupleSum(Region_Area, out Region_Area);

                hWindow_Final1.ClearROI();
                hWindow_Final1.DispObj(ho_SelectRegion);

            }

        }

        /// <summary>
        /// 出现区域checkBox变换
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CheckedChangedRegion(object sender, EventArgs e)
        {
            HTuple num;
            HOperatorSet.GenEmptyObj(out singleRegion);

            CheckBox checkBox = (CheckBox)sender;
            if (globalInspectDie != null)
            {
                if (checkBox.Checked)
                {
                    globalInspectDie.GetRegionByColor(checkBox.BackColor, out singleRegion);
                    HOperatorSet.CountObj(singleRegion, out num);
                    if (num > 0)
                    {
                        HOperatorSet.ConcatObj(ho_SelectRegion, singleRegion, out ho_SelectRegion);
                    }
                }
                else
                {
                    globalInspectDie.GetRegionByColor(checkBox.BackColor, out singleRegion);
                    HOperatorSet.CountObj(singleRegion, out num);
                    if (num > 0)
                    {
                        HOperatorSet.Difference(ho_SelectRegion, singleRegion, out ho_SelectRegion);
                    }
                }

                HTuple Region_Area = null;
                HOperatorSet.RegionFeatures(ho_SelectRegion, "area", out Region_Area);
                HOperatorSet.TupleSum(Region_Area, out Region_Area);


                hWindow_Final1.ClearROI();
                hWindow_Final1.DispObj(ho_SelectRegion);

            }

        }

        private void btn_addRegion_Click(object sender, EventArgs e)
        {
            if (btn_addRegion.BackColor==Color.Green)
            {
                modifyModel = RegionModifyModel.增加;
                btn_addRegion.BackColor = Color.Red;
            }
            else if (btn_addRegion.BackColor==Color.Red)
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

        private void btn_reback_Click(object sender, EventArgs e)
        {
            ho_SelectRegion =OriRegion.Clone();
            hWindow_Final1.ClearROI();
            hWindow_Final1.DispObj(ho_SelectRegion);
        }

        private void btn_saveModiRegion_Click(object sender, EventArgs e)
        {
            //HObject emptyobj;
            //HObject ho_Skeleton;
            //HObject regionTemp;
            //HOperatorSet.GenEmptyObj(out emptyobj);
            //HOperatorSet.GenEmptyObj(out ho_Skeleton);
            //HOperatorSet.GenEmptyObj(out regionTemp);

            //HTuple hv_IsEqual = new HTuple();
            //HTuple hv_RegionArea = new HTuple(), hv_RegionSkeletonContLength = new HTuple(), hv_RegionNumber=new HTuple();
            //HOperatorSet.Union1(ho_SelectRegion, out ho_SelectRegion);
            //HOperatorSet.TestEqualObj(ho_SelectRegion, emptyobj, out hv_IsEqual);
            //if (hv_IsEqual != 1)
            //{
            //    ModifyRegion.regionParam.ImgWidth = globalInspectItem.inspectItemParam.CartImageWidth;
            //    ModifyRegion.regionParam.ImgHeight = globalInspectItem.inspectItemParam.CartImageHeight;
            //    ModifyRegion.UpdateInspectRegion(ho_SelectRegion);
            //    ModifyRegion.SaveInspectRegion();
            //    ModifyRegion.SaveParam();
            //}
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

        private void btn_loadImg_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
        
            if (DialogResult.OK == openFileDialog.ShowDialog())
            {
                string path = openFileDialog.FileName;
                HOperatorSet.ReadImage(out img, path);
                HTuple channelNum;
                HOperatorSet.CountChannels(img, out channelNum);

                if (channelNum>=3)
                {
                    imgR.Dispose();imgG.Dispose();imgB.Dispose();imgGray.Dispose();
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

        private void Btn_showImgH_Click(object sender, EventArgs e)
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

        private void rbtn_maskEdit_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton radioButton = (RadioButton)sender;
            if (radioButton.Text==RegionModifyModel.增加.ToString())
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

        private void btn_closeForm_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void Btn_dila_Click(object sender, EventArgs e)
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

        private void Btn_ero_Click(object sender, EventArgs e)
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

        private void Btn_innerDila_Click(object sender, EventArgs e)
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

        private void Btn_innerEro_Click(object sender, EventArgs e)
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

        private void Btn_showImgR_Click(object sender, EventArgs e)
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

        private void Btn_showImgG_Click(object sender, EventArgs e)
        {
            HTuple channelNum;
            HOperatorSet.CountChannels(img, out channelNum);

            if (channelNum >= 3)
            {
                curImg = imgG;
                hWindow_Final1.DrawModel = false;
                hWindow_Final1.DispImage(imgG);
                hWindow_Final1.DispObj(ho_SelectRegion, Color.Red);

            }
        }

        private void Btn_showImgB_Click(object sender, EventArgs e)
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

        private void Btn_showImgGray_Click(object sender, EventArgs e)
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

        private void Btn_showImgOri_Click(object sender, EventArgs e)
        {
            curImg = img;
            hWindow_Final1.DrawModel = false;
            hWindow_Final1.DispImage(img);
            hWindow_Final1.DispObj(ho_SelectRegion, Color.Red);
        }

        private void Btn_showImgS_Click(object sender, EventArgs e)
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

        private void Btn_showImgV_Click(object sender, EventArgs e)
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

        private void Btn_extraRegion_Click(object sender, EventArgs e)
        {
            //HOperatorSet.Threshold(curImg, out ho_ThRegion, Convert.ToInt16(textBox_ThMin.Text), Convert.ToInt16(textBox_ThMax.Text));
            //hWindow_Final1.DrawModel = false;
            //hWindow_Final1.ClearROI();
           
            //hWindow_Final1.DispObj(ho_ThRegion, Color.Red);
        }

        private void Btn_fillRegion_Click(object sender, EventArgs e)
        {
            
            HOperatorSet.Union2(ho_SelectRegion, ho_ThRegion, out ho_SelectRegion);
            hWindow_Final1.ClearROI();
            hWindow_Final1.DispObj(ho_SelectRegion);
            //hWindow_Final1.DispObj(ho_ThRegion);
        }

        private void CheckBox_MagicWand_CheckedChanged(object sender, EventArgs e)
        {
            if(checkBox_MagicWand.Checked)
            {
                DrawingMagicWand = true;
            }
            else
            {
                DrawingMagicWand = false;
            }
            
        }

        private void Btn_ClearRoi_Click(object sender, EventArgs e)
        {
            HOperatorSet.GenEmptyObj(out ho_SelectRegion);
            hWindow_Final1.ClearROI();
            hWindow_Final1.DispObj(ho_SelectRegion);
        }

        private void Btn_DisConnectRegion_Click(object sender, EventArgs e)
        {
            HOperatorSet.Difference(ho_SelectRegion, ho_ThRegion, out ho_SelectRegion);
            hWindow_Final1.ClearROI();
            hWindow_Final1.DispObj(ho_SelectRegion);
        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void gbx_fuction_Enter(object sender, EventArgs e)
        {

        }

        private void gbx_mutiChannel_Enter(object sender, EventArgs e)
        {

        }
    }

}
