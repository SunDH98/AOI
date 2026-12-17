using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HalconDotNet;
using System.Windows;

namespace Measurement
{
    class HalconWindowHelper
    {



        public void disp_arrow_region(HTuple hv_WindowHandle,HObject ho_Region,int size = 2)
        {
            HTuple hv_row, hv_col, hv_phi, hv_Len1, hv_Len2;
            HTuple hv_cos, hv_sin;
            HTuple hv_rowBegin, hv_rowEnd, hv_colBegin, hv_colEnd;
            

            HOperatorSet.SmallestRectangle2(ho_Region, out hv_row, out hv_col, out hv_phi, out hv_Len1, out hv_Len2);
            HOperatorSet.TupleCos(hv_phi, out hv_cos);
            HOperatorSet.TupleSin(hv_phi, out hv_sin);
            hv_rowBegin = hv_row + hv_Len1 * hv_sin;
            hv_rowEnd = hv_row - hv_Len1 * hv_sin;
            hv_colBegin = hv_col - hv_Len1 * hv_cos;
            hv_colEnd = hv_col + hv_Len1 * hv_cos;

            HOperatorSet.DispArrow(hv_WindowHandle, hv_rowBegin, hv_colBegin, hv_rowEnd, hv_colEnd, size);

        }
        /// <summary>
        /// 示例：disp_message (3600, 'Score = '+ Score[k], 'image', Row[k], Column[k], 'red', 'true')
        /// </summary>
        /// <param name="hv_WindowHandle"></param>
        /// <param name="hv_String"></param>
        /// <param name="hv_CoordSystem"></param>
        /// <param name="hv_Row"></param>
        /// <param name="hv_Column"></param>
        /// <param name="hv_Color"></param>
        /// <param name="hv_Box"></param>
        public void disp_message(HTuple hv_WindowHandle, HTuple hv_String, HTuple hv_CoordSystem, HTuple hv_Row, HTuple hv_Column, HTuple hv_Color, HTuple hv_Box)
        {

            HTuple hv_Red = null, hv_Green = null, hv_Blue = null;
            HTuple hv_Row1Part = null, hv_Column1Part = null, hv_Row2Part = null;
            HTuple hv_Column2Part = null, hv_RowWin = null, hv_ColumnWin = null;
            HTuple hv_WidthWin = null, hv_HeightWin = null, hv_MaxAscent = null;
            HTuple hv_MaxDescent = null, hv_MaxWidth = null, hv_MaxHeight = null;
            HTuple hv_R1 = new HTuple(), hv_C1 = new HTuple(), hv_FactorRow = new HTuple();
            HTuple hv_FactorColumn = new HTuple(), hv_UseShadow = null;
            HTuple hv_ShadowColor = null, hv_Exception = new HTuple();
            HTuple hv_Width = new HTuple(), hv_Index = new HTuple();
            HTuple hv_Ascent = new HTuple(), hv_Descent = new HTuple();
            HTuple hv_W = new HTuple(), hv_H = new HTuple(), hv_FrameHeight = new HTuple();
            HTuple hv_FrameWidth = new HTuple(), hv_R2 = new HTuple();
            HTuple hv_C2 = new HTuple(), hv_DrawMode = new HTuple();
            HTuple hv_CurrentColor = new HTuple();
            HTuple hv_Box_COPY_INP_TMP = hv_Box.Clone();
            HTuple hv_Color_COPY_INP_TMP = hv_Color.Clone();
            HTuple hv_Column_COPY_INP_TMP = hv_Column.Clone();
            HTuple hv_Row_COPY_INP_TMP = hv_Row.Clone();
            HTuple hv_String_COPY_INP_TMP = hv_String.Clone();


            //Prepare window
            HOperatorSet.GetRgb(hv_WindowHandle, out hv_Red, out hv_Green, out hv_Blue);
            HOperatorSet.GetPart(hv_WindowHandle, out hv_Row1Part, out hv_Column1Part, out hv_Row2Part,
                out hv_Column2Part);
            HOperatorSet.GetWindowExtents(hv_WindowHandle, out hv_RowWin, out hv_ColumnWin,
                out hv_WidthWin, out hv_HeightWin);
            HOperatorSet.SetPart(hv_WindowHandle, 0, 0, hv_HeightWin - 1, hv_WidthWin - 1);
            //
            //default settings
            if ((int)(new HTuple(hv_Row_COPY_INP_TMP.TupleEqual(-1))) != 0)
            {
                hv_Row_COPY_INP_TMP = 12;
            }
            if ((int)(new HTuple(hv_Column_COPY_INP_TMP.TupleEqual(-1))) != 0)
            {
                hv_Column_COPY_INP_TMP = 12;
            }
            if ((int)(new HTuple(hv_Color_COPY_INP_TMP.TupleEqual(new HTuple()))) != 0)
            {
                hv_Color_COPY_INP_TMP = "";
            }
            //
            hv_String_COPY_INP_TMP = ((("" + hv_String_COPY_INP_TMP) + "")).TupleSplit("\n");
            //
            //Estimate extentions of text depending on font size.
            HOperatorSet.GetFontExtents(hv_WindowHandle, out hv_MaxAscent, out hv_MaxDescent,
                out hv_MaxWidth, out hv_MaxHeight);
            if ((int)(new HTuple(hv_CoordSystem.TupleEqual("window"))) != 0)
            {
                hv_R1 = hv_Row_COPY_INP_TMP.Clone();
                hv_C1 = hv_Column_COPY_INP_TMP.Clone();
            }
            else
            {
                //Transform image to window coordinates
                hv_FactorRow = (1.0 * hv_HeightWin) / ((hv_Row2Part - hv_Row1Part) + 1);
                hv_FactorColumn = (1.0 * hv_WidthWin) / ((hv_Column2Part - hv_Column1Part) + 1);
                hv_R1 = ((hv_Row_COPY_INP_TMP - hv_Row1Part) + 0.5) * hv_FactorRow;
                hv_C1 = ((hv_Column_COPY_INP_TMP - hv_Column1Part) + 0.5) * hv_FactorColumn;
            }
            //
            //Display text box depending on text size
            hv_UseShadow = 1;
            hv_ShadowColor = "gray";
            if ((int)(new HTuple(((hv_Box_COPY_INP_TMP.TupleSelect(0))).TupleEqual("true"))) != 0)
            {
                if (hv_Box_COPY_INP_TMP == null)
                    hv_Box_COPY_INP_TMP = new HTuple();
                hv_Box_COPY_INP_TMP[0] = "#fce9d4";
                hv_ShadowColor = "#f28d26";
            }
            if ((int)(new HTuple((new HTuple(hv_Box_COPY_INP_TMP.TupleLength())).TupleGreater(
                1))) != 0)
            {
                if ((int)(new HTuple(((hv_Box_COPY_INP_TMP.TupleSelect(1))).TupleEqual("true"))) != 0)
                {
                    //Use default ShadowColor set above
                }
                else if ((int)(new HTuple(((hv_Box_COPY_INP_TMP.TupleSelect(1))).TupleEqual(
                    "false"))) != 0)
                {
                    hv_UseShadow = 0;
                }
                else
                {
                    hv_ShadowColor = hv_Box_COPY_INP_TMP[1];
                    //Valid color?
                    try
                    {
                        HOperatorSet.SetColor(hv_WindowHandle, hv_Box_COPY_INP_TMP.TupleSelect(
                            1));
                    }
                    // catch (Exception) 
                    catch (HalconException HDevExpDefaultException1)
                    {
                        HDevExpDefaultException1.ToHTuple(out hv_Exception);
                        hv_Exception = "Wrong value of control parameter Box[1] (must be a 'true', 'false', or a valid color string)";
                        throw new HalconException(hv_Exception);
                    }
                }
            }
            if ((int)(new HTuple(((hv_Box_COPY_INP_TMP.TupleSelect(0))).TupleNotEqual("false"))) != 0)
            {
                //Valid color?
                try
                {
                    HOperatorSet.SetColor(hv_WindowHandle, hv_Box_COPY_INP_TMP.TupleSelect(0));
                }
                // catch (Exception) 
                catch (HalconException HDevExpDefaultException1)
                {
                    HDevExpDefaultException1.ToHTuple(out hv_Exception);
                    hv_Exception = "Wrong value of control parameter Box[0] (must be a 'true', 'false', or a valid color string)";
                    throw new HalconException(hv_Exception);
                }
                //Calculate box extents
                hv_String_COPY_INP_TMP = (" " + hv_String_COPY_INP_TMP) + " ";
                hv_Width = new HTuple();
                for (hv_Index = 0; (int)hv_Index <= (int)((new HTuple(hv_String_COPY_INP_TMP.TupleLength()
                    )) - 1); hv_Index = (int)hv_Index + 1)
                {
                    HOperatorSet.GetStringExtents(hv_WindowHandle, hv_String_COPY_INP_TMP.TupleSelect(
                        hv_Index), out hv_Ascent, out hv_Descent, out hv_W, out hv_H);
                    hv_Width = hv_Width.TupleConcat(hv_W);
                }
                hv_FrameHeight = hv_MaxHeight * (new HTuple(hv_String_COPY_INP_TMP.TupleLength()
                    ));
                hv_FrameWidth = (((new HTuple(0)).TupleConcat(hv_Width))).TupleMax();
                hv_R2 = hv_R1 + hv_FrameHeight;
                hv_C2 = hv_C1 + hv_FrameWidth;
                //Display rectangles
                HOperatorSet.GetDraw(hv_WindowHandle, out hv_DrawMode);
                HOperatorSet.SetDraw(hv_WindowHandle, "fill");
                //Set shadow color
                HOperatorSet.SetColor(hv_WindowHandle, hv_ShadowColor);
                if ((int)(hv_UseShadow) != 0)
                {
                    HOperatorSet.DispRectangle1(hv_WindowHandle, hv_R1 + 1, hv_C1 + 1, hv_R2 + 1, hv_C2 + 1);
                }
                //Set box color
                HOperatorSet.SetColor(hv_WindowHandle, hv_Box_COPY_INP_TMP.TupleSelect(0));
                HOperatorSet.DispRectangle1(hv_WindowHandle, hv_R1, hv_C1, hv_R2, hv_C2);
                HOperatorSet.SetDraw(hv_WindowHandle, hv_DrawMode);
            }
            //Write text.
            for (hv_Index = 0; (int)hv_Index <= (int)((new HTuple(hv_String_COPY_INP_TMP.TupleLength()
                )) - 1); hv_Index = (int)hv_Index + 1)
            {
                hv_CurrentColor = hv_Color_COPY_INP_TMP.TupleSelect(hv_Index % (new HTuple(hv_Color_COPY_INP_TMP.TupleLength()
                    )));
                if ((int)((new HTuple(hv_CurrentColor.TupleNotEqual(""))).TupleAnd(new HTuple(hv_CurrentColor.TupleNotEqual(
                    "auto")))) != 0)
                {
                    HOperatorSet.SetColor(hv_WindowHandle, hv_CurrentColor);
                }
                else
                {
                    HOperatorSet.SetRgb(hv_WindowHandle, hv_Red, hv_Green, hv_Blue);
                }
                hv_Row_COPY_INP_TMP = hv_R1 + (hv_MaxHeight * hv_Index);
                HOperatorSet.SetTposition(hv_WindowHandle, hv_Row_COPY_INP_TMP, hv_C1);
                HOperatorSet.WriteString(hv_WindowHandle, hv_String_COPY_INP_TMP.TupleSelect(
                    hv_Index));
            }
            //Reset changed window settings
            HOperatorSet.SetRgb(hv_WindowHandle, hv_Red, hv_Green, hv_Blue);
            HOperatorSet.SetPart(hv_WindowHandle, hv_Row1Part, hv_Column1Part, hv_Row2Part,
                hv_Column2Part);

            return;
        }

