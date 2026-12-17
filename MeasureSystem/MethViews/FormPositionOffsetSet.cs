using HalconDotNet;
using InspectionSystem.MatchMeths;
using MeasureSystem.Meths;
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

namespace MeasureSystem.MethViews
{
    public partial class FormPositionOffsetSet : Form,IMethForm
    {
        public FormPositionOffsetSet()
        {
            InitializeComponent();
        }
        public FormPositionOffsetSet(MatchItem matchItem, IMeasureMeth meth)
        {
            InitializeComponent();
            this._Meth = meth;
            this.TopLevel = false;
            _MatchItem = matchItem;
            if (meth.GetInspectParam() is Meth_PositionOffsetInspectParam)
            {
                this._InspectParam = meth.GetInspectParam() as Meth_PositionOffsetInspectParam;
            }
            Init();
        }

        MatchItem _MatchItem;
        IMeasureMeth _Meth;
        Meth_PositionOffsetInspectParam _InspectParam = new Meth_PositionOffsetInspectParam();

        HObject MatchImg;

        PositionOffsetFitlineItem _CurPositionOffsetFitlineItem;
        PositionOffsetJudgeItem _CurPositionOffsetJudgeItem;

        public string DisplayName => _Meth == null ? "未设置对象" : _Meth.GetBaseParam().MethName + "||" + _Meth.GetBaseParam().MethType;

        private void Init()
        {
            cbx_use.Checked = _InspectParam.bisOpenInsp;
            HOperatorSet.GenEmptyObj(out MatchImg);
            if (File.Exists(_MatchItem.matchParamDir + "\\" + "MatchImage.bmp"))
            {
                MatchImg.Dispose();
                HOperatorSet.ReadImage(out MatchImg, _MatchItem.matchParamDir + "\\" + "MatchImage.bmp");

                hWindow_Final1.DispImage(MatchImg);
            }

            lbx_fitPointTypes.Items.Clear();
            foreach (var item in _InspectParam._JudgeItems)
            {
                lbx_fitPointTypes.Items.Add(item.Name);
            }
            ppgt_mainParam.SelectedObject = _InspectParam;
        }


        private void btn_drawObj1_Click(object sender, EventArgs e)
        {
            if (_CurPositionOffsetFitlineItem != null&&_CurPositionOffsetJudgeItem!=null)
            {

                hWindow_Final1.DrawModel = true;
                HOperatorSet.WriteString(hWindow_Final1.HalconWindow, "绘制要拟合线的位置");
                hWindow_Final1.Focus();

                HTuple measureCircleRow1, measureCircleCol1, measureCircleRow2, measureCircleCol2;
                HTuple CircleRows, CircleCols, rectangleDirect, measurePhi;
       
                DrawLineRake(MatchImg, hWindow_Final1.HalconWindow, _CurPositionOffsetJudgeItem.CailberNum, out measureCircleRow1, out measureCircleCol1, out measureCircleRow2,out measureCircleCol2,out measurePhi, out CircleRows, out CircleCols, out rectangleDirect);

                _CurPositionOffsetFitlineItem.rectangleRow1_one = measureCircleRow1;
                _CurPositionOffsetFitlineItem.rectangleColumn1_one = measureCircleCol1;
                _CurPositionOffsetFitlineItem.rectangleRow2_one = measureCircleRow2;
                _CurPositionOffsetFitlineItem.rectangleColumn2_one = measureCircleCol2;

                _CurPositionOffsetFitlineItem.measureItems_one.Clear();
                for (int i = 0; i < CircleRows.Length; i++)
                {
                    PositionOffsetFitlineItem.MeasureItem measureItem = new PositionOffsetFitlineItem.MeasureItem(i.ToString(), CircleRows[i], CircleCols[i], rectangleDirect[i]);
                    _CurPositionOffsetFitlineItem.measureItems_one.Add(measureItem);
                }
                hWindow_Final1.ClearROI();
                HObject measureRegion;
                _CurPositionOffsetFitlineItem.GetMeasureCircleArea(out measureRegion, _CurPositionOffsetJudgeItem.Length1, _CurPositionOffsetJudgeItem.Length2);
                hWindow_Final1.DispObj(measureRegion);
                _CurPositionOffsetFitlineItem.ShowDirect(hWindow_Final1.HalconWindow, 3);

                hWindow_Final1.DrawModel = false;
            }
            else
            {
                MessageBox.Show("未选择绘制对象");
            }
        }

