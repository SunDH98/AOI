using CameraFactory;
using DataStructure;
using DataStructureBase;
using HalconDotNet;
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

namespace D_AOISystem
{
    //计算亮相机的XY偏移
    public partial class FormMeasureParamSet : Form
    {
        public FormMeasureParamSet()
        {
            InitializeComponent ();
            Init ();
        }
        public FormMeasureParamSet(string strFilePath)
        {
            InitializeComponent ();
            Init (strFilePath);
        }
        public FormMeasureParamSet(Function.Measure.MeasureParamSet param)
        {
            InitializeComponent ();
            m_ParamSet = param;
            Init ();
        }
        public FormMeasureParamSet(Function.Measure.MeasureParamSet param, Machine machine)
        {
            InitializeComponent();
            m_ParamSet = param;
            Init();
            this.MachineObj = machine;
        }
        #region 用户参数
        Machine MachineObj;
        //属性表参数
        public CMeasureCustomerProperty measureProperty = new CMeasureCustomerProperty ();
        //检测点记录标志位
        private bool m_isRecordDetect = false;

        //记录检测点位信息
        private List<string> m_listRecordDetectPos = null;

        //量测点记录标志位
        private bool m_isRecordMeasure = false;
        //记录量测点位信息
        private List<string> m_listRecordMeasurePos = null;

        private Function.Measure.MeasureParamSet m_ParamSet = new Function.Measure.MeasureParamSet ();

        /// <summary>
        /// OPT光源控制对象窗体
        /// </summary>
        private OPTC.OPTCForm OPTCForm;
        //Wafer对象
        private InspectDataSummary.WaferStatue waferStatue = new InspectDataSummary.WaferStatue ();
        //Map对象
        WaferDisp.WaferMap m_map = new WaferDisp.WaferMap ();
        #endregion

        private bool Init(string strFilePath = null)
        {
            
            measureProperty.pMParamSet = m_ParamSet;
            propertyGrid1.SelectedObject = measureProperty;

            //初始化晶粒当前坐标
            WaferCurXAxis = 0;
            WaferCurYAxis = 0;
            WaferCurAAxis = 0;
            WaferCurXOffset = 0;
            WaferCurYOffset = 0;
            WaferCurAOffset = 0;

            //Map图
            waferGrid_Ori.SetMapConfig (HW.Instance.mMapFormatSettingOri);
            waferGrid_Ori.SelectedChipChanged = WaferSelect;

            if (OPTCForm == null)
            {
                OPTCForm = new OPTC.OPTCForm (HW.Instance.lightConfig);
                OPTCForm.FormBorderStyle = FormBorderStyle.None;
                OPTCForm.Dock = DockStyle.Fill;
                OPTCForm.TopLevel = false;
                OPTCForm.Show ();
            }   
                          
            if (null != strFilePath)
            {
                m_ParamSet.Load (strFilePath);
            }
            return true;
        }
        //加载map
        public bool LoadOriWaferFromFile()
        {
            bool bret = false;
            try
            {
                List<List<ChipInfo>> UnSortFinshChipInfoListFont = new List<List<ChipInfo>> ();
                //string rstDir;
                //string[] files;
                //加载量测Map
                bret = MapFileOperator.ReadChipInfoList (HW.Instance.RecipeParam.RecipeParamPath, HW.Instance.RecipeParam.CurrentProject, out waferStatue.m_stfinshChipInfo.list_FontChipInfo);

                #region 正检数目统计
                if (waferStatue.m_stfinshChipInfo.list_FontChipInfo != null && waferStatue.m_stfinshChipInfo.list_FontChipInfo.Count > 0)
                {
                    double AllNum = 0, OKNum = 0, NGNum = 0;
                    new WaferMapOp ().AddWaferPieBinArray (waferStatue.m_stfinshChipInfo.list_FontChipInfo, ref waferStatue.m_stfinshChipInfo.arry_FontChipInfo, out AllNum, out NGNum, out OKNum);
                }
                #endregion
                #region 正检圆饼图生成
                //3，生成圆饼图
                if (waferStatue.m_stfinshChipInfo.list_FontChipInfo.Count > 0)
                {
                    //生成正检圆饼图，并显示
                    WaferMapGen (waferStatue.m_stfinshChipInfo.list_FontChipInfo);
                }
                #endregion
            }
            catch (Exception ex)
            {
                MessageBox.Show (ex.ToString ());
            }

            return bret;
        }
        private void WaferMapGen(List<ChipInfo> chips)
        {

            //this.Invoke (new Action (() =>
            //{
                //WaferDisp.WaferMap map = new WaferDisp.WaferMap ();
                m_map.Dispose ();
                m_map = new WaferMapOp ().UpdateWaterMap (chips);
                waferGrid_Ori.Map = m_map;

            //}));
            return;
        }
        #region 属性访问器
        public Function.Measure.MeasureParamSet pMeasureParamSet
        {
            get {
                return m_ParamSet;
            }
            set {
                m_ParamSet = value;
            }
        }

