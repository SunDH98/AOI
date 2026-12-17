using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using HalconDotNet;
using System.IO;
using InspectionSystem;
using System.Text.RegularExpressions;
using System.Reflection;

namespace InspectionSystem
{
    public partial class ModelMatch : Form
    {
 
        public class ColorRegion
        {
            public ColorRegion(Color color,HObject region)
            {
                Color = color;
                Region = region;
            }

            public Color Color;
            public HObject Region;

        }
   
        public ModelMatch(VisionInspectPlat inspectPlat)
        {
            InitializeComponent();
            Init();
            this.globalInspectPlat = inspectPlat;

            int LocationX = 5;
            int LocationY = 20;
            bool first = true;
            RadioButton radioButton;
            foreach (var item in inspectPlat.InspectItems)
            {
                radioButton = new RadioButton();
                radioButton.Text = item.InspectItemName;
               
                radioButton.TextAlign = ContentAlignment.MiddleCenter;
                if (first)
                {
                    radioButton.Location = new Point(LocationX, LocationY);
                    first = false;
                }
                else
                {
                    LocationX = LocationX +100;
                    radioButton.Location = new Point(LocationX, LocationY);
                }

                radioButton.Width = 100;
                radioButton.Height = 30;

                radioButton.CheckedChanged += new EventHandler(rbtn_InspectItem_CheckChanged);
                gbx_InspectItem.Controls.Add(radioButton); 
            }
        }


        public ModelMatch(VisionInspectPlat inspectPlat, BindingList<PublicFuctionMeth.ImageInfo> cartImgInfos)
        {
            InitializeComponent();
            CartImgs = cartImgInfos;
            Init();

       

            this.globalInspectPlat = inspectPlat;
            
            int LocationX = 5;
            int LocationY = 20;
            bool first = true;
            RadioButton radioButton;
            foreach (var item in inspectPlat.InspectItems)
            {
                radioButton = new RadioButton();
                radioButton.Text = item.InspectItemName;

                radioButton.TextAlign = ContentAlignment.MiddleCenter;
                if (first)
                {
                    radioButton.Location = new Point(LocationX, LocationY);
                    first = false;
                }
                else
                {
                    LocationX = LocationX + 100;
                    radioButton.Location = new Point(LocationX, LocationY);
                }

                radioButton.Width = 100;
                radioButton.Height = 30;

                radioButton.CheckedChanged += new EventHandler(rbtn_InspectItem_CheckChanged);
                gbx_InspectItem.Controls.Add(radioButton);
                lbx_CartImg.SelectedIndex = -1;
            }
        }

        VisionInspectPlat globalInspectPlat;
        VisionInspectItem globalInspectItem;
        VisionInspectDieType globalInspectDieType;
        VisionInspectDie globalInspectDie;


        public List<ColorRegion> colorRegions = new List<ColorRegion>();
        //读入的卡通图
        HObject ho_Image = null;
        //分割彩色图像区域
        HObject ho_Color_Region = null;
      
        //选择的对应颜色区域
        HObject ho_SelectRegion = null;

        //选择的区域对应的XLD轮廓数据
        HObject ho_SelectRegionXLD = null;



        private bool FinishWork { get; set; } = false;
        public bool GetWorkState()
        {
            return FinishWork;
        }
        public void ResetWorkState()
        {
            FinishWork = false;
        }




        public BindingList<PublicFuctionMeth.ImageInfo> CartImgs = new BindingList<PublicFuctionMeth.ImageInfo>();

        public void Init()
        {
       
            HOperatorSet.GenEmptyObj(out ho_Image);
            HOperatorSet.GenEmptyObj(out ho_Color_Region);
            HOperatorSet.GenEmptyObj(out ho_SelectRegion);
            HOperatorSet.GenEmptyObj(out ho_SelectRegionXLD);
         
       
            lbx_CartImg.DataSource = CartImgs;
            lbx_CartImg.DisplayMember = "Name";

        }




