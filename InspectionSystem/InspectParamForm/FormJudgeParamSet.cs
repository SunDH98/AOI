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
    public partial class FormJudgeParamSet : Form
    {
        public delegate void UpdateInpectItem(VisionInspectItem inspectItem);

        public event UpdateInpectItem eUpdateInspectItem;
        public FormJudgeParamSet(VisionInspectItem inspectItem,InspectPlatConfig config)
        {
            InitializeComponent();
            this.InspectItem = inspectItem;
            this.TopLevel = false;
            //this.InspectImgItem = inspectImgItem;
            Config = config;
            Init();
        }

        VisionInspectItem InspectItem;
        VisionInspectDieType globalDieType;
        VisionInspectDie globalDie;



        InspectPlatConfig Config;
        Action A_SaveJudgeParam;


  
  
        private void Init()
        {
   
            try
            {
                if (File.Exists(InspectItem.InspectItemPath + "\\" + "ColorFul.bmp"))
                {
                    ptb_modelImg.ImageLocation = InspectItem.InspectItemPath + "\\" + "ColorFul.bmp";
                }

                foreach (var dietype in InspectItem.dieTypes)
                {
                    foreach (var die in dietype.Dies)
                    {
                        foreach (var item in die.regions)
                        {
                            DataGridViewRow dataGridViewRow = new DataGridViewRow();

                            if (item is CartoonRegion)
                            {
                                int index = dtgv_regionMes.Rows.Add(dietype.DieTypeName + "_" + die.DieName + "_" + item.RegionName, item.regionParam.RegionStandArea, "Pixel");
                                dtgv_regionMes.Rows[index].Cells[0].Style.BackColor = item.regionParam.RegionColor;
                            }
                        }
                    }
                }

                tbc_DieType.SelectedIndexChanged += Tbc_DieType_SelectedIndexChanged;
            
                InspectItem.SaveParam();

            }
            catch (HalconException HDevExpDefaultException)
            {
              
            }


            foreach (VisionInspectDieType item in InspectItem.dieTypes)
            {
                TabPage tbp_dieType = new TabPage(item.DieTypeName);
                TabControl tbc_die = new TabControl();
                tbc_die.SelectedIndexChanged += Tbc_die_SelectedIndexChanged;
                tbc_die.Dock = DockStyle.Fill;
                foreach (var die in item.Dies)
                {
                    TabPage tbp_die = new TabPage(die.DieName);
                    TabControl tbc_regions = new TabControl();
                    tbc_regions.Dock = DockStyle.Fill;
                    tbc_regions.DrawMode = TabDrawMode.OwnerDrawFixed;
                    tbc_regions.Alignment = TabAlignment.Left;
                    tbc_regions.SizeMode = TabSizeMode.Fixed;
                    Size size1 = new Size(35, 100);
                    tbc_regions.ItemSize = size1;
                    tbc_regions.DrawItem += Tbc_regions_DrawItem;

                    foreach (CartoonRegion region in die.regions)
                    {
                        TabPage tbp_region = new TabPage(region.RegionName);
                        FormRegionJudgeParamSet formRegionJudgeParamSet = new FormRegionJudgeParamSet(region, Config);
                        formRegionJudgeParamSet.A_InspectMethUpdate += InspectMethUpdate;
                        A_SaveJudgeParam += formRegionJudgeParamSet.SaveParam;
                        formRegionJudgeParamSet.Dock = DockStyle.Fill;
                        tbp_region.Controls.Add(formRegionJudgeParamSet);
                        tbc_regions.TabPages.Add(tbp_region);
                    }
                    tbp_die.Controls.Add(tbc_regions);

                    tbc_die.TabPages.Add(tbp_die);
                    tbp_dieType.Controls.Add(tbc_die);
                }

                tbc_DieType.TabPages.Add(tbp_dieType);
            }
        
        }
        public void InspectMethUpdate(CartoonRegion region, InspectMeths.ICOTInspectMeth iMeth)
        {
            if (globalDie != null && globalDieType != null)
            {
                string methName = iMeth.GetBaseParam().MethName;
                if (DialogResult.Yes == MessageBox.Show("是否将当前晶粒:" + globalDie.DieName + "_区域:" + region.RegionName + "_方法:" + methName + "设置同步至其他晶粒区域中", "tips", MessageBoxButtons.YesNo))
                {
                    foreach (VisionInspectDie die in globalDieType.Dies)
                    {
                        CartoonRegion regionNew = die.regions.Find(s => s.RegionName == region.RegionName);
                        if (regionNew != null)
                        {
                            InspectMeths.ICOTInspectMeth Meth = regionNew.InspectMeths.Find(s => s.GetBaseParam().MethName == methName);
                            if (Meth != null)
                            {
                                Meth.SetJudgeParam(iMeth);
                            }
                        }
                    }
                    globalDieType.SaveParam();
                    MessageBox.Show("设置成功");
                }
            }
        }
        private void Tbc_die_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (sender is TabControl)
            {
                TabControl tbc = sender as TabControl;
                if (tbc.SelectedIndex!=-1)
                {
                    globalDie = globalDieType.Dies[tbc.SelectedIndex];
                }
            }
        }

        private void Tbc_DieType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tbc_DieType.SelectedIndex!=-1&&InspectItem!=null)
            {
                globalDieType = InspectItem.dieTypes[tbc_DieType.SelectedIndex];
                globalDie = globalDieType.Dies[0];
            }
        }



        private void Tbc_regions_DrawItem(object sender, DrawItemEventArgs e)
        {

            TabControl tabControl = sender as TabControl;
            TabPage tbp_die = (TabPage)tabControl.Parent;
            TabControl tbc_die = (TabControl)tbp_die.Parent;
            TabPage tbp_dieTye = (TabPage)tbc_die.Parent;

            VisionInspectDieType dieType = InspectItem.GetInspectDieType(tbp_dieTye.Text);
            if (dieType!=null)
            {
                VisionInspectDie die = dieType.GetDie(tbp_die.Text);
                if (die!=null)
                {
                    for (int i = 0; i < tabControl.TabPages.Count; i++)
                    {
                        CartoonRegion inspectRegion = die.GetRegionItem(tabControl.TabPages[i].Text);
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
            }
        }

        private void tbc_region_DrawItem(object sender, DrawItemEventArgs e)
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

        private void btn_saveParam_Click(object sender, EventArgs e)
        {
            try
            {
                A_SaveJudgeParam();
                InspectItem.SaveParam();
                MessageBox.Show("保存成功");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void FormJudgeParamSet_FormClosing(object sender, FormClosingEventArgs e)
        {
            //if (eUpdateInspectItem != null)
            //{
            //    eUpdateInspectItem(InspectItem);
            //}
        }

        private void FormJudgeParamSet_Load(object sender, EventArgs e)
        {
            tbc_DieType.SelectedIndex = -1;
            tbc_DieType.SelectedIndex = 0;
        }

       
    }
}
