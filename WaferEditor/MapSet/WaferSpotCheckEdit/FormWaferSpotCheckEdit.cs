using DataStructure;
using DataStructureBase;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WaferDisp;

namespace WaferEditor
{
    public partial class FormWaferSpotCheckEdit : Form
    {
        public FormWaferSpotCheckEdit( List<ChipInfo> chips, MapFormatSetting mapSet, CParamSysRecipe sysParam, CMapSpotCheck spotCheck)
        {
            InitializeComponent();
            m_mapFormatSetting = mapSet;

            mListChips = chips;
            mSysRecipeParam = sysParam;
            mSpotCheck = spotCheck;

        }
        //Map对象
        WaferDisp.WaferMap m_map = new WaferDisp.WaferMap();
        MapFormatSetting m_mapFormatSetting = new MapFormatSetting();

        List<ChipInfo> mListChips = new List<ChipInfo>();
        ChipInfo[,] mChipInfoGroup = null;
        CParamSysRecipe mSysRecipeParam = new CParamSysRecipe();
        CMapSpotCheck mSpotCheck = null;

        Form_UCSpotCheckDataItem mFormCurSpotItem = null;
        CParamSpotCheck mCurParamSpotCheck = null;

        Action<int> A_SelectCurItem;//外部主动选中控件,切换控件

        double mCurAxisX = 0;
        double mCurAxisY = 0;
        double mCurImageRowOffset = 0;
        double mCurImageColOffset = 0;
        int mCurRowIndex = 0;
        int mCurColIndex = 0;
        int mCurFormItemIndex = 0;
        /// <summary>
        /// 必须创建窗体对象后才能进行MAP图刷新
        /// </summary>
        /// <param name="chips"></param>
        /// <returns></returns>
        public bool RefreshMap(List<ChipInfo> chips)
        {
            try
            {
                TwoDIndex zeroOffset = new TwoDIndex();

                mChipInfoGroup =  ListConvertChipInfoArray(chips, ref zeroOffset);

                m_map.Dispose();
                m_map = new Common.WaferMapOp().UpdateWaterMap(chips, m_mapFormatSetting);
                waferGrid.SetMapConfig(m_mapFormatSetting);
                waferGrid.Map = m_map;
            }
            catch (Exception ex)
            {
                MessageBox.Show("刷新MAP异常，异常信息为::" + ex);
            }
            return true;
        }
        
