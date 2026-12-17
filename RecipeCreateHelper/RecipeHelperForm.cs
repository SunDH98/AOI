using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CameraFactory;
using RecipeManager;
using OPTC;
using RecipeLibrary;
using HalconDotNet;



namespace RecipeCreateHelper
{
    public enum CreateRecpeMode
    {
        常规建档,
        快捷建档,
    }
    public enum WorkMode
    {
        在线模式,
        离线模式
    }
    public enum WorkStage
    {
        配方设置 = 1,
        获取图像,
        参数配置,
        保存设置
    }
    public enum 配方设置
    {
        配方创建,
        完成
    }
    public enum 获取图像
    {
        获取检测图,
        截取晶粒,
        完成
    }
    public enum 参数配置
    {
        设定检测台,
        制作定位模板,
        绘制检测区域,
        分配检测区域,
        检测效果测试,
        结果参数配置,
        完成
    }
    public enum 保存设置
    {
        检测参数保存,
        配方参数保存,
        完成
    }
   
    public partial class RecipeHelperForm : Form
    {
        #region 主程序控件
        /// <summary>
        /// 图像显示界面
        /// </summary>
        UserControl ImageDispFrom;
        /// <summary>
        /// 载台移动
        /// </summary>
        ProjectManger RecipeForm;
     
        /// <summary>
        /// 光源控制窗体
        /// </summary>
        OPTCForm LightControlForm;
        /// <summary>
        /// 运动控制卡
        /// </summary>
        MotionCard.MotionCardDevice CardDevice;
        /// <summary>
        /// 配方管理助手
        /// </summary>
        RecipeM RecipeManager;
    

        #endregion

        #region 窗体对象
        /// <summary>
        /// 晶粒抠取窗体
        /// </summary>
        InspectionSystem.FormImgReduced ImageReduced;
        /// <summary>
        /// 获取图像窗体
        /// </summary>
        FormGetImage GetImageForm;
        /// <summary>
        /// 匹配编辑窗体
        /// </summary>
        InspectionSystem.FormModelMatchManager mFormModelMatchManager;
        /// <summary>
        /// 检测方法编辑窗体
        /// </summary>
        InspectionSystem.FormInspectMethManager mFormInspectMethManager;
        /// <summary>
        /// 图像编辑窗体
        /// </summary>
        ViewWindow.ImageEditorForm mImageEditorForm;
        /// <summary>
        /// 检测区域分配
        /// </summary>
        InspectionSystem.ModelMatch mCartImageModel;
        /// <summary>
        /// 检测测试窗体
        /// </summary>
        InspectionSystem.PlayBackTest mInspectTestForm;
        /// <summary>
        /// 配方参数模板
        /// </summary>
        FormRecipeModelParam mFormRecipeModelParam;

        InspectionSystem.DefectFlow InspectConfigForm;

        FormRecipeDataShow recipeDataShowForm;
        #endregion
    
        #region 事件
        public Func<List<PublicFuctionMeth.ImageInfo>> F_GetImageList;
        public Func<bool> F_SaveMatchParamCall;
        public Func<bool> F_SavePlatParamCall;
        public Func<bool> F_CartImageSpiltCall;
        public Func<bool> F_SaveRecipeModelParamCall;
        public Func<bool> F_SaveInspectParamCall;
        public Func<bool> F_SaveRecipeParamCall;
        #endregion

        CreateRecipeHelper helper;

        public RecipeHelperForm(UserControl imageDispFrom, ProjectManger recipeForm, OPTCForm lightForm, MotionCard.MotionCardDevice cardDevice, RecipeM recipeManager,Func<List<PublicFuctionMeth.ImageInfo>> f_getImageList,WorkMode workMode)
        {
            InitializeComponent();
            ImageDispFrom = imageDispFrom;
            CardDevice = cardDevice;
 
            RecipeForm = recipeForm;
            LightControlForm = lightForm;
            RecipeManager = recipeManager;
            helper = new CreateRecipeHelper();
            F_GetImageList += f_getImageList;
      
            Init();
            trv_steps.ExpandAll();
        }