        private void lbx_fitPointTypes_Click(object sender, EventArgs e)
        {
            if (lbx_fitPointTypes.SelectedIndex != -1)
            {
                _CurPositionOffsetJudgeItem = _InspectParam._JudgeItems.Find(s => s.Name.Equals(lbx_fitPointTypes.SelectedItem.ToString()));
                hWindow_Final1.ClearROI();
                HObject region = _CurPositionOffsetJudgeItem.GetFitLineArea();
                hWindow_Final1.DispObj(region);

                _CurPositionOffsetJudgeItem.ShowDirect(hWindow_Final1.HalconWindow,5);

                rbtn_item1.Checked = false;
                rbtn_item2.Checked = false;
                ppgt_JudgeItem .SelectedObject= _CurPositionOffsetJudgeItem;
                ppgt_param.SelectedObject = null;

            }
        }

        private void rbtn_obj1_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton btn = sender as RadioButton;
            if (btn.Checked)
            {
                hWindow_Final1.ClearROI();
                if (_CurPositionOffsetJudgeItem != null)
                {
                    if (btn.Text=="线宽对象1")
                    {
                        _CurPositionOffsetFitlineItem = _CurPositionOffsetJudgeItem._PositionOffsetFitlineItem1;

                        HObject region;

                        _CurPositionOffsetFitlineItem.GetMeasureCircleArea(out region, _CurPositionOffsetJudgeItem.Length1, _CurPositionOffsetJudgeItem.Length2);
                        hWindow_Final1.DispObj(region);
                        _CurPositionOffsetFitlineItem.ShowDirect(hWindow_Final1.HalconWindow, 3);
                        region.Dispose();

                
                      
                    }
                    else if (btn.Text == "线宽对象2")
                    {
                        _CurPositionOffsetFitlineItem = _CurPositionOffsetJudgeItem._PositionOffsetFitlineItem2;
                        HObject region;

                        _CurPositionOffsetFitlineItem.GetMeasureCircleArea(out region, _CurPositionOffsetJudgeItem.Length1, _CurPositionOffsetJudgeItem.Length2);
                        hWindow_Final1.DispObj(region);
                        _CurPositionOffsetFitlineItem.ShowDirect(hWindow_Final1.HalconWindow, 3);
                        region.Dispose();
                    }
               
                    ppgt_param.SelectedObject = _CurPositionOffsetFitlineItem;
                }
                else
                {
                    ppgt_param.SelectedObject = null;
                }
            }
        }

        public void DrawLineRake(HObject img, HTuple hv_WindowHandle, HTuple hv_Elements, out HTuple measureRow1, out HTuple measureCol1, out HTuple measureRow2, out HTuple measureCol2, out HTuple measurePhi, out HTuple hv_ROIRows, out HTuple hv_ROICols, out HTuple hv_ROIAngle)
        {
          
            measureRow1 = new HTuple();
            measureCol1 = new HTuple();
            measureRow2 = new HTuple();
            measureCol2 = new HTuple();
            measurePhi = new HTuple();

            measureRow1.Dispose(); measureCol1.Dispose(); measureRow2.Dispose(); measureCol2.Dispose();
            HOperatorSet.DrawLine(hv_WindowHandle, out measureRow1, out measureCol1, out measureRow2, out measureCol2);

            HObject lineArea;
            HOperatorSet.GenRegionLine(out lineArea, measureRow1, measureCol1, measureRow2, measureCol2);



            HObject linexld;
            HOperatorSet.GenContoursSkeletonXld(lineArea, out linexld, 1, "filter");
            measurePhi.Dispose();
            HOperatorSet.AngleLx(measureRow1, measureCol1, measureRow2, measureCol2, out measurePhi);

         

            HTuple itemPhi;
            HOperatorSet.TupleAdd(measurePhi, new HTuple(-90).TupleRad(), out itemPhi);
            HTuple hom2d;
            HOperatorSet.HomMat2dIdentity(out hom2d);
            HOperatorSet.HomMat2dRotateLocal(hom2d, itemPhi, out hom2d);
            HTuple hv_RowXLD, hv_ColXLD;
            HOperatorSet.GetContourXld(linexld, out hv_RowXLD, out hv_ColXLD);
            
            HTuple hv_Length2;
            HOperatorSet.LengthXld(linexld, out hv_Length2);

            HTuple selectIndex = new HTuple();
            HTuple hv_RowE = new HTuple(), hv_ColE = new HTuple();
            HTuple hv_ATan = new HTuple();

            hv_ROIAngle = new HTuple();
            hv_ROICols = new HTuple();
            hv_ROIRows = new HTuple();
            for (int i = 0; i < hv_Elements; i++)
            {
                selectIndex.Dispose();
                HOperatorSet.TupleInt(((1.0 * hv_Length2) / hv_Elements) * i, out selectIndex);

                hv_RowE.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_RowE = hv_RowXLD.TupleSelect(selectIndex);
                }

                hv_ColE.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_ColE = hv_ColXLD.TupleSelect(selectIndex);
                }
              