        //晶粒当前坐标和移动的偏移值
        private double AxisX = 0;
        private double AxisY = 0;
        private double AxisZ = 0;
        private double AxisA = 0;
        private double WaferCurXAxis = 0;
        private double WaferCurYAxis = 0;
        private double WaferCurAAxis = 0;
        private double WaferCurXOffset = 0;
        private double WaferCurYOffset = 0;
        private double WaferCurAOffset = 0;
        #endregion

        #region  图片显示
        //检测图片显示
        public void DispImageDetect(HObject obj)
        {
            if (null != obj )
            {
                if (true == obj.IsInitialized())
                    {
                    hWindow_Final1.DispImage(obj);
                    }
            }                
        }
        //量测图片显示
        public void DispImageMeasure(HObject obj)
        {
            if (null != obj  )
            {
                if (true == obj.IsInitialized())
                {
                    hWindow_Final2.DispImage(obj);
                    
                 }                    
            }          
        }
        #endregion

        #region 控件操作事件
        private void button_RecordDetectPoint_Click(object sender, EventArgs e)
        {
            bool isRet = HW.Instance.mCard.GetCurPos (out m_listRecordDetectPos);
            if(true == isRet)
            {
                m_isRecordDetect = true;            
            }
            if(true == m_isRecordDetect && true == m_isRecordMeasure &&
                0 != m_listRecordDetectPos.Count  && 0 != m_listRecordMeasurePos.Count)
            {
                
                //计算两个相机的中点偏差
                if(DialogResult.OK ==  MessageBox.Show("是否重新计算偏移量!", "偏移量计算", MessageBoxButtons.OKCancel))
                {
                    double x = double.Parse (m_listRecordMeasurePos[0]) - double.Parse(m_listRecordDetectPos[0]);
                    double y = double.Parse (m_listRecordMeasurePos[1]) - double.Parse (m_listRecordDetectPos[1]);


                    if (HW.Instance.mCard.ImageRowAxis == 0 && HW.Instance.mCard.ImageColumnAxis == 1)
                    {
                        m_ParamSet.pRowOffset = x;
                        m_ParamSet.pColOffset = y;
                    }
                    else
                    {
                        m_ParamSet.pRowOffset = y;
                        m_ParamSet.pColOffset = x;
                    }

                    m_isRecordDetect = false;
                    //m_isRecordMeasure = false;

                    propertyGrid1.Refresh ();
                }
            }

            updatePos ();
        }