        //将CheckBox状态改为取消选中,如果绑定的有事件，并取消事件绑定
        private void ResetCheckBoxControl(Control myControl)
        {
            foreach (Control icrl in myControl.Controls)
            {
                if (!(icrl.HasChildren))
                {
                    if (icrl is System.Windows.Forms.CheckBox)
                    {
                        CheckBox tempCheckbox = icrl as CheckBox;
                        if (tempCheckbox.Name != "ModelType_CheckBox"|| tempCheckbox.Name != "ckb_saveSame")
                        {
                            tempCheckbox.Checked = false;
                        }
                   
                    }
                }
                else
                {
                    ResetCheckBoxControl(icrl);
                }
            }
        }
     
   
        /// <summary>
        /// 创建其它模板事件，如创建Mark点区域模板时
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CreateMarkModel_Button_Click(object sender, EventArgs e)
        {
            try
            {
                FormModelMatchManager formModelMatchManager = new FormModelMatchManager(globalInspectPlat);
                formModelMatchManager.ShowDialog();
                //CreateModel CM = new CreateModel(globalInspectPlat);
                //CM.ShowDialog();
            }
            catch (Exception)
            {

            }
      
        }

        private void btn_LoadCartImg_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog ImageFileDialog = new OpenFileDialog();
                ImageFileDialog.Title = "选择卡通图";

                HTuple Width = null, Height = null;
                if (ImageFileDialog.ShowDialog() == DialogResult.OK)
                {
                    foreach (var item in colorRegions)
                    {
                        item.Region.Dispose();
                    }
                    colorRegions = new List<ColorRegion>();

                    HOperatorSet.ClearWindow(ColorImagehWind.HalconWindow);
                    HOperatorSet.ReadImage(out ho_Image, ImageFileDialog.FileName);
                    HOperatorSet.GetImageSize(ho_Image, out Width, out Height);
                    HOperatorSet.SetPart(ColorImagehWind.HalconWindow, 0, 0, Height - 1, Width - 1);
                    HOperatorSet.DispObj(ho_Image, ColorImagehWind.HalconWindow);
                    SeparateCartImage();
                    PublicFuctionMeth.ImageInfo cartImage = new PublicFuctionMeth.ImageInfo("卡通图" + CartImgs.Count, ho_Image);
                    CartImgs.Add(cartImage);
                    Width.Dispose();
                    Height.Dispose();
                    FinishWork = false;
                }
            }
            catch (HalconException ex)
            {
                MessageBox.Show(ex.Message);
            }

