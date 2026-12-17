using HalconDotNet;
using InspectionSystem.InspectMeths;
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
using ViewWindow;

namespace MeasureSystem.MethViews
{
    public partial class FormLineToLineDist : Form,IMethForm
    {
        public FormLineToLineDist(MatchItem matchItem, IMeasureMeth meth)
        {
            InitializeComponent();
            this._MatchItem = matchItem;
            this.Meth = meth;
            this.TopLevel = false;
            if (meth.GetInspectParam() is LineToLineDisInspectParam)
            {
                this.InspectParam = meth.GetInspectParam() as LineToLineDisInspectParam;
            }
        
            Init();
        }

        LineToLineDisInspectParam InspectParam;
        MatchItem _MatchItem;
        HObject MatchImg;
        IMeasureMeth Meth;

        public string DisplayName => Meth.GetBaseParam().MethName + "||" + Meth.GetBaseParam().MethType;

        private void Init()
        {
            cbx_use.Checked = InspectParam.bisOpenInsp;

            HOperatorSet.GenEmptyObj(out MatchImg);
            if (File.Exists(_MatchItem.matchParamDir + "\\" + "OriMatchImage.bmp"))
            {
                MatchImg.Dispose();
                HOperatorSet.ReadImage(out MatchImg, _MatchItem.matchParamDir + "\\" + "OriMatchImage.bmp");
                hWindow_Final1.DispImage(MatchImg);
            }
           
            ppgt_mainParam.SelectedObject = InspectParam;
            ppgt_MeasureLineModel1.SelectedObject = InspectParam._MeasureItem1;
            ppgt_measureLineModel2.SelectedObject = InspectParam._MeasureItem2;

            hWindow_Final1.ClearROI();
            HObject contour1, measureRegion1, measurePointRegion1;
            if (InspectParam._MeasureItem1.GetMeasureModelMes(MatchImg, out contour1, out measureRegion1, out measurePointRegion1, out string mes))
            {
                hWindow_Final1.DispObj(contour1, Color.Green);
                hWindow_Final1.DispObj(measureRegion1, Color.Red);
                hWindow_Final1.DispObj(measurePointRegion1, Color.Blue);

            }
            HObject contour2, measureRegion2, measurePointRegion2;
            if (InspectParam._MeasureItem2.GetMeasureModelMes(MatchImg, out contour2, out measureRegion2, out measurePointRegion2, out string mes1))
            {
                hWindow_Final1.DispObj(contour2, Color.Green);
                hWindow_Final1.DispObj(measureRegion2, Color.Red);
                hWindow_Final1.DispObj(measurePointRegion2, Color.Blue);
            }

          
           
        }

        private void btn_setRegion_Click(object sender, EventArgs e)
        {
            if (tbc_lineModels.SelectedIndex!=-1)
            {
                Models.LineMeasureModel lineMeasureModel;
                if (tbc_lineModels.SelectedIndex == 0)
                {
                    lineMeasureModel = InspectParam._MeasureItem1;
                }
                else
                {
                    lineMeasureModel = InspectParam._MeasureItem2;
                }
                hWindow_Final1.DrawModel = true;
                hWindow_Final1.Focus();
                HOperatorSet.WriteString(hWindow_Final1.HalconWindow, "请绘制线宽位置,按右键停止");
                HTuple row1, col1, row2, col2;
                HOperatorSet.DrawLine(hWindow_Final1.HalconWindow, out row1, out col1, out row2, out col2);

                lineMeasureModel.LineBeginRow = row1;
                lineMeasureModel.LineBeginCol = col1;
                lineMeasureModel.LineEndRow = row2;
                lineMeasureModel.LineEndCol = col2;
                lineMeasureModel.MeasureModelShape.Dispose();
                HOperatorSet.GenRegionLine (out lineMeasureModel.MeasureModelShape, row1, col1, row2, col2);
                hWindow_Final1.DispObj(lineMeasureModel.MeasureModelShape);
                hWindow_Final1.DrawModel = false;
            }
        }

        private void btn_shape_Click(object sender, EventArgs e)
        {
            hWindow_Final1.ClearROI();
            HObject contour1, measureRegion1, measurePointRegion1;
            if (!InspectParam._MeasureItem1.GetMeasureModelMes(MatchImg, out contour1, out measureRegion1, out measurePointRegion1, out string mes))
            {
                MessageBox.Show(mes);
            } 
            HObject contour2, measureRegion2, measurePointRegion2;
            if (!InspectParam._MeasureItem2.GetMeasureModelMes(MatchImg, out contour2, out measureRegion2, out measurePointRegion2,out string mes1))
            {
                MessageBox.Show(mes);
            }
            
            hWindow_Final1.DispObj(contour1,Color.Green);
            hWindow_Final1.DispObj(contour2, Color.Green);

            hWindow_Final1.DispObj(measureRegion1, Color.Red);
            hWindow_Final1.DispObj(measureRegion2, Color.Red);

            hWindow_Final1.DispObj(measurePointRegion1, Color.Blue);
            hWindow_Final1.DispObj(measurePointRegion2, Color.Blue);

            contour1.Dispose();
            measureRegion1.Dispose();
            measurePointRegion1.Dispose();
            contour2.Dispose();
            measureRegion2.Dispose();
            measurePointRegion2.Dispose();
        }

        public void SaveParam()
        {
            InspectParam.bisOpenInsp = cbx_use.Checked;
        }

        public override string ToString()
        {
            return Meth.GetBaseParam().MethName + "||" + Meth.GetBaseParam().MethType;
        }


      
    }
}
