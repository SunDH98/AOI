using D_AOISystem.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using InspectDataSummary;
using RecipeLibrary;

namespace D_AOISystem
{
    /// <summary>
    /// 存储所有检测窗体的对象
    /// </summary>
    public class FormCollector
    {
        public FormCollector(HW hw, RecipeManager.RecipeM recipeM, RecipeData recipeData, Machine machine)
        {
            RunMachine = machine;
            InitForm(hw, recipeM, recipeData, machine);
            recipeData.ERecipeChangeFinish += UpdateForm;
        }


        Machine RunMachine;
        public Action<RecipeData> A_UpdateRecipeParam;
        /// <summary>
        /// 报表编辑对象窗体
        /// </summary>
        public OutReportManager.FormOutReportManager formOutReportManager;



        /// <summary>
        /// 光控参数
        /// </summary>
        public OPTC.LightFormManager FormLightControlerManager;

        /// <summary>
        /// 产品所有检测结果显示窗体
        /// </summary>
        public FormSummaryOfResult formAllSummaryOfResult;

        /// <summary>
        /// 简易数目统计窗体
        /// </summary>
        public FormSimpleResultInfo formSimpleResultInfo;

        /// <summary>
        /// 配方操作窗体
        /// </summary>
        public RecipeManager.ProjectManger formProjectManger;

        /// <summary>
        /// 晶粒参数属性浏览页
        /// </summary>
        public PropertyGrid pptg_waferParam;


        /// <summary>
        /// 圆饼图显示窗体
        /// </summary>
        public WaferDisp.WaferGrid waferGrid_Main;

        /// <summary>
        /// 背检圆饼图显示窗体
        /// </summary>
        public WaferDisp.WaferGrid waferGrid_Back;
      
        /// <summary>
        /// 合档Map显示窗体
        /// </summary>
        public WaferDisp.WaferGrid waferGrid_Font;



        /// <summary>
        /// 料框配置窗体
        /// </summary>
        public MainFlow.StationForm stationForm;



        public FormImageDisp formImageDisp;

        public FormMove PlatMove;




