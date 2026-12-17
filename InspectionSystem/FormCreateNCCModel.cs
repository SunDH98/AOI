using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using InspectionSystem.MatchMeths;
using HalconDotNet;
using System.IO;

namespace InspectionSystem
{
    public partial class FormCreateNCCModel : UserControl
    {
        public FormCreateNCCModel(string matchItemPath, MatchItemParam matchParam, BindingList<PublicFuctionMeth.ImageInfo> imageCryReducedInfos)
        {
            InitializeComponent();
            mImageCryReducedInfos = imageCryReducedInfos;
            Init();
         
            if (matchParam is NCCMatchParam)
            {
                globalMatchParam = matchParam as NCCMatchParam;
            }

            MatchItemPath = matchItemPath;
      
        
            lbx_CryImgInfo.SelectedIndex = -1;
            if (mImageCryReducedInfos.Count > 0)
            {
                lbx_CryImgInfo.SelectedIndex = 0;
            }
            string[] names = Enum.GetNames(typeof(ImageType));
            foreach (string item in names)
            {
                if (item != ImageType.原图.ToString())
                {
                    cbx_imageType.Items.Add(item);
                }

            }
            LoadParam();
        }
  
        List<string> InspectItemCol;
        NCCMatchParam globalMatchParam;
        string MatchItemPath;
        BindingList<PublicFuctionMeth.ImageInfo> mImageCryReducedInfos = new BindingList<PublicFuctionMeth.ImageInfo>();

        HObject MatchRectangle;
        HObject paintRegion;
        HObject maskRegion;
        HObject AffineRegion;

        HObject reviewImage;
        HObject ho_Image;
        HObject ho_ImageReduced;

        HTuple hv_ModelID = new HTuple();
        HTuple hv_AlignedRow = new HTuple(), hv_AlignedCol = new HTuple(), hv_AlignedAngle = new HTuple(), hv_AlignedScore = new HTuple();
        HTuple ImageWidth = new HTuple();
        HTuple ImageHeight = new HTuple();