        /// <summary>
        /// 显示所有的定位结果
        /// </summary>
        /// <param name="hv_ModelID"></param>模板ID
        /// <param name="hv_Color"></param>显示的颜色
        /// <param name="hv_Row"></param>定位到的行数据
        /// <param name="hv_Column"></param>定位到的列数据
        /// <param name="hv_Angle"></param>定位到的角度数据
        /// <param name="hv_ScaleR"></param>1
        /// <param name="hv_ScaleC"></param>1
        /// <param name="hv_Model"></param>0
        /// <param name="windHandle"></param>显示的窗体句柄
        public void dev_display_shape_matching_results(HTuple hv_ModelID, HTuple hv_Color,
                            HTuple hv_Row, HTuple hv_Column, HTuple hv_Angle, HTuple hv_ScaleR, HTuple hv_ScaleC,
                            HTuple hv_Model, HTuple windHandle)
        {

            // Local iconic variables 

            HObject ho_ModelContours = null, ho_ContoursAffinTrans = null;

            // Local control variables 

            HTuple hv_NumMatches = null, hv_Index = new HTuple();
            HTuple hv_Match = new HTuple(), hv_HomMat2DIdentity = new HTuple();
            HTuple hv_HomMat2DScale = new HTuple(), hv_HomMat2DRotate = new HTuple();
            HTuple hv_HomMat2DTranslate = new HTuple();
            HTuple hv_Model_COPY_INP_TMP = hv_Model.Clone();
            HTuple hv_ScaleC_COPY_INP_TMP = hv_ScaleC.Clone();
            HTuple hv_ScaleR_COPY_INP_TMP = hv_ScaleR.Clone();

            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_ModelContours);
            HOperatorSet.GenEmptyObj(out ho_ContoursAffinTrans);
            try
            {
                //This procedure displays the results of Shape-Based Matching.
                //
                if (hv_Row != null && hv_Row.Length > 0)
                {
                    hv_NumMatches = new HTuple(hv_Row.TupleLength());
                }
                else
                {
                    hv_NumMatches = 0;
                }
                if ((int)(new HTuple(hv_NumMatches.TupleGreater(0))) != 0)
                {
                    if ((int)(new HTuple((new HTuple(hv_ScaleR_COPY_INP_TMP.TupleLength())).TupleEqual(1))) != 0)
                    {
                        HOperatorSet.TupleGenConst(hv_NumMatches, hv_ScaleR_COPY_INP_TMP, out hv_ScaleR_COPY_INP_TMP);
                    }
                    if ((int)(new HTuple((new HTuple(hv_ScaleC_COPY_INP_TMP.TupleLength())).TupleEqual(1))) != 0)
                    {
                        HOperatorSet.TupleGenConst(hv_NumMatches, hv_ScaleC_COPY_INP_TMP, out hv_ScaleC_COPY_INP_TMP);
                    }
                    if ((int)(new HTuple((new HTuple(hv_Model_COPY_INP_TMP.TupleLength())).TupleEqual(0))) != 0)
                    {
                        HOperatorSet.TupleGenConst(hv_NumMatches, 0, out hv_Model_COPY_INP_TMP);
                    }
                    else if ((int)(new HTuple((new HTuple(hv_Model_COPY_INP_TMP.TupleLength())).TupleEqual(1))) != 0)
                    {
                        HOperatorSet.TupleGenConst(hv_NumMatches, hv_Model_COPY_INP_TMP, out hv_Model_COPY_INP_TMP);
                    }
                    for (hv_Index = 0; (int)hv_Index <= (int)((new HTuple(hv_ModelID.TupleLength())) - 1); hv_Index = (int)hv_Index + 1)
                    {
                        ho_ModelContours.Dispose();
                        HOperatorSet.GetShapeModelContours(out ho_ModelContours, hv_ModelID.TupleSelect(hv_Index), 1);

                        HOperatorSet.SetColor(windHandle, hv_Color.TupleSelect(hv_Index % (new HTuple(hv_Color.TupleLength()))));

                        HTuple end_val18 = hv_NumMatches - 1;
                        HTuple step_val18 = 1;
                        for (hv_Match = 0; hv_Match.Continue(end_val18, step_val18); hv_Match = hv_Match.TupleAdd(step_val18))
                        {
                            if ((int)(new HTuple(hv_Index.TupleEqual(hv_Model_COPY_INP_TMP.TupleSelect(hv_Match)))) != 0)
                            {
                                HOperatorSet.HomMat2dIdentity(out hv_HomMat2DIdentity);
                                HOperatorSet.HomMat2dScale(hv_HomMat2DIdentity, hv_ScaleR_COPY_INP_TMP.TupleSelect(
                                    hv_Match), hv_ScaleC_COPY_INP_TMP.TupleSelect(hv_Match), 0, 0,
                                    out hv_HomMat2DScale);
                                HOperatorSet.HomMat2dRotate(hv_HomMat2DScale, hv_Angle.TupleSelect(
                                    hv_Match), 0, 0, out hv_HomMat2DRotate);
                                HOperatorSet.HomMat2dTranslate(hv_HomMat2DRotate, hv_Row.TupleSelect(
                                    hv_Match), hv_Column.TupleSelect(hv_Match), out hv_HomMat2DTranslate);
                                ho_ContoursAffinTrans.Dispose();
                                HOperatorSet.AffineTransContourXld(ho_ModelContours, out ho_ContoursAffinTrans,
                                    hv_HomMat2DTranslate);

                                HOperatorSet.DispObj(ho_ContoursAffinTrans, windHandle);
                            }
                        }
                    }
                }
                ho_ModelContours.Dispose();
                ho_ContoursAffinTrans.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_ModelContours.Dispose();
                ho_ContoursAffinTrans.Dispose();
                //LogRegister.RegisterLogMessage("dev_display_shape_matching_results " + HDevExpDefaultException.Message, RegisterMessageType.Error, ErrorLogFilePath);
                //throw HDevExpDefaultException;
            }
        }