        void Init()
        {

            waferGrid.SelectedChipChanged = WaferSelect;
            waferGrid.SetMapConfig(m_mapFormatSetting);


            if (mSpotCheck != null && mSpotCheck.GetSpotGroup() != null)
            {
                int number = mSpotCheck.GetSpotGroup().Count;
                List<CParamSpotCheck> paramCheck = mSpotCheck.GetSpotGroup();

                //设置多一行，最后一行不进行显示使用
                tableLayoutPanel_SpotGroup.RowCount = number + 1;
                tableLayoutPanel_SpotGroup.Controls.Clear();
                tableLayoutPanel_SpotGroup.RowStyles.Clear();

                for (int i = 0; i < paramCheck.Count; i++)
                {
                    if (paramCheck[i] == null)
                    {
                        continue;
                    }
                       
                    Form_UCSpotCheckDataItem item = new Form_UCSpotCheckDataItem(i + 1, paramCheck[i], mSysRecipeParam, UpdateSpotGroupParam);
                    int hight = item.Height;

                    item.A_ControlSelect = GetCurGroupControl;//获取当前选中组别
                    A_SelectCurItem += item.SelectCurItem;//主动切换组

                    tableLayoutPanel_SpotGroup.RowStyles.Add(new RowStyle(SizeType.Absolute, hight));//设置分割风格
                    item.Dock = DockStyle.Fill;
                    //item.Location = new System.Drawing.Point(3, hight * i + 10);
                    item.Show();
                    tableLayoutPanel_SpotGroup.Controls.Add(item, 0, i);
                    
                }
                //设置第一行为当前行
                SetCurGroupControl(0);
            }
        }
        //从自定义控件中获取更新的参数值
        void UpdateSpotGroupParam(CParamSpotCheck param)
        {
            if (param.Index <= 0 || mSpotCheck == null) return;
            if(mSpotCheck.GetSpotGroup().Count >= param.Index)
            {
                List<CParamSpotCheck> paramSpotCheck = mSpotCheck.GetSpotGroup();
                paramSpotCheck[param.Index - 1] = param;
                mSpotCheck.SetSpotGroup(paramSpotCheck);
                
            }
        }
        //设置当前自定义窗体
        void SetCurGroupControl(int nGroupIndex)
        {
            if(A_SelectCurItem != null)
            {
                A_SelectCurItem(nGroupIndex);
            }
        }
        //获取当前选中的自定义窗体
        void GetCurGroupControl(int nGroupIndex)
        {
            List<CParamSpotCheck> paramSpotCheck = mSpotCheck.GetSpotGroup();

            for (int i = 0; i < paramSpotCheck.Count; i++)
            {
                if (i == nGroupIndex)
                {
                    //if (tableLayoutPanel_SpotGroup.Controls.Count > i && tableLayoutPanel_SpotGroup.Controls[i] is Form_UCSpotCheckDataItem)
                    //{
                    //    mFormCurSpotItem = tableLayoutPanel_SpotGroup.Controls[i] as Form_UCSpotCheckDataItem;
                    //    mFormCurSpotItem.SetFunState(1);
                    //    mCurFormItemIndex = i;
                    //}
                    foreach(Form_UCSpotCheckDataItem item in tableLayoutPanel_SpotGroup.Controls)
                    {
                        CParamSpotCheck param = item.GetSpotCheckParam();
                        if (param != null && param.Index - 1 == i)
                        {
                            item.SetFunState(1);
                            mCurFormItemIndex = i;
                            mFormCurSpotItem = item;
                        }
                    }
                    mCurParamSpotCheck = paramSpotCheck[i];
                }
                else
                {
                    //if(tableLayoutPanel_SpotGroup.Controls.Count > i && tableLayoutPanel_SpotGroup.Controls[i]  != null)
                    //{
                    //    Form_UCSpotCheckDataItem item = tableLayoutPanel_SpotGroup.Controls[i] as Form_UCSpotCheckDataItem;
                    //    item.SetFunState(0);
                    //}    
                    foreach (Form_UCSpotCheckDataItem item in tableLayoutPanel_SpotGroup.Controls)
                    {
                        CParamSpotCheck param = item.GetSpotCheckParam();
                        if (param != null && param.Index - 1 == i)
                        {
                            item.SetFunState(0);
                            //mCurFormItemIndex = i;
                        }
                    }
                }

            }
            
        }

        private bool GetValueFromControlText()
        {
            try
            {
                mCurAxisX = double.Parse(textBox_AxisX.Text);
                mCurAxisY = double.Parse(textBox_AxisY.Text);
                mCurRowIndex = int.Parse(textBox_CurRow.Text);
                mCurColIndex = int.Parse(textBox_CurCol.Text);
            }
            catch(Exception ex)
            {
                MessageBox.Show("写入数据异常");
                return false;
            }
            return true;
        }

