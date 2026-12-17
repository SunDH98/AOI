using D_AOISystem.Function.Measure;
using DataStructure;
using DataStructureBase;
using HalconDotNet;
using InspectDataSummary;
using Measurement;
using OrderNS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;
using WaferDisp;

namespace D_AOISystem
{
    public partial class FormMeasureManage : Form
    {
        public FormMeasureManage(MeasureParamManage param = null, Machine mc = null)
        {
            InitializeComponent();
            //Init (null, mc);
            this.mc = mc;
            this.m_MeasureParamManage = param;

        }
        public FormMeasureManage(WaferStatue ChipWaferStatue, Machine mc = null)
        {
            InitializeComponent();
            waferStatue = ChipWaferStatue;
            this.mc = mc;
            // Init (null, mc);    
        }
        public FormMeasureManage(WaferStatue ChipWaferStatue, string strFileRootPath, Machine mc = null)
        {
            InitializeComponent();
            waferStatue = ChipWaferStatue;
            this.mc = mc;
            //  Init (strFileRootPath, mc);
        }
        public FormMeasureManage(WaferStatue ChipWaferStatue, MeasureParamManage param, Machine mc = null)
        {
            InitializeComponent();
            waferStatue = ChipWaferStatue;
            m_MeasureParamManage = param;
            this.mc = mc;
            // Init (null, mc);
        }
        #region 用户参数
        public Action<List<string>> UpdateMeasureInspectMethType;

        private WaferStatue waferStatue = new WaferStatue();

        CMeasureManageProperty measureProperty = new CMeasureManageProperty();

        Machine mc = null;

        //当前选中的晶粒信息
        private ChipInfo m_CurChip = null;

        //输出编辑晶粒信息
        MeasureParamManage m_MeasureParamManage = null;

        //当前选中的参数组
        Function.Measure.CMeasureParam m_CurMeasureParam = null;


        //Map类型
        private enum eumWaferType
        {
            eumWaferOri,
        }
        #endregion
        private enum eumDataType
        {
            eumInt,
            eumDouble,
            eumString,
            eumBool,
        }
        //private struct stDataGridViewRowData
        //{
        //    int id;
        //    double row;
        //    double col;
        //}
        //需要根据配方更新参数
        public void Init(string strFileRootPath = null, Machine machine = null)
        {
            if (machine != null)
                mc = machine;
            waferGrid_Ori.SelectedChipChanged = WaferSelect;
            //wfg_back.SelectedChipChanged += WaferDetailBackShow;
            #region 生成圆饼图
            waferGrid_Ori.SetMapConfig(HW.Instance.mMapFormatSettingOri);
            LoadOriWaferFromFile();
            #endregion

            //加载配置参数
            if (null == m_MeasureParamManage)
            {
                string RootPath = HW.Instance.RecipeParam.RecipeParamPath;
                string curProjectPath = HW.Instance.RecipeParam.CurrentProject;
                m_MeasureParamManage = new MeasureParamManage(RootPath, curProjectPath, Measurement.InspectPlatType.量测);
                m_MeasureParamManage.SetSysParam(HW.Instance.systemParam.MeasureCameraPixPer, HW.Instance.systemParam.CameraDistX, HW.Instance.systemParam.CameraDistY);
            }
            //放在切换组响应函数中
            //measureProperty.pProperteParam = m_CurMeasureParam;
            //propertyGrid_GroupParam.SelectedObject = measureProperty;
            //初始化表格
            DataGridViewInt();

            return;
        }

        public void UpdateForm(MeasureParamManage param = null)
        {
            //this.mc = mc;
            this.m_MeasureParamManage = param;
            Init();
        }

        #region Map操作
        //加载map
        private bool LoadOriWaferFromFile()
        {
            bool bret = false;
            try
            {
                List<List<ChipInfo>> UnSortFinshChipInfoListFont = new List<List<ChipInfo>>();
                //string rstDir;
                //string[] files;
                //加载量测Map
                bret = MapFileOperator.ReadMeasureChipInfoList(HW.Instance.RecipeParam.RecipeParamPath, HW.Instance.RecipeParam.CurrentProject, out waferStatue.m_stfinshChipInfo.list_FontChipInfo);

                #region 正检数目统计
                if (waferStatue.m_stfinshChipInfo.list_FontChipInfo != null && waferStatue.m_stfinshChipInfo.list_FontChipInfo.Count > 0)
                {
                    double AllNum = 0, OKNum = 0, NGNum = 0;
                    new WaferMapOp().AddWaferPieBinArray(waferStatue.m_stfinshChipInfo.list_FontChipInfo, ref waferStatue.m_stfinshChipInfo.arry_FontChipInfo, out AllNum, out NGNum, out OKNum);

                }
                #endregion
                #region 正检圆饼图生成
                //3，生成圆饼图
                if (waferStatue.m_stfinshChipInfo.list_FontChipInfo.Count > 0)
                {
                    //生成正检圆饼图，并显示
                    WaferMapGen(waferStatue.m_stfinshChipInfo.list_FontChipInfo, eumWaferType.eumWaferOri);
                }
                #endregion
            }
            catch (Exception ex)
            {
                Log.Error("Error::加载原始MAP异常");
                Log.Exception(ex);
            }

            return bret;
        }
        //Map图选中委托选中绑定函数
        public void WaferSelect(TwoDIndex dIndex)
        {
            if (waferStatue.m_stfinshChipInfo.list_FontChipInfo != null)
            {
                m_CurChip = waferStatue.m_stfinshChipInfo.list_FontChipInfo.Find(s => (s.m_waferrow == dIndex.row && s.m_wafercol == dIndex.col));
                if (m_CurChip != null)
                {
                    int Axis0OrientateWorld = (int)HW.Instance.mCard.RowAxisImageDirection * (-1);
                    int Axis1OrientateWorld = (int)HW.Instance.mCard.ColumnAxisImageDirection * (1);
                    double ImgHeight = HW.Instance.CameraM.CameraList[0].config.ImageHeight;
                    double ImgWidth = HW.Instance.CameraM.CameraList[0].config.ImageWidth;

                    double PixelRate = HW.Instance.CameraM.CameraList[0].config.PixelRate;

                    double rowOffsetWorld = (m_CurChip.m_row_Image - ImgHeight / 2) * PixelRate;
                    double ColOffsetWorld = (m_CurChip.m_col_Image - ImgWidth / 2) * PixelRate;
                    double ImageHeihtMM = HW.Instance.CameraM.CameraList[0].config.ImageHeightMM;
                    double ImageWidthMM = HW.Instance.CameraM.CameraList[0].config.ImageWidthMM;
                    double RowScanStep = ImageHeihtMM - RecipeLibrary.RecipeData.Instance.waferParam.ChipRowDis * RecipeLibrary.RecipeData.Instance.waferParam.ChipOverLap * PixelRate;
                    double ColScanStep = ImageWidthMM - RecipeLibrary.RecipeData.Instance.waferParam.ChipColDis * RecipeLibrary.RecipeData.Instance.waferParam.ChipOverLap * PixelRate;
                    //wafer半径
                    double WaferChipRadius = 25.4 * RecipeLibrary.RecipeData.Instance.waferParam.WaferSize * RecipeLibrary.RecipeData.Instance.waferParam.EnlargeRate / 2;
                    double RowScanStartPointWorld = 0;
                    double ColumnScanStartPointWorld = 0;
                    if (HW.Instance.mCard.ImageRowAxis == 0 && HW.Instance.mCard.ImageColumnAxis == 1)
                    {
                        RowScanStartPointWorld = HW.Instance.mCard.CenterPointAixs0 - WaferChipRadius * (int)Axis0OrientateWorld;
                        ColumnScanStartPointWorld = HW.Instance.mCard.CenterPointAixs1 - WaferChipRadius * (int)Axis1OrientateWorld;
                    }
                    else
                    {
                        RowScanStartPointWorld = HW.Instance.mCard.CenterPointAixs1 - WaferChipRadius * (int)Axis0OrientateWorld;
                        ColumnScanStartPointWorld = HW.Instance.mCard.CenterPointAixs0 - WaferChipRadius * (int)Axis1OrientateWorld;
                    }
                    //起点


                    //计算坐标
                    double Row = m_CurChip.m_AxisRowlocal - (m_CurChip.m_RowIndex * RowScanStep) - rowOffsetWorld;
                    double Col = m_CurChip.m_AxisCollocal - (m_CurChip.m_ColIndex * ColScanStep) - ColOffsetWorld;

                    //实际移动的点坐标
                    double AxisRowWorld = RowScanStartPointWorld + rowOffsetWorld * Axis0OrientateWorld + m_CurChip.m_RowIndex * RowScanStep * Axis0OrientateWorld;
                    double AxisColWorld = ColumnScanStartPointWorld + ColOffsetWorld * Axis1OrientateWorld + m_CurChip.m_ColIndex * ColScanStep * Axis1OrientateWorld;

                    textBox_AxisX.Text = AxisRowWorld.ToString("f2");
                    textBox_AxisY.Text = AxisColWorld.ToString("f2");
                }
                return;
            }
            m_CurChip = null;
        }
        /// <summary>
        /// 根据输入的点数据和类型生成对应类型的MAP图
        /// </summary>
        /// <param name="listChips"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        private void WaferMapGen(List<ChipInfo> chips, eumWaferType type)
        {

            this.Invoke(new Action(() =>
          {
              switch (type)
              {
                  case eumWaferType.eumWaferOri:
                      waferGrid_Ori.Map = MapParse(chips);
                      break;
                  default:
                      waferGrid_Ori.Map = MapParse(chips);
                      break;
              }
          }));
            return;
        }
        /// <summary>
        /// 根据输入数据生成Map
        /// </summary>
        /// <param name="chips"></param>
        /// <returns></returns>
        /// <summary>
        /// 根据输入数据生成Map
        /// </summary>
        /// <param name="chips"></param>
        /// <returns></returns>
        private WaferMap MapParse(List<ChipInfo> chips)
        {
            WaferMap map = new WaferMap();
            map = new WaferMapOp().UpdateWaterMap(chips);
            return map;
        }

