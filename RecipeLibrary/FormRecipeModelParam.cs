using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PublicFuctionMeth;
using OutReportManager;


namespace RecipeLibrary
{
    public partial class FormRecipeModelParam : Form
    {
        public FormRecipeModelParam(OutReportManager.FormOutReportManager formOutReportManager)
        {
            InitializeComponent();
            RecipeParamModelHelper.Load();
            Helper = RecipeParamModelHelper.Instance;
            mFormOutReportManager = formOutReportManager;
            Init();
        }
        public FormRecipeModelParam(Func<InspectTypeData> UpdateReportTypeData)
        {
            InitializeComponent();
            RecipeParamModelHelper.Load();
            Helper = RecipeParamModelHelper.Instance;
       

            mFormOutReportManager = new FormOutReportManager(UpdateReportTypeData);
            mFormOutReportManager.Dock = DockStyle.Fill;
            mFormOutReportManager.TopLevel = false;
            mFormOutReportManager.Show();
            Init();
        }
        RecipeParamModel globalModelParam;
        RecipeParamModelHelper Helper;
        FormOutReportManager mFormOutReportManager;


        private bool FinishWork { get; set; } = false;
        public bool GetWorkState()
        {
            return FinishWork;
        }
        public void ResetWorkState()
        {
            FinishWork = false;
        }

        void Init()
        {
            lbx_paramModel.DataSource = Helper.RecipeParamModels;
        }
        void UpdateModelParam()
        {
            RecipeParamModel modelParam = new RecipeParamModel(lbx_paramModel.SelectedItem.ToString());
            modelParam.Load();
            globalModelParam = modelParam;

            tbp_reportManager.Controls.Add(mFormOutReportManager);

            mFormOutReportManager.UpdateForm(modelParam.OutReportHelper.outReportHelperParam);
            mFormOutReportManager.Refresh();

   
         
            tbp_waferParam.Controls.Clear();
            EasySettingForm settingForm = new EasySettingForm(modelParam, "配方参数");
            settingForm.TopLevel = false;
            settingForm.FormBorderStyle = FormBorderStyle.None;
            settingForm.Dock = DockStyle.Fill;
            settingForm.Show();
            tbp_waferParam.Controls.Add(settingForm);
        }

        #region 控件方法
        private void lbx_paramModel_DrawItem(object sender, DrawItemEventArgs e)
        {
            int index = e.Index;//获取当前要进行绘制的行的序号，从0开始。
            if (index != -1)
            {
                Graphics g = e.Graphics;//获取Graphics对象。
                Rectangle bound = e.Bounds;//获取当前要绘制的行的一个矩形范围。
                string text = lbx_paramModel.Items[index].ToString();//获取当前要绘制的行的显示文本。


                if ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
                {
                    //如果当前行为选中行。
                    //绘制选中时要显示的蓝色边框。
                    g.DrawRectangle(Pens.Red, bound.Left, bound.Top, bound.Width - 1, bound.Height - 1);
                    Rectangle rect = new Rectangle(bound.Left + 2, bound.Top + 2,
                                                   bound.Width - 4, bound.Height - 4);
                    //绘制选中时要显示的蓝色背景。
                    g.FillRectangle(Brushes.Blue, rect);
                    //绘制显示文本。
                    TextRenderer.DrawText(g, text, this.Font, rect, Color.Black,
                                          TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
                }
                else
                {

                    if (lbx_paramModel.Items[index].ToString() == txt_curModelName.Text)
                    {
                        //如果当前行为选中行。
                        //绘制选中时要显示的蓝色边框。
                        g.DrawRectangle(Pens.Blue, bound.Left, bound.Top, bound.Width - 1, bound.Height - 1);
                        Rectangle rect = new Rectangle(bound.Left + 2, bound.Top + 2,
                                                       bound.Width - 4, bound.Height - 4);
                        //绘制选中时要显示的蓝色背景。
                        g.FillRectangle(Brushes.Red, rect);
                        //绘制显示文本。
                        TextRenderer.DrawText(g, text, this.Font, rect, Color.Black,
                                              TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
                    }
                    else
                    {
                        //GetBrush为自定义方法，根据当前的行号来选择Brush进行绘制。
                        g.FillRectangle(Brushes.White, bound);//绘制背景色。
                        TextRenderer.DrawText(g, text, this.Font, bound, Color.Black,
                                              TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
                    }

                }
            }
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            string name = txt_name.Text.Trim();
            if (name != string.Empty)
            {
                if (!Helper.RecipeParamModels.Contains(name))
                {
                    if (cbx_copy.Checked)
                    {
                        if (lbx_paramModel.SelectedIndex != -1)
                        {
                            if (DialogResult.Yes == MessageBox.Show("是否复制" + Helper.RecipeParamModels[lbx_paramModel.SelectedIndex] + "的参数？？", "提示", MessageBoxButtons.YesNo))
                            {
                                PublicFuctionMeth.PublicFuctionMeths.CopyDir(RecipeParamModel.ParamFileDir + "\\" + Helper.RecipeParamModels[lbx_paramModel.SelectedIndex], RecipeParamModel.ParamFileDir + "\\" + name);
                                Helper.RecipeParamModels.Add(name);
                                MessageBox.Show("创建完成");
                            }   
                            else
                            {
                                MessageBox.Show("已取消创建");
                            }
                        }
                    }
                    else
                    {
                        Helper.RecipeParamModels.Add(name);
                    }

                }
                else
                {
                    MessageBox.Show("已存在同名模板");
                }
            }
            else
            {
                MessageBox.Show("未输入名称");
            }
        }

        private void btn_del_Click(object sender, EventArgs e)
        {
            if (lbx_paramModel.SelectedIndex != -1)
            {
                Helper.RecipeParamModels.RemoveAt(lbx_paramModel.SelectedIndex);
            }
        }

        private void lbx_paramModel_DoubleClick(object sender, EventArgs e)
        {
            if (lbx_paramModel.SelectedIndex != -1)
            {
                UpdateModelParam();
                txt_curModelName.Text = lbx_paramModel.SelectedItem.ToString();
            }
        }
        private void btn_save_Click(object sender, EventArgs e)
        {
            if (globalModelParam != null)
            {
                globalModelParam.Save();

            }
            FinishWork = true;
            RecipeParamModelHelper.Save();
        }
        private void FormRecipeModelParam_FormClosing(object sender, FormClosingEventArgs e)
        {
            mFormOutReportManager.Parent = null;
        }
        #endregion
    }
}
