using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using HalconDotNet;
using System.IO;
using System.Xml;
using System.Text.RegularExpressions;
using InspectionSystem;
using Inspection.Helper;
using PublicFuctionMeth;
using InspectionSystem.MatchMeths;

namespace InspectionSystem
{
    public partial class PlayBackTest : Form
    {
        public enum ShowCartoonRegionType
        {
            原始卡通区,
            缩放卡通区
        }
        public enum HFormShowResultType
        {
            定位信息,
            检测结果,
            卡通区域
        }

        #region 窗体构造
        public PlayBackTest(VisionInspectPlat inspectPlat)
        {
            InitializeComponent();

            globalInspectPlat = inspectPlat;
            Init();

        }
        public PlayBackTest(VisionInspectPlat inspectPlat, Action<int, int, int, int> updateCryDistance)
        {
            InitializeComponent();

            globalInspectPlat = inspectPlat;
            Init();
            A_UpdateCryDistance += updateCryDistance;
        }
        /// <summary>
        /// 用于从圆饼图点击晶粒时进行显示使用
        /// </summary>
        /// <param name="inspectPlat"></param>
        /// <param name="imgPaths"></param>
        /// <param name="AlginRow"></param>
        /// <param name="AlignCol"></param>
        public PlayBackTest(VisionInspectPlat inspectPlat, List<string> imgPaths, Action<int, int, int, int> updateCryDistance, double AlginRow = 0, double AlignCol = 0,bool instanceForm=false )
        {
            InitializeComponent();
            InstanceForm = instanceForm;
            globalInspectPlat = inspectPlat;
            Init();
            if (globalInspectPlat.isInitSuccessful)
            {
                foreach (var item in globalInspectPlat.InspectItems)
                {
                    if (item.inspectItemParam.UseToInspect)
                    {
                        cbx_curInspectItem.Items.Add(item.InspectItemName);
                    }
                }
                InspImage_Button.Enabled = true;
                Analyse_Button.Enabled = true;
                Inspection_Button.Enabled = true;
                Location_Button.Enabled = true;
            }
            else
            {
                InspImage_Button.Enabled = false;
                Analyse_Button.Enabled = false;
                Inspection_Button.Enabled = false;
                Location_Button.Enabled = false;
            }
            PicturePath.Clear();
            PictureName.Clear();
            foreach (var item in imgPaths)
            {
                FileInfo fi = new FileInfo(item);
                if (fi.Extension == ".bmp" || fi.Extension == ".hobj" || fi.Extension == ".raw")
                {
                    this.cbx_AllImage.Items.Add(fi.Name);
                    PicturePath.Add(fi.FullName);
                    PictureName.Add(fi.Name);

                }
            }

            //如果数量与检测项数量能对应，就将传入的图像进行分组，根据顺序
            List<string> imageGroup = new List<string>();
            int itemNum = globalInspectPlat.inspectPlatParam.InspectItemNum;

            foreach (var item in PictureName)
            {
                imageGroup.Add(item);
                if (imageGroup.Count == itemNum)
                {
                    ImageGroups.Add(imageGroup);
                    imageGroup = new List<string>();
                }
            }


            for (int i = 0; i < ImageGroups.Count; i++)
            {
                cbx_ImageGroups.Items.Add("组" + i.ToString());
            }

            cbx_curInspectItem.SelectedIndex = -1;


            //得到一个Die的外矩形框的中心的坐标，以此坐标去绘制矩形，排除模板轮廓的中心的影响
            HTuple hv_DieRectHomMat2D = new HTuple();
            HTuple hv_DieCenterX = new HTuple(), hv_DieCenterY = new HTuple();

            this.cbx_AllImage.SelectedIndex = 0;
            if (lbx_imagePath.Items.Count > 0)
            {
                lbx_imagePath.SelectedIndex = -1;
                lbx_imagePath.SelectedIndex = 0;
            }
            if (AlginRow != 0 || AlignCol != 0)
            {
                double row;
                double col;
                double angle;

                inspectPlat.GetMatchModelLoca(globalInspectItem.inspectItemParam.FollowMatchName, out row, out col, out angle);

                hv_DieRectHomMat2D.Dispose();
                HOperatorSet.VectorAngleToRigid(row, col, 0, AlginRow, AlignCol, 0, out hv_DieRectHomMat2D);
                hv_DieCenterX.Dispose(); hv_DieCenterY.Dispose();
                HOperatorSet.AffineTransPoint2d(hv_DieRectHomMat2D, inspectPlat.inspectPlatParam.CryImgHeight / 2, inspectPlat.inspectPlatParam.CryImgWidth / 2, out hv_DieCenterX, out hv_DieCenterY);
                HOperatorSet.GenRectangle2(out ho_MarkFrameRegion, hv_DieCenterX, hv_DieCenterY, 0, inspectPlat.inspectPlatParam.CryImgWidth / 2 + 10, inspectPlat.inspectPlatParam.CryImgHeight / 2 + 10);

                hWindow_main.DispObj(ho_MarkFrameRegion, ViewWindow.iColor.red);

            }
            hv_DieRectHomMat2D.Dispose();
            hv_DieCenterX.Dispose();
            hv_DieCenterY.Dispose();

            if (updateCryDistance!=null)
            {
                A_UpdateCryDistance += updateCryDistance;
            }
          
            ClearInspectPlatDataWhenCloseUI = true;
        }
        /// <summary>
        /// 用于从圆饼图点击晶粒时进行显示使用
        /// </summary>
        /// <param name="inspectPlat"></param>
        /// <param name="imgPaths"></param>
        /// <param name="AlginRow"></param>
        /// <param name="AlignCol"></param>
        public PlayBackTest(VisionInspectPlat inspectPlat, BindingList<ImageInfo> imageInfos, Action<int, int, int, int> updateCryDistance)
        {
            InitializeComponent();
            globalInspectPlat = inspectPlat;
            Init();
            if (globalInspectPlat.isInitSuccessful)
            {
                foreach (var item in globalInspectPlat.InspectItems)
                {
                    if (item.inspectItemParam.UseToInspect)
                    {
                        cbx_curInspectItem.Items.Add(item.InspectItemName);
                    }
                }
                InspImage_Button.Enabled = true;
                Analyse_Button.Enabled = true;
                Inspection_Button.Enabled = true;
                Location_Button.Enabled = true;
            }
            else
            {
                InspImage_Button.Enabled = false;
                Analyse_Button.Enabled = false;
                Inspection_Button.Enabled = false;
                Location_Button.Enabled = false;
            }
            PicturePath.Clear();
            PictureName.Clear();
            foreach (var item in imageInfos)
            {
                this.cbx_AllImage.Items.Add(item.Name);
                PicturePath.Add(item.FilePath);
                PictureName.Add(item.Name);
            }
            A_UpdateCryDistance += updateCryDistance;
            //如果数量与检测项数量能对应，就将传入的图像进行分组，根据顺序
            List<string> imageGroup = new List<string>();
            int itemNum = globalInspectPlat.inspectPlatParam.InspectItemNum;

            foreach (var item in PictureName)
            {
                imageGroup.Add(item);
                if (imageGroup.Count == itemNum)
                {
                    ImageGroups.Add(imageGroup);
                    imageGroup = new List<string>();
                }
            }


            for (int i = 0; i < ImageGroups.Count; i++)
            {
                cbx_ImageGroups.Items.Add("组" + i.ToString());
            }

            cbx_curInspectItem.SelectedIndex = -1;

            this.cbx_AllImage.SelectedIndex = 0;
            if (lbx_imagePath.Items.Count > 0)
            {
                lbx_imagePath.SelectedIndex = -1;
                lbx_imagePath.SelectedIndex = 0;
            }


            ClearInspectPlatDataWhenCloseUI = true;
        }




        #endregion

        #region 变量
        bool InstanceForm = false;

        FormCryResultShow CryResultShow;

        VisionInspectPlat globalInspectPlat;
        VisionInspectItem globalInspectItem;

        FormCryDefectShow mFormCryDefectShow;
        /// <summary>
        /// 全局单图检测结果
        /// </summary>
        InspectResult globalInspectResult = new InspectResult();

        CryInspectPoint SelectCryInspectPoint = new CryInspectPoint();

        /// <summary>
        /// 全局匹配结果
        /// </summary>
        MatchMeths.MatchResultCol globalMatchResultCol = new MatchMeths.MatchResultCol();
        /// <summary>
        /// 保存各个检测项的检测结果
        /// </summary>
        List<InspectResult> globalInspectResults = new List<InspectResult>();

        private HTuple hv_StartFovTime = 0;
        private HTuple hv_EndFovTime = 0;
        private HTuple hv_SecondsFOV = 0;

        /// <summary>
        /// 窗体显示的图像
        /// </summary>
        HObject ho_DispImage = new HObject();
        HObject ho_DispImgChannel = new HObject();


        HObject ho_ImgRed = new HObject();
        HObject ho_ImgGreen = new HObject();
        HObject ho_ImgBlue = new HObject();
        HObject ho_ImgGray = new HObject();

        /// <summary>
        /// 传入晶粒的坐标，对晶粒做一定的标识
        /// </summary>
        private HObject ho_MarkFrameRegion = new HObject();
        /// <summary>
        /// 将检出的所有NG晶粒都标记出来
        /// </summary>
        private HObject ho_ALLNGDieRectangle = new HObject();

        /// <summary>
        /// 鼠标选中的晶粒的矩形边界
        /// </summary>
        private HObject ho_DieRectangle = new HObject();


        /// <summary>
        /// 显示卡通图是时显示原来的卡通图大小，还是缩放过后的大小
        /// </summary>
        private ShowCartoonRegionType globaShowRegionType = ShowCartoonRegionType.原始卡通区;

        /// <summary>
        /// 主窗体显示区域数据时显示哪部分
        /// </summary>
        private HFormShowResultType FormShowResultType = HFormShowResultType.检测结果;

        /// <summary>
        /// 晶粒的原始宽
        /// </summary>
        private static HTuple DieWidth = 0;
        /// <summary>
        /// 晶粒的原始长
        /// </summary>
        private static HTuple DieHeight = 0;

        /// <summary>
        /// 鼠标点击窗体控件时的坐标
        /// </summary>
        private Point clickPos;

        /// <summary>    
        /// 显示数据的对象
        /// </summary>
        private HalconWindowHelper mhalconWindowHelper = new HalconWindowHelper();

        /// <summary>
        /// 拖入到窗体的图像文件路径都保存在这里
        /// </summary>
        private List<string> PicturePath = new List<string>();
        /// <summary>
        /// 拖入到窗体的图像名称都保存在这里，与上面对应一致
        /// </summary>
        private List<string> PictureName = new List<string>();

        /// <summary>
        /// 将拖入的文件根据检测项数量进行分组。
        /// </summary>
        private List<List<string>> ImageGroups = new List<List<string>>();

        private string CurrentImagePath = null;
        private int CurrentImageIndex = -1;

        /// <summary>
        /// 生成窗体时，传入对应图像的路径，提高窗体的出现速度
        /// </summary>
        private List<String> ImageFilePathList = new List<String>();

        /// <summary>
        /// 选择的显示具体信息的晶粒的定位下标
        /// </summary>
        private int iSelectedDieIndex = -1;


        /// <summary>
        /// 要展示的图像集合
        /// </summary>
        public List<HObject> DispImages = new List<HObject>();

        /// <summary>
        /// 更新晶粒间距,宽高数据
        /// </summary>
        public Action<int, int, int, int> A_UpdateCryDistance;

        /// <summary>
        /// 外部传进来的检测台参数制定是否需要进行释放
        /// </summary>
        public bool ClearInspectPlatDataWhenCloseUI { get; set; } = false;
        #endregion

