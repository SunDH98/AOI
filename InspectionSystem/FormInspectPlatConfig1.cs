using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace InspectionSystem
{
    public partial class FormInspectPlatConfig1 : Form
    {
        VisionInspectPlat globalInspectPlat;
        VisionInspectItem globalInspectItem;
        VisionInspectDieType globalInspectDieType;

        FormInspectDieTypeConfig dieTypeConfig;
        //通知窗体更新
        public Action<VisionInspectPlat> A_UpdateInspectPlat;

        public FormInspectPlatConfig1(VisionInspectPlat inspectPlat)
        {
            InitializeComponent();
            this.globalInspectPlat = inspectPlat;

            Init();
          
        }

        private void Init()
        {
            lbx_inspectItem.Items.Clear();
            foreach (var item in globalInspectPlat.InspectItems)
            {
                lbx_inspectItem.Items.Add(item.InspectItemName);
            }
        }

        private void btn_addNewInspectItem_Click(object sender, EventArgs e)
        {
            if (txt_newInspectItemName.Text.Trim() == string.Empty)
            {
                MessageBox.Show("名称不能为空！");
                return;
            }
            foreach (var item in globalInspectPlat.InspectItems)
            {
                if (item.InspectItemName == txt_newInspectItemName.Text.Trim())
                {
                    MessageBox.Show("已有同名检测项，请重新命名");
                    return;
                }
            }
            VisionInspectItem inspect = new VisionInspectItem(globalInspectPlat.InspectPlatPath + "\\", txt_newInspectItemName.Text.Trim());
            globalInspectPlat.InspectItems.Add(inspect);
            globalInspectPlat.inspectPlatParam.InspectItems.Add(inspect.InspectItemName);
            lbx_inspectItem.Items.Add(inspect.InspectItemName);
            globalInspectPlat.SaveParam();
            //if (A_UpdateInspectPlat != null)
            //{
            //    A_UpdateInspectPlat(globalInspectPlat);
            //}
        }

        private void btn_delCurInspectItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (lbx_inspectItem.SelectedItem!=null)
                {
                    VisionInspectItem inspectItem;
                    globalInspectPlat.GetInspectItem(lbx_inspectItem.SelectedItem.ToString(), out inspectItem);
                    if (inspectItem != null)
                    {
                        if (Directory.Exists(globalInspectPlat.InspectPlatPath + "\\" + inspectItem.InspectItemName))
                        {
                            Directory.Delete(globalInspectPlat.InspectPlatPath + "\\" + inspectItem.InspectItemName, true);
                            string Name = inspectItem.InspectItemName;
                            globalInspectPlat.InspectItems.Remove(inspectItem);
                            globalInspectPlat.inspectPlatParam.InspectItems.Remove(Name);
                            lbx_inspectItem.Items.Remove(Name);
                            globalInspectPlat.inspectPlatParam.InspectItemNum--;
                            globalInspectPlat.SaveParam();
                            //if (A_UpdateInspectPlat != null)
                            //{
                            //    A_UpdateInspectPlat(globalInspectPlat);
                            //}
                        }
                        else
                        {
                            MessageBox.Show("路径不存在,无法删除:" + globalInspectPlat.InspectPlatPath + "\\" + inspectItem.InspectItemName);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("选择要删除的检测项后继续");
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("删除失败:" + ex.ToString());
            }
        }

   
        private Brush GetBrush(int index)
        {
            Brush brush = new SolidBrush(globalInspectItem.GetInspectDieType(lbx_inspectDieType.Items[index].ToString()).inspectDieTypeParam.RegionColor);
            return brush;
        }

  
        private void btn_modifyItemName_Click(object sender, EventArgs e)
        {
            if (txt_newItemName.Text.Trim() == null)
            {
                MessageBox.Show("修改名称不能为空！");
                return;
            }
            foreach (var item in globalInspectPlat.InspectItems)
            {
                if (item.InspectItemName == txt_newItemName.Text.Trim())
                {
                    MessageBox.Show("已有同名检测项，请重新命名");
                    return;
                }
            }
            if (globalInspectItem != null)
            {
                if (DialogResult.OK == MessageBox.Show("是否将检测项名称:" + globalInspectItem.InspectItemName + "修改为:" + txt_newItemName.Text.Trim(), "tips", MessageBoxButtons.OKCancel))
                {
                    int i = globalInspectPlat.inspectPlatParam.InspectItems.IndexOf(globalInspectItem.InspectItemName);
                    string oldName = globalInspectItem.InspectItemName;
                    globalInspectPlat.inspectPlatParam.InspectItems[i] = txt_newItemName.Text.Trim();

                

                    globalInspectItem.InspectItemName = txt_newItemName.Text.Trim();
                    globalInspectItem.InspectItemPath = globalInspectPlat.InspectPlatPath + "\\" + txt_newItemName.Text.Trim() + "\\";


                    PublicFuctionMeth.DirectorOperator.ModifyDirName(globalInspectPlat.InspectPlatPath, oldName, txt_newItemName.Text.Trim());
                    globalInspectPlat.SaveParam();
                    lbx_inspectItem.Items[i] = txt_newItemName.Text.Trim();
                    if (A_UpdateInspectPlat!=null)
                    {
                        A_UpdateInspectPlat(globalInspectPlat);
                    }
                    MessageBox.Show("修改成功,注意前往自定义报表输出处重新修改编辑");
                }
            }
            else
            {
                MessageBox.Show("未选择需要修改的检测项");
            }
        }

        private void btn_modifyDieTypeName_Click(object sender, EventArgs e)
        {
            if (txt_newDieTypeName.Text.Trim() == null)
            {
                MessageBox.Show("修改名称不能为空！");
                return;
            }
            foreach (var item in globalInspectItem.dieTypes)
            {
                if (item.DieTypeName == txt_newDieTypeName.Text.Trim())
                {
                    MessageBox.Show("已有同名区域，请重新命名");
                    return;
                }
            }
            if (globalInspectDieType != null)
            {
                if (DialogResult.OK == MessageBox.Show("是否将区域名称:" + globalInspectDieType.DieTypeName + "修改为:" + txt_newDieTypeName.Text.Trim(), "tips", MessageBoxButtons.OKCancel))
                {
                    int i = globalInspectItem.dieTypes.IndexOf(globalInspectDieType);
                    string oldName = globalInspectDieType.DieTypeName;
                    globalInspectItem.inspectItemParam.DieTypes[i] = txt_newDieTypeName.Text.Trim();
                    globalInspectDieType.DieTypeName = txt_newDieTypeName.Text.Trim();

                    globalInspectDieType.InspectDieTypePath = globalInspectItem.InspectItemPath + "\\" + txt_newDieTypeName.Text.Trim() + "\\";
                    PublicFuctionMeth.DirectorOperator.ModifyDirName(globalInspectItem.InspectItemPath, oldName, txt_newDieTypeName.Text.Trim());
                    globalInspectDieType.UpdateInspectMethPath(globalInspectItem.InspectItemPath + "\\" + txt_newDieTypeName.Text.Trim() + "\\");
                    globalInspectItem.SaveParam();
                    lbx_inspectDieType.Items[i] = txt_newDieTypeName.Text.Trim();
                    //if (A_UpdateInspectPlat != null)
                    //{
                    //    A_UpdateInspectPlat(globalInspectPlat);
                    //}
                    MessageBox.Show("修改成功,注意前往自定义报表输出处重新修改编辑");
                }
            }
            else
            {
                MessageBox.Show("未选择需要修改的区域");
            }
        }

        private void lbx_inspectDieType_DrawItem(object sender, DrawItemEventArgs e)
        {
            int index = e.Index;//获取当前要进行绘制的行的序号，从0开始。
            if (index != -1)
            {
                Graphics g = e.Graphics;//获取Graphics对象。
                Rectangle bound = e.Bounds;//获取当前要绘制的行的一个矩形范围。
                string text = lbx_inspectDieType.Items[index].ToString();//获取当前要绘制的行的显示文本。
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

        private void lbx_inspectDieType_MeasureItem(object sender, MeasureItemEventArgs e)
        {
            e.ItemHeight = e.ItemHeight + 20;
        }

        private void lbx_inspectItem_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (lbx_inspectItem.SelectedItem != null)
            {
                globalInspectPlat.GetInspectItem(lbx_inspectItem.SelectedItem.ToString(), out globalInspectItem);
                lbl_curItem.Text = globalInspectItem.InspectItemName;

                lbx_inspectDieType.Items.Clear();

                globalInspectDieType = null;
                if (dieTypeConfig!=null)
                {
                    dieTypeConfig.ResetForm();
                }
                foreach (var item in globalInspectItem.dieTypes)
                {
                    lbx_inspectDieType.Items.Add(item.DieTypeName);
                }
            }
        }

        private void lbx_inspectDieType_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (lbx_inspectDieType.SelectedIndex != -1&&globalInspectItem!=null)
            {
                globalInspectDieType = globalInspectItem.dieTypes[lbx_inspectDieType.SelectedIndex];
                if (dieTypeConfig == null)
                {
                    dieTypeConfig = new FormInspectDieTypeConfig(globalInspectPlat);
                    dieTypeConfig.TopLevel = false;
                    dieTypeConfig.FormBorderStyle = FormBorderStyle.None;
                    dieTypeConfig.Dock = DockStyle.Fill;
                    dieTypeConfig.Show();
                    gbx_die.Controls.Add(dieTypeConfig);
                }
                if (dieTypeConfig != null)
                {
                    dieTypeConfig.ResetForm();
                }
                dieTypeConfig.LoadParam(globalInspectItem, globalInspectDieType);
                lbl_curDieType.Text = globalInspectDieType.DieTypeName;
            }
        }

        private void btn_modiDieTypeColor_Click(object sender, EventArgs e)
        {
            ColorDialog ColorForm = new ColorDialog();
            if (ColorForm.ShowDialog() == DialogResult.OK)
            {
                Color GetColor = ColorForm.Color;
                //GetColor就是用户选择的颜色，接下来就可以使用该颜色了
                btn_modiDieTypeColor.BackColor = GetColor;
            }
        }

        private void btn_selectDieTypeColor_Click(object sender, EventArgs e)
        {
            ColorDialog ColorForm = new ColorDialog();
            if (ColorForm.ShowDialog() == DialogResult.OK)
            {
                Color GetColor = ColorForm.Color;
                //GetColor就是用户选择的颜色，接下来就可以使用该颜色了
                btn_selectDieTypeColor.BackColor = GetColor;
            }
        }

        private void btn_addnewDieType_Click(object sender, EventArgs e)
        {
            if (globalInspectItem != null)
            {
                if (txt_newDieTypeName.Text.Trim() == "")
                {
                    MessageBox.Show("名称不能为空！");
                    return;
                }
                foreach (var item in globalInspectItem.dieTypes)
                {
                    if (item.DieTypeName == txt_newDieTypeName.Text.Trim())
                    {
                        MessageBox.Show("已有同名区域，请重新命名");
                        return;
                    }
                    if (btn_selectDieTypeColor.BackColor == item.inspectDieTypeParam.RegionColor)
                    {
                        MessageBox.Show("该颜色已被使用，请使用其他颜色");
                        return;
                    }
                }
                globalInspectItem.dieTypes.Add(new VisionInspectDieType(globalInspectItem.InspectItemPath, txt_newDieTypeName.Text.Trim(), btn_selectDieTypeColor.BackColor));
                globalInspectItem.inspectItemParam.DieTypes.Add(txt_newDieTypeName.Text.Trim());

                globalInspectItem.SaveParam();

                lbx_inspectDieType.Items.Add(txt_newDieTypeName.Text.Trim());
                //if (A_UpdateInspectPlat != null)
                //{
                //    A_UpdateInspectPlat(globalInspectPlat);
                //}
 
            }
            else
            {
                MessageBox.Show("未选择检测项");
            }
        }

        private void btn_modifyDieTypeColor_Click(object sender, EventArgs e)
        {
            if (globalInspectDieType != null)
            {
                if (DialogResult.OK == MessageBox.Show("是否修改" + globalInspectDieType.DieTypeName + "的颜色", "tips", MessageBoxButtons.OKCancel))
                {
                    globalInspectDieType.inspectDieTypeParam.RegionColor = btn_modifyDieTypeColor.BackColor;
                    globalInspectDieType.SaveParam();

                    //if (A_UpdateInspectPlat != null)
                    //{
                    //    A_UpdateInspectPlat(globalInspectPlat);
                    //}
                }
            }
            else
            {
                MessageBox.Show("未选择要修改的颜色项");
            }
        }

        private void btn_delCurDieType_Click(object sender, EventArgs e)
        {
            if (globalInspectDieType != null)
            {
                if (DialogResult.Yes == MessageBox.Show("是否删除类型:" + globalInspectDieType.DieTypeName + "?", "tips", MessageBoxButtons.YesNo))
                {
                    if (Directory.Exists(globalInspectDieType.InspectDieTypePath))
                    {
                        Directory.Delete(globalInspectDieType.InspectDieTypePath, true);
                        globalInspectItem.dieTypes.Remove(globalInspectDieType);
                        globalInspectItem.inspectItemParam.DieTypes.Remove(globalInspectDieType.DieTypeName);
                        lbx_inspectDieType.Items.Remove(globalInspectDieType.DieTypeName);

                        globalInspectItem.SaveParam();
                    
                        //if (A_UpdateInspectPlat != null)
                        //{
                        //    A_UpdateInspectPlat(globalInspectPlat);
                        //}
                    }
                    else
                    {
                        MessageBox.Show("路径不存在,无法删除:" + globalInspectDieType.InspectDieTypePath + "\\" + globalInspectDieType.DieTypeName);
                    }
                }
            }
            else
            {
                MessageBox.Show("未选择要删除的检测区域！");
            }
        }

     

        private void btn_modifyItemName_Click_1(object sender, EventArgs e)
        {
            if (txt_newInspectItemName.Text.Trim() == null)
            {
                MessageBox.Show("修改名称不能为空！");
                return;
            }
            foreach (var item in globalInspectPlat.InspectItems)
            {
                if (item.InspectItemName == txt_newInspectItemName.Text.Trim())
                {
                    MessageBox.Show("已有同名区域，请重新命名");
                    return;
                }
            }
            if (globalInspectItem != null)
            {
                if (DialogResult.OK == MessageBox.Show("是否将检测项名称:" + globalInspectItem.InspectItemName + "修改为:" + txt_newInspectItemName.Text.Trim(), "tips", MessageBoxButtons.OKCancel))
                {
                    int i = globalInspectPlat.InspectItems.IndexOf(globalInspectItem);
                    string oldName = globalInspectItem.InspectItemName;
                    globalInspectPlat.inspectPlatParam.InspectItems[i] = txt_newInspectItemName.Text.Trim();
                    globalInspectItem.InspectItemName = txt_newDieTypeName.Text.Trim();

                    globalInspectItem.InspectItemPath = globalInspectPlat.InspectPlatPath + "\\" + txt_newDieTypeName.Text.Trim() + "\\";
                    PublicFuctionMeth.DirectorOperator.ModifyDirName(globalInspectPlat.InspectPlatPath, oldName, txt_newInspectItemName.Text.Trim());
                    globalInspectDieType.UpdateInspectMethPath(globalInspectPlat.InspectPlatPath + "\\" + txt_newInspectItemName.Text.Trim() + "\\");
                    globalInspectPlat.SaveParam();
                    lbx_inspectItem.Items[i] = txt_newInspectItemName.Text.Trim();
                    //if (A_UpdateInspectPlat != null)
                    //{
                    //    A_UpdateInspectPlat(globalInspectPlat);
                    //}
                    MessageBox.Show("修改成功,注意前往自定义报表输出处重新修改编辑");
                }
            }
            else
            {
                MessageBox.Show("未选择需要修改的区域");
            }
        }

        private void btn_saveParam_Click(object sender, EventArgs e)
        {
            globalInspectPlat.SaveParam();
        }

        private void btn_addNewInspectItem_Click_1(object sender, EventArgs e)
        {
            if (txt_newInspectItemName.Text.Trim() == string.Empty)
            {
                MessageBox.Show("名称不能为空！");
                return;
            }
            foreach (var item in globalInspectPlat.InspectItems)
            {
                if (item.InspectItemName == txt_newInspectItemName.Text.Trim())
                {
                    MessageBox.Show("已有同名检测项，请重新命名");
                    return;
                }
            }
            VisionInspectItem inspect = new VisionInspectItem(globalInspectPlat.InspectPlatPath + "\\", txt_newInspectItemName.Text.Trim(),globalInspectPlat.inspectPlatParam.CryImgWidth,globalInspectPlat.inspectPlatParam.CryImgHeight);
            globalInspectPlat.InspectItems.Add(inspect);
            globalInspectPlat.inspectPlatParam.InspectItems.Add(inspect.InspectItemName);
            lbx_inspectItem.Items.Add(inspect.InspectItemName);


            globalInspectPlat.SaveParam();


        }
    }
}
