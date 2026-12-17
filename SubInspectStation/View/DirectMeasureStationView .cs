using CameraWorkOperator;
using DataStructure;
using DataStructureBase;
using HalconDotNet;
using InspectDataSummary;
using InspectionSystem;
using MeasureSystem.Views;
using MotionCard;
using OPTC;
using SubInspectStation.Enums;
using SubInspectStation.Models;
using SubInspectStation.Param;
using SubInspectStation.Parma;
using SubInspectStation.Station;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ViewWindow;
using static System.Net.Mime.MediaTypeNames;

namespace SubInspectStation.View
{
    public partial class DirectMeasureStationView : UserControl
    {
        public DirectMeasureStationView(DirectMeasureStation station)
        {
            InitializeComponent();
            _Station = station;
            _DevicesCol=_Station.GetDeviceCol();
            _WorkerParam = station.GetWorkParam() as DirectMeasureWorkParam;
            _WorkPoints=_WorkerParam._DirectWorkPoints;
            _CryWorkFuctionParams=_WorkerParam._CryWorkFuctionParams;
            Init();
        }
        DirectMeasureStation _Station;
        DevicesCol _DevicesCol;
        DirectMeasureWorkParam _WorkerParam;
        BindingList<DirectWorkPoint> _WorkPoints;
        CryWorkFuctionParam _CurCryWorkFuctionParam;
        BindingList<CryWorkFuctionParam> _CryWorkFuctionParams;
        FormMulitLightConfig _MulitLightConfig;

        List<FormMoveFocusInfo> _FormMoveFocusInfos = new List<FormMoveFocusInfo>();

        BindingList<PublicFuctionMeth.ImageInfo> _MainImages = new BindingList<PublicFuctionMeth.ImageInfo>();
        BindingList<PublicFuctionMeth.ImageInfo> _SubImage = new BindingList<PublicFuctionMeth.ImageInfo>();
        FormMove formMove;
        int _MainImageIndex = -1;
        int _SubImageIndex = -1;
        WaferView waferView;
        void Init()
        {
            formMove = new FormMove();


            formMove.Dock= DockStyle.Fill;

            _FormMoveFocusInfos.Clear();
            _FormMoveFocusInfos.Add(new FormMoveFocusInfo("主相机高度", _WorkerParam.MainFocusAxisValue));
            foreach (var item in _WorkerParam._CryWorkFuctionParams)
            {
                _FormMoveFocusInfos.Add(new FormMoveFocusInfo(item.Name, item.FocusAxis));
            }
            formMove.SetCardObj(_Station.GetDeviceCol().mCard, 0, _FormMoveFocusInfos, (a,b) =>
            {
                if (a == 0)
                {
                    _WorkerParam.MainFocusAxisValue = b;
                }
                else
                {
                    _WorkerParam._CryWorkFuctionParams[a - 1].FocusAxis = b;
                }
            });

            formMove.Show();
            tbp_move.Controls.Add(formMove);

            dtgv_workPoints.DataSource = _WorkPoints;
            dtgv_workPoints.Columns["Index"].Width = 30;
            dtgv_workPoints.Columns["WaferRowAxis"].Width = 60;
            dtgv_workPoints.Columns["WaferColumnAxis"].Width = 60;


            lbx_cryFuction.DataSource = _WorkerParam._CryWorkFuctionParams;

            _DevicesCol._SubCameraOperator.SubscribeDisplay(DispSubImage);
            _DevicesCol._MainCameraOperator.SubscribeDisplay(DispMainImage);

            _WorkerParam.LoadChips();

            waferView = new WaferView((int)_WorkerParam._WaferInch, _DevicesCol.MainCamera.config.ImageWidthMM);
            waferView.Dock = DockStyle.Fill;
            waferView.Show();
            waferView.SelectedLocation += WaferSelect;
            splitContainer2.Panel1.Controls.Add(waferView);

            _WorkerParam.MainLightConfigs.ListChanged += MainLightTimesChange;
            MainLightTimesChange(null, null);

            ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem.Name = "tsmI_showImgGray";
            toolStripMenuItem.Text = "获取小图重新配置定位";
            toolStripMenuItem.Click += ToolStripMenuItem_Click; ;
            hw_main.hv_MenuStrip.Items.Add(toolStripMenuItem);

            ppgt_WorkerParam.SelectedObject = _WorkerParam;

            ppgt_rotateParam.SelectedObject = _WorkerParam._PlatRotateParam;

            if (_WorkerParam._CryWorkFuctionParams.Count>0)
            {
                lbx_cryFuction.SelectedIndex = 0;
            }
        }

