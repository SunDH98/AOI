//using FlawInspect;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Inspection_COT;
using HalconDotNet;
using System.Diagnostics;
using System.IO;


namespace Inspection_COT
{
    public partial class DefectInspImage : Form
    {
        public delegate void UpdateInpectItem(Inspection_COT.COTInspectItem inspectItem);

        public event UpdateInpectItem EUpdateInspectItem;

        Inspection_COT.COTInspectPlat InspectPlat;
        Inspection_COT.COTInspectItem InspectItem;
        public DefectInspImage(Inspection_COT.COTInspectItem inspectItem,Inspection_COT.COTInspectPlat inspectPlat)
        {

            InitializeComponent();
            this.InspectItem = inspectItem;
            this.InspectPlat = inspectPlat;
            tbc_cryMore.Dock = DockStyle.Fill;
            tbc_cryLackOf.Dock = DockStyle.Fill;
            tbc_darkThreshold.Dock = DockStyle.Fill;
            tbc_lightThreshold.Dock = DockStyle.Fill;
            tbc_breakLine.Dock = DockStyle.Fill;
            tbc_regionClip.Dock = DockStyle.Fill;
            try
            {
                HTuple hv_Width = null, hv_Height = null;
                HObject ho_ColorImg = null;
                HOperatorSet.GenEmptyObj(out ho_ColorImg);
                if (!File.Exists( InspectItem.InspectItemPath + "\\" + "ColorFul.bmp"))
                {
                    MessageBox.Show("未找到卡通图，请检查是否对区域进行创建后重试!");
                    return;
                }
                HOperatorSet.ReadImage(out ho_ColorImg, InspectItem.InspectItemPath + "\\" + "ColorFul.bmp");
                HOperatorSet.GetImageSize(ho_ColorImg, out hv_Width, out hv_Height);
                HOperatorSet.SetPart(hWind_InspImage.HalconWindow, 0, 0, hv_Height - 1, hv_Width - 1);
                HOperatorSet.DispObj(ho_ColorImg, hWind_InspImage.HalconWindow);
                InitInspectcbx();
                LoadInspectParam();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }
        private void InitInspectcbx()
        {
            foreach (var region in InspectItem.regions)
            {
                if (region is Inspection_COT.CartoonRegion)
                {
                    cbx_darkThresRegion.Items.Add(region.RegionName);
                    cbx_breakLineRegion.Items.Add(region.RegionName);
                    cbx_lightThresRegion.Items.Add(region.RegionName);
                    cbx_cryLackOfRegion.Items.Add(region.RegionName);
                    cbx_cryMoreRegion.Items.Add(region.RegionName);
                    cbx_regionClipRegion.Items.Add(region.RegionName);
                }
            }
        }

        #region 检测方法参数操作
        /// <summary>
        /// 加载检测项参数
        /// </summary>
        private void LoadInspectParam()
        {
            CheckBox checkBox;
            TextBox textBox;
            gbx_useRegion.Controls.Clear();
            int locationX = 5;
            int locationY = 10;
            int num = 0;
            TabControl tbc_LackOfMeth;
            TabControl tbc_breakLineMeth;
            TabControl tbc_lightThresholdMeth;
            TabControl tbc_darkThresholdMeth;
            TabControl tbc_cryMoreMeth;
            TabControl tbc_regionClipMeth;
            foreach (var region in InspectItem.regions)
            {
                locationY = 20 + 45 * num;
                #region 区域参数配置

                #region 区域开启
                checkBox = new CheckBox();
                checkBox.Text = region.RegionName;
                checkBox.BackColor = region.regionParam.RegionColor;
                checkBox.Location = new Point(locationX, locationY+10);
                checkBox.Tag = region.regionParam.RegionIndex;
             
                checkBox.Height = 30;
                
                if ((region.regionParam.IsUseToInspect))
                {
                    checkBox.Checked = true;
                }
                else
                {
                    checkBox.Checked = false;
                }
                gbx_useRegion.Controls.Add(checkBox);

                #region 分割选项
                Inspection_COT.UI.FormSetClipRegion formSetClipRegion = new Inspection_COT.UI.FormSetClipRegion(InspectPlat, InspectItem, region);
                formSetClipRegion.Height = 30;
                formSetClipRegion.Location = new Point(locationX, locationY - 7 * num);
                gbx_clipRegion.Controls.Add(formSetClipRegion);
                #endregion

                #region 次要区域设置
                checkBox = new CheckBox();
                checkBox.Text = region.RegionName;
                checkBox.BackColor = region.regionParam.RegionColor;
                checkBox.Location = new Point(locationX, locationY + 10);
                checkBox.Tag = region.regionParam.RegionIndex;

                checkBox.Height = 30;

                if ((region.regionParam.IsMinorRegion))
                {
                    checkBox.Checked = true;
                }
                else
                {
                    checkBox.Checked = false;
                }
                gbx_minorRegion.Controls.Add(checkBox);

                #endregion

                #endregion

                #region 杂讯滤除
                checkBox = new CheckBox();
                checkBox.Text = region.RegionName;
                checkBox.BackColor = region.regionParam.RegionColor;
                checkBox.Location = new Point(locationX, locationY);
                checkBox.Tag = region.regionParam.RegionIndex;
                textBox = new TextBox();
                textBox.Tag = region.regionParam.RegionIndex;
                textBox.Location = new Point(locationX, locationY);
                if ((region.regionParam.FuctionMode & 0x01) != 0)
                {
                    checkBox.Checked = true;
                }
                else
                {
                    checkBox.Checked = false;
                }
                textBox.Text = region.regionParam.MedianSize.ToString();
                gbx_useRegionClear.Controls.Add(checkBox);
                gbx_regionClearSize.Controls.Add(textBox);
                #endregion

                #region 区域内缩
                checkBox = new CheckBox();
                checkBox.Text = region.RegionName;
                checkBox.BackColor = region.regionParam.RegionColor;
                checkBox.Location = new Point(locationX, locationY);
                checkBox.Tag = region.regionParam.RegionIndex;
                textBox = new TextBox();
                textBox.Tag = region.regionParam.RegionIndex;
                textBox.Location = new Point(locationX, locationY);

                if ((region.regionParam.FuctionMode & 0x02) != 0)
                {
                    checkBox.Checked = true;
                }
                else
                {
                    checkBox.Checked = false;
                }
                textBox.Text = region.regionParam.EroSize.ToString();
                gbx_useRegionEro.Controls.Add(checkBox);
                gbx_regionEroSize.Controls.Add(textBox);
                #endregion

                #region 区域放大
                checkBox = new CheckBox();
                checkBox.Text = region.RegionName;
                checkBox.BackColor = region.regionParam.RegionColor;
                checkBox.Location = new Point(locationX, locationY);
                checkBox.Tag = region.regionParam.RegionIndex;
                textBox = new TextBox();
                textBox.Tag = region.regionParam.RegionIndex;
                textBox.Location = new Point(locationX, locationY);

                if ((region.regionParam.FuctionMode & 0x04) != 0)
                {
                    checkBox.Checked = true;
                }
                else
                {
                    checkBox.Checked = false;
                }
                textBox.Text = region.regionParam.DilaSize.ToString();
                gbx_useRegionDila.Controls.Add(checkBox);
                gbx_regionDilaSize.Controls.Add(textBox);
                #endregion

                #endregion

                #region 检测方法参数配置
                tbc_LackOfMeth = new TabControl();
                tbc_breakLineMeth = new TabControl();
                tbc_lightThresholdMeth = new TabControl();
                tbc_darkThresholdMeth = new TabControl();
                tbc_cryMoreMeth = new TabControl();
                tbc_regionClipMeth = new TabControl();
      
                if(region is Inspection_COT.CartoonRegion)
                {
                    Inspection_COT.CartoonRegion cartoonRegion = region as Inspection_COT.CartoonRegion;
                    foreach (var meth in cartoonRegion.InspectMeths)
                    {
                       
                        if (meth is Inspection_COT.InspectMeths.Meth_Threshold)
                        {
                            #region 二值化
                            Inspection_COT.InspectMeths.Meth_Threshold meth_Threshold = meth as Inspection_COT.InspectMeths.Meth_Threshold;
                       
                            TabPage tbp_region;
                            tbp_region = new TabPage();
                            tbp_region.Text = region.RegionName;
                            tbp_region.BackColor = region.regionParam.RegionColor;
                            TabPage tbp_Meth = new TabPage();
                            tbp_Meth.ContextMenuStrip = ctms_meth;
                            if (tbc_lightThreshold.TabPages.Count > 0)
                            {
                                bool haveSameRegion = false;
                                for (int i = 0; i < tbc_lightThreshold.TabPages.Count; i++)
                                {
                                    if (tbc_lightThreshold.TabPages[i].Text == region.RegionName)
                                    {
                                        tbp_region = tbc_lightThreshold.TabPages[i];
                                        Inspection_COT.UI.FormThresholdParam formThresholdParam = new Inspection_COT.UI.FormThresholdParam();
                                        LoadThresholdParam(meth_Threshold, ref formThresholdParam);
                                        tbp_Meth.Text = meth.GetBaseParam().MethName.ToString();
                                        tbp_Meth.Controls.Add(formThresholdParam);
                                        tbc_lightThresholdMeth.Controls.Add(tbp_Meth);
                                        tbc_lightThresholdMeth.Dock = DockStyle.Fill;
                                        tbp_region.Controls.Add(tbc_lightThresholdMeth);
                                        haveSameRegion = true;
                                        break;
                                    }

                                }
                                if (!haveSameRegion)
                                {
                                    Inspection_COT.UI.FormThresholdParam formThresholdParam = new Inspection_COT.UI.FormThresholdParam();
                                    LoadThresholdParam(meth_Threshold, ref formThresholdParam);
                                    tbp_Meth.Text = meth.GetBaseParam().MethName.ToString();
                                    tbp_Meth.Controls.Add(formThresholdParam);
                                    tbc_lightThresholdMeth.Controls.Add(tbp_Meth);
                                    tbc_lightThresholdMeth.Dock = DockStyle.Fill;
                                    tbp_region.Controls.Add(tbc_lightThresholdMeth);
                                    tbc_lightThreshold.Controls.Add(tbp_region);
                                }
                            }
                            else
                            {
                                Inspection_COT.UI.FormThresholdParam formThresholdParam = new Inspection_COT.UI.FormThresholdParam();
                                LoadThresholdParam(meth_Threshold, ref formThresholdParam);
                                tbp_Meth.Text = meth.GetBaseParam().MethName.ToString();
                                tbp_Meth.Controls.Add(formThresholdParam);
                                tbc_lightThresholdMeth.Controls.Add(tbp_Meth);
                                tbc_lightThresholdMeth.Dock = DockStyle.Fill;
                                tbp_region.Controls.Add(tbc_lightThresholdMeth);
                                tbc_lightThreshold.Controls.Add(tbp_region);
                            }

                            #endregion
                        }
                        else if (meth is Inspection_COT.InspectMeths.Meth_BreakLine)
                        {
                            #region 断线
                            Inspection_COT.InspectMeths.Meth_BreakLine meth_BreakLine = meth as Inspection_COT.InspectMeths.Meth_BreakLine;

                            TabPage tbp_region;
                            tbp_region = new TabPage();
                            tbp_region.Text = region.RegionName;
                            tbp_region.BackColor = region.regionParam.RegionColor;
                            TabPage tbp_Meth = new TabPage();
                            tbp_Meth.ContextMenuStrip = ctms_meth;
                            if (tbc_breakLine.TabPages.Count > 0)
                            {
                                bool haveSameRegion = false;
                                for (int i = 0; i < tbc_breakLine.TabPages.Count; i++)
                                {
                                    if (tbc_breakLine.TabPages[i].Text == region.RegionName)
                                    {
                                        tbp_region = tbc_breakLine.TabPages[i];
                                        Inspection_COT.UI.FormBreakLineParam formBreakLineParam = new Inspection_COT.UI.FormBreakLineParam();
                                        LoadBreakLineParam(meth_BreakLine, ref formBreakLineParam);
                                        tbp_Meth.Text = meth.GetBaseParam().MethName.ToString();
                                        tbp_Meth.Controls.Add(formBreakLineParam);
                                        tbc_breakLineMeth.Controls.Add(tbp_Meth);
                                        tbc_breakLineMeth.Dock = DockStyle.Fill;
                                        tbp_region.Controls.Add(tbc_breakLineMeth);
                                        haveSameRegion = true;
                                        break;
                                    }

                                }
                                if (!haveSameRegion)
                                {
                                    Inspection_COT.UI.FormBreakLineParam formBreakLineParam = new Inspection_COT.UI.FormBreakLineParam();
                                    LoadBreakLineParam(meth_BreakLine, ref formBreakLineParam);
                                    tbp_Meth.Text = meth.GetBaseParam().MethName.ToString();
                                    tbp_Meth.Controls.Add(formBreakLineParam);
                                    tbc_breakLineMeth.Controls.Add(tbp_Meth);
                                    tbc_breakLineMeth.Dock = DockStyle.Fill;
                                    tbp_region.Controls.Add(tbc_breakLineMeth);

                                    tbc_breakLine.Controls.Add(tbp_region);
                                }

                            }
                            else
                            {
                                Inspection_COT.UI.FormBreakLineParam formBreakLineParam = new Inspection_COT.UI.FormBreakLineParam();
                                LoadBreakLineParam(meth_BreakLine, ref formBreakLineParam);
                            
                                tbp_Meth.Text = meth.GetBaseParam().MethName.ToString();
                                tbp_Meth.Controls.Add(formBreakLineParam);

                                tbc_breakLineMeth.Controls.Add(tbp_Meth);
                                tbc_breakLineMeth.Dock = DockStyle.Fill;
                                tbp_region.Controls.Add(tbc_breakLineMeth);

                                tbc_breakLine.Controls.Add(tbp_region);
                            }
                            #endregion
                        }
                        else if (meth is Inspection_COT.InspectMeths.Meth_CrystalMore)
                        {
                            #region 多晶
                            Inspection_COT.InspectMeths.Meth_CrystalMore meth_CtystalMore = meth as Inspection_COT.InspectMeths.Meth_CrystalMore;

                            TabPage tbp_region;
                            tbp_region = new TabPage();
                            tbp_region.Text = region.RegionName;
                            tbp_region.BackColor = region.regionParam.RegionColor;
                            TabPage tbp_Meth = new TabPage();
                            tbp_Meth.ContextMenuStrip = ctms_meth;
                            if (tbc_cryMore.TabPages.Count > 0)
                            {
                                bool haveSameRegion = false;
                                for (int i = 0; i < tbc_cryMore.TabPages.Count; i++)
                                {
                                    if (tbc_cryMore.TabPages[i].Text == region.RegionName)
                                    {
                                        tbp_region = tbc_cryMore.TabPages[i];
                                        Inspection_COT.UI.FormCryMoreParam formCryMoreParam = new Inspection_COT.UI.FormCryMoreParam();
                                        LoadCryMoreParam(meth_CtystalMore, ref formCryMoreParam);

                                        tbp_Meth.Text = meth.GetBaseParam().MethName.ToString();
                                        tbp_Meth.Controls.Add(formCryMoreParam);
                                        tbc_cryMoreMeth.Controls.Add(tbp_Meth);
                                        tbc_cryMoreMeth.Dock = DockStyle.Fill;
                                        tbp_region.Controls.Add(tbc_cryMoreMeth);
                                        haveSameRegion = true;
                                        break;
                                    }

                                }
                                if (!haveSameRegion)
                                {
                                    Inspection_COT.UI.FormCryMoreParam formCryMoreParam = new Inspection_COT.UI.FormCryMoreParam();
                                    LoadCryMoreParam(meth_CtystalMore, ref formCryMoreParam);
                                    tbp_Meth.Text = meth.GetBaseParam().MethName.ToString();
                                    tbp_Meth.Controls.Add(formCryMoreParam);
                                    tbc_cryMoreMeth.Controls.Add(tbp_Meth);
                                    tbc_cryMoreMeth.Dock = DockStyle.Fill;
                                    tbp_region.Controls.Add(tbc_cryMoreMeth);

                                    tbc_cryMore.Controls.Add(tbp_region);
                                }

                            }
                            else
                            {
                                Inspection_COT.UI.FormCryMoreParam formCryMoreParam = new Inspection_COT.UI.FormCryMoreParam();
                                LoadCryMoreParam(meth_CtystalMore, ref formCryMoreParam);
                                tbp_Meth.Text = meth.GetBaseParam().MethName.ToString();
                                tbp_Meth.Controls.Add(formCryMoreParam);
                                tbc_cryMoreMeth.Controls.Add(tbp_Meth);
                                tbc_cryMoreMeth.Dock = DockStyle.Fill;
                                tbp_region.Controls.Add(tbc_cryMoreMeth);
                                tbc_cryMore.Controls.Add(tbp_region);
                            }
                            #endregion
                        }
                        else if (meth is Inspection_COT.InspectMeths.Meth_CrystalLackOf)
                        {
                            #region 磊缺
                            Inspection_COT.InspectMeths.Meth_CrystalLackOf meth_CrystalLackOf = meth as Inspection_COT.InspectMeths.Meth_CrystalLackOf;

                            TabPage tbp_region;
                            tbp_region = new TabPage();
                            tbp_region.Text = region.RegionName;
                            tbp_region.BackColor = region.regionParam.RegionColor;
                            TabPage tbp_Meth = new TabPage();
                            tbp_Meth.ContextMenuStrip = ctms_meth;
                            if (tbc_cryLackOf.TabPages.Count > 0)
                            {
                                bool haveSameRegion = false;
                                for (int i = 0; i < tbc_cryLackOf.TabPages.Count; i++)
                                {
                                    if (tbc_cryLackOf.TabPages[i].Text == region.RegionName)
                                    {
                                        tbp_region = tbc_cryLackOf.TabPages[i];
                                        Inspection_COT.UI.FormCryLackOfParam formCryLackOfParam = new Inspection_COT.UI.FormCryLackOfParam();
                                        LoadCryLackOfParam(meth_CrystalLackOf, ref formCryLackOfParam);
                                        tbp_Meth.Text = meth.GetBaseParam().MethName.ToString();
                                        tbp_Meth.Controls.Add(formCryLackOfParam);
                                        tbc_LackOfMeth.Controls.Add(tbp_Meth);
                                        tbc_LackOfMeth.Dock = DockStyle.Fill;
                                        tbp_region.Controls.Add(tbc_LackOfMeth);
                                        haveSameRegion = true;
                                        break;
                                    }

                                }
                                if (!haveSameRegion)
                                {
                                    Inspection_COT.UI.FormCryLackOfParam formCryLackOfParam = new Inspection_COT.UI.FormCryLackOfParam();
                                    LoadCryLackOfParam(meth_CrystalLackOf, ref formCryLackOfParam);
                                    tbp_Meth.Text = meth.GetBaseParam().MethName.ToString();
                                    tbp_Meth.Controls.Add(formCryLackOfParam);
                                    tbc_LackOfMeth.Controls.Add(tbp_Meth);
                                    tbc_LackOfMeth.Dock = DockStyle.Fill;
                                    tbp_region.Controls.Add(tbc_LackOfMeth);
                                    tbc_cryLackOf.Controls.Add(tbp_region);
                                }

                            }
                            else
                            {
                                Inspection_COT.UI.FormCryLackOfParam formCryLackOfParam = new Inspection_COT.UI.FormCryLackOfParam();
                                LoadCryLackOfParam(meth_CrystalLackOf, ref formCryLackOfParam);
                                tbp_Meth.Text = meth.GetBaseParam().MethName.ToString();
                                tbp_Meth.Controls.Add(formCryLackOfParam);
                                tbc_LackOfMeth.Controls.Add(tbp_Meth);
                                tbc_LackOfMeth.Dock = DockStyle.Fill;
                                tbp_region.Controls.Add(tbc_LackOfMeth);
                                tbc_cryLackOf.Controls.Add(tbp_region);
                            }
                            #endregion
                        }
                        else if (meth is Inspection_COT.InspectMeths.Meth_RegionCilp)
                        {
                            #region 分割
                            Inspection_COT.InspectMeths.Meth_RegionCilp meth_RegionCilp = meth as Inspection_COT.InspectMeths.Meth_RegionCilp;
                            TabPage tbp_region;
                            tbp_region = new TabPage();
                            tbp_region.Text = region.RegionName;
                            tbp_region.BackColor = region.regionParam.RegionColor;
                            TabPage tbp_Meth = new TabPage();
                            tbp_Meth.ContextMenuStrip = ctms_meth;
                            if (tbc_regionClip.TabPages.Count > 0)
                            {
                                bool haveSameRegion = false;
                                for (int i = 0; i < tbc_regionClip.TabPages.Count; i++)
                                {
                                    if (tbc_regionClip.TabPages[i].Text == region.RegionName)
                                    {
                                        tbp_region = tbc_regionClip.TabPages[i];
                                        Inspection_COT.UI.FormRegionClipParam formRegionClipParam = new Inspection_COT.UI.FormRegionClipParam(InspectItem);
                                        LoadRegionClipParam(meth_RegionCilp, ref formRegionClipParam);
                                        tbp_Meth.Text = meth.GetBaseParam().MethName.ToString();
                                        tbp_Meth.Controls.Add(formRegionClipParam);
                                        tbc_regionClipMeth.Controls.Add(tbp_Meth);
                                        tbc_regionClipMeth.Dock = DockStyle.Fill;
                                        tbp_region.Controls.Add(tbc_regionClipMeth);
                                        haveSameRegion = true;
                                        break;
                                    }

                                }
                                if (!haveSameRegion)
                                {
                                    Inspection_COT.UI.FormRegionClipParam formRegionClipParam = new Inspection_COT.UI.FormRegionClipParam(InspectItem);
                                    LoadRegionClipParam(meth_RegionCilp, ref formRegionClipParam);
                                    tbp_Meth.Text = meth.GetBaseParam().MethName.ToString();
                                    tbp_Meth.Controls.Add(formRegionClipParam);
                                    tbc_regionClipMeth.Controls.Add(tbp_Meth);
                                    tbc_regionClipMeth.Dock = DockStyle.Fill;
                                    tbp_region.Controls.Add(tbc_regionClipMeth);

                                    tbc_regionClip.Controls.Add(tbp_region);
                                }

                            }
                            else
                            {
                                Inspection_COT.UI.FormRegionClipParam formRegionClipParam = new Inspection_COT.UI.FormRegionClipParam(InspectItem);
                                LoadRegionClipParam(meth_RegionCilp, ref formRegionClipParam);
                                tbp_Meth.Text = meth.GetBaseParam().MethName.ToString();
                                tbp_Meth.Controls.Add(formRegionClipParam);
                                tbc_regionClipMeth.Controls.Add(tbp_Meth);
                                tbc_regionClipMeth.Dock = DockStyle.Fill;
                                tbp_region.Controls.Add(tbc_regionClipMeth);

                                tbc_regionClip.Controls.Add(tbp_region);
                            }
                            #endregion
                        }
                    }
                }
                #endregion
                num++;
            }
        }

        /// <summary>
        /// 保存检测项参数
        /// </summary>
        private void SetInspectParam()
        {

            foreach (var region in InspectItem.regions)
            {
                #region 区域参数
                //区域开启
                for (int i = 0; i < gbx_useRegion.Controls.Count; i++)
                {
                    CheckBox checkBox = (CheckBox)gbx_useRegion.Controls[i];
                    if (region.RegionName == checkBox.Text)
                    {
                        region.regionParam.IsUseToInspect = checkBox.Checked;
                        break;
                    }
                }

                //次要区域设置
                for (int i = 0; i < gbx_useRegion.Controls.Count; i++)
                {
                    CheckBox checkBox = (CheckBox)gbx_minorRegion.Controls[i];
                    if (region.RegionName == checkBox.Text)
                    {
                        region.regionParam.IsMinorRegion = checkBox.Checked;
                        break;
                    }
                }

                //分割区参数
                for (int i = 0; i < gbx_clipRegion.Controls.Count; i++)
                {
                    Inspection_COT.UI.FormSetClipRegion formSetClipRegion = (Inspection_COT.UI.FormSetClipRegion)gbx_clipRegion.Controls[i];
                    if (formSetClipRegion.regionName == region.RegionName)
                    {
                        region.regionParam.IsUseClipRegion = formSetClipRegion.GetUse();
                        if (formSetClipRegion.GetClipInspectItem().Split('$').Length>2)
                        {
                            region.regionParam.ClipInspectItemName = formSetClipRegion.GetClipInspectItem().Split('$')[0];
                            region.regionParam.ClipInspectRegionName = formSetClipRegion.GetClipInspectItem().Split('$')[1];
                            region.regionParam.ClipInspectMethName = formSetClipRegion.GetClipInspectItem().Split('$')[2];
                        }
                        else
                        {
                            region.regionParam.ClipInspectItemName = "";
                            region.regionParam.ClipInspectRegionName = "";
                            region.regionParam.ClipInspectMethName = "";
                        }

                    }
                }

                //杂讯滤除
                for (int i = 0; i < gbx_useRegionClear.Controls.Count; i++)
                {
                    CheckBox checkBox = (CheckBox)gbx_useRegionClear.Controls[i];
                    if (region.RegionName == checkBox.Text)
                    {
                        region.regionParam.FuctionMode = checkBox.Checked ? region.regionParam.FuctionMode | (0x01) : region.regionParam.FuctionMode & (0xFE);
                        TextBox textBox = (TextBox)gbx_regionClearSize.Controls[i];
                        region.regionParam.MedianSize = Convert.ToInt16(textBox.Text);
                        break;
                    }
                }

                //区域内缩
                for (int i = 0; i < gbx_useRegionEro.Controls.Count; i++)
                {
                    CheckBox checkBox = (CheckBox)gbx_useRegionEro.Controls[i];
                    if (region.RegionName == checkBox.Text)
                    {
                        region.regionParam.FuctionMode = checkBox.Checked ? region.regionParam.FuctionMode | (0x02) : region.regionParam.FuctionMode & (0xFD);
                        TextBox textBox = (TextBox)gbx_regionEroSize.Controls[i];
                        region.regionParam.EroSize = Convert.ToInt16(textBox.Text);
                        if (region.regionParam.EroSize>0)
                        {
                            if (checkBox.Checked)
                            {
                                HOperatorSet.ErosionRectangle1(region.CartRegion, out region.ModifyCartRegion, region.regionParam.EroSize * 2 + 1, region.regionParam.EroSize * 2 + 1);
                            }
                         
                        }
                        else
                        {
                            region.ModifyCartRegion = region.CartRegion.Clone();
                        }
                        break;
                    }
                }

                //区域放大
                for (int i = 0; i < gbx_useRegionDila.Controls.Count; i++)
                {
                    CheckBox checkBox = (CheckBox)gbx_useRegionDila.Controls[i];
                    if (region.RegionName == checkBox.Text)
                    {
                        region.regionParam.FuctionMode = checkBox.Checked ? region.regionParam.FuctionMode | (0x04) : region.regionParam.FuctionMode & (0xFB);
                        TextBox textBox = (TextBox)gbx_regionDilaSize.Controls[i];
                        region.regionParam.DilaSize = Convert.ToInt16(textBox.Text);
                        if (region.regionParam.DilaSize>0)
                        {
                            if (checkBox.Checked)
                            {
                                HOperatorSet.DilationRectangle1(region.ModifyCartRegion, out region.ModifyCartRegion, region.regionParam.DilaSize * 2 + 1, region.regionParam.DilaSize * 2 + 1);
                            }                        
                        }
                       
                        break;
                    }
                }
                #endregion

                #region 区域检测方法参数
                if (region is Inspection_COT.CartoonRegion)
                {
                    Inspection_COT.CartoonRegion cartoonRegion = region as Inspection_COT.CartoonRegion;
                    foreach (var meth in cartoonRegion.InspectMeths)
                    {
                        if (meth is Inspection_COT.InspectMeths.Meth_BreakLine)
                        {
                            #region 断线参数
                            Inspection_COT.InspectMeths.Meth_BreakLine meth_BreakLine = meth as Inspection_COT.InspectMeths.Meth_BreakLine;
                            for (int i = 0; i < tbc_breakLine.TabPages.Count; i++)
                            {
                                if (tbc_breakLine.TabPages[i].Text == region.RegionName)
                                {
                                    TabPage tabPage = tbc_breakLine.TabPages[i];
                                    for (int a = 0; a < tabPage.Controls.Count; a++)
                                    {
                                        TabControl tabControl = (TabControl)tabPage.Controls[a];
                                        for (int b = 0; b < tabControl.TabPages.Count; b++)
                                        {
                                            if (meth_BreakLine.baseParam.MethName == tabControl.TabPages[b].Text)
                                            {
                                                TabPage tbp_meth = tabControl.TabPages[b];
                                                Inspection_COT.UI.FormBreakLineParam formBreakLineParam = (Inspection_COT.UI.FormBreakLineParam)tbp_meth.Controls[0];
                                                SaveBreakLineParam(ref meth_BreakLine, formBreakLineParam);
                                            }
                                        }
                                    }

                                }
                            }
                            #endregion
                        }
                        else if (meth is Inspection_COT.InspectMeths.Meth_Threshold)
                        {
                            #region 二值化参数
                            Inspection_COT.InspectMeths.Meth_Threshold meth_Threshold = meth as Inspection_COT.InspectMeths.Meth_Threshold;
                            for (int i = 0; i < tbc_lightThreshold.TabPages.Count; i++)
                            {
                                if (tbc_lightThreshold.TabPages[i].Text == region.RegionName)
                                {
                                    TabPage tabPage = tbc_lightThreshold.TabPages[i];
                                    for (int a = 0; a < tabPage.Controls.Count; a++)
                                    {
                                        TabControl tabControl = (TabControl)tabPage.Controls[a];
                                        for (int b = 0; b < tabControl.TabPages.Count; b++)
                                        {
                                            if (meth_Threshold.baseParam.MethName == tabControl.TabPages[b].Text)
                                            {
                                                TabPage tbp_meth = tabControl.TabPages[b];
                                                Inspection_COT.UI.FormThresholdParam formThresholdParam = (Inspection_COT.UI.FormThresholdParam)tbp_meth.Controls[0];
                                                SaveThresholdParam(ref meth_Threshold, formThresholdParam);
                                            }
                                        }
                                    }
                                }
                            }
                            #endregion
                        }
                        else if (meth is Inspection_COT.InspectMeths.Meth_CrystalLackOf)
                        {
                            #region 磊缺参数
                            Inspection_COT.InspectMeths.Meth_CrystalLackOf meth_CrystalLackOf = meth as Inspection_COT.InspectMeths.Meth_CrystalLackOf;
                            for (int i = 0; i < tbc_cryLackOf.TabPages.Count; i++)
                            {
                                if (tbc_cryLackOf.TabPages[i].Text == region.RegionName)
                                {
                                    TabPage tabPage = tbc_cryLackOf.TabPages[i];
                                    for (int a = 0; a < tabPage.Controls.Count; a++)
                                    {
                                        TabControl tabControl = (TabControl)tabPage.Controls[a];
                                        for (int b = 0; b < tabControl.TabPages.Count; b++)
                                        {
                                            if (meth_CrystalLackOf.baseParam.MethName == tabControl.TabPages[b].Text)
                                            {
                                                TabPage tbp_meth = tabControl.TabPages[b];
                                                Inspection_COT.UI.FormCryLackOfParam formCryLackOfParam = (Inspection_COT.UI.FormCryLackOfParam)tbp_meth.Controls[0];
                                                SaveCryLackOfParam(ref meth_CrystalLackOf, formCryLackOfParam);
                                            }
                                        }
                                    }
                                }
                            }
                            #endregion
                        }
                        else if (meth is Inspection_COT.InspectMeths.Meth_CrystalMore)
                        {
                            #region 多晶参数
                            Inspection_COT.InspectMeths.Meth_CrystalMore meth_CrystalMore = meth as Inspection_COT.InspectMeths.Meth_CrystalMore;
                            for (int i = 0; i < tbc_cryMore.TabPages.Count; i++)
                            {
                                if (tbc_cryMore.TabPages[i].Text == region.RegionName)
                                {
                                    TabPage tabPage = tbc_cryMore.TabPages[i];
                                    for (int a = 0; a < tabPage.Controls.Count; a++)
                                    {
                                        TabControl tabControl = (TabControl)tabPage.Controls[a];
                                        for (int b = 0; b < tabControl.TabPages.Count; b++)
                                        {
                                            if (meth_CrystalMore.baseParam.MethName == tabControl.TabPages[b].Text)
                                            {
                                                TabPage tbp_meth = tabControl.TabPages[b];
                                                Inspection_COT.UI.FormCryMoreParam formCryMoreParam = (Inspection_COT.UI.FormCryMoreParam)tbp_meth.Controls[0];
                                                SaveCryMoreParam(ref meth_CrystalMore, formCryMoreParam);
                                            }
                                        }
                                    }
                                }
                            }
                            #endregion
                        }
                        else if (meth is Inspection_COT.InspectMeths.Meth_RegionCilp)
                        {
                            #region 分割参数
                            Inspection_COT.InspectMeths.Meth_RegionCilp meth_RegionCilp = meth as Inspection_COT.InspectMeths.Meth_RegionCilp;
                            for (int i = 0; i < tbc_regionClip.TabPages.Count; i++)
                            {
                                if (tbc_regionClip.TabPages[i].Text == region.RegionName)
                                {
                                    TabPage tabPage = tbc_regionClip.TabPages[i];
                                    for (int a = 0; a < tabPage.Controls.Count; a++)
                                    {
                                        TabControl tabControl = (TabControl)tabPage.Controls[a];
                                        for (int b = 0; b < tabControl.TabPages.Count; b++)
                                        {
                                            if (meth_RegionCilp.baseParam.MethName == tabControl.TabPages[b].Text)
                                            {
                                                TabPage tbp_meth = tabControl.TabPages[b];
                                                Inspection_COT.UI.FormRegionClipParam formRegionClipParam = (Inspection_COT.UI.FormRegionClipParam)tbp_meth.Controls[0];
                                                SaveRegionClipParam(ref meth_RegionCilp, formRegionClipParam);
                                            }
                                        }
                                    }
                                }
                            }
                            #endregion
                        }
                    }
                }
                #endregion
            }
            InspectItem.SaveParam();
        }

        #region 加载检测方法参数
        private void LoadBreakLineParam(Inspection_COT.InspectMeths.Meth_BreakLine meth_breakLine,ref Inspection_COT.UI.FormBreakLineParam formBreakLineParam)
        {

            if ((meth_breakLine.inspectParam.FuctionMode & 0x01) != 0)
            {
                formBreakLineParam.SetUse(true);
            }
            else
            {
                formBreakLineParam.SetUse(false);
            }
            if ((meth_breakLine.inspectParam.FuctionMode & 0x02) != 0)
            {
                formBreakLineParam.SetUseLimit(true);
            }
            else
            {
                formBreakLineParam.SetUseLimit(false);
            }
            formBreakLineParam.SetRatio(meth_breakLine.inspectParam.GainRatio.ToString());
            formBreakLineParam.SetTMax(meth_breakLine.inspectParam.Max.ToString());
            formBreakLineParam.SetTMin(meth_breakLine.inspectParam.Min.ToString());
            formBreakLineParam.SetPolarityType(meth_breakLine.inspectParam.polarityType.ToString());

           
        }
        private void LoadCryMoreParam(Inspection_COT.InspectMeths.Meth_CrystalMore meth_CtystalMore, ref Inspection_COT.UI.FormCryMoreParam formCryMoreParam)
        {

            if ((meth_CtystalMore.inspectParam.FuctionMode & 0x01) != 0)
            {
                formCryMoreParam.SetUse(true);
            }
            else
            {
                formCryMoreParam.SetUse(false);
            }
            formCryMoreParam.SetWidthRation(meth_CtystalMore.inspectParam.WidthRation.ToString());
            formCryMoreParam.SetHeightRation(meth_CtystalMore.inspectParam.HeightRation.ToString());
            formCryMoreParam.SetEroWidthSize(meth_CtystalMore.inspectParam.EroWidthSize.ToString());
            formCryMoreParam.SetEroHeightSize(meth_CtystalMore.inspectParam.EroHeightSize.ToString());
            formCryMoreParam.SetThdMax(meth_CtystalMore.inspectParam.ThresMax.ToString());
            formCryMoreParam.SetThdMin(meth_CtystalMore.inspectParam.ThresMin.ToString());
          
        }
        private void LoadCryLackOfParam(Inspection_COT.InspectMeths.Meth_CrystalLackOf  meth_CrystalLackOf, ref Inspection_COT.UI.FormCryLackOfParam formCryLackOfParam)
        {

            if ((meth_CrystalLackOf.inspectParam.FutionMode & 0x01) != 0)
            {
                formCryLackOfParam.SetUse(true);
            }
            else
            {
                formCryLackOfParam.SetUse(false);
            }
            formCryLackOfParam.SetCompactness(meth_CrystalLackOf.inspectParam.Compactness.ToString());
            formCryLackOfParam.SetConvexity(meth_CrystalLackOf.inspectParam.Convenity.ToString());
            formCryLackOfParam.SetFilterSizeMax(meth_CrystalLackOf.inspectParam.FilterSizeMax.ToString());
            formCryLackOfParam.SetFilterSizeMin(meth_CrystalLackOf.inspectParam.FilterSizeMin.ToString());
            formCryLackOfParam.SetHeight(meth_CrystalLackOf.inspectParam.Height.ToString());
            formCryLackOfParam.SetLow(meth_CrystalLackOf.inspectParam.Low.ToString());
            formCryLackOfParam.SetRa(meth_CrystalLackOf.inspectParam.Ra.ToString());
            formCryLackOfParam.SetRb(meth_CrystalLackOf.inspectParam.Rb.ToString());
            formCryLackOfParam.SetSigma(meth_CrystalLackOf.inspectParam.Sigma.ToString());
            formCryLackOfParam.SetDilaSize(meth_CrystalLackOf.inspectParam.DilaSize.ToString());
            formCryLackOfParam.SetEro(meth_CrystalLackOf.inspectParam.EroSize.ToString());
            formCryLackOfParam.SetSizeMax(meth_CrystalLackOf.inspectParam.CrySizeMax.ToString());
            formCryLackOfParam.SetSizeMin(meth_CrystalLackOf.inspectParam.CrySizeMin.ToString());
            formCryLackOfParam.SetTMax(meth_CrystalLackOf.inspectParam.TMax.ToString());
            formCryLackOfParam.SetTMin(meth_CrystalLackOf.inspectParam.TMin.ToString());
            formCryLackOfParam.SetLackOfLookType(meth_CrystalLackOf.inspectParam.LackOfLookType);

        }
        private void LoadThresholdParam(Inspection_COT.InspectMeths.Meth_Threshold meth_Threshold , ref Inspection_COT.UI.FormThresholdParam formThresholdParam)
        {


            if ((meth_Threshold.inspectParam.FuctionMode & 0x01) != 0)
            {
                formThresholdParam.SetUseLimit(true);
            }
            else
            {
                formThresholdParam.SetUseLimit(false);
            }
            if ((meth_Threshold.inspectParam.FuctionMode & 0x02) != 0)
            {
                formThresholdParam.SetUseGain(true);
            }
            else
            {
                formThresholdParam.SetUseGain(false);
            }
            formThresholdParam.SetTMax(meth_Threshold.inspectParam.Max.ToString());
            formThresholdParam.SetTMin(meth_Threshold.inspectParam.Min.ToString());
            formThresholdParam.SetRatio(meth_Threshold.inspectParam.GainRatio.ToString());
            formThresholdParam.SetThresLimitParam(meth_Threshold.inspectParam.thresholdLimitParams);
        }
        private void LoadRegionClipParam(Inspection_COT.InspectMeths.Meth_RegionCilp meth_RegionCilp, ref Inspection_COT.UI.FormRegionClipParam formRegionClipParam)
        {

            if ((meth_RegionCilp.inspectParam.FuctionMode & 0x01) != 0)
            {
                formRegionClipParam.SetUse(true);
            }
            else
            {
                formRegionClipParam.SetUse(false);
            }
            formRegionClipParam.SetTMax(meth_RegionCilp.inspectParam.ThresMax.ToString());
            formRegionClipParam.SetTMin(meth_RegionCilp.inspectParam.ThresMin.ToString());
            formRegionClipParam.SetEroWidth(meth_RegionCilp.inspectParam.EroWidthSize.ToString());
            formRegionClipParam.SetEroHeight(meth_RegionCilp.inspectParam.EroHeightSize.ToString());
            formRegionClipParam.SetDilaSize(meth_RegionCilp.inspectParam.DilaSize.ToString());
           // formRegionClipParam.SetClipRegion(meth_RegionCilp.ClipRegion);
            formRegionClipParam.SetDispClipRegion(meth_RegionCilp.inspectParam.IsShowClipRegion);
        }



        #endregion

        #region 保存检测方法参数
        private void SaveBreakLineParam(ref Inspection_COT.InspectMeths.Meth_BreakLine meth_breakLine, Inspection_COT.UI.FormBreakLineParam formBreakLineParam)
        {
            meth_breakLine.inspectParam.FuctionMode = formBreakLineParam.GetUse() ? meth_breakLine.inspectParam.FuctionMode | (0x01) : meth_breakLine.inspectParam.FuctionMode & (0xFE);
            meth_breakLine.inspectParam.FuctionMode = formBreakLineParam.GetLimitThresUse() ? meth_breakLine.inspectParam.FuctionMode | (0x02) : meth_breakLine.inspectParam.FuctionMode & (0xFD);
            meth_breakLine.inspectParam.GainRatio = Convert.ToDouble(formBreakLineParam.GetRatio());
            meth_breakLine.inspectParam.Max = Convert.ToDouble(formBreakLineParam.GetTMax());
            meth_breakLine.inspectParam.Min = Convert.ToDouble(formBreakLineParam.GetTMin());
            meth_breakLine.inspectParam.polarityType = (Inspection_COT.PolarityType)Enum.Parse(typeof(Inspection_COT.PolarityType), formBreakLineParam.GetPolarityType(), false);
        }
        private void SaveCryLackOfParam(ref Inspection_COT.InspectMeths.Meth_CrystalLackOf meth_CrystalLackOf, Inspection_COT.UI.FormCryLackOfParam formCryLackOfParam)
        {
            meth_CrystalLackOf.inspectParam.FutionMode = formCryLackOfParam.GetUse() ? meth_CrystalLackOf.inspectParam.FutionMode | (0x01) : meth_CrystalLackOf.inspectParam.FutionMode & (0xFE);
            meth_CrystalLackOf.inspectParam.Compactness = Convert.ToDouble(formCryLackOfParam.GetCompactness());
            meth_CrystalLackOf.inspectParam.Convenity = Convert.ToDouble(formCryLackOfParam.GetConvexity());
            meth_CrystalLackOf.inspectParam.CrySizeMax = Convert.ToDouble(formCryLackOfParam.GetSizeMax());
            meth_CrystalLackOf.inspectParam.CrySizeMin = Convert.ToDouble(formCryLackOfParam.GetSizeMin());
            meth_CrystalLackOf.inspectParam.DilaSize = Convert.ToDouble(formCryLackOfParam.GetDilaSize());
            meth_CrystalLackOf.inspectParam.EroSize = Convert.ToDouble(formCryLackOfParam.GetEro());
            meth_CrystalLackOf.inspectParam.FilterSizeMax = Convert.ToDouble(formCryLackOfParam.GetFilterSizeMax());
            meth_CrystalLackOf.inspectParam.FilterSizeMin = Convert.ToDouble(formCryLackOfParam.GetFilterSizeMin());
            meth_CrystalLackOf.inspectParam.Height = Convert.ToDouble(formCryLackOfParam.GetHeight());
            meth_CrystalLackOf.inspectParam.Low = Convert.ToDouble(formCryLackOfParam.GetLow());
            meth_CrystalLackOf.inspectParam.Ra = Convert.ToDouble(formCryLackOfParam.GetRa());
            meth_CrystalLackOf.inspectParam.Rb = Convert.ToDouble(formCryLackOfParam.GetRb());
            meth_CrystalLackOf.inspectParam.Sigma = Convert.ToDouble(formCryLackOfParam.GetSigma());
            meth_CrystalLackOf.inspectParam.TMax = Convert.ToDouble(formCryLackOfParam.GetTMax());
            meth_CrystalLackOf.inspectParam.TMin = Convert.ToDouble(formCryLackOfParam.GetTMin());
            meth_CrystalLackOf.inspectParam.LackOfLookType = formCryLackOfParam.GetLackOfLookType();
        }
        private void SaveCryMoreParam(ref Inspection_COT.InspectMeths.Meth_CrystalMore meth_CrystalMore, Inspection_COT.UI.FormCryMoreParam formCryMoreParam)
        {
            meth_CrystalMore.inspectParam.FuctionMode  = formCryMoreParam.GetUse() ? meth_CrystalMore.inspectParam.FuctionMode | (0x01) : meth_CrystalMore.inspectParam.FuctionMode & (0xFE);
            meth_CrystalMore.inspectParam.EroHeightSize = Convert.ToDouble(formCryMoreParam.GetEroHeightSize());
            meth_CrystalMore.inspectParam.EroWidthSize = Convert.ToDouble(formCryMoreParam.GetEroWidthSize());
            meth_CrystalMore.inspectParam.HeightRation = Convert.ToDouble(formCryMoreParam.GetHeightRation());
            meth_CrystalMore.inspectParam.ThresMax = Convert.ToDouble(formCryMoreParam.GetThdMax());
            meth_CrystalMore.inspectParam.ThresMin = Convert.ToDouble(formCryMoreParam.GetThdMin());
            meth_CrystalMore.inspectParam.WidthRation = Convert.ToDouble(formCryMoreParam.GetWidthRation());
        }
        private void SaveRegionClipParam(ref Inspection_COT.InspectMeths.Meth_RegionCilp meth_RegionCilp, Inspection_COT.UI.FormRegionClipParam  formRegionClipParam)
        {
            meth_RegionCilp.inspectParam.FuctionMode = formRegionClipParam.GetUse() ? meth_RegionCilp.inspectParam.FuctionMode | (0x01) : meth_RegionCilp.inspectParam.FuctionMode & (0xFE);
            meth_RegionCilp.inspectParam.EroHeightSize = Convert.ToDouble(formRegionClipParam.GetEroHeight());
            meth_RegionCilp.inspectParam.EroWidthSize = Convert.ToDouble(formRegionClipParam.GetEroWidth());
            meth_RegionCilp.inspectParam.ThresMax = Convert.ToDouble(formRegionClipParam.GetTMax());
            meth_RegionCilp.inspectParam.ThresMin = Convert.ToDouble(formRegionClipParam.GetTMin());
            meth_RegionCilp.inspectParam.DilaSize= Convert.ToDouble(formRegionClipParam.GetDilaSize());
            meth_RegionCilp.inspectParam.IsShowClipRegion = formRegionClipParam.GetDispClipRegion();
           // meth_RegionCilp.ClipRegion = formRegionClipParam.GetClipRegion();
        }



        private void SaveThresholdParam(ref Inspection_COT.InspectMeths.Meth_Threshold meth_Threshold ,Inspection_COT.UI.FormThresholdParam formThresholdParam)
        {
            meth_Threshold.inspectParam.FuctionMode = formThresholdParam.GetUseLimit() ? meth_Threshold.inspectParam.FuctionMode | (0x01) : meth_Threshold.inspectParam.FuctionMode & (0xFE);
            meth_Threshold.inspectParam.FuctionMode = formThresholdParam.GetUseGain() ? meth_Threshold.inspectParam.FuctionMode | (0x02) : meth_Threshold.inspectParam.FuctionMode & (0xFD);
            meth_Threshold.inspectParam.Max = Convert.ToInt16(formThresholdParam.GetTMax());
            meth_Threshold.inspectParam.Min = Convert.ToInt16(formThresholdParam.GetTMin());
            meth_Threshold.inspectParam.GainRatio = Convert.ToDouble(formThresholdParam.GetRatio());
            meth_Threshold.inspectParam.thresholdLimitParams = formThresholdParam.GetThresholdLimits();
        
        }
        #endregion

        #endregion

        /// <summary>
        /// 保存参数按键事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void AreaSave_Click(object sender, EventArgs e)
        {
            try
            {
                SetInspectParam();

                MessageBox.Show("检测参数保存成功");
            }
            catch (Exception ex)
            {
                MessageBox.Show("参数保存失败 + " + ex.Message);
            }
        }

        private void DefectInspImage_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (EUpdateInspectItem != null)
            {
                EUpdateInspectItem(InspectItem);
            }

        }

