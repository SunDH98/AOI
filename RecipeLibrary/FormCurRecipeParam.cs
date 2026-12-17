using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using RecipeLibrary;
using PublicFuctionMeth;
using OutReportManager.Report;
using OutReportManager;
using WaferDisp;

namespace RecipeLibrary
{
    public partial class FormCurRecipeParam : Form
    {
      
        OutReportManager.FormOutReportManager reportManagerForm;
        FormExpandChipEdit formExpandChipEdit;
        OutReportManager.FormCombineCheckSet FormCombineCheckSet;
        public FormCurRecipeParam(RecipeManager.ProjectManger formProjectManger,OPTC.LightFormManager OPTCForm, OutReportManager.FormOutReportManager reportManagerForm,double mainCameraPixel, PublicFuctionMeth.MapSettingCol mapSettingCol,Func<InspectTypeData> inspectData)
        {
            InitializeComponent();
            //this.tbp_lightControlParam.Enabled = false;
            //this.formCollector = formCollector;
            this.WindowState = FormWindowState.Maximized;
            pnl_recipeManagerForm.Controls.Add(formProjectManger);
            tbp_lightControlParam.Controls.Add(OPTCForm);

            this.reportManagerForm = reportManagerForm;
            tbp_waferParam.Controls.Clear();
            EasySettingForm settingForm = new EasySettingForm(RecipeData.Instance, "配方参数");
            settingForm.TopLevel = false;
            settingForm.FormBorderStyle = FormBorderStyle.None;
            settingForm.Dock = DockStyle.Fill;
            settingForm.Show();
            tbp_waferParam.Controls.Add(settingForm);


            if (!RecipeParamModelHelper.GetRecipeModelNames(out RecipeData.Instance.recipeBasic.RecipeModelNames,out string mes))
            {
                MessageBox.Show(mes);
            }
     


            #region 卡控跟随模板
            RecipeParamModel modelParam = new RecipeParamModel(RecipeData.Instance.recipeBasic.RecipeModelName);
            bool isOK = true;
            if (modelParam.Load())
            {
                if (modelParam.OutReportHelper.outReportHelperParam.reports.Count == RecipeData.Instance.reportYeildControlMes.Count)
                {
                    for (int i = 0; i < modelParam.OutReportHelper.outReportHelperParam.reports.Count; i++)
                    {
                        if (modelParam.OutReportHelper.outReportHelperParam.reports[i].ReportNameComponent != RecipeData.Instance.reportYeildControlMes[i].ReportName)
                        {
                            isOK = false;
                            break;
                        }
                    }
                }
                else
                {
                    isOK = false;
                }

                if (!isOK)
                {
                    RecipeData.Instance.reportYeildControlMes.Clear();
                    foreach (var item in modelParam.OutReportHelper.outReportHelperParam.reports)
                    {
                        RecipeData.Instance.reportYeildControlMes.Add(new ReportYeildControlMes(item.ReportNameComponent, item.reportParam.yieldControl));
                    }
                }
                foreach (var item in modelParam.OutReportHelper.outReportHelperParam.reports)
                {
                    if (item.reportParam.isYeildControl)
                    {
                        ReportYeildControlMes reportYeildControlMes = RecipeData.Instance.reportYeildControlMes.FirstOrDefault(s => s.ReportName.Equals(item.ReportNameComponent));
                        if (reportYeildControlMes != null)
                        {
                            TabPage tbp_reportYeild = new TabPage(item.ReportNameComponent);
                            FormYeildControl formYeildControl = new FormYeildControl(reportYeildControlMes.YeildControls, item.reportDataCols);
                            formYeildControl.Dock = DockStyle.Fill;
                            tbp_reportYeild.Controls.Add(formYeildControl);
                            formYeildControl.Show();
                            tbc_reportYeildControl.TabPages.Add(tbp_reportYeild);
                            tbc_reportYeildControl.Enabled = false;
                        }
                    }
                }



            }
            else
            {
                tbc_reportYeildControl.TabPages.Clear();
                MessageBox.Show("不存在配方模版:" + RecipeData.Instance.recipeBasic.RecipeModelName);
            }

            cbx_yeildControlFollowRecipe.Checked = RecipeData.Instance.recipeBasic.ReportYeildControlFollowRecipe;
            #endregion

            formExpandChipEdit = new FormExpandChipEdit(RecipeData.Instance.cChipExpand, RecipeData.Instance.cChipExpand.expandParam.BList_ChipExpands, mapSettingCol.mMapFormatSettingForChipExpand, mainCameraPixel, inspectData);
            formExpandChipEdit.TopLevel = false;
            formExpandChipEdit.Dock = DockStyle.Fill;   
            formExpandChipEdit.Show();
            tbp_chipExpand.Controls.Add(formExpandChipEdit);

            FormCombineCheckSet = new FormCombineCheckSet(RecipeData.Instance.CombineCheckParams, mapSettingCol.mMapFormatSettingForCombineCheck);
            FormCombineCheckSet.TopLevel = false;
            FormCombineCheckSet.Dock = DockStyle.Fill;
            FormCombineCheckSet.FormBorderStyle = FormBorderStyle.None;
            FormCombineCheckSet.Show();
            tbp_combineCheck.Controls.Add(FormCombineCheckSet);


            cbx_uploadFileFollowRecipe.Checked = RecipeData.Instance.uploadPathCol.UploadDataFileFollowRecipe;

            cbx_uploadNGImageFollowRecipe.Checked = RecipeData.Instance.uploadPathCol.UploadNGImageFollowRecipe;
            ppgt_uploadCol.SelectedObject = RecipeData.Instance.uploadPathCol;

            cbx_recipeCombineParamFollow.Checked= RecipeData.Instance.RecipeCombineFileParam.EnableRecipeParam;
            ppgt_recipeCombineParam.SelectedObject = RecipeData.Instance.RecipeCombineFileParam;

            //foreach (UpLoadDataFileParam.NeedFile item in RecipeData.Instance.uploadPathCol.NeedFiles)
            //{
            //    item.PropertyChanged += Item_PropertyChanged;
            //}

        }

