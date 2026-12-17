using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using HalconDotNet;

namespace InspectionSystem.UI
{
    public partial class FormEdgeSizeMethParam : UserControl
    {
        public FormEdgeSizeMethParam(InspectMeths.Meth_EdgeSize meth_EdgeSize, VisionInspectPlat plat, VisionInspectItem inspectItem,VisionInspectDie inspectDie)
        {
            InitializeComponent();
            InspectItem = inspectItem;
            InspectPlat = plat;
            Meth_EdgeSize = meth_EdgeSize;
            InspectDie = inspectDie;
            SetParam();
        }
        VisionInspectItem InspectItem;
        VisionInspectPlat InspectPlat;
        VisionInspectDie InspectDie;
        InspectMeths.Meth_EdgeSize Meth_EdgeSize;

        /// <summary>
        /// 参数设置
        /// </summary>
        private void SetParam()
        {
            ckb_useMeth.Checked = (Meth_EdgeSize.inspectParam.FuctionMode & 0x01) != 0 ? true : false;

            FormThresholdParam formThresholdParam = new FormThresholdParam(Meth_EdgeSize.thresholdParams);
            formThresholdParam.Dock = DockStyle.Fill;
            formThresholdParam.Show();
            gbx_thresholdParams.Controls.Add(formThresholdParam);
            ppgt_param.SelectedObject = Meth_EdgeSize.inspectParam;


            hWindow_Final2.DispObj(Meth_EdgeSize.inspectParam.ClipRegion);

            lbx_inspectItem.Items.Clear();
            foreach (InspectMeths.EdgeSizeInspectItem item in Meth_EdgeSize.inspectParam.EdgeSizeInspectItems)
            {
                lbx_inspectItem.Items.Add(item.Name);
            }
        }

        private void btn_setDIffRegion_Click(object sender, EventArgs e)
        {
            FormCartRegionManager formRegionManager = new FormCartRegionManager(Meth_EdgeSize.inspectParam.ClipRegion,InspectPlat, InspectItem, InspectDie);
            formRegionManager.ShowDialog();
            if (formRegionManager.DialogResult==DialogResult.Cancel)
            {
                if (DialogResult.Yes == MessageBox.Show("是否更新编辑区域？？", "提示", MessageBoxButtons.YesNo))
                {
                    Meth_EdgeSize.inspectParam.ClipRegion.Dispose();
                    Meth_EdgeSize.inspectParam.ClipRegion = formRegionManager.GetManagerRegion();
                    MessageBox.Show("编辑区域已更新");
                    hWindow_Final2.DispObj(Meth_EdgeSize.inspectParam.ClipRegion);
                }
            }
        }
        /// <summary>
        /// 参数保存
        /// </summary>
        public void SaveParam()
        {
            Meth_EdgeSize.inspectParam.FuctionMode = ckb_useMeth.Checked ? Meth_EdgeSize.inspectParam.FuctionMode | (0x01) : Meth_EdgeSize.inspectParam.FuctionMode & (0xFE);
            if (!Meth_EdgeSize.inspectParam.ClipRegion.IsInitialized())
            {
                HOperatorSet.GenEmptyObj(out Meth_EdgeSize.inspectParam.ClipRegion);
            }
            HOperatorSet.WriteRegion(Meth_EdgeSize.inspectParam.ClipRegion, Meth_EdgeSize.ClipRegionFilePath);

            foreach (var item in Meth_EdgeSize.inspectParam.EdgeSizeInspectItems)
            {
                if (!System.IO.Directory.Exists(Meth_EdgeSize.MethFileDir + "\\" + item.Name + "\\"))
                {
                    System.IO.Directory.CreateDirectory(Meth_EdgeSize.MethFileDir + "\\" + item.Name + "\\");
                }
                if (!item.InspectRegion1.IsInitialized())
                {
                    HOperatorSet.GenEmptyObj(out item.InspectRegion1);
                }
                HOperatorSet.WriteRegion(item.InspectRegion1, Meth_EdgeSize.MethFileDir + "\\" + item.Name + "\\InspectRegion1.hobj");
                if (!item.InspectRegion2.IsInitialized())
                {
                    HOperatorSet.GenEmptyObj(out item.InspectRegion2);
                }
                HOperatorSet.WriteRegion(item.InspectRegion2, Meth_EdgeSize.MethFileDir + "\\" + item.Name + "\\InspectRegion2.hobj");
            }

        }
    

        private void btn_add_Click(object sender, EventArgs e)
        {
            if (Meth_EdgeSize.inspectParam.EdgeSizeInspectItems.Find(s => s.ItemColor == btn_selectColor.BackColor) == null)
            {
                InspectMeths.EdgeSizeInspectItem measureItem = new InspectMeths.EdgeSizeInspectItem("第" + Meth_EdgeSize.inspectParam.EdgeSizeInspectItems.Count + 1 + "项", btn_selectColor.BackColor, Meth_EdgeSize.MethFileDir);
                Meth_EdgeSize.inspectParam.EdgeSizeInspectItems.Add(measureItem);
                lbx_inspectItem.Items.Add(measureItem.Name);

            }
            else
            {
                MessageBox.Show("存在相同颜色的量测对象");
            }
        }