        void Init()
        {
            string[] createMode = Enum.GetNames(typeof(CreateRecpeMode));
            cbx_Mode.DataSource = createMode;

            trv_steps.Nodes.Clear();
            string[] steps = Enum.GetNames(typeof(WorkStage));
            foreach (string item in steps)
            {
                TreeNode mainNode = new TreeNode(item);
                trv_steps.Nodes.Add(mainNode);
                string[] itemSteps = new string[0];
                switch ((WorkStage)Enum.Parse(typeof(WorkStage),item))
                {
                    case WorkStage.配方设置:
                        itemSteps= Enum.GetNames(typeof(配方设置));
                        break;
                    case WorkStage.获取图像:
                        itemSteps = Enum.GetNames(typeof(获取图像));
                        break;
                    case WorkStage.参数配置:
                        itemSteps = Enum.GetNames(typeof(参数配置));
                        break;
                    case WorkStage.保存设置:
                        itemSteps = Enum.GetNames(typeof(保存设置));
                        break;
                    default:
                        break;
                }

                foreach (var items in itemSteps)
                {
                    mainNode.Nodes.Add(items);
                }
            }
        }

        #region 方法
        public void CreateRecipeModeChange(CreateRecpeMode mode)
        {
            trv_steps.Nodes.Clear();
            switch (mode)
            {
                case CreateRecpeMode.常规建档:
                    {
                        string[] steps = Enum.GetNames(typeof(WorkStage));
                        foreach (string item in steps)
                        {
                            TreeNode mainNode = new TreeNode(item);
                            trv_steps.Nodes.Add(mainNode);
                            string[] itemSteps = new string[0];
                            switch ((WorkStage)Enum.Parse(typeof(WorkStage), item))
                            {
                                case WorkStage.配方设置:
                                    itemSteps = Enum.GetNames(typeof(配方设置));
                                    break;
                                case WorkStage.获取图像:
                                    itemSteps = Enum.GetNames(typeof(获取图像));
                                    break;
                                case WorkStage.参数配置:
                                    itemSteps = Enum.GetNames(typeof(参数配置));
                                    break;
                                case WorkStage.保存设置:
                                    itemSteps = Enum.GetNames(typeof(保存设置));
                                    break;
                                default:
                                    break;
                            }

                            foreach (var items in itemSteps)
                            {
                                mainNode.Nodes.Add(items);
                            }
                        }
                    }
                    break;
                case CreateRecpeMode.快捷建档:
                    break;
                default:
                    break;
            }
        }


