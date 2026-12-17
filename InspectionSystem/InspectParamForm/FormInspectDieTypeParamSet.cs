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
    public partial class FormInspectDieTypeParamSet : Form
    {
        public FormInspectDieTypeParamSet(VisionInspectPlat inspectPlat, VisionInspectItem inspectItem, VisionInspectDieType inspectDieType)
        {
            this.TopLevel = false;
            InitializeComponent();

            globalInspectItem = inspectItem;
            globalInspectPlat = inspectPlat;
            globalInspectDieType = inspectDieType;

            LoadInspectParam();

        }
        public void SaveParam()
        {
            if (A_UpdateParam != null)
            {
                A_UpdateParam();
            }
        }
        /// <summary>
        /// 加载检测项参数
        /// </summary>
        private void LoadInspectParam()
        {
    
            foreach (var item in globalInspectDieType.Dies)
            {
                TabPage tbp_die = new TabPage(item.DieName);
                FormInspectDieParamSet formInspectRegionParam = new FormInspectDieParamSet(globalInspectItem,globalInspectPlat, globalInspectDieType, item);
                A_UpdateParam += formInspectRegionParam.SaveParam;
                formInspectRegionParam.A_UIrepint += UIRepaint;
                formInspectRegionParam.Dock = DockStyle.Fill;
                formInspectRegionParam.FormBorderStyle = FormBorderStyle.None;
                formInspectRegionParam.Show();
                tbp_die.Controls.Add(formInspectRegionParam);
                tbc_InspectDieType.TabPages.Add(tbp_die);

            }
        }
        /// <summary>
        /// 检测区域对象
        /// </summary>
        VisionInspectDieType globalInspectDieType;
        VisionInspectItem globalInspectItem;
        VisionInspectPlat globalInspectPlat;
        /// <summary>
        /// 控件重绘
        /// </summary>
        public Action A_UIrepint;
        /// <summary>
        /// 更新参数
        /// </summary>
        Action A_UpdateParam;
        void UIRepaint()
        {
            if (A_UIrepint != null)
            {
                A_UIrepint();
            }
        }
        private void tbc_InspectDieType_DrawItem(object sender, DrawItemEventArgs e)
        {
            TabControl tabControl = sender as TabControl;

            for (int i = 0; i < tabControl.TabPages.Count; i++)
            {
          
                //标签背景填充颜色
                SolidBrush sb_backColor = new SolidBrush(globalInspectDieType.inspectDieTypeParam.RegionColor);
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