        #region 窗体事件
        private void InspImage_Button_Click(object sender, EventArgs e)
        {
            try
            {
                if (globalInspectItem != null)
                {
                    FormItemsInspectParamSet formItemsInspectParamSet = new FormItemsInspectParamSet(globalInspectItem, globalInspectPlat);
                    formItemsInspectParamSet.ShowDialog();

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

        private void Inspection_Button_Click(object sender, EventArgs e)
        {
            try
            {
                FormShowResultType = HFormShowResultType.检测结果;
                ho_DieRectangle.Dispose();
                ho_DieRectangle.GenEmptyObj();
                ho_MarkFrameRegion.Dispose();
                ho_ALLNGDieRectangle.Dispose();
                ho_ALLNGDieRectangle.GenEmptyObj();
                ho_MarkFrameRegion.GenEmptyObj();

                if (InitInspectPara())
                {
                    foreach (InspectResult item in globalInspectResults)
                    {
                        item.DisposeData();
                    }

                    globalInspectResult = new InspectResult();
                    if (globalMatchResultCol != null)
                    {
                        globalMatchResultCol.DisposeData();
                    }
                    globalMatchResultCol = new MatchMeths.MatchResultCol();

                    globalInspectResults = new List<InspectResult>();
                    hv_StartFovTime.Dispose();
                    HOperatorSet.CountSeconds(out hv_StartFovTime);
                    //进行检测

                    InspectRunStatus status = globalInspectPlat.StartManualInspect(DispImages, out globalMatchResultCol, out globalInspectResults);
                 
                    if (status != InspectRunStatus.检测正常)
                    {
                        MessageBox.Show(status.ToString());
                        return;
                    }
                    hv_EndFovTime.Dispose();
                    HOperatorSet.CountSeconds(out hv_EndFovTime);
                    hv_SecondsFOV.Dispose();
                    hv_SecondsFOV = hv_EndFovTime - hv_StartFovTime;
                    Time_Label.Text = "耗时：" + String.Format("{0:F3}", hv_SecondsFOV.D) + "S";


                    //根据当前界面选择的检测项添加检测项
                    for (int i = 0; i < globalInspectResults.Count; i++)
                    {
                        if (globalInspectItem.InspectItemName == globalInspectResults[i].InspectItemName)
                        {
                            globalInspectResult = globalInspectResults[i];
                            break;
                        }
                    }
                    UpdateListBox_Chips(globalInspectResult);

                    if (globalInspectItem != null)
                    {
                        if (globalInspectResult != null)
                        {

                            if (globalInspectResult.CryInspectMes.Count > 0)
                            {
                                GenResultNGMarkRegion(ref globalInspectResult);
                            }

                            ShowAllInspectRegionMes();
                        }
                    }

                }
            }
            catch (SystemException ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        /// <summary>
        /// 显示图像的定位信息
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Location_Button_Click(object sender, EventArgs e)
        {
            try
            {
                FormShowResultType = HFormShowResultType.定位信息;

                ho_MarkFrameRegion.Dispose();
                HOperatorSet.GenEmptyObj(out ho_MarkFrameRegion);
                ho_ALLNGDieRectangle.Dispose();
                HOperatorSet.GenEmptyObj(out ho_ALLNGDieRectangle);

                HTuple num = 1;
                if (globalInspectItem == null)
                {
                    MessageBox.Show("请选择检测项");
                    return;
                }

                if (num > 0)
                {
                    if (InitInspectPara())
                    {
                        globalMatchResultCol.DisposeData();
                        globalMatchResultCol = new MatchResultCol();

                        HObject dealImage;
                        string mes;
                        if (globalInspectPlat.GetMatchDealImage(DispImages,globalInspectItem.inspectItemParam.FollowMatchName, out dealImage, out mes))
                        {
                            hWindow_main.DispImage(dealImage);
                        }  

                        string matchMes;
                        if (cbx_matchResultType.SelectedIndex != -1)
                        {
                            globalInspectPlat.StartMatch(DispImages, out globalMatchResultCol, out matchMes, cbx_matchResultType.SelectedItem.ToString());
                        }
                        else
                        {
                            globalInspectPlat.StartMatch(DispImages, out globalMatchResultCol, out matchMes);
                        }

                        string time = "";
                        foreach (var item in globalMatchResultCol.MatchResults)
                        {
                            foreach (var ti in item.StageTime)
                            {
                                time += (ti + "-");
                            }
                         
                        }

                        Time_Label.Text = time;
                   
                        HObject modelRegion;
                        HOperatorSet.GenEmptyObj(out modelRegion);
                        HObject cryRegion;
                        HOperatorSet.GenEmptyObj(out cryRegion);
                        HTuple mat2d = new HTuple(), tranMat2d = new HTuple(), classType = new HTuple();
                      
                        CryMatchPoint cryMatchPoint;
                        int color;
                        hWindow_main.ClearROI();
                        foreach (CryInspectPoint item in globalMatchResultCol.CryInspectPoints)
                        {
                            cryMatchPoint = item.GetSelectMatchData(globalInspectItem.inspectItemParam.FollowMatchName);
                            mat2d.Dispose();
                            HOperatorSet.HomMat2dIdentity(out mat2d);
                            tranMat2d.Dispose();
                            HOperatorSet.HomMat2dRotate(mat2d, cryMatchPoint.Angle, 0, 0, out tranMat2d);
                            mat2d.Dispose();
                            HOperatorSet.HomMat2dTranslate(tranMat2d, cryMatchPoint.Row, cryMatchPoint.Col, out mat2d);
                            modelRegion.Dispose();
                            modelRegion = globalInspectPlat.GetMatchShapeModelContour(cryMatchPoint.Name,out color);
                            classType.Dispose();
                            HOperatorSet.GetObjClass(modelRegion, out classType);

                            if (classType == "region")
                            {
                                cryRegion.Dispose();
                                HOperatorSet.AffineTransRegion(modelRegion, out cryRegion, mat2d, "nearest_neighbor");
                            }
                            else
                            {
                                cryRegion.Dispose();
                                HOperatorSet.AffineTransContourXld(modelRegion, out cryRegion, mat2d);
                            }
                            hWindow_main.DispObj(cryRegion, Color.FromArgb(color));
                            //hWindow_main.DispText(cryMatchPoint.Name, "image", "red", cryMatchPoint.Row, cryMatchPoint.Col, 10, "sans", "true", "false");
                          
                        }
              
                        HOperatorSet.WriteString(hWindow_main.HalconWindow, matchMes);
                        HObject mathchArea;
                        globalInspectPlat.ShowMatchArea(DispImages, globalInspectItem.inspectItemParam.FollowMatchName, out mathchArea);
                        hWindow_main.DispObj(mathchArea, Color.Green);
                        HObject searchRegion;
                        globalInspectPlat.ShowMatchSearchArea(globalInspectItem.inspectItemParam.FollowMatchName,out searchRegion);
                        hWindow_main.DispObj(searchRegion, Color.Blue);
                        mathchArea.Dispose();
                        searchRegion.Dispose();

                        modelRegion.Dispose();
                        cryRegion.Dispose();
                        mat2d.Dispose();
                        tranMat2d.Dispose();
                        classType.Dispose();
                    }
                }

                num.Dispose();
            }
            catch (SystemException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        /// <summary>
        /// 切换上一张图像,只在拖入图像显示模式下可以使用，在点击Map图生成的窗体中，不能使用
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Front_Button_Click(object sender, EventArgs e)
        {
            try
            {
                if (PicturePath.Count <= 0) return;
                else if (cbx_ImageGroups.SelectedIndex == 0)
                {
                    cbx_ImageGroups.SelectedIndex = cbx_ImageGroups.Items.Count - 1;
                }
                else
                {
                    cbx_ImageGroups.SelectedIndex--;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        /// <summary>
        /// 切换下一张图像，只在拖入图像显示模式下可以使用，在点击Map图生成的窗体中，不能使用
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Next_Button_Click(object sender, EventArgs e)
        {
            try
            {
                if (PicturePath.Count <= 0) return;
                else if (cbx_ImageGroups.SelectedIndex == cbx_ImageGroups.Items.Count - 1)
                {
                    cbx_ImageGroups.SelectedIndex = 0;
                }
                else
                {
                    cbx_ImageGroups.SelectedIndex++;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Test_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                if (InstanceForm && e.CloseReason == CloseReason.UserClosing)
                {
                    e.Cancel = true;
                    this.Hide();
                    return;
                }
              

                hv_StartFovTime.Dispose();
                hv_EndFovTime.Dispose();
                hv_SecondsFOV.Dispose();

                DieWidth.Dispose();
                DieHeight.Dispose();
                ho_MarkFrameRegion.Dispose();

                ImageFilePathList.Clear();

                if (ho_DispImage != null)
                {
                    ho_DispImage.Dispose();
                }

                foreach (HObject item in DispImages)
                {
                    item.Dispose();
                }

                ho_ImgRed.Dispose();
                ho_ImgGreen.Dispose();
                ho_ImgBlue.Dispose();
                ho_ImgGray.Dispose();

                A_UpdateCryDistance = null;

                if (ClearInspectPlatDataWhenCloseUI)
                {
                    globalInspectPlat.DisposeData();
                }

                foreach (var item in globalInspectResults)
                {
                    item.DisposeData();
                }
                globalMatchResultCol.DisposeData();

                CryResultShow.Dispose();

           

            }
            catch (SystemException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ImageSelect_ComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                //不允许拖入图像，即生成窗体时，就需要传入图像和配置文件的路径

                string filepath = PicturePath[cbx_AllImage.SelectedIndex];
                filepath = filepath.Substring(filepath.LastIndexOf('\\') + 1);

                CurrentImageIndex = cbx_AllImage.SelectedIndex;

                List<string> imageGroup = new List<string>();
                for (int i = 0; i < ImageGroups.Count; i++)
                {
                    imageGroup = ImageGroups[i];
                    for (int b = 0; b < imageGroup.Count; b++)
                    {
                        if (filepath == imageGroup[b])
                        {
                            if (cbx_ImageGroups.SelectedIndex != i)
                            {
                                cbx_ImageGroups.SelectedIndex = i;
                            }

                        }
                    }
                }



            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        //private void AlignCoordination_ToolStripMenuItem_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        AlignCoordinationForm AlF = new AlignCoordinationForm(globalInspectPlat);
        //        AlF.ShowDialog();
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.Message);
        //    }
        //}


        /// <summary>
        /// 显示排序之后的行值
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ShowLocationCoordinationInfo_ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                string matchMes;
                globalMatchResultCol.DisposeData();
                globalMatchResultCol = new MatchResultCol();
                globalInspectPlat.StartMatch(DispImages, out globalMatchResultCol, out matchMes);
                if (globalInspectItem!=null)
                {
                    hWindow_main.ClearROI();
                    for (int i = 0; i < globalMatchResultCol.CryInspectPoints.Count; i++)
                    {
                        CryMatchPoint cryMatchPoint = globalMatchResultCol.CryInspectPoints[i].GetSelectMatchData(globalInspectItem.inspectItemParam.FollowMatchName);
                        //mhalconWindowHelper.disp_message(hWindow_main.HalconWindow, "Name:" + cryMatchPoint.Name + "Score:" + cryMatchPoint.Score, "image", cryMatchPoint.Row, cryMatchPoint.Col, "red", "true");
                        hWindow_main.DispText("MatchName:" + cryMatchPoint.Name + "||Score:" + cryMatchPoint.Score, "image", "red", cryMatchPoint.Row, cryMatchPoint.Col, 10, "mono", "true", "false",true);
                             //hWindow_main.DispText(cryMatchPoint.Name, "image", "red", cryMatchPoint.Row, cryMatchPoint.Col, 3, "mono", "true", "false");
                    }
                }
               
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.TargetSite + ex.Message + ex.StackTrace);
            }
        }



        /// <summary>
        /// 显示排序之后的行值
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void VariationMes_ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (iSelectedDieIndex != -1 && globalInspectResult != null && globalInspectResult.CryInspectMes.Count > 0)
                {
                    FormGoldenResultShow form = new FormGoldenResultShow(DispImages, globalInspectPlat, globalInspectResult.CryInspectMes[iSelectedDieIndex]);
                    form.Show();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.TargetSite + ex.Message + ex.StackTrace);
            }
        }
        private void PlayBackTest_Load(object sender, EventArgs e)
        {
            HOperatorSet.SetSystem("clip_region", "false");
            if (globalInspectPlat.isInitSuccessful)
            {
                foreach (var item in globalInspectPlat.InspectItems)
                {
                    if (item.inspectItemParam.UseToInspect)
                    {
                        cbx_curInspectItem.Items.Add(item.InspectItemName);
                    }
                }
                InspImage_Button.Enabled = true;
                Analyse_Button.Enabled = true;
                Inspection_Button.Enabled = true;
                Location_Button.Enabled = true;
            }
            else
            {
                InspImage_Button.Enabled = false;
                Analyse_Button.Enabled = false;
                Inspection_Button.Enabled = false;
                Location_Button.Enabled = false;
            }
        }

        private void btn_locaParam_Click(object sender, EventArgs e)
        {
            FormMatchParam formMatchParam = new FormMatchParam(globalInspectPlat.globalMatchMeths);
            formMatchParam.ShowDialog();
        }




        private void cbx_setRegionFill_CheckedChanged(object sender, EventArgs e)
        {
            if (cbx_setRegionFill.Checked)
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

        private void btn_showTime_Click(object sender, EventArgs e)
        {
            if (globalInspectResults != null)
            {
                FormShowTime formShowTime = new FormShowTime(globalInspectResults);
                formShowTime.Show();
            }
        }

        private void PlayBackTest_FormClosed(object sender, FormClosedEventArgs e)
        {

            this.Dispose();
        }
        private void Btn_getCryDistance_Click(object sender, EventArgs e)
        {
            if (globalMatchResultCol != null && globalInspectItem != null)
            {
                List<DataStructureBase.ChipInfoBase> listData = new List<DataStructureBase.ChipInfoBase>();
                CryMatchPoint cryMatchPoint;
                for (int i = 0; i < globalMatchResultCol.CryInspectPoints.Count; i++)
                {
                    cryMatchPoint = globalMatchResultCol.CryInspectPoints[i].GetSelectMatchData(globalInspectItem.inspectItemParam.FollowMatchName);
                    DataStructureBase.ChipInfoBase chipInfoBase = new DataStructureBase.ChipInfoBase(Convert.ToInt32(cryMatchPoint.Row), Convert.ToInt32(cryMatchPoint.Col));
                    chipInfoBase.m_col_Image = Convert.ToInt32(cryMatchPoint.Col);
                    chipInfoBase.m_row_Image = Convert.ToInt32(cryMatchPoint.Row);
                    listData.Add(chipInfoBase);

                }

                int colDistance = OrderNS.CalcDis.GetColDisImgPos(listData, globalInspectItem.inspectItemParam.CartImageWidth / 2);
                int rowDistance = OrderNS.CalcDis.GetRowDisImgPos(listData, globalInspectItem.inspectItemParam.CartImageHeight / 2);
                MessageBox.Show("计算出的行列间距为:R_" + rowDistance + "||C_" + colDistance + "||若差异过大请换较为完成的图像进行计算!!");

                if (A_UpdateCryDistance != null)
                {
                    A_UpdateCryDistance(globalInspectItem.inspectItemParam.CartImageWidth, globalInspectItem.inspectItemParam.CartImageHeight, rowDistance, colDistance);
                }
                else
                {
                    MessageBox.Show("请从出主程序进行更新");
                }

            }
        }
        private void ListBox_Chips_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (listBox_Chips.SelectedIndex != -1)
                {
                    int index = listBox_Chips.SelectedIndex;
                    string chip = (string)listBox_Chips.Items[index];
                    if (chip != null)
                    {
                        string text = chip;
                        string[] splitText = text.Split(',');
                        if (splitText.Length > 2)
                        {
                            //int chipsIndex = Convert.ToInt32(splitText[0]);
                            int row = Convert.ToInt32(splitText[1]);
                            int col = Convert.ToInt32(splitText[2]);
                            ShowDetectMesFromPoint(row, col);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private void btn_variationModelConfig_Click(object sender, EventArgs e)
        {
            FormGoldenDie form = new FormGoldenDie(globalInspectPlat,DispImages);
            form.Show();
        }

        private void hWindow_main_DragDrop(object sender, DragEventArgs e)
        {
            try
            {
                if (e.Data.GetDataPresent(DataFormats.FileDrop))
                {
                    string[] strs = (string[])e.Data.GetData(DataFormats.FileDrop);

                    if (PicturePath != null)
                    {
                        PicturePath.Clear();
                        ImageGroups.Clear();
                        PictureName.Clear();
                        PicturePath.Clear();
                        this.cbx_AllImage.Items.Clear();
                        cbx_ImageGroups.Items.Clear();
                        cbx_AllImage.Text = "";
                    }

                    if (strs.Length > 0)
                    {
                        SelectPic(strs[0]);

                        //判断总图像的数量和当前配置文件中的数量关系
                        if (!CheckImgNum(PicturePath))
                        {
                            PicturePath.Clear();
                            this.cbx_AllImage.Items.Clear();
                            cbx_ImageGroups.Items.Clear();
                            cbx_AllImage.Text = "";
                            HObject ho_EmptyImg = null;
                            HOperatorSet.GenEmptyObj(out ho_EmptyImg);
                            HOperatorSet.GenImageConst(out ho_EmptyImg, "byte", 128, 128);
                            ho_DispImage = ho_EmptyImg;
                            hWindow_main.DispImage(ho_DispImage);
                            return;
                        }

                        //如果数量与检测项数量能对应，就将传入的图像进行分组，根据顺序
                        List<string> imageGroup = new List<string>();
                        int itemNum = globalInspectPlat.inspectPlatParam.InspectItemNum;

                        foreach (var item in PictureName)
                        {
                            imageGroup.Add(item);
                            if (imageGroup.Count == itemNum)
                            {
                                ImageGroups.Add(imageGroup);
                                imageGroup = new List<string>();
                            }
                        }


                        for (int i = 0; i < ImageGroups.Count; i++)
                        {
                            cbx_ImageGroups.Items.Add("组" + i.ToString());
                        }

                        if (ho_DispImage != null) ho_DispImage.Dispose();
                        string buf = strs[0].Substring(strs[0].LastIndexOf('.'));
                        if (buf == ".raw")
                        {
                            //读图
                            byte[] bytes = null;
                            int nLength = 0;
                            string errMsg = string.Empty;
                            if (!ImageConvertCenter.ImageConvertHelper.Instance.ReadBytes(ref bytes, ref nLength, strs[0], out errMsg))
                            {
                                MessageBox.Show(errMsg);
                                return;
                            }

                            ho_DispImage.Dispose();
                            int index = globalInspectPlat.InspectItems.First().inspectItemParam.SubInspectItem ? 1 : 0;
                            int ImgWidth = ImageConvertCenter.ImageConvertHelper.Instance.GetParam(index).ImgWidth;
                            int ImgHeight = ImageConvertCenter.ImageConvertHelper.Instance.GetParam(index).ImgHeight;
                            if (!ImageConvertCenter.ImageConvertHelper.Instance.CameraImageConvert(index, bytes, ImgWidth, ImgHeight, out ho_DispImage, out errMsg))
                            {
                                MessageBox.Show(errMsg);
                                return;
                            }
                        }
                        else if (buf == ".bmp" || buf == ".hobj")
                        {
                            HOperatorSet.ReadImage(out ho_DispImage, strs[0]);
                        }

                        hWindow_main.DispImage(ho_DispImage);
                        cbx_curInspectItem.SelectedIndex = -1;
                        this.cbx_AllImage.SelectedIndex = 0;

                    }
                }
            }
            catch (SystemException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        #endregion

        #region 存晶粒图方法
        /// <summary>
        /// 显示排序之后的行值
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SaveDieImage_ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (SelectCryInspectPoint!=null && globalInspectItem != null)
                {

                    CryMatchPoint cryMatchPoint = SelectCryInspectPoint.GetSelectMatchData(globalInspectItem.inspectItemParam.FollowMatchName);
                    if (cryMatchPoint!=null)
                    {
                        HObject dieImage = new HObject();
                        dieImage.Dispose();
                        HOperatorSet.AffineTransImageSize(ho_DispImage, out dieImage, cryMatchPoint.Homat2D, "constant", globalInspectItem.inspectItemParam.CartImageWidth, globalInspectItem.inspectItemParam.CartImageHeight);
                        if (!Directory.Exists(txt_dieImagePath.Text.Trim()))
                        {
                            Directory.CreateDirectory(txt_dieImagePath.Text.Trim());
                        }
                        HOperatorSet.WriteImage(dieImage, "bmp", 0, txt_dieImagePath.Text.Trim() + "\\" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".bmp");
                        dieImage.Dispose();
                    }
                    else
                    {
                        MessageBox.Show("未找到晶粒该定位模板数据");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.TargetSite + ex.Message + ex.StackTrace);
            }
        }
        /// <summary>
        /// 显示排序之后的行值
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SaveAllDieImage_ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (globalMatchResultCol != null)
                {
                    if (DialogResult.Yes == MessageBox.Show("是否保存所有单颗晶粒的图像？？？", "tips", MessageBoxButtons.YesNo))
                    {

                        HObject dieImage = new HObject();
                        for (int i = 0; i < globalMatchResultCol.CryInspectPoints.Count; i++)
                        {
                            CryMatchPoint cryMatchPoint = globalMatchResultCol.CryInspectPoints[i].GetSelectMatchData(globalInspectItem.inspectItemParam.FollowMatchName);
                            if (cryMatchPoint != null)
                            {
                                dieImage.Dispose();
                                HOperatorSet.AffineTransImageSize(ho_DispImage, out dieImage, cryMatchPoint.Homat2D, "constant", globalInspectItem.inspectItemParam.CartImageWidth, globalInspectItem.inspectItemParam.CartImageHeight);

                                if (!Directory.Exists(txt_dieImagePath.Text.Trim()))
                                {
                                    Directory.CreateDirectory(txt_dieImagePath.Text.Trim());
                                }
                                HOperatorSet.WriteImage(dieImage, "bmp", 0, txt_dieImagePath.Text.Trim() + "\\" + DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + i + ".bmp");
                            }
                        }
                        dieImage.Dispose();
                        MessageBox.Show("保存完成");

                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.TargetSite + ex.Message + ex.StackTrace);
            }
        }
        private void tsmi_saveDieTypeCardImage_Click(object sender, EventArgs e)
        {
            try
            {
                if (SelectCryInspectPoint!=null && globalInspectItem != null)
                {

                    ToolStripMenuItem ts = (ToolStripMenuItem)sender;

                    HObject affineImage = new HObject();
                    HObject dieImage = new HObject();
                    CryMatchPoint cryMatchPoint = SelectCryInspectPoint.GetSelectMatchData(globalInspectItem.inspectItemParam.FollowMatchName);
                    if (cryMatchPoint != null)
                    {
                        affineImage.Dispose();
                        HOperatorSet.AffineTransImageSize(ho_DispImage, out affineImage, cryMatchPoint.Homat2D, "constant", globalInspectItem.inspectItemParam.CartImageWidth, globalInspectItem.inspectItemParam.CartImageHeight);

                        VisionInspectDieType dieType = globalInspectItem.GetInspectDieType(ts.Text);
                        foreach (VisionInspectDie die in dieType.Dies)
                        {

                            dieImage.Dispose();
                            HOperatorSet.ReduceDomain(affineImage, die.DieArea, out dieImage);

                            HObject tran;
                            HOperatorSet.CropDomain(dieImage, out tran);
                            dieImage.Dispose();
                            dieImage = tran;
                            if (!Directory.Exists(txt_dieImagePath.Text.Trim()))
                            {
                                Directory.CreateDirectory(txt_dieImagePath.Text.Trim());
                            }
                            HOperatorSet.WriteImage(dieImage, "bmp", 0, txt_dieImagePath.Text.Trim() + "\\" + DateTime.Now.ToString("yyyyMMddHHmmss") + die.DieName + ".bmp");
                        }
                        dieImage.Dispose();
                        affineImage.Dispose();
                        dieImage.Dispose();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.TargetSite + ex.Message + ex.StackTrace);
            }
        }
        private void tsmi_saveDieCardImage_Click(object sender, EventArgs e)
        {
            try
            {
                if (SelectCryInspectPoint != null && globalInspectItem != null)
                {
             
                    ToolStripMenuItem ts = (ToolStripMenuItem)sender;
                    ToolStripMenuItem dieTypeTS = (ToolStripMenuItem)ts.OwnerItem;

                    VisionInspectDieType dieType = globalInspectItem.GetInspectDieType(dieTypeTS.Text);
                    if (dieType != null)
                    {
                        VisionInspectDie die = dieType.GetDie(ts.Text);
                        if (die != null)
                        {
                            HObject affineImage = new HObject();
                            HObject dieImage = new HObject();
                            CryMatchPoint cryMatchPoint = SelectCryInspectPoint.GetSelectMatchData(globalInspectItem.inspectItemParam.FollowMatchName);
                            if (cryMatchPoint != null)
                            {
                                affineImage.Dispose();
                                HOperatorSet.AffineTransImageSize(ho_DispImage, out affineImage, cryMatchPoint.Homat2D, "constant", globalInspectItem.inspectItemParam.CartImageWidth, globalInspectItem.inspectItemParam.CartImageHeight);


                                dieImage.Dispose();
                                HOperatorSet.ReduceDomain(affineImage, die.DieArea, out dieImage);

                                HObject tran;
                                HOperatorSet.CropDomain(dieImage, out tran);
                                dieImage.Dispose();
                                dieImage = tran;
                                if (!Directory.Exists(txt_dieImagePath.Text.Trim()))
                                {
                                    Directory.CreateDirectory(txt_dieImagePath.Text.Trim());
                                }
                                HOperatorSet.WriteImage(dieImage, "bmp", 0, txt_dieImagePath.Text.Trim() + "\\" + DateTime.Now.ToString("yyyyMMddHHmmss") + die.DieName + ".bmp");

                                dieImage.Dispose();
                                affineImage.Dispose();
                                dieImage.Dispose();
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
        private void tsmi_saveRegionCardImage_Click(object sender, EventArgs e)
        {
            try
            {
                if (SelectCryInspectPoint!=null && globalInspectItem != null )
                {
                    CartoonRegion region = null;
                    ToolStripMenuItem regionTS = (ToolStripMenuItem)sender;
                    if (globalInspectPlat.inspectPlatParam.MuiltDie)
                    {
                        
                        ToolStripMenuItem dieTS = (ToolStripMenuItem)regionTS.OwnerItem;
                        ToolStripMenuItem dieTypeTS = (ToolStripMenuItem)dieTS.OwnerItem;

                        VisionInspectDieType dieType = globalInspectItem.GetInspectDieType(dieTypeTS.Text);
                        if (dieType != null)
                        {
                            VisionInspectDie die = dieType.GetDie(dieTS.Text);
                            if (die != null)
                            {
                                 region = die.GetRegionItem(regionTS.Text);
                            }
                        }
                    }
                    else
                    {
                        region = globalInspectItem.dieTypes[0].Dies[0].GetRegionItem(regionTS.Text);
                    }
                    if (region != null)
                    {

                        HObject affineImage = new HObject();
                        HObject dieImage = new HObject();
                        CryMatchPoint cryMatchPoint = SelectCryInspectPoint.GetSelectMatchData(globalInspectItem.inspectItemParam.FollowMatchName);
                        if (cryMatchPoint != null)
                        {
                            affineImage.Dispose();
                            HOperatorSet.AffineTransImageSize(ho_DispImage, out affineImage, cryMatchPoint.Homat2D, "constant", globalInspectItem.inspectItemParam.CartImageWidth, globalInspectItem.inspectItemParam.CartImageHeight);


                            dieImage.Dispose();
                            HOperatorSet.ReduceDomain(affineImage, region.CartRegion, out dieImage);

                            HObject tran;
                            HOperatorSet.CropDomain(dieImage, out tran);
                            dieImage.Dispose();
                            dieImage = tran;
                            if (!Directory.Exists(txt_dieImagePath.Text.Trim()))
                            {
                                Directory.CreateDirectory(txt_dieImagePath.Text.Trim());
                            }
                            HOperatorSet.WriteImage(dieImage, "bmp", 0, txt_dieImagePath.Text.Trim() + "\\" + DateTime.Now.ToString("yyyyMMddHHmmss") + region.RegionName + ".bmp");

                            dieImage.Dispose();
                            affineImage.Dispose();
                            dieImage.Dispose();
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.TargetSite + ex.Message + ex.StackTrace);
            }
        }
        private void tsmi_saveAllDieTypeCardImage_Click(object sender, EventArgs e)
        {
            try
            {
                if (globalMatchResultCol!=null&&globalInspectItem!=null)
                {
                    if (DialogResult.Yes == MessageBox.Show("是否保存所有单颗晶粒的图像？？？", "tips", MessageBoxButtons.YesNo))
                    {
                        ToolStripMenuItem ts = (ToolStripMenuItem)sender;

                        HObject affineImage = new HObject();
                        HObject dieImage = new HObject();

                        VisionInspectDieType dieType = globalInspectItem.GetInspectDieType(ts.Text);

                        for (int i = 0; i < globalMatchResultCol.CryInspectPoints.Count; i++)
                        {
                            CryMatchPoint cryMatchPoint = SelectCryInspectPoint.GetSelectMatchData(globalInspectItem.inspectItemParam.FollowMatchName);
                            if (cryMatchPoint != null)
                            {
                                affineImage.Dispose();
                                HOperatorSet.AffineTransImageSize(ho_DispImage, out affineImage, cryMatchPoint.Homat2D, "constant", globalInspectItem.inspectItemParam.CartImageWidth, globalInspectItem.inspectItemParam.CartImageHeight);

                                foreach (VisionInspectDie die in dieType.Dies)
                                {

                                    dieImage.Dispose();
                                    HOperatorSet.ReduceDomain(affineImage, die.DieArea, out dieImage);

                                    HObject tran;
                                    HOperatorSet.CropDomain(dieImage, out tran);
                                    dieImage.Dispose();
                                    dieImage = tran;
                                    if (!Directory.Exists(txt_dieImagePath.Text.Trim()))
                                    {
                                        Directory.CreateDirectory(txt_dieImagePath.Text.Trim());
                                    }
                                    HOperatorSet.WriteImage(dieImage, "bmp", 0, txt_dieImagePath.Text.Trim() + "\\" + DateTime.Now.ToString("yyyyMMddHHmmss") + i + die.DieName + ".bmp");
                                }
                            }
                        }

                        dieImage.Dispose();
                        affineImage.Dispose();
                        dieImage.Dispose();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.TargetSite + ex.Message + ex.StackTrace);
            }
        }
        private void tsmi_saveRegionImage_Click(object sender, EventArgs e)
        {
            try
            {
                if (ho_DispImage != null)
                {
                    hWindow_main.DrawModel = true;
                    HTuple row1, column1, row2, column2;
                    HOperatorSet.DrawRectangle1(hWindow_main.HalconWindow, out row1, out column1, out row2, out column2);
                    hWindow_main.DrawModel = false;
                    HObject rectangle;
                    HOperatorSet.GenRectangle1(out rectangle, row1, column1, row2, column2);

                    HObject tran;
                    HOperatorSet.ReduceDomain(ho_DispImage, rectangle, out tran);
                    HObject defectImage;
                    HOperatorSet.CropDomain(tran, out defectImage);
                    
                
                    if (!Directory.Exists(txt_dieImagePath.Text.Trim()))
                    {
                        Directory.CreateDirectory(txt_dieImagePath.Text.Trim());
                    }
                    HOperatorSet.WriteImage(defectImage, "bmp", 0, txt_dieImagePath.Text.Trim() + "\\" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".bmp");

                    row1.Dispose();
                    row2.Dispose();
                    column1.Dispose();
                    column2.Dispose();
                    rectangle.Dispose();
                    tran.Dispose();
                    defectImage.Dispose();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.TargetSite + ex.Message + ex.StackTrace);
            }
        }
        private void tsmi_saveAllDieCardImage_Click(object sender, EventArgs e)
        {
            try
            {
                if (globalMatchResultCol!= null&&globalInspectResult!=null)
                {
                    if (DialogResult.Yes == MessageBox.Show("是否保存所有单颗晶粒的图像？？？", "tips", MessageBoxButtons.YesNo))
                    {
                        ToolStripMenuItem ts = (ToolStripMenuItem)sender;
                        ToolStripMenuItem dieTypeTS = (ToolStripMenuItem)ts.OwnerItem;

                        VisionInspectDieType dieType = globalInspectItem.GetInspectDieType(dieTypeTS.Text);
                        if (dieType != null)
                        {
                            VisionInspectDie die = dieType.GetDie(ts.Text);
                            if (die != null)
                            {
                                HObject affineImage = new HObject();
                                HObject dieImage = new HObject();
                                for (int i = 0; i < globalInspectResult.CryInspectMes.Count; i++)
                                {

                                    if (globalInspectResult.CryInspectMes[i].Result && cbx_saveAllNG.Checked)
                                    {
                                        continue;
                                    }
                                    CryMatchPoint cryMatchPoint = globalInspectResult.CryInspectMes[i].mCryInspectPoint.GetSelectMatchData(globalInspectItem.inspectItemParam.FollowMatchName);
                                    if (cryMatchPoint != null)
                                    {
                                        affineImage.Dispose();
                                        HOperatorSet.AffineTransImageSize(ho_DispImage, out affineImage, cryMatchPoint.Homat2D, "constant", globalInspectItem.inspectItemParam.CartImageWidth, globalInspectItem.inspectItemParam.CartImageHeight);

                                        dieImage.Dispose();
                                        HOperatorSet.ReduceDomain(affineImage, die.DieArea, out dieImage);

                                        HObject tran;
                                        HOperatorSet.CropDomain(dieImage, out tran);
                                        dieImage.Dispose();
                                        dieImage = tran;
                                        if (!Directory.Exists(txt_dieImagePath.Text.Trim()))
                                        {
                                            Directory.CreateDirectory(txt_dieImagePath.Text.Trim());
                                        }
                                        HOperatorSet.WriteImage(dieImage, "bmp", 0, txt_dieImagePath.Text.Trim() + "\\" + DateTime.Now.ToString("yyyyMMddHHmmss") + i + die.DieName + ".bmp");
                                    }
                                }
                                dieImage.Dispose();
                                affineImage.Dispose();
                                dieImage.Dispose();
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
        private void tsmi_saveAllRegionCardImage_Click(object sender, EventArgs e)
        {
            try
            {
                if ( globalMatchResultCol != null && globalInspectResult!=null)
                {

                    if (DialogResult.Yes == MessageBox.Show("是否保存所有单颗晶粒的图像？？？", "tips", MessageBoxButtons.YesNo))
                    {
                        CartoonRegion region = null;
                        ToolStripMenuItem regionTS = (ToolStripMenuItem)sender;
                        string dieName = "";
                        if (globalInspectPlat.inspectPlatParam.MuiltDie)
                        {
                            
                            ToolStripMenuItem dieTS = (ToolStripMenuItem)regionTS.OwnerItem;
                            ToolStripMenuItem dieTypeTS = (ToolStripMenuItem)dieTS.OwnerItem;

                            VisionInspectDieType dieType = globalInspectItem.GetInspectDieType(dieTypeTS.Text);
                            if (dieType != null)
                            {
                                VisionInspectDie die = dieType.GetDie(dieTS.Text);
                                if (die != null)
                                {
                                    dieName = die.DieName;
                                    region = die.GetRegionItem(regionTS.Text);

                                }
                            }

                        }
                        else
                        {
                            dieName = globalInspectItem.dieTypes[0].Dies[0].DieName;
                            region = globalInspectItem.dieTypes[0].Dies[0].GetRegionItem(regionTS.Text);
                        }

                        if (region != null)
                        {

                            HObject affineImage = new HObject();
                            HObject dieImage = new HObject();
                            for (int i = 0; i < globalInspectResult.CryInspectMes.Count; i++)
                            {
                                if (globalInspectResult.CryInspectMes[i].Result && cbx_saveAllNG.Checked)
                                {
                                    continue;
                                }
                                CryMatchPoint cryMatchPoint = globalInspectResult.CryInspectMes[i].mCryInspectPoint.GetSelectMatchData(globalInspectItem.inspectItemParam.FollowMatchName);
                                if (cryMatchPoint != null)
                                {
                                    affineImage.Dispose();
                                    HOperatorSet.AffineTransImageSize(ho_DispImage, out affineImage, cryMatchPoint.Homat2D, "constant", globalInspectItem.inspectItemParam.CartImageWidth, globalInspectItem.inspectItemParam.CartImageHeight);

                                    dieImage.Dispose();
                                    HOperatorSet.ReduceDomain(affineImage, region.CartRegion, out dieImage);

                                    HObject tran;
                                    HOperatorSet.CropDomain(dieImage, out tran);
                                    dieImage.Dispose();
                                    dieImage = tran;
                                    if (!Directory.Exists(txt_dieImagePath.Text.Trim()))
                                    {
                                        Directory.CreateDirectory(txt_dieImagePath.Text.Trim());
                                    }
                                    HOperatorSet.WriteImage(dieImage, "bmp", 0, txt_dieImagePath.Text.Trim() + "\\" + DateTime.Now.ToString("yyyyMMddHHmmss") + i + dieName + ".bmp");
                                }
                            }
                            dieImage.Dispose();
                            affineImage.Dispose();
                            dieImage.Dispose();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.TargetSite + ex.Message + ex.StackTrace);
            }
        }

        private void Init_tsmi_showCartoonRegion(object sender, EventArgs e)
        {
            if (globalInspectItem != null)
            {
                ToolStripItem[] toolStripItems = hWindow_main.hv_MenuStrip.Items.Find("tsmi_showCartoonRegion", false);
                ((ToolStripMenuItem)toolStripItems[0]).DropDownItems.Clear();

                ToolStripMenuItem tsmi_showOriRegion = new ToolStripMenuItem();
                tsmi_showOriRegion.Text = "原始区域";
                ((ToolStripMenuItem)toolStripItems[0]).DropDownItems.AddRange(new ToolStripItem[] { tsmi_showOriRegion });
                if (globalInspectPlat.inspectPlatParam.MuiltDie)
                {
                    foreach (var dieType in globalInspectItem.dieTypes)
                    {
                        ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem();
                        toolStripMenuItem.Text = dieType.DieTypeName;
                        toolStripMenuItem.BackColor = dieType.inspectDieTypeParam.RegionColor;
                        toolStripMenuItem.Click += tsmi_showDieTypeRegion_Click;
                        tsmi_showOriRegion.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItem });

                        foreach (var die in dieType.Dies)
                        {
                            ToolStripMenuItem toolStripMenuItemDie = new ToolStripMenuItem();
                            toolStripMenuItemDie.Text = die.DieName;
                            toolStripMenuItemDie.BackColor = dieType.inspectDieTypeParam.RegionColor;
                            toolStripMenuItemDie.Click += tsmi_showDieRegion_Click;
                            toolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItemDie });

                            foreach (var region in die.regions)
                            {
                                ToolStripMenuItem toolStripMenuItemRegion = new ToolStripMenuItem();
                                toolStripMenuItemRegion.Text = region.RegionName;
                                toolStripMenuItemRegion.BackColor = region.regionParam.RegionColor;
                                toolStripMenuItemRegion.Click += tsmi_showCartoonRegion_Click;
                                toolStripMenuItemDie.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItemRegion });
                            }
                        }

                    }
                }
                else
                {
                    if (globalInspectItem.dieTypes.Count > 0 && globalInspectItem.dieTypes[0].Dies.Count > 0)
                    {
                        foreach (var region in globalInspectItem.dieTypes[0].Dies[0].regions)
                        {
                            ToolStripMenuItem toolStripMenuItemRegion = new ToolStripMenuItem();
                            toolStripMenuItemRegion.Text = region.RegionName;
                            toolStripMenuItemRegion.BackColor = region.regionParam.RegionColor;
                            toolStripMenuItemRegion.Click += tsmi_showCartoonRegion_Click;
                            tsmi_showOriRegion.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItemRegion });
                        }
                    }
                }
            

                ToolStripMenuItem tsmi_showEDRegion = new ToolStripMenuItem();
                tsmi_showEDRegion.Text = "缩放区域";
                ((ToolStripMenuItem)toolStripItems[0]).DropDownItems.AddRange(new ToolStripItem[] { tsmi_showEDRegion });
                if (globalInspectPlat.inspectPlatParam.MuiltDie)
                {
                    foreach (var dieType in globalInspectItem.dieTypes)
                    {
                        ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem();
                        toolStripMenuItem.Text = dieType.DieTypeName;
                        toolStripMenuItem.BackColor = dieType.inspectDieTypeParam.RegionColor;
                        toolStripMenuItem.Click += tsmi_showCartoonRegionED_Click;
                        tsmi_showEDRegion.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItem });

                        foreach (var die in dieType.Dies)
                        {
                            ToolStripMenuItem toolStripMenuItemDie = new ToolStripMenuItem();
                            toolStripMenuItemDie.Text = die.DieName;
                            toolStripMenuItemDie.BackColor = dieType.inspectDieTypeParam.RegionColor;
                            toolStripMenuItemDie.Click += tsmi_showCartoonRegionED_Click;
                            toolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItemDie });

                            foreach (var region in die.regions)
                            {
                                ToolStripMenuItem toolStripMenuItemRegion = new ToolStripMenuItem();
                                toolStripMenuItemRegion.Text = region.RegionName;
                                toolStripMenuItemRegion.BackColor = region.regionParam.RegionColor;
                                toolStripMenuItemRegion.Click += tsmi_showCartoonRegionED_Click;
                                toolStripMenuItemDie.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItemRegion });
                            }
                        }

                    }
                }
                else
                {
                    if (globalInspectItem.dieTypes.Count > 0 && globalInspectItem.dieTypes[0].Dies.Count > 0)
                    {
                        foreach (var region in globalInspectItem.dieTypes[0].Dies[0].regions)
                        {
                            ToolStripMenuItem toolStripMenuItemRegion = new ToolStripMenuItem();
                            toolStripMenuItemRegion.Text = region.RegionName;
                            toolStripMenuItemRegion.BackColor = region.regionParam.RegionColor;
                            toolStripMenuItemRegion.Click += tsmi_showCartoonRegionED_Click;
                            tsmi_showEDRegion.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItemRegion });
                        }
                    }
                }
             
            }
        }

        /// <summary>
        /// 初始化右键保存晶粒菜单
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Init_tsmi_SaveDieImage(object sender, EventArgs e)
        {
            if (globalInspectItem != null)
            {
                ToolStripItem[] toolStripItems = hWindow_main.hv_MenuStrip.Items.Find("tsmi_SaveDieImage", false);
                ((ToolStripMenuItem)toolStripItems[0]).DropDownItems.Clear();

                ToolStripMenuItem tsmi_saveSingleDie = new ToolStripMenuItem();
                tsmi_saveSingleDie.Text = "保存单颗";
                tsmi_saveSingleDie.Click += SaveDieImage_ToolStripMenuItem_Click;
                ((ToolStripMenuItem)toolStripItems[0]).DropDownItems.AddRange(new ToolStripItem[] { tsmi_saveSingleDie });
                if (globalInspectPlat.inspectPlatParam.MuiltDie)
                {
                    foreach (var dieType in globalInspectItem.dieTypes)
                    {
                        ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem();
                        toolStripMenuItem.Text = dieType.DieTypeName;
                        toolStripMenuItem.BackColor = dieType.inspectDieTypeParam.RegionColor;
                        toolStripMenuItem.Click += tsmi_saveDieTypeCardImage_Click;
                        tsmi_saveSingleDie.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItem });

                        foreach (var die in dieType.Dies)
                        {
                            ToolStripMenuItem toolStripMenuItemDie = new ToolStripMenuItem();
                            toolStripMenuItemDie.Text = die.DieName;
                            toolStripMenuItemDie.BackColor = dieType.inspectDieTypeParam.RegionColor;
                            toolStripMenuItemDie.Click += tsmi_saveDieCardImage_Click;
                            toolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItemDie });

                            foreach (var region in die.regions)
                            {
                                ToolStripMenuItem toolStripMenuItemRegion = new ToolStripMenuItem();
                                toolStripMenuItemRegion.Text = region.RegionName;
                                toolStripMenuItemRegion.BackColor = region.regionParam.RegionColor;
                                toolStripMenuItemRegion.Click += tsmi_saveRegionCardImage_Click;
                                toolStripMenuItemDie.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItemRegion });
                            }
                        }

                    }
                }
                else
                {
                    if (globalInspectItem.dieTypes.Count>0&& globalInspectItem.dieTypes[0].Dies.Count>0)
                    {
                        foreach (var region in globalInspectItem.dieTypes[0].Dies[0].regions)
                        {
                            ToolStripMenuItem toolStripMenuItemRegion = new ToolStripMenuItem();
                            toolStripMenuItemRegion.Text = region.RegionName;
                            toolStripMenuItemRegion.BackColor = region.regionParam.RegionColor;
                            toolStripMenuItemRegion.Click += tsmi_saveRegionCardImage_Click;
                            tsmi_saveSingleDie.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItemRegion });
                        }
                    }
                  
                }

             

                ToolStripMenuItem tsmi_saveAllDie = new ToolStripMenuItem();
                tsmi_saveAllDie.Text = "保存所有";
                tsmi_saveAllDie.Click += SaveAllDieImage_ToolStripMenuItem_Click;
                ((ToolStripMenuItem)toolStripItems[0]).DropDownItems.AddRange(new ToolStripItem[] { tsmi_saveAllDie });
                if (globalInspectPlat.inspectPlatParam.MuiltDie)
                {
                    foreach (var dieType in globalInspectItem.dieTypes)
                    {
                        ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem();
                        toolStripMenuItem.Text = dieType.DieTypeName;
                        toolStripMenuItem.BackColor = dieType.inspectDieTypeParam.RegionColor;
                        toolStripMenuItem.Click += tsmi_saveAllDieTypeCardImage_Click;
                        tsmi_saveAllDie.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItem });

                        foreach (var die in dieType.Dies)
                        {
                            ToolStripMenuItem toolStripMenuItemDie = new ToolStripMenuItem();
                            toolStripMenuItemDie.Text = die.DieName;
                            toolStripMenuItemDie.BackColor = dieType.inspectDieTypeParam.RegionColor;
                            toolStripMenuItemDie.Click += tsmi_saveAllDieCardImage_Click;
                            toolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItemDie });

                            foreach (var region in die.regions)
                            {
                                ToolStripMenuItem toolStripMenuItemRegion = new ToolStripMenuItem();
                                toolStripMenuItemRegion.Text = region.RegionName;
                                toolStripMenuItemRegion.BackColor = region.regionParam.RegionColor;
                                toolStripMenuItemRegion.Click += tsmi_saveAllRegionCardImage_Click;
                                toolStripMenuItemDie.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItemRegion });
                            }
                        }

                    }
                }
                else
                {
                    if (globalInspectItem.dieTypes.Count > 0 && globalInspectItem.dieTypes[0].Dies.Count > 0)
                    {
                        foreach (var region in globalInspectItem.dieTypes[0].Dies[0].regions)
                        {
                            ToolStripMenuItem toolStripMenuItemRegion = new ToolStripMenuItem();
                            toolStripMenuItemRegion.Text = region.RegionName;
                            toolStripMenuItemRegion.BackColor = region.regionParam.RegionColor;
                            toolStripMenuItemRegion.Click += tsmi_saveAllRegionCardImage_Click;
                            tsmi_saveAllDie.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItemRegion });
                        }
                    }
                }

