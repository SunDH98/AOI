using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using HalconDotNet;
using InspectionSystem;
using System.Text.RegularExpressions;
using System.IO;
using InspectionSystem.MatchMeths;

namespace InspectionSystem
{
    public partial class CreateModel : Form
    {
        public CreateModel(string matchItemPath, MatchParam matchParam, BindingList<PublicFuctionMeth.ImageInfo> imageCryReducedInfos)
        {
            InitializeComponent();
            mImageCryReducedInfos = imageCryReducedInfos;
            Init();
      
             globalMatchParam = matchParam;
            MatchItemPath = matchItemPath;
       
           
            lbx_CryImgInfo.DataSource = mImageCryReducedInfos;
            lbx_CryImgInfo.DisplayMember = "Name";
            lbx_CryImgInfo.SelectedIndex = -1;
            if (mImageCryReducedInfos.Count>0)
            {
                lbx_CryImgInfo.SelectedIndex = 0;
            }
            string[] names = Enum.GetNames(typeof(ImageType));
            cbx_imageType.DataSource = names;
            LoadParam();
        }

        MatchParam globalMatchParam;
        string MatchItemPath;
        BindingList<PublicFuctionMeth.ImageInfo> mImageCryReducedInfos = new BindingList<PublicFuctionMeth.ImageInfo>();

        HTuple NumLevels = 0;
        HTuple AngleStart = 0;
        HTuple AngleExtent = 0;
        HTuple Contrast;
        HTuple MinContrast;
        HTuple AngleSteps;
        HTuple Optimization;
        HTuple Metric;

        HTuple findNumLevels;
        HTuple findAngleStart;
        HTuple findAngleExtent;
        HTuple findMinScore;
        HTuple findNumCount;
        HTuple findOverLap;
        HTuple findGreediness;
        HTuple findSubPixel;

        HTuple ImageWidth = new HTuple();
        HTuple ImageHeight = new HTuple();



        private HTuple hv_AlignedRow = new HTuple(), hv_AlignedCol = new HTuple(), hv_AlignedAngle = new HTuple(), hv_AlignedScore = new HTuple();

        private HObject ho_Image = null;

        HObject reviewImage = new HObject();



        HObject modelContour = new HObject();

        private Point clickPos;
        private HTuple hv_ModelID = new HTuple();
        /// <summary>
        /// 选择的图像区域
        /// </summary>
        private HObject ho_ImageReduced = null;

        /// <summary>
        /// 模板区域
        /// </summary>
        HObject MatchRectangle;
        HObject maskRegion;
        HObject paintRegion;
        HObject AffineRegion;


        HObject ho_ImagePre, ho_GrayImage, ho_Region1;
        HObject ho_ConnectedRegions, ho_SelectedRegions, ho_RegionFillUp;
        HObject ho_RegionClosing, ho_ImageResult;
        HTuple hv_UsedThreshold1 = null;