        #endregion

        #region 量测表格操作函数

        //表格表头
        private void DataGridViewHead()
        {

            dataGridView_MeasureMsg.Columns[0].HeaderCell.Value = "行坐标";
            dataGridView_MeasureMsg.Columns[1].HeaderCell.Value = "列坐标";
            dataGridView_MeasureMsg.Columns[2].HeaderCell.Value = "Bin";
            return;
        }
        //表格初始化
        private void DataGridViewInt()
        {
            //DataGridViewHead ();    
            //
            comboBox_MeasureGroup.Items.Clear();
            for (int i = 0; i < m_MeasureParamManage.m_measureManageParam.pListMeasureParam.Count; i++)
            {
                string strGroupName = m_MeasureParamManage.m_measureManageParam.pListMeasureParam[i].m_strGroupName;
                comboBox_MeasureGroup.Items.Add(strGroupName);
                UpdateGroupMapData(m_MeasureParamManage.m_measureManageParam.pListMeasureParam[i], 1);
            }
            if (comboBox_MeasureGroup.Items.Count > 0)
                comboBox_MeasureGroup.SelectedIndex = 0;
            CheckSampleEnable(m_MeasureParamManage.m_measureManageParam.IsSample);
            cbx_useAll.Checked = m_MeasureParamManage.m_measureManageParam.AllGroup;
        }
        //刷新表格
        private void DataGridViewRefresh(Function.Measure.CMeasureParam listMeasure)
        {
            dataGridView_MeasureMsg.Rows.Clear();
            for (int i = 0; i < listMeasure.m_listChip.Count; i++)
            {
                DataGridViewAdd(listMeasure.m_listChip[i]);
            }
            return;
        }
        //增加一行
        private bool DataGridViewAdd(ChipInfo t)
        {
            if (null == t) return false;
            //添加一组数据           
            string[] strData = { t.m_waferrow.ToString(), t.m_wafercol.ToString(), t.m_Bin.ToString() };
            dataGridView_MeasureMsg.Rows.Add(strData);

            return true;
        }
        //修改一行数据
        private bool DataGridViewEdit(ref ChipInfo t, out int index)
        {
            if (null == t)
            {
                index = -2;
                return false;
            }

            //获取当前选中行
            DataGridViewRow selectRow = dataGridView_MeasureMsg.CurrentRow;
            if (null == selectRow)
            {
                //未选中项
                index = -1;
                return false;
            }
            int nIndex = selectRow.Index;
            if (-1 == nIndex)
            {
                //未选中项
                index = -1;
                return false;
            }
            //int row = 0;
            //int.TryParse ((string)selectRow.Cells["Column_Row"].Value, out row);
            //int col = 0;
            //int.TryParse ((string)selectRow.Cells["Column_Col"].Value, out col);
            selectRow.Cells["Column_Row"].Value = t.m_waferrow;
            selectRow.Cells["Column_Col"].Value = t.m_wafercol;
            //t.m_waferrow = row;
            //t.m_wafercol = col;

            index = nIndex;
            return true;
        }
        //删除行
        private bool DataGridViewDelete(out int startindex, out int deletecount)
        {
            //获取当前选中行
            int nCount = dataGridView_MeasureMsg.SelectedRows.Count;
            int nNum = dataGridView_MeasureMsg.RowCount;
            deletecount = 0;
            if (0 >= nCount)
            {
                //未选中项
                startindex = -1;
                deletecount = 0;
                return false;
            }
            List<int> lselectIndex = new List<int>();
            for (int i = 0; i < nCount; i++)
            {
                lselectIndex.Add(dataGridView_MeasureMsg.SelectedRows[i].Index);
            }
            lselectIndex.Sort();

            startindex = lselectIndex[0];
            //List<int> la = new List<int> ();

            if (startindex >= nNum)
            {
                deletecount = nCount;
                return false;
            }
            deletecount = nCount;

            for (int i = nCount; i > 0; i--)
            {
                //从后往前删除,防止前面删除后索引的变化
                dataGridView_MeasureMsg.Rows.RemoveAt(dataGridView_MeasureMsg.SelectedRows[i - 1].Index);
            }
            return true;
        }

        private void DataGridViewSampleRefresh(CMeasureParam measure)
        {
            dataGridView_Sample.Rows.Clear();
            for (int i = 0; i < measure.m_SampleAxisParams.Count; i++)
            {
                DataGridViewSampleAdd(measure.m_SampleAxisParams[i]);
            }
        }
        private bool DataGridViewSampleAdd(CMeasureSampleAxisParam t)
        {
            if (null == t) return false;
            //添加一组数据
            string[] data = { t.AxisRow.ToString(), t.Num.ToString() };
            dataGridView_Sample.Rows.Add(data);
            return true;
        }
        private bool DataGridViewSampleEdit(ref CMeasureSampleAxisParam t, out int index)
        {
            if (null == t)
            {
                index = -2;
                return false;
            }
            //获取当前选中行
            DataGridViewRow selectRow = dataGridView_Sample.CurrentRow;
            if (null == selectRow)
            {
                //未选中项
                index = -1;
                return false;
            }
            int nIndex = selectRow.Index;
            if (-1 == nIndex)
            {
                //未选中项
                index = -1;
                return false;
            }
            selectRow.Cells["Column_SampleRegionIndex"].Value = t.AxisRow;
            selectRow.Cells["Column_SampleNum"].Value = t.Num;
            //int regionIndex = 0;
            //int.TryParse((string)selectRow.Cells["Column_SampleRegionIndex"].Value, out regionIndex);
            //int Num = 0;
            //int.TryParse((string)selectRow.Cells["Column_SampleNum"].Value, out  Num);
            //t.RegionIndex = regionIndex;
            //t.Num = Num;

            index = nIndex;
            return true;
        }
        private bool DataGridViewSampleDelete(out int startindex, out int deletecount)
        {
            //获取当前选中行
            int nCount = dataGridView_Sample.SelectedRows.Count;
            int nNum = dataGridView_Sample.RowCount;
            deletecount = 0;
            if (0 >= nCount)
            {
                //未选中项
                startindex = -1;
                deletecount = 0;
                return false;
            }
            List<int> lselectIndex = new List<int>();
            for (int i = 0; i < nCount; i++)
            {
                lselectIndex.Add(dataGridView_Sample.SelectedRows[i].Index);
            }
            lselectIndex.Sort();

            startindex = lselectIndex[0];
            //List<int> la = new List<int> ();

            if (startindex >= nNum)
            {
                deletecount = nCount;
                return false;
            }
            deletecount = nCount;

            for (int i = nCount; i > 0; i--)
            {
                //从后往前删除,防止前面删除后索引的变化
                dataGridView_Sample.Rows.RemoveAt(dataGridView_Sample.SelectedRows[i - 1].Index);
            }
            return true;
        }