        private void Item_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            this.Invoke(new Action(() =>
            {
                ppgt_uploadCol.Refresh();
            })); 
          
        }

        public void UpdateRecipeParam(RecipeData recipeData)
        {
            this.BeginInvoke(new Action(() =>
            {
                tbp_waferParam.Controls.Clear();
                EasySettingForm settingForm = new EasySettingForm(recipeData, "配方参数");
                settingForm.TopLevel = false;
                settingForm.FormBorderStyle = FormBorderStyle.None;
                settingForm.Dock = DockStyle.Fill;
                settingForm.Show();
                tbp_waferParam.Controls.Add(settingForm);

                if (formExpandChipEdit!=null)
                {
                    formExpandChipEdit.UpdateForm(recipeData.cChipExpand, recipeData.cChipExpand.expandParam.BList_ChipExpands);
                }
                if (FormCombineCheckSet != null)
                {
                    FormCombineCheckSet.UpdateForm(recipeData.CombineCheckParams);
                }

                RecipeParamModel modelParam = new RecipeParamModel(RecipeData.Instance.recipeBasic.RecipeModelName);
                bool isOK = true;
                if (modelParam.Load())
                {
                    if (modelParam.OutReportHelper.outReportHelperParam.reports.Count == RecipeData.Instance.reportYeildControlMes.Count)
                    {
                        for (int i = 0; i < modelParam.OutReportHelper.outReportHelperParam.reports.Count; i++)
                        {
                            if (modelParam.OutReportHelper.outReportHelperParam.reports[i].ReportNameComponent != RecipeData.Instance.reportYeildControlMes[i].ReportName)
                            {
                                isOK = false;
                                break;
                            }
                        }
                    }
                    else
                    {
                        isOK = false;
                    }

                    if (!isOK)
                    {
                        RecipeData.Instance.reportYeildControlMes.Clear();
                        foreach (var item in modelParam.OutReportHelper.outReportHelperParam.reports)
                        {
                            RecipeData.Instance.reportYeildControlMes.Add(new ReportYeildControlMes(item.ReportNameComponent, item.reportParam.yieldControl));
                        }
                    }
                    tbc_reportYeildControl.TabPages.Clear();
                    foreach (var item in modelParam.OutReportHelper.outReportHelperParam.reports)
                    {
                        if (item.reportParam.isYeildControl)
                        {
                            ReportYeildControlMes reportYeildControlMes = RecipeData.Instance.reportYeildControlMes.FirstOrDefault(s => s.ReportName.Equals(item.ReportNameComponent));
                            if (reportYeildControlMes != null)
                            {
                                TabPage tbp_reportYeild = new TabPage(item.ReportNameComponent);
                                FormYeildControl formYeildControl = new FormYeildControl(reportYeildControlMes.YeildControls, item.reportDataCols);
                                formYeildControl.Dock = DockStyle.Fill;
                                tbp_reportYeild.Controls.Add(formYeildControl);
                                formYeildControl.Show();
                                tbc_reportYeildControl.TabPages.Add(tbp_reportYeild);
                            }
                        }
                    }

                }

                cbx_yeildControlFollowRecipe.Checked = recipeData.recipeBasic.ReportYeildControlFollowRecipe;


                cbx_uploadFileFollowRecipe.Checked = recipeData.uploadPathCol.UploadDataFileFollowRecipe;
                cbx_uploadNGImageFollowRecipe.Checked = recipeData.uploadPathCol.UploadNGImageFollowRecipe;
                ppgt_uploadCol.SelectedObject = recipeData.uploadPathCol;

            }));
        }

