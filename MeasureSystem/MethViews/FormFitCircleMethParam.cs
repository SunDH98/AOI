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
    public partial class FormFitCircleMethParam : Form,IMethForm
    {
        public FormFitCircleMethParam()
        {
            InitializeComponent();
        }

        public FormFitCircleMethParam(MatchItem matchItem, IMeasureMeth meth)
        {
            InitializeComponent();
            this._MatchItem = matchItem;
            this.Meth = meth;
            this.TopLevel = false;
            if (meth.GetInspectParam() is Meth_CircleDistancesInspectParam)
            {
                this.InspectParam = meth.GetInspectParam() as Meth_CircleDistancesInspectParam;
            }
            Init();
        }
        Meth_CircleDistancesInspectParam InspectParam;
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
            else
            {
                //MessageBox.Show("量测方法未找到定位图像");

            }

            string[] type = Enum.GetNames(typeof(FitPointItem.FitPointType));
            cbx_fitType.DataSource = type;

            lbx_fitPointTypes.Items.Clear();
            foreach (var item in InspectParam.fitPointItems)
            {
                lbx_fitPointTypes.Items.Add(item.Name);
            }
            ppgt_mainParam.SelectedObject = InspectParam;
        }

        private void Btn_add_Click(object sender, EventArgs e)
        {
            if (InspectParam.fitPointItems.Find(s => s.ItemColor == btn_selectColor.BackColor) == null)
            {
                if (true)//InspectParam.fitPointItems.Count<2)
                {
                    if (cbx_fitType.SelectedIndex != -1)
                    {
                        FitPointItem.FitPointType fitPointType = (FitPointItem.FitPointType)Enum.Parse(typeof(FitPointItem.FitPointType), cbx_fitType.SelectedItem.ToString());
                        FitPointItem fitPointItem = new FitPointItem("第" + InspectParam.fitPointItems.Count + "项", btn_selectColor.BackColor, fitPointType);

                        hWindow_Final1.DrawModel = true;
                        HOperatorSet.WriteString(hWindow_Final1.HalconWindow, "步骤1：请绘制抓点位置,按右键停止 步骤2：画出一个圆,点击右键确认  步骤3：远离圆心，画箭头确定边缘检测方向，点击右键确认");
                        hWindow_Final1.Focus();
                        switch (fitPointType)
                        {
                            case FitPointItem.FitPointType.圆:
                                HTuple measureCircleRow, measureCircleCol, measureCircleRadius;
                                HTuple CircleRows, CircleCols, rectangleDirect, Direct;
                                string direct = "";
                                //画矩形
                                DrawCircleSpoke(MatchImg, hWindow_Final1.HalconWindow, fitPointItem.CailberNum, out measureCircleRow, out measureCircleCol, out measureCircleRadius, out CircleRows, out CircleCols, out rectangleDirect, out direct);
                                fitPointItem.Direct = direct;
                                fitPointItem.MeasureCircleRow = measureCircleRow;
                                fitPointItem.MeasureCircleCol = measureCircleCol;
                                fitPointItem.MeasureCircleRadius = measureCircleRadius;
                                for (int i = 0; i < CircleRows.Length; i++)
                                {
                                    FitPointItem.MeasureItem measureItem = new FitPointItem.MeasureItem(i.ToString(), CircleRows[i], CircleCols[i], rectangleDirect[i]);
                                    fitPointItem.measureItems.Add(measureItem);
                                }
                                hWindow_Final1.ClearROI();
                                HObject measureRegion;
                                fitPointItem.GetMeasureCircleArea(out measureRegion);
                                hWindow_Final1.DispObj(measureRegion);
                                fitPointItem.ShowDirect(hWindow_Final1.HalconWindow);
                                InspectParam.fitPointItems.Add(fitPointItem);
                                lbx_fitPointTypes.Items.Add(fitPointItem.Name);
                                break;
                            default:
                                break;
                        }
                    }
                    hWindow_Final1.DrawModel = false;
                }
                else
                {
                    MessageBox.Show("拟圆项已达两个");
                }
            }
            else
            {
                MessageBox.Show("存在相同颜色的量测对象");
            }
        }

        /// <summary>
        /// 参数保存
        /// </summary>
        public void SaveParam()
        {
            InspectParam.bisOpenInsp = cbx_use.Checked;
        }
        /// <summary>
        /// 显示消息
        /// </summary>
        /// <param name="hv_WindowHandle"></param>
        /// <param name="hv_String"></param>
        /// <param name="hv_CoordSystem"></param>
        /// <param name="hv_Row"></param>
        /// <param name="hv_Column"></param>
        /// <param name="hv_Color"></param>
        /// <param name="hv_Box"></param>
        public void disp_message(HTuple hv_WindowHandle, HTuple hv_String, HTuple hv_CoordSystem,
            HTuple hv_Row, HTuple hv_Column, HTuple hv_Color, HTuple hv_Box)
        {



            // Local iconic variables 

            // Local control variables 

            HTuple hv_GenParamName = new HTuple(), hv_GenParamValue = new HTuple();
            HTuple hv_Color_COPY_INP_TMP = new HTuple(hv_Color);
            HTuple hv_Column_COPY_INP_TMP = new HTuple(hv_Column);
            HTuple hv_CoordSystem_COPY_INP_TMP = new HTuple(hv_CoordSystem);
            HTuple hv_Row_COPY_INP_TMP = new HTuple(hv_Row);

            // Initialize local and output iconic variables 
            try
            {
                //This procedure displays text in a graphics window.
                //
                //Input parameters:
                //WindowHandle: The WindowHandle of the graphics window, where
                //   the message should be displayed.
                //String: A tuple of strings containing the text messages to be displayed.
                //CoordSystem: If set to 'window', the text position is given
                //   with respect to the window coordinate system.
                //   If set to 'image', image coordinates are used.
                //   (This may be useful in zoomed images.)
                //Row: The row coordinate of the desired text position.
                //   You can pass a single value or a tuple of values.
                //   See the explanation below.
                //   Default: 12.
                //Column: The column coordinate of the desired text position.
                //   You can pass a single value or a tuple of values.
                //   See the explanation below.
                //   Default: 12.
                //Color: defines the color of the text as string.
                //   If set to [] or '' the currently set color is used.
                //   If a tuple of strings is passed, the colors are used cyclically
                //   for every text position defined by Row and Column,
                //   or every new text line in case of |Row| == |Column| == 1.
                //Box: A tuple controlling a possible box surrounding the text.
                //   Its entries:
                //   - Box[0]: Controls the box and its color. Possible values:
                //     -- 'true' (Default): An orange box is displayed.
                //     -- 'false': No box is displayed.
                //     -- color string: A box is displayed in the given color, e.g., 'white', '#FF00CC'.
                //   - Box[1] (Optional): Controls the shadow of the box. Possible values:
                //     -- 'true' (Default): A shadow is displayed in
                //               darker orange if Box[0] is not a color and in 'white' otherwise.
                //     -- 'false': No shadow is displayed.
                //     -- color string: A shadow is displayed in the given color, e.g., 'white', '#FF00CC'.
                //
                //It is possible to display multiple text strings in a single call.
                //In this case, some restrictions apply on the
                //parameters String, Row, and Column:
                //They can only have either 1 entry or n entries.
                //Behavior in the different cases:
                //   - Multiple text positions are specified, i.e.,
                //       - |Row| == n, |Column| == n
                //       - |Row| == n, |Column| == 1
                //       - |Row| == 1, |Column| == n
                //     In this case we distinguish:
                //       - |String| == n: Each element of String is displayed
                //                        at the corresponding position.
                //       - |String| == 1: String is displayed n times
                //                        at the corresponding positions.
                //   - Exactly one text position is specified,
                //      i.e., |Row| == |Column| == 1:
                //      Each element of String is display in a new textline.
                //
                //
                //Convert the parameters for disp_text.
                if ((int)((new HTuple(hv_Row_COPY_INP_TMP.TupleEqual(new HTuple()))).TupleOr(
                    new HTuple(hv_Column_COPY_INP_TMP.TupleEqual(new HTuple())))) != 0)
                {

                    hv_Color_COPY_INP_TMP.Dispose();
                    hv_Column_COPY_INP_TMP.Dispose();
                    hv_CoordSystem_COPY_INP_TMP.Dispose();
                    hv_Row_COPY_INP_TMP.Dispose();
                    hv_GenParamName.Dispose();
                    hv_GenParamValue.Dispose();

                    return;
                }
                if ((int)(new HTuple(hv_Row_COPY_INP_TMP.TupleEqual(-1))) != 0)
                {
                    hv_Row_COPY_INP_TMP.Dispose();
                    hv_Row_COPY_INP_TMP = 12;
                }
                if ((int)(new HTuple(hv_Column_COPY_INP_TMP.TupleEqual(-1))) != 0)
                {
                    hv_Column_COPY_INP_TMP.Dispose();
                    hv_Column_COPY_INP_TMP = 12;
                }
                //
                //Convert the parameter Box to generic parameters.
                hv_GenParamName.Dispose();
                hv_GenParamName = new HTuple();
                hv_GenParamValue.Dispose();
                hv_GenParamValue = new HTuple();
                if ((int)(new HTuple((new HTuple(hv_Box.TupleLength())).TupleGreater(0))) != 0)
                {
                    if ((int)(new HTuple(((hv_Box.TupleSelect(0))).TupleEqual("false"))) != 0)
                    {
                        //Display no box
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_GenParamName = hv_GenParamName.TupleConcat(
                                    "box");
                                hv_GenParamName.Dispose();
                                hv_GenParamName = ExpTmpLocalVar_GenParamName;
                            }
                        }
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_GenParamValue = hv_GenParamValue.TupleConcat(
                                    "false");
                                hv_GenParamValue.Dispose();
                                hv_GenParamValue = ExpTmpLocalVar_GenParamValue;
                            }
                        }
                    }
                    else if ((int)(new HTuple(((hv_Box.TupleSelect(0))).TupleNotEqual(
                        "true"))) != 0)
                    {
                        //Set a color other than the default.
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_GenParamName = hv_GenParamName.TupleConcat(
                                    "box_color");
                                hv_GenParamName.Dispose();
                                hv_GenParamName = ExpTmpLocalVar_GenParamName;
                            }
                        }
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_GenParamValue = hv_GenParamValue.TupleConcat(
                                    hv_Box.TupleSelect(0));
                                hv_GenParamValue.Dispose();
                                hv_GenParamValue = ExpTmpLocalVar_GenParamValue;
                            }
                        }
                    }
                }
                if ((int)(new HTuple((new HTuple(hv_Box.TupleLength())).TupleGreater(1))) != 0)
                {
                    if ((int)(new HTuple(((hv_Box.TupleSelect(1))).TupleEqual("false"))) != 0)
                    {
                        //Display no shadow.
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_GenParamName = hv_GenParamName.TupleConcat(
                                    "shadow");
                                hv_GenParamName.Dispose();
                                hv_GenParamName = ExpTmpLocalVar_GenParamName;
                            }
                        }
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_GenParamValue = hv_GenParamValue.TupleConcat(
                                    "false");
                                hv_GenParamValue.Dispose();
                                hv_GenParamValue = ExpTmpLocalVar_GenParamValue;
                            }
                        }
                    }
                    else if ((int)(new HTuple(((hv_Box.TupleSelect(1))).TupleNotEqual(
                        "true"))) != 0)
                    {
                        //Set a shadow color other than the default.
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_GenParamName = hv_GenParamName.TupleConcat(
                                    "shadow_color");
                                hv_GenParamName.Dispose();
                                hv_GenParamName = ExpTmpLocalVar_GenParamName;
                            }
                        }
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_GenParamValue = hv_GenParamValue.TupleConcat(
                                    hv_Box.TupleSelect(1));
                                hv_GenParamValue.Dispose();
                                hv_GenParamValue = ExpTmpLocalVar_GenParamValue;
                            }
                        }
                    }
                }
                //Restore default CoordSystem behavior.
                if ((int)(new HTuple(hv_CoordSystem_COPY_INP_TMP.TupleNotEqual("window"))) != 0)
                {
                    hv_CoordSystem_COPY_INP_TMP.Dispose();
                    hv_CoordSystem_COPY_INP_TMP = "image";
                }
                //
                if ((int)(new HTuple(hv_Color_COPY_INP_TMP.TupleEqual(""))) != 0)
                {
                    //disp_text does not accept an empty string for Color.
                    hv_Color_COPY_INP_TMP.Dispose();
                    hv_Color_COPY_INP_TMP = new HTuple();
                }
                //
                HOperatorSet.DispText(hv_WindowHandle, hv_String, hv_CoordSystem_COPY_INP_TMP,
                    hv_Row_COPY_INP_TMP, hv_Column_COPY_INP_TMP, hv_Color_COPY_INP_TMP, hv_GenParamName,
                    hv_GenParamValue);

                hv_Color_COPY_INP_TMP.Dispose();
                hv_Column_COPY_INP_TMP.Dispose();
                hv_CoordSystem_COPY_INP_TMP.Dispose();
                hv_Row_COPY_INP_TMP.Dispose();
                hv_GenParamName.Dispose();
                hv_GenParamValue.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {

                hv_Color_COPY_INP_TMP.Dispose();
                hv_Column_COPY_INP_TMP.Dispose();
                hv_CoordSystem_COPY_INP_TMP.Dispose();
                hv_Row_COPY_INP_TMP.Dispose();
                hv_GenParamName.Dispose();
                hv_GenParamValue.Dispose();

                throw HDevExpDefaultException;
            }
        }

        public void DrawCircleSpoke(HObject img, HTuple hv_WindowHandle, HTuple hv_Elements, out HTuple measureCircleRow, out HTuple measureCircleCol, out HTuple measureCircleRadius, out HTuple hv_ROIRows, out HTuple hv_ROICols, out HTuple hv_ROIAngle, out string direct)
        {
            //disp_message(hv_WindowHandle, new HTuple("1、画出一个圆,点击右键确认"), "window", 12, 12, "red", "false");

            measureCircleRow = new HTuple();
            measureCircleCol = new HTuple();
            measureCircleRadius = new HTuple();
            direct = "";
            HOperatorSet.DrawCircle(hv_WindowHandle, out measureCircleRow, out measureCircleCol, out measureCircleRadius);

            //disp_message(hv_WindowHandle, "2、远离圆心，画箭头确定边缘检测方向，点击右键确认", "window", 12, 12, "red", "false");

            HTuple hv_Row1, hv_Column1, hv_Row2, hv_Column2;
            HOperatorSet.DrawLine(hv_WindowHandle, out hv_Row1, out hv_Column1, out hv_Row2, out hv_Column2);
            //求圆心到检测方向直线起点的距离
            HTuple hv_DistanceStart;
            HOperatorSet.DistancePp(measureCircleRow, measureCircleCol, hv_Row1, hv_Column1, out hv_DistanceStart);
            //求圆心到检测方向直线终点的距离
            HTuple hv_DistanceEnd;
            HOperatorSet.DistancePp(measureCircleRow, measureCircleCol, hv_Row2, hv_Column2, out hv_DistanceEnd);

            HObject circle;
            HOperatorSet.GenCircle(out circle, measureCircleRow, measureCircleCol, measureCircleRadius);
            HObject tran;
            HOperatorSet.ErosionCircle(circle, out tran, 2.5);
            HObject diff;
            HOperatorSet.Difference(circle, tran, out diff);
            circle.Dispose();
            HOperatorSet.Skeleton(diff, out circle);
            HObject circleXLD;
            HOperatorSet.GenContoursSkeletonXld(circle, out circleXLD, 1, "filter");

            HTuple hv_RowXLD, hv_ColXLD;
            HOperatorSet.GetContourXld(circleXLD, out hv_RowXLD, out hv_ColXLD);

            HTuple hv_Length2;
            HOperatorSet.TupleLength(hv_ColXLD, out hv_Length2);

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


                //如果圆心到检测方向直线的起点的距离大于圆心到检测方向直线的终点的距离，搜索方向由圆外指向圆心
                //如果圆心到检测方向直线的起点的距离不大于圆心到检测方向直线的终点的距离，搜索方向由圆心指向圆外
                if ((int)(new HTuple(hv_DistanceStart.TupleGreater(hv_DistanceEnd))) != 0)
                {
                    //求卡尺工具的边缘搜索方向
                    //求圆心指向边缘的矢量的角度
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_ATan.Dispose();
                        HOperatorSet.TupleAtan2((-hv_RowE) + measureCircleRow, hv_ColE - measureCircleCol, out hv_ATan);
                    }
                    //角度反向
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple ExpTmpLocalVar_ATan = ((new HTuple(180)).TupleRad()) + hv_ATan;
                            hv_ATan.Dispose();
                            hv_ATan = ExpTmpLocalVar_ATan;

                        }
                    }
                    direct = "inner";
                }
                else
                {
                    //求卡尺工具的边缘搜索方向
                    //求圆心指向边缘的矢量的角度
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_ATan.Dispose();
                        HOperatorSet.TupleAtan2((-hv_RowE) + measureCircleRow, hv_ColE - measureCircleCol, out hv_ATan);
                    }
                    direct = "outer";
                }
                HTuple tranRow, tranCol, tranAngle;
                HOperatorSet.TupleConcat(hv_ROIRows, hv_RowE, out tranRow);
                hv_ROIRows.Dispose();
                hv_ROIRows = tranRow;

                HOperatorSet.TupleConcat(hv_ROICols, hv_ColE, out tranCol);
                hv_ROICols.Dispose();
                hv_ROICols = tranCol;

                HOperatorSet.TupleConcat(hv_ROIAngle, hv_ATan, out tranAngle);
                hv_ROIAngle.Dispose();
                hv_ROIAngle = tranAngle;

            }
        }

        private void Lbx_fitPointTypes_Click(object sender, EventArgs e)
        {
            if (lbx_fitPointTypes.SelectedIndex != -1)
            {
                FitPointItem measureItem = InspectParam.fitPointItems.Find(s => s.Name.Equals(lbx_fitPointTypes.SelectedItem.ToString()));
                hWindow_Final1.ClearROI();
                HObject region;
                measureItem.GetMeasureCircleArea(out region);
                hWindow_Final1.DispObj(region);
                measureItem.ShowDirect(hWindow_Final1.HalconWindow);
                ppgt_param.SelectedObject = measureItem;
            }
        }



        private void Lbx_fitPointTypes_DrawItem(object sender, DrawItemEventArgs e)
        {
            FitPointItem item = InspectParam.fitPointItems.Find(s => s.Name.Equals(lbx_fitPointTypes.Items[e.Index].ToString()));
            if (item != null)
            {
                e.DrawBackground();
                e.DrawFocusRectangle();
                e.Graphics.FillRectangle(new SolidBrush(item.ItemColor), e.Bounds);//绘制背景
                e.Graphics.DrawString(item.Name, e.Font, new SolidBrush(e.ForeColor), e.Bounds);//绘制文字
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


            }
        }

        private void Btn_del_Click(object sender, EventArgs e)
        {
            if (lbx_fitPointTypes.SelectedIndex != -1)
            {
                FitPointItem measureItem = InspectParam.fitPointItems.Find(s => s.Name.Equals(lbx_fitPointTypes.SelectedItem.ToString()));
                lbx_fitPointTypes.Items.Remove(measureItem.Name);
                InspectParam.fitPointItems.Remove(measureItem);
            }
            else
            {
                MessageBox.Show("未选中量测项");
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

        private void Btn_modiRegion_Click(object sender, EventArgs e)
        {
            if (lbx_fitPointTypes.SelectedIndex != -1)
            {
                FitPointItem fitPointItem = InspectParam.fitPointItems.Find(s => s.Name.Equals(lbx_fitPointTypes.SelectedItem.ToString()));
                if (fitPointItem != null)
                {
                    try
                    {
                        hWindow_Final1.DrawModel = true;
                        HOperatorSet.WriteString(hWindow_Final1.HalconWindow, "请绘制抓点位置,按右键停止");
                        hWindow_Final1.Focus();
                        switch (fitPointItem.fitPointType)
                        {
                            case FitPointItem.FitPointType.圆:
                                HTuple measureCircleRow, measureCircleCol, measureCircleRadius;
                                HTuple CircleRows, CircleCols, rectangleDirect, Direct;
                                string direct = "";
                                //画矩形
                                DrawCircleSpoke(MatchImg, hWindow_Final1.HalconWindow, fitPointItem.CailberNum, out measureCircleRow, out measureCircleCol, out measureCircleRadius, out CircleRows, out CircleCols, out rectangleDirect, out direct);
                                fitPointItem.Direct = direct;
                                fitPointItem.MeasureCircleRow = measureCircleRow;
                                fitPointItem.MeasureCircleCol = measureCircleCol;
                                fitPointItem.MeasureCircleRadius = measureCircleRadius;
                                foreach (var item in fitPointItem.measureItems)
                                {
                                    item.MeasureRectangle.Dispose();
                                }
                                fitPointItem.measureItems.Clear();
                                for (int i = 0; i < CircleRows.Length; i++)
                                {
                                    FitPointItem.MeasureItem measureItem = new FitPointItem.MeasureItem(i.ToString(), CircleRows[i], CircleCols[i], rectangleDirect[i]);
                                    fitPointItem.measureItems.Add(measureItem);
                                }
                                hWindow_Final1.ClearROI();
                                HObject measureRegion;
                                fitPointItem.GetMeasureCircleArea(out measureRegion);
                                hWindow_Final1.DispObj(measureRegion);
                                fitPointItem.ShowDirect(hWindow_Final1.HalconWindow);
                                break;
                            default:
                                break;
                        }
                        hWindow_Final1.DrawModel = false;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString());
                    }
                }
            }
            else
            {
                MessageBox.Show("未选择需修改项");
            }
        }

        private void Btn_saveParam_Click(object sender, EventArgs e)
        {
            try
            {
                InspectParam.bisOpenInsp = cbx_use.Checked;
                Meth.SaveParam();
            }
            catch (Exception ex)
            {
                MessageBox.Show("保存异常");
            }
            MessageBox.Show("保存成功");
        }

        private void btn_setSameParam_Click(object sender, EventArgs e)
        {
            if (lbx_fitPointTypes.SelectedIndex != -1)
            {
                FitPointItem fitPointItem = InspectParam.fitPointItems.Find(s => s.Name.Equals(lbx_fitPointTypes.SelectedItem.ToString()));
                if (fitPointItem != null)
                {
                    if (DialogResult.Yes == MessageBox.Show("是否将其他项通用参数值与" + fitPointItem.Name + "参数一致", "Tips", MessageBoxButtons.YesNo))
                    {
                        foreach (FitPointItem item in InspectParam.fitPointItems)
                        {
                            item.UseReShape = fitPointItem.UseReShape;
                            item.UseMaxRegion = fitPointItem.UseMaxRegion;
                            item.UseMask = fitPointItem.UseMask;
                            item.ThresMin = fitPointItem.ThresMin;
                            item.ThresMax = fitPointItem.ThresMax;
                            item.ThresholdValue = fitPointItem.ThresholdValue;
                            item.Sigma = fitPointItem.Sigma;
                            item.ShapeDila = fitPointItem.ShapeDila;
                            item.PointSelectIndex = fitPointItem.PointSelectIndex;
                            item.pointSelect = fitPointItem.pointSelect;
                            item.PaintGrayValue = fitPointItem.PaintGrayValue;
                            item.PaintGray = fitPointItem.PaintGray;
                            item.Length2 = fitPointItem.Length2;
                            item.Length1 = fitPointItem.Length1;
                            item.imageType = fitPointItem.imageType;
                            item.IgnorePoint = fitPointItem.IgnorePoint;
                            item.fitPointType = fitPointItem.fitPointType;
                            item.fitCircleMeth = fitPointItem.fitCircleMeth;
                            item.FillUpRegion = fitPointItem.FillUpRegion;
                            item.Direct = fitPointItem.Direct;
                            item.DilaSize = fitPointItem.DilaSize;
                            item.CopyImg = fitPointItem.CopyImg;
                            item.CircleTran = fitPointItem.CircleTran;
                            item.CailberNum = fitPointItem.CailberNum;
                            item.UseScale = fitPointItem.UseScale;
                            item.ScaleAdd = fitPointItem.ScaleAdd;
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("未选择目标项配置，无法统一通用参数");
            }
        }

        public override string ToString()
        {
            return Meth.GetBaseParam().MethName + "||" + Meth.GetBaseParam().MethType;
        }
    }
}