        /// <summary>
        /// 初始化窗体
        /// </summary>
        /// <param name="recipeM"></param>
        /// <param name="recipeData"></param>
        private void InitForm(HW hw, RecipeManager.RecipeM recipeM, RecipeData recipeData, Machine machine)
        {

            formProjectManger = new RecipeManager.ProjectManger(recipeM, SaveRecipeParam, HW.Instance.systemParam.stationType == StationType.master ? true : false);
            formProjectManger.Dock = DockStyle.Fill;
            formProjectManger.Show();

            PlatMove = new FormMove();
            PlatMove.Dock = DockStyle.Fill;
            PlatMove.Show();

      


            if (HW.Instance.systemParam.stationType == StationType.master)
            {
                //hw.lightConfig.lightGroupParams = recipeData.lightConfig.lightGroupParams;
                hw.LightControlerManager.RecipeChange(recipeData.lightConfig);


                formImageDisp = new FormImageDisp(HW.Instance.MainCameraWorkOperators);
                formImageDisp.Dock = DockStyle.Fill;
                formImageDisp.Show();

                FormLightControlerManager = new OPTC.LightFormManager(hw.LightControlerManager);
                FormLightControlerManager.Dock = DockStyle.Fill;
                FormLightControlerManager.FormBorderStyle = FormBorderStyle.None;
                FormLightControlerManager.TopLevel = false;
                FormLightControlerManager.Show();
           


                pptg_waferParam = new PropertyGrid();
                pptg_waferParam.SelectedObject = recipeData.waferParam;
                pptg_waferParam.Width = 300;
                pptg_waferParam.Dock = DockStyle.Left;
                pptg_waferParam.Show();


                formOutReportManager = new OutReportManager.FormOutReportManager(machine.UpdateReportInspectMethType);
                formOutReportManager.Dock = DockStyle.Fill;
                formOutReportManager.TopLevel = false;
                formOutReportManager.Show();


                //OPTCForm = new OPTC.OPTCForm(hw.lightConfig);
                //OPTCForm.FormBorderStyle = FormBorderStyle.None;
                //OPTCForm.Dock = DockStyle.Fill;
                //OPTCForm.TopLevel = false;
                //OPTCForm.Show();

           
            

                formAllSummaryOfResult = new FormSummaryOfResult(WaferManage.Instance.GetFinishWaferList(), WaferManage.Instance.GetReadyWaferList(), hw.systemParam.ResultPath, hw.systemParam.ImageSavePath, recipeM.RecipeParamPath, hw.SaveWaferImgParam);
                formAllSummaryOfResult.Dock = DockStyle.Fill;
                formAllSummaryOfResult.Show();


                formSimpleResultInfo = new FormSimpleResultInfo();
                formSimpleResultInfo.Dock = DockStyle.Fill;
                formSimpleResultInfo.Show();

                waferGrid_Main = new WaferDisp.WaferGrid();
                waferGrid_Main.AutoSize = true;
                waferGrid_Main.Dock = System.Windows.Forms.DockStyle.Fill;
                waferGrid_Main.IsDetail = false;
                waferGrid_Main.Location = new System.Drawing.Point(4, 4);
                waferGrid_Main.Margin = new System.Windows.Forms.Padding(5);
                waferGrid_Main.Name = "waferGrid_Main";
                waferGrid_Main.Size = new System.Drawing.Size(1049, 847);
                waferGrid_Main.TabIndex = 0;
                waferGrid_Main.SetMapConfig(HW.Instance.mMapFormatSetting1);


                waferGrid_Back = new WaferDisp.WaferGrid();
                waferGrid_Back.Dock = System.Windows.Forms.DockStyle.Fill;
                waferGrid_Back.IsDetail = true;
                waferGrid_Back.Location = new System.Drawing.Point(0, 0);
                waferGrid_Back.Margin = new System.Windows.Forms.Padding(0);
                waferGrid_Back.Name = "waferGrid_Back";
                waferGrid_Back.Size = new System.Drawing.Size(935, 655);
                waferGrid_Back.TabIndex = 0;
                waferGrid_Back.SetMapConfig(HW.Instance.mMapFormatSettingBack);

              

                waferGrid_Font = new WaferDisp.WaferGrid ();
                waferGrid_Font.AutoSize = true;
                waferGrid_Font.Dock = System.Windows.Forms.DockStyle.Fill;
                waferGrid_Font.IsDetail = true;
                waferGrid_Font.Location = new System.Drawing.Point(4, 4);
                waferGrid_Font.Margin = new System.Windows.Forms.Padding(5);
                waferGrid_Font.Name = "waferGrid_Font";
                waferGrid_Font.Size = new System.Drawing.Size(1049, 847);
                waferGrid_Font.TabIndex = 0;
                waferGrid_Font.SetMapConfig(HW.Instance.mMapFormatSettingCombine);

                if (HW.Instance.systemParam.HaveTransportPlat)
                {
                    stationForm = new MainFlow.StationForm();
                    stationForm.AttachDate(machine.station, machine.cmd, machine.SetRecipeAlign, machine.SetRecipeInspect, HW.Instance.mCard.GetCassteIOState, machine.GetScanMes, machine.GetScansMes, machine.DeleteInspectFile, recipeM.RecipeList); //流程管理数据绑定
                    stationForm.Dock = DockStyle.Fill;
                    stationForm.Show();
                   
                }
            }
        }


        private void UpdateFormParam(RecipeManager.RecipeM recipeM, RecipeData recipeData)
        {
            if (HW.Instance.systemParam.stationType == StationType.master)
            {
                pptg_waferParam.SelectedObject = recipeData.waferParam;
                pptg_waferParam.Refresh();


                FormLightControlerManager.RecipeChange(recipeData.lightConfig);

            
              
                ProcessThread.MotionRunThread.MotionUpdateRecipe(HW.Instance.RecipeParam.CurrentProject);
                if (A_UpdateRecipeParam!=null)
                {
                    A_UpdateRecipeParam(recipeData);
                }
            
            }
        }

        public void UpdateForm()
        {
            UpdateFormParam(HW.Instance.RecipeParam, RecipeData.Instance);

        }

        public void SaveRecipeParam()
        {
            try
            {
                if (!RunMachine.GetInspectScanStatue())
                {
                    MessageBox.Show("载台正在移动拍摄中,请等待运动结束后再保存参数");
                    return;
                }
                HW.Save();
                RecipeData.Save(HW.Instance.RecipeParam.CurrentProject);

                Log.Info("保存配方:" + HW.Instance.RecipeParam.CurrentProject + "成功,已保存至路径:" + RecipeData.curRecipePath);

                if (HW.Instance.systemParam.stationType == StationType.master)
                {

                     HW.Instance.SetCameraConfig(RecipeData.Instance,true);

                    //先进行保存,然后再更新运行对象的配方 
                    ProcessThread.MotionRunThread.MotionSaveRecip(HW.Instance.RecipeParam.CurrentProject);
                    ProcessThread.MotionRunThread.MotionUpdateAutoRecip(HW.Instance.RecipeParam.CurrentProject);
                }

            }
            catch (Exception ex)
            {
                Log.Error("配方参数保存失败");
                Log.Exception(ex);
            }
        }
    }
}
