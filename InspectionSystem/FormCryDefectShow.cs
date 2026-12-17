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
    public partial class FormCryDefectShow : Form
    {
        public enum ShowRegionType
        {
            原始卡通区,
            缩放卡通区
        }

    

     
        public FormCryDefectShow(VisionInspectPlat inspectPlat,List<HObject> inspectImg)
        {
            InitializeComponent();
            globalInspectPlat = inspectPlat;
            InspectImgs = inspectImg;
            Init();
        }

        public void ShowCryMes(CryInspectMes inspectMes, List<VariaCryImage> CryImages, CryInspectPoint cryInspectPoint, int iSelectedDieIndex_)
        {
            globalInspectMes = inspectMes;
            SelectedDieIndex = iSelectedDieIndex_;
          
            GetSelectDieLoca();
            globalInspectCryImage = inspectMes.CryImages[lbx_inspectItem.SelectedIndex];
            globalCryInspectPoint = cryInspectPoint;
            pnl_imageTypes.Controls.Clear();
            for (int i = 0; i < globalInspectCryImage.CryImages.Count; i++)
            {
                RadioButton radioButton = new RadioButton();
                radioButton.Text = ((ImageType)i).ToString();
                radioButton.Width = 50;
                radioButton.Location = new Point(10 + radioButton.Width * i, 10);
                if ((ImageType)i == CurImageChannelShow)//默认显示原图
                {
                    radioButton.Checked = true;
                }
                radioButton.CheckedChanged += imageType_CheckedChanged; ;
                pnl_imageTypes.Controls.Add(radioButton);
            }
            hWindow_main.DispImage(globalInspectCryImage.CryImages[0]);

            if (CryResultShow!=null)
            {
                CryResultShow.ClearMes();
            }

            Inspection_Button_Click(null, null);
        }
        #region 变量
        /// <summary>
        /// 用来显示的卡通图
        /// </summary>
        HObject ho_ColorImg = new HObject();

        /// <summary>
        /// 多道光的图像
        /// </summary>
        List<HObject> InspectImgs;

        CryInspectMes globalInspectMes;

        VariaCryImage globalInspectCryImage;
    
        //全局检测台对象
        VisionInspectPlat globalInspectPlat;
        //当前检测项
        VisionInspectItem globalInspectItem;
        
        VisionInspectDieType globalInspectDieType;
        VisionInspectDie globalInspectDie;
    
        
        /// <summary>
        /// 当前项的检测结果
        /// </summary>
        List<InspectResult> globalInspectResults = new List<InspectResult>();
        /// <summary>
        /// 当前项的检测结果
        /// </summary>
        InspectResult globalInspectResult = new InspectResult();


     
        ///// <summary>
        ///// 单颗晶粒的匹配信息
        ///// </summary>
        //MatchMeths.MatchResult singleMatchResult = new MatchMeths.MatchResult();


        CryInspectPoint globalCryInspectPoint;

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
        /// 当前显示图像通道
        /// </summary>
        ImageType CurImageChannelShow = ImageType.原图;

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
        HObject CryRectangle = new HObject();
        HObject emptyRegion=new HObject();


        HTuple isEqual=new HTuple();

        Point ClickPoint = new Point();

        #endregion

        private void GetSelectDieLoca()
        {
            if (globalInspectResult != null)
            {
                globalInspectResult.DisposeData();
            }

            globalInspectResult = new InspectResult();
 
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


                lbx_inspectItem.Items.Clear();
                foreach (var item in globalInspectPlat.InspectItems)
                {
                    if (item.inspectItemParam.UseToInspect)
                    {
                        lbx_inspectItem.Items.Add(item.InspectItemName);
                    }
                }
         
                tbc_defectMeths.TabPages.Clear();
                CryResultShow = new FormCryResultShow();
                CryResultShow.Dock = DockStyle.Fill;
                CryResultShow.Show();
                gbx_resultShow.Controls.Add(CryResultShow);

                lbx_inspectItem.SelectedIndex = -1;
                lbx_inspectItem.SelectedIndex = 0; 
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
                HTuple hv_Width = new HTuple(), hv_Height = new HTuple();
                ho_ColorImg.Dispose();
                HOperatorSet.ReadImage(out ho_ColorImg, globalInspectItem.InspectItemPath + "\\" + "ColorFul.bmp");
                hv_Height.Dispose();hv_Width.Dispose();
                HOperatorSet.GetImageSize(ho_ColorImg, out hv_Width, out hv_Height);
                HOperatorSet.SetPart(ColorImg_hWind.HalconWindow, 0, 0, hv_Height - 1, hv_Width - 1);
                HOperatorSet.DispObj(ho_ColorImg, ColorImg_hWind.HalconWindow);
                hv_Width.Dispose();
                hv_Height.Dispose();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.TargetSite + ex.StackTrace + ex.Message);
            }
        }


        #region 主按钮
        private void InspImage_Button_Click(object sender, EventArgs e)
        {
            if (globalInspectItem != null)
            {
                FormItemsInspectParamSet formItemsInspectParamSet = new FormItemsInspectParamSet(globalInspectItem, globalInspectPlat);
                formItemsInspectParamSet.Show();
            }
            else
            {
                MessageBox.Show("请选择检测项后继续");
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
                for (int i = 0; i < gbx_inspectRegion.Controls.Count; i++)
                {
                    RadioButton radioButton = (RadioButton)gbx_inspectRegion.Controls[i];
                    if (radioButton.Text == "重置")
                    {
                        radioButton.Checked = true;
                    }
                }
                foreach (var item in globalInspectResults)
                {
                    item.DisposeData();
                }
                globalInspectResults = new List<InspectResult>();
                if (globalInspectResult!=null)
                {
                    globalInspectResult.DisposeData();
                }
                
                //清除之前的数据信息
                GetSelectDieLoca();
                InspectRunStatus status = globalInspectPlat.StartSingleInspect(InspectImgs, globalCryInspectPoint, out globalInspectResults);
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
                    if (globalInspectResult != null && globalInspectResult.CryInspectMes.Count > 0)
                    {
                        globalInspectMes = globalInspectResult.CryInspectMes[0];
                        globalInspectCryImage = globalInspectMes.CryImages[0];
                        dispImg = globalInspectCryImage.CryImages[0];
                        hWindow_main.DispImage(globalInspectCryImage.CryImages[(int)CurImageChannelShow]);

                        hWindow_main.ClearROI();

                        hWindow_main.DispObj(globalInspectMes.CryDefectArea, ViewWindow.iColor.red);
                        SelectDefectRegion.Dispose();
                        SelectDefectRegion.GenEmptyObj();
                        HObject tran;
                        HOperatorSet.Union2(SelectDefectRegion, globalInspectMes.CryDefectArea, out tran);
                        SelectDefectRegion.Dispose();
                        SelectDefectRegion = tran;

                        DefectMesShow();

                        if (globalInspectMes.Result)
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
                            StatusInfo_TextBox.AppendText(globalInspectMes.CryNGLoca + ":" + globalInspectMes.CryNGReason.ToString());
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

                hWindow_main.ClearROI();
                CryMatchPoint cryMatchPoint = globalCryInspectPoint.GetSelectMatchData(globalInspectItem.inspectItemParam.FollowMatchName);
                int color;
                HObject model = globalInspectPlat.GetMatchShapeModelContour(globalInspectItem.inspectItemParam.FollowMatchName, out color);
                dev_display_shape_matching_results(model, "red", new List<double>() { cryMatchPoint.Row }, new List<double>() { cryMatchPoint.Col }, new List<double>() { cryMatchPoint.Angle }, 1, 1, 0, hWindow_main.HalconWindow);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        #endregion
        #region 切换
        private void imageType_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton radioButton = (RadioButton)sender;
            if (radioButton.Checked)
            {
                if (globalInspectCryImage != null)
                {
                    CurImageChannelShow = (ImageType)Enum.Parse(typeof(ImageType), radioButton.Text);
                    dispImg = globalInspectCryImage.CryImages[(int)CurImageChannelShow];
                    hWindow_main.DispImage(globalInspectCryImage.CryImages[(int)CurImageChannelShow]);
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
                    foreach (var item in globalInspectDie.regions)
                    {
                        if (item.RegionName == radioButton.Text)
                        {
                            hWindow_main.ClearROI();
                            ShowSelectInspectRegion( radioButton.BackColor, ShowRegionType.原始卡通区);
                            break;
                        }
                    }


                }
                else if (rbtn_cartZoomRegion.Checked)
                {
                    foreach (var item in globalInspectDie.regions)
                    {
                        if (item.RegionName == radioButton.Text)
                        {
                            hWindow_main.ClearROI();
                            ShowSelectInspectRegion( radioButton.BackColor, ShowRegionType.缩放卡通区);
                            break;
                        }
                    }
                }
            }
        }

        private void rbtn_dieType_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton radioButton = (RadioButton)sender;
            if (radioButton.Checked&& globalInspectItem != null)
            {
                globalInspectDieType = globalInspectItem.GetInspectDieType(radioButton.Text);
                if (globalInspectDieType != null)
                {
                    int count = 0;
                    int LocaX = 10;
                    int LocaY = 20;
                    int inter = 30;
                    gbx_die.Controls.Clear();
                    for (int i = 0; i < globalInspectDieType.Dies.Count; i++)
                    {
                        RadioButton radioButton1 = new RadioButton();
                        radioButton1.Text = globalInspectDieType.Dies[i].DieName;
                        radioButton1.Width = 80;
                        radioButton1.Height = 30;
                        radioButton1.BackColor = globalInspectDieType.inspectDieTypeParam.RegionColor;
                        radioButton1.CheckedChanged += rbtn_die_CheckedChanged;
                        radioButton1.Location = new Point(LocaX, LocaY + inter * count);
                        gbx_die.Controls.Add(radioButton1);
                        count++;
                        if (radioButton1.Location.Y + 60 > gbx_cartRegionShow.Height)
                        {
                            LocaX += 110;
                            count = 0;
                        }
                        if (i==0)
                        {
                            radioButton1.Checked = true;
                        }
                    }


                }
            }

        }
        private void rbtn_die_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton radioButton = (RadioButton)sender;
            if (radioButton.Checked)
            {
                globalInspectDie = globalInspectDieType.GetDie(radioButton.Text);
                if (globalInspectDie != null)
                {
                    hWindow_main.DispObj(globalInspectDie.DieArea, globalInspectDieType.inspectDieTypeParam.RegionColor);
                    int count = 0;
                    int LocaX = 10;
                    int LocaY = 20;
                    int inter = 30;
                    gbx_inspectRegion.Controls.Clear();
                    gbx_cartRegionShow.Controls.Clear();
                    tbc_defectMeths.TabPages.Clear();
                    foreach (var item in globalInspectDie.regions)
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
                    foreach (var item in globalInspectDie.regions)
                    {
                        RadioButton radioButton2 = new RadioButton();
                        radioButton2.Text = item.RegionName;
                        radioButton2.Width = 100;
                        radioButton2.Height = 30;
                        radioButton2.BackColor = item.regionParam.RegionColor;
                        radioButton2.CheckedChanged += rbtn_regionSelect_CheckedChanged;
                        radioButton2.Location = new Point(LocaX, LocaY + inter * count);
                        gbx_inspectRegion.Controls.Add(radioButton2);
                        count++;
                        if (radioButton2.Location.Y + 60 > gbx_inspectRegion.Height)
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

                }
            }
        }
        /// <summary>
        /// 要显示哪个区域的瑕疵
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void rbtn_regionSelect_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton radioButton = sender as RadioButton;
            if (radioButton.Checked == true)
            {
                if (globalInspectResult != null)
                {
                    #region
                    tbc_defectMeths.TabPages.Clear();
                    tbc_defectMeths.SelectedIndex = -1;
                    foreach (CryInspectMes item in globalInspectResult.CryInspectMes)
                    {
                        DefectDieTypeInfo dietype = item.defectDieTypeInfos.Find(s => s.Name.Equals(globalInspectDieType.DieTypeName));
                        if (dietype != null)
                        {
                            DefectDieInfo die = dietype.DieInspectInfos.Find(s => s.Name.Equals(globalInspectDie.DieName));
                            if (die!=null)
                            {
                                foreach (DefectRegion defectRegion in die.RegionInspectInfos)//区域的瑕疵
                                {
                                    if (defectRegion.Name == radioButton.Text)
                                    {
                                        curDefectRegion = defectRegion;
                                        foreach (DefectMethInfo methDefect in defectRegion.methInspectInfos)//方法的瑕疵
                                        {
                                            TabPage tabPage = new TabPage(methDefect.Name);
                                            tbc_defectMeths.TabPages.Add(tabPage);
                                            TreeView tv_defect = new TreeView();
                                            tabPage.Controls.Add(tv_defect);
                                            tv_defect.CheckBoxes = true;
                                            tv_defect.Dock = DockStyle.Fill;
                                            tv_defect.AfterCheck += Tv_defect_AfterCheck;
                                            foreach (DefectInfo defect in methDefect.defectInfos)
                                            {
                                                TreeNode treeNode = new TreeNode(defect.Name);
                                                AddDefectNode(treeNode, defect);
                                                tv_defect.Nodes.Add(treeNode);
                                            }
                                        }
                                        if (defectRegion.methInspectInfos.Count > 0)
                                        {
                                            curDefectMeth = defectRegion.methInspectInfos[0];
                                        }
                                    }
                                }
                            }
                        }
                    }
                    #endregion
                }
            }
        }
        #endregion

        /// <summary>
        /// 显示卡通图的贴图的位置
        /// </summary>
        /// <param name="matchResult"></param>
        /// <param name="regionColor"></param>
        /// <param name="showRegionType"></param>
        private void ShowSelectInspectRegion(Color regionColor, ShowRegionType showRegionType)
        {
            CartoonRegion inspectRegion = null;
            if (globalInspectItem != null)
            {
                inspectRegion = globalInspectDie.GetRegionItem(regionColor);
            }

            if (inspectRegion == null)
            {
                return;
            }

            if (showRegionType == ShowRegionType.原始卡通区)
            {
                hWindow_main.DispObj(inspectRegion.CartRegion, regionColor);
            }
            else if (showRegionType == ShowRegionType.缩放卡通区)
            {
                hWindow_main.DispObj(inspectRegion.ModifyCartRegion, regionColor);
            }
        }
        /// <summary>
        /// 检测完的瑕疵显示
        /// </summary>
        private void DefectMesShow()
        {
            if (globalInspectMes!=null)
                CryResultShow.UpdateMes(globalInspectMes.cryInspectedInfos);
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
            SelectDefectRegion.Dispose();
            HOperatorSet.GenEmptyObj(out SelectDefectRegion);
            HTuple num = new HTuple();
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
                        if (defect.DefectRegion.IsInitialized())
                        {
                            HTuple s = defect.DefectRegion.GetObjClass();
                            if (s.Length > 0 && s == "xld_cont")
                            {
                                num.Dispose();
                                HOperatorSet.CountObj(defect.DefectRegion, out num);
                                for (int a = 0; a < num; a++)
                                {
                                    selectRegion.Dispose();
                                    HOperatorSet.SelectObj(defect.DefectRegion, out selectRegion, a + 1);
                                    hWindow_main.DispObj(selectRegion);
                                }
                            }
                            else
                            {
                                HObject tran;
                                HOperatorSet.Union2(SelectDefectRegion, defect.DefectRegion, out tran);
                                SelectDefectRegion.Dispose();
                                SelectDefectRegion = tran;
                            }
                        }
                    }
                } 
            }
            hWindow_main.DispObj(SelectDefectRegion);
            num.Dispose();
            selectRegion.Dispose();
        }
        private void ShowFirstDefectRegion(TreeView parent_node, DefectMethInfo defectInfo)
        {
            SelectDefectRegion.Dispose();
            HOperatorSet.GenEmptyObj(out SelectDefectRegion);
            HTuple num = new HTuple();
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
                        if (defect.DefectRegion.IsInitialized())
                        {
                            HTuple s = defect.DefectRegion.GetObjClass();
                            if (s.Length > 0 && s == "xld_cont")
                            {
                                num.Dispose();
                                HOperatorSet.CountObj(defect.DefectRegion, out num);
                                for (int a = 0; a < num; a++)
                                {
                                    selectRegion.Dispose();
                                    HOperatorSet.SelectObj(defect.DefectRegion, out selectRegion, a + 1);
                                    hWindow_main.DispObj(selectRegion);
                                }
                            }
                            else
                            {
                                HObject tran;
                                HOperatorSet.Union2(SelectDefectRegion, defect.DefectRegion, out tran);
                                SelectDefectRegion.Dispose();
                                SelectDefectRegion = tran;
                            }
                            s.Dispose();
                        }
                      

                    }
                }
            }
            hWindow_main.DispObj(SelectDefectRegion);
            num.Dispose();
            selectRegion.Dispose();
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
            SelectDefectRegion.Dispose();
            SelectDefectRegion.GenEmptyObj();
        
            HTuple num=new HTuple();
            HTuple isEqual = new HTuple();
            HObject selectRegion=new HObject();
            HObject emptyRegion ;
        
            selectRegion.GenEmptyObj();
            HOperatorSet.GenEmptyRegion(out emptyRegion);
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
                            isEqual.Dispose();
                            HOperatorSet.TestEqualObj(defectRegion.DefectRegion, emptyRegion, out isEqual);
                            if (isEqual.Length > 0 && isEqual != 1)
                            {
                                HTuple s = defectRegion.DefectRegion.GetObjClass();
                                if (s.Length > 0 && s == "xld_cont")
                                {
                                    num.Dispose();
                                    HOperatorSet.CountObj(defectRegion.DefectRegion, out num);
                                    for (int i = 0; i < num; i++)
                                    {
                                        selectRegion.Dispose();
                                        HOperatorSet.SelectObj(defectRegion.DefectRegion, out selectRegion, i + 1);
                                        hWindow_main.DispObj(selectRegion);
                                    }
                                }
                                else
                                {
                                    HObject tran;
                                    HOperatorSet.Union2(SelectDefectRegion, defectRegion.DefectRegion, out tran);
                                    SelectDefectRegion.Dispose();
                                    SelectDefectRegion = tran;
                                }
                                break;
                            }
                        }
                        foreach (DefectInfo subDefect in defectRegion.subDefectInfos)
                        {
                            if (subDefect.Name == checkBox.Text)
                            {
                                isEqual.Dispose();
                                HOperatorSet.TestEqualObj(defectRegion.DefectRegion, emptyRegion, out isEqual);
                                if (isEqual.Length > 0 && isEqual != 1)
                                {
                                    HTuple s = subDefect.DefectRegion.GetObjClass();
                                    if (s.Length > 0 && s == "xld_cont")
                                    {
                                        num.Dispose();
                                        HOperatorSet.CountObj(defectRegion.DefectRegion, out num);
                                        for (int i = 0; i < num; i++)
                                        {
                                            selectRegion.Dispose();
                                            HOperatorSet.SelectObj(subDefect.DefectRegion, out selectRegion, i + 1);
                                            hWindow_main.DispObj(selectRegion);
                                        }
                                    }
                                    else
                                    {
                                        HObject tran;
                                        HOperatorSet.Union2(SelectDefectRegion, subDefect.DefectRegion, out tran);
                                        SelectDefectRegion.Dispose();
                                        SelectDefectRegion = tran;
                                    }
                                    break;
                                }
                            }
                        }
                    }

                   
                }
            }
            hWindow_main.DispObj(SelectDefectRegion);
            num.Dispose();
            isEqual.Dispose();
            selectRegion.Dispose();
            emptyRegion.Dispose();
        }
        private void lbx_image_SelectedIndexChanged(object sender, EventArgs e)
        {
            //listview发现点击不同的Item后，事件执行2次 //第一次是取消当前Item选中状态，导致整个ListView的SelectedIndices变为0
            //第二次才将新选中的Item设置为选中状态，SelectedIndices变为1
            //如果不加listview.SelectedIndices.Count>0判断，将导致获取listview.Items[]索引超界的异常
            if (lbx_inspectItem.SelectedIndices != null && lbx_inspectItem.SelectedIndices.Count > 0)
            {
                SelectDefectRegion.Dispose();
                SelectDefectRegion.GenEmptyObj();

                globalInspectPlat.GetInspectItem(lbx_inspectItem.SelectedItem.ToString(), out globalInspectItem);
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
                   
                    for (int i = 0; i < globalInspectItem.dieTypes.Count; i++)
                    {
                        RadioButton radioButton1 = new RadioButton();
                        radioButton1.Text = globalInspectItem.dieTypes[i].DieTypeName;
                        radioButton1.Width = 80;
                        radioButton1.Height = 30;
                        radioButton1.BackColor = globalInspectItem.dieTypes[i].inspectDieTypeParam.RegionColor;
                        radioButton1.CheckedChanged += rbtn_dieType_CheckedChanged;
                        radioButton1.Location = new Point(LocaX, LocaY + inter * count);
                        gbx_dieType.Controls.Add(radioButton1);
                        count++;
                        if (radioButton1.Location.Y + 60 > gbx_cartRegionShow.Height)
                        {
                            LocaX += 110;
                            count = 0;
                        }
                        if (i==0)
                        {
                            radioButton1.Checked = true;
                        }
                    }
                    ShowImg1();

                    if (globalInspectResults != null)
                    {
                        globalInspectResult = globalInspectResults.Find(s => s.InspectItemName == globalInspectItem.InspectItemName);
                        if (globalInspectResult!=null)
                        {
                            globalInspectMes = globalInspectResult.CryInspectMes.First();
                            HObject tran;
                            HOperatorSet.Union2(SelectDefectRegion, globalInspectMes.CryDefectArea, out tran);
                            SelectDefectRegion.Dispose();
                            SelectDefectRegion = tran;
                            globalInspectCryImage = globalInspectMes.CryImages[0];
                            if (globalInspectMes != null)
                            {
                                hWindow_main.DispImage(globalInspectCryImage.CryImages[(int)CurImageChannelShow]);
                                DefectMesShow();
                                hWindow_main.DispObj(globalInspectMes.CryDefectArea, ViewWindow.iColor.red);
                            }
                        }
                    }
                 
                }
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
                if (globalInspectDie != null)
                {
                    inspectRegion = globalInspectDie.GetRegionItem(curDefectRegion.Name);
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
                        area.Dispose();
                        row.Dispose();
                        col.Dispose();
                        num.Dispose();
                    }

                }

                dtgv_defectDataPreview.Rows.Clear();
                foreach (var item in defectRegionDatas)
                {
                    dtgv_defectDataPreview.Rows.Add(new object[] { item.TypeName, item.Value, item.Unit });
                }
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
                    FormMatchParam formMatchParam = new FormMatchParam(globalInspectPlat.globalMatchMeths);
                    formMatchParam.ShowDialog();
                    break;
                }

            }
        }
        private void btn_showImgH_Click(object sender, EventArgs e)
        {
            HObject imgH, imgS, imgV;
            HOperatorSet.TransFromRgb(globalInspectCryImage.CryImages[(int)ImageType.红], globalInspectCryImage.CryImages[(int)ImageType.绿], globalInspectCryImage.CryImages[(int)ImageType.蓝], out imgH, out imgS, out imgV, "hsv");
            hWindow_main.DispImage(imgH);
            imgH.Dispose();
            imgS.Dispose();
            imgV.Dispose();
        }
        private void btn_showImgS_Click(object sender, EventArgs e)
        {
            HObject imgH, imgS, imgV;
            HOperatorSet.TransFromRgb(globalInspectCryImage.CryImages[(int)ImageType.红], globalInspectCryImage.CryImages[(int)ImageType.绿], globalInspectCryImage.CryImages[(int)ImageType.蓝], out imgH, out imgS, out imgV, "hsv");
            hWindow_main.DispImage(imgS);
            imgS.Dispose();
            imgH.Dispose();
            imgV.Dispose();
        }
        private void btn_showImgV_Click(object sender, EventArgs e)
        {
            HObject imgH, imgS, imgV;
            HOperatorSet.TransFromRgb(globalInspectCryImage.CryImages[(int)ImageType.红], globalInspectCryImage.CryImages[(int)ImageType.绿], globalInspectCryImage.CryImages[(int)ImageType.蓝], out imgH, out imgS, out imgV, "hsv");
            hWindow_main.DispImage(imgV);
            imgV.Dispose();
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
        public void dev_display_shape_matching_results(HObject ModelRegion, HTuple hv_Color, List<double> hv_Row, List<double> hv_Column, List<double> hv_Angle, HTuple hv_ScaleR, HTuple hv_ScaleC, HTuple hv_Model, HTuple windHandle)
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
               
                    hWindow_main.DispObj(ModelRegion, ViewWindow.iColor.red);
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
                count.Dispose();
                isInside.Dispose();
                itemDefect.Dispose();
                selectDefect.Dispose();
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
            HTuple defectWidth = new HTuple(), defectHeight = new HTuple();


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
            defectWidth.Dispose();
            HOperatorSet.RegionFeatures(DefectRegion, "rect2_len2", out defectWidth);
            str = defectWidth * 2 + 1;
            defectRegionDatas.Add(new DefectRegionData("宽度", str.ToString(), "pixel"));

            defectHeight.Dispose();
            HOperatorSet.RegionFeatures(DefectRegion, "rect2_len1", out defectHeight);
            str = defectHeight * 2 + 1;
            defectRegionDatas.Add(new DefectRegionData("长度", str.ToString(), "pixel"));
            data.Dispose();
            HOperatorSet.RegionFeatures(DefectRegion, "anisometry", out data);
            str = data;
            defectRegionDatas.Add(new DefectRegionData("几何长宽比", str.ToString(), ""));
            data.Dispose();
            HOperatorSet.RegionFeatures(DefectRegion, "circularity", out data);
            str = data;
            defectRegionDatas.Add(new DefectRegionData("圆度", str.ToString(), " "));
            data.Dispose();
            HOperatorSet.RegionFeatures(DefectRegion, "rectangularity", out data);
            str = data;
            defectRegionDatas.Add(new DefectRegionData("矩形度", str.ToString(), " "));
            data.Dispose();
            HOperatorSet.RegionFeatures(DefectRegion, "contlength", out data);
            str = data;
            defectRegionDatas.Add(new DefectRegionData("周长", str.ToString(), " "));
            data.Dispose();
            HOperatorSet.RegionFeatures(DefectRegion, "compactness", out data);
            str = data; 
            defectRegionDatas.Add(new DefectRegionData("密集度", str.ToString(), " "));
            data.Dispose();
            HOperatorSet.RegionFeatures(DefectRegion, "bulkiness", out data);
            str = data; 
            defectRegionDatas.Add(new DefectRegionData("膨胀度", str.ToString(), " "));
            data.Dispose();
            HOperatorSet.RegionFeatures(DefectRegion, "convexity", out data);
            str = data;
            defectRegionDatas.Add(new DefectRegionData("凸起度", str.ToString(), " "));
            for (int i = 0; i < defectRegionDatas.Count; i++)
            {
                HOperatorSet.SetTposition(hw_defectForm.HalconWindow, 10 * i, 0);
                HOperatorSet.WriteString(hw_defectForm.HalconWindow, defectRegionDatas[i].TypeName + defectRegionDatas[i].Value + defectRegionDatas[i].Unit);
            }

            dtgv_defectDataPreview.Rows.Clear();
            foreach (var item in defectRegionDatas)
            {
                dtgv_defectDataPreview.Rows.Add(new object[] { item.TypeName, item.Value, item.Unit });
            }

            rec1.Dispose() ;

            area.Dispose();
            row.Dispose();
            col.Dispose();
            length1.Dispose();
            length2.Dispose();
            phi.Dispose();
            imgWidth.Dispose();
            imgHeight.Dispose();
            data.Dispose();
            defectWidth.Dispose();
            defectHeight.Dispose();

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
            img.Dispose();
        }

        private void FormCryDefectShow_Load(object sender, EventArgs e)
        {

        }

        private void btn_varaitionConfig_Click(object sender, EventArgs e)
        {
            FormGoldenResultShow form = new FormGoldenResultShow(InspectImgs, globalInspectPlat, globalInspectMes);
            form.Show();
        }
    }


    public class DefectRegionData
    {
        public DefectRegionData(string typeName,string value,string unit)
        {
            TypeName = typeName;
            Value = value;
            Unit = unit;
        }
        public string TypeName = "";
        public string Value = "";
        public string Unit = "";
    }


}