        private void lbx_inspectItem_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index!=-1)
            {
                InspectMeths.EdgeSizeInspectItem item = Meth_EdgeSize.inspectParam.EdgeSizeInspectItems.Find(s => s.Name.Equals(lbx_inspectItem.Items[e.Index].ToString()));
                if (item != null)
                {
                    e.DrawBackground();
                    e.DrawFocusRectangle();
                    e.Graphics.FillRectangle(new SolidBrush(item.ItemColor), e.Bounds);//绘制背景
                    e.Graphics.DrawString(item.Name, e.Font, new SolidBrush(e.ForeColor), e.Bounds);//绘制文字
                }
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

        private void btn_del_Click(object sender, EventArgs e)
        {
            if (lbx_inspectItem.SelectedIndex != -1)
            {
                InspectMeths.EdgeSizeInspectItem Item = Meth_EdgeSize.inspectParam.EdgeSizeInspectItems.Find(s => s.Name.Equals(lbx_inspectItem.SelectedItem.ToString()));
                lbx_inspectItem.Items.Remove(Item.Name);
                Meth_EdgeSize.inspectParam.EdgeSizeInspectItems.Remove(Item);

            }
            else
            {
                MessageBox.Show("未选中项");
            }
        }

        private void btn_modiRegion_Click(object sender, EventArgs e)
        {
            if (lbx_inspectItem.SelectedIndex != -1)
            {
                InspectMeths.EdgeSizeInspectItem measureItem = Meth_EdgeSize.inspectParam.EdgeSizeInspectItems.Find(s => s.Name.Equals(lbx_inspectItem.SelectedItem.ToString()));

                FormCartRegionManager formRegionManager = new FormCartRegionManager(measureItem.InspectRegion1,InspectPlat, InspectItem,InspectDie);
                formRegionManager.ShowDialog();
                if (formRegionManager.DialogResult == DialogResult.Cancel)
                {
                    if (DialogResult.Yes == MessageBox.Show("是否更新编辑区域？？", "提示", MessageBoxButtons.YesNo))
                    {
                        measureItem.InspectRegion1.Dispose();
                        measureItem.InspectRegion1 = formRegionManager.GetManagerRegion();
                        MessageBox.Show(measureItem.Name + "_编辑区域已更新");
                        hWindow_Final1.DispObj(measureItem.InspectRegion1);
                    }
                }
            }
            else
            {
                MessageBox.Show("未选中项");
            }
        }

        private void btn_modifyDiffRegion_Click(object sender, EventArgs e)
        {
            FormCartRegionManager formRegionManager = new FormCartRegionManager(Meth_EdgeSize.inspectParam.ClipRegion,InspectPlat, InspectItem, InspectDie);
            formRegionManager.ShowDialog();
            if (formRegionManager.DialogResult == DialogResult.Cancel)
            {
                if (DialogResult.Yes == MessageBox.Show("是否更新编辑区域？？", "提示", MessageBoxButtons.YesNo))
                {
                    Meth_EdgeSize.inspectParam.ClipRegion.Dispose();
                    Meth_EdgeSize.inspectParam.ClipRegion = formRegionManager.GetManagerRegion();
                    MessageBox.Show("编辑区域已更新");
                }
            }
        }

        private void lbx_inspectItem_Click(object sender, EventArgs e)
        {
            if (lbx_inspectItem.SelectedIndex != -1)
            {
                InspectMeths.EdgeSizeInspectItem measureItem = Meth_EdgeSize.inspectParam.EdgeSizeInspectItems.Find(s => s.Name.Equals(lbx_inspectItem.SelectedItem.ToString()));
                hWindow_Final1.DispObj(measureItem.InspectRegion1);
            }
        }

        private void btn_modiRegion2_Click(object sender, EventArgs e)
        {
            if (lbx_inspectItem.SelectedIndex != -1)
            {
                InspectMeths.EdgeSizeInspectItem measureItem = Meth_EdgeSize.inspectParam.EdgeSizeInspectItems.Find(s => s.Name.Equals(lbx_inspectItem.SelectedItem.ToString()));

                FormCartRegionManager formRegionManager = new FormCartRegionManager(measureItem.InspectRegion2,InspectPlat, InspectItem, InspectDie);
                formRegionManager.ShowDialog();
                if (formRegionManager.DialogResult == DialogResult.Cancel)
                {
                    if (DialogResult.Yes == MessageBox.Show("是否更新编辑区域？？", "提示", MessageBoxButtons.YesNo))
                    {
                        measureItem.InspectRegion2.Dispose();
                        measureItem.InspectRegion2 = formRegionManager.GetManagerRegion();
                        MessageBox.Show(measureItem.Name + "_编辑区域已更新");
                        hWindow_Final1.DispObj(measureItem.InspectRegion2);
                    }
                }
            }
            else
            {
                MessageBox.Show("未选中项");
            }
        }
    }
}
