using HalconDotNet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ViewWindow;

namespace LightWeakDetection
{
    public partial class FormImageGrayMonitor : Form
    {
        public FormImageGrayMonitor(CImageGrayMonitor cImageGrayMonitor,CameraWorkOperator.CameraWorkOperator cameraWorkOperator )
        {
            InitializeComponent();
            m_ImageGrayMonitor = cImageGrayMonitor;

            mCameraWorkOperator = cameraWorkOperator;
            mCameraWorkOperator.SubscribeDisplay(DispImage);
            Init();
        }
        CImageGrayMonitor m_ImageGrayMonitor;
     
        BindingList<ImageGrayMonitorData> _imageGrayDatas = new BindingList<ImageGrayMonitorData>();

        LightWeakDetectionCategory CurDetectionCategory;

        CameraWorkOperator.CameraWorkOperator mCameraWorkOperator;

        void Init()
        {
            if (m_ImageGrayMonitor == null) return;
            //m_ImageGrayMonitor.LoadData(m_ImageGrayMonitor.m_imageGrayMonitorParam.grayMonitorDataFileFullPath);
            this.col_lightType.DataSource = Enum.GetValues(typeof(ELightType));
            this.col_lightType.ValueType = typeof(ELightType);

            this.col_lightColor.DataSource = Enum.GetValues(typeof(ELightColor));
            this.col_lightColor.ValueType = typeof(ELightColor);

            this.col_imageChannel.DataSource = Enum.GetValues(typeof(ImageGrayMonitorLightParam.ImageChannel));
            this.col_imageChannel.ValueType = typeof(ImageGrayMonitorLightParam.ImageChannel);


            List<MotionCard.FormMoveFocusInfo> focusInfos = new List<MotionCard.FormMoveFocusInfo>();
            focusInfos.Add(new MotionCard.FormMoveFocusInfo("主镜头高度", m_ImageGrayMonitor.mCard.CenterPointAixs2));

            MotionCard.FormMove formMove = new MotionCard.FormMove();
            formMove.SetCardObj(m_ImageGrayMonitor.mCard, m_ImageGrayMonitor.mCard.CenterPointAixs3, focusInfos, (a, b) =>
            {
                if (CurDetectionCategory != null)
                {
                    CurDetectionCategory.FocusPos = b;
                }

            });

       

            OPTC.FormCHLightControl formCHLightControl = new OPTC.FormCHLightControl(m_ImageGrayMonitor.LightControl);
            formCHLightControl.Dock = DockStyle.Fill;
            formCHLightControl.Show();
            splitContainer5.Panel2.Controls.Add(formCHLightControl);

            dataGridView1.DataSource = _imageGrayDatas;
            _imageGrayDatas.Clear();
            foreach (var item in m_ImageGrayMonitor.m_imageGrayMonitorDatas)
            {
                _imageGrayDatas.Add(item);
            }

            numericUpDown1.Value = m_ImageGrayMonitor.m_imageGrayMonitorParam._monitorNum;

            textBox_savePath.Text = m_ImageGrayMonitor.m_imageGrayMonitorParam._saveDataFilePath;

            cbx_defectionCategory.Items.Clear();
            foreach (var item in m_ImageGrayMonitor.m_imageGrayMonitorParam.lightWeakDetectionCategories)
            {
                cbx_defectionCategory.Items.Add(item.Name);
            }
            if (cbx_defectionCategory.Items.Count>0)
            {
                cbx_defectionCategory.SelectedIndex = -1;
                cbx_defectionCategory.SelectedIndex = 0;
            }



            cbx_cameras.Items.Clear();
            foreach (var item in m_ImageGrayMonitor.CameraBases)
            {
                cbx_cameras.Items.Add(item.config.CameraName);
            }

     
        }
        public void GetFocusValue(double focusValue)
        {
            if (CurDetectionCategory!=null)
            {
                CurDetectionCategory.FocusPos = focusValue;
            }
        }
        private void Button_RecordGray_Click(object sender, EventArgs e)
        {
            if (CurDetectionCategory != null && dtgv_InspectLight.SelectedRows.Count > 0)
            {
                DataGridViewRow selectRow = dtgv_InspectLight.SelectedRows[0];
                string machine = "ID";// m_ImageGrayMonitor.m_HW.basicParam.MachineName;
                string dateTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                double Value = 0;
                double.TryParse(textBox_Gray.Text, out Value);
                ImageGrayMonitorData imageGrayMonitorData = new ImageGrayMonitorData();
                imageGrayMonitorData.MichineID = machine;
                imageGrayMonitorData.DataTime = dateTime;
                imageGrayMonitorData.GrayValue = Value;

                ImageGrayMonitorLightParam lightParam = CurDetectionCategory._imageGrayMonitorLightParams[selectRow.Index];

                imageGrayMonitorData.LightName = "测试光";
                imageGrayMonitorData.LightColor = lightParam.LightColor;
                imageGrayMonitorData.LightType = lightParam.LightType;
                imageGrayMonitorData.LightIndex = lightParam.LightIndex;
                imageGrayMonitorData.LightValue = lightParam.LightUpValueSet;
                imageGrayMonitorData.StandardData = lightParam.StandardData;
                imageGrayMonitorData.ControlRange = lightParam.ControlRange;
                imageGrayMonitorData.Result = Math.Abs(Value - lightParam.StandardData) > lightParam.ControlRange ? EResult.NG : EResult.OK;
                imageGrayMonitorData.ErrorRange = Value - lightParam.StandardData;
                imageGrayMonitorData.PositonIndex = 0;
                imageGrayMonitorData.Index = m_ImageGrayMonitor.m_imageGrayMonitorDatas.Count + 1;

                m_ImageGrayMonitor.m_imageGrayMonitorDatas.Add(imageGrayMonitorData);
                dataGridView1.Refresh();
            }
        }

