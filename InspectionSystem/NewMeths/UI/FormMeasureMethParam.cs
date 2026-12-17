using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HalconDotNet;
using System.IO;

namespace InspectionSystem.UI
{
    public partial class FormMeasureMethParam : UserControl
    {
        public FormMeasureMethParam()
        {
            InitializeComponent();
        }
        public FormMeasureMethParam(VisionInspectItem inspectItem, InspectMeths.InspectParam measureInspectParam,MatchMeths.MatchItem matchItem)
        {
            InitializeComponent();
            this.InspectItem = inspectItem;
            if (measureInspectParam is InspectMeths.MeasureInspectParam)
            {
                this.MeasureInspectParam = measureInspectParam as InspectMeths.MeasureInspectParam;
            }
            MatchItem = matchItem;
            Init();
        }
        HObject MatchImg;
        VisionInspectItem InspectItem;
        MatchMeths.MatchItem MatchItem;
        InspectMeths.MeasureInspectParam MeasureInspectParam;
        private void Init()
        {
            cbx_use.Checked = (MeasureInspectParam.FuctionMode & 0x01) != 0 ? true : false;

            HOperatorSet.GenEmptyObj(out MatchImg);
            if (File.Exists(MatchItem.matchParamDir + "\\" + "OriMatchImage.bmp"))
            {
                MatchImg.Dispose();
                HOperatorSet.ReadImage(out MatchImg, MatchItem.matchParamDir + "\\" + "OriMatchImage.bmp");
                hWindow_Final1.DispImage(MatchImg);
            }
            else
            {
                //MessageBox.Show("量测方法未找到定位图像");
               
            }

            foreach (InspectMeths.MeasureItem item in MeasureInspectParam.measureItems)
            {
                HOperatorSet.DispArrow(hWindow_Final1.HalconWindow, item.LineBeginRow, item.LineBeginCol, item.LineEndRow, item.LineEndCol, 1);
                HObject rectangleRegion;
                HOperatorSet.GenRectangle2(out rectangleRegion, item.LocaCenterRow, item.LocaCenterColumn, item.Phi, item.Length1, item.Length2);
                hWindow_Final1.DispObj(rectangleRegion, item.ItemColor);
            }

            lbx_measureItem.Items.Clear();
            foreach (InspectMeths.MeasureItem item in MeasureInspectParam.measureItems)
            {
                lbx_measureItem.Items.Add(item.Name);
            }

            ppgt_param.SelectedObject = MeasureInspectParam;
        }

