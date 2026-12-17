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

namespace InspectionSystem
{
    public partial class FormInspectDieTypeConfig : Form
    {
        public FormInspectDieTypeConfig(VisionInspectPlat inspectPlat)
        {
            InitializeComponent();
            globalInspectPlat = inspectPlat;
            HOperatorSet.GenEmptyObj(out ho_Image);

            string[] type = Enum.GetNames(typeof(InspectMethType));
            cbx_inspectMethType.Items.Clear();
            string name = "";
            foreach (var item in type)
            {
                name = EnumExtensions.GetDescription((InspectMethType)Enum.Parse(typeof(InspectMethType), item));
                switch ((InspectPlatConfig.SystemLevel)inspectPlat.platConfig.mSystemLevel)
                {
                    case InspectPlatConfig.SystemLevel.基础方式:
                        if (name.Contains("基础方法"))
                        {
                            cbx_inspectMethType.Items.Add(item);
                        }
                        break;
                    case InspectPlatConfig.SystemLevel.进阶方式:
                        if (name.Contains("基础方法") || name.Contains("特殊方法"))
                        {
                            cbx_inspectMethType.Items.Add(item);
                        }
                        break;
                    case InspectPlatConfig.SystemLevel.全开放式:
                        {
                            cbx_inspectMethType.Items.Add(item);
                        }
                        break;
                    default:
                        break;
                }


            }
            //lbx_region.MouseDown += Lbx_region_MouseDown; ;
            //lbx_region.DragOver += Lbx_region_DragOver; ;
            //lbx_region.DragDrop += Lbx_region_DragDrop; ;
            //lbx_region.DragLeave += Lbx_region_DragLeave;
            //lbx_region.MouseUp += Lbx_region_MouseUp; ; ;
        }

        private void Lbx_region_MouseUp(object sender, MouseEventArgs e)
        {
            if (dragIndex != -1 && targetIndex != -1 && dragIndex != targetIndex)
            {
                try
                {
                    if (globalInspectDie != null)
                    {
                        CartoonRegion cartoonRegion = globalInspectDie.regions[dragIndex];
                        lbx_region.Items.RemoveAt(dragIndex);
                        globalInspectDie.regions.Remove(cartoonRegion);
                        globalInspectDie.inspectDieParam.Regions.RemoveAt(dragIndex);
                        // 调整插入位置（当原位置在目标位置之后时）
                        if (targetIndex > dragIndex)
                            targetIndex--;


                        // 插入到新位置

                        globalInspectDie.regions.Insert(targetIndex, cartoonRegion);
                        globalInspectDie.inspectDieParam.Regions.Insert(targetIndex, cartoonRegion.RegionName);

                        lbx_region.Items.Insert(targetIndex, cartoonRegion.RegionName);
                        lbx_region.SelectedIndex = targetIndex; // 选中移动后的项
                    }


                }
                finally
                {
                    lbx_region.EndUpdate();
                }
            }
        }
        private void Lbx_region_DragLeave(object sender, EventArgs e)
        {
            // 拖动离开控件时重置目标位置
            targetIndex = -1;
       
        }

        int dragIndex = -1;
        int targetIndex = -1;
        private void Lbx_region_DragDrop(object sender, DragEventArgs e)
        {
            // 仅在释放时更新一次
            if (dragIndex != -1 && targetIndex != -1 && dragIndex != targetIndex)
            {
                try
                {
                    if (globalInspectDie != null)
                    {
                        CartoonRegion cartoonRegion = globalInspectDie.regions[dragIndex];
                        lbx_region.Items.RemoveAt(dragIndex);
                        globalInspectDie.regions.Remove(cartoonRegion);
                        globalInspectDie.inspectDieParam.Regions.RemoveAt(dragIndex);
                        // 调整插入位置（当原位置在目标位置之后时）
                        if (targetIndex > dragIndex)
                            targetIndex--;


                        // 插入到新位置

                        globalInspectDie.regions.Insert(targetIndex, cartoonRegion);
                        globalInspectDie.inspectDieParam.Regions.Insert(targetIndex, cartoonRegion.RegionName);

                        lbx_region.Items.Insert(targetIndex, cartoonRegion.RegionName);
                        lbx_region.SelectedIndex = targetIndex; // 选中移动后的项
                    }


                }
                finally
                {
                    lbx_region.EndUpdate();
                }
            }

            // 重置状态
            dragIndex = -1;
            targetIndex = -1;
        }

