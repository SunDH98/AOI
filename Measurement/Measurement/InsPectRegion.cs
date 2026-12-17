using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HalconDotNet;
namespace Measurement
{
    public partial class InspectRegion : Form
    {
        HalconWindowHelper halconWindowHelper = new HalconWindowHelper();


        MeasureRegion globalMeasureRegion;
        InspectMeasureRegion globalInspectRegion;
        HObject ho_Image = null;
        HObject ho_RegionDraw = null;


        RegionParam regionParamRecord = new RegionParam();
        RegionDrawParam regionDrawParamRecord = null;



        public InspectRegion(MeasureRegion InspectRegion,HObject ho_Image)
        {
            InitializeComponent();
            this.globalMeasureRegion = InspectRegion;
            //if (!halconWindowHelper.Test_HObject_Empty(ref ho_Image))
            if (ho_Image!=null)
            {
                this.ho_Image = ho_Image;
            }
            Init();
        }
        private void Init()
        {
            lbx_region.Items.Clear();
            foreach(var item in globalMeasureRegion.inspectMeasureRegion)
            {
                lbx_region.Items.Add(item.RegionName);
            }


            if (!halconWindowHelper.Test_HObject_Empty(ref ho_Image))
                hWindow_main.DispImage(ho_Image);

            hWindow_main.DispObj(globalMeasureRegion.MeasurementRegion, globalMeasureRegion.regionParam.RegionColor);

        }