        private void Lbx_measureItem_DrawItem(object sender, DrawItemEventArgs e)
        {
            InspectMeths.MeasureItem item = MeasureInspectParam.measureItems.Find(s=>s.Name.Equals(lbx_measureItem.Items[e.Index].ToString()));
            if (item != null)
            {
                e.DrawBackground();
                e.DrawFocusRectangle();
                e.Graphics.FillRectangle(new SolidBrush(item.ItemColor), e.Bounds);//绘制背景
                e.Graphics.DrawString(item.Name, e.Font, new SolidBrush(e.ForeColor), e.Bounds);//绘制文字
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

        private void Btn_add_Click(object sender, EventArgs e)
        {
            if (MeasureInspectParam.measureItems.Find(s => s.ItemColor == btn_selectColor.BackColor) == null)
            {
                InspectMeths.MeasureItem measureItem = new InspectMeths.MeasureItem("第" + MeasureInspectParam.measureItems.Count + 1 + "项", btn_selectColor.BackColor);
                hWindow_Final1.DrawModel = true;
                HOperatorSet.WriteString(hWindow_Final1.HalconWindow, "请绘制量测位置,按右键停止");
                hWindow_Final1.Focus();
                HTuple lineStartRow, lineStartCol, lineEndRow, lineEndCol;
                HOperatorSet.DrawLine(hWindow_Final1.HalconWindow, out lineStartRow, out lineStartCol, out lineEndRow, out lineEndCol);
                HObject lineRegion;
                HOperatorSet.GenRegionLine(out lineRegion, lineStartRow, lineStartCol, lineEndRow, lineEndCol);

                double lenth1 = Math.Sqrt(Math.Pow((lineEndRow - lineStartRow), 2) + Math.Pow((lineEndCol - lineStartCol), 2));

                HTuple centerRow, centerCol, Area;
                HOperatorSet.AreaCenter(lineRegion, out Area, out centerRow, out centerCol);

                double angleOfLine = Math.Atan2((lineEndCol - lineStartCol), (lineEndRow - lineStartRow)) * 180 / Math.PI-90;
                HTuple phi;
                HOperatorSet.TupleRad(angleOfLine, out phi);

                measureItem.LineBeginRow = lineStartRow;
                measureItem.LineBeginCol = lineStartCol;
                measureItem.LineEndRow = lineEndRow;
                measureItem.LineEndCol = lineEndCol;

                measureItem.LocaCenterRow = centerRow;
                measureItem.LocaCenterColumn = centerCol;
                measureItem.Phi = phi;
                measureItem.Length1 = lenth1/2;
                measureItem.Length2 = 3;


                measureItem.MeasureRectangle.Dispose();
                HOperatorSet.GenRectangle2(out measureItem.MeasureRectangle, measureItem.LocaCenterRow, measureItem.LocaCenterColumn, measureItem.Phi, measureItem.Length1, measureItem.Length2);


                MeasureInspectParam.measureItems.Add(measureItem);
                lbx_measureItem.Items.Add(measureItem.Name);

                lineStartRow.Dispose();
                lineStartCol.Dispose();
                lineEndRow.Dispose();
                lineEndCol.Dispose();
                lineRegion.Dispose();
                centerRow.Dispose();
                centerCol.Dispose();
                Area.Dispose();
                phi.Dispose();

                PaintMeasureArea();
                hWindow_Final1.DrawModel = false;
            }
            else
            {
                MessageBox.Show("存在相同颜色的量测对象");
            }
        }

        private void Btn_del_Click(object sender, EventArgs e)
        {
            if (lbx_measureItem.SelectedIndex != -1)
            {
                InspectMeths.MeasureItem measureItem = MeasureInspectParam.measureItems.Find(s => s.Name.Equals(lbx_measureItem.SelectedItem.ToString()));
                lbx_measureItem.Items.Remove(measureItem.Name);
                MeasureInspectParam.measureItems.Remove(measureItem);
                PaintMeasureArea();


            }
            else
            {
                MessageBox.Show("未选中量测项");
            }
        }

        private void PaintMeasureArea()
        {
            hWindow_Final1.ClearROI();
            foreach (InspectMeths.MeasureItem item in MeasureInspectParam.measureItems)
            {
                PaintMeasureArea(item);
            }
        }
        private void PaintMeasureArea(InspectMeths.MeasureItem item)
        {
            hWindow_Final1.ClearROI();
            HObject rectangleRegion;
            HOperatorSet.GenRectangle2(out rectangleRegion, item.LocaCenterRow, item.LocaCenterColumn, item.Phi, item.Length1, item.Length2);
            hWindow_Final1.DispObj(rectangleRegion, item.ItemColor);
            HOperatorSet.DispArrow(hWindow_Final1.HalconWindow, item.LineBeginRow, item.LineBeginCol, item.LineEndRow, item.LineEndCol, 1);
        }

        private void Btn_modiRegion_Click(object sender, EventArgs e)
        {
            if (lbx_measureItem.SelectedIndex != -1)
            {
                hWindow_Final1.DrawModel = true;
                hWindow_Final1.Focus();
                InspectMeths.MeasureItem measureItem = MeasureInspectParam.measureItems.Find(s => s.Name.Equals(lbx_measureItem.SelectedItem.ToString()));
                HOperatorSet.WriteString(hWindow_Final1.HalconWindow, "请绘制量测位置,按右键停止");
                HTuple lineStartRow, lineStartCol, lineEndRow, lineEndCol;
                HOperatorSet.DrawLine(hWindow_Final1.HalconWindow, out lineStartRow, out lineStartCol, out lineEndRow, out lineEndCol);
                HObject lineRegion;
                HOperatorSet.GenRegionLine(out lineRegion, lineStartRow, lineStartCol, lineEndRow, lineEndCol);
              
                double lenth1 = Math.Sqrt(Math.Pow((lineEndRow - lineStartRow), 2) + Math.Pow((lineEndCol - lineStartCol), 2));

                HTuple centerRow, centerCol, Area;
                HOperatorSet.AreaCenter(lineRegion, out Area, out centerRow, out centerCol);
                double angleOfLine = Math.Atan2((lineEndCol - lineStartCol), (lineEndRow - lineStartRow)) * 180 / Math.PI - 90;
                HTuple phi;
                HOperatorSet.TupleRad(angleOfLine, out phi);

                measureItem.LineBeginRow = lineStartRow;
                measureItem.LineBeginCol = lineStartCol;
                measureItem.LineEndRow = lineEndRow;
                measureItem.LineEndCol = lineEndCol;

                measureItem.LocaCenterRow = centerRow;
                measureItem.LocaCenterColumn = centerCol;
                measureItem.Length1 = lenth1 / 2;
                measureItem.Phi = phi;

                measureItem.MeasureRectangle.Dispose();
                HOperatorSet.GenRectangle2(out measureItem.MeasureRectangle, measureItem.LocaCenterRow, measureItem.LocaCenterColumn, measureItem.Phi, measureItem.Length1, measureItem.Length2);

                PaintMeasureArea();
                hWindow_Final1.DrawModel = false;
            }
            else
            {
                MessageBox.Show("未选中量测项");
            }
        }
        /// <summary>
        /// 参数保存
        /// </summary>
        public void SaveParam()
        {
            MeasureInspectParam.FuctionMode = cbx_use.Checked ? MeasureInspectParam.FuctionMode | (0x01) : MeasureInspectParam.FuctionMode & (0xFE);
        }

        private void Lbx_measureItem_Click(object sender, EventArgs e)
        {
            if (lbx_measureItem.SelectedIndex != -1)
            {
                InspectMeths.MeasureItem measureItem = MeasureInspectParam.measureItems.Find(s => s.Name.Equals(lbx_measureItem.SelectedItem.ToString()));
                PaintMeasureArea(measureItem);
            }
        }

        private void Btn_loadImg_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            if (DialogResult.OK == openFileDialog.ShowDialog())
            {
                string path = openFileDialog.FileName;
                MatchImg.Dispose();
                HOperatorSet.ReadImage(out MatchImg, path);
                hWindow_Final1.DispImage(MatchImg);

                foreach (InspectMeths.MeasureItem item in MeasureInspectParam.measureItems)
                {
                    HOperatorSet.DispArrow(hWindow_Final1.HalconWindow, item.LineBeginRow, item.LineBeginCol, item.LineEndRow, item.LineEndCol, 1);
                    HObject rectangleRegion;
                    HOperatorSet.GenRectangle2(out rectangleRegion, item.LocaCenterRow, item.LocaCenterColumn, item.Phi, item.Length1, item.Length2);
                    hWindow_Final1.DispObj(rectangleRegion, item.ItemColor);
                }
            }
        }
    }
}