        private bool CheckSampleEnable(bool isEnable)
        {
            checkBox_SampleEnable.Checked = isEnable;
            return true;
        }
        #endregion



        #region 表格操作事件
        //添加一项
        private void button_MeasureMsgAdd_Click(object sender, EventArgs e)
        {
            if (null == m_CurChip)
                return;
            if (null == m_CurMeasureParam)
                return;
            //for(int j = 0; j < m_MeasureParamManage.m_measureManageParam.pListMeasureParam.Count; j++)
            //{
            //    List<ChipInfo> chipTmp = m_MeasureParamManage.m_measureManageParam.pListMeasureParam[j].m_listChip;
            //    for (int i = 0; i < chipTmp.Count; i++)
            //    {            
            //        if (m_CurChip.m_waferrow == chipTmp[i].m_waferrow && m_CurChip.m_wafercol == chipTmp[i].m_wafercol)
            //        {
            //            MessageBox.Show ("已经存在晶粒信息!!");
            //            return;
            //        }
            //    }
            //}
            ChipInfo chipInfo = m_CurMeasureParam.m_listChip.Find(s => (s.m_waferrow == m_CurChip.m_waferrow && s.m_wafercol == m_CurChip.m_wafercol));
            if (chipInfo != null)
            {
                MessageBox.Show("已经存在晶粒信息!!");
                return;
            }

            int bin = m_CurMeasureParam.m_nGroupBin;
            m_CurChip.m_Bin = bin.ToString();
            bool isRet = DataGridViewAdd(m_CurChip);

            if (true == isRet)
            {
                if (m_CurMeasureParam != null)
                {
                    m_CurMeasureParam.m_listChip.Add(m_CurChip);
                    //设置该点Mapbin值
                    if (waferGrid_Ori != null && waferGrid_Ori.Map != null)
                    {
                        waferGrid_Ori.Map.SetBin(new TwoDIndex(m_CurChip.m_waferrow, m_CurChip.m_wafercol), m_CurChip.m_Bin);
                        waferGrid_Ori.UpdateMap();
                    }
                }
            }

            return;
        }
        //编辑修改一项
        private void button_MeasureMsgEdit_Click(object sender, EventArgs e)
        {
            //获取当前选中的行

            int nEditIndex = 0;

            if (null == m_CurMeasureParam)
                return;

            for (int j = 0; j < m_MeasureParamManage.m_measureManageParam.pListMeasureParam.Count; j++)
            {
                List<ChipInfo> chipTmp = m_MeasureParamManage.m_measureManageParam.pListMeasureParam[j].m_listChip;
                for (int i = 0; i < chipTmp.Count; i++)
                {
                    if (m_CurChip.m_waferrow == chipTmp[i].m_waferrow && m_CurChip.m_wafercol == chipTmp[i].m_wafercol)
                    {
                        MessageBox.Show("已经存在晶粒信息!!");
                        return;
                    }
                }
            }
            bool isRet = DataGridViewEdit(ref m_CurChip, out nEditIndex);
            //判断当前编辑表格的索引，并获取对应的晶粒信息
            ChipInfo chipSelect = null;
            if (m_CurMeasureParam.m_listChip.Count > nEditIndex && nEditIndex != -1)
            {
                chipSelect = m_CurMeasureParam.m_listChip[nEditIndex];
                chipSelect.m_waferrow = m_CurChip.m_waferrow;
                chipSelect.m_wafercol = m_CurChip.m_wafercol;
                chipSelect.m_Bin = m_CurChip.m_Bin;
            }
            else
            {
                //没有选中编辑项
                return;
            }

            if (chipSelect != null)
            {
                //更新晶粒信息
                waferGrid_Ori.Map.SetBin(new TwoDIndex(chipSelect.m_waferrow, chipSelect.m_wafercol), 1.ToString());
                //chipSelect.m_waferrow = m_CurChip.m_waferrow;
                //chipSelect.m_wafercol = m_CurChip.m_wafercol;
                waferGrid_Ori.Map.SetBin(new TwoDIndex(chipSelect.m_waferrow, chipSelect.m_wafercol), chipSelect.m_Bin);
                waferGrid_Ori.UpdateMap();
            }
            return;
        }
        //删除N项
        private void button_MeasureMsgDel_Click(object sender, EventArgs e)
        {
            int nDelIndex = 0, nCount = 0;
            bool isRet = DataGridViewDelete(out nDelIndex, out nCount);
            if (true == isRet)
            {
                for (int i = nDelIndex + nCount; i > nDelIndex; i--)
                {
                    waferGrid_Ori.Map.SetBin(new TwoDIndex(m_CurMeasureParam.m_listChip[i - 1].m_waferrow, m_CurMeasureParam.m_listChip[i - 1].m_wafercol), 1.ToString());
                    waferGrid_Ori.UpdateMap();
                    m_CurMeasureParam.m_listChip.RemoveAt(i - 1);

                }
            }
            return;
        }
        //双击添加/修改量测项
        private void dataGridView_MeasureMsg_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            return;
            ////获取当前选中行
            //DataGridViewRow selectRow = dataGridView_MeasureMsg.CurrentRow;
            //if (null == selectRow)
            //{
            //    //未选中项
            //    return;
            //}
            //int nIndex = selectRow.Index;
            //if (-1 == nIndex)
            //{
            //    //未选中项
            //    return;
            //}
            //if (m_MeasureParamManage.pListMeasureMethor.Count <= nIndex)
            //    return;
            //CMeasureParam mParamObj = m_MeasureParamManage.pListMeasureMethor[nIndex][0];

            //if(null != mParamObj.m_MeasureMethor)
            //{
            //    //编辑对象,需要根据当前晶粒点位修改保存路径
            //    VisionInspectPlat InspectPlat = (VisionInspectPlat)mParamObj.m_MeasureMethor;
            //    MeasureMent_Main formMeasure = new MeasureMent_Main (ref InspectPlat);
            //    formMeasure.ShowDialog ();
            //    formMeasure.Dispose ();

            //    //修改保存路径
            //    //string strProductPath = HW.Instance.RecipeParam.ProductBasePath;
            //    //string strCurrentProject = HW.Instance.RecipeParam.CurrentProject;
            //    //string strPosition = "DX_" + "0"+ "_0" ; //  第几组量测
            //    //InspectPlat.SetInspectPlatFilePath (strProductPath, strCurrentProject, InspectPlatType.量测, strPosition);