        public void Init()
        {
            try
            {

                HOperatorSet.GenEmptyObj(out MatchRectangle);
                HOperatorSet.GenEmptyObj(out paintRegion);
                HOperatorSet.GenEmptyObj(out maskRegion);
                HOperatorSet.GenEmptyObj(out reviewImage);
                HOperatorSet.GenEmptyObj(out ho_Image);
                HOperatorSet.GenEmptyObj(out ho_ImageReduced);
                HOperatorSet.GenEmptyObj(out AffineRegion);

                //this.toolTip1.SetToolTip(this.button1, "保存模板和参数");

                hWindow_main.hWindowControl.HMouseMove += HWindowControl_HMouseMove;

                lbx_CryImgInfo.DataSource = mImageCryReducedInfos;
                lbx_CryImgInfo.DisplayMember = "Name";

            }
            catch (SystemException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
       
        private void HWindowControl_HMouseMove(object sender, HMouseEventArgs e)
        {
            if (ckb_addMaskRegion.Checked)
            {
                if (rbtn_maskAdd.Checked)
                {
                    if (e.Button == MouseButtons.Left)
                    {
                        HOperatorSet.GenCircle(out paintRegion, e.Y, e.X, Convert.ToInt16(nud_maskSize.Value));
                        HOperatorSet.Union2(maskRegion, paintRegion, out maskRegion);
                        hWindow_main.ClearROI();
                        hWindow_main.DispObj(maskRegion);
                    }
                }
                else if (rbtn_maskDel.Checked)
                {
                    if (e.Button == MouseButtons.Left)
                    {
                        HOperatorSet.GenCircle(out paintRegion, e.Y, e.X, Convert.ToInt16(nud_maskSize.Value));
                        HOperatorSet.Difference(maskRegion, paintRegion, out maskRegion);
                        hWindow_main.ClearROI();
                        hWindow_main.DispObj(maskRegion);
                    }
                }
            }
        }

        private void btn_initImage_Click(object sender, EventArgs e)
        {
            btn_deal.Enabled = true;

            reviewImage.Dispose();
            reviewImage = ho_Image.Clone();

            hWindow_main.DispImage(reviewImage);
        }

        private void btn_deal_Click(object sender, EventArgs e)
        {
            HObject img;

            if (reviewImage != null && reviewImage.IsInitialized())
            {
                img = reviewImage.Clone();
            }
            else
            {
                img = ho_Image.Clone();
            }

            HOperatorSet.Rgb1ToGray(img, out img);

            HObject tran;
            HOperatorSet.Threshold(img, out tran, Convert.ToInt16(nud_threMin.Value), Convert.ToInt16(nud_threMax.Value));
            HObject tran2;
            HOperatorSet.Connection(tran, out tran2);
            tran.Dispose();
            HOperatorSet.SelectShape(tran2, out tran, "area", "and", Convert.ToInt32(nud_filterMin.Value), Convert.ToInt32(nud_filterMax.Value));
            tran2.Dispose();
            HOperatorSet.ClosingCircle(tran, out tran2, Convert.ToInt32(nud_closeSize.Value));

            reviewImage.Dispose();
            HOperatorSet.PaintRegion(tran2, img, out reviewImage, 255, "fill");

            hWindow_main.DispImage(reviewImage);

            tran.Dispose();
            tran2.Dispose();
        }

        private void RegionSelect_button_Click(object sender, EventArgs e)
        {
            try
            {
               
                    HTuple hwindow = hWindow_main.HalconWindow;
                    //使显示窗体获取焦点
                    this.hWindow_main.Focus();

                    hWindow_main.DispImage(ho_Image);

                    HOperatorSet.SetColor(hwindow, "red");
                    HOperatorSet.SetDraw(hwindow, "fill");


                    HTuple row1, col1, row2, col2;
                    //图像移动和缩放功能失效

                    hWindow_main.DrawModel = true;
                    HOperatorSet.DrawRectangle1(hwindow, out row1, out col1, out row2, out col2);

                    hWindow_main.DrawModel = false;
                    HObject itemArea;
                    HOperatorSet.GenRectangle1(out itemArea, row1, col1, row2, col2);

                    HObject tran;
                    HOperatorSet.Union2(MatchRectangle, itemArea, out tran);
                    MatchRectangle.Dispose();
                    MatchRectangle = tran;

                    hWindow_main.DispObj(MatchRectangle, Color.Red);

                    row1.Dispose();
                    col1.Dispose();
                    row2.Dispose();
                    col2.Dispose();
                    itemArea.Dispose();
                

            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btn_showRegion_Click(object sender, EventArgs e)
        {
            hWindow_main.DispObj(MatchRectangle, Color.Green);
        }

        private void btn_ClearRegion_Click(object sender, EventArgs e)
        {
            MatchRectangle.Dispose();
            HOperatorSet.GenEmptyObj(out MatchRectangle);
        }

        private void ckb_addMaskRegion_CheckedChanged(object sender, EventArgs e)
        {
            if (ckb_addMaskRegion.Checked)
            {
                hWindow_main.DrawModel = true;
            }
            else
            {
                hWindow_main.DrawModel = false;
            }
        }

        private void btn_clearMask_Click(object sender, EventArgs e)
        {
            maskRegion.Dispose();
            HOperatorSet.GenEmptyObj(out maskRegion);
            hWindow_main.ClearROI();
        }

        private void lbx_CryImgInfo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbx_CryImgInfo.SelectedIndex != -1)
            {
                ho_Image = mImageCryReducedInfos[lbx_CryImgInfo.SelectedIndex].Image.Clone();

                ImageWidth.Dispose(); ImageHeight.Dispose();
                HOperatorSet.GetImageSize(ho_Image, out ImageWidth, out ImageHeight);

                reviewImage.Dispose();
                reviewImage = ho_Image.Clone();
                hWindow_main.DispImage(ho_Image);
            }
        }

        private void btn_startCreate_Click(object sender, EventArgs e)
        {
            HObject constImage = new HObject();
            HObject tran = new HObject();
            HObject contour = new HObject();
            HTuple NumLevels = Convert.ToInt16(this.txt_numLevels.Text);
            HTuple AngleStart = Convert.ToInt16(this.txt_angleStart.Text);
            HTuple AngleExtent = Convert.ToInt16(this.txt_angleExtents.Text);
            HTuple AngleSteps = null;
            if (ckb_autoAngleSteps.Checked)
            {
                AngleSteps = new HTuple("auto");
            }
            else
            {
                if (cbx_angleSteps.Text != string.Empty)
                {
                    AngleSteps = new HTuple(Convert.ToDouble(cbx_angleSteps.Text.ToString()));
                }
                else
                {
                    AngleSteps = new HTuple(Convert.ToDouble(cbx_angleSteps.SelectedItem.ToString()));
                }

            }

            HTuple Optimization = new HTuple(cbx_optimization.SelectedItem.ToString());
            //HTuple findNumLevels = new HTuple(Convert.ToDouble(nud_findNumlevelMin.Value)).TupleConcat(new HTuple(Convert.ToDouble(nud_findNumLevelMax.Value)));
     
            HTuple findAngleStart = new HTuple(Convert.ToDouble(this.txt_testAngleStart.Text));
            HTuple findAngleExtent = Convert.ToInt16(this.txt_testAngleExtent.Text);
            HTuple findMinScore = Convert.ToDouble(this.txt_testScore.Text);
            HTuple findNumCount = Convert.ToInt32(this.txt_testNumCount.Text);
            HTuple findOverLap = Convert.ToDouble(txt_testMaxOverLap.Text);
            HTuple Metric = new HTuple(cbx_polarity.SelectedItem.ToString());

            HObject regionArea;
            HOperatorSet.GenEmptyObj(out regionArea);

            HTuple channel = new HTuple();
            HOperatorSet.CountChannels(reviewImage, out channel);
            if (channel != 1)
            {
                MessageBox.Show("不支持彩色图像进行该模板的定位");
            }

            HOperatorSet.Difference(MatchRectangle, maskRegion, out regionArea);
            ho_ImageReduced.Dispose();
            HOperatorSet.ReduceDomain(reviewImage, regionArea, out ho_ImageReduced);
            hv_ModelID.Dispose();
            HOperatorSet.CreateNccModel(ho_ImageReduced, NumLevels, AngleStart.TupleRad(), AngleExtent.TupleRad(), AngleSteps, Metric, out hv_ModelID);
            if (hv_ModelID.Length==0)
            {
                MessageBox.Show("创建模型句柄失败");
                return;
            }
            hWindow_main.DispImage(reviewImage);

            hv_AlignedRow.Dispose(); hv_AlignedCol.Dispose(); hv_AlignedAngle.Dispose(); hv_AlignedScore.Dispose();
            HOperatorSet.FindNccModel(reviewImage, hv_ModelID, findAngleStart.TupleRad(), findAngleExtent.TupleRad(), findMinScore, findNumCount, findOverLap, "true", 0, out hv_AlignedRow, out hv_AlignedCol, out hv_AlignedAngle, out hv_AlignedScore);
            if (hv_AlignedRow.Length == 0)
            {
                MessageBox.Show("未匹配到晶粒");
                return;
            }
            if (hv_AlignedRow.Length > 1)
            {
                MessageBox.Show("匹配数目过多");
                return;
            }
            HOperatorSet.SetNccModelOrigin(hv_ModelID, ImageHeight / 2 - hv_AlignedRow, ImageWidth / 2 - hv_AlignedCol);

            hv_AlignedRow.Dispose(); hv_AlignedCol.Dispose(); hv_AlignedAngle.Dispose(); hv_AlignedScore.Dispose();
         
            HOperatorSet.FindNccModel(reviewImage, hv_ModelID, findAngleStart.TupleRad(), findAngleExtent.TupleRad(), findMinScore, findNumCount, findOverLap, "true", 0, out hv_AlignedRow, out hv_AlignedCol, out hv_AlignedAngle, out hv_AlignedScore);


            if (hv_AlignedRow.Length > 0)
            {
                HObject region;
                HOperatorSet.GetNccModelRegion(out region, hv_ModelID);
                HOperatorSet.SetDraw(hWindow_main.HalconWindow, "margin");
                dev_display_shape_matching_results(region, "red", hv_AlignedRow, hv_AlignedCol, hv_AlignedAngle, hv_AlignedScore, 1, 1, 0, hWindow_main.HalconWindow);
            }
            else
            {
                MessageBox.Show("模板为空！");
            }
        }

        void LoadParam()
        {
            if (globalMatchParam != null)
            {
                cbx_optimization.SelectedItem = globalMatchParam.Create0ptimization;
                txt_numLevels.Text = globalMatchParam.CreateNumLevel.ToString();
                txt_angleStart.Text = globalMatchParam.CreateAngleStart.ToString();
                txt_angleExtents.Text = globalMatchParam.CreateAngleExtent.ToString();
                cbx_angleSteps.Text = globalMatchParam.CreateAngleSteps.ToString();
                cbx_polarity.Text = globalMatchParam.CreatePolarity.ToString();
                cbx_optimization.Text = globalMatchParam.Create0ptimization.ToString();

                txt_testNumCount.Text = globalMatchParam.NumMatches.ToString();
                txt_testScore.Text = globalMatchParam.ScoreThd.ToString();
                txt_testAngleStart.Text = globalMatchParam.AngleStartRad.ToString();
                txt_testAngleExtent.Text = globalMatchParam.AngleExtentRad.ToString();
                txt_testMaxOverLap.Text = globalMatchParam.MaxOverlap.ToString();
              

                ckb_autoAngleSteps.Checked = globalMatchParam.useAutoAngleSteps;

                cbx_useScaleImage.Checked = globalMatchParam.UseScaleImage;
                nud_add.Value = Convert.ToDecimal(globalMatchParam.ScaleAdd);
                nud_meanNum.Value = globalMatchParam.ScaleMult;

                cbx_enableMean.Checked = globalMatchParam.UseMedian;
                nud_MeanSize.Value = globalMatchParam.MedianSize;


                cbx_enableEmphasize.Checked = globalMatchParam.UseEmphasize;
                nud_emphasizeArea.Value = globalMatchParam.EmphasizeArea;
                nud_emphasizeFactor.Value = globalMatchParam.EmphasizeFactor;

                cbx_enableGauss.Checked = globalMatchParam.UseGauss;
                nud_gaussSize.Value = globalMatchParam.GaussSize;


            

                if (File.Exists(MatchItemPath + "\\OriMatchImage.bmp"))
                {
                    ho_Image.Dispose();
                    HOperatorSet.ReadImage(out ho_Image, MatchItemPath + "\\OriMatchImage.bmp");
                    hWindow_main.DispImage(ho_Image);
                    mImageCryReducedInfos.Add(new PublicFuctionMeth.ImageInfo("OriMatchImage.bmp", MatchItemPath + "\\OriMatchImage.bmp", ho_Image));

                }
                if (File.Exists(MatchItemPath + "\\MaskRegion.hobj"))
                {
                    maskRegion.Dispose();
                    HOperatorSet.ReadRegion(out maskRegion, MatchItemPath + "\\MaskRegion.hobj");
                }
                else
                {
                    maskRegion.Dispose();
                    HOperatorSet.GenEmptyObj(out maskRegion);
                }

                if (File.Exists(MatchItemPath + "\\MatchRegion.hobj"))
                {
                    MatchRectangle.Dispose();
                    HOperatorSet.ReadRegion(out MatchRectangle, MatchItemPath + "\\MatchRegion.hobj");
                }
                else
                {
                    MatchRectangle.Dispose();
                    HOperatorSet.GenEmptyObj(out MatchRectangle);
                }
                cbx_imageType.SelectedItem = ((ImageType)globalMatchParam.ImageType).ToString();
             
            }
        }

        private void hWindow_main_DragDrop(object sender, DragEventArgs e)
        {
            try
            {
                if (e.Data.GetDataPresent(DataFormats.FileDrop))
                {
                    string[] strs = (string[])e.Data.GetData(DataFormats.FileDrop);
                    if (strs.Length > 0)
                    {
                        if (File.Exists(strs[0]))
                        {
                            if (ho_Image != null) ho_Image.Dispose();
                            HOperatorSet.ReadImage(out ho_Image, strs[0]);
                            ImageWidth.Dispose(); ImageHeight.Dispose();
                            HOperatorSet.GetImageSize(ho_Image, out ImageWidth, out ImageHeight);
                            hWindow_main.DispImage(ho_Image);
                            reviewImage.Dispose();
                            reviewImage = ho_Image.Clone();


                            mImageCryReducedInfos.Add(new PublicFuctionMeth.ImageInfo(strs[0].Substring(0, strs[0].LastIndexOf('\\') + 1), strs[0], ho_Image));
                        }
                        else
                        {
                            MessageBox.Show("图像文件不存在");
                        }
                    }
                }
            }
            catch (SystemException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void hWindow_main_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.Bitmap, true) || e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Link;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        private void btn_enableScaleImage_Click(object sender, EventArgs e)
        {
            if (ho_Image != null && ho_Image.IsInitialized())
            {
                reviewImage.Dispose();
                if (cbx_enableMean.Checked)
                {
                    int meanSize = Convert.ToInt32(nud_MeanSize.Value.ToString());
                    HObject tran;
                    HOperatorSet.MeanImage(ho_Image, out tran, meanSize, meanSize);

                    reviewImage = tran;
                }
                else
                {
                    reviewImage = ho_Image.Clone();
                }
                if (cbx_enableGauss.Checked)
                {
                    int meanSize = Convert.ToInt32(nud_gaussSize.Value.ToString());
                    HObject tran;
                    HOperatorSet.GaussFilter(reviewImage, out tran, meanSize);
                    reviewImage.Dispose();
                    reviewImage = tran;
                }

                if (cbx_useScaleImage.Checked)
                {
                    HObject tran;
                    HOperatorSet.ScaleImage(reviewImage, out tran, Convert.ToInt32(nud_meanNum.Value), Convert.ToDouble(nud_add.Value));
                    reviewImage.Dispose();
                    reviewImage = tran;
                }
                if (cbx_enableEmphasize.Checked)
                {
                    HObject tran;
                    int area = Convert.ToInt32(nud_emphasizeArea.Value.ToString());
                    int factor = Convert.ToInt32(nud_emphasizeFactor.Value.ToString());
                    HOperatorSet.Emphasize(reviewImage, out tran, area, area, factor);
                    reviewImage.Dispose();
                    reviewImage = tran;
                }

                hWindow_main.DispImage(reviewImage);
            }
        }

        private void btn_tranToGray_Click(object sender, EventArgs e)
        {
            HTuple channel;
            HOperatorSet.CountChannels(reviewImage, out channel);
            if (channel==3)
            {
                HObject tran;
                HOperatorSet.Rgb1ToGray(reviewImage, out tran);
                reviewImage.Dispose();
                reviewImage = tran;
            }
        }

        private void brn_drawSearchRegion_Click(object sender, EventArgs e)
        {
            if (cbx_enableSearch.Checked)
            {
                try
                {
                    FormSetMatchSearchRegion form = new FormSetMatchSearchRegion(ho_Image);
                    form.A_updateSearchRegion += UpdateSearchRegion;
                    form.ShowDialog();

                }
                catch (System.Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else
            {
                MessageBox.Show("未启用搜索区域");
            }
        }
        public void UpdateSearchRegion(HObject searchRegion)
        {

            globalMatchParam.SearchRegion.Dispose();
            globalMatchParam.SearchRegion = searchRegion.Clone();

            //HOperatorSet.WriteRegion(searchRegion, "C:\\3.hobj");


        }

        private void btn_drawAffineRegion_Click(object sender, EventArgs e)
        {
            if (cbx_enableAffineRegion.Checked)
            {
                try
                {
                    if (!Test_HObject_Empty(ref ho_Image))
                    {
                        HTuple hwindow = hWindow_main.HalconWindow;
                        //使显示窗体获取焦点
                        this.hWindow_main.Focus();

                        hWindow_main.DispImage(ho_Image);

                        HOperatorSet.SetColor(hwindow, "red");
                        HOperatorSet.SetDraw(hwindow, "fill");


                        HTuple row1, col1, row2, col2;
                        //图像移动和缩放功能失效

                        hWindow_main.DrawModel = true;
                        HOperatorSet.DrawRectangle1(hwindow, out row1, out col1, out row2, out col2);

                        hWindow_main.DrawModel = false;
                        HObject itemArea;
                        HOperatorSet.GenRectangle1(out itemArea, row1, col1, row2, col2);

                        HObject tran;
                        HOperatorSet.Union2(AffineRegion, itemArea, out tran);
                        AffineRegion.Dispose();
                        AffineRegion = tran;

                        hWindow_main.DispObj(AffineRegion, Color.Orange);

                        row1.Dispose();
                        col1.Dispose();
                        row2.Dispose();
                        col2.Dispose();
                        itemArea.Dispose();
                    }

                }
                catch (System.Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else
            {
                MessageBox.Show("未启用映射区域");
            }
        }
        /// <summary>
        /// 判断HObject对象是否为空，为空返回true
        /// </summary>
        /// <param name="hobject"></param>
        /// <returns></returns>
        private bool Test_HObject_Empty(ref HObject hobject)
        {
            HObject Empty_hobject;
            HObject Empty_horegion;
            HTuple Equal_Num = null;
            HOperatorSet.GenEmptyObj(out Empty_hobject);
            HOperatorSet.GenEmptyRegion(out Empty_horegion);
            if (hobject != null)
            {
                bool bInit = hobject.IsInitialized();
                if (bInit == false)
                {
                    return true;
                }
                HOperatorSet.TestEqualObj(hobject, Empty_hobject, out Equal_Num);
                if (1 == Equal_Num)
                {
                    return true;
                }
                else
                {
                    HOperatorSet.TestEqualRegion(hobject, Empty_horegion, out Equal_Num);
                    if (1 == Equal_Num)
                    {
                        return true;
                    }
                }
            }
            else
            {
                return true;
            }
            return false;
        }

        private void btn_clearAffineRegion_Click(object sender, EventArgs e)
        {
            AffineRegion.Dispose();
            HOperatorSet.GenEmptyRegion(out AffineRegion);
        }

        public void SaveParam()
        {
            if (globalMatchParam != null)
            {
                HTuple height, width;
                HOperatorSet.GetImageSize(reviewImage, out width, out height);
                globalMatchParam.CryWidth = width.I;
                globalMatchParam.CryHeight = height.I;
                globalMatchParam.ModelID = hv_ModelID;
                if (hv_AlignedRow.Length == 0)
                {
                    return;
                }
                globalMatchParam.MatchBaseLocaRow = (float)hv_AlignedRow[0].D;
                globalMatchParam.MatchBaseLocaCol = (float)hv_AlignedCol[0].D;
                globalMatchParam.MatchBaseLocaPhi = (float)hv_AlignedAngle[0].D;
        
                globalMatchParam.NumMatches = Convert.ToInt32(txt_testNumCount.Text);
                globalMatchParam.ScoreThd = Convert.ToDouble(txt_testScore.Text);
                globalMatchParam.AngleStartRad = Convert.ToDouble(txt_testAngleStart.Text);
                globalMatchParam.AngleExtentRad = Convert.ToDouble(txt_testAngleExtent.Text);
                globalMatchParam.MaxOverlap = Convert.ToDouble(txt_testMaxOverLap.Text);

           
                globalMatchParam.CreateNumLevel = Convert.ToInt16(txt_numLevels.Text);
                globalMatchParam.CreateAngleStart = Convert.ToDouble(txt_angleStart.Text);
                globalMatchParam.CreateAngleExtent = Convert.ToDouble(txt_angleExtents.Text);
                globalMatchParam.CreateAngleSteps = Convert.ToDouble(cbx_angleSteps.Text);
                globalMatchParam.CreatePolarity = cbx_polarity.Text;
                globalMatchParam.Create0ptimization = cbx_optimization.Text;

                globalMatchParam.useAutoAngleSteps = ckb_autoAngleSteps.Checked;

                globalMatchParam.UseScaleImage = cbx_useScaleImage.Checked;
                globalMatchParam.ScaleAdd = Convert.ToDouble(nud_add.Value);
                globalMatchParam.ScaleMult = Convert.ToInt16(nud_meanNum.Value);

                globalMatchParam.MedianSize = Convert.ToInt16(nud_MeanSize.Value);
                globalMatchParam.UseMedian = cbx_enableMean.Checked;

                globalMatchParam.GaussSize = Convert.ToInt16(nud_gaussSize.Value);
                globalMatchParam.UseGauss = cbx_enableGauss.Checked;

                globalMatchParam.UseEmphasize = cbx_enableEmphasize.Checked;
                globalMatchParam.EmphasizeArea = Convert.ToInt16(nud_emphasizeArea.Value);
                globalMatchParam.EmphasizeFactor = Convert.ToInt16(nud_emphasizeFactor.Value);

                if (globalMatchParam.UseMedian || globalMatchParam.UseScaleImage || globalMatchParam.UseGauss || globalMatchParam.UseEmphasize)
                {
                    globalMatchParam.StartDealFuction = true;
                }
                else
                {
                    globalMatchParam.StartDealFuction = false;
                }



                if (File.Exists(MatchItemPath + "\\Model.shm"))
                {
                    File.Delete(MatchItemPath + "\\Model.shm");
                }
                HOperatorSet.WriteNccModel(hv_ModelID, MatchItemPath + "\\Model.shm");

                HOperatorSet.WriteImage(ho_Image, "bmp", 0, MatchItemPath + "\\OriMatchImage.bmp");
                HOperatorSet.WriteImage(ho_Image, "bmp", 0, MatchItemPath + "\\MatchImage.bmp");

                HOperatorSet.WriteRegion(maskRegion, MatchItemPath + "\\MaskRegion.hobj");

                HOperatorSet.WriteRegion(MatchRectangle, MatchItemPath + "\\MatchRegion.hobj");

                globalMatchParam.EnalbeAffineRegion = cbx_enableAffineRegion.Checked;
                if (globalMatchParam.EnalbeAffineRegion)
                {
                    globalMatchParam.AffineRegion.Dispose();
                    globalMatchParam.AffineRegion = AffineRegion.Clone();
                    HOperatorSet.WriteRegion(AffineRegion, MatchItemPath + "\\AffineRegion.hobj");
                }


                globalMatchParam.EnableSearchRegion = cbx_enableSearch.Checked;
                if (globalMatchParam.EnableSearchRegion)
                {
                    HObject emptyRegion;
                    HTuple isEqual;
                    HOperatorSet.GenEmptyRegion(out emptyRegion);
                    HOperatorSet.TestEqualRegion(globalMatchParam.SearchRegion, emptyRegion, out isEqual);
                    if (isEqual.Length > 0 && isEqual == 1)
                    {
                        MessageBox.Show("已启用搜索区域定位,但未设置搜索区!");
                        return;
                    }
                    HOperatorSet.WriteRegion(globalMatchParam.SearchRegion, MatchItemPath + "\\SearchRegion.hobj");
                }

                globalMatchParam.ImageType = (int)((ImageType)(Enum.Parse(typeof(ImageType), cbx_imageType.SelectedItem.ToString())));

            }
        }
        #region halcon自带方法
        /// <summary>
        /// 显示所有的定位结果,带定位分数
        /// </summary>
        /// <param name="hv_ModelID"></param>模板ID
        /// <param name="hv_Color"></param>显示的颜色
        /// <param name="hv_Row"></param>定位到的行数据
        /// <param name="hv_Column"></param>定位到的列数据
        /// <param name="hv_Angle"></param>定位到的角度数据
        /// <param name="hv_Score"></param>定位到的分数数据
        /// <param name="hv_ScaleR"></param>1
        /// <param name="hv_ScaleC"></param>1
        /// <param name="hv_Model"></param>0
        /// <param name="windHandle"></param>显示的窗体句柄
        public void dev_display_shape_matching_results(HObject region, HTuple hv_Color,
                            HTuple hv_Row, HTuple hv_Column, HTuple hv_Angle, HTuple hv_Score, HTuple hv_ScaleR, HTuple hv_ScaleC,
                            HTuple hv_Model, HTuple windHandle)
        {

            // Local iconic variables 

            HObject  ho_ContoursAffinTrans = null;

            // Local control variables 

            HTuple hv_NumMatches = null, hv_Index = new HTuple();
            HTuple hv_Match = new HTuple(), hv_HomMat2DIdentity = new HTuple();
            HTuple hv_HomMat2DScale = new HTuple(), hv_HomMat2DRotate = new HTuple();
            HTuple hv_HomMat2DTranslate = new HTuple();
            HTuple hv_Model_COPY_INP_TMP = hv_Model.Clone();
            HTuple hv_ScaleC_COPY_INP_TMP = hv_ScaleC.Clone();
            HTuple hv_ScaleR_COPY_INP_TMP = hv_ScaleR.Clone();
            HTuple ClassType = new HTuple();
            // Initialize local and output iconic variables 
        
            HOperatorSet.GenEmptyObj(out ho_ContoursAffinTrans);
            try
            {
                //This procedure displays the results of Shape-Based Matching.
                //
                if (hv_Row != null && hv_Row.Length > 0)
                {
                    hv_NumMatches = new HTuple(hv_Row.TupleLength());
                }
                else
                {
                    hv_NumMatches = 0;
                }
                if ((int)(new HTuple(hv_NumMatches.TupleGreater(0))) != 0)
                {
                    if ((int)(new HTuple((new HTuple(hv_ScaleR_COPY_INP_TMP.TupleLength())).TupleEqual(1))) != 0)
                    {
                        HOperatorSet.TupleGenConst(hv_NumMatches, hv_ScaleR_COPY_INP_TMP, out hv_ScaleR_COPY_INP_TMP);
                    }
                    if ((int)(new HTuple((new HTuple(hv_ScaleC_COPY_INP_TMP.TupleLength())).TupleEqual(1))) != 0)
                    {
                        HOperatorSet.TupleGenConst(hv_NumMatches, hv_ScaleC_COPY_INP_TMP, out hv_ScaleC_COPY_INP_TMP);
                    }
                    if ((int)(new HTuple((new HTuple(hv_Model_COPY_INP_TMP.TupleLength())).TupleEqual(0))) != 0)
                    {
                        HOperatorSet.TupleGenConst(hv_NumMatches, 0, out hv_Model_COPY_INP_TMP);
                    }
                    else if ((int)(new HTuple((new HTuple(hv_Model_COPY_INP_TMP.TupleLength())).TupleEqual(1))) != 0)
                    {
                        HOperatorSet.TupleGenConst(hv_NumMatches, hv_Model_COPY_INP_TMP, out hv_Model_COPY_INP_TMP);
                    }
                    for (hv_Index = 0; (int)hv_Index <= (int)((new HTuple(hv_ModelID.TupleLength())) - 1); hv_Index = (int)hv_Index + 1)
                    {
                      
                        HOperatorSet.SetColor(windHandle, hv_Color.TupleSelect(hv_Index % (new HTuple(hv_Color.TupleLength()))));

                        HTuple end_val18 = hv_NumMatches - 1;
                        HTuple step_val18 = 1;
                        for (hv_Match = 0; hv_Match.Continue(end_val18, step_val18); hv_Match = hv_Match.TupleAdd(step_val18))
                        {
                            if ((int)(new HTuple(hv_Index.TupleEqual(hv_Model_COPY_INP_TMP.TupleSelect(hv_Match)))) != 0)
                            {
                                HOperatorSet.HomMat2dIdentity(out hv_HomMat2DIdentity);
                                HOperatorSet.HomMat2dScale(hv_HomMat2DIdentity, hv_ScaleR_COPY_INP_TMP.TupleSelect(
                                    hv_Match), hv_ScaleC_COPY_INP_TMP.TupleSelect(hv_Match), 0, 0,
                                    out hv_HomMat2DScale);
                                HOperatorSet.HomMat2dRotate(hv_HomMat2DScale, hv_Angle.TupleSelect(
                                    hv_Match), 0, 0, out hv_HomMat2DRotate);
                                HOperatorSet.HomMat2dTranslate(hv_HomMat2DRotate, hv_Row.TupleSelect(
                                    hv_Match), hv_Column.TupleSelect(hv_Match), out hv_HomMat2DTranslate);
                                ho_ContoursAffinTrans.Dispose();

                                ClassType.Dispose();
                                HOperatorSet.GetObjClass(region, out ClassType);
                                ho_ContoursAffinTrans.Dispose();
                                if (ClassType == "XLD")
                                {
                                    HOperatorSet.AffineTransContourXld(region, out ho_ContoursAffinTrans, hv_HomMat2DTranslate);
                                }
                                else if (ClassType == "region")
                                {
                                    HOperatorSet.AffineTransRegion(region, out ho_ContoursAffinTrans, hv_HomMat2DTranslate, "nearest_neighbor");
                                }

                                HOperatorSet.DispObj(ho_ContoursAffinTrans, windHandle);

                                disp_message(windHandle, "Score = " + hv_Score.TupleSelect(hv_Match), "image", hv_Row.TupleSelect(hv_Match), hv_Column.TupleSelect(hv_Match), "red", "true");
                            }
                        }
                    }
                }
             
                ho_ContoursAffinTrans.Dispose();
                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_ContoursAffinTrans.Dispose();

                throw HDevExpDefaultException;
            }
        }

        public void disp_message(HTuple hv_WindowHandle, HTuple hv_String, HTuple hv_CoordSystem, HTuple hv_Row, HTuple hv_Column, HTuple hv_Color, HTuple hv_Box)
        {

            HTuple hv_Red = null, hv_Green = null, hv_Blue = null;
            HTuple hv_Row1Part = null, hv_Column1Part = null, hv_Row2Part = null;
            HTuple hv_Column2Part = null, hv_RowWin = null, hv_ColumnWin = null;
            HTuple hv_WidthWin = null, hv_HeightWin = null, hv_MaxAscent = null;
            HTuple hv_MaxDescent = null, hv_MaxWidth = null, hv_MaxHeight = null;
            HTuple hv_R1 = new HTuple(), hv_C1 = new HTuple(), hv_FactorRow = new HTuple();
            HTuple hv_FactorColumn = new HTuple(), hv_UseShadow = null;
            HTuple hv_ShadowColor = null, hv_Exception = new HTuple();
            HTuple hv_Width = new HTuple(), hv_Index = new HTuple();
            HTuple hv_Ascent = new HTuple(), hv_Descent = new HTuple();
            HTuple hv_W = new HTuple(), hv_H = new HTuple(), hv_FrameHeight = new HTuple();
            HTuple hv_FrameWidth = new HTuple(), hv_R2 = new HTuple();
            HTuple hv_C2 = new HTuple(), hv_DrawMode = new HTuple();
            HTuple hv_CurrentColor = new HTuple();
            HTuple hv_Box_COPY_INP_TMP = hv_Box.Clone();
            HTuple hv_Color_COPY_INP_TMP = hv_Color.Clone();
            HTuple hv_Column_COPY_INP_TMP = hv_Column.Clone();
            HTuple hv_Row_COPY_INP_TMP = hv_Row.Clone();
            HTuple hv_String_COPY_INP_TMP = hv_String.Clone();


            //Prepare window
            HOperatorSet.GetRgb(hv_WindowHandle, out hv_Red, out hv_Green, out hv_Blue);
            HOperatorSet.GetPart(hv_WindowHandle, out hv_Row1Part, out hv_Column1Part, out hv_Row2Part,
                out hv_Column2Part);
            HOperatorSet.GetWindowExtents(hv_WindowHandle, out hv_RowWin, out hv_ColumnWin,
                out hv_WidthWin, out hv_HeightWin);
            HOperatorSet.SetPart(hv_WindowHandle, 0, 0, hv_HeightWin - 1, hv_WidthWin - 1);
            //
            //default settings
            if ((int)(new HTuple(hv_Row_COPY_INP_TMP.TupleEqual(-1))) != 0)
            {
                hv_Row_COPY_INP_TMP = 12;
            }
            if ((int)(new HTuple(hv_Column_COPY_INP_TMP.TupleEqual(-1))) != 0)
            {
                hv_Column_COPY_INP_TMP = 12;
            }
            if ((int)(new HTuple(hv_Color_COPY_INP_TMP.TupleEqual(new HTuple()))) != 0)
            {
                hv_Color_COPY_INP_TMP = "";
            }
            //
            hv_String_COPY_INP_TMP = ((("" + hv_String_COPY_INP_TMP) + "")).TupleSplit("\n");
            //
            //Estimate extentions of text depending on font size.
            HOperatorSet.GetFontExtents(hv_WindowHandle, out hv_MaxAscent, out hv_MaxDescent,
                out hv_MaxWidth, out hv_MaxHeight);
            if ((int)(new HTuple(hv_CoordSystem.TupleEqual("window"))) != 0)
            {
                hv_R1 = hv_Row_COPY_INP_TMP.Clone();
                hv_C1 = hv_Column_COPY_INP_TMP.Clone();
            }
            else
            {
                //Transform image to window coordinates
                hv_FactorRow = (1.0 * hv_HeightWin) / ((hv_Row2Part - hv_Row1Part) + 1);
                hv_FactorColumn = (1.0 * hv_WidthWin) / ((hv_Column2Part - hv_Column1Part) + 1);
                hv_R1 = ((hv_Row_COPY_INP_TMP - hv_Row1Part) + 0.5) * hv_FactorRow;
                hv_C1 = ((hv_Column_COPY_INP_TMP - hv_Column1Part) + 0.5) * hv_FactorColumn;
            }
            //
            //Display text box depending on text size
            hv_UseShadow = 1;
            hv_ShadowColor = "gray";
            if ((int)(new HTuple(((hv_Box_COPY_INP_TMP.TupleSelect(0))).TupleEqual("true"))) != 0)
            {
                if (hv_Box_COPY_INP_TMP == null)
                    hv_Box_COPY_INP_TMP = new HTuple();
                hv_Box_COPY_INP_TMP[0] = "#fce9d4";
                hv_ShadowColor = "#f28d26";
            }
            if ((int)(new HTuple((new HTuple(hv_Box_COPY_INP_TMP.TupleLength())).TupleGreater(
                1))) != 0)
            {
                if ((int)(new HTuple(((hv_Box_COPY_INP_TMP.TupleSelect(1))).TupleEqual("true"))) != 0)
                {
                    //Use default ShadowColor set above
                }
                else if ((int)(new HTuple(((hv_Box_COPY_INP_TMP.TupleSelect(1))).TupleEqual(
                    "false"))) != 0)
                {
                    hv_UseShadow = 0;
                }
                else
                {
                    hv_ShadowColor = hv_Box_COPY_INP_TMP[1];
                    //Valid color?
                    try
                    {
                        HOperatorSet.SetColor(hv_WindowHandle, hv_Box_COPY_INP_TMP.TupleSelect(
                            1));
                    }
                    // catch (Exception) 
                    catch (HalconException HDevExpDefaultException1)
                    {
                        HDevExpDefaultException1.ToHTuple(out hv_Exception);
                        hv_Exception = "Wrong value of control parameter Box[1] (must be a 'true', 'false', or a valid color string)";
                        throw new HalconException(hv_Exception);
                    }
                }
            }
            if ((int)(new HTuple(((hv_Box_COPY_INP_TMP.TupleSelect(0))).TupleNotEqual("false"))) != 0)
            {
                //Valid color?
                try
                {
                    HOperatorSet.SetColor(hv_WindowHandle, hv_Box_COPY_INP_TMP.TupleSelect(0));
                }
                // catch (Exception) 
                catch (HalconException HDevExpDefaultException1)
                {
                    HDevExpDefaultException1.ToHTuple(out hv_Exception);
                    hv_Exception = "Wrong value of control parameter Box[0] (must be a 'true', 'false', or a valid color string)";
                    throw new HalconException(hv_Exception);
                }
                //Calculate box extents
                hv_String_COPY_INP_TMP = (" " + hv_String_COPY_INP_TMP) + " ";
                hv_Width = new HTuple();
                for (hv_Index = 0; (int)hv_Index <= (int)((new HTuple(hv_String_COPY_INP_TMP.TupleLength()
                    )) - 1); hv_Index = (int)hv_Index + 1)
                {
                    HOperatorSet.GetStringExtents(hv_WindowHandle, hv_String_COPY_INP_TMP.TupleSelect(
                        hv_Index), out hv_Ascent, out hv_Descent, out hv_W, out hv_H);
                    hv_Width = hv_Width.TupleConcat(hv_W);
                }
                hv_FrameHeight = hv_MaxHeight * (new HTuple(hv_String_COPY_INP_TMP.TupleLength()
                    ));
                hv_FrameWidth = (((new HTuple(0)).TupleConcat(hv_Width))).TupleMax();
                hv_R2 = hv_R1 + hv_FrameHeight;
                hv_C2 = hv_C1 + hv_FrameWidth;
                //Display rectangles
                HOperatorSet.GetDraw(hv_WindowHandle, out hv_DrawMode);
                HOperatorSet.SetDraw(hv_WindowHandle, "fill");
                //Set shadow color
                HOperatorSet.SetColor(hv_WindowHandle, hv_ShadowColor);
                if ((int)(hv_UseShadow) != 0)
                {
                    HOperatorSet.DispRectangle1(hv_WindowHandle, hv_R1 + 1, hv_C1 + 1, hv_R2 + 1, hv_C2 + 1);
                }
                //Set box color
                HOperatorSet.SetColor(hv_WindowHandle, hv_Box_COPY_INP_TMP.TupleSelect(0));
                HOperatorSet.DispRectangle1(hv_WindowHandle, hv_R1, hv_C1, hv_R2, hv_C2);
                HOperatorSet.SetDraw(hv_WindowHandle, hv_DrawMode);
            }
            //Write text.
            for (hv_Index = 0; (int)hv_Index <= (int)((new HTuple(hv_String_COPY_INP_TMP.TupleLength()
                )) - 1); hv_Index = (int)hv_Index + 1)
            {
                hv_CurrentColor = hv_Color_COPY_INP_TMP.TupleSelect(hv_Index % (new HTuple(hv_Color_COPY_INP_TMP.TupleLength()
                    )));
                if ((int)((new HTuple(hv_CurrentColor.TupleNotEqual(""))).TupleAnd(new HTuple(hv_CurrentColor.TupleNotEqual(
                    "auto")))) != 0)
                {
                    HOperatorSet.SetColor(hv_WindowHandle, hv_CurrentColor);
                }
                else
                {
                    HOperatorSet.SetRgb(hv_WindowHandle, hv_Red, hv_Green, hv_Blue);
                }
                hv_Row_COPY_INP_TMP = hv_R1 + (hv_MaxHeight * hv_Index);
                HOperatorSet.SetTposition(hv_WindowHandle, hv_Row_COPY_INP_TMP, hv_C1);
                HOperatorSet.WriteString(hv_WindowHandle, hv_String_COPY_INP_TMP.TupleSelect(
                    hv_Index));
            }
            //Reset changed window settings
            HOperatorSet.SetRgb(hv_WindowHandle, hv_Red, hv_Green, hv_Blue);
            HOperatorSet.SetPart(hv_WindowHandle, hv_Row1Part, hv_Column1Part, hv_Row2Part,
                hv_Column2Part);

            return;
        }
        #endregion

    }
}