                HTuple tranRow, tranCol, tranAngle;
                HOperatorSet.TupleConcat(hv_ROIRows, hv_RowE, out tranRow);
                hv_ROIRows.Dispose();
                hv_ROIRows = tranRow;

                HOperatorSet.TupleConcat(hv_ROICols, hv_ColE, out tranCol);
                hv_ROICols.Dispose();
                hv_ROICols = tranCol;

                HOperatorSet.TupleConcat(hv_ROIAngle, itemPhi, out tranAngle);
                hv_ROIAngle.Dispose();
                hv_ROIAngle = tranAngle;
            }
        }



        private void btn_draw2_Click(object sender, EventArgs e)
        {
            if (_CurPositionOffsetFitlineItem != null && _CurPositionOffsetJudgeItem != null)
            {

                hWindow_Final1.DrawModel = true;
                HOperatorSet.WriteString(hWindow_Final1.HalconWindow, "绘制要拟合线的位置");
                hWindow_Final1.Focus();

                HTuple measureCircleRow1, measureCircleCol1, measureCircleRow2, measureCircleCol2;
                HTuple CircleRows, CircleCols, rectangleDirect, measurePhi;

                DrawLineRake(MatchImg, hWindow_Final1.HalconWindow, _CurPositionOffsetJudgeItem.CailberNum, out measureCircleRow1, out measureCircleCol1, out measureCircleRow2, out measureCircleCol2,out measurePhi, out CircleRows, out CircleCols, out rectangleDirect);

                _CurPositionOffsetFitlineItem.rectangleRow1_two = measureCircleRow1;
                _CurPositionOffsetFitlineItem.rectangleColumn1_two = measureCircleCol1;
                _CurPositionOffsetFitlineItem.rectangleRow2_two = measureCircleRow2;
                _CurPositionOffsetFitlineItem.rectangleColumn2_two = measureCircleCol2;

                _CurPositionOffsetFitlineItem.measureItems_two.Clear();
                for (int i = 0; i < CircleRows.Length; i++)
                {
                    PositionOffsetFitlineItem.MeasureItem measureItem = new PositionOffsetFitlineItem.MeasureItem(i.ToString(), CircleRows[i], CircleCols[i], rectangleDirect[i]);
                    _CurPositionOffsetFitlineItem.measureItems_two.Add(measureItem);
                }
                hWindow_Final1.ClearROI();
                HObject measureRegion;
                _CurPositionOffsetFitlineItem.GetMeasureCircleArea(out measureRegion, _CurPositionOffsetJudgeItem.Length1, _CurPositionOffsetJudgeItem.Length2);
                hWindow_Final1.DispObj(measureRegion);
                _CurPositionOffsetFitlineItem.ShowDirect(hWindow_Final1.HalconWindow, 13);

                hWindow_Final1.DrawModel = false;
            }
            else
            {
                MessageBox.Show("未选择绘制对象");
            }
        }

     

        private void btn_add_Click(object sender, EventArgs e)
        {
            string name = txt_judgeItemName.Text.Trim();
            Color color = btn_selectColor.BackColor;
            if (txt_judgeItemName.Text.Trim()!=null)
            {
                if (_InspectParam._JudgeItems.FirstOrDefault(s => s.Name.Equals(name))!=null)
                {
                    MessageBox.Show("已存在相同名称");
                    return;
                }
            }
            _InspectParam._JudgeItems.Add(new PositionOffsetJudgeItem(name, color));
            lbx_fitPointTypes.Items.Add(name);


        }

        private void lbx_fitPointTypes_DrawItem(object sender, DrawItemEventArgs e)
        {
            PositionOffsetJudgeItem item = _InspectParam._JudgeItems.Find(s => s.Name.Equals(lbx_fitPointTypes.Items[e.Index].ToString()));
            if (item != null)
            {
                e.DrawBackground();
                e.DrawFocusRectangle();
                e.Graphics.FillRectangle(new SolidBrush(item.ItemColor), e.Bounds);//绘制背景
                e.Graphics.DrawString(item.Name, e.Font, new SolidBrush(e.ForeColor), e.Bounds);//绘制文字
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
            if (lbx_fitPointTypes.SelectedIndex != -1)
            {
                PositionOffsetJudgeItem measureItem = _InspectParam._JudgeItems.Find(s => s.Name.Equals(lbx_fitPointTypes.SelectedItem.ToString()));
                lbx_fitPointTypes.Items.Remove(measureItem.Name);
                _InspectParam._JudgeItems.Remove(measureItem);
            }
            else
            {
                MessageBox.Show("未选中量测项");
            }
        }

      

        public void SaveParam()
        {
            _InspectParam.bisOpenInsp = cbx_use.Checked;
        }
        public override string ToString()
        {
            return _Meth.GetBaseParam().MethName + "||" + _Meth.GetBaseParam().MethType;
        }
    }
}