        private void button_RecordMeasurePoint_Click(object sender, EventArgs e)
        {
            bool isRet = HW.Instance.mCard.GetCurPos (out m_listRecordMeasurePos);
            if(true == isRet)
            {
                m_isRecordMeasure = true;               
            }
            
            if (true == m_isRecordDetect && true == m_isRecordMeasure &&
                0 != m_listRecordDetectPos.Count && 0 != m_listRecordMeasurePos.Count)
            {

                //计算两个相机的中点偏差
                if (DialogResult.OK == MessageBox.Show ("是否重新计算偏移量!", "偏移量计算", MessageBoxButtons.OKCancel))
                {
                    double x = double.Parse (m_listRecordMeasurePos[0]) - double.Parse (m_listRecordDetectPos[0]);
                    double y = double.Parse (m_listRecordMeasurePos[1]) - double.Parse (m_listRecordDetectPos[1]);

                    if (HW.Instance.mCard.ImageRowAxis == 0 && HW.Instance.mCard.ImageColumnAxis == 1)
                    {
                        m_ParamSet.pRowOffset = x;
                        m_ParamSet.pColOffset = y;
                    }
                    else
                    {
                        m_ParamSet.pRowOffset = y;
                        m_ParamSet.pColOffset = x;
                    }

                    //m_ParamSet.pRowOffset = x;
                    //m_ParamSet.pColOffset = y;

                    //m_isRecordDetect = false;
                    m_isRecordMeasure = false;
                    //propertyGrid1.Update();
                    propertyGrid1.Refresh ();
                }
            }

            updatePos ();
        }
        //更新所有相机当前位置信息
        private void updatePos()
        {
            updatePosDetect ();
            updatePosMeasure ();
        }
        //更新检测相机当前位置信息
        private void updatePosDetect()
        {
            textBox_RecordDetectPoint.Clear ();
            if (null == m_listRecordDetectPos)
            {
                for (int i = 0; i < 3; i++)
                {
                    textBox_RecordDetectPoint.AppendText ("0");
                    if (i != 3 - 1)
                    {
                        textBox_RecordDetectPoint.AppendText (",");
                    }
                }
                return;
            }
            if(0 == m_listRecordDetectPos.Count)
            {
                for (int i = 0; i < 3; i++)
                {
                    textBox_RecordDetectPoint.AppendText ("0");
                    if (i != 3 - 1)
                    {
                        textBox_RecordDetectPoint.AppendText (",");
                    }
                }
                return;
            }
            for (int i = 0; i < m_listRecordDetectPos.Count; i++)
            {
                textBox_RecordDetectPoint.AppendText (m_listRecordDetectPos[i].ToString ());
                if (i != m_listRecordDetectPos.Count - 1)
                {
                    textBox_RecordDetectPoint.AppendText (",");
                }
            }
            return;
        }
        //更新量测相机当前位置信息
        private void updatePosMeasure()
        {
            textBox_RecordMeasurePoint.Clear ();
            if (null == m_listRecordMeasurePos)
            {
                for (int i = 0; i < 3; i++)
                {
                    textBox_RecordMeasurePoint.AppendText ("0");
                    if (i != 3 - 1)
                    {
                        textBox_RecordMeasurePoint.AppendText (",");
                    }
                }
                return;
            }
            if (0 == m_listRecordMeasurePos.Count)
            {
                for (int i = 0; i < 3; i++)
                {
                    textBox_RecordMeasurePoint.AppendText ("0");
                    if (i != 3 - 1)
                    {
                        textBox_RecordMeasurePoint.AppendText (",");
                    }
                }
                return;
            }
            for (int i = 0; i < m_listRecordMeasurePos.Count; i++)
            {
                textBox_RecordMeasurePoint.AppendText (m_listRecordMeasurePos[i].ToString ());
                if (i != m_listRecordMeasurePos.Count - 1)
                {
                    textBox_RecordMeasurePoint.AppendText (",");
                }
            }
        }


        private void button_ContinueDetect_Click(object sender, EventArgs e)
        {
            if (HW.Instance.CameraM.CameraList.Count < 1)
            {
                MessageBox.Show("相机数量异常::数量_" + HW.Instance.CameraM.CameraList.Count.ToString());
                return;
            }

            if (button_ContinueDetect.Text == "检测相机连续取图")
            {
                HW.Instance.lightConfig.SetWorkMode(1);
                //HW.Instance.CameraM.CameraList[0].SetProperty(CameraProperty.TriggerMode, 0, CameraTriggerMode.ContinuousShot);
                //tsbtn_continueFont.Text = "采图中";
                MachineObj.StartFontContinueShot();
                button_ContinueDetect.Text = "采图中";
            }
            else if (button_ContinueDetect.Text == "采图中")
            {
                HW.Instance.lightConfig.SetWorkMode(2);
                HW.Instance.CameraM.CameraList[0].SetProperty(CameraProperty.TriggerMode, 0, CameraTriggerMode.ExternalTrigger);
                MachineObj.EndFontContinueShot();
                button_ContinueDetect.Text = "检测相机连续取图";
            }
        }