        private bool SetValueToControlText()
        {
            try
            {
                textBox_AxisX.Text = mCurAxisX.ToString("f2");
                textBox_AxisY.Text = mCurAxisY.ToString("f2");
                textBox_CurRow.Text = mCurRowIndex.ToString();
                textBox_CurCol.Text = mCurColIndex.ToString();
            }
            catch (Exception ex)
            {
                //MessageBox.Show("写入数据异常");
                return false;
            }
            return true;
        }
        private void Button_SetCurGroup_Click(object sender, EventArgs e)
        {
            if(mFormCurSpotItem != null)
            {
                //
                GetValueFromControlText();//获取界面中的值
                mFormCurSpotItem.SetAxisParam(mCurAxisX, mCurAxisY, mCurImageRowOffset, mCurImageColOffset, mCurRowIndex, mCurColIndex);
                //设置完直接切到下一组
                if(tableLayoutPanel_SpotGroup.Controls.Count > 0)
                {
                    int formIndex = 0;
                    if (mCurFormItemIndex == tableLayoutPanel_SpotGroup.Controls.Count - 1)
                    {
                        formIndex = 0; 
                    }
                    else
                    {
                        formIndex = mCurFormItemIndex + 1;
                    }
                    SetCurGroupControl(formIndex);
                }               
            }
        }

        //Map图选中委托选中绑定函数
        public void WaferSelect(TwoDIndex dIndex)
        {
            if (mChipInfoGroup == null) return;
            //return;
            //获取当前选中晶粒信息,判断是否点击移动轴
            bool isMoveAxis = false;
            //if (mChipInfoGroup.GetLength(0) > dIndex.row)
            //{
            //    if (mChipInfoGroup.GetLength(1) > dIndex.col)
            //    {
                    ChipInfoBase CurChip = waferGrid.Map.m_wafer_chipdata.Find(s => (s.m_waferrow == dIndex.row && s.m_wafercol == dIndex.col));
                    //ChipInfo CurChip = mChipInfoGroup[dIndex.row, dIndex.col];
                    if(CurChip != null)
                    {
                        double axisR = CurChip.m_AxisRowlocal;
                        double axisC = CurChip.m_AxisCollocal;
                        if(axisR == 0 || axisC == 0 )
                        {
                           // return;
                        }
                        double offsetR = CurChip.m_row_Image;
                        double offsetC = CurChip.m_col_Image;
                        //double offsetRow = CurChip.
                        int RowIndwx = 0, ColIndex = 0;

                        CalRC(axisR, axisC, offsetR, offsetC, out RowIndwx, out ColIndex);
                        //刷新到界面中
                        mCurImageRowOffset = offsetR;
                        mCurImageColOffset = offsetC;
                        mCurAxisX = axisR;
                        mCurAxisY = axisC;
                        mCurRowIndex = RowIndwx;
                        mCurColIndex = ColIndex;
                        SetValueToControlText();

                    }
                    return;
            //    }
            //}         
        }