            //    mParamObj.m_MeasureMethor = InspectPlat;
            //    m_MeasureParamManage.pListMeasureMethor[nIndex][0] = mParamObj;
            //}
            //else
            //{
            //    //创建对象
            //    string strProductPath = HW.Instance.RecipeParam.ProductBasePath;
            //    string strCurrentProject = HW.Instance.RecipeParam.CurrentProject;
            //    string strPosition = "DX_" + "0_0"; //  第几组量测
            //    VisionInspectPlat InspectPlat = new VisionInspectPlat (strProductPath, strCurrentProject, InspectPlatType.量测, strPosition);
            //    MeasureMent_Main formMeasure = new MeasureMent_Main (ref InspectPlat);
            //    formMeasure.ShowDialog ();
            //    formMeasure.Dispose ();
            //    mParamObj.m_MeasureMethor = InspectPlat;
            //    m_MeasureParamManage.pListMeasureMethor[nIndex][0] = mParamObj;
            //}
        }
        //行添加时增加行号
        private void dataGridView_MeasureMsg_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            for (int i = 0; i < this.dataGridView_MeasureMsg.Rows.Count; i++)
            {
                dataGridView_MeasureMsg.Rows[i].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                dataGridView_MeasureMsg.Rows[i].HeaderCell.Value = (i + 1).ToString();
            }
        }
        //行删除时减少行号
        private void dataGridView_MeasureMsg_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            for (int i = 0; i < this.dataGridView_MeasureMsg.Rows.Count; i++)
            {
                dataGridView_MeasureMsg.Rows[i].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                dataGridView_MeasureMsg.Rows[i].HeaderCell.Value = (i + 1).ToString();
            }
        }
        private void Button_SampleAdd_Click(object sender, EventArgs e)
        {
            string axisX = textBox_AxisX.Text;
            string axisY = textBox_AxisY.Text;
            string num = textBox_Num.Text;
            double dAxisX = 0;
            double dAxisY = 0;
            int dNum = 1;
            double.TryParse(axisX, out dAxisX);
            double.TryParse(axisY, out dAxisY);
            int.TryParse(num, out dNum);

            dNum = Convert.ToInt16(num);//sunDH


            string[] data = new string[] { dAxisX.ToString(), dAxisY.ToString(), dNum.ToString() };
            dataGridView_Sample.Rows.Add(data);
            CMeasureSampleAxisParam measureSampleParam = new CMeasureSampleAxisParam(dAxisX, dAxisY, dNum);
            if (m_CurMeasureParam != null)
            {
                m_CurMeasureParam.m_SampleAxisParams.Add(measureSampleParam);
            }
            if (waferGrid_Ori != null && waferGrid_Ori.Map != null)
            {
                int BinX =(int)dAxisX;
                int BinY = Convert.ToInt16(dAxisY);
                waferGrid_Ori.Map.SetBin(new TwoDIndex(BinX , BinY ), m_CurChip.m_Bin);
                waferGrid_Ori.UpdateMap();
            }


        }

        private void Button_SampleEdit_Click(object sender, EventArgs e)
        {
            string axisX = textBox_AxisX.Text;
            string axisY = textBox_AxisY.Text;
            string num = textBox_Num.Text;
            double dAxisX = 0;
            double dAxisY = 0;
            int dNum = 1;
            double.TryParse(axisX, out dAxisX);
            double.TryParse(axisY, out dAxisY);
            int.TryParse(num, out dNum);
            DataGridViewRow selectRow = dataGridView_Sample.CurrentRow;
            if (selectRow != null && selectRow.Index != -1)
            {
                selectRow.Cells["Column_SampleAxisRow"].Value = dAxisX;
                selectRow.Cells["Column_SampleAxisCol"].Value = dAxisY;
                selectRow.Cells["Column_SampleNum"].Value = dNum;
                int index = selectRow.Index;
                if (m_CurMeasureParam.m_SampleAxisParams.Count > index && index != -1)
                {
                    CMeasureSampleAxisParam select = m_CurMeasureParam.m_SampleAxisParams[index];
                    select.AxisRow = dAxisX;
                    select.AxisCol = dAxisY;
                    select.Num = dNum;
                }
            }
        }

        private void Button_SampleDel_Click(object sender, EventArgs e)
        {
            string axisX = textBox_AxisX.Text;
            string axisY = textBox_AxisY.Text;
            string num = textBox_Num.Text;
            double dAxisX = 0;
            double dAxisY = 0;
            int dNum = 1;
            double.TryParse(axisX, out dAxisX);
            double.TryParse(axisY, out dAxisY);
            int.TryParse(num, out dNum);
            int nCount = dataGridView_Sample.SelectedRows.Count;
            int nNum = dataGridView_Sample.RowCount;
            int startindex = 0;
            if (nCount > 0)
            {
                List<int> lselectIndex = new List<int>();
                for (int i = 0; i < nCount; i++)
                {
                    lselectIndex.Add(dataGridView_Sample.SelectedRows[i].Index);
                }
                lselectIndex.Sort();
                startindex = lselectIndex[0];
                for (int i = nCount; i > 0; i--)
                {
                    //从后往前删除,防止前面删除后索引的变化
                    dataGridView_Sample.Rows.RemoveAt(dataGridView_Sample.SelectedRows[i - 1].Index);
                }
                for (int i = startindex + nCount; i > startindex; i--)
                {
                    m_CurMeasureParam.m_SampleAxisParams.RemoveAt(i - 1);
                }
            }
        }

        private void DataGridView_Sample_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            for (int i = 0; i < this.dataGridView_Sample.Rows.Count; i++)
            {
                dataGridView_Sample.Rows[i].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                dataGridView_Sample.Rows[i].HeaderCell.Value = (i + 1).ToString();
            }
        }

        private void DataGridView_Sample_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            for (int i = 0; i < this.dataGridView_Sample.Rows.Count; i++)
            {
                dataGridView_Sample.Rows[i].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                dataGridView_Sample.Rows[i].HeaderCell.Value = (i + 1).ToString();
            }
        }
        private void CheckBox_SampleEnable_CheckedChanged(object sender, EventArgs e)
        {
            m_MeasureParamManage.m_measureManageParam.IsSample = checkBox_SampleEnable.Checked;
        }

        #endregion

        #region 其他控件响应事件
        //进入相机参数设置界面
        private void button2_Click(object sender, EventArgs e)
        {
            //量测相机参数窗体
            FormMeasureParamSet formMeasureCameraParam = new FormMeasureParamSet(m_MeasureParamManage.m_measureManageParam.pMeasureSysParam, mc);
            if (mc != null)
            {
                mc.dispImage += formMeasureCameraParam.DispImageDetect;
                mc.dispImageMeasure += formMeasureCameraParam.DispImageMeasure;
            }

            HW.Instance.mCard.UpdatePosAction += formMeasureCameraParam.UpdateCardPos;

            formMeasureCameraParam.LoadOriWaferFromFile();//更新MAP
            if (DialogResult.OK == formMeasureCameraParam.ShowDialog())
            {

                m_MeasureParamManage.m_measureManageParam.pMeasureSysParam = formMeasureCameraParam.pMeasureParamSet;
            }
            if (mc != null)
            {
                mc.dispImage -= formMeasureCameraParam.DispImageDetect;
                mc.dispImageMeasure -= formMeasureCameraParam.DispImageMeasure;
            }
            HW.Instance.mCard.UpdatePosAction -= formMeasureCameraParam.UpdateCardPos;
            formMeasureCameraParam.Dispose();
            return;
        }
        //保存量测参数
        private void button_MeasureParamSet_Click(object sender, EventArgs e)
        {
            if (null != m_MeasureParamManage)
            {
                m_MeasureParamManage.Save();
                if (UpdateMeasureInspectMethType != null)
                {
                    UpdateMeasureInspectMethType(m_MeasureParamManage.GetMeasureInspectMethAllPointList());
                }
                double rate = 0, distX = 0, distY = 0;
                m_MeasureParamManage.GetSysParam(ref rate, ref distX, ref distY);
                HW.Instance.systemParam.MeasureCameraPixPer = rate;
                HW.Instance.systemParam.CameraDistX = distX;
                HW.Instance.systemParam.CameraDistY = distY;
                //HW.Save();//主动保存一次
            }
            if (DialogResult.OK == MessageBox.Show("是否保存编辑原始档案", "提示", MessageBoxButtons.OKCancel))
            {
                //从Map中获取晶粒信息
                List<ChipInfoBase> waferBase = waferGrid_Ori.Map.m_wafer_chipdata;
                List<ChipInfo> waferOri = new List<ChipInfo>();

                List<ChipInfo> waferMeasure = new List<ChipInfo>();
                GetChipInfo(waferBase, waferStatue.m_stfinshChipInfo.list_FontChipInfo, 1, out waferOri, out waferMeasure);//原始Map

                //MapFileOperator.WriteChipInfoList(HW.Instance.RecipeParam.ProductBasePath, HW.Instance.RecipeParam.CurrentProject, waferOri);
                MapFileOperator.WriteMeasureChipInfoList(HW.Instance.RecipeParam.RecipeParamPath, HW.Instance.RecipeParam.CurrentProject, waferMeasure);
            }
        }
        #endregion
        //
        private void button_LoadMap_Click(object sender, EventArgs e)
        {
            m_MeasureParamManage.Load();
            bool bret = LoadOriWaferFromFile();
            DataGridViewInt();
            if (bret == false)
            {
                MessageBox.Show("Map加载异常");
            }
        }

        private void button_AutoFocus_Click(object sender, EventArgs e)
        {
            if (m_CurMeasureParam == null)
                return;
            //需要更新配方的对焦点位
            CMeasureParam mParamObj = m_CurMeasureParam;
            MeasureAutoFocusManage autoFocusManage = null;
            if (mParamObj.m_AutoFocusMethor == null)
                autoFocusManage = new MeasureAutoFocusManage(RecipeLibrary.RecipeData.Instance.recipeBasic.MeasureFocusPos);
            else
                autoFocusManage = mParamObj.m_AutoFocusMethor;
            FormAutoFocusMeasure formAutoFocus = new FormAutoFocusMeasure(autoFocusManage);
            if (formAutoFocus.ShowDialog() == DialogResult.OK)
            {
                mParamObj.m_AutoFocusMethor = formAutoFocus.FocusManage;
            }
            if (formAutoFocus != null)
            {
                formAutoFocus.Dispose();
            }
        }
        private void button_MeasureItem_Click(object sender, EventArgs e)
        {
            if (m_CurMeasureParam == null)
                return;
            CMeasureParam mParamObj = m_CurMeasureParam;
            Measurement.InspectSystemParam sysParam = new Measurement.InspectSystemParam();
            sysParam.CamerePixRatio = HW.Instance.CameraM.CameraList.Count > 0 ? HW.Instance.CameraM.CameraList[0].config.PixelRate : 0.00107;
            sysParam.MeasureSystemScale = HW.Instance.systemParam.MeasureCameraPixPer;
            if (null != mParamObj.m_MeasureMethor)
            {
                //编辑对象,需要根据当前晶粒点位修改保存路径
                string strProductPath = HW.Instance.RecipeParam.RecipeParamPath;
                string strCurrentProject = HW.Instance.RecipeParam.CurrentProject;
                string strPosition = mParamObj.m_strGroupName;

                if (mParamObj.m_nEnableFunction != CMeasureParam.MeasureFunctionModel.Inspect)
                {
                    if (mParamObj.m_MeasureMethor is VisionInspectPlat)
                    {
                        VisionInspectPlat obj = mParamObj.m_MeasureMethor as VisionInspectPlat;
                        obj.DisposeData();
                        VisionInspectPlat InspectPlat = new VisionInspectPlat(strProductPath, strCurrentProject, InspectPlatType.量测, strPosition);
                        InspectPlat.SetSystemParam(sysParam);
                        MeasureMent_Main formMeasure = new MeasureMent_Main(ref InspectPlat);
                        formMeasure.ShowDialog();
                        formMeasure.Dispose();
                        mParamObj.m_MeasureMethor = InspectPlat;
                    }
                    else
                    {
                        InspectionSystem.VisionInspectPlat obj = mParamObj.m_MeasureMethor as InspectionSystem.VisionInspectPlat;
                        obj.DisposeData();
                        //如果当前的检测项不是量测对象，则创建一个量测对象
                        VisionInspectPlat InspectPlat = new VisionInspectPlat(strProductPath, strCurrentProject, InspectPlatType.量测, strPosition);
                        InspectPlat.SetSystemParam(sysParam);
                        MeasureMent_Main formMeasure = new MeasureMent_Main(ref InspectPlat);
                        formMeasure.ShowDialog();
                        formMeasure.Dispose();
                        mParamObj.m_MeasureMethor = InspectPlat;
                    }
                }
                else
                {
                    string inspectionBasePath = strProductPath + "\\" + strCurrentProject + "\\" + InspectPlatType.量测.ToString();
                    string inspectionProject = strPosition;
                    if (mParamObj.m_MeasureMethor is InspectionSystem.VisionInspectPlat)
                    {
                        InspectionSystem.VisionInspectPlat obj = mParamObj.m_MeasureMethor as InspectionSystem.VisionInspectPlat;
                        obj.DisposeData();
                        InspectionSystem.FormInspectPlats formInspect = new InspectionSystem.FormInspectPlats(inspectionProject, inspectionBasePath, null);
                        formInspect.ShowDialog();
                        formInspect.Dispose();
                        InspectionSystem.VisionInspectPlat InspectPlat = new InspectionSystem.VisionInspectPlat(inspectionBasePath, inspectionProject, InspectionSystem.InspectPlatType.正检);
                        mParamObj.m_MeasureMethor = InspectPlat;
                    }
                    else
                    {
                        VisionInspectPlat obj = mParamObj.m_MeasureMethor as VisionInspectPlat;
                        obj.DisposeData();
                        //配置量测的复检项
                        //string inspectionBasePath = strProductPath + "\\" + strCurrentProject + InspectPlatType.量测.ToString();
                        //string inspectionProject = strPosition;
                        InspectionSystem.FormInspectPlats formInspect = new InspectionSystem.FormInspectPlats(inspectionProject, inspectionBasePath, null);
                        formInspect.ShowDialog();
                        formInspect.Dispose();
                        InspectionSystem.VisionInspectPlat InspectPlat = new InspectionSystem.VisionInspectPlat(inspectionBasePath, inspectionProject, InspectionSystem.InspectPlatType.正检);
                        mParamObj.m_MeasureMethor = InspectPlat;
                    }
                }
                m_CurMeasureParam = mParamObj;
            }
            else
            {
                //创建对象
                string strProductPath = HW.Instance.RecipeParam.RecipeParamPath;
                string strCurrentProject = HW.Instance.RecipeParam.CurrentProject;
                string strPosition = mParamObj.m_strGroupName;
                if (mParamObj.m_nEnableFunction != CMeasureParam.MeasureFunctionModel.Inspect)
                {
                    VisionInspectPlat InspectPlat = new VisionInspectPlat(strProductPath, strCurrentProject, InspectPlatType.量测, strPosition);
                    InspectPlat.SetSystemParam(sysParam);
                    MeasureMent_Main formMeasure = new MeasureMent_Main(ref InspectPlat);
                    formMeasure.ShowDialog();
                    formMeasure.Dispose();
                    mParamObj.m_MeasureMethor = InspectPlat;
                }
                else
                {
                    //配置量测的复检项
                    string inspectionBasePath = strProductPath + "\\" + strCurrentProject + InspectPlatType.量测.ToString();
                    string inspectionProject = strPosition;
                    InspectionSystem.FormInspectPlats formInspect = new InspectionSystem.FormInspectPlats(HW.Instance.RecipeParam.CurrentProject, inspectionProject, null);
                    formInspect.ShowDialog();
                    formInspect.Dispose();
                    InspectionSystem.VisionInspectPlat InspectPlat = new InspectionSystem.VisionInspectPlat(inspectionBasePath, inspectionProject, InspectionSystem.InspectPlatType.正检);
                    mParamObj.m_MeasureMethor = InspectPlat;
                }

                m_CurMeasureParam = mParamObj;
            }
        }
        #region 晶粒数据列表操作
        //添加一组参数
        private bool AddMeasurePoint(List<CMeasureParam> listMeasure, CMeasureParam t)
        {
            try
            {
                if (listMeasure == null)
                    listMeasure = new List<CMeasureParam>();
                listMeasure.Add(t);

            }
            catch (Exception e)
            {
                return false;
            }
            return true;
        }
        //删除参数
        private bool DeleteMeasurePoint(List<CMeasureParam> listMeasure, int startIndex, int deleteNum)
        {
            try
            {
                if (listMeasure == null)
                    return false;
                if (listMeasure.Count >= (startIndex + deleteNum))
                {
                    listMeasure.RemoveRange(startIndex, deleteNum);
                }
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }
        #endregion

        #region 组操作
        //添加一组参数并刷新控件
        private bool addGroup(CMeasureParam param)
        {
            try
            {
                AddMeasurePoint(m_MeasureParamManage.m_measureManageParam.pListMeasureParam, param);

                comboBox_MeasureGroup.Items.Add(param.m_strGroupName);
                if (comboBox_MeasureGroup.Items.Count >= m_MeasureParamManage.m_measureManageParam.pListMeasureParam.Count)
                    comboBox_MeasureGroup.SelectedIndex = m_MeasureParamManage.m_measureManageParam.pListMeasureParam.Count - 1; //切换到当前组

            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }
        /// <summary>
        /// 增加组操作
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button_AddGroup_Click(object sender, EventArgs e)
        {
            //获取当前设置的bin;
            string strBin = textBox_GroupBin.Text;
            int bin = 0;
            int.TryParse(strBin, out bin);
            if (bin == 0 || bin == 1)
            {
                MessageBox.Show("Bin值不能为0或1");
                return;
            }
            //实时获取当前MAP的信息
            //晶粒数据
            List<ChipInfoBase> waferData = waferGrid_Ori.Map.m_wafer_chipdata;
            List<ChipInfo> waferFind = GetChipFromBin(waferData, bin);
            if (waferFind != null)
            {
                //if (waferFind.Count > 0)
                //{
                //控件增加一列，并把当前选择项选择为当前参数
                int nNum = comboBox_MeasureGroup.Items.Count;
                string strGroupName = "CDX" + (nNum + 1).ToString();
                //控件添加一列
                //判断bin值是否存在
                //comboBox_MeasureGroup.Items.Add (strGroupName);
                for (int i = 0; i < m_MeasureParamManage.m_measureManageParam.pListMeasureParam.Count; i++)
                {
                    ChipInfo chiptmp = m_MeasureParamManage.m_measureManageParam.pListMeasureParam[i].m_listChip.Find(s => s.m_Bin == bin.ToString());
                    if (chiptmp != null)
                    {
                        //已经存在
                        return;
                    }
                }
                CMeasureParam param = new CMeasureParam();
                param.m_nGroupBin = bin;
                param.m_strGroupName = strGroupName;
                param.m_listChip = waferFind;

                addGroup(param);
                //}
            }
            return;
        }
        //删除一组
        private void button_DeleteGroup_Click(object sender, EventArgs e)
        {
            int index = comboBox_MeasureGroup.SelectedIndex;
            comboBox_MeasureGroup.Items.RemoveAt(index);
            if (m_MeasureParamManage.m_measureManageParam.pListMeasureParam.Count > index)
            {
                UpdateGroupMapData(m_MeasureParamManage.m_measureManageParam.pListMeasureParam[index], 0);//把对应的Map点Bin值更新为1
                m_MeasureParamManage.m_measureManageParam.pListMeasureParam.RemoveAt(index);
            }
            //更新当前参数为第一个参数
            if (comboBox_MeasureGroup.Items.Count > 0)
            {
                comboBox_MeasureGroup.SelectedIndex = 0;
            }
            else
            {
                m_CurMeasureParam = null;
            }
        }
        //组别更新操作
        private void comboBox_MeasureGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            //获取当前选中的组别
            int index = comboBox_MeasureGroup.SelectedIndex;
            if (m_MeasureParamManage.m_measureManageParam.pListMeasureParam.Count > index && index != -1)
            {
                m_CurMeasureParam = m_MeasureParamManage.m_measureManageParam.pListMeasureParam[index];//获取当前组别
                DataGridViewRefresh(m_CurMeasureParam);//刷新表格当前组数据
                //UpdateOffsetXYA (m_CurMeasureParam);//刷新TextBox显示数据
                DataGridViewSampleRefresh(m_CurMeasureParam);
                textBox_GroupBin.Text = m_CurMeasureParam.m_nGroupBin.ToString();

                measureProperty.pProperteParam = m_CurMeasureParam;
                propertyGrid_GroupParam.SelectedObject = measureProperty;
                propertyGrid_GroupParam.Refresh();
            }
        }

        #endregion
        //从基础chip中获取bin
        private List<ChipInfo> GetChipFromBin(List<ChipInfoBase> waferData, int bin)
        {
            List<ChipInfo> waferInfo = null;
            try
            {
                //从Map中获取Chip
                //List<ChipInfoBase> waferData = waferGrid_Ori.Map.m_wafer_chipdata;
                List<ChipInfo> wafer = GetChipInfo(waferData);
                if (wafer != null)
                {
                    waferInfo = wafer.FindAll(s => s.m_Bin == bin.ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                //return waferInfo;
            }
            return waferInfo;
        }
        //把基础chipBase转成chip
        private List<ChipInfo> GetChipInfo(List<ChipInfoBase> waferData)
        {

            List<ChipInfo> waferInfo = new List<ChipInfo>();
            for (int i = 0; i < waferData.Count; i++)
            {
                if (waferData[i] == null)
                    continue;
                ChipInfo chip = new ChipInfo();
                chip.m_Bin = waferData[i].m_Bin;
                chip.m_AxisRowlocal = waferData[i].m_AxisRowlocal;
                chip.m_AxisCollocal = waferData[i].m_AxisCollocal;
                chip.m_waferrow = waferData[i].m_waferrow;
                chip.m_wafercol = waferData[i].m_wafercol;
                chip.Mcol_Pos = waferData[i].Mrow_Pos;
                chip.Mrow_Pos = waferData[i].Mcol_Pos;

                waferInfo.Add(chip);
            }
            return waferInfo;
        }

        private void GetChipInfo(List<ChipInfoBase> waferBase, List<ChipInfo> waferData, int OriBin, out List<ChipInfo> OriChip, out List<ChipInfo> MeasureChip)
        {
            OriChip = new List<ChipInfo>();
            MeasureChip = new List<ChipInfo>();
            for (int i = 0; i < waferBase.Count; i++)
            {
                if (waferBase[i] == null)
                    continue;
                bool isUpdateBin = true;

                if (waferBase[i] != null)
                {
                    if (waferBase[i].m_Bin == "0")
                    {
                        //chiptmp.m_Bin = 0;//BIN值为0则把对象设为NULL
                        continue;
                    }

                    ChipInfo chiptmp = new ChipInfo();
                    chiptmp.Mcol_Pos = waferBase[i].Mcol_Pos;
                    chiptmp.Mrow_Pos = waferBase[i].Mrow_Pos;
                    chiptmp.m_AoiBin = waferBase[i].m_AoiBin;
                    chiptmp.m_AxisCollocal = waferBase[i].m_AxisCollocal;
                    chiptmp.m_AxisRowlocal = waferBase[i].m_AxisRowlocal;
                    chiptmp.m_Bin = waferBase[i].m_Bin;
                    chiptmp.m_wafercol = waferBase[i].m_wafercol;
                    chiptmp.m_waferrow = waferBase[i].m_waferrow;
                    chiptmp.NGRegionColor = waferBase[i].NGRegionColor;
                    chiptmp.m_ProbeBin = waferBase[i].m_ProbeBin;
                    chiptmp.m_RowIndex = waferBase[i].m_RowIndex;
                    chiptmp.m_ColIndex = waferBase[i].m_ColIndex;
                    MeasureChip.Add(chiptmp);

                    ChipInfo chipori = new ChipInfo();
                    chipori.Mcol_Pos = waferBase[i].Mcol_Pos;
                    chipori.Mrow_Pos = waferBase[i].Mrow_Pos;
                    chipori.m_AoiBin = waferBase[i].m_AoiBin;
                    chipori.m_AxisCollocal = waferBase[i].m_AxisCollocal;
                    chipori.m_AxisRowlocal = waferBase[i].m_AxisRowlocal;
                    if (waferBase[i].m_Bin == "0")
                    {
                        //chiptmp.m_Bin = 0;//BIN值为0则把对象设为NULL
                        continue;
                    }
                    else
                    {
                        chipori.m_Bin = OriBin.ToString();
                    }
                    chipori.m_wafercol = waferBase[i].m_wafercol;
                    chipori.m_waferrow = waferBase[i].m_waferrow;
                    chipori.NGRegionColor = waferBase[i].NGRegionColor;
                    chipori.m_ProbeBin = waferBase[i].m_ProbeBin;
                    OriChip.Add(chipori);
                }
                //    ChipInfo chip = waferData.Find(s => (s.m_waferrow == waferBase[i].m_waferrow && s.m_wafercol == waferBase[i].m_wafercol));

                //if (chip != null)
                //{
                //    //chip.m_Bin = waferData[i].m_Bin;
                //    //chip.m_AxisRowlocal = waferData[i].m_AxisRowlocal;
                //    //chip.m_AxisCollocal = waferData[i].m_AxisCollocal;
                //    //chip.m_waferrow = waferData[i].m_waferrow;
                //    //chip.m_wafercol = waferData[i].m_wafercol;
                //    //chip.Mcol_Pos = waferData[i].Mrow_Pos;
                //    //chip.Mrow_Pos = waferData[i].Mcol_Pos;
                //    chip.m_Bin = waferBase[i].m_Bin;//需要保存设置的Bin值
                //    MeasureChip.Add(chip);

                //    ChipInfo chiptmp = new ChipInfo();
                //    if(waferBase[i].m_Bin == 0)
                //    {
                //        //chiptmp.m_Bin = 0;//BIN值为0则把对象设为NULL
                //        continue;
                //    }
                //    else
                //    {
                //        chiptmp.m_Bin = OriBin;
                //    }

                //    chiptmp.m_AxisRowlocal = chip.m_AxisRowlocal;
                //    chiptmp.m_AxisCollocal = chip.m_AxisCollocal;
                //    chiptmp.m_waferrow = chip.m_waferrow;
                //    chiptmp.m_wafercol = chip.m_wafercol;
                //    chiptmp.Mcol_Pos = chip.Mrow_Pos;
                //    chiptmp.Mrow_Pos = chip.Mcol_Pos;
                //    chiptmp.m_ColIndex = chip.m_ColIndex;
                //    chiptmp.m_col_Image = chip.m_col_Image;
                //    chiptmp.m_RowIndex = chip.m_RowIndex;
                //    chiptmp.m_row_Image = chip.m_row_Image;                    
                //    OriChip.Add(chiptmp);
                //}            
                //else
                //{
                //    if(waferBase[i] != null)
                //    {
                //        ChipInfo chiptmp = new ChipInfo ();                       
                //        chiptmp.Mcol_Pos = waferBase[i].Mcol_Pos;
                //        chiptmp.Mrow_Pos = waferBase[i].Mrow_Pos;
                //        chiptmp.m_AoiBin = waferBase[i].m_AoiBin;
                //        chiptmp.m_AxisCollocal = waferBase[i].m_AxisCollocal;
                //        chiptmp.m_AxisRowlocal = waferBase[i].m_AxisRowlocal;
                //        chiptmp.m_Bin = waferBase[i].m_Bin;
                //        chiptmp.m_wafercol = waferBase[i].m_wafercol;
                //        chiptmp.m_waferrow = waferBase[i].m_waferrow;
                //        chiptmp.NGRegionColor = waferBase[i].NGRegionColor;
                //        chiptmp.m_ProbeBin = waferBase[i].m_ProbeBin;
                //        MeasureChip.Add (chiptmp);
                //        ChipInfo chipori = new ChipInfo ();
                //        chipori.Mcol_Pos = waferBase[i].Mcol_Pos;
                //        chipori.Mrow_Pos = waferBase[i].Mrow_Pos;
                //        chipori.m_AoiBin = waferBase[i].m_AoiBin;
                //        chipori.m_AxisCollocal = waferBase[i].m_AxisCollocal;
                //        chipori.m_AxisRowlocal = waferBase[i].m_AxisRowlocal;
                //        if (waferBase[i].m_Bin == 0)
                //        {
                //            //chiptmp.m_Bin = 0;//BIN值为0则把对象设为NULL
                //            continue;
                //        }
                //        else
                //        {
                //            chiptmp.m_Bin = OriBin;
                //        }
                //        chipori.m_wafercol = waferBase[i].m_wafercol;
                //        chipori.m_waferrow = waferBase[i].m_waferrow;
                //        chipori.NGRegionColor = waferBase[i].NGRegionColor;
                //        chipori.m_ProbeBin = waferBase[i].m_ProbeBin;
                //        OriChip.Add (chipori);
                //    }
                //}    
            }
            return;
        }

        //刷新一组数据的Map,mode = 0 为删除操作，mode = 1为增加操作
        private void UpdateGroupMapData(Function.Measure.CMeasureParam obj, int mode)
        {
            try
            {
                if (obj == null) return;
                switch (mode)
                {
                    case 0:
                        for (int i = 0; i < obj.m_listChip.Count; i++)
                        {
                            ChipInfo info = obj.m_listChip[i];
                            waferGrid_Ori.Map.SetBin(new TwoDIndex(info.m_waferrow, info.m_wafercol), 1.ToString());
                        }
                        waferGrid_Ori.UpdateMap();
                        break;
                    case 1:
                        for (int i = 0; i < obj.m_listChip.Count; i++)
                        {
                            ChipInfo info = obj.m_listChip[i];
                            waferGrid_Ori.Map.SetBin(new TwoDIndex(info.m_waferrow, info.m_wafercol), info.m_Bin);
                        }
                        waferGrid_Ori.UpdateMap();
                        break;
                    default:
                        break;
                }
                return;
            }
            catch (Exception ex)
            {
                // MessageBox.Show(ex.ToString());     
                Log.Error("Error::设置复检MAP图BIN值异常");
                Log.Exception(ex);
            }

        }

        private void UpdateOffsetXYA(CMeasureParam obj)
        {
            //textBox_GroupOffsetX.Text = obj.m_OffsetX.ToString ();
            //textBox_GroupOffsetY.Text = obj.m_OffsetY.ToString ();
            //textBox_GroupOffsetA.Text = obj.m_OffsetA.ToString ();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //double dOffsetX = double.Parse (textBox_GroupOffsetX.Text);
            //double dOffsetY = double.Parse (textBox_GroupOffsetY.Text);
            //double dOffsetA = double.Parse (textBox_GroupOffsetA.Text);
            //m_CurMeasureParam.m_OffsetX = dOffsetX;
            //m_CurMeasureParam.m_OffsetY = dOffsetY;
            //m_CurMeasureParam.m_OffsetA = dOffsetA;
        }
        public void DispImage(HObject img)
        {
            if (img != null)
            {
                if (img.IsInitialized() == true)
                {
                    hWindow_Final1.DispImage(img);
                }
            }
        }

        private void button_SetGroupProperty_Click(object sender, EventArgs e)
        {
            m_CurMeasureParam = measureProperty.pProperteParam;
        }

        private void button_RefreshGroup_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("是否删除已存在的组Bin值", "提示", MessageBoxButtons.YesNo))
            {
                if (waferStatue != null && waferStatue.m_stfinshChipInfo != null && waferStatue.m_stfinshChipInfo.arry_FontChipInfo.Length > 0)
                {
                    for (int i = 0; i < waferStatue.m_stfinshChipInfo.arry_FontChipInfo.GetLength(0); i++)
                    {
                        for (int j = 0; j < waferStatue.m_stfinshChipInfo.arry_FontChipInfo.GetLength(1); j++)
                        {
                            for (int m = 0; m < m_MeasureParamManage.m_measureManageParam.pListMeasureParam.Count; m++)
                            {
                                int bin = m_MeasureParamManage.m_measureManageParam.pListMeasureParam[m].m_nGroupBin;
                                if (waferStatue.m_stfinshChipInfo.arry_FontChipInfo[i, j] != null)
                                {
                                    if (waferStatue.m_stfinshChipInfo.arry_FontChipInfo[i, j].m_Bin == bin.ToString())
                                    {
                                        waferStatue.m_stfinshChipInfo.arry_FontChipInfo[i, j].m_Bin = 1.ToString();
                                        if (waferGrid_Ori != null && waferGrid_Ori.Map != null)
                                        {
                                            waferGrid_Ori.Map.SetBin(new TwoDIndex(waferStatue.m_stfinshChipInfo.arry_FontChipInfo[i, j].m_waferrow, waferStatue.m_stfinshChipInfo.arry_FontChipInfo[i, j].m_wafercol), waferStatue.m_stfinshChipInfo.arry_FontChipInfo[i, j].m_Bin);
                                            waferGrid_Ori.UpdateMap();
                                        }
                                    }

                                }
                            }
                        }
                    }

                }
            }
            for (int j = 0; j < m_MeasureParamManage.m_measureManageParam.pListMeasureParam.Count; j++)
            {
                List<ChipInfo> chipTmp = m_MeasureParamManage.m_measureManageParam.pListMeasureParam[j].m_listChip;
                for (int i = 0; i < chipTmp.Count; i++)
                {
                    //设置该点Mapbin值
                    if (waferGrid_Ori != null && waferGrid_Ori.Map != null)
                    {
                        waferGrid_Ori.Map.SetBin(new TwoDIndex(chipTmp[i].m_waferrow, chipTmp[i].m_wafercol), chipTmp[i].m_Bin);
                        waferGrid_Ori.UpdateMap();
                    }
                }
            }
        }

        private void cbx_useAll_CheckedChanged(object sender, EventArgs e)
        {
            m_MeasureParamManage.m_measureManageParam.AllGroup = cbx_useAll.Checked;
        }
    }

    class CMeasureManageProperty
    {

        private CMeasureParam m_MeasureParamProperte = new CMeasureParam();

        public CMeasureParam pProperteParam
        {
            get { return m_MeasureParamProperte; }
            set { m_MeasureParamProperte = value; }
        }

        [CategoryAttribute("复检组参数"), DisplayName("组Bin值")]
        public int pGroupBin
        {
            get { if (m_MeasureParamProperte == null) return 0; else return m_MeasureParamProperte.m_nGroupBin; }
            set { if (m_MeasureParamProperte != null) m_MeasureParamProperte.m_nGroupBin = value; }
        }
        [CategoryAttribute("复检组参数"), DisplayName("组名")]
        public string pGroupName
        {
            get { if (m_MeasureParamProperte == null) return ""; else return m_MeasureParamProperte.m_strGroupName; }
        }
        [CategoryAttribute("复检组参数"), DisplayName("检测方式")
        , Description("0为不启用过，1为量测，2为检测")]
        public CMeasureParam.MeasureFunctionModel pMeasureFunction
        {
            get { if (m_MeasureParamProperte == null) return 0; else return m_MeasureParamProperte.m_nEnableFunction; }
            set { if (m_MeasureParamProperte != null) m_MeasureParamProperte.m_nEnableFunction = value; }
        }
        [CategoryAttribute("复检组参数"), DisplayName("组移动偏移值X")]
        public double pMoveOffsetX
        {
            get { if (m_MeasureParamProperte == null) return 0; else return m_MeasureParamProperte.m_OffsetX; }
            set { if (m_MeasureParamProperte != null) m_MeasureParamProperte.m_OffsetX = value; }
        }
        [CategoryAttribute("复检组参数"), DisplayName("组移动偏移值Y")]
        public double pMoveOffsetY
        {
            get { if (m_MeasureParamProperte == null) return 0; else return m_MeasureParamProperte.m_OffsetY; }
            set { if (m_MeasureParamProperte != null) m_MeasureParamProperte.m_OffsetY = value; }
        }
        [CategoryAttribute("复检组参数"), DisplayName("组移动偏移值角度")]
        public double pMoveOffsetA
        {
            get { if (m_MeasureParamProperte == null) return 0; else return m_MeasureParamProperte.m_OffsetA; }
            set { if (m_MeasureParamProperte != null) m_MeasureParamProperte.m_OffsetA = value; }
        }
        [CategoryAttribute("复检组参数"), DisplayName("组测量补偿值X")]
        public double pMeasureOffsetX
        {
            get { if (m_MeasureParamProperte == null) return 0; else return m_MeasureParamProperte.m_MeasureOffsetX; }
            set { if (m_MeasureParamProperte != null) m_MeasureParamProperte.m_MeasureOffsetX = value; }
        }
        [CategoryAttribute("复检组参数"), DisplayName("组测量补偿值Y")]
        public double pMeasureOffsetY
        {
            get { if (m_MeasureParamProperte == null) return 0; else return m_MeasureParamProperte.m_MeasureOffsetY; }
            set { if (m_MeasureParamProperte != null) m_MeasureParamProperte.m_MeasureOffsetY = value; }
        }
        [CategoryAttribute("复检组参数"), DisplayName("组测量补偿值长度")]
        public double pMeasureOffsetDist
        {
            get { if (m_MeasureParamProperte == null) return 0; else return m_MeasureParamProperte.m_MeasureOffsetDist; }
            set { if (m_MeasureParamProperte != null) m_MeasureParamProperte.m_MeasureOffsetDist = value; }
        }

        [CategoryAttribute("标准值参数"), DisplayName("标准值Max")]
        public double StandardMax
        {
            get { if (m_MeasureParamProperte == null) return 0; else return m_MeasureParamProperte.m_StandardMax; }
            set { if (m_MeasureParamProperte != null) m_MeasureParamProperte.m_StandardMax = value; }
        }
        [CategoryAttribute("标准值参数"), DisplayName("标准值Min")]
        public double StandardMin
        {
            get { if (m_MeasureParamProperte == null) return 0; else return m_MeasureParamProperte.m_StandardMin; }
            set { if (m_MeasureParamProperte != null) m_MeasureParamProperte.m_StandardMin = value; }
        }
        [CategoryAttribute("标准值参数"), DisplayName("量测自检")]
        public bool StandardIsOpen
        {
            get { if (m_MeasureParamProperte == null) return false; else return m_MeasureParamProperte.m_StandardIsOpen; }
            set { if (m_MeasureParamProperte != null) m_MeasureParamProperte.m_StandardIsOpen = value; }
        }
        [CategoryAttribute("标准值参数"), DisplayName("自检次数")]
        public int StandardCount
        {
            get { if (m_MeasureParamProperte == null) return 0; else return m_MeasureParamProperte.m_StandardCount; }
            set { if (m_MeasureParamProperte != null) m_MeasureParamProperte.m_StandardCount = value; }
        }
    }

}