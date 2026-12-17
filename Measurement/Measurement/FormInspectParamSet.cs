using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Measurement
{
    public partial class FormInspectParamSet : Form
    {
        public FormInspectParamSet()
        {
            InitializeComponent();
        }
        public delegate void UpdateInpectItem(CowInspectItem inspectItem);

        public event UpdateInpectItem EUpdateInspectItem;

        VisionInspectPlat InspectPlat;
        CowInspectItem InspectItem;


        /// <summary>
        /// 更新参数
        /// </summary>
        Action A_UpdateInspectParam;

        /// <summary>
        /// 控件重绘
        /// </summary>
        public Action A_UIrepint;

        //界面类型
        SettingParamName m_sWindowName;

        public FormInspectParamSet(CowInspectItem inspectItem, VisionInspectPlat inspectPlat)
        {

            InitializeComponent();
            //this.TopLevel = false;

            this.InspectPlat = inspectPlat;
            this.InspectItem = inspectItem;
            try
            {
                TabSet();
                LoadInspectParam();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }
        public FormInspectParamSet(SettingParamName sWindowName, CowInspectItem inspectItem, VisionInspectPlat inspectPlat)
        {

            InitializeComponent();
            //this.TopLevel = false;

            this.InspectPlat = inspectPlat;
            this.InspectItem = inspectItem;
            this.m_sWindowName = sWindowName;
            try
            {
                TabSet();
                LoadInspectParam();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }

        #region 检测方法参数操作
        /// <summary>
        /// 加载检测项参数
        /// </summary>
        private void LoadInspectParam()
        {
            TabPage tbp_region;

            try
            {
                switch (m_sWindowName)
                {
                   
                    case SettingParamName.方法参数修改:
                        foreach (MeasureRegion item in InspectItem.regions)
                        {
                            tbp_region = new TabPage(item.RegionName);
                            FormRegionInspectParamSet formInspectRegionParam = new FormRegionInspectParamSet(m_sWindowName,InspectPlat, InspectItem, item);
                            A_UpdateInspectParam += formInspectRegionParam.SaveRegionParam;
                            formInspectRegionParam.A_UIRepaint += UIRepaint;
                            formInspectRegionParam.Dock = DockStyle.Fill;
                            tbp_region.Controls.Add(formInspectRegionParam);
                            tbc_InspectRegion.TabPages.Add(tbp_region);

                        }
                        break;
                    case SettingParamName.方法分析参数修改:
                        foreach (MeasureRegion item in InspectItem.regions)
                        {
                            tbp_region = new TabPage(item.RegionName);
                            FormRegionInspectParamSet formInspectRegionParam = new FormRegionInspectParamSet(m_sWindowName, InspectPlat, InspectItem, item);
                            A_UpdateInspectParam += formInspectRegionParam.SaveRegionParam;
                            formInspectRegionParam.A_UIRepaint += UIRepaint;
                            formInspectRegionParam.Dock = DockStyle.Fill;
                            tbp_region.Controls.Add(formInspectRegionParam);
                            tbc_InspectRegion.TabPages.Add(tbp_region);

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
        #endregion
        void UIRepaint()
        {
            if (A_UIrepint != null)
            {
                A_UIrepint();
            }
        }
        private void TabSet()
        {
            tbc_InspectRegion.DrawMode = TabDrawMode.OwnerDrawFixed;
            tbc_InspectRegion.Alignment = TabAlignment.Left;
            tbc_InspectRegion.SizeMode = TabSizeMode.Fixed;
            tbc_InspectRegion.Multiline = true;
            tbc_InspectRegion.ItemSize = new Size(60, 100);
        }
        private void tbc_InspectRegion_DrawItem(object sender, DrawItemEventArgs e)
        {
            TabControl tabControl = sender as TabControl;

            for (int i = 0; i < tabControl.TabPages.Count; i++)
            {
                MeasureRegion inspectRegion = InspectItem.GetRegionItem(tabControl.TabPages[i].Text);
                //标签背景填充颜色
                SolidBrush sb_backColor = new SolidBrush(inspectRegion.regionParam.RegionColor);
                //选中时候背景颜色
                SolidBrush sb_selectBackColor = new SolidBrush(Color.Black);
                //标签文字填充颜色
                SolidBrush sb_fontColor = new SolidBrush(Color.Black);

                StringFormat StringF = new StringFormat();
                //设置文字对齐方式        
                //StringF.Alignment = StringAlignment.Center;
                //StringF.LineAlignment = StringAlignment.Center;

                StringF.LineAlignment = StringAlignment.Center;
                StringF.Alignment = StringAlignment.Near;

                Rectangle rectangle = tabControl.GetTabRect(i);

                if (tabControl.SelectedTab == tabControl.TabPages[i])
                {
                    //绘制标签头背景颜色、边框 ->存在的问题，3D效果默认生成的边框，无法覆盖。
                    e.Graphics.FillRectangle(sb_backColor, rectangle);
                    Pen pen = new Pen(Color.Black);
                    e.Graphics.DrawRectangle(pen, rectangle);
                    e.Graphics.DrawLine(new Pen(sb_fontColor), new Point(rectangle.X, rectangle.Y + rectangle.Height + 1), new Point(rectangle.X + rectangle.Width, rectangle.Y + rectangle.Height + 1)); //额外画一条线，遮挡选中项的控件的下边框。
                }
                else
                {
                    e.Graphics.FillRectangle(sb_backColor, rectangle);
                }
                //绘制标签头文字
                e.Graphics.DrawString(tabControl.TabPages[i].Text, new Font("宋体", 15), sb_fontColor, rectangle, StringF);
            }
        }

        private void btn_paramSet_Click(object sender, EventArgs e)
        {
            try
            {
                if (A_UpdateInspectParam != null)
                {
                    A_UpdateInspectParam();
                }


                InspectItem.SaveParam();
                MessageBox.Show("保存成功");
            }
            catch (Exception ex)
            {
                MessageBox.Show("保存失败" + ex.Message);
            }
        }

        private void FormInspectParamSet_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (EUpdateInspectItem != null)
            {
                EUpdateInspectItem(InspectItem);
            }
            EUpdateInspectItem = null;
            this.Dispose();
        }
    }
}