            return;
        }
        public void SeparateCartImage()
        {
            //对彩色图像进行分割
            Separate_Region_ByRGB(ho_Image, ref globalInspectItem);
            //将选择的区域按键状态复位
            ResetCheckBoxControl(this);
            HOperatorSet.ClearWindow(RegionhWind.HalconWindow);
            ho_SelectRegion.Dispose();
            HOperatorSet.GenEmptyObj(out ho_SelectRegion);
        }
        public void Separate_Region_ByRGB(HObject ho_Image, ref InspectionSystem.VisionInspectItem inspectItem)
        {
            HTuple hv_ObjClass = null;
            HObject ho_EmptyImageObject;
            HTuple hv_ImageIsEqualEmpty = null;
            HOperatorSet.GenEmptyObj(out ho_EmptyImageObject);
            HOperatorSet.TestEqualObj(ho_Image, ho_EmptyImageObject, out hv_ImageIsEqualEmpty);
            if (hv_ImageIsEqualEmpty == 1)
            {
                return;
            }

            HOperatorSet.GetObjClass(ho_Image, out hv_ObjClass);
            if (hv_ObjClass != "image")
            {
                return;
            }

            // Local iconic variables 
            #region 变量声明
            HObject ho_Region_R, ho_Region_G, ho_Region_B;
            HObject ho_R, ho_G, ho_B;
            HObject ho_EmptyObject;
            HObject ho_Rectangle = null;

            HTuple isEqual = null;
            HTuple hv_Width = null, hv_Height = null;

            HOperatorSet.GenEmptyObj(out ho_R);
            HOperatorSet.GenEmptyObj(out ho_G);
            HOperatorSet.GenEmptyObj(out ho_B);
            HOperatorSet.GenEmptyObj(out ho_EmptyObject);
            HOperatorSet.GenEmptyObj(out ho_Rectangle);
            HOperatorSet.GenEmptyObj(out ho_Region_R);
            HOperatorSet.GenEmptyObj(out ho_Region_G);
            HOperatorSet.GenEmptyObj(out ho_Region_B);
            #endregion


            colorRegions.Clear();
            int RValue;
            int BValue;
            int GValue;
            //纯色的黑色图像，便于在上面绘制Region区域图像
            HOperatorSet.GetImageSize(ho_Image, out hv_Width, out hv_Height);
            globalInspectItem.inspectItemParam.CartImageWidth = hv_Width;
            globalInspectItem.inspectItemParam.CartImageHeight = hv_Height;


            foreach (var dietype in globalInspectItem.dieTypes)
            {
                foreach (var die in dietype.Dies)
                {
                    foreach (var item in die.regions)
                    {
                        try
                        {
                            Color regionColor = item.regionParam.RegionColor;
                            if (colorRegions.FirstOrDefault(s => s.Color == regionColor) == null)
                            {

                                RValue = (int)regionColor.R;
                                BValue = (int)regionColor.B;
                                GValue = (int)regionColor.G;

                                ho_R.Dispose(); ho_G.Dispose(); ho_B.Dispose();
                                HOperatorSet.Decompose3(ho_Image, out ho_R, out ho_G, out ho_B);
                                HOperatorSet.Threshold(ho_R, out ho_Region_R, RValue - 1, RValue);
                                HOperatorSet.Threshold(ho_G, out ho_Region_G, GValue - 1, GValue);
                                HOperatorSet.Threshold(ho_B, out ho_Region_B, BValue - 1, BValue);

                                //获取卡通图对应的颜色
                                HObject colorRegion;
                                HOperatorSet.GenEmptyObj(out colorRegion);
                                HOperatorSet.Intersection(ho_Region_G, ho_Region_R, out ho_Region_G);
                                HOperatorSet.Intersection(ho_Region_B, ho_Region_G, out ho_Region_G);
                                HOperatorSet.Union2(colorRegion, ho_Region_G, out colorRegion);
                                HOperatorSet.Connection(colorRegion, out colorRegion);
                                HOperatorSet.SelectShape(colorRegion, out colorRegion, "area", "and", 1, 99999999);
                                item.regionParam.ImgHeight = hv_Height;
                                item.regionParam.ImgWidth = hv_Width;
                                colorRegions.Add(new ColorRegion(regionColor, colorRegion.Clone()));
                            }
                        }
                        catch (Exception ex)
                        {

                        }
                    }
                }
            }

      
            ho_R.Dispose();
            ho_G.Dispose();
            ho_B.Dispose();
            ho_EmptyObject.Dispose();

            return;
        }

        private void btn_SaveInspectItem_Click(object sender, EventArgs e)
        {
            HTuple hv_IsEqual = new HTuple();
    
            HObject EmptyObj;
            HOperatorSet.GenEmptyObj(out EmptyObj);

            if (globalInspectItem != null)
            {   
                //将原始图片保存
                try
                {
                    HOperatorSet.WriteImage(ho_Image, "bmp", 0, globalInspectItem.InspectItemPath + "\\" + "ColorFul.bmp");
                    HTuple width, height;
                    HOperatorSet.GetImageSize(ho_Image, out width, out height);
                    globalInspectItem.inspectItemParam.CartImageWidth = width;
                    globalInspectItem.inspectItemParam.CartImageHeight = height;
                    globalInspectPlat.inspectPlatParam.CryImgWidth = width;
                    globalInspectPlat.inspectPlatParam.CryImgHeight = height;
               
                    globalInspectPlat.SaveParam();
                    MessageBox.Show(globalInspectItem.InspectItemPath + ":获取卡通图区域并保存成功");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }

                foreach (var dietype in globalInspectItem.dieTypes)
                {
                    foreach (var die in dietype.Dies)
                    {
                        if (!globalInspectPlat.inspectPlatParam.MuiltDie)
                        {
                            die.DieArea.Dispose();
                            HOperatorSet.GenRectangle1(out die.DieArea, 0, 0, globalInspectItem.inspectItemParam.CartImageHeight - 1, globalInspectItem.inspectItemParam.CartImageWidth - 1);
                           
                        }
                        foreach (var item in die.regions)
                        {
                            try
                            {
                                ColorRegion itemRegion = colorRegions.Find(s => s.Color == item.regionParam.RegionColor);
                                if (itemRegion != null)
                                {
                                    HOperatorSet.TestEqualObj(itemRegion.Region, EmptyObj, out hv_IsEqual);
                                    if (hv_IsEqual.Length > 0 && hv_IsEqual != 1)
                                    {
                                        HObject region;
                                        HOperatorSet.Intersection(die.DieArea, itemRegion.Region, out region);

                                        item.UpdateInspectRegion(region);
                                        region.Dispose();
                                    }
                                    else
                                    {
                                        HObject ho_Rectangle;
                                        HOperatorSet.GenEmptyRegion(out ho_Rectangle);
                                        item.UpdateInspectRegion(ho_Rectangle);
                                        ho_Rectangle.Dispose();
                                    }
                                    item.SaveInspectRegion();
                                    item.SaveParam();
                                }
                                else
                                {
                                    MessageBox.Show("没有该颜色区域:" + item.regionParam.RegionColor.ToString());
                                }
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show("保存" + item.RegionName + "时候失败:" + ex.ToString());
                            }
                            die.SaveParam();
                        }
                    }
                }
              
             
            }
            FinishWork = true;

            hv_IsEqual.Dispose();
            EmptyObj.Dispose();
        }

        private void rbtn_InspectItem_CheckChanged(object sender, EventArgs e)
        {
            for (int i = 0; i < gbx_InspectItem.Controls.Count; i++)
            {
                RadioButton radioButton = (RadioButton)gbx_InspectItem.Controls[i];
                if (radioButton.Checked)
                {
                    globalInspectPlat.GetInspectItem(radioButton.Text, out globalInspectItem);
                    break;
                }
            }

            btn_LoadCartImg.Enabled = true;
            btn_SaveInspectItem.Enabled = true;
            int LocationX = 20;
            int LocationY = 30;
            int count = 0;

            gbx_dieType.Controls.Clear();
            foreach (VisionInspectDieType dieType in globalInspectItem.dieTypes)
            {
                RadioButton checkBox = new RadioButton();
                checkBox.Text = dieType.DieTypeName;

                checkBox.BackColor = dieType.inspectDieTypeParam.RegionColor;
                checkBox.Width = 80;
       
                LocationX = 20 + 100 * count;
                count++;
                checkBox.Location = new Point(LocationX, LocationY);

                checkBox.CheckedChanged += new EventHandler(CheckedChangedDieType);
                gbx_dieType.Controls.Add(checkBox);

            }

            gbx_die.Controls.Clear();
            gbx_regionSelect.Controls.Clear();
            lbx_regions.Items.Clear();

            if (lbx_CartImg.Items.Count > 0)
            {
                lbx_CartImg.SelectedIndex = -1;
                lbx_CartImg.SelectedIndex = 0;
            }
        }
       

        HObject singleRegion;

        private void lbx_regions_DoubleClick(object sender, EventArgs e)
        {
            string regionName = lbx_regions.SelectedItem.ToString();
            FormCartRegionManager formCartRegionManager = new FormCartRegionManager(regionName,globalInspectPlat, globalInspectItem, globalInspectDie);
            formCartRegionManager.ShowDialog();
            if (formCartRegionManager.DialogResult == DialogResult.Cancel)
            {
                if (DialogResult.Yes== MessageBox.Show("是否保存编辑区域？？","提示",MessageBoxButtons.YesNo))
                {
                    CartoonRegion ModifyRegion = globalInspectDie.GetRegionItem(regionName);
                    HObject emptyobj;
                    HOperatorSet.GenEmptyObj(out emptyobj);
                    HTuple hv_IsEqual = new HTuple();
                    HObject managerRegion = formCartRegionManager.GetManagerRegion();
                    HOperatorSet.Union1(managerRegion, out managerRegion);
                    HOperatorSet.TestEqualObj(managerRegion, emptyobj, out hv_IsEqual);
                    if (hv_IsEqual != 1)
                    {
                        ModifyRegion.regionParam.ImgWidth = globalInspectItem.inspectItemParam.CartImageWidth;
                        ModifyRegion.regionParam.ImgHeight = globalInspectItem.inspectItemParam.CartImageHeight;
                        ModifyRegion.UpdateInspectRegion(managerRegion);
                        ModifyRegion.SaveInspectRegion();
                        ModifyRegion.SaveParam();
                    }
                    MessageBox.Show("编辑区域已保存");
                    emptyobj.Dispose();
                    hv_IsEqual.Dispose();
                }
              
            }
        }

        private void lbx_regions_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index!=-1)
            {
                CartoonRegion cartoonRegion = globalInspectDie.GetRegionItem(lbx_regions.Items[e.Index].ToString());
                if (cartoonRegion != null)
                {
                    e.DrawBackground();
                    e.DrawFocusRectangle();
                    e.Graphics.FillRectangle(new SolidBrush(cartoonRegion.regionParam.RegionColor), e.Bounds);//绘制背景
                    e.Graphics.DrawString(lbx_regions.Items[e.Index].ToString(), e.Font, new SolidBrush(e.ForeColor), e.Bounds);//绘制文字
                }
            }
   
        }

        private void lbx_regions_MeasureItem(object sender, MeasureItemEventArgs e)
        {
            e.ItemHeight = e.ItemHeight + 12;
        }
  
        private void btn_updateSelectRegion_Click(object sender, EventArgs e)
        {
            if (globalInspectDie!=null)
            {
                foreach (Control icrl in gbx_regionSelect.Controls)
                {
                    if (icrl is System.Windows.Forms.CheckBox)
                    {
                        CheckBox tempCheckbox = icrl as CheckBox;
                        if (tempCheckbox.Checked)
                        {
                            CartoonRegion cartoonRegion = globalInspectDie.regions.Find(s => s.regionParam.RegionColor == tempCheckbox.BackColor);
                            if (cartoonRegion != null)
                            {
                                if (DialogResult.Yes == MessageBox.Show("是否更新|" + cartoonRegion.RegionName + "|的卡通区域??", "tips", MessageBoxButtons.YesNo))
                                {
                                    ColorRegion colorRegion = colorRegions.Find(s => s.Color == cartoonRegion.regionParam.RegionColor);
                                    if (colorRegion != null)
                                    {
                                        cartoonRegion.UpdateInspectRegion(colorRegion.Region);
                                        cartoonRegion.SaveInspectRegion();
                                        cartoonRegion.SaveParam();
                                    }
                                    else
                                    {
                                        if (DialogResult.Yes == MessageBox.Show("未找到与|" + cartoonRegion.RegionName + "|相同的颜色区域,是否继续更新为整个卡通图区域大小", "tips", MessageBoxButtons.YesNo))
                                        {
                                            HObject ho_Rectangle;
                                            HOperatorSet.GenRectangle1(out ho_Rectangle, 0, 0, cartoonRegion.regionParam.ImgHeight - 1, cartoonRegion.regionParam.ImgWidth - 1);
                                            cartoonRegion.UpdateInspectRegion(ho_Rectangle);
                                            cartoonRegion.SaveInspectRegion();
                                            cartoonRegion.SaveParam();
                                        }
                                    }
                                }

                            }

                        }
                    }
                }
            }
       
            FinishWork = true;
        }

        private void btn_reset_Click(object sender, EventArgs e)
        {
            foreach (Control icrl in gbx_regionSelect.Controls)
            {
                if (icrl is System.Windows.Forms.CheckBox)
                {
                    CheckBox tempCheckbox = icrl as CheckBox;
                    tempCheckbox.Checked = false;
                }
            }
        }

        private void ModelMatch_Load(object sender, EventArgs e)
        {
            if (lbx_CartImg.Items.Count>0)
            {
                lbx_CartImg.SelectedIndex = 0;
            }
        }

        private void lbx_regions_Click(object sender, EventArgs e)
        {
            if (lbx_regions.SelectedIndex != -1)
            {
                if (globalInspectDie != null)
                {
                    CartoonRegion cartoonRegion = globalInspectDie.GetRegionItem(lbx_regions.SelectedItem.ToString());
                    if (cartoonRegion != null)
                    {

                        HOperatorSet.ClearWindow(RegionhWind.HalconWindow);

                        HOperatorSet.SetPart(RegionhWind.HalconWindow, 0, 0, globalInspectItem.inspectItemParam.CartImageHeight - 1, globalInspectItem.inspectItemParam.CartImageWidth - 1);
                        HOperatorSet.DispObj(cartoonRegion.CartRegion, RegionhWind.HalconWindow);
                    }
                }
            }
        }

        private void lbx_CartImg_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (lbx_CartImg.SelectedIndex != -1)
            {
                HTuple Width = new HTuple();
                HTuple Height = new HTuple();

                HOperatorSet.ClearWindow(ColorImagehWind.HalconWindow);
                ho_Image = CartImgs[lbx_CartImg.SelectedIndex].Image.Clone();
                Width.Dispose();
                Height.Dispose();
                HOperatorSet.GetImageSize(ho_Image, out Width, out Height);
                HOperatorSet.SetPart(ColorImagehWind.HalconWindow, 0, 0, Height - 1, Width - 1);
                HOperatorSet.DispObj(ho_Image, ColorImagehWind.HalconWindow);
              
                if (globalInspectItem != null)
                {
                    SeparateCartImage();
                }
            }
        }

        /// <summary>
        /// 出现区域checkBox变换
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CheckedChangedRegion(object sender, EventArgs e)
        {
            HTuple num;
            HOperatorSet.GenEmptyObj(out singleRegion);

            CheckBox checkBox = (CheckBox)sender;
            if (colorRegions != null)
            {
                ColorRegion colorRegion = colorRegions.Find(s => s.Color == checkBox.BackColor);
               
                if (colorRegion != null)
                {
                    if (checkBox.Checked)
                    {
                        HOperatorSet.CountObj(colorRegion.Region, out num);
                        if (num > 0)
                        {
                            HOperatorSet.ConcatObj(ho_SelectRegion, colorRegion.Region, out ho_SelectRegion);
                        }
                    }
                    else
                    {
                        HOperatorSet.CountObj(colorRegion.Region, out num);
                        if (num > 0)
                        {
                            HOperatorSet.Difference(ho_SelectRegion, colorRegion.Region, out ho_SelectRegion);
                        }
                    }
                }

                HOperatorSet.ClearWindow(RegionhWind.HalconWindow);

                HOperatorSet.SetPart(RegionhWind.HalconWindow, 0, 0, globalInspectItem.inspectItemParam.CartImageHeight - 1, globalInspectItem.inspectItemParam.CartImageWidth - 1);
                HOperatorSet.DispObj(ho_SelectRegion, RegionhWind.HalconWindow);
            }

        }

        private void CheckedChangedDieType(object sender, EventArgs e)
        {
            RadioButton rb = (RadioButton)sender;
            if (rb.Checked)
            {
                globalInspectDieType = globalInspectItem.GetInspectDieType(rb.Text);
                if (globalInspectDieType != null)
                {
                    int LocationX = 20;
                    int LocationY = 20;
                    int count = 0;
                    gbx_die.Controls.Clear();
                    foreach (VisionInspectDie die in globalInspectDieType.Dies)
                    {
                        RadioButton checkBox = new RadioButton();
                        checkBox.Text = die.DieName;
                        checkBox.BackColor = globalInspectDieType.inspectDieTypeParam.RegionColor;
                        checkBox.Size = new Size(30, 30);
                        checkBox.Width = 80;
                        LocationX = 20 + 100 * count;
                        count++;
                        checkBox.Location = new Point(LocationX, LocationY);

                        checkBox.CheckedChanged += new EventHandler(CheckedChangedDie);
                        gbx_die.Controls.Add(checkBox);
                    }
                    gbx_regionSelect.Controls.Clear();
                    lbx_regions.Items.Clear();
                }
            }
        }

        private void CheckedChangedDie(object sender, EventArgs e)
        {
            for (int i = 0; i < gbx_die.Controls.Count; i++)
            {
                RadioButton radioButton = (RadioButton)gbx_die.Controls[i];
                if (radioButton.Checked)
                {
                    globalInspectDie = globalInspectDieType.GetDie(radioButton.Text);
                    break;
                }
            }
            if (globalInspectDie != null)
            {
                int LocationX = 20;
                int LocationY = 20;
                int count = 0;

                gbx_regionSelect.Controls.Clear();

                try
                {
                    RegionhWind.ClearROI();
                    RegionhWind.DispObj(globalInspectDie.DieArea);
                   // HOperatorSet.DispObj(globalInspectDie.DieArea, RegionhWind.HalconWindow);
                }
                catch (Exception)
                {
                    MessageBox.Show(globalInspectDie.DieName + "未设置过对应区域范围");
                }
              

                lbx_regions.Items.Clear();
                foreach (var item in globalInspectDie.regions)
                {
                    CheckBox checkBox = new CheckBox();
                    checkBox.Appearance = Appearance.Button;
                    checkBox.BackColor = item.regionParam.RegionColor;
                    checkBox.Size = new Size(30, 30);
                    LocationX = 20 + 35 * count;
                    count++;
                    checkBox.Location = new Point(LocationX, LocationY);

                    checkBox.CheckedChanged += new EventHandler(CheckedChangedRegion);
                    gbx_regionSelect.Controls.Add(checkBox);

                    lbx_regions.Items.Add(item.RegionName);
                }
            }
        }


        private void ModelMatch_ParentChanged(object sender, EventArgs e)
        {
            if (lbx_CartImg.Items.Count>0)
            {
                lbx_CartImg.SelectedIndex = -1;
                lbx_CartImg.SelectedIndex = 0;
            }
        }
    }

   
}
