using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Measurement.Inspect.MethUI;

namespace Measurement
{
    public partial class FormRegionInspectParamSet : UserControl
    {
        public FormRegionInspectParamSet()
        {
            InitializeComponent();
        }

        public FormRegionInspectParamSet(VisionInspectPlat inspectPlat, CowInspectItem inspectItem, MeasureRegion cartoonRegion)
        {
            InitializeComponent();
            globalCartoonRegion = cartoonRegion;
            globalInspectItem = inspectItem;
            globalInspectPlat = inspectPlat;


            
        }
        
        public FormRegionInspectParamSet(SettingParamName sWindowName, VisionInspectPlat inspectPlat, CowInspectItem inspectItem, MeasureRegion cartoonRegion)
        {
            InitializeComponent();
            globalCartoonRegion = cartoonRegion;
            globalInspectItem = inspectItem;
            globalInspectPlat = inspectPlat;

            this.m_sWindowName = sWindowName;


        }
        /// <summary>
        /// 检测区域对象
        /// </summary>
        MeasureRegion globalCartoonRegion;
        CowInspectItem globalInspectItem;
        VisionInspectPlat globalInspectPlat;


        /// <summary>
        /// 右键打开的选项页
        /// </summary>
        TabPage tbp_openContext;
        /// <summary>
        /// 保存检测方法事件
        /// </summary>
        Action A_SaveInspectMethParam;

        /// <summary>
        /// 控件重绘事件
        /// </summary>
        public Action A_UIRepaint;

        //界面类型
        SettingParamName m_sWindowName;