        private void button_SnapDetect_Click(object sender, EventArgs e)
        {
            if (button_ContinueDetect.Text == "采图中")
            {
                MessageBox.Show ("连续采图中，无法取单帧");
                return;
            }
            HW.Instance.lightConfig.SetWorkMode (1);
            //HW.Instance.lightConfig.ResSeq ();

            Thread.Sleep (100);
            double triggerparam = 0;
            CameraTriggerMode triggerModel = CameraTriggerMode.ContinuousShot;
            HW.Instance.CameraM.CameraList[HW.Instance.systemParam.MainCameraIndex].GetProperty(CameraProperty.TriggerMode, ref triggerparam, ref triggerModel);
            if (triggerModel != CameraTriggerMode.SoftTrigger)
                HW.Instance.CameraM.CameraList[HW.Instance.systemParam.MainCameraIndex].SetProperty(CameraProperty.TriggerMode, 0, CameraTriggerMode.SoftTrigger);
            HW.Instance.lightConfig.SoftTrigger (OPTC.LightGroupType.正检, 1);
            CameraFactory.ImageStruct imageStruct = HW.Instance.CameraM.CameraList[HW.Instance.systemParam.MainCameraIndex].TakePhoto();
            HW.Instance.lightConfig.TurnOffAll();
            HObject image = null;
            string errMsg = string.Empty;
            //Common.ImageDataOperator.CameraImageConvert(imageStruct, out image, ref errMsg);
            ImageConvertCenter.ImageConvertHelper.Instance.CameraImageConvert(HW.Instance.systemParam.MainCameraIndex, imageStruct, out image, out errMsg);
            Thread.Sleep (500);

            if (image == null )
            {
                    Log.Error(errMsg);
                    MessageBox.Show("采集图像数目异常:");
                    return;
                               
            }
            if (image != null)
            {
                hWindow_Final1.DispImage (image);
                image.Dispose();
            }
        }

        private void button_ContinueMeasure_Click(object sender, EventArgs e)
        {
            if (HW.Instance.CameraM.CameraList.Count < 2)
            {
                MessageBox.Show("相机数量异常::数量_" + HW.Instance.CameraM.CameraList.Count.ToString());
                return;
            }
            //if (button_ContinueMeasure.Text == "复检相机连续取图")
            //{

            //    HW.Instance.lightConfig.SetWorkMode (1);
            //    HW.Instance.lightConfig.SoftTrigger (OPTC.LightGroupType.量测, 1);
            //    HW.Instance.CameraM.CameraList[1].SetProperty (CameraProperty.TriggerMode, 0, CameraTriggerMode.ContinuousShot);
            //    button_ContinueMeasure.Text = "采图中";
            //}
            //else if (button_ContinueMeasure.Text == "采图中")
            //{
            //    HW.Instance.lightConfig.TurnOffAll();
            //    HW.Instance.lightConfig.SetWorkMode (2);                
            //    HW.Instance.CameraM.CameraList[1].SetProperty (CameraProperty.TriggerMode, 0, CameraTriggerMode.ExternalTrigger);
            //    button_ContinueMeasure.Text = "复检相机连续取图";
            //}
            if (button_ContinueMeasure.Text == "复检相机连续取图")
            {
                HW.Instance.lightConfig.SetWorkMode(1);
                //HW.Instance.CameraM.CameraList[0].SetProperty(CameraProperty.TriggerMode, 0, CameraTriggerMode.ContinuousShot);
                //tsbtn_continueFont.Text = "采图中";
                HW.Instance.lightConfig.SoftTrigger(OPTC.LightGroupType.量测, 1);
                MachineObj.StartMeasureContinueShot();
                button_ContinueMeasure.Text = "采图中";
            }
            else if (button_ContinueMeasure.Text == "采图中")
            {
                HW.Instance.lightConfig.SetWorkMode(2);
                HW.Instance.CameraM.CameraList[HW.Instance.systemParam.MeasureCameraIndex].SetProperty(CameraProperty.TriggerMode, 0, CameraTriggerMode.ExternalTrigger);
                MachineObj.EndMeasureContinueShot();
                button_ContinueMeasure.Text = "复检相机连续取图";
            }
        }