        public void StageChange(WorkStage stageName,int curWorkStep)
        {
            splitContainer1.Panel2.Controls.Clear();

            StepChange(stageName, helper.GetStep());
            lbl_curWorkStage.Text = stageName.ToString();
        }
        public void StepChange(WorkStage stageName,int curWorkStep)
        {
            splitContainer1.Panel2.Controls.Clear();
            switch (stageName)
            {
                case WorkStage.配方设置:
                    {
                        switch ((配方设置)curWorkStep)
                        {
                            case 配方设置.配方创建:
                                {
                                    splitContainer1.Panel2.Controls.Add(RecipeForm);
                                }
                                break;
                            case 配方设置.完成:
                                {
                                   
                                    break;
                                }
                            default:
                                break;
                        }
                        lbl_curWorkStep.Text = ((配方设置)curWorkStep).ToString();
                        break;
                    }
                case WorkStage.获取图像:
                    {
                        switch ((获取图像)curWorkStep)
                        {
                            case 获取图像.获取检测图:
                                if (helper.curRecipeData != null && GetImageForm == null)
                                {
                                    GetImageForm = new FormGetImage(ImageDispFrom, LightControlForm, CardDevice, helper.curRecipeData);
                                    GetImageForm.Dock = DockStyle.Fill;
                                    GetImageForm.TopLevel = false;
                                    GetImageForm.Show();
                                }
                                splitContainer1.Panel2.Controls.Add(GetImageForm);
                                break;
                            case 获取图像.截取晶粒:
                                if (ImageReduced == null)
                                {
                                    ImageReduced = new InspectionSystem.FormImgReduced(helper.ImageInfos);
                                    ImageReduced.FormBorderStyle = FormBorderStyle.None;
                                    ImageReduced.Dock = DockStyle.Fill;
                                    ImageReduced.TopLevel = false;
                                    ImageReduced.Show();
                                }
                                splitContainer1.Panel2.Controls.Add(ImageReduced);
                                break;
                            case 获取图像.完成:
                                {
                                
                                    break;
                                }
                            default:
                                break;
                        }
                        lbl_curWorkStep.Text = ((获取图像)curWorkStep).ToString();
                        break;
                    }
                case WorkStage.参数配置:
                    {
                        switch ((参数配置)curWorkStep)
                        {
                            case 参数配置.制作定位模板:
                                {
                                    if (mFormModelMatchManager == null)
                                    {
                                        mFormModelMatchManager = new InspectionSystem.FormModelMatchManager(helper.InspectPlat,helper.ImageInfos, helper.CryReducedImageInfos);
                                        mFormModelMatchManager.FormBorderStyle = FormBorderStyle.None;
                                        mFormModelMatchManager.Dock = DockStyle.Fill;
                                        mFormModelMatchManager.TopLevel = false;
                                        mFormModelMatchManager.Show();
                                        F_SaveMatchParamCall += mFormModelMatchManager.GetWorkState;
                                    }
                                    mFormModelMatchManager.ResetWorkState();
                                    splitContainer1.Panel2.Controls.Add(mFormModelMatchManager);
                                    break;
                                }
                            case 参数配置.设定检测台:
                                {
                                    if (mFormInspectMethManager == null)
                                    {
                                        mFormInspectMethManager = new InspectionSystem.FormInspectMethManager(helper.InspectPlat);
                                        mFormInspectMethManager.FormBorderStyle = FormBorderStyle.None;
                                        mFormInspectMethManager.Dock = DockStyle.Left;
                                        mFormInspectMethManager.TopLevel = false;
                                        mFormInspectMethManager.Show();
                                        F_SavePlatParamCall += mFormInspectMethManager.GetWorkState;
                                    }
                                    mFormInspectMethManager.ResetWorkState();
                                    splitContainer1.Panel2.Controls.Add(mFormInspectMethManager);
                                    break;
                                }
                            case 参数配置.绘制检测区域:
                                {
                                    if (mImageEditorForm == null)
                                    {
                                        mImageEditorForm = new ViewWindow.ImageEditorForm();
                                        mImageEditorForm.TopLevel = false;
                                        mImageEditorForm.FormBorderStyle = FormBorderStyle.None;
                                        mImageEditorForm.Dock = DockStyle.Fill;
                                        mImageEditorForm.Show();
                                    }
                                    List<PublicFuctionMeth.ImageInfo> oriImage = helper.CryReducedImageInfos.Where(s => s.Name.Contains("Ori_")).ToList();
                                    
                                    helper.ImgEditTool = new ViewWindow.ImageEditorTool();
                                    foreach (var item in oriImage)
                                    {
                                        helper.ImgEditTool.imageList.Add(item.Image);
                                    }
                                    for (int i = 0; i < oriImage.Count; i++)
                                    {
                                        ViewWindow.ImageEditor edit = new ViewWindow.ImageEditor(oriImage[i].Image, helper.InspectPlat.InspectItems[i].InspectItemName);
                                        //edit.image = oriImage[i].Image;
                                        foreach (var dieType in helper.InspectPlat.InspectItems[i].dieTypes)
                                        {
                                            foreach (var die in dieType.Dies)
                                            {
                                                foreach (var region in die.regions)
                                                {
                                                    if (edit.regionList.FirstOrDefault(s => s.color == region.regionParam.RegionColor) == null)
                                                    {
                                                        edit.regionList.Add(new ViewWindow.RegionInfo(region.RegionName, region.regionParam.RegionColor));
                                                    }
                                                }
                                            }

                                        }
                                        helper.ImgEditTool.imageEditorList.Add(edit);
                                    }
                                    mImageEditorForm.OpenData(helper.ImgEditTool);
                                    mImageEditorForm.Refresh();
                                    splitContainer1.Panel2.Controls.Add(mImageEditorForm);
                                    break;
                                }
                            case 参数配置.分配检测区域:
                                {
                                    if (mCartImageModel == null)
                                    {
                                        mCartImageModel = new InspectionSystem.ModelMatch(helper.InspectPlat,helper.CartImage);
                                        mCartImageModel.FormBorderStyle = FormBorderStyle.None;
                                        mCartImageModel.TopLevel = false;
                                        mCartImageModel.Show();
                                        F_CartImageSpiltCall += mCartImageModel.GetWorkState;
                                    }
                                    mCartImageModel.ResetWorkState();
                                    splitContainer1.Panel2.Controls.Add(mCartImageModel);
                                    break;
                                }
                            case 参数配置.检测效果测试:
                                {
                                    if (mInspectTestForm == null)
                                    {
                                        mInspectTestForm = new InspectionSystem.PlayBackTest(helper.InspectPlat, helper.ImageInfos, UpdateCryDistance);
                                        mInspectTestForm.FormBorderStyle = FormBorderStyle.None;
                                        mInspectTestForm.TopLevel = false;
                                        mInspectTestForm.Dock = DockStyle.Fill;
                                        mInspectTestForm.Show();
                                    }
                                    splitContainer1.Panel2.Controls.Add(mInspectTestForm);
                                    break;
                                }
                            case 参数配置.结果参数配置:
                                {
                                    if (mFormRecipeModelParam == null)
                                    {
                                        mFormRecipeModelParam = new  FormRecipeModelParam(helper.UpdateReportInspectMethType);
                                        mFormRecipeModelParam.FormBorderStyle = FormBorderStyle.None;
                                        mFormRecipeModelParam.TopLevel = false;
                                        mFormRecipeModelParam.Dock = DockStyle.Fill;
                                        mFormRecipeModelParam.Show();
                                        F_SaveRecipeModelParamCall += mFormRecipeModelParam.GetWorkState;
                                    }
                                    mFormRecipeModelParam.ResetWorkState();
                                    splitContainer1.Panel2.Controls.Add(mFormRecipeModelParam);
                                    break;
                                }
                            case 参数配置.完成:
                                {
                                 
                                    break;
                                }
                            default:
                                break;
                        }
                        lbl_curWorkStep.Text = ((参数配置)curWorkStep).ToString();
                        break;
                    }
                case WorkStage.保存设置:
                    {
                        switch ((保存设置)curWorkStep)
                        {
                            case 保存设置.检测参数保存:
                                {
                                    if (InspectConfigForm == null)
                                    {
                                        InspectConfigForm = new InspectionSystem.DefectFlow(helper.InspectPlat);
                                        InspectConfigForm.FormBorderStyle = FormBorderStyle.None;
                                        InspectConfigForm.Dock = DockStyle.Fill;
                                        InspectConfigForm.TopLevel = false;
                                        InspectConfigForm.Show();
                                        F_SaveInspectParamCall += InspectConfigForm.GetWorkState;
                                    }
                                    InspectConfigForm.ResetWorkState();
                                    splitContainer1.Panel2.Controls.Add(InspectConfigForm);
                                    break;
                                }
                            case 保存设置.配方参数保存:
                                {
                                    if (recipeDataShowForm == null)
                                    {
                                        recipeDataShowForm = new FormRecipeDataShow(LightControlForm, helper.curRecipeData);
                                        recipeDataShowForm.FormBorderStyle = FormBorderStyle.None;
                                        recipeDataShowForm.Dock = DockStyle.Fill;
                                        recipeDataShowForm.TopLevel = false;
                                        recipeDataShowForm.Show();
                                        F_SaveRecipeParamCall += recipeDataShowForm.GetWorkState;
                                    }
                                    recipeDataShowForm.ResetWorkState();
                                    splitContainer1.Panel2.Controls.Add(recipeDataShowForm);
                                    break;
                                }
                            case 保存设置.完成:
                                break;
                            default:
                                break;
                        }
                        lbl_curWorkStep.Text = ((保存设置)curWorkStep).ToString();
                        break;
                    }
                default:
                    break;
            }
        }
        public bool StepFinish(WorkStage curWorkStage,int curWorkStep)
        {
            switch (curWorkStage)
            {
                case WorkStage.配方设置:
                    {
                        switch ((配方设置)curWorkStep)
                        {
                            case 配方设置.配方创建:
                                {
                                    string name = RecipeForm.GetNewRecipe();
                                    if (name == string.Empty)
                                    {
                                        MessageBox.Show("还未新建配方名,无法进行下一步骤");
                                        return false;
                                    }
                                    helper.NewRecipeName = name;
                                    lbl_newRecipeName.Text = name;
                                    helper.curRecipeData = RecipeData.LoadItemRecipeData(RecipeManager.RecipeParamPath, name);
                                    if (helper.curRecipeData == null)
                                    {
                                        MessageBox.Show("新建配方参数无法加载," + RecipeManager.RecipeParamPath + "\\" + name + "\\Solutions\\config.xml");
                                        return false;
                                    }
                                    if (helper.InspectPlat!=null)
                                    {
                                        helper.InspectPlat.DisposeData();
                                    }
                                    helper.InspectPlat = new InspectionSystem.VisionInspectPlat(RecipeManager.RecipeParamPath, name, InspectionSystem.InspectPlatType.正检);
                                    string mes;
                                    if (!helper.InspectPlat.IsInitFinish(out mes))
                                    {
                                        MessageBox.Show("检测参数初始化失败:" + mes);
                                        return false;
                                    }
                                    
                                    return true;
                                }
                            case 配方设置.完成:
                                {
                                    return true;
                                }
                            default:
                                break;
                        }
                        return false;
                    }
                case WorkStage.获取图像:
                    {
                        switch ((获取图像)curWorkStep)
                        {
                            case 获取图像.获取检测图:
                                {
                                    if (F_GetImageList != null)
                                    {
                                        foreach (var item in helper.ImageInfos)
                                        {
                                            item.Image.Dispose();
                                        }
                                        helper.ImageInfos.Clear();

                                        List<PublicFuctionMeth.ImageInfo> imgs = F_GetImageList();
                                        foreach (var item in imgs)
                                        {
                                            helper.ImageInfos.Add(item);
                                        }
                                        if (LightControlForm != null)
                                        {
                                            helper.curRecipeData.lightConfig.lightGroupParams = LightControlForm.GetLightParam();
                                        }
                                        return true;
                                    }
                                    else
                                    {
                                        MessageBox.Show("未获取到图片列表,请进行图片的获取!");
                                    }
                                }
                                break;
                            case 获取图像.截取晶粒:
                                {
                                    if (ImageReduced==null)
                                    {
                                        return false;
                                    }
                                    helper.CryReducedImageInfos = ImageReduced.GetCryReducedInfo();
                                    return true;
                                }
                            case 获取图像.完成:
                                {
                                    return true;
                                }
                            default:
                                break;
                        }
                        return false;
                    }
                case WorkStage.参数配置:
                    {
                        switch ((参数配置)curWorkStep)
                        {
                            case 参数配置.制作定位模板:
                                {
                                    if (F_SaveMatchParamCall!=null)
                                    {
                                        helper.IsSaveMatchParam = F_SaveMatchParamCall();
                                        return true;
                                    }
                                    else
                                    {
                                        MessageBox.Show("定位模板还未制作保存!");
                                        return false;
                                    }
                                }
                            case 参数配置.设定检测台:
                                {
                                    if (F_SavePlatParamCall!=null)
                                    {
                                        helper.IsSavePlatConfigParam = F_SavePlatParamCall();
                                        LightGroupParam lightParam = helper.curRecipeData.lightConfig.lightGroupParams.Find(s => s.LightGroupType == LightGroupType.正检);
                                        if (lightParam!=null&& helper.InspectPlat.InspectItems.Count!= lightParam.lightConfigs.Count)
                                        {
                                            helper.IsSavePlatConfigParam = false;
                                            MessageBox.Show("检测项与光源数目未对应!!!检测项数:" + helper.InspectPlat.InspectItems.Count + "_光源数:" + lightParam.lightConfigs.Count);
                                            return false;
                                        }
                                        return true;
                                    }
                                    else
                                    {
                                        MessageBox.Show("检测项配置还未保存!");
                                        return false;
                                    }
                                }
                            case 参数配置.绘制检测区域:
                                {
                                    if (mImageEditorForm != null)
                                    {
                                        foreach (var item in helper.CartImage)
                                        {
                                            item.Image.Dispose();
                                        }
                                        helper.CartImage.Clear();
                                        helper.ImgEditTool = mImageEditorForm.GetResult();
                                        foreach (var item in helper.ImgEditTool.imageEditorList)
                                        {
                                            InspectionSystem.VisionInspectItem inspectItem = helper.InspectPlat.InspectItems.Find(s => s.InspectItemName.Equals(item.Name));
                                            if (inspectItem!=null)
                                            {
                                                Start:
                                                foreach (InspectionSystem.VisionInspectDieType dieType in inspectItem.dieTypes)
                                                {
                                                    foreach (InspectionSystem.VisionInspectDie die in dieType.Dies)
                                                    {

                                                        foreach (var region in die.regions)
                                                        {
                                                            ViewWindow.RegionInfo regioninfo = item.regionList.FirstOrDefault(s => s.Name.Equals(region.RegionName));
                                                            if (regioninfo == null)
                                                            {
                                                                die.RemoveRegionObj(region.RegionName);
                                                                goto Start;
                                                            }
                                                        }
                                                    }
                                                }
                                                foreach (InspectionSystem.VisionInspectDieType dieType in inspectItem.dieTypes)
                                                {
                                                    foreach (InspectionSystem.VisionInspectDie die in dieType.Dies)
                                                    {

                                                        foreach (var region in die.regions)
                                                        {
                                                            ViewWindow.RegionInfo regioninfo = item.regionList.FirstOrDefault(s => s.Name.Equals(region.RegionName));
                                                            if (regioninfo == null)
                                                            {
                                                                die.RemoveRegionObj(region.RegionName);
                                                                goto Start;
                                                            }
                                                        }
                                                    }
                                                }

                                                //foreach (var regionInfo in item.regionList)
                                                //{
                                                //    InspectionSystem.CartoonRegion region = inspectItem.regions.FirstOrDefault(s => s.RegionName.Equals(regionInfo.Name));
                                                //    if (region == null)
                                                //    {
                                                //        string mes = "";
                                                //        inspectItem.AddRegionObj(regionInfo.Name, regionInfo.color, out mes);
                                                //    }
                                                //}
                                            }
                                            helper.CartImage.Add(new PublicFuctionMeth.ImageInfo(item.Name, item.GetCartoon()));
                                        }
                                        return true;
                                    }
                                }
                                break;
                            case 参数配置.分配检测区域:
                                {
                                    if (F_CartImageSpiltCall!=null)
                                    {
                                        helper.IsCartImageSpilt = F_CartImageSpiltCall();
                                        return true;
                                    }
                                    else
                                    {
                                        MessageBox.Show("检测项配置还未保存!");
                                        return false;
                                    }
                                }
                            case 参数配置.检测效果测试:
                                {
                                    helper.IsInspectTesting = true;
                                    return true;
                                }
                            case 参数配置.结果参数配置:
                                {
                                    if (F_SaveRecipeModelParamCall != null)
                                    {
                                        helper.IsSaveRecipeModelParam = F_SaveRecipeModelParamCall();
                                        return true;
                                    }
                                    else
                                    {
                                        MessageBox.Show("配方参数还未保存!");
                                        return false;
                                    }
                                }
                            case 参数配置.完成:
                                {
                                    return true;
                                }
                               
                            default:
                                break;
                        }
                        return false;
                    }
                case WorkStage.保存设置:
                    {
                        switch ((保存设置)curWorkStep)
                        {
                            case 保存设置.检测参数保存:
                                {
                                    if (F_SaveInspectParamCall != null)
                                    {
                                        helper.IsSaveInspectParam = F_SaveInspectParamCall();
                                        return true;
                                    }
                                    else
                                    {
                                        MessageBox.Show("检测参数还未保存!");
                                        return false;
                                    }
                                }
                            case 保存设置.配方参数保存:
                                {
                                    if (F_SaveRecipeParamCall != null)
                                    {
                                        helper.IsSaveRecipeParam = F_SaveRecipeParamCall();
                                        return true;
                                    }
                                    else
                                    {
                                        MessageBox.Show("检测参数还未保存!");
                                        return false;
                                    }
                                }
                            case 保存设置.完成:
                                break;
                            default:
                                break;
                        }
                        break;
                    }
                default:
                    break;
            }
            return false;
        }
        #endregion

