using HalconDotNet;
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

namespace Measurement.Inspect.MethUI
{
    public partial class FormFitLineWidthParam : Form
    {
        public FormFitLineWidthParam()
        {
            InitializeComponent();
        }
        public FormFitLineWidthParam(CowInspectItem inspectItem, CowInspectMethInterface meth)
        {
            InitializeComponent();
            this._InspectItem = inspectItem;
            this._Meth = meth;
            this.TopLevel = false;
            if (meth.GetInspectParam() is Meth_FitLineWidthInspectParam)
            {
                this._InspectParam = meth.GetInspectParam() as Meth_FitLineWidthInspectParam;
            }
            Init();
        }

        CowInspectItem _InspectItem;
        CowInspectMethInterface _Meth;
        Meth_FitLineWidthInspectParam _InspectParam = new Meth_FitLineWidthInspectParam();

        HObject MatchImg;

   
     

        private void Init()
        {
            cbx_use.Checked = _InspectParam.bisOpenInsp;
            HOperatorSet.GenEmptyObj(out MatchImg);
            if (File.Exists(_InspectItem.matchMeth.matchParamDir + "\\" + "MatchImage.bmp"))
            {
                MatchImg.Dispose();
                HOperatorSet.ReadImage(out MatchImg, _InspectItem.matchMeth.matchParamDir + "\\" + "MatchImage.bmp");

                hWindow_Final1.DispImage(MatchImg);
            }

         
            ppgt_mainParam.SelectedObject = _InspectParam;
            ppgt_fitOne.SelectedObject = _InspectParam._FitLineWidth1;
            ppgt_fitTwo.SelectedObject = _InspectParam._FitLineWidth2;

            HObject region;
            _InspectParam._FitLineWidth1.GetMeasureCircleArea(out region, _InspectParam._FitLineWidth1.Length1, _InspectParam._FitLineWidth1.Length2);
            hWindow_Final1.DispObj(region);
            _InspectParam._FitLineWidth1.ShowDirect(hWindow_Final1.HalconWindow, 3);
      
            _InspectParam._FitLineWidth2.GetMeasureCircleArea(out region, _InspectParam._FitLineWidth2.Length1, _InspectParam._FitLineWidth2.Length2);
            hWindow_Final1.DispObj(region);
            _InspectParam._FitLineWidth1.ShowDirect(hWindow_Final1.HalconWindow, 3);
            region.Dispose();

        }


        private void btn_drawObj1_Click(object sender, EventArgs e)
        {
            if (_InspectParam._FitLineWidth1 != null&& _InspectParam ._FitLineWidth2!= null)
            {

                hWindow_Final1.DrawModel = true;
                HOperatorSet.WriteString(hWindow_Final1.HalconWindow, "绘制要拟合线的位置");
                hWindow_Final1.Focus();

                HTuple measureCircleRow1, measureCircleCol1, measureCircleRow2, measureCircleCol2;
                HTuple CircleRows, CircleCols, rectangleDirect, measurePhi;
       
                DrawLineRake(MatchImg, hWindow_Final1.HalconWindow, _InspectParam._FitLineWidth1.CailberNum, out measureCircleRow1, out measureCircleCol1, out measureCircleRow2,out measureCircleCol2,out measurePhi, out CircleRows, out CircleCols, out rectangleDirect);

                _InspectParam._FitLineWidth1.rectangleRow1 = measureCircleRow1;
                _InspectParam._FitLineWidth1.rectangleColumn1 = measureCircleCol1;
                _InspectParam._FitLineWidth1.rectangleRow2 = measureCircleRow2;
                _InspectParam._FitLineWidth1.rectangleColumn2 = measureCircleCol2;

                _InspectParam._FitLineWidth1.measureItems.Clear();
                for (int i = 0; i < CircleRows.Length; i++)
                {
                    Meth_FitLineWidthFitlineItem.MeasureItem measureItem = new Meth_FitLineWidthFitlineItem.MeasureItem(i.ToString(), CircleRows[i], CircleCols[i], rectangleDirect[i]);
                    _InspectParam._FitLineWidth1.measureItems.Add(measureItem);
                }
                hWindow_Final1.ClearROI();
                HObject measureRegion;
                _InspectParam._FitLineWidth1.GetMeasureCircleArea(out measureRegion, _InspectParam._FitLineWidth1.Length1, _InspectParam._FitLineWidth1.Length2);
                hWindow_Final1.DispObj(measureRegion);
                _InspectParam._FitLineWidth1.ShowDirect(hWindow_Final1.HalconWindow, 3);

                hWindow_Final1.DrawModel = false;
            }
            else
            {
                MessageBox.Show("未选择绘制对象");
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
            HOperatorSet.TupleAdd(measurePhi, new HTuple(90).TupleRad(), out itemPhi);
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
            if (_InspectParam._FitLineWidth2 != null && _InspectParam._FitLineWidth2 != null)
            {

                hWindow_Final1.DrawModel = true;
                HOperatorSet.WriteString(hWindow_Final1.HalconWindow, "绘制要拟合线的位置");
                hWindow_Final1.Focus();

                HTuple measureCircleRow1, measureCircleCol1, measureCircleRow2, measureCircleCol2;
                HTuple CircleRows, CircleCols, rectangleDirect, measurePhi;

                DrawLineRake(MatchImg, hWindow_Final1.HalconWindow, _InspectParam._FitLineWidth2.CailberNum, out measureCircleRow1, out measureCircleCol1, out measureCircleRow2, out measureCircleCol2,out measurePhi, out CircleRows, out CircleCols, out rectangleDirect);

                _InspectParam._FitLineWidth2.rectangleRow1 = measureCircleRow1;
                _InspectParam._FitLineWidth2.rectangleColumn1 = measureCircleCol1;
                _InspectParam._FitLineWidth2.rectangleRow2 = measureCircleRow2;
                _InspectParam._FitLineWidth2.rectangleColumn2 = measureCircleCol2;

                _InspectParam._FitLineWidth2.measureItems.Clear();
                for (int i = 0; i < CircleRows.Length; i++)
                {
                    Meth_FitLineWidthFitlineItem.MeasureItem measureItem = new Meth_FitLineWidthFitlineItem.MeasureItem(i.ToString(), CircleRows[i], CircleCols[i], rectangleDirect[i]);
                    _InspectParam._FitLineWidth2.measureItems.Add(measureItem);
                }
                hWindow_Final1.ClearROI();
                HObject measureRegion;
                _InspectParam._FitLineWidth2.GetMeasureCircleArea(out measureRegion, _InspectParam._FitLineWidth2.Length1, _InspectParam._FitLineWidth2.Length2);
                hWindow_Final1.DispObj(measureRegion);
                _InspectParam._FitLineWidth2.ShowDirect(hWindow_Final1.HalconWindow, 13);

                hWindow_Final1.DrawModel = false;
            }
            else
            {
                MessageBox.Show("未选择绘制对象");
            }
        }



        private void btn_saveParam_Click(object sender, EventArgs e)
        {
            try
            {
                _InspectParam.bisOpenInsp = cbx_use.Checked;
                _Meth.SaveParam();
            }
            catch (Exception ex)
            {
                MessageBox.Show("保存异常");
            }
            MessageBox.Show("保存成功");
        }

        private void ppgt_mainParam_Click(object sender, EventArgs e)
        {

        }

        private void cbx_use_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