        public void Init()
        {
            try
            {

                HOperatorSet.GenEmptyObj(out ho_Image);
                HOperatorSet.GenEmptyObj(out ho_ImageReduced);
                HOperatorSet.GenEmptyObj(out maskRegion);
                HOperatorSet.GenEmptyObj(out paintRegion);
                HOperatorSet.GenEmptyObj(out MatchRectangle);
                HOperatorSet.GenEmptyObj(out AffineRegion);
                HOperatorSet.GenEmptyObj(out modelContour);

                this.hWindow_main.SizeChanged += (s, e) =>
                {
                    hWindow_main.Refresh();
                };
                this.hWindow_main.MouseDown += (s, e) =>
                {
                    clickPos.X = e.X;
                    clickPos.Y = e.Y;
                };
                hWindow_main.hWindowControl.HMouseMove += HWindowControl_HMouseMove;

            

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

        private void RegionSelect_button_Click(object sender, EventArgs e)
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

            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void ViewhWind_DragDrop(object sender, DragEventArgs e)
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
                            if (checkBox1.Checked)//是否提前预处理sunDH
                            {
                                btn_deal.Enabled = false;
                                // HOperatorSet.GenEmptyObj(out ho_Image);
                                HOperatorSet.GenEmptyObj(out ho_GrayImage);
                                HOperatorSet.GenEmptyObj(out ho_Region1);
                                HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
                                HOperatorSet.GenEmptyObj(out ho_SelectedRegions);
                                HOperatorSet.GenEmptyObj(out ho_RegionFillUp);
                                HOperatorSet.GenEmptyObj(out ho_RegionClosing);
                                HOperatorSet.GenEmptyObj(out ho_ImageResult);
                                HOperatorSet.Rgb1ToGray(ho_Image, out ho_GrayImage);
                                ho_Region1.Dispose();
                                HOperatorSet.BinaryThreshold(ho_GrayImage, out ho_Region1, "max_separability",
                                    comboBox1.Text, out hv_UsedThreshold1);

                                ho_ConnectedRegions.Dispose();
                                HOperatorSet.Connection(ho_Region1, out ho_ConnectedRegions);
                                ho_SelectedRegions.Dispose();
                                HOperatorSet.SelectShape(ho_ConnectedRegions, out ho_SelectedRegions, "area",
                                    "and", Convert.ToDouble(nud_filterMin.Value ), 99999);

                                ho_RegionFillUp.Dispose();
                                HOperatorSet.FillUp(ho_SelectedRegions, out ho_RegionFillUp);

                                ho_RegionClosing.Dispose();
                                HOperatorSet.ClosingCircle(ho_RegionFillUp, out ho_RegionClosing, Convert.ToDouble(nud_closeSize.Value));

                                ho_ImageResult.Dispose();
                                HOperatorSet.PaintRegion(ho_RegionClosing, ho_GrayImage, out ho_ImageResult,
                                    255, "fill");
                                ho_Image = ho_ImageResult;

                                ho_GrayImage.Dispose();
                                ho_Region1.Dispose();
                                ho_ConnectedRegions.Dispose();
                                ho_SelectedRegions.Dispose();
                                ho_RegionFillUp.Dispose();
                                ho_RegionClosing.Dispose();
                            }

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
        private void ViewhWind_DragEnter(object sender, DragEventArgs e)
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
        private void NumLevelsTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(Char.IsNumber(e.KeyChar)) && e.KeyChar != (char)8)
            {
                e.Handled = true;
            }
        }
        private void MinContrast_TextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(Char.IsNumber(e.KeyChar)) && e.KeyChar != (char)8)
            {
                e.Handled = true;
            }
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

        private void Btn_ClearRegion_Click(object sender, EventArgs e)
        {
            MatchRectangle.Dispose();
            HOperatorSet.GenEmptyObj(out MatchRectangle);
        }

        private void CreateModel_FormClosing(object sender, FormClosingEventArgs e)
        {
            HOperatorSet.HIOCancelDraw();
            NumLevels.Dispose();
            AngleStart.Dispose();
            AngleExtent.Dispose();
            Contrast.Dispose();
            MinContrast.Dispose();
            AngleSteps.Dispose();
            Optimization.Dispose();
            Metric.Dispose();

            findNumLevels.Dispose();
            findAngleStart.Dispose();
            findAngleExtent.Dispose();
            findMinScore.Dispose();
            findNumCount.Dispose();
            findOverLap.Dispose();
            findGreediness.Dispose();
            findSubPixel.Dispose();

            hv_AlignedRow.Dispose();
            hv_AlignedCol.Dispose();
            hv_AlignedAngle.Dispose();
            hv_AlignedScore.Dispose();

            ho_Image.Dispose();
            hv_ModelID.Dispose();
            ho_ImageReduced.Dispose();
            reviewImage.Dispose();

            MatchRectangle.Dispose();
            maskRegion.Dispose();
            paintRegion.Dispose();

            foreach (var item in mImageCryReducedInfos)
            {
                item.Image.Dispose();
            }
        }

        private void Btn_showRegion_Click(object sender, EventArgs e)
        {
            hWindow_main.DispObj(MatchRectangle, Color.Green);
        }

        #region 绘制XLD轮廓

        private void btn_clearXLD_Click_1(object sender, EventArgs e)
        {
            modelContour.Dispose();
            HOperatorSet.GenEmptyObj(out modelContour);
        }

        public bool IsContourInArea(HObject xld)
        {
            HTuple row = new HTuple();
            HTuple col = new HTuple();
            HTuple inside = new HTuple();

            try
            {
                row.Dispose();col.Dispose();
                HOperatorSet.GetContourXld(xld, out row, out col);
                for (int i = 0; i < row.Length; i++)
                {
                    inside.Dispose();
                    HOperatorSet.TestRegionPoint(MatchRectangle, row[i], col[i], out inside);

                    if (inside != 1)
                    {
                        return false;
                    }
                }
                return true;
            }
            catch (Exception)
            {
                return false;

            }
            finally
            {
                row.Dispose();
                col.Dispose();
                inside.Dispose();
            }
        }
     
        