        private void Button_Cal_Click(object sender, EventArgs e)
        {
            HObject img;
            double value;
            if (CurDetectionCategory != null && dtgv_InspectLight.SelectedRows.Count > 0)
            {
                DataGridViewRow selectRow = dtgv_InspectLight.SelectedRows[0];
                m_ImageGrayMonitor.CalImageGrayValue(CurDetectionCategory, selectRow.Index, out img, out value);
                textBox_Gray.Text = value.ToString("f2");

                hWindow_DispImg.DispImage(img);
                img.Dispose();
            }
            else
            {
                MessageBox.Show("未选择要检测的光控项");
            }
        }



        private void Button_LoadData_Click(object sender, EventArgs e)
        {
            DirectoryInfo file = new DirectoryInfo(m_ImageGrayMonitor.m_imageGrayMonitorParam.grayMonitorDataFileFullPath);
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.FileName = file.Parent.FullName;
            if(DialogResult.OK == dlg.ShowDialog())
            {
                string fileFullName =  dlg.FileName;
                m_ImageGrayMonitor.LoadData(fileFullName);
            }
        }

        private void Button_SaveData_Click(object sender, EventArgs e)
        {
            SaveFileDialog dlg = new SaveFileDialog();
            dlg.Filter = "*.csv|.csv";
            //dlg.FileName = m_ImageGrayMonitor.m_imageGrayMonitorParam.grayMonitorDataFileFullPath;
            if(DialogResult.OK == dlg.ShowDialog())
            {
                string fileFullName = dlg.FileName;
                m_ImageGrayMonitor.SaveData(fileFullName);
            }
        }

