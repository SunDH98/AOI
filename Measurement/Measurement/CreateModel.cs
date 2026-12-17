using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using HalconDotNet;
using System.Text.RegularExpressions;
using System.IO;



namespace Measurement
{
    public partial class CreateModel : Form
    {

        public CreateModel(VisionInspectPlat inspectPlat)
        {
            InitializeComponent();
            this.globalInspectPlat = inspectPlat;
            Init();


            foreach (var item in globalInspectPlat.InspectItems)
            {
                cbx_inspectItem.Items.Add(item.InspectItemName);
            }
            if (cbx_inspectItem.Items.Count > 0)
                cbx_inspectItem.SelectedIndex = 0;
        }

        VisionInspectPlat globalInspectPlat;
        CowInspectItem globalInspectItem;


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

        private HTuple hv_AlignedRow = null, hv_AlignedCol = null, hv_AlignedAngle = null, hv_AlignedScore = null;

        private HObject ho_Image = null;
        private HObject ho_ModelContours = null;

        //private HWndCtrl viewController;
        //private ROIController roiController;

        private Point clickPos;
        private HTuple hv_ModelID = null;
        /// <summary>
        /// 选择的图像区域
        /// </summary>
        private HObject ho_ImageReduced = null;
        private bool MoveFlag = true;//是否可以移动图片标志
        private int state = -1;//设置控件放大，移动等状态信息


        /// <summary>
        /// 模板区域
        /// </summary>
        HObject MatchRectangle;


        HObject SearchReagion;

        //掩膜区域
        HObject maskRegion;

        HObject paintRegion;
        public void Init()
        {
            try
            {

                HOperatorSet.GenEmptyObj(out ho_Image);
                HOperatorSet.GenEmptyObj(out ho_ModelContours);
                HOperatorSet.GenEmptyObj(out ho_ImageReduced);
                HOperatorSet.GenEmptyObj(out maskRegion);
                HOperatorSet.GenEmptyObj(out paintRegion);
                HOperatorSet.GenEmptyObj(out MatchRectangle);
                HOperatorSet.GenEmptyObj(out SearchReagion);
                //添加的按键的提示信息
                this.toolTip1.IsBalloon = true;
                //this.toolTip1.SetToolTip(this.button1, "保存模板和参数");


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

                for (int i = 0; i < globalInspectPlat.InspectItems.Count; i++)
                {
                    globalInspectItem = globalInspectPlat.InspectItems[i];
                    //获取模板信息
                    if (globalInspectItem.matchMeth != null)
                    {

                        if (File.Exists(globalInspectItem.matchMeth.matchParamDir + "\\" + "MatchImage.bmp"))
                        {
                            HOperatorSet.ReadImage(out ho_Image, globalInspectItem.matchMeth.matchParamDir + "\\" + "MatchImage.bmp");
                            globalInspectItem.matchMeth.matchParam.ModelImage = ho_Image;

                            hWindow_main.DispImage(ho_Image);
                        }
                        hv_ModelID = globalInspectItem.matchMeth.matchParam.ModelID;
                        //if(File.Exists())
                    }

                }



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
                        HOperatorSet.SetDraw(hWindow_main.HalconWindow, "margin");
                        hWindow_main.DispObj(MatchRectangle, Color.Red);
                        HOperatorSet.SetDraw(hWindow_main.HalconWindow, "fill");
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
                        HOperatorSet.SetDraw(hWindow_main.HalconWindow, "margin");
                        hWindow_main.DispObj(MatchRectangle, Color.Red);
                        HOperatorSet.SetDraw(hWindow_main.HalconWindow, "fill");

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


                    Reversal_ButtonControl_Status(this);

                    HTuple row1, col1, row2, col2;
                    //图像移动和缩放功能失效

                    hWindow_main.DrawModel = true;
                    //MessageBox.Show("请绘制大概矩形区域便于二值化处理,右键结束绘制");
                    HOperatorSet.DrawRectangle1(hwindow, out row1, out col1, out row2, out col2);

                    hWindow_main.DrawModel = false;
                    HObject itemArea;
                    HOperatorSet.GenRectangle1(out itemArea, row1, col1, row2, col2);

                    HObject tran;
                    HOperatorSet.Union2(MatchRectangle, itemArea, out tran);
                    MatchRectangle.Dispose();
                    MatchRectangle = tran;

                    hWindow_main.DispObj(MatchRectangle, Color.Red);

                    Reversal_ButtonControl_Status(this);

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
                Reversal_ButtonControl_Status(this);
            }
        }

