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
    public partial class FormCircularMeasure : Form,IMethForm
    {
        public FormCircularMeasure(MatchItem matchItem, IMeasureMeth meth)
        {
            InitializeComponent();
            this._MatchItem = matchItem;
            this.Meth = meth;
            this.TopLevel = false;
            if (meth.GetInspectParam() is CircularMeasureInspectParam)
            {
                this.InspectParam = meth.GetInspectParam() as CircularMeasureInspectParam;
            }
            Init();
        }

        CircularMeasureInspectParam InspectParam;
        MatchItem _MatchItem;
        HObject MatchImg;
        IMeasureMeth Meth;

        public string DisplayName => Meth == null ? "未设置对象" : Meth.GetBaseParam().MethName + "||" + Meth.GetBaseParam().MethType;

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
            ppgt_measureModelparam.SelectedObject = InspectParam.measureModel;

            HObject contour1, measureRegion1, measurePointRegion1;
            if (InspectParam.measureModel.GetMeasureModelMes(MatchImg, out contour1, out measureRegion1, out measurePointRegion1, out string mes))
            {
                hWindow_Final1.DispObj(contour1, Color.Green);
                hWindow_Final1.DispObj(measureRegion1, Color.Red);
                hWindow_Final1.DispObj(measurePointRegion1, Color.Blue);

            }
        }

        private void btn_setRegion_Click(object sender, EventArgs e)
        {

            hWindow_Final1.DrawModel = true;
            hWindow_Final1.Focus();
            HOperatorSet.WriteString(hWindow_Final1.HalconWindow, "请绘制量测位置,按右键停止");
            HTuple row, col, radius;
            HOperatorSet.DrawCircle(hWindow_Final1.HalconWindow, out row, out col, out radius);
            HObject circle;
            HOperatorSet.GenCircle(out circle, row, col, radius);

            InspectParam.measureModel.CenterRow = row;
            InspectParam.measureModel.CenterCol = col;
            InspectParam.measureModel.Radius = radius;

            InspectParam.measureModel.MeasureModelShape.Dispose();
            HOperatorSet.GenCircle(out InspectParam.measureModel.MeasureModelShape, row, col, radius);
            hWindow_Final1.DispObj(InspectParam.measureModel.MeasureModelShape);
            hWindow_Final1.DrawModel = false;

        }

        public void SaveParam()
        {
            InspectParam.bisOpenInsp = cbx_use.Checked;
        }

        public override string ToString()
        {
            return Meth.GetBaseParam().MethName + "||" + Meth.GetBaseParam().MethType;
        }

        private void btn_shape_Click(object sender, EventArgs e)
        {
            hWindow_Final1.ClearROI();
            HObject contour1, measureRegion1, measurePointRegion1;
            if (!InspectParam.measureModel.GetMeasureModelMes(MatchImg, out contour1, out measureRegion1, out measurePointRegion1, out string mes))
            {
                MessageBox.Show(mes);
            }
            hWindow_Final1.DispObj(contour1, Color.Green);
            hWindow_Final1.DispObj(measureRegion1, Color.Red);
            hWindow_Final1.DispObj(measurePointRegion1, Color.Blue);
            contour1.Dispose();
            measureRegion1.Dispose();
            measurePointRegion1.Dispose();
        }
    }
}