        /// <summary>
        /// 功能tabcontrol控件重绘事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tabControlItemColorModify(object sender, DrawItemEventArgs e)
        {
            TabControl tabControl = sender as TabControl;

            for (int i = 0; i < tabControl.TabPages.Count; i++)
            {
                Inspection_COT.CartoonRegion inspectRegion = InspectItem.GetRegionItem(tabControl.TabPages[i].Text);
                //标签背景填充颜色
                SolidBrush sb_backColor = new SolidBrush(inspectRegion.regionParam.RegionColor);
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

        #region 增减检测方法
        /// <summary>
        /// 在原有区域添加新方法
        /// </summary>
        /// <param name="mainTbcFuction"></param>
        /// <param name="regionName"></param>
        /// <param name="methName"></param>
        /// <param name="inspectMethType"></param>
        /// <param name="uc_paramForm"></param>
        private void AddNewMethUI(TabControl mainTbcFuction, string regionName, string methName, Inspection_COT.InspectMethType inspectMethType, UserControl uc_paramForm)
        {
            Inspection_COT.CartoonRegion inspectRegion = InspectItem.GetRegionItem(regionName);
            if (inspectRegion is Inspection_COT.CartoonRegion)
            {
                Inspection_COT.CartoonRegion cartoonRegion = inspectRegion as Inspection_COT.CartoonRegion;

                foreach (var item in cartoonRegion.InspectMeths)
                {
                    if (item.GetBaseParam().MethName == methName)
                    {
                        MessageBox.Show("已有同名方法，请修改名称后重新添加");
                        return;
                    }
                }

                cartoonRegion.AddNewInspectMeth(inspectMethType, methName);
                cartoonRegion.regionParam.inspectMethsName.Add(methName);
                cartoonRegion.regionParam.inspectMethsType.Add(inspectMethType);

                TabControl tbc_meth = new TabControl();
                TabPage tbp_meth=new TabPage();
                tbp_meth.ContextMenuStrip = ctms_meth;
                if (mainTbcFuction.TabPages.Count > 0)
                {
                    
                    for (int i = 0; i < mainTbcFuction.TabPages.Count; i++)
                    {
                        if (mainTbcFuction.TabPages[i].Text == regionName)
                        {
                            tbc_meth = (TabControl)mainTbcFuction.TabPages[i].Controls[0];
                   
                            tbp_meth.Text = methName;
                            uc_paramForm.Dock = DockStyle.Fill;
                            tbp_meth.Controls.Add(uc_paramForm);
                            tbc_meth.TabPages.Add(tbp_meth);
                            goto UIFinish;
                        }
                    }
                    TabPage tbp_region = new TabPage();
                    tbp_region.Text = cartoonRegion.RegionName;
                    tbp_region.BackColor = cartoonRegion.regionParam.RegionColor;
                    tbc_meth = new TabControl();
                    tbc_meth.Dock = DockStyle.Fill;
                
                    tbp_meth.Text = methName;
                    uc_paramForm.Dock = DockStyle.Fill;
                    tbp_meth.Controls.Add(uc_paramForm);
                    tbc_meth.TabPages.Add(tbp_meth);
                    tbp_region.Controls.Add(tbc_meth);
                    mainTbcFuction.TabPages.Add(tbp_region);
                }
                else
                {
                    TabPage tbp_region = new TabPage();
                    tbp_region.Text = cartoonRegion.RegionName;
                    tbp_region.BackColor = cartoonRegion.regionParam.RegionColor;
                    tbc_meth.Dock = DockStyle.Fill;
                    tbp_meth.Text = methName;
                    uc_paramForm.Dock = DockStyle.Fill;
                    tbp_meth.Controls.Add(uc_paramForm);

                    tbc_meth.TabPages.Add(tbp_meth);
                    tbp_region.Controls.Add(tbc_meth);
                    mainTbcFuction.TabPages.Add(tbp_region);
                }

            UIFinish:;
            }
            InspectItem.SaveParam();
        }

        private void btn_addDarkThres_Click(object sender, EventArgs e)
        {
            if (txt_darkThresMethName.Text.Trim() == "")
            {
                MessageBox.Show("请输入方法名称");
                return;
            }

            Inspection_COT.UI.FormThresholdParam formThresholdParam = new Inspection_COT.UI.FormThresholdParam();
            //AddNewMethUI(tbc_darkThreshold, cbx_darkThresRegion.SelectedItem.ToString(), txt_darkThresMethName.Text.Trim(), Inspection_COTNew.InspectMethType.暗瑕疵检测, formThresholdParam);
        
        }

  
        private void btn_addBreakLineMeth_Click(object sender, EventArgs e)
        {
            if (txt_breakLineMethName.Text.Trim() == "")
            {
                MessageBox.Show("请输入方法名称");
                return;
            }

            Inspection_COT.UI.FormBreakLineParam formBreakLineParam = new Inspection_COT.UI.FormBreakLineParam();
            AddNewMethUI(tbc_breakLine, cbx_breakLineRegion.SelectedItem.ToString(), txt_breakLineMethName.Text.Trim(), Inspection_COT.InspectMethType.断线检测, formBreakLineParam);

        }

        private void btn_addCryMoreMethName_Click(object sender, EventArgs e)
        {
            if (txt_cryMoreMethName.Text.Trim() == "")
            {
                MessageBox.Show("请输入方法名称");
                return;
            }

            Inspection_COT.UI.FormCryMoreParam formCryMoreParam = new Inspection_COT.UI.FormCryMoreParam();
            //AddNewMethUI(tbc_cryMore, cbx_cryMoreRegion.SelectedItem.ToString(), txt_cryMoreMethName.Text.Trim(), Inspection_COTNew.InspectMethType.多晶, formCryMoreParam);


        }

        private void btn_addLightThresMeth_Click(object sender, EventArgs e)
        {
            if (txt_lightThresMethName.Text.Trim() == "")
            {
                MessageBox.Show("请输入方法名称");
                return;
            }

            Inspection_COT.UI.FormThresholdParam formThresholdParam = new Inspection_COT.UI.FormThresholdParam();
            //AddNewMethUI(tbc_lightThreshold, cbx_lightThresRegion.SelectedItem.ToString(), txt_lightThresMethName.Text.Trim(), Inspection_COTNew.InspectMethType.亮瑕疵检测, formThresholdParam);


        }

        private void btn_addCryLackOfMeth_Click(object sender, EventArgs e)
        {
            if (txt_addCryLackOfMethName.Text.Trim() == "")
            {
                MessageBox.Show("请输入方法名称");
                return;
            }

            Inspection_COT.UI.FormCryLackOfParam formCryLackOfParam = new Inspection_COT.UI.FormCryLackOfParam();
            //AddNewMethUI(tbc_cryLackOf, cbx_cryLackOfRegion.SelectedItem.ToString(), txt_addCryLackOfMethName.Text.Trim(), Inspection_COTNew.InspectMethType.暗磊缺检测, formCryLackOfParam);


        }

        private void btn_addRegionClipMeth_Click(object sender, EventArgs e)
        {
            if (txt_regionClipMethName.Text.Trim() == "")
            {
                MessageBox.Show("请输入方法名称");
                return;
            }

            Inspection_COT.UI.FormRegionClipParam formRegionClipParam = new Inspection_COT.UI.FormRegionClipParam(InspectItem);
            AddNewMethUI(tbc_regionClip, cbx_regionClipRegion.SelectedItem.ToString(), txt_regionClipMethName.Text.Trim(), Inspection_COT.InspectMethType.检测区域分割, formRegionClipParam);
            string itemName = InspectItem.InspectItemName + "$" + cbx_regionClipRegion.SelectedItem.ToString() + "$" + txt_regionClipMethName.Text.Trim();

            foreach (var region in InspectItem.regions)
            {
                if (region.RegionName == cbx_regionClipRegion.SelectedItem.ToString())
                {
                    //同一区不能添加
                }
                else
                {
                    foreach (var item in gbx_clipRegion.Controls)
                    {
                        Inspection_COT.UI.FormSetClipRegion formSetClipRegion = (Inspection_COT.UI.FormSetClipRegion)item;
                        if (formSetClipRegion.regionName == region.RegionName)
                        {
                            formSetClipRegion.AddInspectItem(itemName);
                            break;
                        }
                    }
                }
           
            }
            
           
        }

        private void 删除方法ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string methName = tbp_ContextSelectMeth.Text;
            TabControl tbc_meth = (TabControl)tbp_ContextSelectMeth.Parent;
            TabPage tbp_region = (TabPage)tbc_meth.Parent;
            TabControl tbc_region = (TabControl)tbp_region.Parent;

            if (DialogResult.OK == MessageBox.Show("是否删除检测方法:" + tbp_region.Text + ":" + methName, "tips", MessageBoxButtons.OKCancel)) 
            {
                Inspection_COT.CartoonRegion region = InspectItem.GetRegionItem(tbp_region.Text);
                if (region is Inspection_COT.CartoonRegion)
                {
                    Inspection_COT.CartoonRegion cartoonRegion = region as Inspection_COT.CartoonRegion;
                    for (int i = 0; i < cartoonRegion.InspectMeths.Count; i++)
                    {
                        if (cartoonRegion.InspectMeths[i].GetBaseParam().MethName == methName)
                        {
                            cartoonRegion.InspectMeths.Remove(cartoonRegion.InspectMeths[i]);
                            cartoonRegion.regionParam.inspectMethsName.RemoveAt(i);
                            cartoonRegion.regionParam.inspectMethsType.RemoveAt(i);
                            //如果方法选项卡中还有其他方法页，就不删除区域选项卡
                            if (tbc_meth.TabPages.Count > 1)
                            {

                            }
                            else
                            {
                                tbc_region.TabPages.Remove(tbp_region);
                            }
                            break;
                        }
                    }

                }

                tbc_meth.TabPages.Remove(tbp_ContextSelectMeth);

                InspectItem.SaveParam();
            } 

        }
     
        /// <summary>
        /// 右键菜单选中的方法页
        /// </summary>
        TabPage tbp_ContextSelectMeth;

        private void ctms_meth_Opening(object sender, CancelEventArgs e)
        {
            ContextMenuStrip contextMenuStrip = sender as ContextMenuStrip;
            tbp_ContextSelectMeth = (TabPage)contextMenuStrip.SourceControl;
        }
        #endregion

        private void DefectInspImage_Load(object sender, EventArgs e)
        {

        }
    }
}
