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
using Inspection.Helper;
using System.Threading;

namespace InspectionSystem
{
    public partial class DefectDieInfo_Form : Form
    {
        public enum ShowRegionType
        {
            原始卡通区,
            缩放卡通区
        }

        /// <summary>
        /// 用来显示的卡通图
        /// </summary>
        HObject ho_ColorImg = null;

        /// <summary>
        /// 该晶粒的占全图匹配的数据索引
        /// </summary>
        int iSelectedDieIndex = -1;

        HalconWindowHelper mhalconWindowHelper = new HalconWindowHelper();

        public DefectDieInfo_Form(VisionInspectPlat inspectPlat, List<HObject> imgs, MatchMeths.MatchResult matchResult, int iSelectedDieIndex_)
        {
            InitializeComponent();
            globalInspectPlat = inspectPlat;
            this.matchResult = matchResult;
            this.imgs = imgs;
            SelectedDieIndex = iSelectedDieIndex_;
            Init();
        }

        public DefectDieInfo_Form(VisionInspectPlat inspectPlat)
        {
            InitializeComponent();
            globalInspectPlat = inspectPlat;
            Init();
        }



        //全局检测台对象
        VisionInspectPlat globalInspectPlat;
        //当前检测项
        VisionInspectItem globalInspectItem;

        /// <summary>
        /// 当前项的检测结果
        /// </summary>
        List<InspectResult> globalInspectResults;
        /// <summary>
        /// 当前项的检测结果
        /// </summary>
        InspectResult globalInspectResult;
        /// <summary>
        /// 全部晶粒的匹配信息
        /// </summary>
        MatchMeths.MatchResult matchResult;
        /// <summary>
        /// 单颗晶粒的匹配信息
        /// </summary>
        MatchMeths.MatchResult singleMatchResult;
        /// <summary>
        /// 当前选择的瑕疵区域数据
        /// </summary>
        DefectRegion curDefectRegion;
        /// <summary>
        /// 当前选择的瑕疵区域数据
        /// </summary>
        DefectMethInfo curDefectMeth;
        /// <summary>
        /// 当前显示的瑕疵区域
        /// </summary>
        HObject SelectDefectRegion = new HObject();
        /// <summary>
        /// 当前选择的瑕疵区域
        /// </summary>
        HObject SelectItemDefectRegion = new HObject();
        /// <summary>
        /// 多道光的图像
        /// </summary>
        List<HObject> imgs;

        FormCryResultShow CryResultShow;
        /// <summary>
        /// 显示的图像
        /// </summary>
        HObject dispImg;
        HObject dispImgRed;
        HObject dispImgGreen;
        HObject dispImgBlue;
        HObject dispImgGray;
        HObject ItemDefectImage;

        /// <summary>
        /// 选中的晶粒是第几颗
        /// </summary>
        int SelectedDieIndex;
        /// <summary>
        /// 晶粒矩形
        /// </summary>
        HObject CryRectangle;
        HObject emptyRegion;


        HTuple isEqual;