        #region 事件注册方法
    
        public void UpdateCryDistance(int width,int height,int rowDist,int colDist)
        {
            if (helper.curRecipeData!=null)
            {
                helper.curRecipeData.waferParam.ChipWidth = width;
                helper.curRecipeData.waferParam.ChipHeiht = height;
                helper.curRecipeData.waferParam.ChipRowDis = rowDist;
                helper.curRecipeData.waferParam.ChipColDis = colDist;

                MessageBox.Show("晶粒行间距:" + rowDist + "\r\n" + "晶粒列间距:" + colDist + "\r\n");
            }
        }


        #endregion
        private void cbx_Mode_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void RecipeHelperForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            splitContainer1.Panel2.Controls.Clear();

         
            if (mFormModelMatchManager!=null)
            {
                mFormModelMatchManager.Dispose();

            }
            if (mFormInspectMethManager!=null)
            {
                mFormInspectMethManager.Dispose();
            }
            if (mImageEditorForm!=null)
            {
                mImageEditorForm.Dispose();
            }
            if (mCartImageModel!=null)
            {
                mCartImageModel.Dispose();
            }
            if (mInspectTestForm!=null)
            {
                mInspectTestForm.Dispose();
            }
            if (mFormRecipeModelParam != null)
            {
                mFormRecipeModelParam.Dispose();
            }
            if (ImageReduced!=null)
            {
                ImageReduced.Dispose();
            }