        private void btn_drawLineXLD_Click(object sender, EventArgs e)
        {
            try
            {
                if (!Test_HObject_Empty(ref ho_Image))
                {
                    HTuple hwindow = hWindow_main.HalconWindow;
                    //使显示窗体获取焦点
                    this.hWindow_main.Focus();



                    HOperatorSet.SetColor(hwindow, "red");
                    HOperatorSet.SetDraw(hwindow, "fill");


                    HTuple row1, col1, row2, col2;
                    //图像移动和缩放功能失效

                    hWindow_main.DrawModel = true;
                    HOperatorSet.DrawLine(hwindow, out row1, out col1, out row2, out col2);

                    hWindow_main.DrawModel = false;
                    HObject tran;
                    HOperatorSet.GenRegionLine(out tran, row1, col1, row2, col2);

                    HOperatorSet.Skeleton(tran, out tran);

                    HOperatorSet.GenContoursSkeletonXld(tran, out tran, 1, "filter");

                    if (IsContourInArea(tran))
                    {
                        HOperatorSet.ConcatObj(modelContour, tran, out modelContour);


                        hWindow_main.DispObj(modelContour, Color.Red);
                    }
                    else
                    {
                        MessageBox.Show("绘制轮廓不在模板区域内！");
                    }

                    row1.Dispose();
                    col1.Dispose();
                    row2.Dispose();
                    col2.Dispose();
                    tran.Dispose();
                }

            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btn_drawCircleXLD_Click(object sender, EventArgs e)
        {
            try
            {
                if (!Test_HObject_Empty(ref ho_Image))
                {
                    HTuple hwindow = hWindow_main.HalconWindow;
                    //使显示窗体获取焦点
                    this.hWindow_main.Focus();


                    HOperatorSet.SetColor(hwindow, "red");
                    HOperatorSet.SetDraw(hwindow, "fill");


                    HTuple row1, col1, row2, col2;
                    //图像移动和缩放功能失效

                    hWindow_main.DrawModel = true;
                    HOperatorSet.DrawCircle(hwindow, out row1, out col1, out col2);

                    hWindow_main.DrawModel = false;
                    HObject tran;

                    HOperatorSet.GenCircleContourXld(out tran, row1, col1, col2, 0, 6.28318, "positive", 1);

                    if (IsContourInArea(tran))
                    {
                        HOperatorSet.ConcatObj(modelContour, tran, out modelContour);


                        hWindow_main.DispObj(modelContour, Color.Red);
                    }
                    else
                    {
                        MessageBox.Show("绘制轮廓不在模板区域内！");
                    }

                    row1.Dispose();
                    col1.Dispose();

                    col2.Dispose();
                    tran.Dispose();

                }

            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        #endregion


       
        private void btn_startCreate_Click(object sender, EventArgs e)
        {
            GenericMatchCreate();
        }


        void GenericMatchCreate()
        {
            try
            {
                if (!Test_HObject_Empty(ref reviewImage))
                {
                    HObject constImage=new HObject();
                    HObject tran = new HObject();
                    HObject contour = new HObject();

                    HTuple matchID = new HTuple();
                    HTuple matchResult = new HTuple();
                    HTuple hv_HomMat2D = new HTuple();

                  
                    HOperatorSet.ClearShapeModel(hv_ModelID);
                    hv_ModelID.Dispose();
                    HOperatorSet.CreateGenericShapeModel(out hv_ModelID);


                    
                    HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "iso_scale_min", new HTuple((double)nud_scaleMin.Value));
                    HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "iso_scale_max", new HTuple((double)nud_scaleMax.Value));

                    if (!cbx_createNumLevelAuto.Checked)
                    {
                        HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "num_levels", new HTuple(Convert.ToInt32(txt_numLevels.Text)));
                    }
               
                    
                    HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "angle_start", new HTuple(Convert.ToInt32( txt_testAngleStart.Text)).TupleRad());
                    HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "angle_end", new HTuple(Convert.ToInt32( txt_testAngleExtent.Text)).TupleRad());
                    HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "min_score", Convert.ToDouble(txt_testScore.Text));
                    HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "max_overlap", Convert.ToDouble(txt_testMaxOverLap.Text));
                    HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "greediness", Convert.ToDouble(txt_testGreediness.Text));
                   
                    HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "timeout", 20000);

                    if (!ckb_autoAngleSteps.Checked)
                    {
                        if (cbx_angleSteps.Text != string.Empty)
                        {
                            HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "angle_step", Convert.ToDouble(cbx_angleSteps.Text.ToString()));
                        }
                        else
                        {
                            HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "angle_step", Convert.ToDouble(cbx_angleSteps.SelectedItem.ToString()));
                        }
                    }

                    if (!ckb_AutoContrast.Checked)
                    {
                        HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "contrast_low", Convert.ToInt32(nud_contrastMin.Value));
                        HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "contrast_high", Convert.ToInt32(nud_contrastMax.Value));
                    }
                    if (!ckb_autoMinContrast.Checked)
                    {
                        HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "min_contrast", Convert.ToDouble(nud_contrastMin.Value));
                    }


                    if (!cbx_useContour.Checked)
                    {
                        HObject regionArea;
                        HOperatorSet.GenEmptyObj(out regionArea);

                        HOperatorSet.Difference(MatchRectangle, maskRegion, out regionArea);
                        ho_ImageReduced.Dispose();
                        HOperatorSet.ReduceDomain(reviewImage, regionArea, out ho_ImageReduced);
                        //set_generic_shape_model_param(ModelID, 'metric', 'ignore_global_polarity')
                        HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "metric", cbx_polarity.SelectedItem.ToString());
                        HOperatorSet.TrainGenericShapeModel(ho_ImageReduced, hv_ModelID);
                    }
                    else 
                    {
                        HObject regionArea;
                        HOperatorSet.GenEmptyObj(out regionArea);

                        HOperatorSet.Difference(MatchRectangle, maskRegion, out regionArea);
                        ho_ImageReduced.Dispose();
                        HOperatorSet.ReduceDomain(reviewImage, regionArea, out ho_ImageReduced);

                        if (cbx_polarity.SelectedItem.ToString() != "use_polarity")
                        {
                            HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "metric", cbx_polarity.SelectedItem.ToString());
                        }


                        HOperatorSet.TrainGenericShapeModel(modelContour, hv_ModelID);
                        constImage.Dispose();
                        HOperatorSet.ScaleImageMax(ho_ImageReduced, out constImage);

                        matchResult.Dispose(); matchID = new HTuple();
                        HOperatorSet.FindGenericShapeModel(reviewImage, hv_ModelID, out matchID, out matchResult);

                        if (matchResult > 0)
                        {
                            hv_HomMat2D.Dispose();
                            HOperatorSet.GetGenericShapeModelResult(matchID, 0, "hom_mat_2d", out hv_HomMat2D);
                            if (cbx_polarity.SelectedItem.ToString()== "use_polarity")
                            {
                                HOperatorSet.SetShapeModelMetric(constImage, hv_ModelID, hv_HomMat2D, "use_polarity");
                            }
                            else
                            {
                               
                            }

                        
                            //HOperatorSet.SetGenericShapeModelObject(reviewImage, hv_ModelID, "high_noise_sample");
                        }
                        else
                        {
                            MessageBox.Show("未找到晶粒，请调整参数!!");
                            return;
                        }
                    }

                    if (!cbx_findNumlevelsAuto.Checked)
                    {
                        HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "pyramid_level_lowest", Convert.ToInt32(nud_findNumLevelMax.Value));
                        HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "pyramid_level_highest", Convert.ToInt32(nud_findNumlevelMin.Value));
                        
                        
                    }
                    HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "pyramid_level_robust_tracking", "true");
                    HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "num_matches", 1);
                    matchID.Dispose(); matchResult.Dispose();
                    HOperatorSet.FindGenericShapeModel(reviewImage, hv_ModelID, out matchID, out matchResult);
                    hWindow_main.DispImage(reviewImage);
                    if (matchResult>0)
                    {
                        HTuple row, col, score;
                        HOperatorSet.GetGenericShapeModelResult(matchID, "all", "row", out row);
                        HOperatorSet.GetGenericShapeModelResult(matchID, "all", "column", out col);
                        HOperatorSet.GetGenericShapeModelResult(matchID, "all", "score", out score);

                        HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "origin_row", ImageHeight / 2 - row);
                        HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "origin_column", ImageWidth / 2 - col);

                    }
                    else
                    {
                        MessageBox.Show("未找到晶粒，请调整参数!!");
                        return;
                    }
                    HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "num_matches", Convert.ToInt16(txt_testNumCount.Text));
                    contour.Dispose();
                    HOperatorSet.GetGenericShapeModelResultObject(out contour, matchID, "all", "contours");
                    matchID.Dispose(); matchResult.Dispose();
                    HOperatorSet.FindGenericShapeModel(reviewImage, hv_ModelID, out matchID, out matchResult);
                    if (matchResult > 0)
                    {
                        HTuple row, col,angle, score;
                        HOperatorSet.GetGenericShapeModelResult(matchID, "all", "row", out row);
                        HOperatorSet.GetGenericShapeModelResult(matchID, "all", "column", out col);
                        HOperatorSet.GetGenericShapeModelResult(matchID, "all", "angle", out angle);
                        HOperatorSet.GetGenericShapeModelResult(matchID, "all", "score", out score);
                        hv_AlignedRow = row;
                        hv_AlignedCol = col;
                        hv_AlignedAngle = angle;


                        dev_display_shape_matching_results(hv_ModelID, "red", row, col, angle, score, 1, 1, 0, hWindow_main.HalconWindow);
                    }
                    else
                    {
                        MessageBox.Show("未找到晶粒");
                    }
                    hWindow_main.DispObj(contour);

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("创建模板有异常:" + ex.Message);
            }
        }

  

        private void btn_drawRectangleXLD_Click(object sender, EventArgs e)
        {
            try
            {
                if (!Test_HObject_Empty(ref ho_Image))
                {
                    HTuple hwindow = hWindow_main.HalconWindow;
                    //使显示窗体获取焦点
                    this.hWindow_main.Focus();


                    HOperatorSet.SetColor(hwindow, "red");
                    HOperatorSet.SetDraw(hwindow, "fill");


                    HTuple row1, col1,phi,leng1,leng2;
                    //图像移动和缩放功能失效

                    hWindow_main.DrawModel = true;
                    HOperatorSet.DrawRectangle2(hwindow, out row1, out col1, out phi,out leng1,out leng2);

                    hWindow_main.DrawModel = false;
                    HObject tran;

                    HOperatorSet.GenRectangle2ContourXld(out tran, row1, col1, phi, leng1, leng2);
                    if (IsContourInArea(tran))
                    {
                        HOperatorSet.ConcatObj(modelContour, tran, out modelContour);


                        hWindow_main.DispObj(modelContour, Color.Red);
                    }
                    else
                    {
                        MessageBox.Show("绘制轮廓不在模板区域内！");
                    }

                    row1.Dispose();
                    col1.Dispose();
                    phi.Dispose();
                    leng1.Dispose();
                    leng2.Dispose();

                    tran.Dispose();

                }

            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btn_drawContours_Click(object sender, EventArgs e)
        {
            try
            {
                if (!Test_HObject_Empty(ref ho_Image))
                {
                    HTuple hwindow = hWindow_main.HalconWindow;
                    //使显示窗体获取焦点
                    this.hWindow_main.Focus();



                    HOperatorSet.SetColor(hwindow, "red");
                    HOperatorSet.SetDraw(hwindow, "fill");
                    HOperatorSet.WriteString(hWindow_main.HalconWindow, "开始绘制任意轮廓:鼠标左键添加新点位,Ctrl键删除上一个点位,Shift键切换绘制模式！！");
                    //图像移动和缩放功能失效
                    hWindow_main.DrawModel = true;
                    HTuple rows, cols, weights;
                    HObject tran;
                    HOperatorSet.DrawNurbs(out tran, hWindow_main.HalconWindow, "true", "true", "true", "true", 3, out rows, out cols, out weights);
                    hWindow_main.DrawModel = false;
                    if (IsContourInArea(tran))
                    {
                        HOperatorSet.ConcatObj(modelContour, tran, out modelContour);


                        hWindow_main.DispObj(modelContour, Color.Red);
                    }
                    else
                    {
                        MessageBox.Show("绘制轮廓不在模板区域内！");
                    }

                    rows.Dispose();
                    cols.Dispose();
                    weights.Dispose();
                    tran.Dispose();
                }

            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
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
                MessageBox.Show("为启用搜索区域");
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
                MessageBox.Show("为启用映射区域");
            }
        }

        private void cbx_imageType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

     

        private void btn_clearAffineRegion_Click(object sender, EventArgs e)
        {
            AffineRegion.Dispose();
            HOperatorSet.GenEmptyRegion(out AffineRegion);
        }

        private void btn_getContour_Click(object sender, EventArgs e)
        {
            HObject regionArea;
            HOperatorSet.GenEmptyObj(out regionArea);

            HOperatorSet.Difference(MatchRectangle, maskRegion, out regionArea);
            ho_ImageReduced.Dispose();
            HOperatorSet.ReduceDomain(reviewImage, regionArea, out ho_ImageReduced);


            HObject tran;
            HOperatorSet.EdgesSubPix(ho_ImageReduced, out tran, "canny", 2, Convert.ToInt32(nud_contrastMin.Value), Convert.ToInt32(nud_contrastMax.Value));

            HObject tran2;
            HOperatorSet.ConcatObj(modelContour, tran, out tran2);
            modelContour.Dispose();
            modelContour = tran2;

            hWindow_main.DispImage(reviewImage);
            hWindow_main.DispObj(modelContour, Color.Red);
        }

        private void groupBox8_Enter(object sender, EventArgs e)
        {

        }

        private void lbx_CryImgInfo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbx_CryImgInfo.SelectedIndex != -1)
            {
                ho_Image = mImageCryReducedInfos[lbx_CryImgInfo.SelectedIndex].Image.Clone();

                ImageWidth.Dispose();ImageHeight.Dispose();
                HOperatorSet.GetImageSize(ho_Image, out ImageWidth, out ImageHeight);

                reviewImage.Dispose();
                reviewImage = ho_Image.Clone();
                hWindow_main.DispImage(ho_Image);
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
        }
        private void btn_initImage_Click(object sender, EventArgs e)
        {
            btn_deal.Enabled = true;

            reviewImage.Dispose();
            reviewImage = ho_Image.Clone();

            hWindow_main.DispImage(reviewImage);
        }
        public void SaveParam()
        {
            if (globalMatchParam != null)
            {
                if (!reviewImage.IsInitialized())
                {
                    MessageBox.Show("定位相关图像不存在，无法保存参数!");
                    return;
                }
                HTuple height, width;
                HOperatorSet.GetImageSize(reviewImage, out width, out height);
                globalMatchParam.CryWidth = width.I;
                globalMatchParam.CryHeight = height.I;
                globalMatchParam.ModelID = hv_ModelID.Clone();

                globalMatchParam.IsUse = cbx_enable.Checked;
                globalMatchParam.ImageIndex = Convert.ToInt32(nud_imageIndex.Value);
                globalMatchParam.ImageType = (int)((ImageType)(Enum.Parse(typeof(ImageType), cbx_imageType.SelectedItem.ToString())));



                if (hv_AlignedRow.Length == 0)
                {
                    return;
                }
                if (!Directory.Exists(MatchItemPath))
                {
                    Directory.CreateDirectory(MatchItemPath);
                }
            
                

                globalMatchParam.EnableSearchRegion = cbx_enableSearch.Checked;
                if (globalMatchParam.EnableSearchRegion)
                {
                    HObject emptyRegion;
                    HTuple isEqual;
                    HOperatorSet.GenEmptyRegion(out emptyRegion);
                    HOperatorSet.TestEqualRegion(globalMatchParam.SearchRegion,  emptyRegion, out isEqual);
                    if (isEqual.Length > 0 && isEqual == 1)
                    {
                        MessageBox.Show("已启用搜索区域定位,但未设置搜索区!");
                        return;
                    }
                    HOperatorSet.WriteRegion(globalMatchParam.SearchRegion, MatchItemPath + "\\"  + "SearchRegion.hobj");
                }
                globalMatchParam.MatchBaseLocaRow = (float)hv_AlignedRow[0].D;
                globalMatchParam.MatchBaseLocaCol = (float)hv_AlignedCol[0].D;
                globalMatchParam.MatchBaseLocaPhi = (float)hv_AlignedAngle[0].D;
                globalMatchParam.NumLevels = Convert.ToInt16(nud_findNumlevelMin.Value);
                globalMatchParam.NumLevelMax = Convert.ToInt16(nud_findNumLevelMax.Value);
                globalMatchParam.NumMatches = Convert.ToInt32(txt_testNumCount.Text);
                globalMatchParam.ScoreThd = Convert.ToDouble(txt_testScore.Text);
                globalMatchParam.AngleStartRad = Convert.ToDouble(txt_testAngleStart.Text);
                globalMatchParam.AngleExtentRad = Convert.ToDouble(txt_testAngleExtent.Text);
                globalMatchParam.Subpixel = cbx_subpixel.SelectedItem.ToString();
                globalMatchParam.MaxOverlap = Convert.ToDouble(txt_testMaxOverLap.Text);
                globalMatchParam.Greedneiss = Convert.ToDouble(txt_testGreediness.Text);


                if (cbx_useContour.Checked)
                {
                    globalMatchParam.mMatchModelCreateType = MatchItemParam.MatchModelCreateType.轮廓;
                }
                else
                {
                    globalMatchParam.mMatchModelCreateType = MatchItemParam.MatchModelCreateType.图像;
                }

                globalMatchParam.CreateNumLevel = Convert.ToInt16(txt_numLevels.Text);
                globalMatchParam.CreateAngleStart = Convert.ToDouble(txt_angleStart.Text);
                globalMatchParam.CreateAngleExtent = Convert.ToDouble(txt_angleExtents.Text);
                globalMatchParam.CreateAngleSteps = Convert.ToDouble(cbx_angleSteps.Text);
                globalMatchParam.CreateContrastMax = Convert.ToInt16(nud_contrastMax.Value);
                globalMatchParam.CreateContrastMin = Convert.ToInt16(nud_contrastMin.Value);
                globalMatchParam.CreateMinSize = Convert.ToInt16(nud_MinSize.Value);
                globalMatchParam.CreateMinContrast = Convert.ToInt16(txt_minContrast.Text);
                globalMatchParam.CreatePolarity = cbx_polarity.Text;
                globalMatchParam.Create0ptimization = cbx_optimization.Text;
                globalMatchParam.CreateScaleMin = (double)nud_scaleMin.Value;
                globalMatchParam.CreateScaleMax = (double)nud_scaleMax.Value;


                globalMatchParam.useAutoAngleSteps = ckb_autoAngleSteps.Checked;
                globalMatchParam.useAutoMinContrast = ckb_autoMinContrast.Checked;
                globalMatchParam.useAutoContrast = ckb_AutoContrast.Checked;
                globalMatchParam.useAutoMinSize = cbx_autoMinSize.Checked;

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

                globalMatchParam.useAutoNumlevels = cbx_createNumLevelAuto.Checked;
                globalMatchParam.UseAutoFindNumlevels = cbx_findNumlevelsAuto.Checked;

                if (globalMatchParam.UseMedian || globalMatchParam.UseScaleImage || globalMatchParam.UseGauss || globalMatchParam.UseEmphasize)
                {
                    globalMatchParam.StartDealFuction = true;
                }
                else
                {
                    globalMatchParam.StartDealFuction = false;
                }

                if (File.Exists(MatchItemPath + "\\"   + "Model.shm"))
                {
                    File.Delete(MatchItemPath + "\\"  + "Model.shm");
                }
                HOperatorSet.WriteShapeModel(hv_ModelID, MatchItemPath + "\\"  + "Model.shm");

                HOperatorSet.WriteImage(ho_Image, "bmp", 0, MatchItemPath + "\\"  + "OriMatchImage.bmp");
                HOperatorSet.WriteImage(ho_Image, "bmp", 0, MatchItemPath + "\\"  + "MatchImage.bmp");

                HOperatorSet.WriteRegion(maskRegion, MatchItemPath + "\\"  + "MaskRegion.hobj");

                HOperatorSet.WriteRegion(MatchRectangle, MatchItemPath + "\\"  + "MatchRegion.hobj");

                HOperatorSet.WriteContourXldDxf(modelContour, MatchItemPath + "\\"  + "MatchXLD.dxf");

           
                globalMatchParam.EnalbeAffineRegion = cbx_enableAffineRegion.Checked;
                if (globalMatchParam.EnalbeAffineRegion)
                {
                    globalMatchParam.AffineRegion.Dispose();
                    globalMatchParam.AffineRegion = AffineRegion.Clone();
                    HOperatorSet.WriteRegion(AffineRegion, MatchItemPath + "\\"  + "AffineRegion.hobj");
                }
           
            }
        }
        void LoadParam()
        {
            if (globalMatchParam != null)
            {
                cbx_enable.Checked = globalMatchParam.IsUse;
                cbx_optimization.SelectedItem = globalMatchParam.Create0ptimization;
                txt_numLevels.Text = globalMatchParam.CreateNumLevel.ToString();
                txt_angleStart.Text = globalMatchParam.CreateAngleStart.ToString();
                txt_angleExtents.Text = globalMatchParam.CreateAngleExtent.ToString();
                cbx_angleSteps.Text = globalMatchParam.CreateAngleSteps.ToString();
                nud_contrastMax.Value = Convert.ToDecimal(globalMatchParam.CreateContrastMax.ToString());
                nud_contrastMin.Value = Convert.ToDecimal(globalMatchParam.CreateContrastMin.ToString());
                nud_MinSize.Value = Convert.ToDecimal(globalMatchParam.CreateMinSize.ToString());
                txt_minContrast.Text = globalMatchParam.CreateMinContrast.ToString();
                cbx_polarity.Text = globalMatchParam.CreatePolarity.ToString();
                cbx_optimization.Text = globalMatchParam.Create0ptimization.ToString();




                cbx_createNumLevelAuto.Checked = globalMatchParam.useAutoNumlevels;
                cbx_findNumlevelsAuto.Checked = globalMatchParam.UseAutoFindNumlevels;

                nud_scaleMin.Value = (decimal)globalMatchParam.CreateScaleMin;
                nud_scaleMax.Value = (decimal)globalMatchParam.CreateScaleMax;
                
                nud_findNumlevelMin.Value = globalMatchParam.NumLevels;
                nud_findNumLevelMax.Value = globalMatchParam.NumLevelMax;
                txt_testNumCount.Text = globalMatchParam.NumMatches.ToString();
                txt_testScore.Text = globalMatchParam.ScoreThd.ToString();
                txt_testAngleStart.Text = globalMatchParam.AngleStartRad.ToString();
                txt_testAngleExtent.Text = globalMatchParam.AngleExtentRad.ToString();
                cbx_subpixel.Text = globalMatchParam.Subpixel.ToString();
                txt_testMaxOverLap.Text = globalMatchParam.MaxOverlap.ToString();
                txt_testGreediness.Text = globalMatchParam.Greedneiss.ToString();

                ckb_autoAngleSteps.Checked = globalMatchParam.useAutoAngleSteps;
                ckb_autoMinContrast.Checked = globalMatchParam.useAutoMinContrast;
                ckb_AutoContrast.Checked = globalMatchParam.useAutoContrast;
                cbx_autoMinSize.Checked = globalMatchParam.useAutoMinSize;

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

                cbx_enableAffineRegion.Checked = globalMatchParam.EnalbeAffineRegion;
                if (globalMatchParam.EnalbeAffineRegion)
                {
                    AffineRegion = globalMatchParam.AffineRegion.Clone();
                }

                cbx_enableSearch.Checked = globalMatchParam.EnableSearchRegion;

                switch (globalMatchParam.mMatchModelCreateType)
                {
                    case MatchItemParam.MatchModelCreateType.图像:
                        cbx_useContour.Checked = false;
                        break;
                    case MatchItemParam.MatchModelCreateType.轮廓:
                        cbx_useContour.Checked = true;
                        break;
                    default:
                        break;
                }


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

                if (File.Exists(MatchItemPath + "\\MatchXLD.dxf"))
                {
                    HTuple dxfStatus = new HTuple();

                    modelContour.Dispose();
                    dxfStatus.Dispose();
                    HOperatorSet.ReadContourXldDxf(out modelContour, MatchItemPath + "\\MatchXLD.dxf", new HTuple(), new HTuple(), out dxfStatus);
                }


                switch (globalMatchParam.mMatchModelCreateType)
                {
                    case MatchItemParam.MatchModelCreateType.图像:
                        cbx_useContour.Checked = false;
                        break;
                    case MatchItemParam.MatchModelCreateType.轮廓:
                        cbx_useContour.Checked = true ;
                        break;
                    default:
                        break;
                }
            
                cbx_imageType.SelectedItem = ((ImageType)globalMatchParam.ImageType).ToString();
                nud_imageIndex.Value = globalMatchParam.ImageIndex;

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
        public void dev_display_shape_matching_results(HTuple hv_ModelID, HTuple hv_Color,
                            HTuple hv_Row, HTuple hv_Column, HTuple hv_Angle, HTuple hv_Score, HTuple hv_ScaleR, HTuple hv_ScaleC,
                            HTuple hv_Model, HTuple windHandle)
        {

            // Local iconic variables 

            HObject ho_ModelContours = null, ho_ContoursAffinTrans = null;

            // Local control variables 

            HTuple hv_NumMatches = null, hv_Index = new HTuple();
            HTuple hv_Match = new HTuple(), hv_HomMat2DIdentity = new HTuple();
            HTuple hv_HomMat2DScale = new HTuple(), hv_HomMat2DRotate = new HTuple();
            HTuple hv_HomMat2DTranslate = new HTuple();
            HTuple hv_Model_COPY_INP_TMP = hv_Model.Clone();
            HTuple hv_ScaleC_COPY_INP_TMP = hv_ScaleC.Clone();
            HTuple hv_ScaleR_COPY_INP_TMP = hv_ScaleR.Clone();

            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_ModelContours);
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
                        ho_ModelContours.Dispose();
                        HOperatorSet.GetShapeModelContours(out ho_ModelContours, hv_ModelID.TupleSelect(hv_Index), 1);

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
                                HOperatorSet.AffineTransContourXld(ho_ModelContours, out ho_ContoursAffinTrans,
                                    hv_HomMat2DTranslate);

                                HOperatorSet.DispObj(ho_ContoursAffinTrans, windHandle);

                                disp_message(windHandle, "Score = " + hv_Score.TupleSelect(hv_Match), "image", hv_Row.TupleSelect(hv_Match), hv_Column.TupleSelect(hv_Match), "red", "true");
                            }
                        }
                    }
                }
                ho_ModelContours.Dispose();
                ho_ContoursAffinTrans.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_ModelContours.Dispose();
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