        private ChipInfo[,] ListConvertChipInfoArray(List<ChipInfo> ProbewaferChipdataList, ref TwoDIndex ProbeZeroOffset)
        {
            int m_wafer_min_row;
            int m_wafer_min_col;
            int m_wafer_max_row;
            int m_wafer_max_col;
            TwoDIndex originIndex = new TwoDIndex();
            ChipInfo[,] ChipInfoArray = null;
            try
            {
                m_wafer_max_row = ProbewaferChipdataList.Select(item => item.m_waferrow).Max();
                m_wafer_max_col = ProbewaferChipdataList.Select(item => item.m_wafercol).Max();
                m_wafer_min_row = ProbewaferChipdataList.Select(item => item.m_waferrow).Min();
                m_wafer_min_col = ProbewaferChipdataList.Select(item => item.m_wafercol).Min();

                originIndex.row = -m_wafer_min_row;
                originIndex.col = -m_wafer_min_col;

                ProbeZeroOffset = new TwoDIndex(originIndex.row, originIndex.col);

                int RowCount = m_wafer_max_row - m_wafer_min_row + 1;
                int ColCount = m_wafer_max_col - m_wafer_min_col + 1;

                ChipInfoArray = new ChipInfo[RowCount, ColCount];

                int r, c;
                for (int i = 0; i < ProbewaferChipdataList.Count; i++)
                {
                    r = ProbewaferChipdataList[i].m_waferrow + (int)originIndex.row; //代表列
                    c = ProbewaferChipdataList[i].m_wafercol + (int)originIndex.col; //da

                    ChipInfoArray[r, c] = ProbewaferChipdataList[i];
                    //ChipInfoArray[r, c].m_waferrow = r;
                    //ChipInfoArray[r, c].m_wafercol = c;

                }
            }
            catch (Exception ex)
            {

                MessageBox.Show("列表数据转换成数组异常");
            }

            return ChipInfoArray;
        }
        bool CalRC(double axisX, double axisY, double rowOffset, double colOffset, out int Row, out int Col)
        {
            Row = 0;
            Col = 0;
            try
            {
                CParamSysRecipe mSysRecipe = mSysRecipeParam;
                if (mSysRecipe != null)
                {
                    double rowOffsetT = 0;
                    double colOffsetT = 0;
                    if (rowOffset != 0)
                    {
                        rowOffsetT = (rowOffset - mSysRecipe.ImageHeight / 2) * mSysRecipe.PixelRate;
                    }
                    if(colOffset != 0)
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

                    Row = (int)((axisX - rowOffsetT - RowScanStartPoint) / RowScanStep);
                    Col = (int)((axisY - colOffsetT - ColumnScanStartPoint) / ColScanStep);

                    //double RowPos = RowScanStartPoint + RowIndex * RowScanStep * (int)Aixs0Orientation + rowOffset * (int)Aixs0Orientation;
                    //double ColPos = ColumnScanStartPoint + ColIndex * ColScanStep * (int)Aixs1Orientation + colOffset * (int)Aixs1Orientation;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                return false;
            }
            return true;
        }
        private void FormWaferSpotCheckEdit_Load(object sender, EventArgs e)
        {
            Init();
            
        }
        private void freeObj()
        {
            //移除所有绑定的委托对象
            for (int i = 0; i < tableLayoutPanel_SpotGroup.Controls.Count; i++)
            {
                if (tableLayoutPanel_SpotGroup.Controls[i] is Form_UCSpotCheckDataItem)
                {
                    Form_UCSpotCheckDataItem item = (Form_UCSpotCheckDataItem)tableLayoutPanel_SpotGroup.Controls[i];
                    //if(item.A_ControlSelect != null)
                    //{
                    //    item.A_ControlSelect -= GetCurGroupControl;
                    //}
                    A_SelectCurItem -= item.SelectCurItem;
                }
            }
        }
        private void FormWaferSpotCheckEdit_FormClosing(object sender, FormClosingEventArgs e)
        {
            if(A_SelectCurItem != null)
            {
                //移除所有绑定的委托对象
                //for(int i = 0;  i < tableLayoutPanel_SpotGroup.Controls.Count; i++)
                //{
                //    if(tableLayoutPanel_SpotGroup.Controls[i] is Form_UCSpotCheckDataItem)
                //    {
                //        Form_UCSpotCheckDataItem item = (Form_UCSpotCheckDataItem)tableLayoutPanel_SpotGroup.Controls[i];
                //        //if(item.A_ControlSelect != null)
                //        //{
                //        //    item.A_ControlSelect -= GetCurGroupControl;
                //        //}
                //        A_SelectCurItem -= item.SelectCurItem;
                //    }                  
                //}
                freeObj();
            }

        }
        private void FormWaferSpotCheckEdit_Shown(object sender, EventArgs e)
        {
           RefreshMap(mListChips);
        }

        private void Button_Save_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < tableLayoutPanel_SpotGroup.Controls.Count; i++)
            {
                if (tableLayoutPanel_SpotGroup.Controls[i] is Form_UCSpotCheckDataItem)
                {
                    Form_UCSpotCheckDataItem item = (Form_UCSpotCheckDataItem)tableLayoutPanel_SpotGroup.Controls[i];
                    item.Button_Set_Click(null, null);
                }
            }
        }

