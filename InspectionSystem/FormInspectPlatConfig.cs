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
    public partial class FormInspectPlatConfig : Form
    {
        VisionInspectPlat globalInspectPlat;
        VisionInspectItem globalInspectItem;
        //COWInspectImgItem globalInspectImg;
        CartoonRegion globalInspectRegion;
        InspectMeths.ICOTInspectMeth globalInspectMeth;

        //通知窗体更新
        public Action<VisionInspectPlat> A_UpdateInspectPlat;

        public FormInspectPlatConfig(VisionInspectPlat inspectPlat)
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

            cbx_analyzeUnit.DataSource = Enum.GetValues(typeof(InspectPlatConfig.AnalyzeUnit));
           
            cbx_analyzeUnit.DataBindings.Add(new Binding("SelectedIndex", globalInspectPlat.platConfig, "mAnalyzeUnit"));
   
            string[] type = Enum.GetNames(typeof(InspectMethType));
            foreach (var item in type)
            {
                cbx_inspectMethType.Items.Add(item);
            }
            btn_OKCryColor.BackColor = globalInspectPlat.platConfig.OKCryColor;
            txt_pixelSize.Text = globalInspectPlat.platConfig.PixelSize.ToString();
        }

        private void FormInspectPlatConfig_Load(object sender, EventArgs e)
        {

        }

        private void lbx_inspectItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbx_inspectItem.SelectedItem!=null)
            {
                globalInspectPlat.GetInspectItem(lbx_inspectItem.SelectedItem.ToString(), out globalInspectItem);
                lbl_curItem.Text = globalInspectItem.InspectItemName;
                //nud_inspectImgIndex.Value = globalInspectItem.inspectItemParam.ImageIndex + 1;
                
             
                lbx_region.Items.Clear();
                lbx_meth.Items.Clear();

            
                globalInspectRegion = null;
                globalInspectMeth = null;

                foreach (var item in globalInspectItem.regions)
                {
                    lbx_region.Items.Add(item.RegionName);
                }
            }
        }

        private void lbx_region_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbx_region.SelectedItem!=null)
            {
                globalInspectRegion = globalInspectItem.GetRegionItem(lbx_region.SelectedItem.ToString());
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
                    txt_newBin.Text = globalInspectRegion.regionParam.NGBin.ToString();
                }
            }
        }

        private void lbx_meth_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (globalInspectRegion != null&& lbx_meth.SelectedItem != null)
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
            if (A_UpdateInspectPlat != null)
            {
                A_UpdateInspectPlat(globalInspectPlat);
            }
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
                            if (A_UpdateInspectPlat != null)
                            {
                                A_UpdateInspectPlat(globalInspectPlat);
                            }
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


        private void ModifyDirName(string dirPath,string oldName,string newName)
        {
            if (Directory.Exists(dirPath + "\\" + oldName))
            {
                DirectoryInfo directoryInfo = new DirectoryInfo(dirPath + "\\" + oldName);
                directoryInfo.MoveTo(dirPath + "\\" + newName);
            }
        }



        private void lbx_region_DrawItem(object sender, DrawItemEventArgs e)
        {
            int index = e.Index;//获取当前要进行绘制的行的序号，从0开始。
            if (index!=-1)
            {
                Graphics g = e.Graphics;//获取Graphics对象。
                Rectangle bound = e.Bounds;//获取当前要绘制的行的一个矩形范围。
                string text = lbx_region.Items[index].ToString();//获取当前要绘制的行的显示文本。
                if ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
                {
                    //如果当前行为选中行。
                    //绘制选中时要显示的蓝色边框。
                    g.DrawRectangle(Pens.Red, bound.Left, bound.Top, bound.Width - 1, bound.Height - 1);
                    Rectangle rect = new Rectangle(bound.Left+2, bound.Top+2,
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
        private Brush GetBrush(int index)
        {
            Brush brush = new SolidBrush(globalInspectItem.GetRegionItem(lbx_region.Items[index].ToString()).regionParam.RegionColor);
            return brush;
        }
        private void lbx_region_MeasureItem(object sender, MeasureItemEventArgs e)
        {
            e.ItemHeight = e.ItemHeight + 12;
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

                    foreach (MatchMeths.MatchDiff item in globalInspectItem.matchMeth.matchParam.MatchDiffs)
                    {
                        if (item.InspectItemName== oldName)
                        {
                            item.InspectItemName = txt_newItemName.Text.Trim();
                        }
                    }

                    globalInspectItem.InspectItemName = txt_newItemName.Text.Trim();
                    globalInspectItem.InspectItemPath = globalInspectPlat.InspectPlatPath + "\\" + txt_newItemName.Text.Trim() + "\\";

                 
                    ModifyDirName(globalInspectPlat.InspectPlatPath, oldName, txt_newItemName.Text.Trim());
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
        private void btn_modifyRegionName_Click(object sender, EventArgs e)
        {
            if (txt_newRegionName.Text.Trim() == null)
            {
                MessageBox.Show("修改名称不能为空！");
                return;
            }
            foreach (var item in globalInspectItem.regions)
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
                    int i = globalInspectItem.regions.IndexOf(globalInspectRegion);
                    string oldName = globalInspectRegion.RegionName;
                    globalInspectItem.inspectItemParam.Regions[i] = txt_newRegionName.Text.Trim();
                    globalInspectRegion.RegionName = txt_newRegionName.Text.Trim();
                    globalInspectRegion.regionParam.RegionName = txt_newRegionName.Text.Trim();
                    globalInspectRegion.RegionDir = globalInspectItem.InspectItemPath + "\\" + txt_newRegionName.Text.Trim() + "\\";
                    ModifyDirName(globalInspectItem.InspectItemPath, oldName, txt_newRegionName.Text.Trim());
                    globalInspectRegion.UpdateInspectMethPath(globalInspectItem.InspectItemPath + "\\" + txt_newRegionName.Text.Trim() + "\\");
                    globalInspectItem.SaveParam();
                    lbx_region.Items[i] = txt_newRegionName.Text.Trim();
                    if (A_UpdateInspectPlat!=null)
                    {
                        A_UpdateInspectPlat(globalInspectPlat);
                    }
                    MessageBox.Show("修改成功,注意前往自定义报表输出处重新修改编辑");
                }
            }
            else
            {
                MessageBox.Show("未选择需要修改的区域");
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

                    ModifyDirName(globalInspectRegion.RegionDir, globalInspectMeth.GetBaseParam().MethType + "_" + oldName, globalInspectMeth.GetBaseParam().MethType + "_" + txt_newMethName.Text.Trim());
                    globalInspectMeth.UpdateInspectMethPath(globalInspectRegion.RegionDir + "\\" + txt_newMethName.Text.Trim() + "\\");
                    globalInspectRegion.SaveParam();
                    lbx_meth.Items[i] = txt_newMethName.Text.Trim();
                    if (A_UpdateInspectPlat!=null)
                    {
                        A_UpdateInspectPlat(globalInspectPlat);
                    }
                    MessageBox.Show("修改成功,注意前往自定义报表输出处重新修改编辑");
                }
            }
            else
            {
                MessageBox.Show("未选择需要修改的方法");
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

        private void btn_modifyRegionColor_Click(object sender, EventArgs e)
        {
            if (globalInspectRegion != null)
            {
                if (DialogResult.OK== MessageBox.Show("是否修改"+globalInspectRegion.RegionName+"的颜色","tips",MessageBoxButtons.OKCancel))
                {
                    globalInspectRegion.regionParam.RegionColor = btn_modiRegionColor.BackColor;
                    globalInspectRegion.SaveParam();

                    if (A_UpdateInspectPlat!=null)
                    {
                        A_UpdateInspectPlat(globalInspectPlat);
                    }
                }
            }
            else
            {
                MessageBox.Show("未选择要修改的颜色项");
            }
        }

        private void btn_delCurRegion_Click(object sender, EventArgs e)
        {
            if (globalInspectRegion != null)
            {
                if (DialogResult.Yes == MessageBox.Show("是否删除区域:"+globalInspectRegion.RegionName+"?","tips",MessageBoxButtons.YesNo))
                {
                    if (Directory.Exists(globalInspectItem.InspectItemPath + "\\" + globalInspectRegion.RegionName))
                    {
                        Directory.Delete(globalInspectItem.InspectItemPath + "\\" + globalInspectRegion.RegionName, true);
                        globalInspectItem.regions.Remove(globalInspectRegion);
                        globalInspectItem.inspectItemParam.Regions.Remove(globalInspectRegion.RegionName);
                        lbx_region.Items.Remove(globalInspectRegion.RegionName);

                        globalInspectItem.SaveParam();
                        if (A_UpdateInspectPlat != null)
                        {
                            A_UpdateInspectPlat(globalInspectPlat);
                        }
                    }
                    else
                    {
                        MessageBox.Show("路径不存在,无法删除:" + globalInspectItem.InspectItemPath + "\\" + globalInspectRegion.RegionName);
                    }
                }
            }
            else
            {
                MessageBox.Show("未选择要删除的检测区域！");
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

        private void btn_addNewRegion_Click(object sender, EventArgs e)
        {
            if (globalInspectItem != null)
            {
                if (txt_newCartRegionName.Text.Trim() == "")
                {
                    MessageBox.Show("名称不能为空！");
                    return;
                }
                foreach (var item in globalInspectItem.regions)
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
                foreach (var item in globalInspectItem.regions)
                {
                    if (item is CartoonRegion)
                    {
                        num++;
                    }
                }

                globalInspectItem.regions.Add(new CartoonRegion(globalInspectItem.InspectItemPath, txt_newCartRegionName.Text.Trim(), btn_selectColor.BackColor, num));
                globalInspectItem.inspectItemParam.Regions.Add(txt_newCartRegionName.Text.Trim());
                globalInspectItem.SaveParam();

                lbx_region.Items.Add(txt_newCartRegionName.Text.Trim());
                if (A_UpdateInspectPlat != null)
                {
                    A_UpdateInspectPlat(globalInspectPlat);
                }
                MessageBox.Show("添加区域:" + txt_newCartRegionName.Text.Trim() + "成功");
            }
            else
            {
                MessageBox.Show("未选择检测项");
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
                        if (A_UpdateInspectPlat != null)
                        {
                            A_UpdateInspectPlat(globalInspectPlat);
                        }
                        MessageBox.Show("删除成功，请前往自定义报表编辑功能进行重新编辑");
                    }
                    else
                    {
                        MessageBox.Show("路径不存在,无法删除:" + globalInspectRegion.RegionDir + "\\" + globalInspectMeth.GetBaseParam().MethType + "_" + globalInspectMeth.GetBaseParam().MethName);
                    }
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
                    globalInspectPlat.inspectPlatParam.methPriorityManager.AddPriorityMeth(globalInspectPlat.inspectPlatParam.InspectPlatType.ToString() + "&" + globalInspectItem.InspectItemName + "&" + globalInspectRegion.RegionName + "&" + txt_newInspectMethName.Text.Trim(), methItem.GetBaseParam().MethNGBin.ToString());
                    lbx_meth.Items.Add(txt_newInspectMethName.Text.Trim());
                    if (A_UpdateInspectPlat!=null)
                    {
                        A_UpdateInspectPlat(globalInspectPlat);
                    }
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

        private void nud_inspectImgIndex_ValueChanged(object sender, EventArgs e)
        {
            //if (globalInspectItem!=null)
            //{
            //    globalInspectItem.inspectItemParam.ImageIndex = Convert.ToInt16(nud_inspectImgIndex.Value) - 1;
            //}
        }

       

        private void txt_newBin_TextChanged(object sender, EventArgs e)
        {
            if (globalInspectRegion!=null)
            {
                try
                {
                    globalInspectRegion.regionParam.NGBin = Convert.ToInt32(txt_newBin.Text.Trim());
                }
                catch (Exception ex)
                {
                    MessageBox.Show("特殊字符不能设置");
                }
               
            }
        }

        private void btn_OKCryColor_Click(object sender, EventArgs e)
        {
            ColorDialog ColorForm = new ColorDialog();
            if (ColorForm.ShowDialog() == DialogResult.OK)
            {
                Color GetColor = ColorForm.Color;
                //GetColor就是用户选择的颜色，接下来就可以使用该颜色了
                btn_OKCryColor.BackColor = GetColor;
                globalInspectPlat.platConfig.OKCryColor = GetColor;
            }
        }

        private void Txt_methBin_TextChanged(object sender, EventArgs e)
        {
            if (globalInspectMeth != null)
            {
                try
                {
                    globalInspectMeth.GetBaseParam().MethNGBin = txt_methBin.Text.Trim();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("特殊字符不能设置");
                }

            }
        }

    

        private void txt_pixelSize_TextChanged(object sender, EventArgs e)
        {
            try
            {
                globalInspectPlat.platConfig.PixelSize = Convert.ToDouble(txt_pixelSize.Text);
            }
            catch (Exception)
            {

                throw;
            }
           
        }

    
    }
}