        private void button_SnapMeasure_Click(object sender, EventArgs e)
        {
            //return;

            if (button_ContinueMeasure.Text == "采图中")
            {
                MessageBox.Show ("连续采图中，无法取单帧");
                return;
            }
            HW.Instance.lightConfig.SetWorkMode(1);
            //OPT光控第一次切换模式时，第一次触发响应时间较长，需要先进行一次触发
            //HW.Instance.lightConfig.SortTrigger(1, 1);
            //Thread.Sleep(300);
            //HW.Instance.lightConfig.TurnOffAll();
            
            double triggerparam = 0;
            CameraTriggerMode triggerModel = CameraTriggerMode.ContinuousShot;
            HW.Instance.CameraM.CameraList[HW.Instance.systemParam.MeasureCameraIndex].GetProperty(CameraProperty.TriggerMode, ref triggerparam, ref triggerModel);
            if(triggerModel != CameraTriggerMode.SoftTrigger)
            {
                HW.Instance.CameraM.CameraList[HW.Instance.systemParam.MeasureCameraIndex].SetProperty(CameraProperty.TriggerMode, 0, CameraTriggerMode.SoftTrigger);
            }
                
            HW.Instance.lightConfig.SoftTrigger (OPTC.LightGroupType.量测, 1);
            //Thread.Sleep(50);
            CameraFactory.ImageStruct imageStruct = HW.Instance.CameraM.CameraList[HW.Instance.systemParam.MeasureCameraIndex].TakePhoto();
            HW.Instance.lightConfig.TurnOffAll();
            if (imageStruct.Height == 0)
            {
                MessageBox.Show("采集图像数目异常:");
                Log.Error("采集图像数目异常");
                return;
            }
            HObject image = null;
            string errMsg = string.Empty;
            ImageConvertCenter.ImageConvertHelper.Instance.CameraImageConvert(HW.Instance.systemParam.MeasureCameraIndex, imageStruct, out image, out errMsg);
            if (image == null)
            {
                MessageBox.Show("采集图像数目异常:");
                Log.Error(errMsg);
                return;
            }
            if (image != null)
            {

                hWindow_Final2.DispImage (image);
                image.Dispose();
            }
        }

        private void FormMeasureParamSet_FormClosing(object sender, FormClosingEventArgs e)
        {
            m_ParamSet = measureProperty.pMParamSet;
            this.DialogResult = DialogResult.OK;
            if (button_ContinueDetect.Text == "采图中")
            {
                HW.Instance.lightConfig.SetWorkMode(2);
                HW.Instance.CameraM.CameraList[HW.Instance.systemParam.MainCameraIndex].SetProperty(CameraProperty.TriggerMode, 0, CameraTriggerMode.ExternalTrigger);
                MachineObj.EndFontContinueShot();
                button_ContinueDetect.Text = "检测相机连续取图";
            }
            if (button_ContinueMeasure.Text == "采图中")
            {
                HW.Instance.lightConfig.SetWorkMode(2);
                HW.Instance.CameraM.CameraList[HW.Instance.systemParam.MeasureCameraIndex].SetProperty(CameraProperty.TriggerMode, 0, CameraTriggerMode.ExternalTrigger);
                MachineObj.EndSubContinueShot();
                button_ContinueMeasure.Text = "复检相机连续取图";
            }
           
            this.Dispose();
        }

        #endregion