        Point ClickPoint = new Point();
        private void GetSelectDieLoca()
        {
            globalInspectResult = new InspectResult();
            singleMatchResult = new MatchMeths.MatchResult();

            singleMatchResult.matchLocations = matchResult.matchLocations;
            singleMatchResult.DRows.Add(matchResult.DRows[SelectedDieIndex]);
            singleMatchResult.DColumns.Add(matchResult.DColumns[SelectedDieIndex]);
            singleMatchResult.DPhis.Add(matchResult.DPhis[SelectedDieIndex]);
            singleMatchResult.Scores = matchResult.Scores[SelectedDieIndex];
            singleMatchResult.matchPoint.Add(matchResult.matchPoint[SelectedDieIndex]);
        }
        private bool Init()
        {
            try
            {
                HOperatorSet.GenEmptyObj(out SelectDefectRegion);
                HOperatorSet.GenEmptyObj(out dispImgRed);
                HOperatorSet.GenEmptyObj(out dispImgGreen);
                HOperatorSet.GenEmptyObj(out dispImgBlue);
                HOperatorSet.GenEmptyObj(out dispImgGray);
                HOperatorSet.GenEmptyRegion(out emptyRegion);

                isEqual = new HTuple();

                cbx_curInspectItems.Items.Clear();
                foreach (var item in globalInspectPlat.InspectItems)
                {
                    if (item.inspectItemParam.UseToInspect)
                    {
                        cbx_curInspectItems.Items.Add(item.InspectItemName);
                    }
                }
                lbx_image.Items.Clear();
                for (int i = 0; i < imgs.Count; i++)
                {
                    lbx_image.Items.Add("img" + i.ToString());
                }
                GetSelectDieLoca();

                HTuple channelNum;
                foreach (var item in imgs)
                {
                    HOperatorSet.CountChannels(item, out channelNum);
                    if (channelNum==3)
                    {
                        gbx_mutiChannel.Visible = true;
                        pnl_imageTypes.Visible = true;
                    }
                }
             



                lbx_image.SelectedIndex = -1;
                lbx_image.SelectedIndex = 0;
                ckb_singModel.Checked = true;

                tbc_defectMeths.TabPages.Clear();

                CryResultShow = new FormCryResultShow();
                CryResultShow.Dock = DockStyle.Fill;
                CryResultShow.Show();
                gbx_resultShow.Controls.Add(CryResultShow);


                hw_defectForm.DrawModel = true;
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }
        /// <summary>
        /// 根据第一次的定位数据，将图像进行旋转，然后截取出对应的物料在控件上显示
        /// </summary>
        private void ShowImg1()
        {
            try
            {
                HTuple hv_Width = null, hv_Height = null;
                //HObject ho_ColorImg = null;
                HOperatorSet.GenEmptyObj(out ho_ColorImg);
                HOperatorSet.ReadImage(out ho_ColorImg, globalInspectItem.InspectItemPath + "\\" + "ColorFul.bmp");
                HOperatorSet.GetImageSize(ho_ColorImg, out hv_Width, out hv_Height);
                HOperatorSet.SetPart(ColorImg_hWind.HalconWindow, 0, 0, hv_Height - 1, hv_Width - 1);
                HOperatorSet.DispObj(ho_ColorImg, ColorImg_hWind.HalconWindow);
                //DieWidth = globalInspectItem.inspectItemParam.CartImageWidth;
                //DieHeight = globalInspectItem.inspectItemParam.CartImageHeight;

                HTuple hv_Row = singleMatchResult.DRows[0];
                HTuple hv_Col = singleMatchResult.DColumns[0];
                HTuple hv_Ang = singleMatchResult.DPhis[0];

                MatchMeths.MatchLocation matchLocation = new MatchMeths.MatchLocation();
                //确认该道光的模板原点坐标
                foreach (MatchMeths.MatchLocation item in singleMatchResult.matchLocations)
                {
                    if (item.InspectItemName == globalInspectItem.InspectItemName)
                    {
                        matchLocation = item;
                        break;
                    }
                }

                HObject ho_RotateImg, ho_AffineTransCartRegion, ho_RegionRectScaleReduced;
                HTuple cartHeight, cartWidth;
                HOperatorSet.GenEmptyObj(out ho_RotateImg);
                HOperatorSet.GenEmptyObj(out ho_AffineTransCartRegion);
                HOperatorSet.GenEmptyObj(out ho_RegionRectScaleReduced);
     

                #region
                HTuple hv_HomMat2D = null;
                HOperatorSet.VectorAngleToRigid(matchLocation.MatchLocaRow, matchLocation.MatchLocaCol, matchLocation.MatchLocaPhi, hv_Row, hv_Col, hv_Ang, out hv_HomMat2D);
                HOperatorSet.AffineTransRegion(globalInspectItem.inspectItemParam.CartoonRegion, out ho_AffineTransCartRegion, hv_HomMat2D, "constant");
                HOperatorSet.MoveRegion(ho_AffineTransCartRegion, out ho_AffineTransCartRegion, matchLocation.MatchRowMakeUpValue * 2, matchLocation.MatchColMakeUpValue * 2);
                CryRectangle = ho_AffineTransCartRegion.Clone();
                HOperatorSet.RegionFeatures(ho_AffineTransCartRegion, "width", out cartWidth);
                HOperatorSet.RegionFeatures(ho_AffineTransCartRegion, "height", out cartHeight);
                HOperatorSet.SetPart(hWindow_main.HalconWindow, ((hv_Row - matchLocation.MatchLocaRowDiff) - (globalInspectItem.inspectItemParam.CartImageHeight / 2 + 200)),
                                                                ((hv_Col - matchLocation.MatchLocaColDiff) - (globalInspectItem.inspectItemParam.CartImageWidth / 2 + 200)),
                                                                ((hv_Row - matchLocation.MatchLocaRowDiff) + (globalInspectItem.inspectItemParam.CartImageHeight / 2 + 200)),
                                                                ((hv_Col - matchLocation.MatchLocaColDiff) + (globalInspectItem.inspectItemParam.CartImageWidth / 2 + 200)));



                HTuple channel;
                HOperatorSet.CountChannels(dispImg, out channel);
                if (channel == 3)
                {
                    dispImgRed.Dispose(); dispImgGreen.Dispose(); dispImgBlue.Dispose(); dispImgGray.Dispose();
                    globalInspectItem.RgbToGray(dispImg, out dispImgRed, out dispImgGreen, out dispImgBlue, out dispImgGray);
                    string[] imgTypes = Enum.GetNames(typeof(ImageType));
                    for (int i = 0; i < imgTypes.Length; i++)
                    {
                        RadioButton radioButton = new RadioButton();
                        radioButton.Text = imgTypes[i];
                        radioButton.Width = 50;
                        radioButton.Location = new Point(10 + radioButton.Width * i, 10);
                        if (imgTypes[i] == ImageType.原图.ToString())//默认显示原图
                        {
                            radioButton.Checked = true;
                        }
                        radioButton.CheckedChanged += imageType_CheckedChanged; ;
                        pnl_imageTypes.Controls.Add(radioButton);
                    }
                }
                hWindow_main.DispImage(dispImg);
                HOperatorSet.SetPart(hWindow_main.HalconWindow, ((hv_Row - matchLocation.MatchLocaRowDiff) - (globalInspectItem.inspectItemParam.CartImageHeight / 2 + 200)),
                                                                ((hv_Col - matchLocation.MatchLocaColDiff) - (globalInspectItem.inspectItemParam.CartImageWidth / 2 + 200)),
                                                                ((hv_Row - matchLocation.MatchLocaRowDiff) + (globalInspectItem.inspectItemParam.CartImageHeight / 2 + 200)),
                                                                ((hv_Col - matchLocation.MatchLocaColDiff) + (globalInspectItem.inspectItemParam.CartImageWidth / 2 + 200)));
                #endregion

                ho_RotateImg.Dispose();
                ho_AffineTransCartRegion.Dispose();
                ho_RegionRectScaleReduced.Dispose();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.TargetSite + ex.StackTrace + ex.Message);
            }
        }
        private void imageType_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton radioButton = (RadioButton)sender;
            if (radioButton.Checked)
            {
                ImageType imageType = (ImageType)Enum.Parse(typeof(ImageType), radioButton.Text);
                switch (imageType)
                {
                    case ImageType.原图:
                        hWindow_main.DispImage(dispImg);
                        break;
                    case ImageType.红:
                        hWindow_main.DispImage(dispImgRed);
                        break;
                    case ImageType.绿:
                        hWindow_main.DispImage(dispImgGreen);
                        break;
                    case ImageType.蓝:
                        hWindow_main.DispImage(dispImgBlue);
                        break;
                    case ImageType.黑白:
                        hWindow_main.DispImage(dispImgGray);
                        break;
                    default:
                        break;
                }
            }
        }
        private void InspImage_Button_Click(object sender, EventArgs e)
        {
            if (globalInspectItem != null)
            {
                FormItemsInspectParamSet formItemsInspectParamSet = new FormItemsInspectParamSet(globalInspectItem, globalInspectPlat);
                formItemsInspectParamSet.Show();
                //formItemsInspectParamSet.Dispose();
            }
            else
            {
                MessageBox.Show("请选择检测项后继续");
            }
        }
        private void UpdateInspectItem(InspectionSystem.VisionInspectItem inspect)
        {
            this.globalInspectItem = inspect;
        }
        private void Analyse_Button_Click(object sender, EventArgs e)
        {
            try
            {
                if (globalInspectItem != null)
                {
                    FormItemsJudgeParamSet formItemsJudgeParamSet = new FormItemsJudgeParamSet(globalInspectItem, globalInspectPlat.platConfig);
                    formItemsJudgeParamSet.ShowDialog();

                }
                else
                {
                    MessageBox.Show("请选择检测项后继续");
                }
            }
            catch (SystemException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        /// <summary>
        /// 获取控件在客户区的坐标，相对于顶级父容器的坐标
        /// </summary>
        /// <param name="c">控件</param>
        /// <returns>坐标点</returns>
        private static Point LocationClient(Control c)
        {
            var retval = new Point(0, 0);
            for (; c.Parent != null; c = c.Parent)
            {
                retval.Offset(c.Location);
            }
            return retval;
        }
        private void Inspection_Button_Click(object sender, EventArgs e)
        {
            try
            {
                for (int i = 0; i < gbx_inspectRegion.Controls.Count; i++)
                {
                    RadioButton radioButton = (RadioButton)gbx_inspectRegion.Controls[i];
                    if (radioButton.Text == "重置")
                    {
                        radioButton.Checked = true;
                    }
                }

                globalInspectResults = new List<InspectResult>();
                //inspectResults = new List<InspectResult>();
                //清除之前的数据信息
                GetSelectDieLoca();
                InspectRunStatus status = globalInspectPlat.StartSingleInspect(imgs, ref singleMatchResult, out globalInspectResults);
                if (status != InspectRunStatus.检测正常)
                {
                    MessageBox.Show(status.ToString());
                    return;
                }
                for (int i = 0; i < globalInspectResults.Count; i++)
                {
                    if (globalInspectItem.InspectItemName == globalInspectResults[i].InspectItemName)
                    {
                        globalInspectResult = globalInspectResults[i];
                        break;
                    }
                }
                if (globalInspectItem!=null)
                {
                    if (globalInspectResult != null)
                    {

                        hWindow_main.ClearROI();

                        hWindow_main.DispObj(globalInspectResult.AllInspectRegion, ViewWindow.iColor.red);
                        SelectDefectRegion.GenEmptyObj();
                        HObject tran;
                        HOperatorSet.Union2(SelectDefectRegion, globalInspectResult.AllInspectRegion, out tran);
                        SelectDefectRegion.Dispose();
                        SelectDefectRegion = tran;


                        DefectMesShow();

                        if (globalInspectResult.CryInspectMes.Count > 0)
                        {
                            if (globalInspectResult.CryInspectMes[0].Result)
                            {
                                StatusInfo_TextBox.ForeColor = Color.Green;
                                StatusInfo_TextBox.Clear();
                                StatusInfo_TextBox.AppendText("检测OK");
                                return;
                            }
                            else
                            {
                                StatusInfo_TextBox.Clear();
                                StatusInfo_TextBox.ForeColor = Color.Red;
                                StatusInfo_TextBox.AppendText(globalInspectResult.CryInspectMes[0].CryNGLoca + ":" + globalInspectResult.CryInspectMes[0].CryNGReason.ToString());

                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.TargetSite + ex.Message + ex.StackTrace);
            }
        }
        private void Location_Button_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (var item in globalInspectPlat.InspectItems)
                {
                    if (item.inspectItemParam.UseToMatch)
                    {
                        //有无开启偏移补偿
                        if (globalInspectPlat.inspectPlatParam.LocationMakeUpParam.UseLocationMakeUp)
                        {
                            if (globalInspectItem != null)
                            {

                                MatchMeths.MatchLocation matchLoca = matchResult.matchLocations.Find(s => s.InspectItemName == globalInspectItem.InspectItemName);

                                HTuple mat2d, model2d;
                                HObject modelRegion;
                                HOperatorSet.GenEmptyObj(out modelRegion);
                                HObject cryRegion;
                                HOperatorSet.GenEmptyObj(out cryRegion);
                                HObject allCryRegion;
                                HOperatorSet.GenEmptyObj(out allCryRegion);

                                HOperatorSet.GetShapeModelContours(out modelRegion, item.matchMeth.matchParam.ModelID, 1);
                                hWindow_main.DispObj(modelRegion, Color.Blue);
                                MatchMeths.MatchDiff matchDiff = item.matchMeth.matchParam.MatchDiffs.Find(s => s.InspectItemName.Equals(globalInspectItem.InspectItemName));
                                HOperatorSet.VectorAngleToRigid(item.matchMeth.matchParam.MatchBaseLocaRow + matchDiff.RowDiff, item.matchMeth.matchParam.MatchBaseLocaCol + matchDiff.ColumnDiff, item.matchMeth.matchParam.MatchBaseLocaPhi + matchDiff.AngleDiff,
                                       matchLoca.MatchLocaRow, matchLoca.MatchLocaCol, matchLoca.MatchLocaPhi, out model2d);
                                HOperatorSet.AffineTransContourXld(modelRegion, out modelRegion, model2d);
                                hWindow_main.DispObj(modelRegion, Color.Red);

                                for (int i = 0; i < singleMatchResult.DRows.Count; i++)
                                {
                                    HOperatorSet.HomMat2dIdentity(out mat2d);

                                    HOperatorSet.HomMat2dRotate(mat2d, singleMatchResult.DPhis[i], 0, 0, out mat2d);
                                    HOperatorSet.HomMat2dTranslate(mat2d, singleMatchResult.DRows[i], singleMatchResult.DColumns[i], out mat2d);

                                    HOperatorSet.AffineTransContourXld(modelRegion, out cryRegion, mat2d);
                                    hWindow_main.DispObj(cryRegion, Color.Orange);


                                }
                                modelRegion.Dispose();
                                cryRegion.Dispose();
                                allCryRegion.Dispose();

                            }
                        }
                        else
                        {
                            hWindow_main.ClearROI();
                            dev_display_shape_matching_results(item.matchMeth.matchParam.ModelID, "red", singleMatchResult.DRows, singleMatchResult.DColumns, singleMatchResult.DPhis, 1, 1, 0, hWindow_main.HalconWindow);
                            break;
                        }
                    }

                }


                  
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void DefectDieInfo_Form_Load(object sender, EventArgs e)
        {
            hWindow_main.DrawModel = true;
        }
        private void cbx_curInspectItems_SelectedIndexChanged(object sender, EventArgs e)
        {
            SelectDefectRegion.GenEmptyObj();
            if (cbx_curInspectItems.SelectedItem!=null)
            {
                globalInspectPlat.GetInspectItem(cbx_curInspectItems.SelectedItem.ToString(), out globalInspectItem);
                //添加区域瑕疵检测项
                if (globalInspectItem != null)
                {
                    int count = 0;
                    int LocaX = 10;
                    int LocaY = 20;
                    int inter = 30;
                    gbx_inspectRegion.Controls.Clear();
                    gbx_cartRegionShow.Controls.Clear();
                    tbc_defectMeths.TabPages.Clear();
                    foreach (var item in globalInspectItem.regions)
                    {

                        RadioButton radioButton1 = new RadioButton();
                        radioButton1.Text = item.RegionName;
                        radioButton1.Width = 80;
                        radioButton1.Height = 30;
                        radioButton1.BackColor = item.regionParam.RegionColor;
                        radioButton1.CheckedChanged += rbtn_cartRegion_CheckedChanged;
                        radioButton1.Location = new Point(LocaX, LocaY + inter * count);
                        gbx_cartRegionShow.Controls.Add(radioButton1);
                        count++;
                        if (radioButton1.Location.Y + 60 > gbx_cartRegionShow.Height)
                        {
                            LocaX += 110;
                            count = 0;
                        }
                    }
                    count = 0;
                    LocaX = 10;
                    LocaY = 20;
                    inter = 30;
                    foreach (var item in globalInspectItem.regions)
                    {
                        RadioButton radioButton = new RadioButton();
                        radioButton.Text = item.RegionName;
                        radioButton.Width = 100;
                        radioButton.Height = 30;
                        radioButton.BackColor = item.regionParam.RegionColor;
                        radioButton.CheckedChanged += rbtn_regionSelect_CheckedChanged;
                        radioButton.Location = new Point(LocaX, LocaY + inter * count);
                        gbx_inspectRegion.Controls.Add(radioButton);
                        count++;
                        if (radioButton.Location.Y + 60 > gbx_inspectRegion.Height)
                        {
                            LocaX += 110;
                            count = 0;
                        }

                    }
                    RadioButton rbtn_Reset = new RadioButton();
                    rbtn_Reset.Text = "重置";
                    rbtn_Reset.Width = 100;
                    rbtn_Reset.Height = 30;
                    rbtn_Reset.CheckedChanged += rbtn_regionSelect_CheckedChanged;
                    rbtn_Reset.Location = new Point(LocaX, LocaY + inter * count);
                    gbx_inspectRegion.Controls.Add(rbtn_Reset);

                    ShowImg1();

                    if (globalInspectResults != null)
                    {
                        globalInspectResult = globalInspectResults.Find(s => s.InspectItemName == globalInspectItem.InspectItemName);
                        if (globalInspectResult != null)
                        {
                            DefectMesShow();
                            hWindow_main.DispObj(globalInspectResult.AllInspectRegion, ViewWindow.iColor.red);
                        }

                    }

                    if (lbx_image.Items.Count > 0)
                    {
                        lbx_image.SelectedIndex = globalInspectPlat.InspectItems.IndexOf(globalInspectItem);         
                    }
                    dtgv_breakLineInfo.Rows.Clear();
                    dtgv_cryLackOfInfo.Rows.Clear();
                    dtgv_cryMoreInfo.Rows.Clear();
                    dtgv_cryThresholdInfo.Rows.Clear();
                    dtgv_defectDataPreview.Rows.Clear();
                    dtgv_regionCompleteInfo.Rows.Clear();
                    dtgv_colorDiff.Rows.Clear();


                }
            }
        }
        private void rbtn_cartRegion_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton radioButton = (RadioButton)sender;
            if (radioButton.Checked)
            {
                if (rbtn_cartRegion.Checked)
                {
                    foreach (var item in globalInspectItem.regions)
                    {
                        if (item.RegionName == radioButton.Text)
                        {
                            HOperatorSet.ClearWindow(hWindow_main.HalconWindow);
                            hWindow_main.DispImage(dispImg);
                            ShowSelectInspectRegion(singleMatchResult, radioButton.BackColor, ShowRegionType.原始卡通区);
                            break;
                        }
                    }


                }
                else if (rbtn_cartZoomRegion.Checked)
                {
                    foreach (var item in globalInspectItem.regions)
                    {
                        if (item.RegionName == radioButton.Text)
                        {
                            HOperatorSet.ClearWindow(hWindow_main.HalconWindow);
                            hWindow_main.DispImage(dispImg);

                            ShowSelectInspectRegion(singleMatchResult, radioButton.BackColor, ShowRegionType.缩放卡通区);
                            break;
                        }
                    }

                }
            }

        }
        /// <summary>
        /// 显示卡通图的贴图的位置
        /// </summary>
        /// <param name="matchResult"></param>
        /// <param name="regionColor"></param>
        /// <param name="showRegionType"></param>
        private void ShowSelectInspectRegion(MatchMeths.MatchResult matchResult, Color regionColor, ShowRegionType showRegionType)
        {
            HObject ho_AffineTransRegion = new HObject();
            ho_AffineTransRegion.GenEmptyObj();
            HTuple hv_HomMat2DIdentity, hv_HomMat2DRotate, hv_HomMat2DTranslate, hv_HomMat;
            MatchMeths.MatchLocation matchLocation = new MatchMeths.MatchLocation();
            CartoonRegion inspectRegion = null;


            if (globalInspectItem != null)
            {
                inspectRegion = globalInspectItem.GetRegionItem(regionColor);
            }

            if (inspectRegion == null)
            {
                return;
            }


            for (int i = 0; i < matchResult.matchLocations.Count; i++)
            {
                if (globalInspectItem.InspectItemName == matchResult.matchLocations[i].InspectItemName)
                {
                    matchLocation = matchResult.matchLocations[i];
                }
            }
            HObject moveRegion;
            HOperatorSet.GenEmptyObj(out moveRegion);

            for (int i = 0; i < matchResult.DRows.Count; i++)
            {

                HOperatorSet.HomMat2dIdentity(out hv_HomMat2DIdentity);
                HOperatorSet.HomMat2dRotate(hv_HomMat2DIdentity, matchResult.DPhis[0], matchLocation.MatchLocaRow, matchLocation.MatchLocaCol, out hv_HomMat2DRotate);
                HOperatorSet.HomMat2dTranslate(hv_HomMat2DRotate, matchResult.DRows[0], matchResult.DColumns[0], out hv_HomMat2DTranslate);

                HOperatorSet.VectorAngleToRigid(matchLocation.MatchLocaRow, matchLocation.MatchLocaCol, matchLocation.MatchLocaPhi, matchResult.DRows[0], matchResult.DColumns[0], matchResult.DPhis[0], out hv_HomMat);
                if (showRegionType == ShowRegionType.原始卡通区)
                {
                    HOperatorSet.MoveRegion(inspectRegion.CartRegion, out moveRegion, matchLocation.MatchRowMakeUpValue * 2, matchLocation.MatchColMakeUpValue * 2);
                    HOperatorSet.AffineTransRegion(moveRegion, out ho_AffineTransRegion, hv_HomMat, "nearest_neighbor");
                }
                else if (showRegionType == ShowRegionType.缩放卡通区)
                {
                    HOperatorSet.MoveRegion(inspectRegion.ModifyCartRegion, out moveRegion, matchLocation.MatchRowMakeUpValue * 2, matchLocation.MatchColMakeUpValue * 2);
                    HOperatorSet.AffineTransRegion(moveRegion, out ho_AffineTransRegion, hv_HomMat, "nearest_neighbor");
                }
                hWindow_main.DispObj(ho_AffineTransRegion, regionColor);
              
            }
          
        }
        /// <summary>
        /// 检测完的瑕疵显示
        /// </summary>
        private void DefectMesShow()
        {
            if (globalInspectResult.CryInspectMes.Count > 0)
                CryResultShow.UpdateMes(globalInspectResult.CryInspectMes[0].cryInspectedInfos);

            #region 单颗晶粒瑕疵信息显示
            dtgv_cryThresholdInfo.Rows.Clear();
            dtgv_cryMoreInfo.Rows.Clear();
            dtgv_breakLineInfo.Rows.Clear();
            dtgv_cryLackOfInfo.Rows.Clear();
            dtgv_edgeSize.Rows.Clear();
            dtgv_circleRing.Rows.Clear();
            dtgv_colorDiff.Rows.Clear();
            dtgv_measure.Rows.Clear();
            dtgv_fitMeasure.Rows.Clear();
            dtgv_marginCheck.Rows.Clear();
            int RowIndex;
            if (globalInspectResult!=null)
            {
                ///正常只有一颗晶粒
                if (globalInspectResult.CryInspectMes.Count > 0)
                {
                    foreach (var cryInfo in globalInspectResult.CryInspectMes[0].cryInspectedInfos)
                    {
                        if (cryInfo is InspectMeths.ThresholdCryInspectedInfo)
                        {
                            InspectMeths.ThresholdCryInspectedInfo thresholdCryInspectedInfo = cryInfo as InspectMeths.ThresholdCryInspectedInfo;
                            dtgv_cryThresholdInfo.Rows.Add(new object[] { thresholdCryInspectedInfo.RegionName, thresholdCryInspectedInfo.MethsName, thresholdCryInspectedInfo.InspectMethType });

                            RowIndex = dtgv_cryThresholdInfo.Rows.GetLastRow(DataGridViewElementStates.None);
                            dtgv_cryThresholdInfo.Rows[RowIndex].Cells["colRegion"].Style.BackColor = thresholdCryInspectedInfo.RegionColor;
                            dtgv_cryThresholdInfo.Rows[RowIndex].Cells["colDefectMaxArea"].Value = thresholdCryInspectedInfo.DefectMaxArea.ToString();
                            dtgv_cryThresholdInfo.Rows[RowIndex].Cells["colDefectNum"].Value = thresholdCryInspectedInfo.DefectNum.ToString();
                            dtgv_cryThresholdInfo.Rows[RowIndex].Cells["colDefectAreaRation"].Value = thresholdCryInspectedInfo.DefectAreaRation.ToString("f3");
                            dtgv_cryThresholdInfo.Rows[RowIndex].Cells["colLengNGNum"].Value = thresholdCryInspectedInfo.DefectLengthErrorNum.ToString();
                            dtgv_cryThresholdInfo.Rows[RowIndex].Cells["colLengNGMax"].Value = thresholdCryInspectedInfo.DefectLengthErrorSerious.ToString("f3");
                            dtgv_cryThresholdInfo.Rows[RowIndex].Cells["col_circularityMin"].Value = thresholdCryInspectedInfo.DefectMinCircularity.ToString("f3");
                            dtgv_cryThresholdInfo.Rows[RowIndex].Cells["col_maxHoleNum"].Value = thresholdCryInspectedInfo.DefectMaxHoleNum.ToString();
                            dtgv_cryThresholdInfo.Rows[RowIndex].Cells["col_maxSkeRation"].Value = thresholdCryInspectedInfo.DefectMaxSkeleRation.ToString("f3");
                        }
                        else if (cryInfo is InspectMeths.CryMoreInspectedInfo)
                        {
                            InspectMeths.CryMoreInspectedInfo cryMoreInspectedInfo = cryInfo as InspectMeths.CryMoreInspectedInfo;
                            dtgv_cryMoreInfo.Rows.Add(new object[] { cryMoreInspectedInfo.RegionName, cryMoreInspectedInfo.MethsName, cryMoreInspectedInfo.InspectMethType });
                            RowIndex = dtgv_cryMoreInfo.Rows.GetLastRow(DataGridViewElementStates.None);
                            dtgv_cryMoreInfo.Rows[RowIndex].Cells["colRegion3"].Style.BackColor = cryMoreInspectedInfo.RegionColor;
                            dtgv_cryMoreInfo.Rows[RowIndex].Cells["colMethName3"].Value = cryMoreInspectedInfo.MethsName;
                            dtgv_cryMoreInfo.Rows[RowIndex].Cells["colCryMoreHeight"].Value = cryMoreInspectedInfo.CryMoreHeightLength.ToString("f1");
                            dtgv_cryMoreInfo.Rows[RowIndex].Cells["colCryMoreWidth"].Value = cryMoreInspectedInfo.CryMoreWidthLength.ToString("f1");
                        }
                        else if (cryInfo is InspectMeths.BreakLineInspectedInfo)
                        {
                            InspectMeths.BreakLineInspectedInfo breakLineInspectedInfo = cryInfo as InspectMeths.BreakLineInspectedInfo;
                            dtgv_breakLineInfo.Rows.Add(new object[] { breakLineInspectedInfo.RegionName, breakLineInspectedInfo.MethsName, breakLineInspectedInfo.InspectMethType });
                            RowIndex = dtgv_breakLineInfo.Rows.GetLastRow(DataGridViewElementStates.None);
                            dtgv_breakLineInfo.Rows[RowIndex].Cells["colRegion2"].Style.BackColor = breakLineInspectedInfo.RegionColor;
                            dtgv_breakLineInfo.Rows[RowIndex].Cells["colMethName2"].Value = breakLineInspectedInfo.MethsName;
                            dtgv_breakLineInfo.Rows[RowIndex].Cells["colLineRation"].Value = breakLineInspectedInfo.BreakLineLengthRation.ToString("f1");
                            dtgv_breakLineInfo.Rows[RowIndex].Cells["colBreakNum"].Value = breakLineInspectedInfo.BreakLineNum;
                        }
                        else if (cryInfo is InspectMeths.RegionCompleteInspectedInfo)
                        {
                            InspectMeths.RegionCompleteInspectedInfo regionCompleteInspectedInfo = cryInfo as InspectMeths.RegionCompleteInspectedInfo;
                            dtgv_regionCompleteInfo.Rows.Add(new object[] { regionCompleteInspectedInfo.RegionName, regionCompleteInspectedInfo.MethsName, regionCompleteInspectedInfo.InspectMethType });
                            RowIndex = dtgv_regionCompleteInfo.Rows.GetLastRow(DataGridViewElementStates.None);
                            dtgv_regionCompleteInfo.Rows[RowIndex].Cells["colCompleteRegion"].Style.BackColor = regionCompleteInspectedInfo.RegionColor;
                            dtgv_regionCompleteInfo.Rows[RowIndex].Cells["colCompleteName"].Value = regionCompleteInspectedInfo.MethsName;
                            dtgv_regionCompleteInfo.Rows[RowIndex].Cells["colCompleteNum"].Value = regionCompleteInspectedInfo.RegionCompleteAreaNum.ToString("f2");
                            dtgv_regionCompleteInfo.Rows[RowIndex].Cells["colCompleteArea"].Value = regionCompleteInspectedInfo.RegionCompleteMaxRegionArea;
                            dtgv_regionCompleteInfo.Rows[RowIndex].Cells["colCompleteAreaRatio"].Value = regionCompleteInspectedInfo.RegionCompleteMaxRegionRation.ToString("f2");
                        }
                        else if (cryInfo is InspectMeths.CryLackOfThresInspectedInfo)
                        {
                            InspectMeths.CryLackOfThresInspectedInfo cryLackOfThresInspectedInfo = cryInfo as InspectMeths.CryLackOfThresInspectedInfo;
                            dtgv_cryLackOfInfo.Rows.Add(new object[] { cryLackOfThresInspectedInfo.RegionName, cryLackOfThresInspectedInfo.MethsName, cryLackOfThresInspectedInfo.InspectMethType });
                            RowIndex = dtgv_cryLackOfInfo.Rows.GetLastRow(DataGridViewElementStates.None);
                            dtgv_cryLackOfInfo.Rows[RowIndex].Cells["colRegion4"].Style.BackColor = cryLackOfThresInspectedInfo.RegionColor;
                            dtgv_cryLackOfInfo.Rows[RowIndex].Cells["colMethName4"].Value = cryLackOfThresInspectedInfo.MethsName;
                            dtgv_cryLackOfInfo.Rows[RowIndex].Cells["colLackOfArea"].Value = cryLackOfThresInspectedInfo.LackOfArea.ToString("f2");
                            dtgv_cryLackOfInfo.Rows[RowIndex].Cells["colLackOfNum"].Value = cryLackOfThresInspectedInfo.LackOfNum;
                        }
                        else if (cryInfo is InspectMeths.ColorDiffInspectedInfo)
                        {
                            InspectMeths.ColorDiffInspectedInfo colorDiffInspectedInfo = cryInfo as InspectMeths.ColorDiffInspectedInfo;
                            dtgv_colorDiff.Rows.Add(new object[] { colorDiffInspectedInfo.RegionName, colorDiffInspectedInfo.MethsName, colorDiffInspectedInfo.InspectMethType.ToString() });

                            RowIndex = dtgv_colorDiff.Rows.GetLastRow(DataGridViewElementStates.None);
                            dtgv_colorDiff.Rows[RowIndex].Cells["col_colorDiffRegion"].Style.BackColor = colorDiffInspectedInfo.RegionColor;
                            dtgv_colorDiff.Rows[RowIndex].Cells["col_colorDiffMaxArea"].Value = colorDiffInspectedInfo.DefectMaxArea.ToString();
                            dtgv_colorDiff.Rows[RowIndex].Cells["col_colorDiffNum"].Value = colorDiffInspectedInfo.DefectNum.ToString();
                            dtgv_colorDiff.Rows[RowIndex].Cells["col_colorDiffAreaRatio"].Value = colorDiffInspectedInfo.DefectAreaRation.ToString("f1");

                        }
                        else if (cryInfo is InspectMeths.EdgeSizeCryInspectedInfo)
                        {
                            InspectMeths.EdgeSizeCryInspectedInfo edgeSizeCryInspectedInfo = cryInfo as InspectMeths.EdgeSizeCryInspectedInfo;
                            dtgv_edgeSize.Rows.Add(new object[] { edgeSizeCryInspectedInfo.RegionName, edgeSizeCryInspectedInfo.MethsName, edgeSizeCryInspectedInfo.InspectMethType.ToString() });

                            RowIndex = dtgv_edgeSize.Rows.GetLastRow(DataGridViewElementStates.None);
                            dtgv_edgeSize.Rows[RowIndex].Cells["col_edgeSizeRegion"].Style.BackColor = edgeSizeCryInspectedInfo.RegionColor;
                            string data = "";
                            foreach (var item in edgeSizeCryInspectedInfo.EdgeItemRation)
                            {
                                data += item.ToString("f3") + ",";
                            }
                        
                            dtgv_edgeSize.Rows[RowIndex].Cells["col_edgeSizeWidthRatio"].Value = data;
                          
                            
                        }
                        else if (cryInfo is InspectMeths.CircleRingCryInspectedInfo)
                        {
                            InspectMeths.CircleRingCryInspectedInfo CryInspectedInfo = cryInfo as InspectMeths.CircleRingCryInspectedInfo;
                            dtgv_circleRing.Rows.Add(new object[] { CryInspectedInfo.RegionName, CryInspectedInfo.MethsName, CryInspectedInfo.InspectMethType.ToString() });

                            RowIndex = dtgv_circleRing.Rows.GetLastRow(DataGridViewElementStates.None);
                            dtgv_circleRing.Rows[RowIndex].Cells["col_circleRingRegion"].Style.BackColor = CryInspectedInfo.RegionColor;
                            dtgv_circleRing.Rows[RowIndex].Cells["col_circleRingSize"].Value = CryInspectedInfo.CircleRadius.ToString();
                            dtgv_circleRing.Rows[RowIndex].Cells["col_circleRingLength"].Value = CryInspectedInfo.BreakLineLengthRation.ToString();
                            dtgv_circleRing.Rows[RowIndex].Cells["col_circleRingBreakNum"].Value = CryInspectedInfo.BreakLineNum.ToString();

                        }
                        else if (cryInfo is InspectMeths.MeasureCryInspectedInfo)
                        {
                            InspectMeths.MeasureCryInspectedInfo CryInspectedInfo = cryInfo as InspectMeths.MeasureCryInspectedInfo;
                            dtgv_measure.Rows.Add(new object[] { CryInspectedInfo.RegionName, CryInspectedInfo.MethsName });

                            RowIndex = dtgv_measure.Rows.GetLastRow(DataGridViewElementStates.None);
                            dtgv_measure.Rows[RowIndex].Cells["col_measureRegion"].Style.BackColor = CryInspectedInfo.RegionColor;
                            string data="";
                            foreach (var item in CryInspectedInfo.MeasureDist)
                            {
                                data += item.ToString("f3") + ",";
                            }
                            dtgv_measure.Rows[RowIndex].Cells["col_measureDistance"].Value = data;
                        }
                        else if (cryInfo is InspectMeths.FitLCCryInspectedInfo)
                        {
                            InspectMeths.FitLCCryInspectedInfo CryInspectedInfo = cryInfo as InspectMeths.FitLCCryInspectedInfo;
                            dtgv_fitMeasure.Rows.Add(new object[] { CryInspectedInfo.RegionName, CryInspectedInfo.MethsName });

                            RowIndex = dtgv_fitMeasure.Rows.GetLastRow(DataGridViewElementStates.None);
                            dtgv_fitMeasure.Rows[RowIndex].Cells["col_fitMeasureRegion"].Style.BackColor = CryInspectedInfo.RegionColor;
                            string data = "";
                            foreach (var item in CryInspectedInfo.CircleRa)
                            {
                                data += item.ToString("f3") + ",";
                            }
                            dtgv_fitMeasure.Rows[RowIndex].Cells["col_fitMeasureDistance"].Value = data;
                        }
                        else if (cryInfo is InspectMeths.MarginCheckCryInspectedInfo)
                        {
                            InspectMeths.MarginCheckCryInspectedInfo CryInspectedInfo = cryInfo as InspectMeths.MarginCheckCryInspectedInfo;
                            dtgv_marginCheck.Rows.Add(new object[] { CryInspectedInfo.RegionName, CryInspectedInfo.MethsName });

                            RowIndex = dtgv_marginCheck.Rows.GetLastRow(DataGridViewElementStates.None);
                            dtgv_marginCheck.Rows[RowIndex].Cells["col_marginCheckRegion"].Style.BackColor = CryInspectedInfo.RegionColor;
                            string data = "";
                            foreach (var item in CryInspectedInfo.DistanceErrorRation)
                            {
                                data += item.ToString("f3") + ",";
                            }
                            dtgv_marginCheck.Rows[RowIndex].Cells["col_MarginCheckRation"].Value = data;
                            data = "";
                            foreach (var item in CryInspectedInfo.LineAngle)
                            {
                                data += item.ToString("f3") + ",";
                            }
                            dtgv_marginCheck.Rows[RowIndex].Cells["col_MarginCheckAngle"].Value = data;
                        }
                    }
                }
            }
         

            #endregion
        }
        /// <summary>
        /// 要显示哪个区域的瑕疵
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void rbtn_regionSelect_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton radioButton = sender as RadioButton;
            if (radioButton.Checked==true)
            {
                if (globalInspectResult != null)
                {
                    //#region 单颗窗体变换不适用
                    //tbc_defectMeths.TabPages.Clear();
                    //tbc_defectMeths.SelectedIndex = -1;
                    //foreach (CryInspectMes item in globalInspectResult.CryInspectMes)
                    //{
                    //    foreach (DefectRegion defectRegion in item.defectRegions)//区域的瑕疵
                    //    {
                    //        if (defectRegion.Name == radioButton.Text)
                    //        {
                    //            curDefectRegion = defectRegion;
                    //            foreach (DefectMethInfo methDefect in defectRegion.methInspectInfos)//方法的瑕疵
                    //            {
                    //                TabPage tabPage = new TabPage(methDefect.Name);
                    //                tbc_defectMeths.TabPages.Add(tabPage);
                    //                TreeView tv_defect = new TreeView();
                    //                tabPage.Controls.Add(tv_defect);
                    //                tv_defect.CheckBoxes = true;
                    //                tv_defect.Dock = DockStyle.Fill;
                    //                tv_defect.AfterCheck += Tv_defect_AfterCheck;
                    //                foreach (DefectInfo defect in methDefect.defectInfos)
                    //                {
                    //                    TreeNode treeNode = new TreeNode(defect.Name);
                    //                    AddDefectNode(treeNode, defect);
                    //                    tv_defect.Nodes.Add(treeNode);
                    //                }
                    //            }
                    //            if (defectRegion.methInspectInfos.Count > 0)
                    //            {
                    //                curDefectMeth = defectRegion.methInspectInfos[0];
                    //            }

                    //        }
                    //    }

                    //}
                    //#endregion

                }
            }
        }
        private void Tv_defect_AfterCheck(object sender, TreeViewEventArgs e)
        {
            TreeView treeView = (TreeView)sender;
            TreeNode treeNode = e.Node;
          
            TreeNode parent_node = treeNode.Parent;
            DefectInfo defectInfo;
            if (parent_node == null)
            {
                ShowFirstDefectRegion(treeView, curDefectMeth);
            }
            else
            {
                FindDefectLoca(parent_node, out defectInfo);
                ShowDefectRegion(parent_node, defectInfo);
            }
           

        }
        private void ShowDefectRegion(TreeNode parent_node, DefectInfo defectInfo)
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
                    DefectInfo defect = defectInfo.subDefectInfos.Find(s => s.Name.Equals(parent_node.Nodes[i].Text));
                    if (defect.DefectRegion != null)
                    {
                        HTuple s = defect.DefectRegion.GetObjClass();
                        if (s.Length > 0 && s == "xld_cont")
                        {
                            HOperatorSet.CountObj(defect.DefectRegion, out num);
                            for (int a = 0; a < num; a++)
                            {
                                HOperatorSet.SelectObj(defect.DefectRegion, out selectRegion, a + 1);
                                hWindow_main.DispObj(selectRegion);
                            }
                        }
                        else
                        {
                            HOperatorSet.Union2(SelectDefectRegion, defect.DefectRegion, out SelectDefectRegion);
                        }
                      
                    }
                } 
            }
            hWindow_main.DispObj(SelectDefectRegion);
        }
        private void ShowFirstDefectRegion(TreeView parent_node, DefectMethInfo defectInfo)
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
                    DefectInfo defect = defectInfo.defectInfos.Find(s => s.Name.Equals(parent_node.Nodes[i].Text));
                    if (defect.DefectRegion != null)
                    {
                        HTuple s = defect.DefectRegion.GetObjClass();
                        if (s.Length > 0 && s == "xld_cont")
                        {
                            HOperatorSet.CountObj(defect.DefectRegion, out num);
                            for (int a = 0; a < num; a++)
                            {
                                HOperatorSet.SelectObj(defect.DefectRegion, out selectRegion, a + 1);
                                hWindow_main.DispObj(selectRegion);
                            }
                        }
                        else
                        {
                            HOperatorSet.Union2(SelectDefectRegion, defect.DefectRegion, out SelectDefectRegion);
                        }

                    }
                }
            }
            hWindow_main.DispObj(SelectDefectRegion);
        }
        private void FindDefectLoca(TreeNode parent_node,out DefectInfo defectInfo)
        {
            if (parent_node.Parent != null)
            {
                TreeNode upParentNode = parent_node.Parent;
                DefectInfo subdefectInfo;
                FindDefectLoca(upParentNode,out subdefectInfo);
                defectInfo = subdefectInfo.subDefectInfos.Find(s => s.Name.Equals(parent_node.Text));
            }
            else
            {
                defectInfo = curDefectMeth.defectInfos.Find(s => s.Name.Equals(parent_node.Text));
            }

        }
        private void AddDefectNode(TreeNode tn_defect,DefectInfo defectInfo)
        {
            if (defectInfo.subDefectInfos.Count>0)
            {
                foreach (DefectInfo item in defectInfo.subDefectInfos)
                {
                    TreeNode itemNode = new TreeNode(item.Name);
                    AddDefectNode(itemNode, item);
                    tn_defect.Nodes.Add(itemNode);
                }
            }

        }
        private void tbc_defectMeths_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tbc_defectMeths.SelectedTab != null)
            {
                curDefectMeth = curDefectRegion.methInspectInfos.Find(s => s.Name.Equals(tbc_defectMeths.SelectedTab.Text));
            }

        }
        /// <summary>
        /// 显示选择的瑕疵区域
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cbx_defectRegion_CheckedChanged(object sender, EventArgs e)
        {
            SelectDefectRegion.GenEmptyObj();
        
            HTuple num;
            HObject selectRegion=new HObject();
            selectRegion.GenEmptyObj();
            //hWindow_main.DispImage(dispImg);
            hWindow_main.ClearROI();

            CheckBox checkBox1 = (CheckBox)sender;
            TabPage tabPage = (TabPage)checkBox1.Parent;

            foreach (var item in tabPage.Controls)
            {
                CheckBox checkBox = (CheckBox)item;
                if (checkBox.Checked)
                {
                    foreach (DefectInfo defectRegion in curDefectMeth.defectInfos)
                    {
                        if (defectRegion.Name == checkBox.Text)
                        {
                            if (defectRegion.DefectRegion != null)
                            {
                                HTuple s = defectRegion.DefectRegion.GetObjClass();
                                if (s.Length > 0 && s == "xld_cont")
                                {
                                    HOperatorSet.CountObj(defectRegion.DefectRegion, out num);
                                    for (int i = 0; i < num; i++)
                                    {
                                        HOperatorSet.SelectObj(defectRegion.DefectRegion, out selectRegion, i + 1);
                                        hWindow_main.DispObj(selectRegion);
                                    }
                                }
                                else
                                {
                                    HOperatorSet.Union2(SelectDefectRegion, defectRegion.DefectRegion, out SelectDefectRegion);
                                }
                                break;
                            }
                           
                        }
                        foreach (DefectInfo subDefect in defectRegion.subDefectInfos)
                        {
                            if (subDefect.Name == checkBox.Text)
                            {
                                if (subDefect.DefectRegion!=null)
                                {
                                    HTuple s = subDefect.DefectRegion.GetObjClass();
                                    if (s.Length > 0 && s == "xld_cont")
                                    {
                                        HOperatorSet.CountObj(defectRegion.DefectRegion, out num);
                                        for (int i = 0; i < num; i++)
                                        {
                                            HOperatorSet.SelectObj(subDefect.DefectRegion, out selectRegion, i + 1);
                                            hWindow_main.DispObj(selectRegion);
                                        }
                                    }
                                    else
                                    {
                                        HOperatorSet.Union2(SelectDefectRegion, subDefect.DefectRegion, out SelectDefectRegion);
                                    }
                                    break;
                                }
                            }
                        }
                    }

                   
                }
            }
            hWindow_main.DispObj(SelectDefectRegion);
        }
        private void lbx_image_SelectedIndexChanged(object sender, EventArgs e)
        {
            //listview发现点击不同的Item后，事件执行2次 //第一次是取消当前Item选中状态，导致整个ListView的SelectedIndices变为0
            //第二次才将新选中的Item设置为选中状态，SelectedIndices变为1
            //如果不加listview.SelectedIndices.Count>0判断，将导致获取listview.Items[]索引超界的异常
            if (lbx_image.SelectedIndices != null && lbx_image.SelectedIndices.Count > 0)
            {
                string imgPath;

                //CurrentImagePath = imgPath;
                int index;
                index = lbx_image.SelectedIndex;
                dispImg = imgs[index];
                cbx_curInspectItems.SelectedIndex = -1;
                cbx_curInspectItems.SelectedIndex = index;
                //foreach (var item in globalInspectPlat.InspectItems)
                //{
                //    if (item.inspectItemParam.ImageIndex == lbx_image.SelectedIndex)
                //    {
                //        cbx_curInspectItems.SelectedIndex = -1;
                //        cbx_curInspectItems.SelectedItem = (object)item.InspectItemName;
                //        break;
                //    }
                //}


            }
        }
        /// <summary>
        /// 切换要显示的卡通图区域样式
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void rbtn_cartRegion_CheckedChanged_1(object sender, EventArgs e)
        {
            for (int i = 0; i < gbx_cartRegionShow.Controls.Count; i++)
            {
                if (((RadioButton)gbx_cartRegionShow.Controls[i]).Checked)
                {
                    rbtn_cartRegion_CheckedChanged(gbx_cartRegionShow.Controls[i], null);
                    break;
                }
            }
        }
        /// <summary>
        /// 计算瑕疵的相关数据
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btn_calDefectInfo_Click(object sender, EventArgs e)
        {
            List<DefectRegionData> defectRegionDatas = new List<DefectRegionData>();
            CartoonRegion inspectRegion;
            if (curDefectRegion!=null)
            {
                if (globalInspectItem != null)
                {
                    inspectRegion = globalInspectItem.GetRegionItem(curDefectRegion.Name);
                    if (inspectRegion != null)
                    {
                        HTuple area, row, col, num;
                        HOperatorSet.AreaCenter(SelectDefectRegion, out area, out row, out col);
                        defectRegionDatas.Add(new DefectRegionData("面积大小", area.I.ToString(), "Pixel"));
                        defectRegionDatas.Add(new DefectRegionData("面积比例", ((area / inspectRegion.regionParam.RegionStandArea) * 100).ToString(), "%"));
                        HOperatorSet.Connection(SelectDefectRegion, out SelectDefectRegion);
                        HOperatorSet.SelectShape(SelectDefectRegion, out SelectDefectRegion, "area", "and", 1, 9999999999999);
                        HOperatorSet.CountObj(SelectDefectRegion, out num);
                        defectRegionDatas.Add(new DefectRegionData("数目", num.I.ToString(), "个"));
                    }

                }

                dtgv_defectDataPreview.Rows.Clear();
                foreach (var item in defectRegionDatas)
                {
                    dtgv_defectDataPreview.Rows.Add(new object[] { item.TypeName, item.Value, item.Unit });
                }
            }
          

        }
        private void ckb_singModel_CheckedChanged(object sender, EventArgs e)
        {
            if (ckb_singModel.Checked)
            {
                hWindow_main.DrawModel = true;
                ShowImg1();
            }
            else
            {
                hWindow_main.DrawModel = false;
                hWindow_main.DispObj(CryRectangle);
            }
        }
        private void ckb_regionSetFill_CheckedChanged(object sender, EventArgs e)
        {
            if (ckb_regionSetFill.Checked)
            {
                HOperatorSet.SetDraw(hWindow_main.HalconWindow, "fill");
                hWindow_main.Repaint();
            }
            else
            {
                HOperatorSet.SetDraw(hWindow_main.HalconWindow, "margin");
                hWindow_main.Repaint();
            }
        }
        private void btn_clearROI_Click(object sender, EventArgs e)
        {
            hWindow_main.DispImage(dispImg);
        }
        private void btn_locaParam_Click(object sender, EventArgs e)
        {
            foreach (var item in globalInspectPlat.InspectItems)
            {
                if (item.inspectItemParam.UseToInspect)
                {
                    FormMatchParam formMatchParam = new FormMatchParam(item);
                    formMatchParam.ShowDialog();
                    break;
                }

            }
        }
        private void btn_showImgH_Click(object sender, EventArgs e)
        {
            try
            {
                HObject imgH, imgS, imgV;
                HOperatorSet.TransFromRgb(dispImgRed, dispImgGreen, dispImgBlue, out imgH, out imgS, out imgV, "hsv");
                hWindow_main.DispImage(imgH);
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
            HObject imgH, imgS, imgV;
            HOperatorSet.TransFromRgb(dispImgRed, dispImgGreen, dispImgBlue, out imgH, out imgS, out imgV, "hsv");
            hWindow_main.DispImage(imgS);
            //CurDispImg = imgS;
            imgH.Dispose();
            imgV.Dispose();
        }
        private void btn_showImgV_Click(object sender, EventArgs e)
        {
            HObject imgH, imgS, imgV;
            HOperatorSet.TransFromRgb(dispImgRed, dispImgGreen, dispImgBlue, out imgH, out imgS, out imgV, "hsv");
            hWindow_main.DispImage(imgV);
            //CurDispImg = imgV;
            imgH.Dispose();
            imgS.Dispose();
        }
        /// <summary>
        /// 显示所有的定位结果
        /// </summary>
        /// <param name="hv_ModelID"></param>模板ID
        /// <param name="hv_Color"></param>显示的颜色
        /// <param name="hv_Row"></param>定位到的行数据
        /// <param name="hv_Column"></param>定位到的列数据
        /// <param name="hv_Angle"></param>定位到的角度数据
        /// <param name="hv_ScaleR"></param>1
        /// <param name="hv_ScaleC"></param>1
        /// <param name="hv_Model"></param>0
        /// <param name="windHandle"></param>显示的窗体句柄
        public void dev_display_shape_matching_results(HTuple hv_ModelID, HTuple hv_Color,
                            List<double> hv_Row, List<double> hv_Column, List<double> hv_Angle, HTuple hv_ScaleR, HTuple hv_ScaleC,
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
                if (hv_Row != null && hv_Row.Count > 0)
                {
                    hv_NumMatches = new HTuple(hv_Row.Count());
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
                        hWindow_main.DispObj(ho_ModelContours, ViewWindow.iColor.red);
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
                                HOperatorSet.HomMat2dRotate(hv_HomMat2DScale, hv_Angle[hv_Match], 0, 0, out hv_HomMat2DRotate);
                                HOperatorSet.HomMat2dTranslate(hv_HomMat2DRotate, hv_Row[hv_Match], hv_Column[hv_Match], out hv_HomMat2DTranslate);
                                ho_ContoursAffinTrans.Dispose();
                                HOperatorSet.AffineTransContourXld(ho_ModelContours, out ho_ContoursAffinTrans,
                                    hv_HomMat2DTranslate);
                                HOperatorSet.SetLineWidth(hWindow_main.HalconWindow, 3);
                                hWindow_main.DispObj(ho_ContoursAffinTrans, ViewWindow.iColor.red);
                                HOperatorSet.SetLineWidth(hWindow_main.HalconWindow, 1);
                                //HOperatorSet.DispObj(ho_ContoursAffinTrans, windHandle);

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
        private void hWindow_main_SignalClick(object sender, HMouseEventArgs e)
        {
            ClickPoint.X = (int)e.Y;
            ClickPoint.Y = (int)e.X;

            SelectDefect(ClickPoint.X, ClickPoint.Y);

        }
        private void DefectDieInfo_Form_FormClosing(object sender, FormClosingEventArgs e)
        {


        }
        private void SelectDefect(double row, double col)
        {
            isEqual.Dispose();
            HOperatorSet.TestEqualRegion(SelectDefectRegion, emptyRegion, out isEqual);
            if (isEqual.Length > 0 && isEqual != 1)
            {
                HTuple count = new HTuple();
                HTuple isInside = new HTuple();

                HObject itemDefect;
                HObject selectDefect;

                HOperatorSet.GenEmptyObj(out itemDefect);
                HOperatorSet.GenEmptyObj(out selectDefect);

                itemDefect.Dispose();
                HOperatorSet.Connection(SelectDefectRegion, out itemDefect);

                count.Dispose();
                HOperatorSet.CountObj(itemDefect, out count);
                for (int i = 0; i < count; i++)
                {
                    selectDefect.Dispose();
                    HOperatorSet.SelectObj(itemDefect, out selectDefect, i + 1);
                    isInside.Dispose();
                    HOperatorSet.TestRegionPoint(selectDefect, row, col, out isInside);
                    if (isInside == 1)
                    {
                        ShowSelectDefectMes(selectDefect);

                    }
                }
            }
        }
        private void ShowSelectDefectMes(HObject DefectRegion)
        {
            HObject rec1;
       

            HOperatorSet.GenEmptyObj(out rec1);

            HTuple area = new HTuple(), row = new HTuple(), col = new HTuple();
            HTuple length1 = new HTuple(), length2 = new HTuple(), phi = new HTuple();
            HTuple imgWidth = new HTuple(), imgHeight = new HTuple();
            HTuple data = new HTuple();


            area.Dispose();row.Dispose();col.Dispose();
            HOperatorSet.AreaCenter(DefectRegion, out area, out row, out col);
            rec1.Dispose();
            HOperatorSet.ShapeTrans(DefectRegion, out rec1, "rectangle1");
            row.Dispose();col.Dispose(); phi.Dispose();length1.Dispose();length2.Dispose();
            HOperatorSet.SmallestRectangle2(rec1, out row, out col, out phi, out length1, out length2);

            int length = (Convert.ToInt32(nud_ImageLength.Value)) / 2;
            rec1.Dispose();
            HOperatorSet.GenRectangle1(out rec1, row - length, col - length, row + length, col + length);
            HOperatorSet.ReduceDomain(dispImg, rec1, out ItemDefectImage);
            HObject tran;
            HOperatorSet.CropDomain(ItemDefectImage, out tran);
            ItemDefectImage.Dispose();
            ItemDefectImage = tran;
            hw_defectForm.DispImage(ItemDefectImage);

            imgWidth.Dispose();imgHeight.Dispose();
            HOperatorSet.GetImageSize(ItemDefectImage, out imgWidth, out imgHeight);
            rec1.Dispose();
            HOperatorSet.GenRectangle2(out rec1, (imgWidth / 2), (imgHeight / 2), phi, length1+2, length2+2);
            hw_defectForm.DispObj(rec1);

            List<DefectRegionData> defectRegionDatas = new List<DefectRegionData>();
            data.Dispose();
            HOperatorSet.RegionFeatures(DefectRegion, "area", out data);
            double str = data;
            defectRegionDatas.Add(new DefectRegionData("面积大小", str.ToString(), "pixel"));
            data.Dispose();
            HOperatorSet.RegionFeatures(DefectRegion, "width", out data);
            str = data;
            defectRegionDatas.Add(new DefectRegionData("宽度", str.ToString(), "pixel"));
            data.Dispose();
            HOperatorSet.RegionFeatures(DefectRegion, "height", out data);
            str = data;
            defectRegionDatas.Add(new DefectRegionData("高度", str.ToString(), "pixel"));
            data.Dispose();
            HOperatorSet.RegionFeatures(DefectRegion, "anisometry", out data);
            str = data;
            defectRegionDatas.Add(new DefectRegionData("长宽比", str.ToString(), "pixel"));
            for (int i = 0; i < defectRegionDatas.Count; i++)
            {
                HOperatorSet.SetTposition(hw_defectForm.HalconWindow, 2 * i, 0);
                HOperatorSet.WriteString(hw_defectForm.HalconWindow, defectRegionDatas[i].TypeName + defectRegionDatas[i].Value + defectRegionDatas[i].Unit);
            }

            dtgv_defectDataPreview.Rows.Clear();
            foreach (var item in defectRegionDatas)
            {
                dtgv_defectDataPreview.Rows.Add(new object[] { item.TypeName, item.Value, item.Unit });
            }
        }

        private void btn_outImg_Click(object sender, EventArgs e)
        {
            HObject img;
            HOperatorSet.DumpWindowImage(out img, hw_defectForm.HalconWindow);
            if (!System.IO.Directory.Exists(txt_outPath.Text + "\\"))
            {
                System.IO.Directory.CreateDirectory(txt_outPath.Text + "\\");
            }
            HOperatorSet.WriteImage(img, "bmp", 0,txt_outPath.Text+"\\"+ DateTime.Now.ToString("yyyyMMddHHmmss") + ".bmp");
        }
    }
}
