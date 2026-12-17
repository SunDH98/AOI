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
    public partial class CreatModel : Form
    {
        HalconWindowHelper halconWindowHelper = new HalconWindowHelper();

        VisionInspectPlat globalInspectPlat;
        CowInspectItem globalInspectItem;
        MeasureRegion globalInspectRegion;
        CowInspectMethInterface globalInspectMeth;

        //更新检测台数据委托
        public Action<VisionInspectPlat> A_UpdateInspectPlat;

        HObject ho_Image = null;
        //List<HObject> ho_ImageList = new List<HObject>();
        //HObject ho_Rectangle = null;
        //HObject ho_Circle = null;
        //HObject ho_ImageReducedRect = null;
        HObject ho_RegionDraw = null;
        HObject ho_RegionMask = null;
        HObject ho_RegionDif = null;

        RegionParam regionParamRecord  = new RegionParam();
        RegionDrawParam regionDrawParamRecord = null;
        MatchParam matchParam = new MatchParam ();

        HTuple hv_RowCenter = null, hv_ColCenter = null, hv_Phi = null;
        HTuple hv_len1 = null, hv_len2 = null, hv_Radius = null;
        HTuple hv_ModelID = null;
        private HTuple hv_AlignedRow = null, hv_AlignedCol = null, hv_AlignedAngle = null, hv_AlignedScore = null;

        //是否允许拖动当前检测区域的矩形框
        bool m_isEnableDraw = false;
        Task drawTask = null;
        ToolStripMenuItem tsiDrawStripMenu = null;

        public CreatModel(VisionInspectPlat inspectPlat,List<HObject> ho_ImageList)
        {
            InitializeComponent();
            this.globalInspectPlat = inspectPlat;
            //this.ho_ImageList = ho_ImageList;
                               
            Init();
        }
        private void CreatModel_Load(object sender, EventArgs e)
        {
            //this.rbt_DrawRect.Checked = true;
            if (ho_Image != null)
            {
                this.hWindow_main.DispImage(ho_Image);
            }            
        }
        private void Init()
        {
            //检测对象
            lbx_inspectItem.Items.Clear();
            foreach (var item in globalInspectPlat.InspectItems)
            {
                lbx_inspectItem.Items.Add(item.InspectItemName);

            }
            //检测方法类型
            string[] type = Enum.GetNames(typeof(InspectMethType));
            foreach (var item in type)
            {
                cbx_inspectMethType.Items.Add(item);
            }

            for (int i = 0; i <  globalInspectPlat.InspectItems.Count; i++)
            {
                globalInspectItem = globalInspectPlat.InspectItems[i];
                //获取模板信息
                if(globalInspectItem.matchMeth != null)
                {
                    matchParam = globalInspectItem.matchMeth.matchParam;
                    if (File.Exists(globalInspectItem.matchMeth.matchParamDir + "\\" + "MatchImage.bmp"))
                    {
                        HOperatorSet.ReadImage(out ho_Image, globalInspectItem.matchMeth.matchParamDir + "\\" + "MatchImage.bmp");
                        globalInspectItem.matchMeth.matchParam.ModelImage = ho_Image;

                        hWindow_main.DispImage(ho_Image);
                    }                  
                    hv_ModelID = matchParam.ModelID;
                    //if(File.Exists())
                }
                
            }
            if(lbx_inspectItem.Items.Count > 0)
            {
                lbx_inspectItem.SelectedIndex = 0;
            }
            comboBox_DrawShape.SelectedIndex = 0;
            //给右键菜单的检测项添加子项
            ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem ();            
            toolStripMenuItem.Name = "修改区域";
            toolStripMenuItem.Text = "修改区域";
            toolStripMenuItem.Click += new System.EventHandler (this.ModifyToolStripMenuItem_Click);
            hWindow_main.hv_MenuStrip.Items.Add (toolStripMenuItem);
            tsiDrawStripMenu = toolStripMenuItem;
        }
        private void ModifyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bool isRegionShow = false;
            string inspectName = "";
            string regionName = "";
            ToolStripMenuItem tsi = (ToolStripMenuItem)sender;                
            if (tsi.Text == "修改区域")
            {
                tsi.Checked = !tsi.Checked;               
                if (tsi.CheckState == CheckState.Checked)
                {
                    m_isEnableDraw = true;
                    hWindow_main.DrawModel = true;
                }
                else
                {
                    m_isEnableDraw = false;
                    hWindow_main.DrawModel = false;
                }                
            }
        }
        private void btn_addNewInspectItem_Click(object sender, EventArgs e)
        {
            if (txt_newInspectItemName.Text.Trim() == null)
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
            CowInspectItem inspect = new CowInspectItem(globalInspectPlat.InspectPlatPath + "\\", txt_newInspectItemName.Text.Trim(), globalInspectPlat.InspectItems.Count + 1);
            globalInspectPlat.InspectItems.Add(inspect);
            globalInspectPlat.inspectPlatParam.strl_InspectItems.Add(inspect.InspectItemName);
            lbx_inspectItem.Items.Add(inspect.InspectItemName);

            globalInspectPlat.inspectPlatParam.InspectItemNum++;

            globalInspectPlat.SaveParam();

            if (A_UpdateInspectPlat != null)
            {
                A_UpdateInspectPlat(globalInspectPlat);
            }


        }
        /// <summary>
        /// 修改文件名
        /// </summary>
        /// <param name="dirPath"></param>
        /// <param name="oldName"></param>
        /// <param name="newName"></param>
        private void ModifyDirName(string dirPath, string oldName, string newName)
        {
            if (Directory.Exists(dirPath + "\\" + oldName))
            {
                DirectoryInfo directoryInfo = new DirectoryInfo(dirPath + "\\" + oldName);
                directoryInfo.MoveTo(dirPath + "\\" + newName);
            }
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
                    int i = globalInspectPlat.inspectPlatParam.strl_InspectItems.IndexOf(globalInspectItem.InspectItemName);
                    string oldName = globalInspectItem.InspectItemName;
                    globalInspectPlat.inspectPlatParam.strl_InspectItems[i] = txt_newItemName.Text.Trim();
                    globalInspectItem.InspectItemName = txt_newItemName.Text.Trim();
                    globalInspectItem.InspectItemPath = globalInspectPlat.InspectPlatPath + "\\" + txt_newItemName.Text.Trim() + "\\";
                    ModifyDirName(globalInspectPlat.InspectPlatPath, oldName, txt_newItemName.Text.Trim());
                    globalInspectItem.UpdateRegionPath(globalInspectPlat.InspectPlatPath + "\\" + txt_newItemName.Text.Trim() + "\\");
                    globalInspectPlat.SaveParam();
                    lbx_inspectItem.Items[i] = txt_newItemName.Text.Trim();
                    if (A_UpdateInspectPlat != null)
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

        private void nud_inspectImgIndex_ValueChanged(object sender, EventArgs e)
        {
            if (globalInspectItem != null)
            {
                globalInspectItem.inspectItemParam.ImageIndex = Convert.ToInt16(nud_inspectImgIndex.Value) - 1;
                globalInspectItem.SaveParam ();
            }
        }

        private void btn_delCurInspectItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (lbx_inspectItem.SelectedItem != null)
                {
                    CowInspectItem inspectItem;
                    globalInspectPlat.GetInspectItem(lbx_inspectItem.SelectedItem.ToString(), out inspectItem);
                    if (inspectItem != null)
                    {
                        string Name = inspectItem.InspectItemName;
                        globalInspectPlat.InspectItems.Remove(inspectItem);
                        globalInspectPlat.inspectPlatParam.strl_InspectItems.Remove(Name);
                        lbx_inspectItem.Items.Remove(Name);

                        if (inspectItem.inspectItemParam.UseToInspect == true)
                            globalInspectPlat.inspectPlatParam.InspectItemNum--;

                        inspectItem.DeleteParamFile ();//删除检测项参数文件夹
                        inspectItem = null;
                    }

                    globalInspectPlat.SaveParam();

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

                    if (A_UpdateInspectPlat != null)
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

        private void btn_modifyRegionColor_Click(object sender, EventArgs e)
        {
            if (globalInspectRegion != null)
            {
                if (DialogResult.OK == MessageBox.Show("是否修改" + globalInspectRegion.RegionName + "的颜色", "tips", MessageBoxButtons.OKCancel))
                {
                    globalInspectRegion.regionParam.RegionColor = btn_modiRegionColor.BackColor;
                    globalInspectRegion.SaveParam();

                    if (A_UpdateInspectPlat != null)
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

        private void btn_delCurRegion_Click(object sender, EventArgs e)
        {
            if (globalInspectRegion != null)
            {
                if (DialogResult.Yes == MessageBox.Show("是否删除区域:" + globalInspectRegion.RegionName + "?", "tips", MessageBoxButtons.YesNo))
                {
                    globalInspectItem.regions.Remove(globalInspectRegion);
                    globalInspectItem.inspectItemParam.Regions.Remove(globalInspectRegion.RegionName);
                    lbx_region.Items.Remove(globalInspectRegion.RegionName);

                    globalInspectRegion.DeleteParamFile ();//删除区域参数文件

                    globalInspectItem.SaveParam();
                    if (A_UpdateInspectPlat != null)
                    {
                        A_UpdateInspectPlat(globalInspectPlat);
                    }
                }
            }
            else
            {
                MessageBox.Show("未选择要删除的检测区域！");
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
                    globalInspectRegion.AddNewInspectMeth((InspectMethType)Enum.Parse(typeof(InspectMethType), str), txt_newInspectMethName.Text.Trim());

                    globalInspectRegion.regionParam.inspectMethsType.Add((InspectMethType)Enum.Parse(typeof(InspectMethType), str));
                    globalInspectRegion.regionParam.inspectMethsName.Add(txt_newInspectMethName.Text.Trim());
                    globalInspectRegion.SaveParam();
                    lbx_meth.Items.Add(txt_newInspectMethName.Text.Trim());
                    if (A_UpdateInspectPlat != null)
                    {
                        A_UpdateInspectPlat(globalInspectPlat);
                    }
                    MessageBox.Show("添加方法成功");
                }
            }
            else
            {
                MessageBox.Show("未选择要添加到的检测区域");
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
                    if (A_UpdateInspectPlat != null)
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

        private void btn_delCurMeth_Click(object sender, EventArgs e)
        {
            if (globalInspectMeth != null)
            {
                if (DialogResult.Yes == MessageBox.Show("是否删除方法:" + globalInspectMeth.GetBaseParam().MethType + "_" + globalInspectMeth.GetBaseParam().MethName, "tips", MessageBoxButtons.YesNo))
                {
                    string basePath = globalInspectMeth.GetBaseParam ().MethBaseParamPath;
                    string inspectPath = globalInspectMeth.GetBaseParam ().MethInspectParamPath;
                    string judgePath = globalInspectMeth.GetBaseParam ().MethJudgeParamPath;
                    string methorName = globalInspectMeth.GetBaseParam ().MethName;
                    string methorType = globalInspectMeth.GetBaseParam ().MethType.ToString();

                    globalInspectMeth.DeleteParamFile ();

                    globalInspectRegion.InspectMeths.Remove(globalInspectMeth);
                    globalInspectRegion.regionParam.inspectMethsName.Remove(globalInspectMeth.GetBaseParam().MethName);
                    globalInspectRegion.regionParam.inspectMethsType.Remove(globalInspectMeth.GetBaseParam().MethType);
                    globalInspectRegion.SaveParam();
                    if (A_UpdateInspectPlat != null)
                    {
                        A_UpdateInspectPlat(globalInspectPlat);
                    }
                    MessageBox.Show("删除成功，请前往自定义报表编辑功能进行重新编辑");
                }
            }
        }

        private void lbx_meth_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (globalInspectRegion != null && lbx_meth.SelectedItem != null)
            {
                globalInspectMeth = globalInspectRegion.GetInspectMethByName(lbx_meth.SelectedItem.ToString());
                lbl_curMeth.Text = globalInspectMeth.GetBaseParam().MethName;
            }
            
            string[] methType = Enum.GetNames(typeof(InspectMethType));
            cbx_inspectMethType.Items.Clear();
            foreach (var item in methType)
            {
                cbx_inspectMethType.Items.Add(item);
            }
        }
        /// <summary>
        /// 判断HObject对象是否为空，为空返回true
        /// </summary>
        /// <param name="hobject"></param>
        /// <returns></returns>
        
        private void 画矩形ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                hv_RowCenter = 0;
                hv_ColCenter = 0;
                hv_Phi = 0;
                hv_len1 = 0;
                hv_len2 = 0;

                if (!halconWindowHelper.Test_HObject_Empty(ref ho_Image))
                {


                    HTuple hwindow = hWindow_main.HalconWindow;
                    //使显示窗体获取焦点
                    this.hWindow_main.Focus();

                    hWindow_main.DispImage(ho_Image);

                    HOperatorSet.SetColor(hwindow, "red");
                    HOperatorSet.SetDraw(hwindow, "border");

                    //Reversal_ButtonControl_Status(this);

                    if(ho_RegionDraw != null)
                    {
                        ho_RegionDraw.Dispose ();
                        ho_RegionDraw = null;
                    }

                    HOperatorSet.GenEmptyObj(out ho_RegionDraw);
                    //图像移动和缩放功能失效

                    hWindow_main.DrawModel = true;
                    //MessageBox.Show("请绘制大概矩形区域便于二值化处理,右键结束绘制");
                    HOperatorSet.DrawRectangle2(hwindow, out hv_RowCenter, out hv_ColCenter, out hv_Phi, out hv_len1,out hv_len2);
                    hWindow_main.DrawModel = false;
                    HOperatorSet.GenRectangle2(out ho_RegionDraw, hv_RowCenter, hv_ColCenter, hv_Phi, hv_len1, hv_len2);

                    //ho_ImageReducedRect.Dispose();
                    //HOperatorSet.ReduceDomain(ho_Image, ho_Rectangle, out ho_ImageReducedRect);

                    //Reversal_ButtonControl_Status(this);
                }

            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
                //Reversal_ButtonControl_Status(this);
            }
        }

        private void CreateModel_Button_Click(object sender, EventArgs e)
        {
            try
            {                
                if (!halconWindowHelper.Test_HObject_Empty(ref ho_RegionDraw))
                {
                    if(hv_ModelID != null)
                    {
                        HOperatorSet.ClearShapeModel (hv_ModelID);
                        hv_ModelID.Dispose ();
                        hv_ModelID = null;
                    }
                    //Reversal_ButtonControl_Status(this);
                    int NumLevels = matchParam.dCreatNumLevels;
                    double MaxContrast = matchParam.dCreatContrastMax;
                    double MinContrast = matchParam.dCreatContrastMin;
                    double Conponent = matchParam.m_CreatComponents;
                    double ContrastMin = matchParam.m_CreatMinContrast;
                    double AngleStart = matchParam.dCreatAngleStart;
                    double AngleExtent = matchParam.dCreatAngleExtent;
                    //先清空上次创建模板,然后再进行创建
                    HTuple Constrast = new HTuple(new HTuple(MinContrast).TupleConcat(MaxContrast).TupleConcat(Conponent));
                    HObject imageReduced = null;
                    if (ho_Image != null )
                    {
                        if (!halconWindowHelper.Test_HObject_Empty(ref ho_RegionMask))
                        {
                            HOperatorSet.Difference(ho_RegionDraw, ho_RegionMask, out ho_RegionDif);
                            HOperatorSet.ReduceDomain(ho_Image, ho_RegionDif, out imageReduced);
                        }
                        else
                        {
                            HOperatorSet.ReduceDomain(ho_Image, ho_RegionDraw, out imageReduced);
                        }

                       
                        HOperatorSet.CreateShapeModel (imageReduced, NumLevels, (new HTuple (AngleStart)).TupleRad ()
                            , (new HTuple (AngleExtent)).TupleRad (), "auto", "auto", "use_polarity", Constrast, ContrastMin, out hv_ModelID);
                        imageReduced.Dispose ();

                        matchParam.ModelImage = ho_Image.Clone();

                        if (!halconWindowHelper.Test_HObject_Empty(ref ho_RegionMask))
                        {
                            matchParam.ModelRegion = ho_RegionDif.Clone();
                        }
                        else
                        {
                            matchParam.ModelRegion = ho_RegionDraw.Clone();
                        }
                           
                       
                        globalInspectItem.matchMeth.matchParam = matchParam;

                       

                       MessageBox.Show ("创建模板成功！");
                    }
                    else
                    {
                        MessageBox.Show ("创建模板失败！");
                    }
                    // use_polarity,"ignore_local_polarity"
                    //Reversal_ButtonControl_Status(this);
                   
                }
            }
            catch (System.Exception ex)
            {
                //Reversal_ButtonControl_Status(this);
                //LogRegister.RegisterLogMessage("CreateModel " + ex.Message, RegisterMessageType.Error, "");
                MessageBox.Show(ex.Message);
            }
        }
        /// <summary>
        /// 预览结果函数
        /// </summary>
        /// <param name="ho_Image"></param>
        /// <param name="ModelRegion"></param>
        /// <returns></returns>
        public bool PreviewModel(HObject ho_Image, out HObject ModelRegion)
        {
            HObject modelImage;
            modelImage = null;
            HOperatorSet.GenEmptyObj(out ModelRegion);
            try
            {
                if (!halconWindowHelper.Test_HObject_Empty(ref ho_RegionDraw))
                {
                    double ContrastMax = globalInspectItem.matchMeth.matchParam.dCreatContrastMax;
                    double ContrastMin = globalInspectItem.matchMeth.matchParam.dCreatContrastMin;
                    double Conponent = globalInspectItem.matchMeth.matchParam.m_CreatComponents;
                    HTuple contrast = new HTuple(new HTuple(ContrastMin).TupleConcat(ContrastMax).TupleConcat(Conponent));
                    HObject reduceObj;
                    if(ho_Image != null)
                    {
                        HOperatorSet.ReduceDomain (ho_Image, ho_RegionDraw, out reduceObj);
                        HOperatorSet.InspectShapeModel (reduceObj, out modelImage, out ModelRegion, 1, contrast);
                        reduceObj.Dispose ();
                    }
                    else
                    {
                        MessageBox.Show ("图片为NULL");
                    }
                }
            }
            catch (System.Exception ex)
            {
                if (modelImage != null) modelImage.Dispose();
                if (ModelRegion != null) ModelRegion.Dispose();
                //LogRegister.RegisterLogMessage("CreateModel " + ex.Message, RegisterMessageType.Error, "");
                return false;
            }
            if (modelImage != null) modelImage.Dispose();
            return true;

        }
        private void InspectMode_Button_Click(object sender, EventArgs e)
        {
            try
            {
                if(globalInspectItem == null)
                    {
                    MessageBox.Show("检测项为NULL，请添加");
                    }
                HObject ho_ModelRegion = null;
                HOperatorSet.GenEmptyObj(out ho_ModelRegion);
                PreviewModel(ho_Image, out ho_ModelRegion);

                if (!halconWindowHelper.Test_HObject_Empty(ref ho_ModelRegion))
                {
                    hWindow_main.DispImage(ho_Image);

                    HOperatorSet.SetDraw(hWindow_main.HalconWindow, "margin");
                    hWindow_main.DispObj(ho_ModelRegion, ViewWindow.iColor.red);
                }
            }
            catch (SystemException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void RegionSelect_button_Click(object sender, EventArgs e)
        {
            HTuple hv_Width = new HTuple(),hv_Height = new HTuple ();
            
           
            try
            {    
                if (!halconWindowHelper.Test_HObject_Empty(ref ho_Image))
                {

                    HTuple hwindow = hWindow_main.HalconWindow;
                    //使显示窗体获取焦点
                    this.hWindow_main.Focus();

                    hWindow_main.DispImage(ho_Image);
                    HOperatorSet.GetImageSize(ho_Image, out hv_Width, out hv_Height);

                    HOperatorSet.SetColor(hwindow, "red");
                    HOperatorSet.SetDraw(hwindow, "margin");

                    //HOperatorSet.GenEmptyObj(out ho_Rectangle);
                    //HOperatorSet.GenEmptyObj(out ho_Circle);
                    //HOperatorSet.GenEmptyObj(out ho_ImageReducedRect);
                    //图像移动和缩放功能失效
                    hWindow_main.DrawModel = true;

                    
                    int index = comboBox_DrawShape.SelectedIndex;//0为斜矩形，1为圆形，2为正矩形
                    switch(index)
                    {
                        case 0:
                            HTuple row, col, phi, len1, len2;
                            
                            if(checkBox_Mask.Checked )
                            {

                                if (ho_RegionDraw != null)
                                {
                                    hWindow_main.DispObj(ho_RegionDraw);
                                }
                                HOperatorSet.DrawRectangle2(hwindow, out row, out col, out phi, out len1, out len2);
                                HOperatorSet.GenRectangle2(out ho_RegionMask, row, col, phi, len1, len2);
                                if(ho_RegionDraw != null)
                                {
                                    if (!halconWindowHelper.Existing_In_The_Area(ho_RegionMask, ho_RegionDraw))
                                    {

                                        MessageBox.Show("子区域超出范围，请在主区域中绘制子区域");
                                        hWindow_main.DrawModel = false;
                                        return;
                                    }
                                }
                                    
                                break;
                            }
                            else
                            {
                                if (ho_RegionDraw != null)
                                    ho_RegionDraw.Dispose();
                                HOperatorSet.DrawRectangle2(hwindow, out row, out col, out phi, out len1, out len2);
                                HOperatorSet.GenRectangle2(out ho_RegionDraw, row, col, phi, len1, len2);
                            }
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
                            

                            if (checkBox_Mask.Checked)
                            {
                                if (ho_RegionDraw != null)
                                {
                                    hWindow_main.DispObj(ho_RegionDraw);
                                }
                                HOperatorSet.DrawCircle(hwindow, out rowCenter, out colCenter, out radius);
                                HOperatorSet.GenCircle(out ho_RegionMask, rowCenter, colCenter, radius);
                                if (ho_RegionDraw != null)
                                {
                                    if (!halconWindowHelper.Existing_In_The_Area(ho_RegionMask, ho_RegionDraw))
                                    {

                                        MessageBox.Show("子区域超出范围，请在主区域中绘制子区域");
                                        hWindow_main.DrawModel = false;
                                        return;
                                    }
                                }
                                break;
                            }
                            else
                            {
                                if (ho_RegionDraw != null)
                                    ho_RegionDraw.Dispose();
                                HOperatorSet.DrawCircle(hwindow, out rowCenter, out colCenter, out radius);
                                HOperatorSet.GenCircle(out ho_RegionDraw, rowCenter, colCenter, radius);
                            }
                            
                            //HOperatorSet.ReduceDomain (ho_Image, ho_Circle, out ho_ImageReducedRect);
                            RegionCircleParam circleParam = new RegionCircleParam ();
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

                    if(checkBox_Mask.Checked&&ho_RegionMask != null)
                    {
                        hWindow_main.DispObj(ho_RegionMask);
                    }
                    else if(ho_RegionDraw != null)
                    {
                        hWindow_main.DispObj (ho_RegionDraw);
                    }
                    
                    hWindow_main.DrawModel = false;
                }

            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private Brush GetBrush(int index)
        {
            Brush brush = new SolidBrush(globalInspectItem.GetRegionItem(lbx_region.Items[index].ToString()).regionParam.RegionColor);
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

        private void lbx_region_MeasureItem(object sender, MeasureItemEventArgs e)
        {
            e.ItemHeight = e.ItemHeight + 12;
        }

        private void btn_methParam_Click(object sender, EventArgs e)
        {
            if (lbx_meth != null )
            {
                if(lbx_meth.SelectedItem != null)
                {
                    SettingParameter SetParamForm = new SettingParameter (SettingParamName.方法参数修改, ref globalInspectItem, lbx_region.SelectedItem.ToString (), lbx_meth.SelectedItem.ToString ());
                    SetParamForm.Show ();
                }             
            }
        }
        private void button_MethJudge_Click(object sender, EventArgs e)
        {
            if (lbx_meth != null)
            {
                if (lbx_meth.SelectedItem != null)
                {
                    SettingParameter SetParamForm = new SettingParameter (SettingParamName.方法分析参数修改, ref globalInspectItem, lbx_region.SelectedItem.ToString (), lbx_meth.SelectedItem.ToString ());
                    SetParamForm.Show ();
                }
            }
        }
        private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void hWindow_main_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent (DataFormats.Bitmap, true) || e.Data.GetDataPresent (DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Link;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        private void hWindow_main_DragDrop(object sender, DragEventArgs e)
        {
            try
            {
                if (e.Data.GetDataPresent (DataFormats.FileDrop))
                {
                    string[] strs = (string[])e.Data.GetData (DataFormats.FileDrop);
                    if (strs.Length > 0)
                    {
                                               
                        //更新当前图片
                        HOperatorSet.ReadImage (out ho_Image, strs[0]);                      
                        //ho_ImageList.Clear ();
                        //ho_ImageList.Add (ho_Image);
                        hWindow_main.DispImage (ho_Image);
                    }
                }
            }
            catch (SystemException ex)
            {
                MessageBox.Show (ex.StackTrace + ex.Message);
            }
        }
        //图像窗体点击事件
        private void hWindow_main_MouseClick(object sender, HMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                return;
            }
            
            if(e.Button == MouseButtons.Middle)
            {
                m_isEnableDraw = false;
                hWindow_main.DrawModel = false;
                hWindow_main.DispObj(globalInspectRegion.MeasurementRegion);
                Invoke(new Action(() =>
                {
                    if (tsiDrawStripMenu != null)
                        {
                        tsiDrawStripMenu.Checked = false;
                        }
                }));
            }
            if (m_isEnableDraw != true) return;

            if (globalInspectRegion != null)
            {
                //判断当前区域是什么形状,鼠标点击位置是否在区域内
                double MouseX = e.X;
                double MouseY = e.Y;
                if (globalInspectRegion.MeasurementRegion != null)
                {
                    if (globalInspectRegion.MeasurementRegion.IsInitialized () == true)
                    {
                        HTuple isContainPoint = 0;
                        HOperatorSet.TestRegionPoint (globalInspectRegion.MeasurementRegion, MouseY, MouseX, out isContainPoint);
                        if (isContainPoint == 1)
                        {
                            if(drawTask != null)
                            {
                                if (drawTask.IsCompleted && !drawTask.IsFaulted)
                                {
                                    drawTask.Dispose ();                                                                 
                                    drawTask = new Task (new Action (() => DrawRegion (MouseX, MouseY)));
                                    drawTask.Start ();
                                    System.Threading.Thread.Sleep (500);
                                }
                            }
                            else
                            {
                                drawTask = new Task (new Action (() => DrawRegion (MouseX, MouseY)));
                                drawTask.Start ();
                                System.Threading.Thread.Sleep (500);
                            }                            
                        }
                    }
                }
            }
        }
 
        private void DrawRegion(double mouseX, double mouseY)
        {
            if (globalInspectRegion != null)
            {
                //判断当前区域是什么形状,鼠标点击位置是否在区域内
                double MouseX = mouseX;
                double MouseY = mouseY;
                if (globalInspectRegion.MeasurementRegion != null)
                {
                    if (globalInspectRegion.MeasurementRegion.IsInitialized () == true)
                    {
                        HTuple isContainPoint = 0;
                        HOperatorSet.TestRegionPoint (globalInspectRegion.MeasurementRegion, MouseY, MouseX, out isContainPoint);
                        if (isContainPoint == 1)
                        {
                            HObject drawregion = null;
                            switch (globalInspectRegion.regionParam.RegionType)
                            {
                                case RegionType.Rect1:
                                    RegionRect1Param rect1 = (RegionRect1Param)globalInspectRegion.regionDrawParam;
                                    HTuple row1, col1, row2, col2;
                                    HOperatorSet.DrawRectangle1Mod (hWindow_main.HalconWindow, rect1.Row1, rect1.Col1, rect1.Row2, rect1.Col2,
                                        out row1, out col1, out row2, out col2);
                                    HOperatorSet.GenRectangle1 (out drawregion, row1, col1, row2, col2);
                                    //HOperatorSet.DrawRectangle1(hWindow_main.HalconWindow, out row1, out col1, out row2, out col2);
                                    rect1.Row1 = row1;
                                    rect1.Col1 = col1;
                                    rect1.Row2 = row2;
                                    rect1.Col2 = col2;
                                    globalInspectRegion.MeasurementRegion = drawregion.Clone ();
                                    break;
                                case RegionType.Rect2:
                                    RegionRect2Param rect2 = (RegionRect2Param)globalInspectRegion.regionDrawParam;
                                    HTuple row, col, phi, len1, len2;
                                    HOperatorSet.DrawRectangle2Mod (hWindow_main.HalconWindow, rect2.Row, rect2.Col, rect2.Phi, rect2.Len1, rect2.Len2,
                                        out row, out col, out phi, out len1, out len2);
                                    HOperatorSet.GenRectangle2 (out drawregion, row, col, phi, len1, len2);
                                    rect2.Row = row;
                                    rect2.Col = col;
                                    rect2.Phi = phi;
                                    rect2.Len1 = len1;
                                    rect2.Len2 = len2;
                                    globalInspectRegion.MeasurementRegion = drawregion.Clone ();
                                    break;
                                case RegionType.Circle:
                                    RegionCircleParam circle = (RegionCircleParam)globalInspectRegion.regionDrawParam;
                                    HTuple rowCenter, colCenter, radius;
                                    HOperatorSet.DrawCircleMod (hWindow_main.HalconWindow, circle.Row, circle.Col, circle.Radius, out rowCenter, out colCenter, out radius);
                                    HOperatorSet.GenCircle (out drawregion, rowCenter, colCenter, radius);
                                    circle.Row = rowCenter;
                                    circle.Col = colCenter;
                                    circle.Radius = radius;
                                    globalInspectRegion.MeasurementRegion = drawregion.Clone ();
                                    break;
                                case RegionType.Line:
                                    RegionLineParam line = (RegionLineParam)globalInspectRegion.regionDrawParam;
                                    HTuple sRow, sCol, eRow, eCol;
                                    HOperatorSet.DrawLineMod (hWindow_main.HalconWindow, line.StartRow, line.StartCol, line.EndRow, line.EndCol,
                                        out sRow, out sCol, out eRow, out eCol);
                                    HOperatorSet.GenRegionLine (out drawregion, sRow, sCol, eRow, eCol);
                                    line.StartRow = sRow;
                                    line.StartCol = sCol;
                                    line.EndRow = eRow;
                                    line.EndCol = eCol;
                                    globalInspectRegion.MeasurementRegion = drawregion.Clone ();
                                    break;
                                default:
                                    break;
                            }                           
                            m_isEnableDraw = false;
                            hWindow_main.DrawModel = false;
                            hWindow_main.DispObj (globalInspectRegion.MeasurementRegion);
                            Invoke (new Action (() => {
                                if (tsiDrawStripMenu != null)
                                {
                                    tsiDrawStripMenu.Checked = false;
                                }
                            }));
                            
                        }

                    }
                }

            }
        }

        private void numericUpDown_InspectLightTime_ValueChanged(object sender, EventArgs e)
        {
            if (globalInspectItem != null)
            {
                globalInspectItem.inspectItemParam.ItemLightTime = Convert.ToInt16 (numericUpDown_InspectLightTime.Value);
                globalInspectItem.SaveParam ();
            }
        }

        private void Lbx_region_DoubleClick(object sender, EventArgs e)
        {
            string regionName = lbx_region.SelectedItem.ToString();
            InspectRegion FromInspectRegion = new InspectRegion(globalInspectRegion, ho_Image);
            FromInspectRegion.ShowDialog();
        }

        private void lbx_region_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbx_region.SelectedItem != null)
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
                    if(globalInspectRegion.InspectMeths.Count > 0)
                    {
                        lbx_meth.SelectedIndex = 0;
                    }
                    lbl_curRegion.Text = globalInspectRegion.RegionName;
                    lbl_curRegion.BackColor = globalInspectRegion.regionParam.RegionColor;

                    hWindow_main.DispObj(globalInspectRegion.MeasurementRegion, globalInspectRegion.regionParam.RegionColor);
                }
            }
        }

        private void FindModel_Button_Click(object sender, EventArgs e)
        {
            try
            {
                
                HalconWindowHelper halconWindowHelper = new HalconWindowHelper();

                if (!halconWindowHelper.Test_HObject_Empty(ref ho_Image))
                {
                    if (hv_ModelID != null)
                    {
                        int NumLevels = globalInspectItem.matchMeth.matchParam.dFindMldNumLevels;
                        double AngleStart = globalInspectItem.matchMeth.matchParam.dFindMldAngleStart;
                        double AngleExtent = globalInspectItem.matchMeth.matchParam.dFindMldAngleExtent;
                        double Score = globalInspectItem.matchMeth.matchParam.dFindMldScore;
                        int Num = globalInspectItem.matchMeth.matchParam.dFindMldNum;

                        HOperatorSet.FindShapeModel(ho_Image, hv_ModelID, (new HTuple(AngleStart)).TupleRad(), (new HTuple(AngleExtent)).TupleRad(), new HTuple(Score),
                                                    new HTuple(Num), new HTuple(0), "least_squares", new HTuple(NumLevels),
                                                    new HTuple(0.9), out hv_AlignedRow, out hv_AlignedCol, out hv_AlignedAngle, out hv_AlignedScore);
                        if (hv_AlignedRow.Length > 0)
                        {
                            halconWindowHelper.dev_display_shape_matching_results(hv_ModelID, "red", hv_AlignedRow, hv_AlignedCol, hv_AlignedAngle, hv_AlignedScore, 1, 1, 0, hWindow_main.HalconWindow);
                        }
                        else
                        {
                            MessageBox.Show("模板匹配失败！");
                        }
                    }

                }
            }
            catch (SystemException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Save_Button_Click(object sender, EventArgs e)
        {
            if (hv_ModelID == null)
                return;
            if (globalInspectItem != null)
            {            
                MatchMeth matchMeth = globalInspectItem.matchMeth;
                if(hv_ModelID != null)
                    matchMeth.matchParam.ModelID = hv_ModelID;

                if (hv_AlignedRow != null && hv_AlignedCol != null && hv_AlignedAngle != null)
                {
                    matchMeth.matchParam.MatchBaseLocaRow = (float)hv_AlignedRow[0].D;
                    matchMeth.matchParam.MatchBaseLocaCol = (float)hv_AlignedCol[0].D;
                    matchMeth.matchParam.MatchBaseLocaPhi = (float)hv_AlignedAngle[0].D;
                }
                matchMeth.matchParam.MatchDiffs.Clear();
                MatchDiff matchDiff;
                foreach (var item in globalInspectPlat.InspectItems)
                {
                    matchDiff = new MatchDiff();
                    matchDiff.InspectItemName = item.InspectItemName;
                    matchDiff.RowDiff = 0;
                    matchDiff.ColumnDiff = 0;
                    matchDiff.AngleDiff = 0;
                    matchMeth.matchParam.MatchDiffs.Add(matchDiff);
                }
                matchMeth.SaveParam();
                if (File.Exists(matchMeth.matchParamDir + "\\" + "Model"))
                {
                    File.Delete(matchMeth.matchParamDir + "\\" + "Model");
                }
                HOperatorSet.WriteShapeModel(matchMeth.matchParam.ModelID, matchMeth.matchParamDir + "\\" + "Model");

                HOperatorSet.WriteImage(matchMeth.matchParam.ModelImage, "bmp", 0, matchMeth.matchParamDir + "\\" + "MatchImage.bmp");
                MessageBox.Show("保存成功");
            }
            else
            {
                MessageBox.Show("请选择检测项后继续!");
            }
        }

        private void btn_inspParam_Click(object sender, EventArgs e)
        {
            InspectItemParam m_InspectItemParam = new InspectItemParam ();
            m_InspectItemParam.bUseToInspect = globalInspectItem.inspectItemParam.bUseToInspect;
            m_InspectItemParam.bUseToMatch = globalInspectItem.inspectItemParam.bUseToMatch;
            m_InspectItemParam.bUseToMoreCysInsp = globalInspectItem.inspectItemParam.bUseToMoreCysInsp;
            m_InspectItemParam.UseImageIndex = globalInspectItem.inspectItemParam.UseImageIndex;
            m_InspectItemParam.ItemLightTime = globalInspectItem.inspectItemParam.ItemLightTime;
            SettingParameter SetParamForm = new SettingParameter(SettingParamName.检测项参数修改, ref globalInspectItem);
            SetParamForm.ShowDialog();

            if (globalInspectItem.inspectItemParam.UseToInspect != m_InspectItemParam.UseToInspect)
            {
                if (m_InspectItemParam.UseToInspect == true)
                {
                    globalInspectPlat.inspectPlatParam.InspectItemNum--;
                }
                else
                {
                    globalInspectPlat.inspectPlatParam.InspectItemNum++;
                }
            }

        }

        private void lbx_inspectItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbx_inspectItem.SelectedItem != null)
            {
                globalInspectPlat.GetInspectItem(lbx_inspectItem.SelectedItem.ToString(), out globalInspectItem);
                //if (globalInspectItem.matchMeth != null)
                //{
                //    matchParam = globalInspectItem.matchMeth.matchParam;
                //    if (File.Exists (globalInspectItem.matchMeth.matchParamDir + "\\" + "MatchImage.bmp"))
                //    {
                //        HOperatorSet.ReadImage (out ho_Image, globalInspectItem.matchMeth.matchParamDir + "\\" + "MatchImage.bmp");
                //        hWindow_main.DispImage (ho_Image);
                //    }
                //    else if (ho_ImageList.Count > 0)
                //    {
                //        ho_Image = ho_ImageList[0];
                //        hWindow_main.DispImage (ho_Image);
                //    }
                //}

                lbl_curItem.Text = globalInspectItem.InspectItemName;
                nud_inspectImgIndex.Value = globalInspectItem.inspectItemParam.ImageIndex + 1;
                numericUpDown_InspectLightTime.Value = globalInspectItem.inspectItemParam.ItemLightTime;
                matchParam = globalInspectItem.matchMeth.matchParam;
                if(matchParam != null)
                    hv_ModelID = matchParam.ModelID;
                lbx_region.Items.Clear();
                globalInspectRegion = null;
                globalInspectMeth = null;
                foreach (var item in globalInspectItem.regions)
                {
                    lbx_region.Items.Add(item.RegionName);
                }
                if(globalInspectItem.regions.Count > 0)
                {
                    lbx_region.SelectedIndex = 0;
                }
                

                if ( globalInspectItem.matchMeth != null && File.Exists(globalInspectItem.matchMeth.matchParamDir + "\\" + "MatchImage.bmp"))
                {
                    if(globalInspectItem.matchMeth.matchParam.ModelImage != null)
                    {
                        ho_Image = globalInspectItem.matchMeth.matchParam.ModelImage.Clone ();
                    }
                    else if(File.Exists (globalInspectItem.matchMeth.matchParamDir + "\\" + "MatchImage.bmp"))
                    {
                        HOperatorSet.ReadImage (out ho_Image, globalInspectItem.matchMeth.matchParamDir + "\\" + "MatchImage.bmp");
                    }                  
                }

                if(ho_Image != null )
                {
                    this.hWindow_main.ClearWindow();
                    this.hWindow_main.DispImage(ho_Image);
                }

            }
        }

       
        private void ModelData_button_Click(object sender, EventArgs e)
        {
            SettingParameter SetParamForm = new SettingParameter(SettingParamName.模板参数设置, ref matchParam);
            SetParamForm.ShowDialog ();
            matchParam = SetParamForm.m_MatchParam;
        }

        private void btn_addNewRegion_Click(object sender, EventArgs e)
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
                if (item is MeasureRegion)
                {
                    num++;
                }
            }
            if (!halconWindowHelper.Test_HObject_Empty (ref ho_RegionDraw))
            {
                if (globalInspectItem != null)
                {
                    globalInspectItem.regions.Add (new MeasureRegion (globalInspectItem.InspectItemPath, txt_newCartRegionName.Text.Trim (), btn_selectColor.BackColor, globalInspectItem.logNet, num));
                    globalInspectItem.inspectItemParam.Regions.Add (txt_newCartRegionName.Text.Trim ());
                    lbx_region.Items.Add (txt_newCartRegionName.Text.Trim ());
                    globalInspectItem.regions[num].MeasurementRegion = ho_RegionDraw.Clone ();

                    globalInspectItem.regions[num].regionParam.RegionType = regionParamRecord.RegionType;
                    //globalInspectItem.regions[num].regionParam.dRectRowCenter = hv_RowCenter.D;
                    //globalInspectItem.regions[num].regionParam.dRectColCenter = hv_ColCenter.D;
                    //globalInspectItem.regions[num].regionParam.dRectPhi = hv_Phi.D;
                    //globalInspectItem.regions[num].regionParam.dLen1 = hv_len1.D;
                    //globalInspectItem.regions[num].regionParam.dLen2 = hv_len2.D;
                    //globalInspectItem.regions[num].regionParam.dRadius = hv_Radius.D;
                    //globalInspectItem.regions[num].regionParam.
                    globalInspectItem.regions[num].regionDrawParam = regionDrawParamRecord;
                    globalInspectItem.regions[num].SaveInspectRegion ();

                    globalInspectItem.SaveParam ();
                    if (A_UpdateInspectPlat != null)
                    {
                        A_UpdateInspectPlat (globalInspectPlat);
                    }
                    MessageBox.Show ("添加区域:" + txt_newCartRegionName.Text.Trim () + "成功");

                }
                else
                {
                    MessageBox.Show ("未选择检测项");
                }
            }
            else
            {
                MessageBox.Show ("未画出需要添加的区域");
            }          
        }
    }
}