        private void FormMeasureParamSet_Load(object sender, EventArgs e)
        {

        }
        //tabControl选择事件
        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            //选择Tab
            TabPage curTabPage = tabControl1.SelectedTab;
            if (curTabPage.Controls.Count == 0)
            {
                if (curTabPage.Name == "tabPage_LightControl")
                {
                    curTabPage.Controls.Add (OPTCForm);
                }
            }
        }
        //Map选择晶粒事件
        private void WaferSelect(TwoDIndex dIndex)
        {
            //return;
            //获取当前选中晶粒信息,判断是否点击移动轴
            bool isMoveAxis = true;
            double fVel = 50;//轴移动速度
            ChipInfo CurChip;
            if(waferStatue == null || waferStatue.m_stfinshChipInfo == null || waferStatue.m_stfinshChipInfo.list_FontChipInfo == null)
            {
                return;
            }     
            if (waferStatue.m_stfinshChipInfo.list_FontChipInfo != null)
            {
                //CurChip = waferStatue.m_stfinshChipInfo.arry_FontChipInfo[dIndex.row, dIndex.col];
                CurChip = waferStatue.m_stfinshChipInfo.list_FontChipInfo.Find(s => (s.m_waferrow == dIndex.row && s.m_wafercol == dIndex.col));
                if(CurChip == null)
                {
                    return;
                }
                double RowAxis = CurChip.m_AxisRowlocal;
                double ColAixs = CurChip.m_AxisCollocal;
                CalMapAxisPos(CurChip, RecipeLibrary.RecipeData.Instance, ref RowAxis, ref ColAixs);
                if(isMoveAxis == true)
                {
                    HW.Instance.mCard._Card.MoveAxisToAbsolute(HW.Instance.mCard.ImageRowAxis, RowAxis, fVel);
                    HW.Instance.mCard._Card.MoveAxisToAbsolute(HW.Instance.mCard.ImageColumnAxis, ColAixs, fVel);
                    HW.Instance.mCard._Card.MoveAxisToAbsolute(2, RecipeLibrary.RecipeData.Instance.recipeBasic.MeasureFocusPos, fVel);
                    if (RecipeLibrary.RecipeData.Instance.recipeBasic.RotateTypeValue != 0)
                    {
                        HW.Instance.mCard._Card.MoveAxisToAbsolute(3, RecipeLibrary.RecipeData.Instance.recipeBasic.RotateTypeValue, 3);//旋转轴位置
                    }
                    else
                    {
                        HW.Instance.mCard._Card.MoveAxisToAbsolute(3, HW.Instance.mCard.CenterPointAixs3, 3);//旋转轴位置
                    }
                    HW.Instance.mCard.WaitMutlAxisStop(new int[] { 0, 1, 2, 3 }, 15000);
                    double X = 0, Y = 0, Z = 0, A = 0;
                    HW.Instance.mCard._Card.GetAxisPosition(HW.Instance.mCard.ImageRowAxis, ref X);
                    HW.Instance.mCard._Card.GetAxisPosition(HW.Instance.mCard.ImageColumnAxis, ref Y);
                    HW.Instance.mCard._Card.GetAxisPosition(2, ref Z);
                    HW.Instance.mCard._Card.GetAxisPosition(3, ref A);
                    List<string> listPos = new List<string> { X.ToString(), Y.ToString(), Z.ToString(), A.ToString() };
                    UpdateCardPos(listPos);

                }
                    
                return;
            }
            
            CurChip = null;
        }
        //根据晶粒移动到对应的坐标
        private int CalMapAxisPos(ChipInfo SelectChip, RecipeLibrary.RecipeData recipe, ref double AxisRow, ref double AxisCol)
        {
            try
            {
                double ImgHeightZoomFactor = 1;
                double ImgWidthZoomFactor = 1;
                if (ImageConvertCenter.ImageConvertHelper.Instance.GetParam(0).ImgZoom)
                {
                    ImgHeightZoomFactor = ImageConvertCenter.ImageConvertHelper.Instance.GetParam(0).ImgHeightZoomFactor;
                    ImgWidthZoomFactor = ImageConvertCenter.ImageConvertHelper.Instance.GetParam(0).ImgWidthZoomFactor;
                }
                
                int Axis0OrientateWorld = (int)HW.Instance.mCard.RowAxisImageDirection * (-1);
                int Axis1OrientateWorld = (int)HW.Instance.mCard.ColumnAxisImageDirection * (-1);
                double rowOffsetWorld = (SelectChip.m_row_Image/ ImgHeightZoomFactor - HW.Instance.CameraM.CameraList[0].config.ImageHeight / 2) * HW.Instance.CameraM.CameraList[0].config.PixelRate * Axis0OrientateWorld;
                double ColOffsetWorld = (SelectChip.m_col_Image/ ImgWidthZoomFactor - HW.Instance.CameraM.CameraList[0].config.ImageWidth / 2) * HW.Instance.CameraM.CameraList[0].config.PixelRate * Axis1OrientateWorld;

                double ImageHeihtMM = HW.Instance.CameraM.CameraList[0].config.ImageHeightMM;
                double ImageWidthMM = HW.Instance.CameraM.CameraList[0].config.ImageWidthMM;
                //运动扫描的步距
                double RowScanStep = ImageHeihtMM - recipe.waferParam.ChipRowDis * recipe.waferParam.ChipOverLap * HW.Instance.CameraM.CameraList[0].config.PixelRate;
                double ColScanStep = ImageWidthMM - recipe.waferParam.ChipColDis * recipe.waferParam.ChipOverLap * HW.Instance.CameraM.CameraList[0].config.PixelRate;
                //wafer半径
                double WaferChipRadius = 25.4 * recipe.waferParam.WaferSize * recipe.waferParam.EnlargeRate / 2;
                //起点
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
              
                //实际移动的点坐标
                double AxisRowWorld = RowScanStartPointWorld + SelectChip.m_RowIndex * RowScanStep * Axis0OrientateWorld + rowOffsetWorld;
                double AxisColWorld = ColumnScanStartPointWorld + SelectChip.m_ColIndex * ColScanStep * Axis1OrientateWorld + ColOffsetWorld;

                //double AxisRowWorld = SelectChip.m_AxisRowlocal ;
                //double AxisColWorld = SelectChip.m_AxisCollocal ;

                AxisRow = AxisRowWorld + m_ParamSet.pRowOffset + m_ParamSet.pRowCorrection;//移动距离;//当前晶粒的轴坐标
                AxisCol = AxisColWorld + m_ParamSet.pColOffset + m_ParamSet.pColCorrection;//移动距离;//

                WaferCurXAxis = AxisRow;
                WaferCurYAxis = AxisCol;
                WaferCurAAxis = HW.Instance.mCard.CenterPointAixs3;
                WaferCurXOffset = 0;
                WaferCurYOffset = 0;
                WaferCurAOffset = 0;

                
                }
            catch (Exception ex)
            {
                return -1;
            }
            return 0;
            }