        /// <summary>
        /// 显示所有的定位结果
        /// </summary>
        /// <param name="hv_ModelID"></param>模板ID
        /// <param name="hv_Color"></param>显示的颜色
        /// <param name="hv_Row"></param>定位到的行数据
        /// <param name="hv_Column"></param>定位到的列数据
        /// <param name="hv_Angle"></param>定位到的角度数据
        /// <param name="hv_ScaleR"></param>1
        /// <param name="hv_ScaleC"></param>1
        /// <param name="hv_Model"></param>0
        /// <param name="windHandle"></param>显示的窗体句柄
        public void dev_display_shape_matching_results(HTuple hv_ModelID, HTuple hv_Color,
                            List<double> hv_Row, List<double> hv_Column, List<double> hv_Angle, HTuple hv_ScaleR, HTuple hv_ScaleC,
                            HTuple hv_Model, HTuple windHandle)
        {

            // Local iconic variables 

            HObject ho_ModelContours = null, ho_ContoursAffinTrans = null;

            // Local control variables 
            HTuple hv_NumMatches = null, hv_Index = new HTuple();
            HTuple hv_Match = new HTuple(), hv_HomMat2DIdentity = new HTuple();
            HTuple hv_HomMat2DScale = new HTuple(), hv_HomMat2DRotate = new HTuple();
            HTuple hv_HomMat2DTranslate = new HTuple();
            HTuple hv_Model_COPY_INP_TMP = hv_Model.Clone();
            HTuple hv_ScaleC_COPY_INP_TMP = hv_ScaleC.Clone();
            HTuple hv_ScaleR_COPY_INP_TMP = hv_ScaleR.Clone();

            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_ModelContours);
            HOperatorSet.GenEmptyObj(out ho_ContoursAffinTrans);
            try
            {
                //This procedure displays the results of Shape-Based Matching.
                //
                if (hv_Row != null && hv_Row.Count > 0)
                {
                    hv_NumMatches = new HTuple(hv_Row.Count());
                }
                else
                {
                    hv_NumMatches = 0;
                }
                if ((int)(new HTuple(hv_NumMatches.TupleGreater(0))) != 0)
                {
                    if ((int)(new HTuple((new HTuple(hv_ScaleR_COPY_INP_TMP.TupleLength())).TupleEqual(1))) != 0)
                    {
                        HOperatorSet.TupleGenConst(hv_NumMatches, hv_ScaleR_COPY_INP_TMP, out hv_ScaleR_COPY_INP_TMP);
                    }
                    if ((int)(new HTuple((new HTuple(hv_ScaleC_COPY_INP_TMP.TupleLength())).TupleEqual(1))) != 0)
                    {
                        HOperatorSet.TupleGenConst(hv_NumMatches, hv_ScaleC_COPY_INP_TMP, out hv_ScaleC_COPY_INP_TMP);
                    }
                    if ((int)(new HTuple((new HTuple(hv_Model_COPY_INP_TMP.TupleLength())).TupleEqual(0))) != 0)
                    {
                        HOperatorSet.TupleGenConst(hv_NumMatches, 0, out hv_Model_COPY_INP_TMP);
                    }
                    else if ((int)(new HTuple((new HTuple(hv_Model_COPY_INP_TMP.TupleLength())).TupleEqual(1))) != 0)
                    {
                        HOperatorSet.TupleGenConst(hv_NumMatches, hv_Model_COPY_INP_TMP, out hv_Model_COPY_INP_TMP);
                    }
                    for (hv_Index = 0; (int)hv_Index <= (int)((new HTuple(hv_ModelID.TupleLength())) - 1); hv_Index = (int)hv_Index + 1)
                    {
                        ho_ModelContours.Dispose();
                        HOperatorSet.GetShapeModelContours(out ho_ModelContours, hv_ModelID.TupleSelect(hv_Index), 1);

                        HOperatorSet.SetColor(windHandle, hv_Color.TupleSelect(hv_Index % (new HTuple(hv_Color.TupleLength()))));

                        HTuple end_val18 = hv_NumMatches - 1;
                        HTuple step_val18 = 1;
                        for (hv_Match = 0; hv_Match.Continue(end_val18, step_val18); hv_Match = hv_Match.TupleAdd(step_val18))
                        {
                            if ((int)(new HTuple(hv_Index.TupleEqual(hv_Model_COPY_INP_TMP.TupleSelect(hv_Match)))) != 0)
                            {
                                HOperatorSet.HomMat2dIdentity(out hv_HomMat2DIdentity);
                                HOperatorSet.HomMat2dScale(hv_HomMat2DIdentity, hv_ScaleR_COPY_INP_TMP.TupleSelect(
                                    hv_Match), hv_ScaleC_COPY_INP_TMP.TupleSelect(hv_Match), 0, 0,
                                    out hv_HomMat2DScale);
                                HOperatorSet.HomMat2dRotate(hv_HomMat2DScale, hv_Angle[hv_Match], 0, 0, out hv_HomMat2DRotate);
                                HOperatorSet.HomMat2dTranslate(hv_HomMat2DRotate, hv_Row[hv_Match], hv_Column[hv_Match], out hv_HomMat2DTranslate);
                                ho_ContoursAffinTrans.Dispose();
                                HOperatorSet.AffineTransContourXld(ho_ModelContours, out ho_ContoursAffinTrans,
                                    hv_HomMat2DTranslate);

                                HOperatorSet.DispObj(ho_ContoursAffinTrans, windHandle);

                            }
                        }
                    }
                }
                ho_ModelContours.Dispose();
                ho_ContoursAffinTrans.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_ModelContours.Dispose();
                ho_ContoursAffinTrans.Dispose();

                throw HDevExpDefaultException;
            }
        }

        /// <summary>
        /// 显示所有的定位结果,带定位分数
        /// </summary>
        /// <param name="hv_ModelID"></param>模板ID
        /// <param name="hv_Color"></param>显示的颜色
        /// <param name="hv_Row"></param>定位到的行数据
        /// <param name="hv_Column"></param>定位到的列数据
        /// <param name="hv_Angle"></param>定位到的角度数据
        /// <param name="hv_Score"></param>定位到的分数数据
        /// <param name="hv_ScaleR"></param>1
        /// <param name="hv_ScaleC"></param>1
        /// <param name="hv_Model"></param>0
        /// <param name="windHandle"></param>显示的窗体句柄
        public void dev_display_shape_matching_results(HObject ho_ModelContours,HTuple hv_ModelID, HTuple hv_Color,
                            HTuple hv_Row, HTuple hv_Column, HTuple hv_Angle, HTuple hv_Score, HTuple hv_ScaleR, HTuple hv_ScaleC,
                            HTuple hv_Model, HTuple windHandle)
        {

            // Local iconic variables 

            HObject ho_ContoursAffinTrans = null;

            // Local control variables 

            HTuple hv_NumMatches = null, hv_Index = new HTuple();
            HTuple hv_Match = new HTuple(), hv_HomMat2DIdentity = new HTuple();
            HTuple hv_HomMat2DScale = new HTuple(), hv_HomMat2DRotate = new HTuple();
            HTuple hv_HomMat2DTranslate = new HTuple();
            HTuple hv_Model_COPY_INP_TMP = hv_Model.Clone();
            HTuple hv_ScaleC_COPY_INP_TMP = hv_ScaleC.Clone();
            HTuple hv_ScaleR_COPY_INP_TMP = hv_ScaleR.Clone();

            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_ModelContours);
            HOperatorSet.GenEmptyObj(out ho_ContoursAffinTrans);
            try
            {
                //This procedure displays the results of Shape-Based Matching.
                //
                if (hv_Row != null && hv_Row.Length > 0)
                {
                    hv_NumMatches = new HTuple(hv_Row.TupleLength());
                }
                else
                {
                    hv_NumMatches = 0;
                }
                if ((int)(new HTuple(hv_NumMatches.TupleGreater(0))) != 0)
                {
                    if ((int)(new HTuple((new HTuple(hv_ScaleR_COPY_INP_TMP.TupleLength())).TupleEqual(1))) != 0)
                    {
                        HOperatorSet.TupleGenConst(hv_NumMatches, hv_ScaleR_COPY_INP_TMP, out hv_ScaleR_COPY_INP_TMP);
                    }
                    if ((int)(new HTuple((new HTuple(hv_ScaleC_COPY_INP_TMP.TupleLength())).TupleEqual(1))) != 0)
                    {
                        HOperatorSet.TupleGenConst(hv_NumMatches, hv_ScaleC_COPY_INP_TMP, out hv_ScaleC_COPY_INP_TMP);
                    }
                    if ((int)(new HTuple((new HTuple(hv_Model_COPY_INP_TMP.TupleLength())).TupleEqual(0))) != 0)
                    {
                        HOperatorSet.TupleGenConst(hv_NumMatches, 0, out hv_Model_COPY_INP_TMP);
                    }
                    else if ((int)(new HTuple((new HTuple(hv_Model_COPY_INP_TMP.TupleLength())).TupleEqual(1))) != 0)
                    {
                        HOperatorSet.TupleGenConst(hv_NumMatches, hv_Model_COPY_INP_TMP, out hv_Model_COPY_INP_TMP);
                    }
                    for (hv_Index = 0; (int)hv_Index <= (int)((new HTuple(hv_ModelID.TupleLength())) - 1); hv_Index = (int)hv_Index + 1)
                    {
                        //ho_ModelContours.Dispose();
                        //HOperatorSet.GetShapeModelContours(out ho_ModelContours, hv_ModelID.TupleSelect(hv_Index), 1);

                        HOperatorSet.SetColor(windHandle, hv_Color.TupleSelect(hv_Index % (new HTuple(hv_Color.TupleLength()))));

                        HTuple end_val18 = hv_NumMatches - 1;
                        HTuple step_val18 = 1;
                        for (hv_Match = 0; hv_Match.Continue(end_val18, step_val18); hv_Match = hv_Match.TupleAdd(step_val18))
                        {
                            if ((int)(new HTuple(hv_Index.TupleEqual(hv_Model_COPY_INP_TMP.TupleSelect(hv_Match)))) != 0)
                            {
                                HOperatorSet.HomMat2dIdentity(out hv_HomMat2DIdentity);
                                HOperatorSet.HomMat2dScale(hv_HomMat2DIdentity, hv_ScaleR_COPY_INP_TMP.TupleSelect(
                                    hv_Match), hv_ScaleC_COPY_INP_TMP.TupleSelect(hv_Match), 0, 0,
                                    out hv_HomMat2DScale);
                                HOperatorSet.HomMat2dRotate(hv_HomMat2DScale, hv_Angle.TupleSelect(
                                    hv_Match), 0, 0, out hv_HomMat2DRotate);
                                HOperatorSet.HomMat2dTranslate(hv_HomMat2DRotate, hv_Row.TupleSelect(
                                    hv_Match), hv_Column.TupleSelect(hv_Match), out hv_HomMat2DTranslate);
                                ho_ContoursAffinTrans.Dispose();
                                HOperatorSet.AffineTransContourXld(ho_ModelContours, out ho_ContoursAffinTrans,
                                    hv_HomMat2DTranslate);

                                HOperatorSet.DispObj(ho_ContoursAffinTrans, windHandle);

                                disp_message(windHandle, "Score = " + hv_Score.TupleSelect(hv_Match), "image", hv_Row.TupleSelect(hv_Match), hv_Column.TupleSelect(hv_Match), "red", "true");
                            }
                        }
                    }
                }
                ho_ModelContours.Dispose();
                ho_ContoursAffinTrans.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_ModelContours.Dispose();
                ho_ContoursAffinTrans.Dispose();

                //LogRegister.RegisterLogMessage("dev_display_shape_matching_results " + HDevExpDefaultException.Message, RegisterMessageType.Error, "");
            }
        }
        /// <summary>
        /// 子区域是否在主区域内部判断
        /// </summary>
        /// <param name="Subregion"></param>
        /// <param name="Region"></param>
        /// <returns></returns>
        public bool Existing_In_The_Area(HObject Subregion, HObject Region)
        {
            if ((Test_HObject_Empty(ref Subregion)) || (Test_HObject_Empty(ref Region)))
                return false;

            HObject ho_RegionIntersection;

            HTuple hv_Area1, hv_Row1, hv_Col1;
            HTuple hv_Area2, hv_Row2, hv_Col2;

            HOperatorSet.GenEmptyObj(out ho_RegionIntersection);

            HOperatorSet.AreaCenter(Subregion, out hv_Area1, out hv_Row1, out hv_Col1);
            HOperatorSet.Intersection(Subregion, Region, out ho_RegionIntersection);

            if(!Test_HObject_Empty(ref ho_RegionIntersection))
            {
                HOperatorSet.AreaCenter(ho_RegionIntersection, out hv_Area2, out hv_Row2, out hv_Col2);
                if(hv_Area1.D == hv_Area2.D)
                {
                    return true;
                }
            }
            return false;
        }
        /// <summary>
        /// 彩图转三通道，灰度图
        /// </summary>
        /// <param name="rgbImg">彩色图</param>
        /// <param name="imgRed"></param>
        /// <param name="imgGreen"></param>
        /// <param name="imgBlue"></param>
        /// <param name="imgGray"></param>
        public void RgbToGray(HObject rgbImg, out HObject imgRed, out HObject imgGreen, out HObject imgBlue, out HObject imgGray)
        {
            HTuple hv_channelNum;
            HOperatorSet.GenEmptyObj(out imgRed);
            HOperatorSet.GenEmptyObj(out imgGreen);
            HOperatorSet.GenEmptyObj(out imgBlue);
            HOperatorSet.GenEmptyObj(out imgGray);

            imgRed.Dispose(); imgGreen.Dispose(); imgBlue.Dispose();
            HOperatorSet.CountChannels(rgbImg, out hv_channelNum);
            if (hv_channelNum == 3)
            {
                HOperatorSet.Decompose3(rgbImg, out imgRed, out imgGreen, out imgBlue);
            }
            else
            {
                imgRed = rgbImg.Clone();
                imgGreen = rgbImg.Clone();
                imgBlue = rgbImg.Clone();
            }
           
            //HOperatorSet.WriteImage(imgBlue, "bmp", 0, "E:\\大族\\COW\\量测\\2");
            imgGray.Dispose();
            HOperatorSet.Rgb1ToGray(rgbImg, out imgGray);
        }
        public enum ImgChannel
        {
            原,
            灰,
            红,
            绿,
            蓝,
        }

        /// <summary>
        /// 选择检测的时候的图像通道
        /// </summary>
        /// <param name = "ho_oriImg" ></ param >
        /// < param name="ho_dstImg"></param>
        public void ChoiceImgChanl(HObject ho_oriImg, ImgChannel imgChannle, out HObject ho_dstImg)
        {
            HTuple hv_channelNum;

            HObject dispImgRed;
            HObject dispImgGreen;
            HObject dispImgBlue;
            HObject dispImgGray;

            HOperatorSet.GenEmptyObj(out ho_dstImg);
            HOperatorSet.GenEmptyObj(out dispImgRed);
            HOperatorSet.GenEmptyObj(out dispImgGreen);
            HOperatorSet.GenEmptyObj(out dispImgBlue);
            HOperatorSet.GenEmptyObj(out dispImgGray);

            HOperatorSet.CountChannels(ho_oriImg, out hv_channelNum);
            if(hv_channelNum==3)
            {
                RgbToGray(ho_oriImg, out dispImgRed, out dispImgGreen, out dispImgBlue, out dispImgGray);

                switch (imgChannle)
                {
                    case ImgChannel.原:
                        ho_dstImg = ho_oriImg.Clone();
                        break;
                    case ImgChannel.灰:
                        ho_dstImg = dispImgGray.Clone();
                        break;
                    case ImgChannel.红:
                        ho_dstImg = dispImgRed.Clone();
                        break;
                    case ImgChannel.绿:
                        ho_dstImg = dispImgGreen.Clone();
                        break;
                    case ImgChannel.蓝:
                        ho_dstImg = dispImgBlue.Clone();
                        break;

                    default:
                        ho_dstImg = ho_oriImg.Clone();
                        break;
                }
            }
            else
            {
                ho_dstImg = ho_oriImg.Clone();
            }
           
            dispImgRed.Dispose(); dispImgGreen.Dispose(); dispImgBlue.Dispose(); dispImgGray.Dispose();
        }



        /// <summary>
        /// 判断HObject对象是否为空，为空返回true
        /// </summary>
        /// <param name="hobject"></param>
        /// <returns></returns>
        public bool Test_HObject_Empty(ref HObject hobject)
        {
            HObject Empty_hobject;
            HObject Empty_horegion;
            HTuple Equal_Num = null;
            HOperatorSet.GenEmptyObj(out Empty_hobject);
            HOperatorSet.GenEmptyRegion(out Empty_horegion);
            if (hobject != null)
            {
                bool bInit = hobject.IsInitialized();
                if (bInit == false)
                {
                    return true;
                }
                HOperatorSet.TestEqualObj(hobject, Empty_hobject, out Equal_Num);
                if (1 == Equal_Num)
                {
                    return true;
                }
                else
                {
                    HOperatorSet.TestEqualRegion(hobject, Empty_horegion, out Equal_Num);
                    if (1 == Equal_Num)
                    {
                        return true;
                    }
                }
            }
            else
            {
                return true;
            }
            return false;
        }
    }
}
