using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InspectionSystem
{
    public partial class FormInspectDieParamSet : Form
    {
        VisionInspectPlat globalInspectPlat;
        VisionInspectItem globalInspectItem;
        VisionInspectDie globalInspectDie;
        VisionInspectDieType globalInspectDieType;

        /// <summary>
        /// 控件重绘
        /// </summary>
        public Action A_UIrepint;
        /// <summary>
        /// 更新参数
        /// </summary>
        Action A_UpdateInspectParam;
        public FormInspectDieParamSet(VisionInspectItem inspectItem, VisionInspectPlat inspectPlat, VisionInspectDieType inspectDieType,VisionInspectDie inspectDie)
        {

            InitializeComponent();
            this.TopLevel = false;

            this.globalInspectPlat = inspectPlat;
            this.globalInspectItem = inspectItem;
            this.globalInspectDie = inspectDie;
            this.globalInspectDieType = inspectDieType;
            try
            {
                tbc_InspectRegion.DrawMode = TabDrawMode.OwnerDrawFixed;
                tbc_InspectRegion.Alignment = TabAlignment.Left;
                tbc_InspectRegion.SizeMode = TabSizeMode.Fixed;
                Size size = new Size(35, 100);
                tbc_InspectRegion.ItemSize = size;
                LoadDieParam();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }
        private void LoadDieParam()
        {
            TabPage tbp_region;
            foreach (CartoonRegion item in globalInspectDie.regions)
            {
                tbp_region = new TabPage(item.RegionName);
                FormRegionInspectParamSet formInspectRegionParam = new FormRegionInspectParamSet(globalInspectPlat, globalInspectItem, globalInspectDieType, globalInspectDie, item);
                A_UpdateInspectParam += formInspectRegionParam.SaveRegionParam;
                formInspectRegionParam.A_UIRepaint += UIRepaint;
                formInspectRegionParam.Dock = DockStyle.Fill;
                tbp_region.Controls.Add(formInspectRegionParam);
                tbc_InspectRegion.TabPages.Add(tbp_region);

            }
        }
        public void SaveParam()
        {
            if (A_UpdateInspectParam != null)
            {
                A_UpdateInspectParam();
            }
        }
        void UIRepaint()
        {
            if (A_UIrepint != null)
            {
                A_UIrepint();
            }
        }
        private void tbc_InspectRegion_DrawItem(object sender, DrawItemEventArgs e)
        {
            TabControl tabControl = sender as TabControl;

            for (int i = 0; i < tabControl.TabPages.Count; i++)
            {
                CartoonRegion region = globalInspectDie.GetRegionItem(tabControl.TabPages[i].Text);
                //标签背景填充颜色
                SolidBrush sb_backColor = new SolidBrush(region.regionParam.RegionColor);
                //选中时候背景颜色
                SolidBrush sb_selectBackColor = new SolidBrush(Color.Black);
                //标签文字填充颜色
                SolidBrush sb_fontColor = new SolidBrush(Color.Black);

                StringFormat StringF = new StringFormat();
                //设置文字对齐方式        
                StringF.Alignment = StringAlignment.Center;
                StringF.LineAlignment = StringAlignment.Center;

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
                e.Graphics.DrawString(tabControl.TabPages[i].Text, new Font("宋体", 10), sb_fontColor, rectangle, StringF);
            }
        }
    }
}