            ImageDispFrom = null;

            RecipeForm = null;

            LightControlForm = null;
            CardDevice = null;
            RecipeManager = null;
            helper.DisposeData();




        }
        private void btn_continue_Click(object sender, EventArgs e)
        {
            string mes = "";
            int step = -1;
            if (!helper.JudgeWorkStageFinish(helper.GetStage(), out mes, ref step))
            {
                helper.SetStep(step);
                if (StepFinish(helper.GetStage(), helper.GetStep()))
                {
                    if (helper.JudgeWorkStepFinish(helper.GetStage(), helper.GetStep(), out mes))
                    {
                        helper.NextStep();
                        StepChange(helper.GetStage(), helper.GetStep());
                    }
                    else
                    {
                        MessageBox.Show(mes);
                        StepChange(helper.GetStage(), helper.GetStep());
                    }
                }
                else
                {
                    StepChange(helper.GetStage(), helper.GetStep());
                }
            }
            else
            {
                helper.NextStage();
                StepChange(helper.GetStage(), helper.GetStep());
            }
        }


        private void btn_finish_Click(object sender, EventArgs e)
        {
            if (helper.IsFinishCreateWork())
            {
                helper.SaveData();
                MessageBox.Show("已保存成功");
            }
        }

        private void trv_steps_DoubleClick(object sender, EventArgs e)
        {
            if (trv_steps.SelectedNode != null)
            {
                int index = trv_steps.SelectedNode.Index;
                int level = trv_steps.SelectedNode.Level;
                if (level==1)
                {
                    TreeNode parent_Note = trv_steps.SelectedNode.Parent;
                    int parentIndex = parent_Note.Index;
                    int parentLevel = parent_Note.Level;
                    if (helper.JudgeStep((WorkStage)parentIndex, index))
                    {
                        helper.GotoAimStep((WorkStage)parentIndex, index);
                        StepChange((WorkStage)parentIndex+1, index);
                    } 
                    else
                    {
                        MessageBox.Show("无法前往未操作步骤");
                    }
                }
                else
                {
                    if (helper.JudgeStep((WorkStage)index, 0))
                    {
                        helper.GotoAimStep((WorkStage)index, 0);
                        StepChange((WorkStage)index, 0);
                    }
                }
            }
        }

     
    }
}
