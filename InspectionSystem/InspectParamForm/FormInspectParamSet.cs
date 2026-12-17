using HalconDotNet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace InspectionSystem
{
    public partial class FormInspectParamSet : Form
    {
        public FormInspectParamSet()
        {
            InitializeComponent();
        }

        public delegate void UpdateInpectItem(VisionInspectItem inspectItem);

        public event UpdateInpectItem EUpdateInspectItem;

        VisionInspectPlat InspectPlat;
        VisionInspectItem InspectItem;


        /// <summary>
        /// 更新参数
        /// </summary>
        Action A_UpdateInspectParam;

        /// <summary>
        /// 控件重绘
        /// </summary>
        public Action A_UIrepint;
        public FormInspectParamSet(VisionInspectItem inspectItem, VisionInspectPlat inspectPlat)
        {

            InitializeComponent();
            this.TopLevel = false;
        
            this.InspectPlat = inspectPlat;
            this.InspectItem = inspectItem;
            try
            {
                if (!File.Exists(inspectItem.InspectItemPath + "\\" + "ColorFul.bmp"))
                {
                    MessageBox.Show("未找到卡通图，请检查是否对区域进行创建后重试!");
                    return;
                }
                ptb_modelImg.ImageLocation = inspectItem.InspectItemPath + "\\" + "ColorFul.bmp";
                tbc_InspectRegion.DrawMode = TabDrawMode.OwnerDrawFixed;
                tbc_InspectRegion.Alignment = TabAlignment.Left;
                tbc_InspectRegion.SizeMode = TabSizeMode.Fixed;
                Size size = new Size(35, 100);
                tbc_InspectRegion.ItemSize = size;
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
            //foreach (CartoonRegion item in InspectItem.regions)
            //{
            //    tbp_region = new TabPage(item.RegionName);
            //    FormRegionInspectParamSet formInspectRegionParam = new FormRegionInspectParamSet(InspectPlat, InspectItem, item);
            //    A_UpdateInspectParam += formInspectRegionParam.SaveRegionParam;
            //    formInspectRegionParam.A_UIRepaint += UIRepaint;
            //    formInspectRegionParam.Dock = DockStyle.Fill;
            //    tbp_region.Controls.Add(formInspectRegionParam);
            //    tbc_InspectRegion.TabPages.Add(tbp_region);
            //}
            foreach (MatchMeths.MatchItem item in InspectPlat.globalMatchMeths)
            {
                cbx_followMatchModelName.Items.Add(item.Name);
            }
            cbx_followMatchModelName.SelectedItem = InspectItem.inspectItemParam.FollowMatchName;

            foreach (var item in InspectItem.dieTypes)
            {
                tbp_region = new TabPage(item.DieTypeName);
                FormInspectDieTypeParamSet form = new FormInspectDieTypeParamSet(InspectPlat, InspectItem, item);
                A_UpdateInspectParam += form.SaveParam;
                form.A_UIrepint += UIRepaint;
                form.Dock = DockStyle.Fill;
                form.FormBorderStyle = FormBorderStyle.None;
                form.Show();
                tbp_region.Controls.Add(form);
                tbc_InspectRegion.TabPages.Add(tbp_region);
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

        private void FormInspectParamSet_Load(object sender, EventArgs e)
        {

        }

        private void tbc_InspectRegion_DrawItem(object sender, DrawItemEventArgs e)
        {
            TabControl tabControl = sender as TabControl;
    
            for (int i = 0; i < tabControl.TabPages.Count; i++)
            {
                VisionInspectDieType inspectRegion = InspectItem.GetInspectDieType(tabControl.TabPages[i].Text);
                //标签背景填充颜色
                SolidBrush sb_backColor = new SolidBrush(inspectRegion.inspectDieTypeParam.RegionColor);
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
    
        private void btn_paramSet_Click(object sender, EventArgs e)
        {
            try
            {
                if (A_UpdateInspectParam != null)
                {
                    A_UpdateInspectParam();
                }
                if (cbx_followMatchModelName.SelectedItem!=null)
                {
                    InspectItem.inspectItemParam.FollowMatchName = cbx_followMatchModelName.SelectedItem.ToString();
                    InspectItem.SaveParam();
                    MessageBox.Show("保存成功");
                }
                else
                {
                    MessageBox.Show(InspectItem.InspectItemName + "还未选择需要跟随的定位项，请再窗体中进行选择！！");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("保存失败" + ex.Message);
            }
        
        }

        private void FormInspectParamSet_FormClosing_1(object sender, FormClosingEventArgs e)
        {
            if (EUpdateInspectItem!=null)
            {
                EUpdateInspectItem(InspectItem);
            }
            EUpdateInspectItem = null;
            this.Dispose();
        }

   
    }
}