        private void ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_DevicesCol._MainCameraOperator.IsFontCameraContinueShot())
            {
                MessageBox.Show("未关闭主相机连续采集");
                return;
            }

            if (_MainImages.Count == 0)
            {

                MessageBox.Show("未采集图像!");
                return;


            }
            hw_main.Focus();
            HObject RecArea;
            HTuple row, col, row2, col2;
            HOperatorSet.GenEmptyObj(out RecArea);
            hw_main.DrawModel = true;
            hw_main.ClearROI();
            HOperatorSet.DrawRectangle1(hw_main.HalconWindow, out row, out col, out row2, out col2);
            HOperatorSet.GenRectangle1(out RecArea, row, col, row2, col2);
            hw_main.DispObj(RecArea, Color.Red);
            hw_main.DrawModel = false;

            if (DialogResult.Yes == MessageBox.Show("是否以该小图进行定位", "提示", MessageBoxButtons.YesNo))
            {
                BindingList<PublicFuctionMeth.ImageInfo> imageInfos = new BindingList<PublicFuctionMeth.ImageInfo>();
                for (int i = 0; i < _MainImages.Count; i++)
                {
                    HObject tran;
                    HOperatorSet.ReduceDomain(_MainImages[i].Image, RecArea, out tran);
                    HObject img;
                    HOperatorSet.CropDomain(tran, out img);
                    HTuple channel;
                    HOperatorSet.CountChannels(img, out channel);
                    imageInfos.Add(new PublicFuctionMeth.ImageInfo("图像原图"+i, "", img));

                    if (channel == 3)
                    {
                        HObject imgR, imgG, imgB, imgGray;
                        InspectionSystem.VisionInspectPlat.RgbToGray(img, out imgR, out imgG, out imgB, out imgGray);
                        imageInfos.Add(new PublicFuctionMeth.ImageInfo("图像R"+i, "", imgR));
                        imageInfos.Add(new PublicFuctionMeth.ImageInfo("图像G"+i, "", imgG));
                        imageInfos.Add(new PublicFuctionMeth.ImageInfo("图像B"+i, "", imgB));
                        imageInfos.Add(new PublicFuctionMeth.ImageInfo("图像Gray"+i, "", imgGray));
                    }
                    channel.Dispose();
                }
               
                
                InspectionSystem.InspectParamForm.FormMatchWorkerManager formMatchWorkerManager = new InspectionSystem.InspectParamForm.FormMatchWorkerManager(_WorkerParam._MatchWorker, imageInfos);
                formMatchWorkerManager.Show();
            }

        }

        public void MainLightTimesChange(object sender, ListChangedEventArgs e)
        {
            gbx_mainImageChannel.Controls.Clear();
            int locaX = 10;
            int locaY = 15;
            if (e==null)
            {
                for (int i = 0; i < _WorkerParam.MainLightConfigs.Count; i++)
                {
                 
                    RadioButton radioButton = new RadioButton();
                    radioButton.Text = i.ToString();
                    radioButton.Size = new Size(70, 30);
                    radioButton.Location = new Point(locaX + radioButton.Width * i, locaY);
                    radioButton.TabIndex = i;
                    radioButton.CheckedChanged += MainImgChange;
                    gbx_mainImageChannel.Controls.Add(radioButton);

                    if (i == 0)
                    {
                        radioButton.Checked = true;

                    }
                }

            }
            else
            {
                if (e.ListChangedType == ListChangedType.ItemAdded || e.ListChangedType == ListChangedType.ItemDeleted)
                {
                    for (int i = 0; i < _WorkerParam.MainLightConfigs.Count; i++)
                    {
                        RadioButton radioButton = new RadioButton();
                        radioButton.Text = i.ToString();
                        radioButton.Size = new Size(70, 30);
                        radioButton.Location = new Point(locaX + radioButton.Width * i, locaY);
                        radioButton.TabIndex = i;
                        radioButton.CheckedChanged += MainImgChange;
                        gbx_mainImageChannel.Controls.Add(radioButton);
                        if (i == 0)
                        {
                            radioButton.Checked = true;

                        }
                    }
                }
            }
        }


        private void MainImgChange(object sender, EventArgs e)
        {
            RadioButton radioButton = (RadioButton)sender;
            if (radioButton.Checked)
            {
                _MainImageIndex = radioButton.TabIndex;
                if (_MainImages.Count >= _WorkerParam.MainLightConfigs.Count)
                {
                    hw_main.DispImage(_MainImages[_MainImageIndex].Image);
                }
            }
        }
        private void SubMeasureLightListChange(object sender, ListChangedEventArgs e)
        {
            gbx_meaureImageChannel.Controls.Clear();
            if (_CurCryWorkFuctionParam!=null)
            {
                int locaX = 10;
                int locaY = 15;
                if (e==null)
                {
                    for (int i = 0; i < _CurCryWorkFuctionParam._LightConfigs.Count; i++)
                    {
                        RadioButton radioButton = new RadioButton();
                        radioButton.Text = i.ToString();
                        radioButton.Size = new Size(70, 30);
                        radioButton.Location = new Point(locaX + radioButton.Width * i, locaY);
                        radioButton.TabIndex = i;
                        radioButton.CheckedChanged += SubImgChange;
                        gbx_meaureImageChannel.Controls.Add(radioButton);
                        if (i==0)
                        {
                            radioButton.Checked = true;
                        }
                    }

                }
                else if (e.ListChangedType == ListChangedType.ItemAdded || e.ListChangedType == ListChangedType.ItemDeleted)
                {
                    for (int i = 0; i < _CurCryWorkFuctionParam._LightConfigs.Count; i++)
                    {
                        RadioButton radioButton = new RadioButton();
                        radioButton.Text = i.ToString();
                        radioButton.Size = new Size(70, 30);
                        radioButton.Location = new Point(locaX + radioButton.Width * i, locaY);
                        radioButton.TabIndex = i;
                        radioButton.CheckedChanged += SubImgChange;
                        gbx_meaureImageChannel.Controls.Add(radioButton);
                        if (i == 0)
                        {
                            radioButton.Checked = true;
                        }
                    }
                }
            }
           
        }
        private void SubImgChange(object sender, EventArgs e)
        {
            if (_CurCryWorkFuctionParam != null)
            {
                RadioButton radioButton = (RadioButton)sender;
                if (radioButton.Checked)
                {
                    _SubImageIndex = radioButton.TabIndex;
                    if (_SubImage.Count >= _CurCryWorkFuctionParam._LightConfigs.Count)
                    {
                        hw_sub.DispImage(_SubImage[_SubImageIndex].Image);
                    }
                }
            }

        }
        public void WaferSelect(Point local, double tranpixel)
        {

            int rowDirect = (int)_Station.GetDeviceCol().mCard.RowAxisImageDirection;
            int colDirect = (int)_Station.GetDeviceCol().mCard.ColumnAxisImageDirection;
            lbl_curRow.Text = (local.Y * tranpixel).ToString();
            lbl_curCol.Text = (local.X * tranpixel).ToString();

            double rowAxis = _Station._StationParam.MainWorkAxisRow - (local.Y * tranpixel * rowDirect);
            double colAxis = _Station._StationParam.MainWorkAxisCol  -(local.X * tranpixel * colDirect);

            if (cbx_enableMovePlat.Checked)
            {
                if (tabControl1.SelectedIndex != -1)
                {
                    if (tabControl1.SelectedIndex == 0)
                    {
                        if (_CurCryWorkFuctionParam != null)
                        {
                            double crySubAxisRow = rowAxis + _Station._StationParam.pRowOffset;
                            double crySubAxisCol = colAxis + _Station._StationParam.pColOffset;
                            if (_Station.MoveToLocation(crySubAxisRow + _CurCryWorkFuctionParam._FinalOffsetRow, crySubAxisCol + _CurCryWorkFuctionParam._FinalOffsetCol, _CurCryWorkFuctionParam.FocusAxis, out string mes))
                            {
                            }
                        }
                        else
                        {
                            MessageBox.Show("未选择功能组");
                        }
                    }
                    else if (tabControl1.SelectedIndex == 1)
                    {
                        if (_Station.MoveToLocation(rowAxis, colAxis, _WorkerParam.MainFocusAxisValue, out string mes))
                        {
                        }
                    }
                }

                return;
            }
        }
        public void DispSubImage(HObject img)
        {
            hw_sub.DispImage(img);
        }
        public void DispMainImage(HObject img)
        {
            hw_main.DispImage(img);
        }
        private void button_MeasureMsgAdd_Click(object sender, EventArgs e)
        {
            if (lbl_curRow.Text != string.Empty && lbl_curCol.Text != string.Empty)
            {
                double row = Convert.ToDouble(lbl_curRow.Text);
                double col = Convert.ToDouble(lbl_curCol.Text);

          

                if (_WorkPoints.FirstOrDefault(s => s.WaferRowAxisWorld == row && s.WaferColAxisWorld == col)!=null)
                {
                    MessageBox.Show("已存在相同坐标晶粒:R_" + row + "C_" + col);
                }

                DirectWorkPoint workPoint = new DirectWorkPoint(_WorkPoints.Count, row, col);
                _WorkPoints.Add(workPoint);
            }

        }

        private void btn_delWorkPoint_Click(object sender, EventArgs e)
        {
            if (dtgv_workPoints.SelectedCells.Count>0)
            {
                DataGridViewCell cell = dtgv_workPoints.SelectedCells[0];
                if (cell != null)
                {
                    _WorkPoints.RemoveAt(cell.RowIndex);
                }
            }
            else
            {
                MessageBox.Show("未选中需要删除的晶粒");
            }
        }

        private void lbx_cryFuction_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbx_cryFuction.SelectedIndex != -1)
            {
                if (_CurCryWorkFuctionParam!=null)
                {
                    _CurCryWorkFuctionParam._LightConfigs.ListChanged -= SubMeasureLightListChange;
                }

                //_CurCryWorkFuctionParam = _CryWorkFuctionParams[lbx_cryFuction.SelectedIndex];
                _CurCryWorkFuctionParam = lbx_cryFuction.SelectedItem as CryWorkFuctionParam;
                _CurCryWorkFuctionParam._LightConfigs.ListChanged += SubMeasureLightListChange;
                SubMeasureLightListChange(null, null);
                _SubImageIndex = 0;
                if (_MulitLightConfig==null)
                {
                    _MulitLightConfig = new FormMulitLightConfig(_DevicesCol.lightConfig, _CurCryWorkFuctionParam._LightConfigs);
                    _MulitLightConfig.TopLevel = false;
                    _MulitLightConfig.FormBorderStyle = FormBorderStyle.None;
                    _MulitLightConfig.Dock = DockStyle.Fill;
                    tbp_lightControl.Controls.Add(_MulitLightConfig);
                    _MulitLightConfig.Show();
                }
                else
                {
                    _MulitLightConfig.RecipeChange(_CurCryWorkFuctionParam._LightConfigs);
                }
                txt_cryFuctionBin.Text = _CurCryWorkFuctionParam.Bin.ToString();
                txt_cryFuctionName.Text = _CurCryWorkFuctionParam.Name;

                ppgt_cryFuctionParam.SelectedObject = _CurCryWorkFuctionParam;

                if (_CurCryWorkFuctionParam.LenAdapterIndex != -1)
                {
                    if (_DevicesCol._LenAdapter != null)
                    {
                        if (!_DevicesCol._LenAdapter.ChangeToHole(_CurCryWorkFuctionParam.LenAdapterIndex))
                        {
                            MessageBox.Show("物镜切换器切换镜头失败！");
                        }
                        List<LenAdapterSystem.Model.AdapterLenDifMes> adapterLenDifs = _DevicesCol._LenAdapter.GetParam()._AdapterLenDifs;
                        _CurCryWorkFuctionParam.m_LenOffsetRow = adapterLenDifs[_CurCryWorkFuctionParam.LenAdapterIndex].RowDif;
                        _CurCryWorkFuctionParam.m_LenOffsetCol = adapterLenDifs[_CurCryWorkFuctionParam.LenAdapterIndex].ColDif;
                        _CurCryWorkFuctionParam.m_LenOffsetAngle = adapterLenDifs[_CurCryWorkFuctionParam.LenAdapterIndex].PhiDif;
                    }
                }
            }
        }

      

        private void btn_addCryFuction_Click(object sender, EventArgs e)
        {
            string name = txt_cryFuctionName.Text;
            string bin = txt_cryFuctionBin.Text;
            if (name != string.Empty && bin != string.Empty)
            {
                if (_CryWorkFuctionParams.FirstOrDefault(s => s.Name == name || s.Bin.ToString() == bin) != null)
                {
                    MessageBox.Show("已存在同名或相同Bin晶粒组方法!");
                    return;
                }

                CryWorkFuctionParam cryWorkFuctionParam = new CryWorkFuctionParam(name, Convert.ToInt32(bin));
                cryWorkFuctionParam.LoadParam(_WorkerParam.ParamFileDir, _WorkerParam.RecipeName);
                FormMoveFocusInfo info = new FormMoveFocusInfo(name, cryWorkFuctionParam.FocusAxis);
                formMove.AddFocusInfo(info);
                _CryWorkFuctionParams.Add(cryWorkFuctionParam);
            }
        }

        private void btn_delCryFuction_Click(object sender, EventArgs e)
        {
            if (lbx_cryFuction.SelectedIndex != -1)
            {
                _CryWorkFuctionParams.RemoveAt(lbx_cryFuction.SelectedIndex);
                formMove.DelFocusInfo(lbx_cryFuction.SelectedIndex);
            }
            else
            {
                MessageBox.Show("未选择需要删除的晶粒组");
            }

        }

        private void btn_focusSet_Click(object sender, EventArgs e)
        {
            if (_CurCryWorkFuctionParam!=null)
            {
                AutoFocusSystem.FormFocuer FocusForm = new AutoFocusSystem.FormFocuer(_Station.Focuser, _CurCryWorkFuctionParam._AutoFocusParam, _Station.GetDeviceCol()._SubCameraOperator, 0, _CurCryWorkFuctionParam.FocusAxis, (value) =>
                {
                    _CurCryWorkFuctionParam.FocusAxis = value;
                }); ;
                FocusForm.Show();
                FocusForm.Dock = DockStyle.Fill;
            }
           
        }

        private void btn_inspectSet_Click(object sender, EventArgs e)
        {
            if (_CurCryWorkFuctionParam!=null)
            {
                MeasureSystem.Models.InspectSystemParam sysParam = new MeasureSystem.Models.InspectSystemParam();
                sysParam.MeasureSystemScale = _Station._StationParam.MeasureSystemScale;

                if (_WorkerParam._UseSetCameraPixel)
                {
                    sysParam.CamerePixRatio = _WorkerParam._CurCameraPixel;
                }
                else
                {
                    if (_CurCryWorkFuctionParam.LenAdapterIndex != -1)
                    {
                        if (_DevicesCol._LenAdapter.GetParam()._AdapterLenDifs.Count > _CurCryWorkFuctionParam.LenAdapterIndex)
                        {
                            sysParam.CamerePixRatio = _DevicesCol._LenAdapter.GetParam()._AdapterLenDifs[_CurCryWorkFuctionParam.LenAdapterIndex].LensPixels;
                        }
                        else
                        {
                            MessageBox.Show("当前转镜信息数目不足:" + _DevicesCol._LenAdapter.GetParam()._AdapterLenDifs.Count);
                            return;
                        }
                    }
                    else
                    {
                        sysParam.CamerePixRatio=_DevicesCol.SubCamera.config.PixelRate;
                    }
                }
                _CurCryWorkFuctionParam._VisionInspectPlat.SetSystemParam(sysParam);
                MeasureSystem.Views.FormManualTest formMeasure = new FormManualTest(_CurCryWorkFuctionParam._VisionInspectPlat);
                formMeasure.ShowDialog();
                formMeasure.Dispose();
            }
         
        }

        private void btn_continueMain_Click(object sender, EventArgs e)
        {
            if (_DevicesCol._MainCameraOperator != null)
            {
                if (btn_continueMain.Text == "连续采图")
                {
                    if (_DevicesCol._MainCameraOperator.CameraContinueShotControl(true))
                    {
                        btn_continueMain.Text = "采图中";
                    }
                    else
                    {
                        btn_continueMain.Text = "连续采图";
                    }
                }
                else
                {
                    if (_DevicesCol._MainCameraOperator.CameraContinueShotControl(false))
                    {
                        btn_continueMain.Text = "采图中";
                    }
                    else
                    {
                        btn_continueMain.Text = "连续采图";
                    }
                }
            }
        }

        private void btn_snapMain_Click(object sender, EventArgs e)
        {
            if (_DevicesCol._MainCameraOperator.IsFontCameraContinueShot())
            {
                _DevicesCol._MainCameraOperator.CameraContinueShotControl(false);
            }
            foreach (var item in _MainImages)
            {
                item.Image.Dispose();
            }
            _MainImages.Clear();
            Thread.Sleep(100);
            _DevicesCol._MainCameraOperator.CameraReadyToSingleShot();
            if (_DevicesCol._MainCameraOperator.CameraSoftTriggers(_WorkerParam.MainLightConfigs.ToList(), out List<HObject> img, out string mes,true))
            {
                for (int i = 0; i < img.Count; i++)
                {
                    _MainImages.Add(new PublicFuctionMeth.ImageInfo("图像" + i, "", img[i]));
                }
                if (_MainImageIndex!=-1&& _MainImages.Count>_MainImageIndex)
                {
                    hw_main.DispImage(_MainImages[_MainImageIndex].Image);
                }
                
                foreach (HObject item in img)
                {
                    item.Dispose();
                }
                img.Clear();
            }
            else
            {
                MessageBox.Show(mes);
            }
        }

        private void button_ContinueMeasure_Click(object sender, EventArgs e)
        {
            if (_DevicesCol._SubCameraOperator != null)
            {
                if (button_ContinueMeasure.Text == "连续采图")
                {
                    if (_DevicesCol._SubCameraOperator.CameraContinueShotControl(true))
                    {
                        button_ContinueMeasure.Text = "采图中";
                    }
                    else
                    {
                        button_ContinueMeasure.Text = "连续采图";
                    }
                }
                else
                {
                    if (_DevicesCol._SubCameraOperator.CameraContinueShotControl(false))
                    {
                        button_ContinueMeasure.Text = "采图中";
                    }
                    else
                    {
                        button_ContinueMeasure.Text = "连续采图";
                    }
                }
            }
        }

        private void button_SnapMeasure_Click(object sender, EventArgs e)
        {
            if (_CurCryWorkFuctionParam!=null)
            {
                if (_DevicesCol._SubCameraOperator.IsFontCameraContinueShot())
                {
                    _DevicesCol._SubCameraOperator.CameraContinueShotControl(false);
                }

                Thread.Sleep(100);
                _DevicesCol._SubCameraOperator.CameraReadyToSingleShot();
                if (_DevicesCol._SubCameraOperator.CameraSoftTriggers(_CurCryWorkFuctionParam._LightConfigs.ToList(), out List<HObject> img, out string mes,true))
                {
                    foreach (var item in _SubImage)
                    {
                        item.Image.Dispose();
                    }
                    _SubImage.Clear();
                    for (int i = 0; i < img.Count; i++)
                    {
                        _SubImage.Add(new PublicFuctionMeth.ImageInfo("图像" + i, "", img[i]));
                    }
                    hw_sub.DispImage(_SubImage[_SubImageIndex].Image);
                    foreach (HObject item in img)
                    {
                        item.Dispose();
                    }
                    img.Clear();
                }
                else
                {
                    MessageBox.Show(mes);
                }
            }
            else
            {
                MessageBox.Show("未选择工作组！");
            }
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = tabControl1.SelectedIndex;
            if (index != -1)
            {
                if (_MulitLightConfig == null)
                {
                    _MulitLightConfig = new FormMulitLightConfig(_DevicesCol.lightConfig, _WorkerParam.MainLightConfigs);
                    _MulitLightConfig.TopLevel = false;
                    _MulitLightConfig.FormBorderStyle = FormBorderStyle.None;
                    _MulitLightConfig.Dock = DockStyle.Fill;
                    tbp_lightControl.Controls.Add(_MulitLightConfig);
                    _MulitLightConfig.Show();
                }
                if (index == 1)
                {
                    _MulitLightConfig.RecipeChange(_WorkerParam.MainLightConfigs);
                }
                else if (index == 0)
                {
                    if (_CurCryWorkFuctionParam != null)
                    {
                        _MulitLightConfig.RecipeChange(_CurCryWorkFuctionParam._LightConfigs);
                    }
                    else
                    {
                        _MulitLightConfig.RecipeChange(new BindingList<LightConfig>());
                    }
                }

            }
        }
     
        private void dtgv_workPoints_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            DataGridViewRow selectRow = dtgv_workPoints.CurrentRow;
            if (selectRow!=null)
            {
                //未选中项
                int index = selectRow.Index;
                waferView.ShowSelectArea(_WorkerParam._DirectWorkPoints[index].WaferRowAxisWorld, _WorkerParam._DirectWorkPoints[index].WaferColAxisWorld);
                return;
            }
        }

        private void btn_showAll_Click(object sender, EventArgs e)
        {
            List<double> rows = new List<double>();
            List<double> cols = new List<double>();

            foreach (var item in _WorkerParam._DirectWorkPoints)
            {
                rows.Add(item.WaferRowAxisWorld);
                cols.Add(item.WaferColAxisWorld);
            }

            waferView.ShowSelectsArea(rows, cols);
        }

        private void DirectMeasureStationView_Load(object sender, EventArgs e)
        {
            List<double> rows = new List<double>();
            List<double> cols = new List<double>();

            foreach (var item in _WorkerParam._DirectWorkPoints)
            {
                rows.Add(item.WaferRowAxisWorld);
                cols.Add(item.WaferColAxisWorld);
            }
            this.waferView.ShowSelectsArea(rows, cols);
        }

        private void btn_saveImage_Click(object sender, EventArgs e)
        {
            if (DialogResult.OK == MessageBox.Show("存取正检图？", "tips", MessageBoxButtons.OKCancel))
            {
                if (_MainImages.Count > 0)
                {
                    SaveFileDialog sfd = new SaveFileDialog();

                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        sfd.Filter = "bmp图|*.bmp";
                        string fileName = sfd.FileName;
                        string Dir = fileName.Substring(0, fileName.LastIndexOf('\\') + 1);
                        string fontName = fileName.Substring(fileName.LastIndexOf('\\') + 1);
                        for (int i = 0; i < _MainImages.Count; i++)
                        {
                            HOperatorSet.WriteImage(_MainImages[i].Image, "bmp", 0, Dir + fontName + "_" + i.ToString() + ".bmp");
                            _MainImages[i].SetPath(Dir + fontName + "_" + i.ToString() + ".bmp", true, fontName + "_" + i.ToString() + ".bmp");
                        }

                    }
                }
                else
                {
                    MessageBox.Show("没有可以存取的正检图");
                }
            }
        }

        private void btn_configMatch_Click(object sender, EventArgs e)
        {
            InspectionSystem.InspectParamForm.FormMatchWorkerManager formMatchWorkerManager = new InspectionSystem.InspectParamForm.FormMatchWorkerManager(_WorkerParam._MatchWorker, _MainImages);
            formMatchWorkerManager.ShowDialog();
        }

        private void Btn_roateTest_Click(object sender, EventArgs e)
        {
            string mes = "";

            if (!_DevicesCol.mCard.SetCylinder(true, 0, (int)_WorkerParam._WaferInch, ref mes, out bool haveWafer))
            {
                MessageBox.Show("真空打开失败！");
            }

            if (!_Station._PlatRotate.AutoCorrect(_WorkerParam._PlatRotateParam, _WorkerParam._MatchWorker, _WorkerParam.MainLightConfigs, _WorkerParam.MainFocusAxisValue, _Station._StationParam.MainWorkAxisRow, _Station._StationParam.MainWorkAxisCol, out mes,hw_main))
            {
                MessageBox.Show("载台转正失败！" + mes);
            }

            _DevicesCol.mCard.SetCylinder(false, 0, (int)_WorkerParam._WaferInch, ref mes, out haveWafer);
       
        }

        private void btn_test_Click(object sender, EventArgs e)
        {
            if (_WorkerParam != null)
            {
                btn_snapMain_Click(null,null);
                List<HObject> imgs = new List<HObject>();
                foreach (var h in _MainImages)
                {
                    imgs.Add(h.Image.Clone());  
                }

                InspectionSystem.MatchMeths.MatchResultCol matchResult = new InspectionSystem.MatchMeths.MatchResultCol();
                _WorkerParam._MatchWorker.StartMatch(imgs, out matchResult, out string mes);

                HObject modelRegion;
                HOperatorSet.GenEmptyObj(out modelRegion);
                HObject cryRegion;
                HOperatorSet.GenEmptyObj(out cryRegion);
                HTuple mat2d = new HTuple(), tranMat2d = new HTuple(), classType = new HTuple();
                CryMatchPoint cryMatchPoint;
                int color;
                hw_main.ClearROI();
                foreach (CryInspectPoint item in matchResult.CryInspectPoints)
                {
                    cryMatchPoint = item.GetSelectMatchData(_WorkerParam.MatchResultName);
                    mat2d.Dispose();
                    HOperatorSet.HomMat2dIdentity(out mat2d);
                    tranMat2d.Dispose();
                    HOperatorSet.HomMat2dRotate(mat2d, cryMatchPoint.Angle, 0, 0, out tranMat2d);
                    mat2d.Dispose();
                    HOperatorSet.HomMat2dTranslate(tranMat2d, cryMatchPoint.Row, cryMatchPoint.Col, out mat2d);
                    modelRegion.Dispose();
                    modelRegion = _WorkerParam._MatchWorker.GetMatchShapeModelContour(cryMatchPoint.Name, out color);
                    classType.Dispose();
                    HOperatorSet.GetObjClass(modelRegion, out classType);

                    if (classType == "region")
                    {
                        cryRegion.Dispose();
                        HOperatorSet.AffineTransRegion(modelRegion, out cryRegion, mat2d, "nearest_neighbor");
                    }
                    else
                    {
                        cryRegion.Dispose();
                        HOperatorSet.AffineTransContourXld(modelRegion, out cryRegion, mat2d);
                    }
                    hw_main.DispObj(cryRegion, Color.FromArgb(color));
                    //hWindow_main.DispText(cryMatchPoint.Name, "image", "red", cryMatchPoint.Row, cryMatchPoint.Col, 10, "sans", "true", "false");

                }
            }
        }
    }
}
