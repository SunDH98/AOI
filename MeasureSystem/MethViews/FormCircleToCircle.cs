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
using ViewWindow;

namespace MeasureSystem.MethViews
{
    public partial class FormCircleToCircle : Form,IMethForm
    {
        public FormCircleToCircle(MatchItem matchItem, IMeasureMeth meth)
        {
            InitializeComponent();
            this._MatchItem = matchItem;
            this.Meth = meth;
            this.TopLevel = false;
            if (meth.GetInspectParam() is CircularToCircularDisInspectParam)
            {
                this.InspectParam = meth.GetInspectParam() as CircularToCircularDisInspectParam;
            }
            Init();
        }
        CircularToCircularDisInspectParam InspectParam;
        MatchItem _MatchItem;
        HObject MatchImg;
        IMeasureMeth Meth;

        public string DisplayName => Meth == null ? "未设置对象" : Meth.GetBaseParam().MethName + "||" + Meth.GetBaseParam().MethType;

        private void Init()
        {
            cbx_use.Checked = InspectParam.isOpenInsp;

            HOperatorSet.GenEmptyObj(out MatchImg);
            if (File.Exists(_MatchItem.matchParamDir + "\\" + "OriMatchImage.bmp"))
            {
                MatchImg.Dispose();
                HOperatorSet.ReadImage(out MatchImg, _MatchItem.matchParamDir + "\\" + "OriMatchImage.bmp");
                hWindow_Final1.DispImage(MatchImg);
            }

            ppgt_mainParam.SelectedObject = InspectParam;
            ppgt_MeasureLineModel1.SelectedObject = InspectParam._CircleMeasureModel1;
            ppgt_measureLineModel2.SelectedObject = InspectParam._CircleMeasureModel2;
        }

        private void btn_setRegion_Click(object sender, EventArgs e)
        {
            if (tbc_lineModels.SelectedIndex != -1)
            {
                Models.CircleMeasureModel MeasureModel;
                if (tbc_lineModels.SelectedIndex == 0)
                {
                    MeasureModel = InspectParam._CircleMeasureModel1;
                }
                else
                {
                    MeasureModel = InspectParam._CircleMeasureModel2;
                }
                hWindow_Final1.DrawModel = true;
                hWindow_Final1.Focus();
                HOperatorSet.WriteString(hWindow_Final1.HalconWindow, "请绘制圆位置,按右键停止");
                HTuple row1, col1, radius;
                HOperatorSet.DrawCircle(hWindow_Final1.HalconWindow, out row1, out col1, out radius);

                MeasureModel.CenterRow = row1;
                MeasureModel.CenterCol = col1;
                MeasureModel.Radius = radius;

                MeasureModel.MeasureModelShape.Dispose();
                HOperatorSet.GenCircle(out MeasureModel.MeasureModelShape, row1, col1, radius);
                hWindow_Final1.DispObj(MeasureModel.MeasureModelShape);
                hWindow_Final1.DrawModel = false;
            }
        }

        private void btn_shape_Click(object sender, EventArgs e)
        {
            hWindow_Final1.ClearROI();
            HObject contour1, measureRegion1, measurePointRegion1;
            if (!InspectParam._CircleMeasureModel1.GetMeasureModelMes(MatchImg, out contour1, out measureRegion1, out measurePointRegion1, out string mes))
            {
                MessageBox.Show(mes);
            }
            HObject contour2, measureRegion2, measurePointRegion2;
            if (!InspectParam._CircleMeasureModel2.GetMeasureModelMes(MatchImg, out contour2, out measureRegion2, out measurePointRegion2, out mes))
            {
                MessageBox.Show(mes);
            }
            hWindow_Final1.DispObj(contour1, Color.Green);
            hWindow_Final1.DispObj(contour2, Color.Green);

            hWindow_Final1.DispObj(measureRegion1, Color.Red);
            hWindow_Final1.DispObj(measureRegion2, Color.Red);

            hWindow_Final1.DispObj(measurePointRegion1, Color.Blue);
            hWindow_Final1.DispObj(measurePointRegion2, Color.Blue);
        }
        public void SaveParam()
        {
            InspectParam.isOpenInsp = cbx_use.Checked;
        }
        public override string ToString()
        {
            return Meth.GetBaseParam().MethName + "||" + Meth.GetBaseParam().MethType;
        }
    }
}
