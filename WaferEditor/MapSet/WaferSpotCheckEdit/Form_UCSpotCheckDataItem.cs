using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WaferEditor
{
    public partial class Form_UCSpotCheckDataItem : UserControl
    {
        //public Form_UCSpotCheckDataItem()
        //{
        //    InitializeComponent();
        //}
        public Form_UCSpotCheckDataItem(int index, CParamSpotCheck ParamCheck, CParamSysRecipe sysRecipe, Action<CParamSpotCheck> a_UpdateParam)
        {
            InitializeComponent();
            mParamCheck = ParamCheck;
            mIndex = index;
            if (mParamCheck != null)
            {
                mParamCheck.Index = mIndex;
            }
            A_UpdateParam = a_UpdateParam;
            mSysRecipe = sysRecipe;
            Init();
        }
        int mIndex = 1;
        CParamSpotCheck mParamCheck = new CParamSpotCheck();
        CParamSysRecipe mSysRecipe = new CParamSysRecipe();

        double mControlAxisX = 0;
        double mControlAxisY = 0;
        double mControlSize = 0.1;
        int mControlRowIndexS = 0;
        int mControlColIndexS = 0;
        int mControlRowIndexE = 0;
        int mControlColIndexE = 0;
        bool mControlIsUse = false;
        bool mControlIsEnableIndex = false;
        double mRowImageOffset = 0;
        double mColImageOffset = 0;
        //public delegate void UpdateParam(CParamSpotCheck param);
        /// <summary>
        /// 更新参数委托，把设置参数传到外面
        /// </summary>
        public Action<CParamSpotCheck> A_UpdateParam;
        /// <summary>
        /// 控件选中回调
        /// </summary>
        public Action<int> A_ControlSelect;

        private void Init()
        {
            SetFunState(0);
            button_Index.Text = mIndex.ToString();
            if (mParamCheck != null)
            {
                checkBox_IsUse.CheckState = mParamCheck.IsUse == true ? CheckState.Checked : CheckState.Unchecked;
                textBox_AxisX.Text = mParamCheck.AxisX.ToString("f2");
                textBox_AxisY.Text = mParamCheck.AxisY.ToString("f2");
                textBox_Size.Text = mParamCheck.WaferSpotSize.ToString("G");
                textBox_RowStart.Text = mParamCheck.RowIndexStart.ToString();
                textBox_ColStart.Text = mParamCheck.ColIndexStart.ToString();
                textBox_RowEnd.Text = mParamCheck.RowIndexEnd.ToString();
                textBox_ColEnd.Text = mParamCheck.ColIndexEnd.ToString();

                textBox_RowStart.ReadOnly = true;
                textBox_ColStart.ReadOnly = true;
                textBox_RowEnd.ReadOnly = true;
                textBox_ColEnd.ReadOnly = true;
            }
            return;
        }

        public CParamSpotCheck GetSpotCheckParam()
        {
            return mParamCheck;
        }

        /// <summary>
        /// 选中自定义控件为当前控件，给外部进行设置。
        /// </summary>
        /// <param name="i"></param>

        public void SelectCurItem(int i)
        {
            if (i + 1 == mIndex)
            {
                //当前为选中
                Form_UCSpotCheckDataItem_Enter(null, null);
                //return ;
            }
            return;
        }

        /// <summary>
        /// 设置窗体当前状态
        /// </summary>
        /// <param name="state"></param>
        public void SetFunState(int state)
        {
            //选中状态为深色，未选中为浅色
            switch (state)
            {
                case 0:
                    this.BackColor = Color.LightSeaGreen;
                    break;
                case 1:
                    this.BackColor = Color.DarkGreen;
                    break;
                default:
                    this.BackColor = Color.LightSeaGreen;
                    break;
            }
        }

        //设置当前坐标值.给外部使用
        public void SetAxisParam(double axisX, double axisY, double rowImageOffset, double colImageOffset, int RowIndex, int ColIndex)
        {
            try
            {
                mRowImageOffset = rowImageOffset;
                mColImageOffset = colImageOffset;

                textBox_AxisX.Text = axisX.ToString("f2");
                textBox_AxisY.Text = axisY.ToString("f2");
                double size = double.Parse(textBox_Size.Text);
                int Rs = 0, Cs = 0, Re = 0, Ce = 0;
                GetSnapRowCol(axisX, axisY, rowImageOffset, colImageOffset, size, out Rs, out Cs, out Re, out Ce);
                mControlAxisX = axisX;
                mControlAxisY = axisY;
                mControlSize = size;
                mControlRowIndexS = Rs;
                mControlColIndexS = Cs;
                mControlRowIndexE = Re;
                mControlColIndexE = Ce;
                //刷新控件值
                SetValueFromControlText();
            }
            catch(Exception ex)
            {

            }
            //自动计算一遍
        }
        //获取控件的值
        private void GetValueFromControlText()
        {
            try
            {
                mControlIsUse = checkBox_IsUse.CheckState == CheckState.Checked ? true : false;
                mControlAxisX = double.Parse(textBox_AxisX.Text);
                mControlAxisY = double.Parse(textBox_AxisY.Text);
                mControlSize = double.Parse(textBox_Size.Text);
                mControlRowIndexS = int.Parse(textBox_RowStart.Text);
                mControlColIndexS = int.Parse(textBox_ColStart.Text);
                mControlRowIndexE = int.Parse(textBox_RowEnd.Text);
                mControlColIndexE = int.Parse(textBox_ColEnd.Text);
                mControlIsEnableIndex = checkBox_InputRCEnble.CheckState == CheckState.Checked ? true : false;
            }
            catch(Exception ex)
            {
                MessageBox.Show("输入值异常,请检查");
            }            
        }
        //设置控件的值
        private void SetValueFromControlText()
        {
            try
            {
                //checkBox_IsUse.CheckState = mControlIsUse == true ? CheckState.Checked  : CheckState.Unchecked;
                textBox_AxisX.Text = mControlAxisX .ToString("f2");
                textBox_AxisY.Text = mControlAxisY.ToString("f2");
                textBox_Size.Text = mControlSize.ToString("G");
                textBox_RowStart.Text = mControlRowIndexS.ToString();
                textBox_ColStart.Text = mControlColIndexS.ToString();
                textBox_RowEnd.Text = mControlRowIndexE.ToString();
                textBox_ColEnd.Text = mControlColIndexE.ToString();
            }
            catch (Exception ex)
            {
                //MessageBox.Show("输入值异常,请检查");
            }
        }

        private void CheckBox_InputRCEnble_CheckedChanged(object sender, EventArgs e)
        {
            bool bret = false;
            bret = checkBox_InputRCEnble.CheckState == CheckState.Checked ? true : false;
            if (bret == true)
            {
                textBox_RowStart.ReadOnly = false;
                textBox_ColStart.ReadOnly = false;
                textBox_RowEnd.ReadOnly = false;
                textBox_ColEnd.ReadOnly = false;
            }
            else
            {
                textBox_RowStart.ReadOnly = true;
                textBox_ColStart.ReadOnly = true;
                textBox_RowEnd.ReadOnly = true;
                textBox_ColEnd.ReadOnly = true;
            }
        }

        //设置值并更新到外部
        public void Button_Set_Click(object sender, EventArgs e)
        {
            try
            {
                bool isUse = checkBox_IsUse.CheckState == CheckState.Checked ? true : false;
                double axisX = double.Parse(textBox_AxisX.Text);
                double axisY = double.Parse(textBox_AxisY.Text);
                double size = double.Parse(textBox_Size.Text);
                int rowStart = int.Parse(textBox_RowStart.Text);
                int colStart = int.Parse(textBox_ColStart.Text);
                int rowEnd = int.Parse(textBox_RowEnd.Text);
                int colEnd = int.Parse(textBox_ColEnd.Text);

                if (rowStart > rowEnd || colStart > colEnd)
                {
                    MessageBox.Show("Error::起始行列大于结束行列,设置失败");
                    return;
                }
                mParamCheck.Index = mIndex;
                mParamCheck.IsUse = isUse;
                mParamCheck.AxisX = axisX;
                mParamCheck.AxisY = axisY;
                mParamCheck.WaferSpotSize = size;
                mParamCheck.RowIndexStart = rowStart;
                mParamCheck.ColIndexStart = colStart;
                mParamCheck.RowIndexEnd = rowEnd;
                mParamCheck.ColIndexEnd = colEnd;
                if (A_UpdateParam != null)
                    A_UpdateParam(mParamCheck);
            }
            catch (Exception ex)
            {
                MessageBox.Show("输入数值异常,请检查输入的是否为数值");
            }
        }

    
        //根据XY坐标计算对应的行列
        private bool GetSnapRowCol(double axisX, double axisY, double rowImageOffset, double colImageOffset, double size, out int RowIndexStart, out int ColIndexStart, out int RowIndexEnd, out int ColIndexEnd)
        {
            RowIndexStart = 0;
            ColIndexStart = 0;
            RowIndexEnd = 0;
            ColIndexEnd = 0;
            //使用配方参数和坐标计算实际拍照的行和列
            int Row = 0, Col = 0;
            bool bret = CalRC(axisX, axisY, rowImageOffset, colImageOffset, size, out RowIndexStart, out ColIndexStart, out RowIndexEnd, out ColIndexEnd);


            return true;
        }

        //根据XY坐标计算出对应的行列
        private bool CalRC(double axisX, double axisY, double rowOffset, double colOffset,  out int Row, out int Col)
        {
            Row = 0;
            Col = 0;
            try
            {
                if(mSysRecipe != null)

                {
                    double rowOffsetT = 0;
                    double colOffsetT = 0;
                    if (rowOffset != 0)
                    {
                        rowOffsetT = (rowOffset - mSysRecipe.ImageHeight / 2) * mSysRecipe.PixelRate;
                    }
                    if (colOffset != 0)
                    {
                        colOffsetT = (colOffset - mSysRecipe.ImageWidth / 2) * mSysRecipe.PixelRate;
                    }
                    double RowScanStep = mSysRecipe.ImageHeightMM - mSysRecipe.ChipRowDis * mSysRecipe.ChipOverLap * mSysRecipe.PixelRate;
                    double ColScanStep = mSysRecipe.ImageWidthMM - mSysRecipe.ChipColDis * mSysRecipe.ChipOverLap * mSysRecipe.PixelRate;
                    //wafer半径
                    double WaferChipRadius = 25.4 * mSysRecipe.WaferSize * mSysRecipe.EnlargeRate / 2;

                    ////再次确定扫描起始点
                    double RowScanStartPoint = mSysRecipe.CenterPointAixs1 - WaferChipRadius * mSysRecipe.Aixs1Orientation;
                    double ColumnScanStartPoint = mSysRecipe.CenterPointAixs0 - WaferChipRadius * mSysRecipe.Aixs1Orientation;

                    ////机械位置
                    //double m_AxisRowlocal = RowScanStartPoint + SelectChip.m_RowIndex * RowScanStep + rowOffset;
                    //double m_AxisCollocal = ColumnScanStartPoint + SelectChip.m_ColIndex * ColScanStep + colOffset;

                    //int rowOffset = 0;
                    //int colOffset = 0;

                    Row = (int)((axisX - rowOffsetT - RowScanStartPoint)/ RowScanStep);
                    Col = (int)((axisY - colOffsetT - ColumnScanStartPoint) / ColScanStep);

                    //double RowPos = RowScanStartPoint + RowIndex * RowScanStep * (int)Aixs0Orientation + rowOffset * (int)Aixs0Orientation;
                    //double ColPos = ColumnScanStartPoint + ColIndex * ColScanStep * (int)Aixs1Orientation + colOffset * (int)Aixs1Orientation;
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
                return false;
            }
            return true;
        }
        private bool CalRC(double axisX, double axisY, double rowOffset, double colOffset, double size,  out int RowS, out int ColS, out int RowE, out int ColE)
        {
            RowS = 0;
            ColS = 0;
            RowE = 0;
            ColE = 0;
            try
            {
                if (mSysRecipe != null)
                {
                    double rowOffsetT = 0;
                    double colOffsetT = 0;
                    if (rowOffset != 0)
                    {
                        rowOffsetT = (rowOffset - mSysRecipe.ImageHeight / 2) * mSysRecipe.PixelRate;
                    }
                    if (colOffset != 0)
                    {
                        colOffsetT = (colOffset - mSysRecipe.ImageWidth / 2) * mSysRecipe.PixelRate;
                    }
                    double RowScanStep = mSysRecipe.ImageHeightMM - mSysRecipe.ChipRowDis * mSysRecipe.ChipOverLap * mSysRecipe.PixelRate;
                    double ColScanStep = mSysRecipe.ImageWidthMM - mSysRecipe.ChipColDis * mSysRecipe.ChipOverLap * mSysRecipe.PixelRate;
                    //wafer半径
                    double WaferChipRadius = 25.4 * mSysRecipe.WaferSize * mSysRecipe.EnlargeRate / 2;

                    ////再次确定扫描起始点
                    double RowScanStartPoint = mSysRecipe.CenterPointAixs0 - WaferChipRadius * mSysRecipe.Aixs0Orientation;
                    double ColumnScanStartPoint = mSysRecipe.CenterPointAixs1 - WaferChipRadius * mSysRecipe.Aixs1Orientation;

                    ////机械位置
                    //double m_AxisRowlocal = RowScanStartPoint + SelectChip.m_RowIndex * RowScanStep + rowOffset;
                    //double m_AxisCollocal = ColumnScanStartPoint + SelectChip.m_ColIndex * ColScanStep + colOffset;

                    //int rowOffset = 0;
                    //int colOffset = 0;

                    int Row = (int)((axisX - rowOffsetT - RowScanStartPoint) / RowScanStep);
                    int Col = (int)((axisY - colOffsetT - ColumnScanStartPoint) / ColScanStep);

                    double Radius = 25.4 * size  / 2;
                    int  RowNum = (int)(Radius * 2 / mSysRecipe.ImageHeightMM);
                    int ColNum = (int)(Radius * 2 / mSysRecipe.ImageWidthMM);

                    double RowRemainder = Radius * 2 % mSysRecipe.ImageHeightMM;
                    double ColRemainder = Radius * 2 % mSysRecipe.ImageWidthMM;
                    if(RowRemainder > (double)0)
                    {
                        RowNum += 1;
                    }
                    if(ColRemainder > (double)0)
                    {
                        ColNum += 1;
                    }
                    if(RowNum <= 1)
                    {
                        RowS = Row;
                       
                        RowE = Row;
                        
                    }
                    else
                    {
                        //往下取
                        double DistRow = (double)RowNum / 2;
                        if(DistRow == 0 )
                        {
                            RowS = Row;            
                            RowE = Row;    
                        }
                        else if (DistRow > (int)DistRow)
                        {
                            RowS = Row - ((int)DistRow);
                            RowE = Row + (int)DistRow;
                        }
                        else
                        {
                            RowS = Row - ((int)DistRow - 1);
                            RowE = Row + (int)DistRow;
                        }
                    }
                    if (ColNum <= 1)
                    {
                        ColS = Col;
                        ColE = Col;
                    }
                    else
                    {
                        //往下取
                        double DistCol = (double)ColNum / 2;
                        if (ColNum == 0)
                        {
                            
                            ColS = Col;                         
                            ColE = Col;
                        }
                        else if (DistCol > (int)DistCol)
                        {
                            ColS = Col - ((int)DistCol);
                            ColE = Col + (int)DistCol;
                        }
                        else
                        {
                            ColS = Col - ((int)DistCol - 1);
                            ColE = Col + (int)DistCol;
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString());
                return false;
            }
            return true;
        }

        //控件选中进入活动状态响应事件
        private void Form_UCSpotCheckDataItem_Enter(object sender, EventArgs e)
        {
            //选中当前控件后，通知外部选中当前控件
            if(A_ControlSelect != null)
            {
                A_ControlSelect(mIndex - 1);
            }
        }

        private void Button_GetRowCol_Click(object sender, EventArgs e)
        {
            //SetAxisParam
            //获取
            GetValueFromControlText();
            //mRowImageOffset = 0;
            //mColImageOffset = 0;
            GetSnapRowCol(mControlAxisX, mControlAxisY, mRowImageOffset, mColImageOffset, mControlSize, out mControlRowIndexS, out mControlColIndexS, out mControlRowIndexE, out mControlColIndexE);
            SetValueFromControlText();
        }
    }
}