        public  void UpdateCardPos(List<string> PosEs)
        {
            try
            {
                this.Invoke(new Action(() =>
                {
                    HW.Instance.mCard.WaitMutlAxisStop(new int[] { 0, 1, 2, 3 }, 15000);
                    List<string> curPos;
                    Thread.Sleep(500);
                    HW.Instance.mCard.GetCurPos(out curPos);
                    label_AxisText.Text = string.Format("X:{0},Y:{1},Z:{2},A:{3}", curPos[0], curPos[1], curPos[2], curPos[3]);
                    double.TryParse(curPos[0], out AxisX);
                    double.TryParse(curPos[1], out AxisY);
                    double.TryParse(curPos[2], out AxisZ);
                    double.TryParse(curPos[3], out AxisA);
                    WaferCurXOffset = AxisX - WaferCurXAxis;
                    WaferCurYOffset = AxisY - WaferCurYAxis;
                    WaferCurAOffset = AxisA - WaferCurAAxis;
                    label_WaferPosText.Text = string.Format("X:{0},Y:{1},A:{2}", WaferCurXAxis.ToString("f4"), WaferCurYAxis.ToString("f4"), WaferCurAAxis.ToString("f4"));
                    label_XOffsetText.Text = string.Format("X:{0}", WaferCurXOffset.ToString("f4"));
                    label_YOffsetText.Text = string.Format("Y:{0}", WaferCurYOffset.ToString("f4"));
                    label_AOffsetText.Text = string.Format("A:{0}", WaferCurAOffset.ToString("f4"));
                }));
            }
            catch(Exception ex)
            {
                //刷新错误
            }      
        }