        private void RegionSelect_button_Click(object sender, EventArgs e)
        {
            HTuple hv_Width = new HTuple(), hv_Height = new HTuple();


            try
            {
                if (!halconWindowHelper.Test_HObject_Empty(ref ho_Image))
                {

                    HTuple hwindow = hWindow_main.HalconWindow;
                    //使显示窗体获取焦点
                    this.hWindow_main.Focus();

                    hWindow_main.DispImage(ho_Image);
                    hWindow_main.DispObj(globalMeasureRegion.MeasurementRegion, globalMeasureRegion.regionParam.RegionColor);
                    HOperatorSet.GetImageSize(ho_Image, out hv_Width, out hv_Height);

                    HOperatorSet.SetColor(hwindow, "red");
                    HOperatorSet.SetDraw(hwindow, "margin");

                    //HOperatorSet.GenEmptyObj(out ho_Rectangle);
                    //HOperatorSet.GenEmptyObj(out ho_Circle);
                    //HOperatorSet.GenEmptyObj(out ho_ImageReducedRect);
                    //图像移动和缩放功能失效
                    hWindow_main.DrawModel = true;

                    if (ho_RegionDraw != null)
                        ho_RegionDraw.Dispose();
                    int index = comboBox_DrawShape.SelectedIndex;//0为斜矩形，1为圆形，2为正矩形
                    switch (index)
                    {
                        case 0:
                            HTuple row, col, phi, len1, len2;
                            HOperatorSet.DrawRectangle2(hwindow, out row, out col, out phi, out len1, out len2);
                            HOperatorSet.GenRectangle2(out ho_RegionDraw, row, col, phi, len1, len2);
                            //HOperatorSet.ReduceDomain (ho_Image, ho_Rectangle, out ho_ImageReducedRect);
                            RegionRect2Param rect2Param = new RegionRect2Param();
                            rect2Param.Row = row;
                            rect2Param.Col = col;
                            rect2Param.Phi = phi;
                            rect2Param.Len1 = len1;
                            rect2Param.Len2 = len2;
                            regionDrawParamRecord = rect2Param;
                            regionParamRecord.RegionType = RegionType.Rect2;
                            break;
                        case 1:
                            HTuple rowCenter, colCenter, radius;
                            HOperatorSet.DrawCircle(hwindow, out rowCenter, out colCenter, out radius);
                            HOperatorSet.GenCircle(out ho_RegionDraw, rowCenter, colCenter, radius);
                            //HOperatorSet.ReduceDomain (ho_Image, ho_Circle, out ho_ImageReducedRect);
                            RegionCircleParam circleParam = new RegionCircleParam();
                            circleParam.Row = rowCenter;
                            circleParam.Col = colCenter;
                            circleParam.Radius = radius;

                            regionDrawParamRecord = circleParam;
                            regionParamRecord.RegionType = RegionType.Circle;
                            break;
                        //case 2:
                        //    HTuple row1, col1, row2, col2;
                        //    HOperatorSet.DrawRectangle1(hwindow, out row1, out col1, out row2, out col2);
                        //    HOperatorSet.GenRectangle1(out ho_RegionDraw, row1, col1, row2, col2);
                        //    //HOperatorSet.ReduceDomain (ho_Image, ho_Rectangle, out ho_ImageReducedRect);//为什么呢？

                        //    RegionRect1Param rect1Param = new RegionRect1Param();
                        //    rect1Param.Row1 = row1;
                        //    rect1Param.Col1 = col1;
                        //    rect1Param.Row2 = row2;
                        //    rect1Param.Col2 = col2;
                        //    regionDrawParamRecord = rect1Param;
                        //    regionParamRecord.RegionType = RegionType.Rect1;
                        //    break;  
                        default:
                            break;
                    }
                    if (ho_RegionDraw != null)
                    {
                        hWindow_main.DispObj(ho_RegionDraw);
                    }
                    hWindow_main.DrawModel = false;
                }

            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Btn_addNewRegion_Click(object sender, EventArgs e)
        {
            if (txt_newCartRegionName.Text.Trim() == "")
            {
                MessageBox.Show("名称不能为空！");
                return;
            }
            foreach (var item in globalMeasureRegion.inspectMeasureRegion)
            {
                if (item.RegionName == txt_newCartRegionName.Text.Trim())
                {
                    MessageBox.Show("已有同名区域，请重新命名");
                    return;
                }
                if (btn_selectColor.BackColor == item.regionParam.RegionColor)
                {
                    MessageBox.Show("该颜色已被使用，请使用其他颜色");
                    return;
                }
            }

            int num = 0;
            foreach (var item in globalMeasureRegion.inspectMeasureRegion)
            {
                if (item is InspectMeasureRegion)
                {
                    num++;
                }
            }
            if (!halconWindowHelper.Test_HObject_Empty(ref ho_RegionDraw))
            {
                if (globalMeasureRegion != null)
                {
                    //用不上 觉得麻烦
                    //if(!halconWindowHelper.Existing_In_The_Area(ho_RegionDraw, globalMeasureRegion.MeasurementRegion))
                    //{

                    //    MessageBox.Show("子区域超出范围，请在主区域中绘制子区域");
                    //    return;
                    //}

                    globalMeasureRegion.inspectMeasureRegion.Add(new InspectMeasureRegion(globalMeasureRegion.RegionDir, txt_newCartRegionName.Text.Trim(), btn_selectColor.BackColor, globalMeasureRegion.logNet, num));
                    globalMeasureRegion.regionParam.insPectRegions.Add(txt_newCartRegionName.Text.Trim());
                    lbx_region.Items.Add(txt_newCartRegionName.Text.Trim());
                    globalMeasureRegion.inspectMeasureRegion[num].ho_InspectMeasureRegion = ho_RegionDraw.Clone();
                    globalMeasureRegion.inspectMeasureRegion[num].regionParam.RegionType = regionParamRecord.RegionType;
                   
                    globalMeasureRegion.inspectMeasureRegion[num].regionDrawParam = regionDrawParamRecord;
                    globalMeasureRegion.inspectMeasureRegion[num].SaveInspectRegion();

                    globalMeasureRegion.SaveParam();
                    
                    MessageBox.Show("添加区域:" + txt_newCartRegionName.Text.Trim() + "成功");

                }
                else
                {
                    MessageBox.Show("未选择检测项");
                }
            }
            else
            {
                MessageBox.Show("未画出需要添加的区域");
            }
        }

        private void Btn_modifyRegionName_Click(object sender, EventArgs e)
        {
            if (txt_newRegionName.Text.Trim() == null)
            {
                MessageBox.Show("修改名称不能为空！");
                return;
            }
            foreach (var item in globalMeasureRegion.inspectMeasureRegion)
            {
                if (item.RegionName == txt_newRegionName.Text.Trim())
                {
                    MessageBox.Show("已有同名区域，请重新命名");
                    return;
                }
            }
            if (globalInspectRegion != null)
            {
                if (DialogResult.OK == MessageBox.Show("是否将区域名称:" + globalInspectRegion.RegionName + "修改为:" + txt_newRegionName.Text.Trim(), "tips", MessageBoxButtons.OKCancel))
                {
                    int i = globalMeasureRegion.inspectMeasureRegion.IndexOf(globalInspectRegion);
                    string oldName = globalInspectRegion.RegionName;
                    globalMeasureRegion.regionParam.insPectRegions[i] = txt_newRegionName.Text.Trim();
                    globalInspectRegion.RegionName = txt_newRegionName.Text.Trim();
                    globalInspectRegion.regionParam.RegionName = txt_newRegionName.Text.Trim();
                    globalInspectRegion.RegionDir = globalMeasureRegion.RegionDir + "\\" + txt_newRegionName.Text.Trim() + "\\";
                    ModifyDirName(globalMeasureRegion.RegionDir, oldName, txt_newRegionName.Text.Trim());
                    //globalInspectRegion.UpdateInspectMethPath(globalMeasureRegion.InspectItemPath + "\\" + txt_newRegionName.Text.Trim() + "\\");
                    globalMeasureRegion.SaveParam();
                    lbx_region.Items[i] = txt_newRegionName.Text.Trim();

                    
                    MessageBox.Show("修改成功,注意前往自定义报表输出处重新修改编辑");
                }
            }
            else
            {
                MessageBox.Show("未选择需要修改的区域");
            }
        }
        private void ModifyDirName(string dirPath, string oldName, string newName)
        {
            if (Directory.Exists(dirPath + "\\" + oldName))
            {
                DirectoryInfo directoryInfo = new DirectoryInfo(dirPath + "\\" + oldName);
                directoryInfo.MoveTo(dirPath + "\\" + newName);
            }
        }

        private void Btn_modifyRegionColor_Click(object sender, EventArgs e)
        {
            if (globalInspectRegion != null)
            {
                if (DialogResult.OK == MessageBox.Show("是否修改" + globalInspectRegion.RegionName + "的颜色", "tips", MessageBoxButtons.OKCancel))
                {
                    globalInspectRegion.regionParam.RegionColor = btn_modiRegionColor.BackColor;
                    globalInspectRegion.SaveParam();

                    
                }
            }
            else
            {
                MessageBox.Show("未选择要修改的颜色项");
            }
        }

        private void Btn_delCurRegion_Click(object sender, EventArgs e)
        {
            if (globalInspectRegion != null)
            {
                if (DialogResult.Yes == MessageBox.Show("是否删除区域:" + globalInspectRegion.RegionName + "?", "tips", MessageBoxButtons.YesNo))
                {
                    globalMeasureRegion.inspectMeasureRegion.Remove(globalInspectRegion);
                    globalMeasureRegion.regionParam.insPectRegions.Remove(globalInspectRegion.RegionName);
                    lbx_region.Items.Remove(globalInspectRegion.RegionName);

                    globalInspectRegion.DeleteParamFile();//删除区域参数文件

                    globalMeasureRegion.SaveParam();
                    //if (A_UpdateInspectPlat != null)
                    //{
                    //    A_UpdateInspectPlat(globalInspectPlat);
                    //}
                }
            }
            else
            {
                MessageBox.Show("未选择要删除的检测区域！");
            }
        }
        private Brush GetBrush(int index)
        {
            Brush brush = new SolidBrush(globalMeasureRegion.GetRegionItem(lbx_region.Items[index].ToString()).regionParam.RegionColor);
            return brush;
        }
        private void lbx_region_DrawItem(object sender, DrawItemEventArgs e)
        {
            int index = e.Index;//获取当前要进行绘制的行的序号，从0开始。
            if (index != -1)
            {
                Graphics g = e.Graphics;//获取Graphics对象。
                Rectangle bound = e.Bounds;//获取当前要绘制的行的一个矩形范围。
                string text = lbx_region.Items[index].ToString();//获取当前要绘制的行的显示文本。
                if ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
                {
                    //如果当前行为选中行。
                    //绘制选中时要显示的蓝色边框。
                    g.DrawRectangle(Pens.Red, bound.Left, bound.Top, bound.Width - 1, bound.Height - 1);
                    Rectangle rect = new Rectangle(bound.Left + 2, bound.Top + 2,
                                                   bound.Width - 4, bound.Height - 4);
                    //绘制选中时要显示的蓝色背景。
                    g.FillRectangle(Brushes.DarkOrange, rect);
                    //绘制显示文本。
                    TextRenderer.DrawText(g, text, this.Font, rect, Color.White,
                                          TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
                }
                else
                {   //GetBrush为自定义方法，根据当前的行号来选择Brush进行绘制。
                    using (Brush brush = GetBrush(e.Index))
                    {
                        g.FillRectangle(brush, bound);//绘制背景色。
                    }
                    TextRenderer.DrawText(g, text, this.Font, bound, Color.Black,
                                          TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
                }
            }
        }

        private void Lbx_region_MeasureItem(object sender, MeasureItemEventArgs e)
        {
            e.ItemHeight = e.ItemHeight + 12;
        }
        
        private void Lbx_region_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbx_region.SelectedItem != null)
            {
                globalInspectRegion = globalMeasureRegion.GetRegionItem(lbx_region.SelectedItem.ToString());
                if (globalInspectRegion != null)
                {
                    if(!halconWindowHelper.Test_HObject_Empty(ref globalInspectRegion.ho_InspectMeasureRegion))
                    {
                        hWindow_main.DispObj(globalInspectRegion.ho_InspectMeasureRegion, globalInspectRegion.regionParam.RegionColor);
                        halconWindowHelper.disp_arrow_region(hWindow_main.HalconWindow, globalInspectRegion.ho_InspectMeasureRegion, 3);
                    }
                        
                }
            }
        }

        private void Btn_selectColor_Click(object sender, EventArgs e)
        {
            ColorDialog ColorForm = new ColorDialog();
            if (ColorForm.ShowDialog() == DialogResult.OK)
            {
                Color GetColor = ColorForm.Color;
                //GetColor就是用户选择的颜色，接下来就可以使用该颜色了
                btn_selectColor.BackColor = GetColor;
            }
        }

        private void Btn_modiRegionColor_Click(object sender, EventArgs e)
        {
            ColorDialog ColorForm = new ColorDialog();
            if (ColorForm.ShowDialog() == DialogResult.OK)
            {
                Color GetColor = ColorForm.Color;
                //GetColor就是用户选择的颜色，接下来就可以使用该颜色了
                btn_modiRegionColor.BackColor = GetColor;
            }
        }
    }
}