        private void Lbx_region_DragOver(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.Move; // 设置拖动效果为移动
                                             // 计算目标位置但不立即更新Items
            Point dropPoint = lbx_region.PointToClient(new Point(e.X, e.Y));
            targetIndex = lbx_region.IndexFromPoint(dropPoint);
            if (targetIndex == -1) targetIndex = lbx_region.Items.Count - 1;
           
        }

        private void Lbx_region_MouseDown(object sender, MouseEventArgs e)
        {
            dragIndex = lbx_region.IndexFromPoint(e.Location); // 获取点击位置的项索引
            if (dragIndex != -1)
            {
                // 启动拖放操作，传递被拖动项的索引
                lbx_region.DoDragDrop(dragIndex, DragDropEffects.Move);
            }
        }

        VisionInspectPlat globalInspectPlat;
        VisionInspectItem globalInspectItem;
        VisionInspectDieType globalInspectDieType;
        VisionInspectDie globalInspectDie;
        CartoonRegion globalInspectRegion;
        InspectMeths.ICOTInspectMeth globalInspectMeth;

        bool isManagerDie = false;

        List<PublicFuctionMeth.ImageInfo> imgs = new List<PublicFuctionMeth.ImageInfo>();
        HObject ho_Image;


        public void LoadParam(VisionInspectItem item,VisionInspectDieType dieType)
        {
            globalInspectItem = item;
            globalInspectDieType = dieType;
            lbl_columnStep.Text = globalInspectDieType.inspectDieTypeParam.ColumnScanCount.ToString();
            lbl_rowStep.Text = globalInspectDieType.inspectDieTypeParam.RowScanCount.ToString();


            MatchMeths.MatchItem matchItem = globalInspectPlat.globalMatchMeths.FirstOrDefault(s => s.Name == globalInspectItem.inspectItemParam.FollowMatchName);
            if (matchItem!=null)
            {
                if (File.Exists(matchItem.matchParamDir + "\\OriMatchImage.bmp"))
                {
                    ho_Image.Dispose();
                    HOperatorSet.ReadImage(out ho_Image, matchItem.matchParamDir + "\\OriMatchImage.bmp");
                    hWindow_main.DispImage(ho_Image);
                    imgs.Add(new PublicFuctionMeth.ImageInfo("OriMatchImage.bmp", globalInspectItem.InspectItemPath + "\\OriMatchImage.bmp", ho_Image));
                }
            }

          
           
            
            
            lbx_die.Items.Clear();
            foreach (VisionInspectDie item1 in globalInspectDieType.Dies)
            {
                lbx_die.Items.Add(item1.DieName);
            }
        }
        public void ResetForm()
        {
            globalInspectItem = null;
            globalInspectDieType = null;
            globalInspectDie = null;
            globalInspectRegion = null;
            ho_Image.Dispose();
            hWindow_main.ClearWindow();
        }

        private void btn_managerDieRegion_Click(object sender, EventArgs e)
        {
            if (globalInspectDie != null)
            {
                if (globalInspectDieType.Dies.Count == 1 || globalInspectDieType.Dies.Find(s => s.inspectDieParam.DieRow == nud_dieRow.Value && s.inspectDieParam.DieColumn == nud_dieColumn.Value) == null)
                {
                    isManagerDie = true;
                    hWindow_main.DispText("在该窗体中点击晶粒中心的落取位置", "image", "red", 5, 5, 10, "mono", "true", "false", true);
                }
                else
                {
                    MessageBox.Show("已存在行:" + nud_dieRow.Value + "_列:" + nud_dieColumn.Value + "的晶粒,请重新确认晶粒后再添加");
                }
            }
        }