        private void Button_AddGroup_Click(object sender, EventArgs e)
        {
           
            List<CParamSpotCheck> paramCheck = mSpotCheck.GetSpotGroup();       
            CParamSpotCheck param = new CParamSpotCheck();
            paramCheck.Add(param);
            mSpotCheck.SetSpotGroup(paramCheck);


            int number = mSpotCheck.GetSpotGroup().Count;           
            //设置多一行，最后一行不进行显示使用
            tableLayoutPanel_SpotGroup.RowCount = number + 1;
            freeObj();
            tableLayoutPanel_SpotGroup.Controls.Clear();
            tableLayoutPanel_SpotGroup.RowStyles.Clear();
            for (int i = 0; i < paramCheck.Count; i++)
            {
                if (paramCheck[i] == null)
                    continue;
                Form_UCSpotCheckDataItem item = new Form_UCSpotCheckDataItem(i + 1, paramCheck[i], mSysRecipeParam, UpdateSpotGroupParam);
                int hight = item.Height;

                item.A_ControlSelect = GetCurGroupControl;//获取当前选中组别
                A_SelectCurItem += item.SelectCurItem;//主动切换组
                                                      //item.Text = i.ToString();
                                                      //item.TopLevel = false;
                                                      //item.Size = new Size(70, 30)
                                                      //item.Location = new Point(locaX , locaY + item.Height * i);

                tableLayoutPanel_SpotGroup.RowStyles.Add(new RowStyle(SizeType.Absolute, hight));//设置分割风格
                item.Dock = DockStyle.Fill;
                //item.Location = new System.Drawing.Point(3, hight * i + 10);
                item.Show();
                tableLayoutPanel_SpotGroup.Controls.Add(item, 0, i);
            }
            //设置第一行为当前行
            if(mCurFormItemIndex > number - 1)
            {
                mCurFormItemIndex = 0;
            }
            SetCurGroupControl(mCurFormItemIndex);
        }

        private void Button_DelGroup_Click(object sender, EventArgs e)
        {
            if(mCurParamSpotCheck == null)
            {
                MessageBox.Show("未选中组");
                return;
            }
            //mFormCurSpotItem 
            List<CParamSpotCheck> paramCheck = mSpotCheck.GetSpotGroup();
            int index = mCurParamSpotCheck.Index - 1;
            if(paramCheck.Count > index)
            {
                paramCheck.RemoveAt(index);
                mSpotCheck.SetSpotGroup(paramCheck);
            }
            int number = mSpotCheck.GetSpotGroup().Count;
            //设置多一行，最后一行不进行显示使用
            tableLayoutPanel_SpotGroup.RowCount = number + 1;
            freeObj();
            tableLayoutPanel_SpotGroup.Controls.Clear();
            tableLayoutPanel_SpotGroup.RowStyles.Clear();
            for (int i = 0; i < paramCheck.Count; i++)
            {
                if (paramCheck[i] == null)
                    continue;
                Form_UCSpotCheckDataItem item = new Form_UCSpotCheckDataItem(i + 1, paramCheck[i], mSysRecipeParam, UpdateSpotGroupParam);
                int hight = item.Height;

                item.A_ControlSelect = GetCurGroupControl;//获取当前选中组别
                A_SelectCurItem += item.SelectCurItem;//主动切换组
                                                      //item.Text = i.ToString();
                                                      //item.TopLevel = false;
                                                      //item.Size = new Size(70, 30)
                                                      //item.Location = new Point(locaX , locaY + item.Height * i);

                tableLayoutPanel_SpotGroup.RowStyles.Add(new RowStyle(SizeType.Absolute, hight));//设置分割风格
                item.Dock = DockStyle.Fill;
                //item.Location = new System.Drawing.Point(3, hight * i + 10);
                item.Show();
                tableLayoutPanel_SpotGroup.Controls.Add(item, 0, i);
            }
            //设置第一行为当前行
            if (mCurFormItemIndex > number - 1)
            {
                mCurFormItemIndex = 0;
            }
            SetCurGroupControl(mCurFormItemIndex);

        }
    }
}