        private void InspectMode_Button_Click(object sender, EventArgs e)
        {
            try
            {
                HObject ho_ModelRegion = null;
                HOperatorSet.GenEmptyObj(out ho_ModelRegion);

                HObject regionArea;
                HOperatorSet.GenEmptyObj(out regionArea);
                HOperatorSet.Difference(MatchRectangle, maskRegion, out regionArea);
                HOperatorSet.ReduceDomain(ho_Image, regionArea, out ho_ImageReduced);

                PreviewModel(ho_ImageReduced, out ho_ModelRegion);

                if (!Test_HObject_Empty(ref ho_ModelRegion))
                {
                    hWindow_main.DispImage(ho_Image);

                    HOperatorSet.SetDraw(hWindow_main.HalconWindow, "margin");
                    hWindow_main.DispObj(ho_ModelRegion, ViewWindow.iColor.red);
                }
            }
            catch (SystemException ex)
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
                        if (ho_Image != null) ho_Image.Dispose();
                        HOperatorSet.ReadImage(out ho_Image, strs[0]);

                        hWindow_main.DispImage(ho_Image);

                        hv_AlignedRow = null;
                        hv_AlignedCol = null;
                        hv_AlignedAngle = null;
                        hv_AlignedScore = null;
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

        //将窗体中的Button控件状态反转
        private void Reversal_ButtonControl_Status(Control CrlContainer)
        {
            //foreach (Control kCrl in CrlContainer.Controls)
            //{
            //    if (kCrl.Controls.Count > 0)
            //    {
            //        Reversal_ButtonControl_Status(kCrl);
            //    }
            //    if (kCrl.GetType().ToString() == "System.Windows.Forms.Button")
            //    {
            //        //MessageBox.Show("button" + kCrl.Text);
            //        if (true == kCrl.Enabled)
            //        {
            //            kCrl.Enabled = false;
            //        }
            //        else
            //        {
            //            kCrl.Enabled = true;
            //        }
            //    }
            //}
        }

        /// <summary>
        /// 预览结果函数
        /// </summary>
        /// <param name="ho_Image"></param>
        /// <param name="ModelRegion"></param>
        /// <returns></returns>
        public bool PreviewModel(HObject ho_Image, out HObject ModelRegion)
        {
            HObject modelImage;
            modelImage = null;
            HOperatorSet.GenEmptyObj(out ModelRegion);
            try
            {
                if (!Test_HObject_Empty(ref ho_ImageReduced))
                {
                    HOperatorSet.InspectShapeModel(ho_ImageReduced, out modelImage, out ModelRegion, 1, "auto");
                }
            }
            catch (System.Exception ex)
            {
                if (modelImage != null) modelImage.Dispose();
                if (ModelRegion != null) ModelRegion.Dispose();
                //LogRegister.RegisterLogMessage("CreateModel " + ex.Message, RegisterMessageType.Error, "");
                return false;
            }
            if (modelImage != null) modelImage.Dispose();
            return true;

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

        private void CreateModel_Button_Click(object sender, EventArgs e)
        {
            try
            {

                if (!Test_HObject_Empty(ref ho_Image))
                {
                    Reversal_ButtonControl_Status(this);

                    NumLevels = Convert.ToInt16(this.txt_numLevels.Text);
                    AngleStart = Convert.ToInt16(this.txt_angleStart.Text);
                    AngleExtent = Convert.ToInt16(this.txt_angleExtents.Text);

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
                    if (ckb_AutoContrast.Checked && cbx_autoMinSize.Checked)
                    {
                        Contrast = new HTuple("auto");
                    }
                    else if (ckb_AutoContrast.Checked && !cbx_autoMinSize.Checked)
                    {
                        Contrast = new HTuple("auto_contrast").TupleConcat(new HTuple(Convert.ToDouble(nud_MinSize.Value)));
                    }
                    else if (!ckb_AutoContrast.Checked && cbx_autoMinSize.Checked)
                    {
                        Contrast = new HTuple(Convert.ToDouble(nud_contrastMin.Value)).TupleConcat(new HTuple(Convert.ToDouble(nud_contrastMax.Value)).TupleConcat(new HTuple("auto_min_size")));
                    }
                    else
                    {
                        Contrast = new HTuple(Convert.ToDouble(nud_contrastMin.Value)).TupleConcat(new HTuple(Convert.ToDouble(nud_contrastMax.Value)).TupleConcat(new HTuple(Convert.ToDouble(nud_MinSize.Value))));
                    }


                    if (ckb_autoMinContrast.Checked)
                    {
                        MinContrast = new HTuple("auto");
                    }
                    else
                    {
                        MinContrast = new HTuple(Convert.ToDouble(txt_minContrast.Text));
                    }

                    Optimization = new HTuple(cbx_optimization.SelectedItem.ToString());
                    Metric = new HTuple(cbx_polarity.SelectedItem.ToString());

                    HObject regionArea;
                    HOperatorSet.GenEmptyObj(out regionArea);

                    HOperatorSet.Difference(MatchRectangle, maskRegion, out regionArea);
                    HOperatorSet.ReduceDomain(ho_Image, regionArea, out ho_ImageReduced);

              



                    HOperatorSet.CreateShapeModel(ho_ImageReduced, NumLevels, AngleStart.TupleRad()
                            , AngleExtent.TupleRad(), AngleSteps, Optimization, Metric, Contrast, MinContrast, out hv_ModelID);


                    Reversal_ButtonControl_Status(this);


                    if (!Test_HObject_Empty(ref ho_Image))
                    {
                        if (hv_ModelID != null)
                        {
                            hWindow_main.DispImage(ho_Image);
                            findNumLevels = new HTuple(Convert.ToDouble(nud_findNumlevelMin.Value)).TupleConcat(new HTuple(Convert.ToDouble(nud_findNumLevelMax.Value)));
                            findAngleStart = new HTuple(Convert.ToDouble(this.txt_testAngleStart.Text));
                            findAngleExtent = Convert.ToInt16(this.txt_testAngleExtent.Text);
                            findMinScore = Convert.ToDouble(this.txt_testScore.Text);
                            findNumCount = Convert.ToInt16(this.txt_testNumCount.Text);
                            findOverLap = Convert.ToDouble(txt_testMaxOverLap.Text);
                            findGreediness = Convert.ToDouble(txt_testGreediness.Text);
                            findSubPixel = new HTuple(cbx_subpixel.SelectedItem.ToString());
                            HOperatorSet.FindShapeModel(ho_Image, hv_ModelID, findAngleStart.TupleRad(), findAngleExtent.TupleRad(), findMinScore,
                                                        findNumCount, findOverLap, cbx_subpixel.SelectedItem.ToString(), findNumLevels,
                                                        findGreediness, out hv_AlignedRow, out hv_AlignedCol, out hv_AlignedAngle, out hv_AlignedScore);
                            if (hv_AlignedRow.Length > 0)
                            {
                                dev_display_shape_matching_results(hv_ModelID, "red", hv_AlignedRow, hv_AlignedCol, hv_AlignedAngle, hv_AlignedScore, 1, 1, 0, hWindow_main.HalconWindow);
                            }
                            else
                            {
                                MessageBox.Show("模板为空！");
                            }
                        }
                        else
                        {
                            MessageBox.Show("还未创建模板");
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                //Reversal_ButtonControl_Status(this);
                //LogRegister.RegisterLogMessage("CreateModel " + ex.Message, RegisterMessageType.Error, "");
                MessageBox.Show(ex.Message);
            }
        }


        private void FindModel_Button_Click(object sender, EventArgs e)
        {
            try
            {
                if (!Test_HObject_Empty(ref ho_Image))
                {
                    if (hv_ModelID != null)
                    {
                        hWindow_main.DispImage(ho_Image);
                        findNumLevels = new HTuple(Convert.ToDouble(nud_findNumlevelMin.Value)).TupleConcat(new HTuple(Convert.ToDouble(nud_findNumLevelMax.Value)));
                        findAngleStart = new HTuple(Convert.ToDouble(this.txt_testAngleStart.Text));
                        findAngleExtent = Convert.ToInt16(this.txt_testAngleExtent.Text);
                        findMinScore = Convert.ToDouble(this.txt_testScore.Text);
                        findNumCount = Convert.ToInt16(this.txt_testNumCount.Text);
                        findOverLap = Convert.ToDouble(txt_testMaxOverLap.Text);
                        findGreediness = Convert.ToDouble(txt_testGreediness.Text);
                        findSubPixel = new HTuple(cbx_subpixel.SelectedItem.ToString());
                        HOperatorSet.FindShapeModel(ho_Image, hv_ModelID, findAngleStart.TupleRad(), findAngleExtent.TupleRad(), findMinScore,
                                                    findNumCount, findOverLap, cbx_subpixel.SelectedItem.ToString(), findNumLevels,
                                                    findGreediness, out hv_AlignedRow, out hv_AlignedCol, out hv_AlignedAngle, out hv_AlignedScore);
                        if (hv_AlignedRow.Length > 0)
                        {
                            dev_display_shape_matching_results(hv_ModelID, "red", hv_AlignedRow, hv_AlignedCol, hv_AlignedAngle, hv_AlignedScore, 1, 1, 0, hWindow_main.HalconWindow);
                        }
                        else
                        {
                            MessageBox.Show("模板匹配失败！");
                        }
                    }
                    else
                    {
                        MessageBox.Show("还未创建模板");
                    }
                }
            }
            catch (SystemException ex)
            {
                MessageBox.Show(ex.Message);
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

        private void cbx_inspectItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            globalInspectPlat.GetInspectItem(cbx_inspectItem.SelectedItem.ToString(), out globalInspectItem);
            LoadParam();
        }

        private void btn_testModel_Click(object sender, EventArgs e)
        {
            //if (globalInspectPlat!=null)
            //{
            //    PlayBackTest pl1 = new PlayBackTest(globalInspectPlat);
            //    pl1.ShowDialog();
            //}
        }

        private void Btn_ClearRegion_Click(object sender, EventArgs e)
        {
            MatchRectangle.Dispose();
            HOperatorSet.GenEmptyObj(out MatchRectangle);
        }

        private void btn_setSearchArea_Click(object sender, EventArgs e)
        {
            if (!Test_HObject_Empty(ref ho_Image))
            {
                HTuple hwindow = hWindow_main.HalconWindow;
                //使显示窗体获取焦点
                this.hWindow_main.Focus();

                hWindow_main.DispImage(ho_Image);

                HOperatorSet.SetColor(hwindow, "red");
                HOperatorSet.SetDraw(hwindow, "fill");


                Reversal_ButtonControl_Status(this);

                HTuple row1, col1, row2, col2;
                //图像移动和缩放功能失效

                hWindow_main.DrawModel = true;
                //MessageBox.Show("请绘制大概矩形区域便于二值化处理,右键结束绘制");
                HOperatorSet.DrawRectangle1(hwindow, out row1, out col1, out row2, out col2);

                hWindow_main.DrawModel = false;
                SearchReagion.Dispose();
                HOperatorSet.GenRectangle1(out SearchReagion, row1, col1, row2, col2);

                hWindow_main.DispObj(SearchReagion, Color.Red);

                Reversal_ButtonControl_Status(this);

                row1.Dispose();
                col1.Dispose();
                row2.Dispose();
                col2.Dispose();
              
            }
        }

        private void btn_showSearchArea_Click(object sender, EventArgs e)
        {
            hWindow_main.DispObj(SearchReagion, Color.Blue);
        }

        private void Btn_showRegion_Click(object sender, EventArgs e)
        {
            hWindow_main.DispObj(MatchRectangle, Color.Green);
        }

        void LoadParam()
        {
            if (globalInspectItem != null)
            {
                cbx_optimization.SelectedItem = globalInspectItem.matchMeth.matchParam.Create0ptimization;
                txt_numLevels.Text = globalInspectItem.matchMeth.matchParam.CreateNumLevel.ToString();
                txt_angleStart.Text = globalInspectItem.matchMeth.matchParam.CreateAngleStart.ToString();
                txt_angleExtents.Text = globalInspectItem.matchMeth.matchParam.CreateAngleExtent.ToString();
                cbx_angleSteps.Text = globalInspectItem.matchMeth.matchParam.CreateAngleSteps.ToString();
                nud_contrastMax.Value = Convert.ToDecimal(globalInspectItem.matchMeth.matchParam.CreateContrastMax.ToString());
                nud_contrastMin.Value = Convert.ToDecimal(globalInspectItem.matchMeth.matchParam.CreateContrastMin.ToString());
                nud_MinSize.Value = Convert.ToDecimal(globalInspectItem.matchMeth.matchParam.CreateMinSize.ToString());
                txt_minContrast.Text = globalInspectItem.matchMeth.matchParam.CreateMinContrast.ToString();
                cbx_polarity.Text = globalInspectItem.matchMeth.matchParam.CreatePolarity.ToString();
                cbx_optimization.Text = globalInspectItem.matchMeth.matchParam.Create0ptimization.ToString();


                nud_findNumlevelMin.Value = globalInspectItem.matchMeth.matchParam.NumLevels;
                nud_findNumLevelMax.Value = globalInspectItem.matchMeth.matchParam.NumLevelMax;
                txt_testNumCount.Text = globalInspectItem.matchMeth.matchParam.NumMatches.ToString();
                txt_testScore.Text = globalInspectItem.matchMeth.matchParam.ScoreThd.ToString();
                txt_testAngleStart.Text = globalInspectItem.matchMeth.matchParam.AngleStartRad.ToString();
                txt_testAngleExtent.Text = globalInspectItem.matchMeth.matchParam.AngleExtentRad.ToString();
                cbx_subpixel.Text = globalInspectItem.matchMeth.matchParam.Subpixel.ToString();
                txt_testMaxOverLap.Text = globalInspectItem.matchMeth.matchParam.MaxOverlap.ToString();
                txt_testGreediness.Text = globalInspectItem.matchMeth.matchParam.Greedneiss.ToString();


                if (File.Exists(globalInspectItem.matchMeth.matchParamDir + "\\" + "MaskRegion.hobj"))
                {
                    maskRegion.Dispose();
                    HOperatorSet.ReadRegion(out maskRegion, globalInspectItem.matchMeth.matchParamDir + "\\" + "MaskRegion.hobj");
                }
                else
                {
                    maskRegion.Dispose();
                    HOperatorSet.GenEmptyObj(out maskRegion);
                }

                if (File.Exists(globalInspectItem.matchMeth.matchParamDir + "\\" + "MatchRegion.hobj"))
                {
                    MatchRectangle.Dispose();
                    HOperatorSet.ReadRegion(out MatchRectangle, globalInspectItem.matchMeth.matchParamDir + "\\" + "MatchRegion.hobj");
                }
                else
                {
                    MatchRectangle.Dispose();
                    HOperatorSet.GenEmptyObj(out MatchRectangle);
                }

                if (File.Exists(globalInspectItem.matchMeth.matchParamDir + "\\" + "SearchRegion.hobj"))
                {
                    SearchReagion.Dispose();
                    HOperatorSet.ReadRegion(out SearchReagion, globalInspectItem.matchMeth.matchParamDir + "\\" + "SearchRegion.hobj");
                }
                else
                {
                    SearchReagion.Dispose();
                    HOperatorSet.GenEmptyObj(out SearchReagion);
                }
            }
        }



        private void Save_Button_Click(object sender, EventArgs e)
        {
            if (globalInspectItem != null)
            {
                HTuple height, width;
                HOperatorSet.GetImageSize(ho_Image, out width, out height);

                MatchMeth matchMeth = globalInspectItem.matchMeth;
                matchMeth.matchParam.ModelID = hv_ModelID;

                matchMeth.matchParam.MatchBaseLocaRow = (float)hv_AlignedRow[0].D;
                matchMeth.matchParam.MatchBaseLocaCol = (float)hv_AlignedCol[0].D;
                matchMeth.matchParam.MatchBaseLocaPhi = (float)hv_AlignedAngle[0].D;

                matchMeth.matchParam.MatchBaseLocaRowDiffToCenter = (height / 2) - matchMeth.matchParam.MatchBaseLocaRow;
                matchMeth.matchParam.MatchBaseLocaColDiffToCenter = (width / 2) - matchMeth.matchParam.MatchBaseLocaCol;

                matchMeth.matchParam.NumLevels = Convert.ToInt16(nud_findNumlevelMin.Value);
                matchMeth.matchParam.NumLevelMax = Convert.ToInt16(nud_findNumLevelMax.Value);
                matchMeth.matchParam.NumMatches = Convert.ToInt16(txt_testNumCount.Text);
                matchMeth.matchParam.ScoreThd = Convert.ToDouble(txt_testScore.Text);
                matchMeth.matchParam.AngleStartRad = Convert.ToDouble(txt_testAngleStart.Text);
                matchMeth.matchParam.AngleExtentRad = Convert.ToDouble(txt_testAngleExtent.Text);
                matchMeth.matchParam.Subpixel = cbx_subpixel.SelectedItem.ToString();
                matchMeth.matchParam.MaxOverlap = Convert.ToDouble(txt_testMaxOverLap.Text);
                matchMeth.matchParam.Greedneiss = Convert.ToDouble(txt_testGreediness.Text);


                matchMeth.matchParam.RowDistance = height.I;
                matchMeth.matchParam.RowMaxDistance = Convert.ToInt16(height.I * 1.6);


                //HTuple hv_AngleTemp = null;
                //HOperatorSet.TupleRad(Convert.ToDouble(txt_testAngleStart.Text), out hv_AngleTemp);
                //matchMeth.matchParam.AngleStartRad = (float)hv_AngleTemp.D;
                //HOperatorSet.TupleRad(Convert.ToInt16(txt_testAngleExtent.Text), out hv_AngleTemp);
                //matchMeth.matchParam.AngleExtentRad = (float)hv_AngleTemp.D;


                matchMeth.matchParam.MatchDiffs.Clear();
                MatchDiff matchDiff;

                foreach (var item in globalInspectPlat.InspectItems)
                {
                    matchDiff = new MatchDiff();
                    matchDiff.InspectItemName = item.InspectItemName;
                    matchDiff.RowDiff = 0;
                    matchDiff.ColumnDiff = 0;
                    matchDiff.AngleDiff = 0;
                    matchMeth.matchParam.MatchDiffs.Add(matchDiff);
                }
                globalInspectItem.matchMeth.matchParam.CreateNumLevel = Convert.ToInt16(txt_numLevels.Text);
                globalInspectItem.matchMeth.matchParam.CreateAngleStart = Convert.ToDouble(txt_angleStart.Text);
                globalInspectItem.matchMeth.matchParam.CreateAngleExtent = Convert.ToDouble(txt_angleExtents.Text);
                globalInspectItem.matchMeth.matchParam.CreateAngleSteps = Convert.ToDouble(cbx_angleSteps.Text);
                globalInspectItem.matchMeth.matchParam.CreateContrastMax = Convert.ToInt16(nud_contrastMax.Value);
                globalInspectItem.matchMeth.matchParam.CreateContrastMin = Convert.ToInt16(nud_contrastMin.Value);
                globalInspectItem.matchMeth.matchParam.CreateMinSize = Convert.ToInt16(nud_MinSize.Value);
                globalInspectItem.matchMeth.matchParam.CreateMinContrast = Convert.ToInt16(txt_minContrast.Text);
                globalInspectItem.matchMeth.matchParam.CreatePolarity = cbx_polarity.Text;
                globalInspectItem.matchMeth.matchParam.Create0ptimization = cbx_optimization.Text;

                globalInspectItem.SaveParam();

                if (File.Exists(matchMeth.matchParamDir + "\\" + "Model.shm"))
                {
                    File.Delete(matchMeth.matchParamDir + "\\" + "Model.shm");
                }
                HOperatorSet.WriteShapeModel(hv_ModelID, matchMeth.matchParamDir + "\\" + "Model.shm");

                //HOperatorSet.WriteImage(ho_Image, "bmp", 0, matchMeth.matchParamDir + "\\" + "OriMatchImage.bmp");

                //HOperatorSet.WriteImage(ho_ImageReduced, "bmp", 0, matchMeth.matchParamDir + "\\" + "MatchImage.bmp");

                HOperatorSet.WriteImage(ho_Image, "bmp", 0, matchMeth.matchParamDir + "\\" + "MatchImage.bmp");
                HOperatorSet.WriteRegion(maskRegion, matchMeth.matchParamDir + "\\" + "MaskRegion.hobj");
                globalInspectItem.matchMeth.matchParam.SearchRegion.Dispose();
                globalInspectItem.matchMeth.matchParam.SearchRegion = SearchReagion.Clone();
                HOperatorSet.WriteRegion(SearchReagion, matchMeth.matchParamDir + "\\" + "SearchRegion.hobj");
                HOperatorSet.WriteRegion(MatchRectangle, matchMeth.matchParamDir + "\\" + "MatchRegion.hobj");
                MessageBox.Show("保存成功");
            }
            else
            {
                MessageBox.Show("请选择检测项后继续!");
            }
        }


    }
}