        private void 模板类参数配置ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormRecipeModelParam form = new FormRecipeModelParam(reportManagerForm);
            form.Show();
        }

        private void cbx_yeildControlFollowRecipe_CheckedChanged(object sender, EventArgs e)
        {
            RecipeData.Instance.recipeBasic.ReportYeildControlFollowRecipe = cbx_yeildControlFollowRecipe.Checked;
        }

        private void btn_updateReportYeild_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("是否同步配方模板"+RecipeData.Instance.recipeBasic.RecipeModelName+"的报表良率卡控？？","tisp",MessageBoxButtons.YesNo)==DialogResult.Yes)
            {
                tbc_reportYeildControl.TabPages.Clear();
                RecipeParamModel modelParam = new RecipeParamModel(RecipeData.Instance.recipeBasic.RecipeModelName);
                if (modelParam.Load())
                {
                    foreach (var item in modelParam.OutReportHelper.outReportHelperParam.reports)
                    {
                        if (item.reportParam.isYeildControl)
                        {
                            ReportYeildControlMes reportYeildControlMes = RecipeData.Instance.reportYeildControlMes.FirstOrDefault(s => s.ReportName.Equals(item.ReportNameComponent));
                            if (reportYeildControlMes != null)
                            {
                                TabPage tbp_reportYeild = new TabPage(item.ReportNameComponent);
                                FormYeildControl formYeildControl = new FormYeildControl(reportYeildControlMes.YeildControls, item.reportDataCols);
                                formYeildControl.Dock = DockStyle.Fill;
                                tbp_reportYeild.Controls.Add(formYeildControl);
                                formYeildControl.Show();
                                tbc_reportYeildControl.TabPages.Add(tbp_reportYeild);
                            }
                        }
                    }
                }
            }        
        
        }

        private void cbx_uploadNGImageFollowRecipe_CheckedChanged(object sender, EventArgs e)
        {
            RecipeData.Instance.uploadPathCol.UploadNGImageFollowRecipe = cbx_uploadNGImageFollowRecipe.Checked;
        }

        private void cbx_uploadFileFollowRecipe_CheckedChanged(object sender, EventArgs e)
        {
            RecipeData.Instance.uploadPathCol.UploadDataFileFollowRecipe = cbx_uploadFileFollowRecipe.Checked;
        }

        private void cbx_recipeCombineParamFollow_CheckedChanged(object sender, EventArgs e)
        {
            RecipeData.Instance.RecipeCombineFileParam.EnableRecipeParam = cbx_recipeCombineParamFollow.Checked;
        }
    }
}