        private void lbx_die_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbx_die.SelectedItem != null&& globalInspectDieType!=null)
            {
                globalInspectDie = globalInspectDieType.GetDie(lbx_die.SelectedItem.ToString());
                if (globalInspectDie!=null)
                {
                    lbl_curDie.Text = globalInspectDie.DieName;

                    lbx_region.Items.Clear();
                    lbx_meth.Items.Clear();

                    hWindow_main.ClearROI();
                    hWindow_main.DispObj(globalInspectDie.DieArea, Color.OrangeRed);

                    globalInspectRegion = null;
                    globalInspectMeth = null;

                    foreach (var item in globalInspectDie.regions)
                    {
                        lbx_region.Items.Add(item.RegionName);
                    }
                    lbx_region.SelectedIndex = -1;
                    nud_dieColumn.Value = globalInspectDie.inspectDieParam.DieColumn;
                    nud_dieRow.Value = globalInspectDie.inspectDieParam.DieRow;
                }

            }
        }

        private void lbx_region_DrawItem(object sender, DrawItemEventArgs e)
        {
            try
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
            catch (Exception ex)
            {

            }
           
        }

        private Brush GetBrush(int index)
        {
            if (globalInspectDie != null)
            {
                if (globalInspectDie.GetRegionItem(lbx_region.Items[index].ToString()) != null)
                {
                    Brush brush = new SolidBrush(globalInspectDie.GetRegionItem(lbx_region.Items[index].ToString()).regionParam.RegionColor);
                    return brush;
                }
                else
                {
                    return new SolidBrush(Color.DarkRed);
                }

            }
            else
            {
                return new SolidBrush(Color.DarkRed);
            }

        }

        private void btn_addNewDie_Click(object sender, EventArgs e)
        {
            int dieCount = globalInspectDieType.Dies.Count;
            string name = "Die" + dieCount++;

            globalInspectDieType.inspectDieTypeParam.Dies.Add(name);

            VisionInspectDie die = new VisionInspectDie(globalInspectDieType.InspectDieTypePath, name);

            die.inspectDieParam.DieCenterRow = Convert.ToInt32(nud_dieRow.Value);
            die.inspectDieParam.DieCenterColumn = Convert.ToInt32(nud_dieColumn.Value);

            globalInspectDieType.Dies.Add(die);
            lbx_die.Items.Add(name);

            globalInspectDieType.inspectDieTypeParam.RowScanCount = globalInspectDieType.Dies.Max(s => s.inspectDieParam.DieRow) + 1;
            globalInspectDieType.inspectDieTypeParam.ColumnScanCount = globalInspectDieType.Dies.Max(s => s.inspectDieParam.DieColumn) + 1;

            lbl_rowStep.Text = globalInspectDieType.inspectDieTypeParam.RowScanCount.ToString();
            lbl_columnStep.Text = globalInspectDieType.inspectDieTypeParam.ColumnScanCount.ToString();
        }

        private void btn_delDie_Click(object sender, EventArgs e)
        {
            try
            {
                if (lbx_die.SelectedItem != null)
                {

                    VisionInspectDie die = globalInspectDieType.GetDie(lbx_die.SelectedItem.ToString());
                    if (die != null)
                    {
                        if (Directory.Exists(globalInspectDieType.InspectDieTypePath + "\\" + die.DieName))
                        {
                            Directory.Delete(globalInspectDieType.InspectDieTypePath + "\\" + die.DieName, true);
                            string Name = die.DieName;
                            globalInspectDieType.Dies.Remove(die);
                            globalInspectDieType.inspectDieTypeParam.Dies.Remove(Name);
                            lbx_die.Items.Remove(Name);
                   
                            globalInspectDieType.SaveParam();
                          
                        }
                        else
                        {
                            MessageBox.Show("路径不存在,无法删除:" + globalInspectDieType.InspectDieTypePath + "\\" + die.DieName);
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

        private void btn_modifyRegionName_Click(object sender, EventArgs e)
        {
            if (txt_newRegionName.Text.Trim() == null)
            {
                MessageBox.Show("修改名称不能为空！");
                return;
            }
            foreach (var item in globalInspectDie.regions)
            {
                if (item.RegionName == txt_newRegionName.Text.Trim())
                {
                    MessageBox.Show("已有同名区域，请重新命名");
                    return;
                }
            }
           
            if (globalInspectRegion != null)
            {
                if (globalInspectRegion.RegionName.ToLower() == txt_newRegionName.Text.Trim().ToLower())
                {
                    MessageBox.Show("已有同名区域，请重新命名");
                    return;
                }
                if (DialogResult.OK == MessageBox.Show("是否将区域名称:" + globalInspectRegion.RegionName + "修改为:" + txt_newRegionName.Text.Trim(), "tips", MessageBoxButtons.OKCancel))
                {
                    int i = globalInspectDie.regions.IndexOf(globalInspectRegion);
                    string oldName = globalInspectRegion.RegionName;
                    globalInspectDie.inspectDieParam.Regions[i] = txt_newRegionName.Text.Trim();
                    globalInspectRegion.RegionName = txt_newRegionName.Text.Trim();
                    globalInspectRegion.regionParam.RegionName = txt_newRegionName.Text.Trim();
                    globalInspectRegion.RegionDir = globalInspectDie.InspectDiePath + "\\" + txt_newRegionName.Text.Trim() + "\\";
                    PublicFuctionMeth.DirectorOperator.ModifyDirName(globalInspectDie.InspectDiePath, oldName, txt_newRegionName.Text.Trim());
                    globalInspectRegion.UpdateInspectMethPath(globalInspectDie.InspectDiePath + "\\" + txt_newRegionName.Text.Trim() + "\\");
                    globalInspectDie.SaveParam();
                    lbx_region.Items[i] = txt_newRegionName.Text.Trim();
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

        private void btn_modifyRegionColor_Click(object sender, EventArgs e)
        {
            if (globalInspectRegion != null)
            {
                if (DialogResult.OK == MessageBox.Show("是否修改" + globalInspectRegion.RegionName + "的颜色", "tips", MessageBoxButtons.OKCancel))
                {
                    globalInspectRegion.regionParam.RegionColor = btn_modiRegionColor.BackColor;
                    globalInspectRegion.SaveParam();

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

        private void btn_modiRegionColor_Click(object sender, EventArgs e)
        {
            ColorDialog ColorForm = new ColorDialog();
            if (ColorForm.ShowDialog() == DialogResult.OK)
            {
                Color GetColor = ColorForm.Color;
                //GetColor就是用户选择的颜色，接下来就可以使用该颜色了
                btn_modiRegionColor.BackColor = GetColor;
            }
        }

        private void btn_addNewRegion_Click(object sender, EventArgs e)
        {
            if (globalInspectDie != null)
            {
                if (txt_newCartRegionName.Text.Trim() == "")
                {
                    MessageBox.Show("名称不能为空！");
                    return;
                }
                foreach (var item in globalInspectDie.regions)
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
                foreach (var item in globalInspectDie.regions)
                {
                    if (item is CartoonRegion)
                    {
                        num++;
                    }
                }

                globalInspectDie.regions.Add(new CartoonRegion(globalInspectDie.InspectDiePath, txt_newCartRegionName.Text.Trim(), btn_selectColor.BackColor, num));
                globalInspectDie.inspectDieParam.Regions.Add(txt_newCartRegionName.Text.Trim());
                globalInspectDie.SaveParam();

                lbx_region.Items.Add(txt_newCartRegionName.Text.Trim());
                //if (A_UpdateInspectPlat != null)
                //{
                //    A_UpdateInspectPlat(globalInspectPlat);
                //}
                MessageBox.Show("添加区域:" + txt_newCartRegionName.Text.Trim() + "成功");
            }
            else
            {
                MessageBox.Show("未选择检测项");
            }
        }

        private void btn_selectColor_Click(object sender, EventArgs e)
        {
            ColorDialog ColorForm = new ColorDialog();
            if (ColorForm.ShowDialog() == DialogResult.OK)
            {
                Color GetColor = ColorForm.Color;
                //GetColor就是用户选择的颜色，接下来就可以使用该颜色了
                btn_selectColor.BackColor = GetColor;
            }
        }

        private void btn_delCurRegion_Click(object sender, EventArgs e)
        {
            if (globalInspectRegion != null)
            {
                if (DialogResult.Yes == MessageBox.Show("是否删除区域:" + globalInspectRegion.RegionName + "?", "tips", MessageBoxButtons.YesNo))
                {
                    if (Directory.Exists(globalInspectDie.InspectDiePath + "\\" + globalInspectRegion.RegionName))
                    {
                        Directory.Delete(globalInspectDie.InspectDiePath + "\\" + globalInspectRegion.RegionName, true);
                        globalInspectDie.regions.Remove(globalInspectRegion);
                        globalInspectDie.inspectDieParam.Regions.Remove(globalInspectRegion.RegionName);
                        lbx_region.Items.Remove(globalInspectRegion.RegionName);

                        globalInspectDie.SaveParam();
                        //if (A_UpdateInspectPlat != null)
                        //{
                        //    A_UpdateInspectPlat(globalInspectPlat);
                        //}
                    }
                    else
                    {
                        MessageBox.Show("路径不存在,无法删除:" + globalInspectDie.InspectDiePath + "\\" + globalInspectRegion.RegionName);
                    }
                }
            }
            else
            {
                MessageBox.Show("未选择要删除的检测区域！");
            }
        }

        private void btn_modifyMethName_Click(object sender, EventArgs e)
        {
            if (txt_newMethName.Text.Trim() == null)
            {
                MessageBox.Show("修改名称不能为空！");
                return;
            }
            foreach (var item in globalInspectRegion.InspectMeths)
            {
                if (item.GetBaseParam().MethName == txt_newMethName.Text.Trim())
                {
                    MessageBox.Show("已有同名方法，请重新命名");
                    return;
                }
            }
            if (globalInspectMeth != null)
            {
                if (DialogResult.OK == MessageBox.Show("是否将方法名称:" + globalInspectMeth.GetBaseParam().MethName + "修改为:" + txt_newMethName.Text.Trim(), "tips", MessageBoxButtons.OKCancel))
                {
                    int i = globalInspectRegion.InspectMeths.IndexOf(globalInspectMeth);
                    string oldName = globalInspectMeth.GetBaseParam().MethName;
                    globalInspectRegion.regionParam.inspectMethsName[i] = txt_newMethName.Text.Trim();
                    globalInspectMeth.GetBaseParam().MethName = txt_newMethName.Text.Trim();

                    PublicFuctionMeth.DirectorOperator.ModifyDirName(globalInspectRegion.RegionDir, globalInspectMeth.GetBaseParam().MethType + "_" + oldName, globalInspectMeth.GetBaseParam().MethType + "_" + txt_newMethName.Text.Trim());
                    globalInspectMeth.UpdateInspectMethPath(globalInspectRegion.RegionDir + "\\" + txt_newMethName.Text.Trim() + "\\");
                    globalInspectRegion.SaveParam();
                    lbx_meth.Items[i] = txt_newMethName.Text.Trim();
                    //if (A_UpdateInspectPlat != null)
                    //{
                    //    A_UpdateInspectPlat(globalInspectPlat);
                    //}
                    MessageBox.Show("修改成功,注意前往自定义报表输出处重新修改编辑");
                }
            }
            else
            {
                MessageBox.Show("未选择需要修改的方法");
            }
        }

        private void txt_methBin_TextChanged(object sender, EventArgs e)
        {
            if (globalInspectMeth != null)
            {
                try
                {
                    globalInspectMeth.GetBaseParam().MethNGBin = Convert.ToInt32(txt_methBin.Text.Trim());
                }
                catch (Exception ex)
                {
                    MessageBox.Show("特殊字符不能设置");
                }

            }
        }

        private void btn_addNewMeth_Click(object sender, EventArgs e)
        {
            if (globalInspectRegion != null)
            {
                if (txt_newInspectMethName.Text.Trim() == "")
                {
                    MessageBox.Show("名称不能为空！");
                    return;
                }
                foreach (var item in globalInspectRegion.InspectMeths)
                {
                    if (item.GetBaseParam().MethName == txt_newInspectMethName.Text.Trim())
                    {
                        MessageBox.Show("已有同名方法，请重新命名");
                        return;
                    }
                }
                if (cbx_inspectMethType.SelectedItem == null)
                {
                    MessageBox.Show("请选择方法类型");
                    return;
                }
                if (DialogResult.Yes == MessageBox.Show("是否向:" + globalInspectRegion.RegionName + "添加方法 " + cbx_inspectMethType.SelectedItem.ToString() + "_ " + txt_newInspectMethName.Text.Trim(), "tips", MessageBoxButtons.YesNo))
                {
                    string str = cbx_inspectMethType.SelectedItem.ToString();
                    InspectMeths.ICOTInspectMeth methItem = globalInspectRegion.AddNewInspectMeth((InspectMethType)Enum.Parse(typeof(InspectMethType), str), txt_newInspectMethName.Text.Trim());

                    globalInspectRegion.regionParam.inspectMethsType.Add((InspectMethType)Enum.Parse(typeof(InspectMethType), str));
                    globalInspectRegion.regionParam.inspectMethsName.Add(txt_newInspectMethName.Text.Trim());
                    globalInspectPlat.inspectPlatParam.methPriorityManager.AddPriorityMeth(globalInspectItem.InspectItemName + "&" + globalInspectDieType.DieTypeName + "&" + globalInspectRegion.RegionName + "&" + txt_newInspectMethName.Text.Trim(), methItem.GetBaseParam().MethNGBin.ToString());
                    lbx_meth.Items.Add(txt_newInspectMethName.Text.Trim());
                    //if (A_UpdateInspectPlat != null)
                    //{
                    //    A_UpdateInspectPlat(globalInspectPlat);
                    //}
                    globalInspectRegion.SaveParam();
                    globalInspectPlat.SaveParam(true);
                    MessageBox.Show("添加方法成功");
                }
            }
            else
            {
                MessageBox.Show("未选择要添加到的检测区域");
            }
        }

        private void btn_delCurMeth_Click(object sender, EventArgs e)
        {
            if (globalInspectMeth != null)
            {
                if (DialogResult.Yes == MessageBox.Show("是否删除方法:" + globalInspectMeth.GetBaseParam().MethType + "_" + globalInspectMeth.GetBaseParam().MethName, "tips", MessageBoxButtons.YesNo))
                {
                    if (Directory.Exists(globalInspectRegion.RegionDir + "\\" + globalInspectMeth.GetBaseParam().MethType + "_" + globalInspectMeth.GetBaseParam().MethName))
                    {
                        Directory.Delete(globalInspectRegion.RegionDir + "\\" + globalInspectMeth.GetBaseParam().MethType + "_" + globalInspectMeth.GetBaseParam().MethName, true);
                        globalInspectRegion.InspectMeths.Remove(globalInspectMeth);
                        globalInspectRegion.regionParam.inspectMethsName.Remove(globalInspectMeth.GetBaseParam().MethName);
                        globalInspectRegion.regionParam.inspectMethsType.Remove(globalInspectMeth.GetBaseParam().MethType);
                        globalInspectPlat.inspectPlatParam.methPriorityManager.DeletePriorityMeth(globalInspectItem.InspectItemName, globalInspectRegion.RegionName, globalInspectMeth.GetBaseParam().MethName);
                        lbx_meth.Items.Remove(globalInspectMeth.GetBaseParam().MethName);

                        globalInspectRegion.SaveParam();
                        globalInspectPlat.SaveParam(true);
                        //if (A_UpdateInspectPlat != null)
                        //{
                        //    A_UpdateInspectPlat(globalInspectPlat);
                        //}
                        MessageBox.Show("删除成功，请前往自定义报表编辑功能进行重新编辑");
                    }
                    else
                    {
                        MessageBox.Show("路径不存在,无法删除:" + globalInspectRegion.RegionDir + "\\" + globalInspectMeth.GetBaseParam().MethType + "_" + globalInspectMeth.GetBaseParam().MethName);
                    }
                }
            }
        }

        private void hWindow_main_SignalClick(object sender, HMouseEventArgs e)
        {
            if (isManagerDie)
            {
                if (globalInspectDie!=null)
                {
                    HObject dieArea;
                 
                    HOperatorSet.GenRectangle2(out dieArea, (double)e.Y, (double)e.X, 0, globalInspectDieType.inspectDieTypeParam.AreaWidth / 2, globalInspectDieType.inspectDieTypeParam.AreaHeight / 2);

                    hWindow_main.ClearROI();
                    hWindow_main.DispObj(dieArea);

                    if (DialogResult.OK == MessageBox.Show("是否更新" + globalInspectDie.DieName + "的检测范围？？", "tips", MessageBoxButtons.OKCancel))
                    {

                        globalInspectDie.inspectDieParam.DieRow = Convert.ToInt16(nud_dieRow.Value);
                        globalInspectDie.inspectDieParam.DieColumn = Convert.ToInt16(nud_dieColumn.Value);
                        globalInspectDie.inspectDieParam.DieCenterRow = e.Y;
                        globalInspectDie.inspectDieParam.DieCenterColumn = e.X;
                        globalInspectDie.inspectDieParam.DieCenterPhi = 0;
                        globalInspectDie.inspectDieParam.DieLength1 = globalInspectDieType.inspectDieTypeParam.AreaWidth / 2;
                        globalInspectDie.inspectDieParam.DieLength2 = globalInspectDieType.inspectDieTypeParam.AreaHeight / 2;

                        globalInspectDie.DieArea.Dispose();
                        globalInspectDie.DieArea = dieArea.Clone();
                        dieArea.Dispose();
                    }
               
                }
                isManagerDie = false;
            }
        }

        private void btn_managerDieArea_Click(object sender, EventArgs e)
        {
            if (globalInspectDieType != null)
            {
                hWindow_main.Focus();
                HTuple row1, col1, row2, col2;
                HOperatorSet.DrawRectangle1(hWindow_main.HalconWindow, out row1, out col1, out row2, out col2);

                HObject rec;
                HOperatorSet.GenRectangle1(out rec, row1, col1, row2, col2);
                hWindow_main.DispObj(rec);

                globalInspectDieType.inspectDieTypeParam.AreaHeight = row2 - row1;
                globalInspectDieType.inspectDieTypeParam.AreaWidth = col2 - col1;

                row1.Dispose();
                col1.Dispose();
                row2.Dispose();
                col2.Dispose();

                rec.Dispose();
            }
        }

        private void lbx_region_MeasureItem(object sender, MeasureItemEventArgs e)
        {
            e.ItemHeight = e.ItemHeight + 12;
        }

        private void lbx_region_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbx_region.SelectedItem != null&& globalInspectDie!=null)
            {
                globalInspectRegion = globalInspectDie.GetRegionItem(lbx_region.SelectedItem.ToString());
                if (globalInspectRegion != null)
                {
                    lbx_meth.Items.Clear();
                    globalInspectMeth = null;
                    foreach (var item in globalInspectRegion.InspectMeths)
                    {
                        lbx_meth.Items.Add(item.GetBaseParam().MethName.ToString());
                    }
                    lbl_curRegion.Text = globalInspectRegion.RegionName;
                    lbl_curRegion.BackColor = globalInspectRegion.regionParam.RegionColor;
                }
            }
        }

        private void lbx_meth_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (globalInspectRegion != null && lbx_meth.SelectedItem != null)
            {
                globalInspectMeth = globalInspectRegion.GetInspectMethByName(lbx_meth.SelectedItem.ToString());
                lbl_curMeth.Text = globalInspectMeth.GetBaseParam().MethName;
                txt_methBin.Text = globalInspectMeth.GetBaseParam().MethNGBin.ToString();
            }
            string[] methType = Enum.GetNames(typeof(InspectMethType));
            cbx_inspectMethType.Items.Clear();
            foreach (var item in methType)
            {
                cbx_inspectMethType.Items.Add(item);
            }
        }

        private void btn_setCryRC_Click(object sender, EventArgs e)
        {
            if (globalInspectDie != null)
            {

                globalInspectDie.inspectDieParam.DieRow = Convert.ToInt16(nud_dieRow.Value);
                globalInspectDie.inspectDieParam.DieColumn = Convert.ToInt16(nud_dieColumn.Value);

                MessageBox.Show("晶粒" + globalInspectDie.DieName + "设置:" + globalInspectDie.inspectDieParam.DieRow + "行" + globalInspectDie.inspectDieParam.DieColumn + "列完成");


                globalInspectDieType.inspectDieTypeParam.RowScanCount = globalInspectDieType.Dies.Max(s => s.inspectDieParam.DieRow) + 1;
                globalInspectDieType.inspectDieTypeParam.ColumnScanCount = globalInspectDieType.Dies.Max(s => s.inspectDieParam.DieColumn) + 1;


                lbl_rowStep.Text = globalInspectDieType.inspectDieTypeParam.RowScanCount.ToString();
                lbl_columnStep.Text = globalInspectDieType.inspectDieTypeParam.ColumnScanCount.ToString();
            }
        }

        private void btn_methDefectSetSame_Click(object sender, EventArgs e)
        {
            if (globalInspectDieType != null && globalInspectDie != null)
            {
                foreach (VisionInspectDie die in globalInspectDieType.Dies)
                {
                    if (globalInspectDie.DieName != die.DieName)
                    {
                        foreach (CartoonRegion region in globalInspectDie.regions)
                        {
                            if (die.regions.Find(s => s.RegionName == region.RegionName) == null)
                            {
                                CartoonRegion newRegion = new CartoonRegion(die.InspectDiePath, region.RegionName, region.regionParam.RegionColor);
                                die.regions.Add(newRegion);
                                die.inspectDieParam.Regions.Add(region.RegionName);

                                foreach (InspectMeths.ICOTInspectMeth meth in region.InspectMeths)
                                {
                                    newRegion.AddNewInspectMeth(meth.GetBaseParam().MethType, meth.GetBaseParam().MethName);
                                }
                            }
                        }
                    }
                }
            }
        }

        private void lbx_region_DoubleClick(object sender, EventArgs e)
        {
            if (lbx_region.SelectedItem != null && globalInspectDie != null && lbx_region.SelectedIndex != -1)
            {
                globalInspectRegion = globalInspectDie.GetRegionItem(lbx_region.SelectedItem.ToString());
                if (globalInspectRegion != null)
                {
                    lbx_meth.Items.Clear();
                    globalInspectMeth = null;
                    foreach (var item in globalInspectRegion.InspectMeths)
                    {
                        lbx_meth.Items.Add(item.GetBaseParam().MethName.ToString());
                    }
                    lbl_curRegion.Text = globalInspectRegion.RegionName;
                    lbl_curRegion.BackColor = globalInspectRegion.regionParam.RegionColor;
                }
            }
        }
    }
}