                ToolStripMenuItem tsmi_saveRegionImage = new ToolStripMenuItem();
                tsmi_saveRegionImage.Text = "保存截取区域图片";
                tsmi_saveRegionImage.Click += tsmi_saveRegionImage_Click;
                ((ToolStripMenuItem)toolStripItems[0]).DropDownItems.AddRange(new ToolStripItem[] { tsmi_saveRegionImage });
        
            }
        }
        #endregion

        #region 主选项切换
        private void cbx_ImageGroups_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                foreach (HObject item in DispImages)
                {
                    item.Dispose();
                }
                DispImages.Clear();
                lbx_imagePath.Items.Clear();
                int index = cbx_ImageGroups.SelectedIndex;
                for (int i = 0; i < ImageGroups[index].Count; i++)
                {
                    lbx_imagePath.Items.Add(ImageGroups[index][i]);
                    HObject img = new HObject();

                    string path = PicturePath[0 + (index * globalInspectPlat.inspectPlatParam.InspectItemNum) + i];
                    string fileExt = path.Substring(path.LastIndexOf('.'));
                    bool bret = File.Exists(path);
                    if (path.Substring(path.LastIndexOf('.')) == ".raw")
                    {
                        //读图
                        byte[] bytes = null;
                        int nLength = 0;
                        string errMsg = string.Empty;

                        if (ImageConvertCenter.ImageConvertHelper.Instance.ReadBytes(ref bytes, ref nLength, PicturePath[0 + (index * globalInspectPlat.inspectPlatParam.InspectItemNum) + i], out errMsg))
                        {
                            img.Dispose();
                            int itemIndex = 0;
                            if (globalInspectPlat.InspectItems[i].inspectItemParam.SubInspectItem)
                            {
                                itemIndex = 1;
                            }
                            else
                            {
                                itemIndex = 0;
                            }
                            int ImgWidth = ImageConvertCenter.ImageConvertHelper.Instance.GetParam(itemIndex).ImgWidth;
                            int ImgHeight = ImageConvertCenter.ImageConvertHelper.Instance.GetParam(itemIndex).ImgHeight;
                            if (!ImageConvertCenter.ImageConvertHelper.Instance.CameraImageConvert(itemIndex, bytes, ImgWidth, ImgHeight, out img, out errMsg))
                            {
                                MessageBox.Show(errMsg);
                                return;
                            }
                        }
                        else
                        {
                            MessageBox.Show("读取图片数据失败:" + errMsg);
                            return;
                        }

                    }
                    else if (path.Substring(path.LastIndexOf('.')) == ".bmp" || path.Substring(path.LastIndexOf('.')) == ".hobj")
                    {
                        img.Dispose();
                        HOperatorSet.ReadImage(out img, PicturePath[0 + (index * globalInspectPlat.inspectPlatParam.InspectItemNum) + i]);
                    }

                    DispImages.Add(img);
                }
                lbx_imagePath.SelectedIndex = 0;
                foreach (InspectResult item in globalInspectResults)
                {
                    item.DisposeData();
                }
                globalInspectResults.Clear();
                globalInspectResults = new List<InspectResult>();
                globalInspectResult.DisposeData();
                globalInspectResult = new InspectResult();
                hWindow_main.ClearROI();
                cbx_curInspectItem.SelectedIndex = -1;
                lbx_imagePath.SelectedIndex = -1;
                lbx_imagePath.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }


        }
        private void lbx_imagePath_SelectedIndexChanged(object sender, EventArgs e)
        {
            //listview发现点击不同的Item后，事件执行2次 //第一次是取消当前Item选中状态，导致整个ListView的SelectedIndices变为0
            //第二次才将新选中的Item设置为选中状态，SelectedIndices变为1
            //如果不加listview.SelectedIndices.Count>0判断，将导致获取listview.Items[]索引超界的异常
            if (lbx_imagePath.SelectedIndices != null && lbx_imagePath.SelectedIndices.Count > 0)
            {
                string imgPath;

                //CurrentImagePath = imgPath;
                int index;
                index = lbx_imagePath.SelectedIndex;
                ho_DispImage = DispImages[index];

                imgPath = lbx_imagePath.SelectedItem.ToString();
                CurrentImagePath = imgPath;
                if (cbx_AllImage.SelectedItem.ToString() != imgPath)
                {
                    cbx_AllImage.SelectedItem = imgPath;
                }
                cbx_curInspectItem.SelectedIndex = lbx_imagePath.SelectedIndex;
                //foreach (var item in globalInspectPlat.InspectItems)
                //{
                //    if (item.inspectItemParam.ImageIndex == lbx_imagePath.SelectedIndex)
                //    {
                //        cbx_curInspectItem.SelectedItem = item.InspectItemName;
                //        break;
                //    }
                //}

                HTuple channel;
                HOperatorSet.CountChannels(ho_DispImage, out channel);
                if (channel == 3)
                {
                    ho_ImgRed.Dispose(); ho_ImgGreen.Dispose(); ho_ImgBlue.Dispose(); ho_ImgGray.Dispose();
                    RgbToGray(ho_DispImage, out ho_ImgRed, out ho_ImgGreen, out ho_ImgBlue, out ho_ImgGray);
                    pnl_imageTypeShow.Controls.Clear();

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
                        radioButton.CheckedChanged += imageType_CheckedChanged;
                        pnl_imageTypeShow.Controls.Add(radioButton);
                    }
                }
                channel.Dispose();
                hWindow_main.DispImage(ho_DispImage);

                ho_DispImgChannel = ho_DispImage;
            }
        }
        /// <summary>
        /// 切换检测项
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cbx_curInspectItem_SelectedIndexChanged(object sender, EventArgs e)
        {
             if (cbx_curInspectItem.SelectedItem!=null)
            {
                globalInspectPlat.GetInspectItem(cbx_curInspectItem.SelectedItem.ToString(), out globalInspectItem);

                if (globalInspectItem != null)
                {
                    txt_followMatchName.Text = globalInspectItem.inspectItemParam.FollowMatchName;

                    if (ho_MarkFrameRegion != null)
                    {
                        hWindow_main.DispObj(ho_MarkFrameRegion, Color.Red);
                    }

                    if (globalInspectResults != null)
                    {
                        for (int i = 0; i < globalInspectResults.Count; i++)
                        {
                            if (globalInspectResults[i].InspectItemName == globalInspectItem.InspectItemName)
                            {
                                globalInspectResult = globalInspectResults[i];

                                GenResultNGMarkRegion(ref globalInspectResult);
                                break;
                            }
                        }
                    }
                    ho_DieRectangle.GenEmptyObj();
                    ShowAllInspectRegionMes();

                    if (lbx_imagePath.Items.Count > 0)
                    {
                        lbx_imagePath.SelectedIndex = globalInspectPlat.InspectItems.IndexOf(globalInspectItem); 
                    }


                    cbx_matchResultType.Items.Clear();
                    cbx_matchResultType.Items.Add("All");
                    foreach (var item in globalInspectPlat.globalMatchMeths)
                    {
                        cbx_matchResultType.Items.Add(item.Name);
                    }
                 
                }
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
                        hWindow_main.DispImage(ho_DispImage);
                        break;
                    case ImageType.红:
                        hWindow_main.DispImage(ho_ImgRed);
                        break;
                    case ImageType.绿:
                        hWindow_main.DispImage(ho_ImgGreen);
                        break;
                    case ImageType.蓝:
                        hWindow_main.DispImage(ho_ImgBlue);
                        break;
                    case ImageType.黑白:
                        hWindow_main.DispImage(ho_ImgGray);
                        break;
                    default:
                        break;
                }
            }
        }
        #endregion

        #region 右键菜单功能添加事件
        /// <summary>
        /// 卡通区域显示
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tsmi_showDieTypeRegion_Click(object sender, EventArgs e)
        {
           
        }
        /// <summary>
        /// 卡通区域显示
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tsmi_showDieRegion_Click(object sender, EventArgs e)
        {
            
        }

        /// <summary>
        /// 卡通区域显示
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tsmi_showCartoonRegion_Click(object sender, EventArgs e)
        {

            //进行一次匹配
            string matchMes;
            globalMatchResultCol.DisposeData();
            globalMatchResultCol = new MatchResultCol();
            globalInspectPlat.StartMatch(DispImages, out globalMatchResultCol, out matchMes);
            CartoonRegion region = null;
            ToolStripMenuItem regionTS = (ToolStripMenuItem)sender;
            if (globalInspectPlat.inspectPlatParam.MuiltDie)
            {
                ToolStripMenuItem dieTS = (ToolStripMenuItem)regionTS.OwnerItem;
                ToolStripMenuItem dieTypeTS = (ToolStripMenuItem)dieTS.OwnerItem;
                VisionInspectDieType dieType = globalInspectItem.GetInspectDieType(dieTypeTS.Text);
                if (dieType != null)
                {
                    VisionInspectDie die = dieType.GetDie(dieTS.Text);
                    if (die != null)
                    {
                         region = die.GetRegionItem(regionTS.Text);
                    }
                }
            }
            else
            {
                region= globalInspectItem.dieTypes[0].Dies[0].GetRegionItem(regionTS.Text);
            }

            if (region != null)
            {
                ShowSelectInspectRegion(globalMatchResultCol, region, ShowCartoonRegionType.原始卡通区);
            }



          

           
        }
        /// <summary>
        /// 缩放后卡通区域显示
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tsmi_showCartoonRegionED_Click(object sender, EventArgs e)
        {
            string matchMes;
            globalMatchResultCol.DisposeData();
            globalMatchResultCol = new MatchResultCol();
            globalInspectPlat.StartMatch(DispImages, out globalMatchResultCol, out matchMes);



            CartoonRegion region = null;
            ToolStripMenuItem regionTS = (ToolStripMenuItem)sender;
            if (globalInspectPlat.inspectPlatParam.MuiltDie)
            {
                ToolStripMenuItem dieTS = (ToolStripMenuItem)regionTS.OwnerItem;
                ToolStripMenuItem dieTypeTS = (ToolStripMenuItem)dieTS.OwnerItem;
                VisionInspectDieType dieType = globalInspectItem.GetInspectDieType(dieTypeTS.Text);
                if (dieType != null)
                {
                    VisionInspectDie die = dieType.GetDie(dieTS.Text);
                    if (die != null)
                    {
                        region = die.GetRegionItem(regionTS.Text);
                    }
                }
            }
            else
            {
                region = globalInspectItem.dieTypes[0].Dies[0].GetRegionItem(regionTS.Text);
            }

            if (region != null)
            {
                ShowSelectInspectRegion(globalMatchResultCol, region, ShowCartoonRegionType.缩放卡通区);
            }

        }
        /// <summary>
        /// 显示所选择的检测区域
        /// </summary>
        /// <param name="matchResult">匹配的各晶粒位置</param>
        /// <param name="inspectRegion">检测区域</param>
        private void ShowSelectInspectRegion(MatchResultCol matchResultCol,CartoonRegion inspectRegion, ShowCartoonRegionType showRegionType)
        {
            HObject ho_AffineTransRegion = new HObject();
            ho_AffineTransRegion.GenEmptyObj();
            HTuple hv_HomMat = new HTuple();
         
            FormShowResultType = HFormShowResultType.卡通区域;
        

            HOperatorSet.SetDraw(hWindow_main.HalconWindow, "fill");
            hWindow_main.Repaint();
            hWindow_main.ClearROI();
            HObject moveRegion;
            HOperatorSet.GenEmptyObj(out moveRegion);
            CryMatchPoint cryMatchPoint;
        
            for (int i = 0; i < matchResultCol.CryInspectPoints.Count; i++)
            {
                cryMatchPoint = matchResultCol.CryInspectPoints[i].GetSelectMatchData(globalInspectItem.inspectItemParam.FollowMatchName);

               
                hv_HomMat.Dispose();
                HOperatorSet.VectorAngleToRigid(cryMatchPoint.ModelLocalRow, cryMatchPoint.ModelLocalCol, cryMatchPoint.ModelLocalAngle, cryMatchPoint.Row, cryMatchPoint.Col, cryMatchPoint.Angle, out hv_HomMat);

                if (showRegionType == ShowCartoonRegionType.原始卡通区)
                {
                    globaShowRegionType = ShowCartoonRegionType.原始卡通区;
                    ho_AffineTransRegion.Dispose();
                    HOperatorSet.AffineTransRegion(inspectRegion.CartRegion, out ho_AffineTransRegion, hv_HomMat, "nearest_neighbor");
                }
                else if (showRegionType == ShowCartoonRegionType.缩放卡通区)
                {
                    globaShowRegionType = ShowCartoonRegionType.缩放卡通区;
                    ho_AffineTransRegion.Dispose();
                    HOperatorSet.AffineTransRegion(inspectRegion.ModifyCartRegion, out ho_AffineTransRegion, hv_HomMat, "nearest_neighbor");
                }

                hWindow_main.DispObj(ho_AffineTransRegion, inspectRegion.regionParam.RegionColor);
            }
            moveRegion.Dispose();
            hv_HomMat.Dispose();
            ho_AffineTransRegion.Dispose();
        }
      
        private void ShowDieInfo_ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
              
                if (DispImages.Count > 0)
                {

                    if (iSelectedDieIndex!=-1)
                    {
                        if ( DispImages != null && globalMatchResultCol != null)
                        {
                            FormCryDefectShow mFormCryDefectShow = new FormCryDefectShow(globalInspectPlat, DispImages);
                            mFormCryDefectShow.Show();

                            List<VariaCryImage> imgs = new List<VariaCryImage>();

                            foreach (var item in globalInspectResults)
                            {
                                imgs.AddRange(item.CryInspectMes[iSelectedDieIndex].CryImages);
                            }

                            mFormCryDefectShow.ShowCryMes(globalInspectResult.CryInspectMes[iSelectedDieIndex], imgs, SelectCryInspectPoint, iSelectedDieIndex);
                        }
                        else
                        {
                            MessageBox.Show("请选择晶粒后尝试");
                        }
                    }
                    
                }
                else
                {
                    MessageBox.Show("请添加图偏片,并进行检测后使用");
                }
          
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }
        #endregion

        #region 单晶粒数据
        private void hWindow_main_SignalClick(object sender, HMouseEventArgs e)
        {
            try
            {
                clickPos.X = (int)e.Y;
                clickPos.Y = (int)e.X;
                if (FormShowResultType == HFormShowResultType.检测结果)
                {
                    if (MouseButtons.Left == e.Button)
                    {
                        clickPos.X = (int)e.Y;
                        clickPos.Y = (int)e.X;
                        ShowDetectMesFromPoint(clickPos.X, clickPos.Y);
                    }
                }
              
              
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void ShowDetectMesFromPoint(int x, int y)
        {
            try
            {
                clickPos.X = x;
                clickPos.Y = y;
                int DieIndex = 0;
                if (globalMatchResultCol == null)
                {
                    return;
                }
                HOperatorSet.SetDraw(hWindow_main.HalconWindow, "margin");
                hWindow_main.Repaint();
                //获取晶粒数字
                GenRegionAndTestPoint(clickPos.X, clickPos.Y, globalMatchResultCol.CryInspectPoints, out DieIndex);
                iSelectedDieIndex = DieIndex;
             
                if (DieIndex != -1 )
                {
                    if (globalInspectResult != null && globalInspectResult.CryInspectMes.Count > 0)
                    {
                        SelectCryInspectPoint = globalMatchResultCol.CryInspectPoints[DieIndex];
                        ho_DieRectangle.Dispose();
                        HOperatorSet.GenEmptyObj(out ho_DieRectangle);

                        //得到一个Die的外矩形框的中心的坐标，以此坐标去绘制矩形，排除模板轮廓的中心的影响
                        HTuple hv_DieRectHomMat2D = new HTuple();

                        HObject tran;
                        HOperatorSet.GenRectangle2(out tran, globalInspectPlat.inspectPlatParam.CryImgHeight / 2, globalInspectPlat.inspectPlatParam.CryImgWidth / 2, 0, DieWidth / 2 + 30, DieHeight / 2 + 30);

                        CryMatchPoint cryMatchPoint = SelectCryInspectPoint.GetSelectMatchData(globalInspectItem.inspectItemParam.FollowMatchName);

                        hv_DieRectHomMat2D.Dispose();
                        HOperatorSet.VectorAngleToRigid(cryMatchPoint.ModelLocalRow, cryMatchPoint.ModelLocalCol, cryMatchPoint.ModelLocalAngle, cryMatchPoint.Row, cryMatchPoint.Col, cryMatchPoint.Angle, out hv_DieRectHomMat2D);
                        ho_DieRectangle.Dispose();
                        HOperatorSet.AffineTransRegion(tran, out ho_DieRectangle, hv_DieRectHomMat2D, "nearest_neighbor");

                        ShowAllInspectRegionMes();

                        //更新status状态信息显示标签
                        GetStatusInfo(DieIndex);

                        CryResultShow.UpdateMes(globalInspectResult.CryInspectMes[DieIndex].cryInspectedInfos);

                        hv_DieRectHomMat2D.Dispose();
                        tran.Dispose();
                    }
                    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        #endregion


        /// <summary>
        /// 初始化并且定义鼠标各类的事件
        /// </summary>
        private void Init()
        {
            HOperatorSet.GenEmptyObj(out ho_DispImage);
            HOperatorSet.GenEmptyObj(out ho_DieRectangle);
            HOperatorSet.GenEmptyObj(out ho_ALLNGDieRectangle);
            HOperatorSet.GenEmptyObj(out ho_MarkFrameRegion);
            HOperatorSet.GenEmptyObj(out ho_ImgRed);
            HOperatorSet.GenEmptyObj(out ho_ImgGreen);
            HOperatorSet.GenEmptyObj(out ho_ImgBlue);
            HOperatorSet.GenEmptyObj(out ho_ImgGray);

            Front_Button.Enabled = true;
            Next_Button.Enabled = true;


            #region halcon窗体事件定义

            //鼠标点击晶粒
            this.hWindow_main.MouseDown += (s, e) =>
            {
                clickPos.X = e.X;
                clickPos.Y = e.Y;
            };
            cbx_matchResultType.Items.Clear();
            for (int i = 0; i < globalInspectPlat.globalMatchMeths.Count; i++)
            {
                cbx_matchResultType.Items.Add(globalInspectPlat.globalMatchMeths[i].Name);
            }

            #region 设置窗体右键菜单
            ToolStripMenuItem toolStripMenuItem;
        
            ////位置校正
            //toolStripMenuItem = new ToolStripMenuItem();
            //toolStripMenuItem.Name = "AlignCoordination_ToolStripMenuItem";
            //toolStripMenuItem.Text = "位置校正";
            //toolStripMenuItem.Click += new System.EventHandler(this.AlignCoordination_ToolStripMenuItem_Click);
            //hWindow_main.hv_MenuStrip.Items.Add(toolStripMenuItem);
            //单晶粒
            toolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem.Name = "ShowDieInfo_ToolStripMenuItem";
            toolStripMenuItem.Text = "显示单颗晶粒";
            toolStripMenuItem.Click += new System.EventHandler(this.ShowDieInfo_ToolStripMenuItem_Click);
            hWindow_main.hv_MenuStrip.Items.Add(toolStripMenuItem);
            //定位信息显示
            toolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem.Name = "ShowLocationCoordinationInfo_ToolStripMenuItem";
            toolStripMenuItem.Text = "显示定位坐标信息";
            toolStripMenuItem.Click += new System.EventHandler(this.ShowLocationCoordinationInfo_ToolStripMenuItem_Click);
            hWindow_main.hv_MenuStrip.Items.Add(toolStripMenuItem);

            //toolStripMenuItem = new ToolStripMenuItem();
            //toolStripMenuItem.Name = "SaveDieImage_ToolStripMenuItem";
            //toolStripMenuItem.Text = "保存单颗图像";
            //toolStripMenuItem.Click += new System.EventHandler(this.SaveDieImage_ToolStripMenuItem_Click);
            //hWindow_main.hv_MenuStrip.Items.Add(toolStripMenuItem);

            //toolStripMenuItem = new ToolStripMenuItem();
            //toolStripMenuItem.Name = "SaveAllDieImage_ToolStripMenuItem";
            //toolStripMenuItem.Text = "保存所有单颗图像";
            //toolStripMenuItem.Click += new System.EventHandler(this.SaveAllDieImage_ToolStripMenuItem_Click);
            //hWindow_main.hv_MenuStrip.Items.Add(toolStripMenuItem);

            toolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem.Name = "VariationMes_ToolStripMenuItem";
            toolStripMenuItem.Text = "查看差异信息";
            toolStripMenuItem.Click += new System.EventHandler(this.VariationMes_ToolStripMenuItem_Click);
            hWindow_main.hv_MenuStrip.Items.Add(toolStripMenuItem);

            //缩放卡通图显示
            toolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem.Name = "tsmi_showCartoonRegion";
            toolStripMenuItem.Text = "显示卡通图区域";
            toolStripMenuItem.Click += new System.EventHandler(this.Init_tsmi_showCartoonRegion);
            toolStripMenuItem.MouseHover += Init_tsmi_showCartoonRegion;
            hWindow_main.hv_MenuStrip.Items.Add(toolStripMenuItem);

            toolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem.Name = "tsmi_SaveDieImage";
            toolStripMenuItem.Text = "晶粒图像保存";
            toolStripMenuItem.Click += new System.EventHandler(this.Init_tsmi_SaveDieImage);
            toolStripMenuItem.MouseHover += Init_tsmi_SaveDieImage;
            hWindow_main.hv_MenuStrip.Items.Add(toolStripMenuItem);

            #endregion 

            txt_dieImagePath.Text = "D:\\DieImage\\" + globalInspectPlat.InspectPlatName;

            CryResultShow = new FormCryResultShow();
            CryResultShow.Dock = DockStyle.Fill;
            CryResultShow.Show();
            gbx_inspectReultType.Controls.Add(CryResultShow);
            #endregion
        }

       

        private bool InitInspectPara()
        {
            try
            {
                if (globalInspectItem != null)
                {
                    DieWidth = globalInspectItem.inspectItemParam.CartImageWidth;
                    DieHeight = globalInspectItem.inspectItemParam.CartImageHeight;
                }
                else
                {
                    MessageBox.Show("请选择检测项");
                    return false;
                }

                return true;
            }
            catch (SystemException ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }


        private bool CheckImgNum(List<string> PictureName)
        {
            try
            {
                //根据几道光进行区分
                int iNumImagePerFov = globalInspectPlat.inspectPlatParam.InspectItemNum;
                //如果已经拖入了图像
                if (PicturePath.Count > 0)
                {
                    if ((PicturePath.Count % iNumImagePerFov) != 0)
                    {
                        MessageBox.Show("当前配置文件中每个工位要处理的图片数量为：" + iNumImagePerFov.ToString() + ",拖入的总图像数量为：" + PicturePath.Count.ToString() + ",二者不成比例关系");
                        return false;
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("CheckImgNum: " + ex.Message);
                return false;
            }
        }

        private void SelectPic(string PicPath)
        {
            string PicDicPath = Path.GetDirectoryName(PicPath);
            CurrentImagePath = PicPath;
            int Index = 0;
            string[] FilePathStrs = Directory.GetFiles(PicDicPath);
            this.cbx_AllImage.Items.Clear();
            foreach (var filepath in FilePathStrs)
            {
                FileInfo fi = new FileInfo(filepath);
                if (fi.Extension == ".bmp" || fi.Extension == ".hobj" || fi.Extension == ".raw")
                {
                    this.cbx_AllImage.Items.Add(fi.Name);
                    PicturePath.Add(fi.FullName);
                    PictureName.Add(fi.Name);
                    Index++;
                }
                if (CurrentImagePath != null && CurrentImagePath.Equals(filepath))
                {
                    CurrentImageIndex = Index - 1;
                }
            }

        }




        private void GenRegionAndTestPoint(HTuple hv_Row, HTuple hv_Col,List<CryInspectPoint> cryInspectPoints, out int RegionIndex)
        {
            try
            {
                if (cryInspectPoints.Count > 0 && DieWidth > 10&&globalInspectItem!=null)
                {

                    //必须设置，不然当此矩形在图像边缘的时候，生成的矩形区域将被截断，不是一个完整的区域
                    //HOperatorSet.SetSystem("clip_region", "false");
                    HObject ho_Region = null;
                    HOperatorSet.GenEmptyRegion(out ho_Region);
                    HTuple hv_IsInside = new HTuple();
                    bool PointInRegionFlag = false;
                    CryMatchPoint matchPoint;
                    int i = 0;
                    for (i = 0; i < cryInspectPoints.Count; i++)
                    {
                        matchPoint = cryInspectPoints[i].GetSelectMatchData(globalInspectItem.inspectItemParam.FollowMatchName);

                        ho_Region.Dispose();
                        HOperatorSet.GenRectangle2(out ho_Region, matchPoint.Row, matchPoint.Col, matchPoint.Angle, DieWidth / 2, DieHeight / 2);
                        hv_IsInside.Dispose();
                        HOperatorSet.TestRegionPoint(ho_Region, hv_Row, hv_Col, out hv_IsInside);
                        if (hv_IsInside == 1)
                        {
                            PointInRegionFlag = true;
                            goto CurrentPoint;
                        }
                    }
                    i = -1;
                CurrentPoint:
                    if (PointInRegionFlag)
                    {
                        RegionIndex = i;
                    }
                    else
                    {
                        RegionIndex = i;
                    }
                    ho_Region.Dispose();
                    hv_IsInside.Dispose();
                }
                else
                {
                    RegionIndex = -1;
                }

            }
            catch (SystemException ex)
            {
                MessageBox.Show(ex.Message);
                RegionIndex = -1;
            }
        }

        private void GetStatusInfo(int cryIndex)
        {
            if (globalInspectResult.CryInspectMes[cryIndex].CryNGLoca == string.Empty)
            {
                StatusInfo_TextBox.ForeColor = Color.Red;
                StatusInfo_TextBox.Clear();
                StatusInfo_TextBox.AppendText("检测OK");
                //return;
            }
            else
            {
                StatusInfo_TextBox.Clear();
                StatusInfo_TextBox.ForeColor = Color.Red;
                StatusInfo_TextBox.AppendText("Bin值:" + globalInspectResult.CryInspectMes[cryIndex].CryNGLoca + ":" + globalInspectResult.CryInspectMes[cryIndex].CryNGReason.ToString());
            }

            lbx_oriPriority.Items.Clear();
            foreach (var item in globalInspectResult.CryInspectMes[cryIndex].CryNGMes)
            {
                lbx_oriPriority.Items.Add(item.CryNGLoca);
            }
            lbx_sortPriority.Items.Clear();
            foreach (var item in globalInspectResult.CryInspectMes[cryIndex].SortCryNGMes)
            {
                string mes = "";
                foreach (var sub in item.SubMeth)
                {
                    mes += sub + ",";
                }
                lbx_sortPriority.Items.Add(item.MainMeth + "||" + mes);
            }
        }




        /// <summary>
        /// 得到单张图像上判别为NG的所有晶粒的标记图像，用矩形框表示
        /// </summary>
        /// <param name="inspResult"></param>
        private void GenResultNGMarkRegion(ref InspectResult inspResult)
        {
            try
            {
                ho_ALLNGDieRectangle.Dispose();
                ho_ALLNGDieRectangle.GenEmptyObj();
                int NG_Num = 0;
             
                HObject ho_NGDieRectangle;
                HOperatorSet.GenRectangle2(out ho_NGDieRectangle, globalInspectPlat.inspectPlatParam.CryImgHeight / 2, globalInspectPlat.inspectPlatParam.CryImgWidth / 2, 0, DieWidth / 2 + 2, DieHeight / 2 + 2);
                CryMatchPoint cryMatchPoint;
                if (inspResult.CryInspectMes != null && globalMatchResultCol.CryInspectPoints.Count>0)
                {
                    for (int i = 0; i < inspResult.CryInspectMes.Count(); i++)
                    {
                        if (inspResult.CryInspectMes[i].CryNGLoca != string.Empty)
                        {
                            NG_Num = NG_Num + 1;

                            cryMatchPoint = inspResult.CryInspectMes[i].mCryInspectPoint.GetSelectMatchData(globalInspectItem.inspectItemParam.FollowMatchName);
                            //得到一个Die的外矩形框的中心的坐标，以此坐标去绘制矩形，排除模板轮廓的中心的影响
                            HTuple hv_DieRectHomMat2D = null;
                            HOperatorSet.VectorAngleToRigid(cryMatchPoint.ModelLocalRow, cryMatchPoint.ModelLocalCol, cryMatchPoint.ModelLocalAngle, cryMatchPoint.Row, cryMatchPoint.Col,cryMatchPoint.Angle, out hv_DieRectHomMat2D);
                            HObject tran1;
                            HOperatorSet.AffineTransRegion(ho_NGDieRectangle, out tran1, hv_DieRectHomMat2D, "nearest_neighbor");
                            HObject tran2;
                            HOperatorSet.Union2(ho_ALLNGDieRectangle, tran1, out tran2);
                            ho_ALLNGDieRectangle.Dispose();
                            ho_ALLNGDieRectangle = tran2;
                            tran1.Dispose();
                            hv_DieRectHomMat2D.Dispose();
                        }

                    }
                    StatusInfo_TextBox.Text = "定位数量：" + inspResult.CryInspectMes.Count.ToString() + "__NG数量：" + NG_Num.ToString();
                }
                ho_NGDieRectangle.Dispose();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ShowAllInspectRegionMes()
        {
            if (FormShowResultType == HFormShowResultType.检测结果)
            {
                hWindow_main.ClearROI();

                if (globalInspectResult != null && globalInspectResult.CryInspectMes != null && globalMatchResultCol.CryInspectPoints.Count > 0)
                {
                    hWindow_main.ClearROI();
                    CryMatchPoint cryMatchPoint;
                    HTuple mat2d = new HTuple();

                    HObject affDefect = new HObject();
                    foreach (CryInspectMes item in globalInspectResult.CryInspectMes)
                    {
                        cryMatchPoint = item.mCryInspectPoint.GetSelectMatchData(globalInspectItem.inspectItemParam.FollowMatchName);
                        mat2d.Dispose();
                        HOperatorSet.VectorAngleToRigid(cryMatchPoint.ModelLocalRow, cryMatchPoint.ModelLocalCol, cryMatchPoint.ModelLocalAngle, cryMatchPoint.Row, cryMatchPoint.Col, cryMatchPoint.Angle, out mat2d);

                        affDefect.Dispose();
                        HOperatorSet.AffineTransRegion(item.CryDefectArea, out affDefect, mat2d, "nearest_neighbor");
                        hWindow_main.DispObj(affDefect, ViewWindow.iColor.red);

                    }

                    HOperatorSet.SetLineWidth(hWindow_main.HalconWindow, 5);
                    hWindow_main.DispObj(ho_ALLNGDieRectangle, ViewWindow.iColor.orange);
                    HOperatorSet.SetLineWidth(hWindow_main.HalconWindow, 1);

                    mat2d.Dispose();

                    affDefect.Dispose();
                    hWindow_main.DispObj(ho_DieRectangle, ViewWindow.iColor.red);
                }

            }


        }


        private void UpdateListBox_Chips(InspectResult inspResult)
        {
            try
            {
                listBox_Chips.Items.Clear();
                for (int i = 0; i < inspResult.CryInspectMes.Count(); i++)
                {
                    string itemString = "";
                    int row = (int)inspResult.CryInspectMes[i].MatchRow;
                    int col = (int)inspResult.CryInspectMes[i].MatchColumn;
                    itemString = string.Format("[{0}],{1},{2}", i + 1, row, col);
                    listBox_Chips.Items.Add(itemString);
                }
            }
            catch (Exception ex)
            {
             
            }
        }
   
        public void UpdateInspectObj(VisionInspectPlat plat, List<string> imgPaths, double AlginRow = 0, double AlignCol = 0)
        {
            globalInspectItem = null;
            if (globalInspectResult!=null)
            {
                globalInspectResult.DisposeData();
            }
            foreach (var item in globalInspectResults)
            {
                item.DisposeData();
            }
            if (globalInspectPlat != null)
            {
                globalInspectPlat.DisposeData();
            }


            globalInspectPlat = plat;
            LoadForm(imgPaths, AlginRow, AlignCol);
        }
        public void LoadForm(List<string> imgPaths, double AlginRow = 0, double AlignCol = 0)
        {
            if (globalInspectPlat.isInitSuccessful)
            {
                cbx_curInspectItem.Items.Clear();
                foreach (var item in globalInspectPlat.InspectItems)
                {
                    if (item.inspectItemParam.UseToInspect)
                    {
                        cbx_curInspectItem.Items.Add(item.InspectItemName);
                    }
                }
                InspImage_Button.Enabled = true;
                Analyse_Button.Enabled = true;
                Inspection_Button.Enabled = true;
                Location_Button.Enabled = true;
            }
            else
            {
                InspImage_Button.Enabled = false;
                Analyse_Button.Enabled = false;
                Inspection_Button.Enabled = false;
                Location_Button.Enabled = false;
            }
            PicturePath.Clear();
            PictureName.Clear();
            cbx_AllImage.Items.Clear();
            foreach (var item in imgPaths)
            {
                FileInfo fi = new FileInfo(item);
                if (fi.Extension == ".bmp" || fi.Extension == ".hobj" || fi.Extension == ".raw")
                {
                    this.cbx_AllImage.Items.Add(fi.Name);
                    PicturePath.Add(fi.FullName);
                    PictureName.Add(fi.Name);

                }
            }

            //如果数量与检测项数量能对应，就将传入的图像进行分组，根据顺序
            List<string> imageGroup = new List<string>();
            int itemNum = globalInspectPlat.inspectPlatParam.InspectItemNum;
            ImageGroups.Clear();
            foreach (var item in PictureName)
            {
                imageGroup.Add(item);
                if (imageGroup.Count == itemNum)
                {
                    ImageGroups.Add(imageGroup);
                    imageGroup = new List<string>();
                }
            }

            cbx_ImageGroups.Items.Clear();
            for (int i = 0; i < ImageGroups.Count; i++)
            {
                cbx_ImageGroups.Items.Add("组" + i.ToString());
            }

            cbx_curInspectItem.SelectedIndex = -1;


            //得到一个Die的外矩形框的中心的坐标，以此坐标去绘制矩形，排除模板轮廓的中心的影响
            HTuple hv_DieRectHomMat2D = new HTuple();
            HTuple hv_DieCenterX = new HTuple(), hv_DieCenterY = new HTuple();

            this.cbx_AllImage.SelectedIndex = 0;
            if (lbx_imagePath.Items.Count > 0)
            {
                lbx_imagePath.SelectedIndex = -1;
                lbx_imagePath.SelectedIndex = 0;
            }
        
            if (AlginRow != 0 || AlignCol != 0)
            {
                double row;
                double col;
                double angle;

                globalInspectPlat.GetMatchModelLoca(globalInspectItem.inspectItemParam.FollowMatchName, out row, out col, out angle);

                hv_DieRectHomMat2D.Dispose();
                HOperatorSet.VectorAngleToRigid(row, col, 0, AlginRow, AlignCol, 0, out hv_DieRectHomMat2D);
                hv_DieCenterX.Dispose(); hv_DieCenterY.Dispose();
                HOperatorSet.AffineTransPoint2d(hv_DieRectHomMat2D, globalInspectPlat.inspectPlatParam.CryImgHeight / 2, globalInspectPlat.inspectPlatParam.CryImgWidth / 2, out hv_DieCenterX, out hv_DieCenterY);
                HOperatorSet.GenRectangle2(out ho_MarkFrameRegion, hv_DieCenterX, hv_DieCenterY, 0, globalInspectPlat.inspectPlatParam.CryImgWidth / 2 + 10, globalInspectPlat.inspectPlatParam.CryImgHeight / 2 + 10);

                hWindow_main.DispObj(ho_MarkFrameRegion, ViewWindow.iColor.red);

            }
            hv_DieRectHomMat2D.Dispose();
            hv_DieCenterX.Dispose();
            hv_DieCenterY.Dispose();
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
        public void dev_display_shape_matching_results(HObject modelRegion, Color hv_Color,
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

                    hWindow_main.DispObj(modelRegion, hv_Color);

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
                            HOperatorSet.AffineTransContourXld(modelRegion, out ho_ContoursAffinTrans,
                                hv_HomMat2DTranslate);
                            HOperatorSet.SetLineWidth(hWindow_main.HalconWindow, 3);
                            hWindow_main.DispObj(ho_ContoursAffinTrans, hv_Color);
                            HOperatorSet.SetLineWidth(hWindow_main.HalconWindow, 1);
                            //HOperatorSet.DispObj(ho_ContoursAffinTrans, windHandle);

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

        /// <summary>
        /// 彩图转三通道，灰度图
        /// </summary>
        /// <param name="rgbImg">彩色图</param>
        /// <param name="imgRed"></param>
        /// <param name="imgGreen"></param>
        /// <param name="imgBlue"></param>
        /// <param name="imgGray"></param>
        public void RgbToGray(HObject rgbImg, out HObject imgRed, out HObject imgGreen, out HObject imgBlue, out HObject imgGray)
        {
            HOperatorSet.GenEmptyObj(out imgRed);
            HOperatorSet.GenEmptyObj(out imgGreen);
            HOperatorSet.GenEmptyObj(out imgBlue);
            HOperatorSet.GenEmptyObj(out imgGray);

            imgRed.Dispose(); imgGreen.Dispose(); imgBlue.Dispose();
            HOperatorSet.Decompose3(rgbImg, out imgRed, out imgGreen, out imgBlue);
            imgGray.Dispose();
            HOperatorSet.Rgb1ToGray(rgbImg, out imgGray);
        }

        private void btn_goDirect_Click(object sender, EventArgs e)
        {
            if (Directory.Exists(txt_dieImagePath.Text.Trim()))
            {
                string folderPath = txt_dieImagePath.Text.Trim();

                // 验证路径是否存在  
                if (System.IO.Directory.Exists(folderPath))
                {
                    // 使用Process.Start方法打开文件夹  
                    System.Diagnostics.Process.Start("explorer.exe", folderPath);
                }
                else
                {
                    Directory.CreateDirectory(folderPath);
                }
            }
        }

        private void btn_configOtherMatch_Click(object sender, EventArgs e)
        {
            FormGetCryImg form = new FormGetCryImg(globalInspectPlat, globalInspectItem, ho_DispImage, clickPos.Y, clickPos.X);
            form.ShowDialog();
        }

        private void cbx_matchResultType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