        private void Init()
        {
           

            try
            {
                switch (m_sWindowName)
                {

                    case SettingParamName.方法参数修改:
                        foreach (CowInspectMethInterface item in globalCartoonRegion.InspectMeths)
                        {
                            //方法页
                            TabPage tbp_Meth = new TabPage(); 

                            if (item is Meth_LineToLineDis)
                            {
                                Meth_LineToLineDis meth_LineToLineDis = item as Meth_LineToLineDis;
                                PropertyGrid propertyGrid1 = new PropertyGrid();
                                propertyGrid1.Font = new Font("宋体", 13, FontStyle.Bold);
                                propertyGrid1.SelectedObject = meth_LineToLineDis.GetInspectParam();
                                propertyGrid1.Dock = DockStyle.Fill;
                                tbp_Meth.Controls.Add(propertyGrid1);
                                tbp_Meth.Text = meth_LineToLineDis.GetBaseParam().MethName.ToString();
                                tbc_InspectMeth.Controls.Add(tbp_Meth);

                            }
                            else if (item is Meth_Cir_One_Dimensional)
                            {
                                Meth_Cir_One_Dimensional meth_Cir_One_Dimensional = item as Meth_Cir_One_Dimensional;
                                PropertyGrid propertyGrid1 = new PropertyGrid();
                                propertyGrid1.Font = new Font("宋体", 13, FontStyle.Bold);
                                propertyGrid1.SelectedObject = meth_Cir_One_Dimensional.GetInspectParam();
                                propertyGrid1.Dock = DockStyle.Fill;
                                tbp_Meth.Controls.Add(propertyGrid1);
                                tbp_Meth.Text = meth_Cir_One_Dimensional.GetBaseParam().MethName.ToString();
                                tbc_InspectMeth.Controls.Add(tbp_Meth);
                            }
                            else if (item is Meth_CircleDistances)
                            {
                                Meth_CircleDistances meth_CircleDistances = item as Meth_CircleDistances;
                                FormFitCircleMethParam formFitLCMethParam = new FormFitCircleMethParam(globalInspectItem, meth_CircleDistances);
                                formFitLCMethParam.Show();
                                tbp_Meth.Controls.Add(formFitLCMethParam);
                                tbp_Meth.Text = meth_CircleDistances.GetBaseParam().MethName.ToString();
                                tbc_InspectMeth.Controls.Add(tbp_Meth);


                                //Meth_CircleDistances meth_CircleDistances = item as Meth_CircleDistances;
                                //PropertyGrid propertyGrid1 = new PropertyGrid();
                                //propertyGrid1.Font = new Font("宋体", 13, FontStyle.Bold);
                                //propertyGrid1.SelectedObject = meth_CircleDistances.GetInspectParam();
                                //propertyGrid1.Dock = DockStyle.Fill;
                                //tbp_Meth.Controls.Add(propertyGrid1);
                                //tbp_Meth.Text = meth_CircleDistances.GetBaseParam().MethName.ToString();
                                //tbc_InspectMeth.Controls.Add(tbp_Meth);
                            }
                            else if (item is Meth_CircularMeasure)
                            {
                                Meth_CircularMeasure meth_CircularMeasure = item as Meth_CircularMeasure;
                                PropertyGrid propertyGrid1 = new PropertyGrid();
                                propertyGrid1.Font = new Font("宋体", 13, FontStyle.Bold);
                                propertyGrid1.SelectedObject = meth_CircularMeasure.GetInspectParam();
                                propertyGrid1.Dock = DockStyle.Fill;
                                tbp_Meth.Controls.Add(propertyGrid1);
                                tbp_Meth.Text = meth_CircularMeasure.GetBaseParam().MethName.ToString();
                                tbc_InspectMeth.Controls.Add(tbp_Meth);
                            }
                            else if (item is Meth_CircularToCircularDist)
                            {
                                Meth_CircularToCircularDist meth_CircularToCircularDist = item as Meth_CircularToCircularDist;
                                PropertyGrid propertyGrid1 = new PropertyGrid();
                                propertyGrid1.Font = new Font("宋体", 13, FontStyle.Bold);
                                propertyGrid1.SelectedObject = meth_CircularToCircularDist.GetInspectParam();
                                propertyGrid1.Dock = DockStyle.Fill;
                                tbp_Meth.Controls.Add(propertyGrid1);
                                tbp_Meth.Text = meth_CircularToCircularDist.GetBaseParam().MethName.ToString();
                                tbc_InspectMeth.Controls.Add(tbp_Meth);
                            }
                            else if (item is Meth_CirLineDistMeasure)
                            {
                                Meth_CirLineDistMeasure meth_CirLineDistMeasure = item as Meth_CirLineDistMeasure;
                                PropertyGrid propertyGrid1 = new PropertyGrid();
                                propertyGrid1.Font = new Font("宋体", 13, FontStyle.Bold);
                                propertyGrid1.SelectedObject = meth_CirLineDistMeasure.GetInspectParam();
                                propertyGrid1.Dock = DockStyle.Fill;
                                tbp_Meth.Controls.Add(propertyGrid1);
                                tbp_Meth.Text = meth_CirLineDistMeasure.GetBaseParam().MethName.ToString();
                                tbc_InspectMeth.Controls.Add(tbp_Meth);
                            }
                            else if (item is Meth_PositionOffset)
                            {
                                Meth_PositionOffset meth = item as Meth_PositionOffset;
                                FormPositionOffsetSet form = new FormPositionOffsetSet(globalInspectItem, meth);
                                form.FormBorderStyle = FormBorderStyle.None;
                                form.Dock = DockStyle.Fill;
                                form.Show();
                                tbp_Meth.Controls.Add(form);
                                tbp_Meth.Text = meth.GetBaseParam().MethName.ToString();
                                tbc_InspectMeth.Controls.Add(tbp_Meth);

                            }
                            else if (item is Meth_FitLineWidth)
                            {
                                Meth_FitLineWidth meth = item as Meth_FitLineWidth;
                                FormFitLineWidthParam form = new FormFitLineWidthParam(globalInspectItem, meth);
                                form.FormBorderStyle = FormBorderStyle.None;
                                form.Dock = DockStyle.Fill;
                                form.Show();
                                tbp_Meth.Controls.Add(form);
                                tbp_Meth.Text = meth.GetBaseParam().MethName.ToString();
                                tbc_InspectMeth.Controls.Add(tbp_Meth);

                            }
                            else if (item is Meth_Line_One_Dimensional)
                            {
                                Meth_Line_One_Dimensional meth_Line_One_Dimensional = item as Meth_Line_One_Dimensional;
                                PropertyGrid propertyGrid1 = new PropertyGrid();
                                propertyGrid1.Font = new Font("宋体", 13, FontStyle.Bold);
                                propertyGrid1.SelectedObject = meth_Line_One_Dimensional.GetInspectParam();
                                propertyGrid1.Dock = DockStyle.Fill;
                                tbp_Meth.Controls.Add(propertyGrid1);
                                tbp_Meth.Text = meth_Line_One_Dimensional.GetBaseParam().MethName.ToString();
                                tbc_InspectMeth.Controls.Add(tbp_Meth);
                            }
                            else if (item is Meth_RectangleMeasure)
                            {
                                Meth_RectangleMeasure meth_RectangleMeasure = item as Meth_RectangleMeasure;
                                PropertyGrid propertyGrid1 = new PropertyGrid();
                                propertyGrid1.Font = new Font("宋体", 13, FontStyle.Bold);
                                propertyGrid1.SelectedObject = meth_RectangleMeasure.GetInspectParam();
                                propertyGrid1.Dock = DockStyle.Fill;
                                tbp_Meth.Controls.Add(propertyGrid1);
                                tbp_Meth.Text = meth_RectangleMeasure.GetBaseParam().MethName.ToString();
                                tbc_InspectMeth.Controls.Add(tbp_Meth);
                            }
                          

                        }
                        break;
                    case SettingParamName.方法分析参数修改:
                        foreach (CowInspectMethInterface item in globalCartoonRegion.InspectMeths)
                        {
                            //方法页
                            TabPage tbp_Meth = new TabPage();

                            if (item is Meth_LineToLineDis)
                            {
                                Meth_LineToLineDis meth_LineToLineDis = item as Meth_LineToLineDis;
                                PropertyGrid propertyGrid1 = new PropertyGrid();
                                propertyGrid1.Font = new Font("宋体", 13, FontStyle.Bold);
                                propertyGrid1.SelectedObject = meth_LineToLineDis.GetJudgeParam ();
                                propertyGrid1.Dock = DockStyle.Fill;
                                tbp_Meth.Controls.Add(propertyGrid1);
                                tbp_Meth.Text = meth_LineToLineDis.GetBaseParam().MethName.ToString();
                                tbc_InspectMeth.Controls.Add(tbp_Meth);

                            }
                            else if (item is Meth_Cir_One_Dimensional)
                            {
                                Meth_Cir_One_Dimensional meth_Cir_One_Dimensional = item as Meth_Cir_One_Dimensional;
                                PropertyGrid propertyGrid1 = new PropertyGrid();
                                propertyGrid1.Font = new Font("宋体", 13, FontStyle.Bold);
                                propertyGrid1.SelectedObject = meth_Cir_One_Dimensional.GetJudgeParam ();
                                propertyGrid1.Dock = DockStyle.Fill;
                                tbp_Meth.Controls.Add(propertyGrid1);
                                tbp_Meth.Text = meth_Cir_One_Dimensional.GetBaseParam().MethName.ToString();
                                tbc_InspectMeth.Controls.Add(tbp_Meth);
                            }
                            else if (item is Meth_CircleDistances)
                            {
                                Meth_CircleDistances meth_CircleDistances = item as Meth_CircleDistances;
                                PropertyGrid propertyGrid1 = new PropertyGrid();
                                propertyGrid1.Font = new Font("宋体", 13, FontStyle.Bold);
                                propertyGrid1.SelectedObject = meth_CircleDistances.GetJudgeParam ();
                                propertyGrid1.Dock = DockStyle.Fill;
                                tbp_Meth.Controls.Add(propertyGrid1);
                                tbp_Meth.Text = meth_CircleDistances.GetBaseParam().MethName.ToString();
                                tbc_InspectMeth.Controls.Add(tbp_Meth);
                            }
                            else if (item is Meth_CircularMeasure)
                            {
                                Meth_CircularMeasure meth_CircularMeasure = item as Meth_CircularMeasure;
                                PropertyGrid propertyGrid1 = new PropertyGrid();
                                propertyGrid1.Font = new Font("宋体", 13, FontStyle.Bold);
                                propertyGrid1.SelectedObject = meth_CircularMeasure.GetJudgeParam ();
                                propertyGrid1.Dock = DockStyle.Fill;
                                tbp_Meth.Controls.Add(propertyGrid1);
                                tbp_Meth.Text = meth_CircularMeasure.GetBaseParam().MethName.ToString();
                                tbc_InspectMeth.Controls.Add(tbp_Meth);
                            }
                            else if (item is Meth_CircularToCircularDist)
                            {
                                Meth_CircularToCircularDist meth_CircularToCircularDist = item as Meth_CircularToCircularDist;
                                PropertyGrid propertyGrid1 = new PropertyGrid();
                                propertyGrid1.Font = new Font("宋体", 13, FontStyle.Bold);
                                propertyGrid1.SelectedObject = meth_CircularToCircularDist.GetJudgeParam ();
                                propertyGrid1.Dock = DockStyle.Fill;
                                tbp_Meth.Controls.Add(propertyGrid1);
                                tbp_Meth.Text = meth_CircularToCircularDist.GetBaseParam().MethName.ToString();
                                tbc_InspectMeth.Controls.Add(tbp_Meth);
                            }
                            else if (item is Meth_CirLineDistMeasure)
                            {
                                Meth_CirLineDistMeasure meth_CirLineDistMeasure = item as Meth_CirLineDistMeasure;
                                PropertyGrid propertyGrid1 = new PropertyGrid();
                                propertyGrid1.Font = new Font("宋体", 13, FontStyle.Bold);
                                propertyGrid1.SelectedObject = meth_CirLineDistMeasure.GetJudgeParam ();
                                propertyGrid1.Dock = DockStyle.Fill;
                                tbp_Meth.Controls.Add(propertyGrid1);
                                tbp_Meth.Text = meth_CirLineDistMeasure.GetBaseParam().MethName.ToString();
                                tbc_InspectMeth.Controls.Add(tbp_Meth);
                            }
                            else if (item is Meth_PositionOffset)
                            {
                                Meth_PositionOffset meth = item as Meth_PositionOffset;
                                PropertyGrid propertyGrid1 = new PropertyGrid();
                                propertyGrid1.Font = new Font("宋体", 13, FontStyle.Bold);
                                propertyGrid1.SelectedObject = meth.GetJudgeParam();
                                propertyGrid1.Dock = DockStyle.Fill;
                                tbp_Meth.Controls.Add(propertyGrid1);
                                tbp_Meth.Text = meth.GetBaseParam().MethName.ToString();
                                tbc_InspectMeth.Controls.Add(tbp_Meth);
                            }
                            else if (item is Meth_Line_One_Dimensional)
                            {
                                Meth_Line_One_Dimensional meth_Line_One_Dimensional = item as Meth_Line_One_Dimensional;
                                PropertyGrid propertyGrid1 = new PropertyGrid();
                                propertyGrid1.Font = new Font("宋体", 13, FontStyle.Bold);
                                propertyGrid1.SelectedObject = meth_Line_One_Dimensional.GetJudgeParam ();
                                propertyGrid1.Dock = DockStyle.Fill;
                                tbp_Meth.Controls.Add(propertyGrid1);
                                tbp_Meth.Text = meth_Line_One_Dimensional.GetBaseParam().MethName.ToString();
                                tbc_InspectMeth.Controls.Add(tbp_Meth);
                            }
                            else if (item is Meth_RectangleMeasure)
                            {
                                Meth_RectangleMeasure meth_RectangleMeasure = item as Meth_RectangleMeasure;
                                PropertyGrid propertyGrid1 = new PropertyGrid();
                                propertyGrid1.Font = new Font("宋体", 13, FontStyle.Bold);
                                propertyGrid1.SelectedObject = meth_RectangleMeasure.GetJudgeParam ();
                                propertyGrid1.Dock = DockStyle.Fill;
                                tbp_Meth.Controls.Add(propertyGrid1);
                                tbp_Meth.Text = meth_RectangleMeasure.GetBaseParam().MethName.ToString();
                                tbc_InspectMeth.Controls.Add(tbp_Meth);
                            }


                        }
                        break;

                    default:
                        break;
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.StackTrace + ex.Message);

            }


            
        }

        public void SaveRegionParam()
        {

            if (A_SaveInspectMethParam != null)
            {
                A_SaveInspectMethParam();
            }
        }

        private void FormRegionInspectParamSet_Load(object sender, EventArgs e)
        {
            Init();
        }
    }
}