        private void FormImageGrayMonitor_Load(object sender, EventArgs e)
        {

            Init();
        }
        private void FormImageGrayMonitor_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                mCameraWorkOperator.CameraContinueShotControl(false);
                mCameraWorkOperator.UnsubscribeDisplay(DispImage);
                Thread.Sleep(1000);
                if (isRunning)
                {
                    if (DialogResult.OK != MessageBox.Show("正在运动中，是否强制退出?", "tip", MessageBoxButtons.OKCancel))
                    {
                        e.Cancel = true;
                    }
                }
            }
            catch(Exception ex)
            {

            }
        }
     
 

        private void Button_SaveParam_Click(object sender, EventArgs e)
        {
            m_ImageGrayMonitor.SaveParam();
        }

        void DispImage(HObject img)
        {
            try
            {
                if (img != null)
                    hWindow_DispImg.DispImage(img);
            }
            catch(Exception ex)
            {

            }
        }
        bool isRunning = false;
        private void Button_Monitor_Click(object sender, EventArgs e)
        {
            if(isRunning)
            {
                MessageBox.Show("正在运行");
                return;
            }
            isRunning = true;
            Task.Run(() =>
            {            
                bool isOK = m_ImageGrayMonitor.CalAllImageGrayValue(DispImage);
                if (!isOK)
                {
                    MessageBox.Show("自动监控失败");
                }
                else
                {
                    this.Invoke(new Action(() =>
                    {
                        _imageGrayDatas.Clear();
                        foreach (var item in m_ImageGrayMonitor.m_imageGrayMonitorDatas)
                        {
                            _imageGrayDatas.Add(item);
                        }
                    }));
                    string dataFullPath = m_ImageGrayMonitor.m_imageGrayMonitorParam._saveDataFilePath + "\\Result_" + DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss") + ".csv";
                    if(m_ImageGrayMonitor.SaveData(dataFullPath))
                        MessageBox.Show("保存监控数据:" + dataFullPath);
                    else
                        MessageBox.Show("保存监控数据失败:" + dataFullPath);
                }
              
                isRunning = false;
            });            
        }
        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            m_ImageGrayMonitor.m_imageGrayMonitorParam._monitorNum = (int)numericUpDown1.Value;
        }

        private void button_setPath_Click(object sender, EventArgs e)
        {
            m_ImageGrayMonitor.m_imageGrayMonitorParam._saveDataFilePath = textBox_savePath.Text;
        }

        private void cbx_defectionCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbx_defectionCategory.SelectedIndex != -1)
            {
                CurDetectionCategory = m_ImageGrayMonitor.m_imageGrayMonitorParam.lightWeakDetectionCategories[cbx_defectionCategory.SelectedIndex];
                dtgv_InspectLight.DataSource = CurDetectionCategory._imageGrayMonitorLightParams;
                formMove1.UpdateFocusValue(CurDetectionCategory.FocusPos);
            }
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            if (cbx_cameras.SelectedIndex!=-1)
            {
                LightWeakDetectionCategory lightWeakDetectionCategory = m_ImageGrayMonitor.m_imageGrayMonitorParam.lightWeakDetectionCategories.FirstOrDefault(s => s.CameraIndex == cbx_cameras.SelectedIndex);
                if (lightWeakDetectionCategory != null)
                {
                    MessageBox.Show("已有相同相机索引种类，无法添加");
                    return;
                }
                int chNum = -1;
                if (!m_ImageGrayMonitor.LightControl.GetCHNum(out chNum))
                {
                    MessageBox.Show("获取通道数失败");
                    return;
                }

                lightWeakDetectionCategory = new LightWeakDetectionCategory(m_ImageGrayMonitor.CameraBases[cbx_cameras.SelectedIndex], cbx_cameras.SelectedIndex, chNum, m_ImageGrayMonitor.LightControl.GetModelNum());
                m_ImageGrayMonitor.m_imageGrayMonitorParam.lightWeakDetectionCategories.Add(lightWeakDetectionCategory);
                cbx_defectionCategory.Items.Add(lightWeakDetectionCategory.Name);
            }
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (CurDetectionCategory!=null)
            {
                m_ImageGrayMonitor.m_imageGrayMonitorParam.lightWeakDetectionCategories.Remove(CurDetectionCategory);
                cbx_defectionCategory.Items.Remove(CurDetectionCategory.Name);
            }
        }

        private void btn_moveTo_Click(object sender, EventArgs e)
        {
            if (CurDetectionCategory != null)
            {
                bool re = true;
                string mes = "";
                try
                {

                    m_ImageGrayMonitor.mCard._Card.MoveAxisToAbsolute(0, CurDetectionCategory.CheckLocalAxis0, 200);
                    m_ImageGrayMonitor.mCard._Card.MoveAxisToAbsolute(1, CurDetectionCategory.CheckLocalAxis1, 200);
                    m_ImageGrayMonitor.mCard._Card.MoveAxisToAbsolute(2, CurDetectionCategory.CheckLocalAxis2, 10);
                    m_ImageGrayMonitor.mCard._Card.MoveAxisToAbsolute(3, CurDetectionCategory.CheckLocalAxis3, 10);
                    m_ImageGrayMonitor.mCard._Card.WaitAllAxisStop(10000);

                    if (!m_ImageGrayMonitor.mCard.CheckPosition(new int[] { 0, 1,2, 3 }, new double[] { CurDetectionCategory.CheckLocalAxis0, CurDetectionCategory.CheckLocalAxis1, CurDetectionCategory.CheckLocalAxis2, CurDetectionCategory.CheckLocalAxis3 }, ref mes))
                    {
                        MessageBox.Show("未到达对应位置，请检查驱动器是否报警");
                        re = false;
                    }
                }
                catch (Exception ex)
                {
                    mes += "移动载台时异常" + ex.Message;
                }
            }
            else
            {
                MessageBox.Show("未选择点检类型");
            }
        }

        private void formMove1_Load(object sender, EventArgs e)
        {

        }

        private void btn_setPositioon_Click(object sender, EventArgs e)
        {
            if (CurDetectionCategory!=null)
            {
                if (DialogResult.OK != MessageBox.Show("是否设置为拍摄位置", "设置坐标", MessageBoxButtons.OKCancel))
                    return;
                //以脉冲为单位
                double zPos = 0;
                m_ImageGrayMonitor.mCard._Card.GetAxisPosition(0, ref zPos);
                CurDetectionCategory.CheckLocalAxis0 = zPos;
                m_ImageGrayMonitor.mCard._Card.GetAxisPosition(1, ref zPos);
                CurDetectionCategory.CheckLocalAxis1 = zPos;
                m_ImageGrayMonitor.mCard._Card.GetAxisPosition(2, ref zPos);
                CurDetectionCategory.CheckLocalAxis2 = zPos;
                m_ImageGrayMonitor.mCard._Card.GetAxisPosition(3, ref zPos);
                CurDetectionCategory.CheckLocalAxis3 = zPos;
             
            }
            else
            {
                MessageBox.Show("未选择点检类型");
            }
          
        }

        private void btn_imageSnap_Click(object sender, EventArgs e)
        {
            if (CurDetectionCategory==null)
            {
                MessageBox.Show("未选择点检类型");
                return;
            }

            if (dtgv_InspectLight.SelectedRows.Count == 0)
            {
                MessageBox.Show("未选择点亮光源");
                return;
            }
            if (CurDetectionCategory.Camera == null)
            {
                MessageBox.Show("对焦相机对象为空");
                return;
            }
            DataGridViewRow selectRow = dtgv_InspectLight.SelectedRows[0];
            if (btn_imageSnap.Text == "连续取图")
            {
                if (mCameraWorkOperator.CameraContinueShotControl(true, CurDetectionCategory._imageGrayMonitorLightParams[selectRow.Index].LightUpValueSet, selectRow.Index + 1))
                {
                    btn_imageSnap.Text = "采图中";
                }
                else
                {
                    btn_imageSnap.Text = "连续取图";
                }
               
            }
            else if (btn_imageSnap.Text == "采图中")
            {
                if (mCameraWorkOperator.CameraContinueShotControl(false, CurDetectionCategory._imageGrayMonitorLightParams[selectRow.Index].LightUpValueSet, selectRow.Index + 1))
                {
                    btn_imageSnap.Text = "采图中";
                }
                else
                {
                    btn_imageSnap.Text = "连续取图";
                }
            }
        }


        public void DisplayImage(HObject img)
        {
            hWindow_DispImg.DispImage(img);
        }

        //#region 主检相机连续取图
        ///// <summary>
        ///// 主相机连续取图线程
        ///// </summary>
        //Task task_FontCameraGetImg;
        ///// <summary>
        ///// 主相机连续取图取消Token
        ///// </summary>
        //CancellationTokenSource canceltokenSourceFontCamera = new CancellationTokenSource();

        ///// <summary>
        ///// 正检相机连续取图状态
        ///// </summary>
        //bool CameraContinueShotFont = false;
        //public void StartFontContinueShot()
        //{
        //    if (CameraContinueShotFont)
        //    {
        //        Log.Info("正检相机连续采集中");
        //        return;
        //    }
        //    try
        //    {
        //        if (task_FontCameraGetImg != null)
        //        {
        //            task_FontCameraGetImg.Dispose();
        //        }

        //        canceltokenSourceFontCamera.Dispose();
        //        canceltokenSourceFontCamera = new CancellationTokenSource();
        //        task_FontCameraGetImg = new Task(new Action(() => FontCameraContinueShotFont(canceltokenSourceFontCamera.Token)), canceltokenSourceFontCamera.Token);
        //        task_FontCameraGetImg.Start();
        //        CameraContinueShotFont = true;
        //    }
        //    catch (Exception ex)
        //    {
        //        CameraContinueShotFont = false;
        //        Log.Info("开启正检相机连续采集中异常");
        //        Log.Exception(ex);
        //    }


        //}
        //public void EndFontContinueShot()
        //{
        //    try
        //    {
        //        if (canceltokenSourceFontCamera != null)
        //        {
        //            canceltokenSourceFontCamera.Cancel();
        //        }
        //        Thread.Sleep(100);
        //        m_ImageGrayMonitor.LightControl.SetWorkMode(2);
        //        if (CurDetectionCategory!=null)
        //        {
        //            CurDetectionCategory.Camera.SetProperty(CameraFactory.CameraProperty.TriggerMode, 0, CameraFactory.CameraTriggerMode.ExternalTrigger);
        //        }
             
        //        Thread.Sleep(150);
        //        CameraContinueShotFont = false;
        //    }
        //    catch (Exception ex)
        //    {
        //        Log.Info("关闭正检相机连续采集中异常");
        //        Log.Exception(ex);

        //    }


        //}
        //public void FontCameraContinueShotFont(CancellationToken ct)
        //{
        //    while (true)
        //    {
        //        //task取消
        //        if (ct.IsCancellationRequested)
        //        {
        //            return;
        //        }
        //        CameraFactory.ImageStruct imageStruct = CurDetectionCategory.Camera.TakePhoto();
        //        HObject img;
        //        string errMsg = string.Empty;

        //        ImageConvertCenter.ImageConvertHelper.Instance.CameraImageConvert(CurDetectionCategory.Camera.config.CameraIndex, imageStruct, out img, out errMsg);
        //        if (errMsg != string.Empty)
        //        {
        //            Log.Error(errMsg);
        //        }
        //        hWindow_DispImg.DispImage(img);
        //        img.Dispose();
        //    }
        //}
        //public bool IsFontCameraContinueShotFont()
        //{
        //    return CameraContinueShotFont;
        //}


        //#endregion
    }
}