        private void tabControl2_SelectedIndexChanged(object sender, EventArgs e)
            {
            TabPage tabPage = tabControl2.SelectedTab;
            if (tabPage.Name == "tabPage_OriMap")
                {
                LoadOriWaferFromFile();
                }
            
            }
        }



    public class CMeasureCustomerProperty
    {
        public CMeasureCustomerProperty()
        {
            
        }
        private Function.Measure.MeasureParamSet m_MParamSet = new Function.Measure.MeasureParamSet ();

        public Function.Measure.MeasureParamSet pMParamSet {
            get {return m_MParamSet;}
            set { m_MParamSet = value; }
        }

        [CategoryAttribute("系统偏移"),DisplayName("相机X偏移")]
        public double pRowOffset
        {
            get { if (m_MParamSet == null) return 0; else return m_MParamSet.pRowOffset;}
            set {if(m_MParamSet!= null) m_MParamSet.pRowOffset = value;}
        }
        [CategoryAttribute("系统偏移"),DisplayName("相机Y偏移")]
        public double pColOffset
        {
            get { if (m_MParamSet == null) return 0; else return m_MParamSet.pColOffset;}
            set { if (m_MParamSet != null) m_MParamSet.pColOffset = value;}
        }
        [CategoryAttribute("修正值"),DisplayName("检测位置X修正值")]
        public double pRowCorrection {
            get { if (m_MParamSet == null) return 0; else return m_MParamSet.pRowCorrection;}
            set { if (m_MParamSet != null) m_MParamSet.pRowCorrection = value; }
        }
        [CategoryAttribute ("修正值"),DisplayName("检测位置Y修正值")]
        public double pColCorrection
        {
            get { if (m_MParamSet == null) return 0; else return m_MParamSet.pColCorrection;}
            set { if (m_MParamSet != null) m_MParamSet.pColCorrection = value;}
        }
        [CategoryAttribute("系统相机参数"), DisplayName("检测相机分辨率/mm")]
        public double pDetectPixelRate
        {
            get { if (m_MParamSet == null) return 0; else return m_MParamSet.pDetectPixelRate; }
            set { if (m_MParamSet != null) m_MParamSet.pDetectPixelRate = value; }
        }
        [CategoryAttribute("系统相机参数"), DisplayName("复检相机分辨率/mm")]
        public double pMeasurePixelRate
        {
            get { if (m_MParamSet == null) return 0; else return m_MParamSet.pMeasurePixelRate; }
            set { if (m_MParamSet != null) m_MParamSet.pMeasurePixelRate = value; }
        }
        [CategoryAttribute ("系统误差"), DisplayName("测量系统误差/百分比")]
        public double pMeasureSysRate
        {
            get { if (m_MParamSet == null) return 0; else return m_MParamSet.pSystemRate; }
            set { if (m_MParamSet != null) m_MParamSet.pSystemRate = value; }
        }
        //[CategoryAttribute("系统参数"), DisplayName("保存截图")]
        //public bool pMeasureIsSaveScreenShot
        //{
        //    get { if (m_MParamSet != null) return m_MParamSet.pIsSaveScreenShotImg; else return false; }
        //    set { if (m_MParamSet != null) m_MParamSet.pIsSaveScreenShotImg = value; }
        //}
        
        [CategoryAttribute("系统参数"), DisplayName("使用合档方式"),
            Description("0方式适用所有模式,但是时间较长,1方式适用大部分的情况,速度较快,但是如果缩放圈数太大容易失败,2方式只适合MARK点存在,速度较快")]
        public int pMeasureIsNewCombineType
        {
            get { if (m_MParamSet != null) return m_MParamSet.pNewCombineType; else return 0; }
            set { if (m_MParamSet != null) m_MParamSet.pNewCombineType = value; }
        }
        [CategoryAttribute("系统参数"), DisplayName("合档超时时间/mm")]
        public uint pMeasureCombineTimeOut
        {
            get { if (m_MParamSet != null) return m_MParamSet.pCombineTimeOut; else return 0; }
            set { if (m_MParamSet != null) m_MParamSet.pCombineTimeOut = value; }
        }
    }
    //}
   
}
