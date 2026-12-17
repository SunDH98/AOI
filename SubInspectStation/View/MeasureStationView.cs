using CameraWorkOperator;
using DataStructure;
using DataStructureBase;
using HalconDotNet;
using InspectDataSummary;
using MeasureSystem.Views;
using MotionCard;
using OPTC;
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
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SubInspectStation.View
{
    public partial class MeasureStationView : UserControl
    {
        public MeasureStationView(MeasureStation station)
        {
            InitializeComponent();
            _Station = station;
            _DevicesCol=_Station.GetDeviceCol();
            _WorkerParam = station.GetWorkParam() as MeasureWorkerParam;
            _WorkPoints=_WorkerParam._WorkPoints;
            _CryWorkFuctionParams=_WorkerParam._CryWorkFuctionParams;
            Init();
        }
        MeasureStation _Station;
        DevicesCol _DevicesCol;
        MeasureWorkerParam _WorkerParam;
        BindingList<WorkPoint> _WorkPoints;
        CryWorkFuctionParam _CurCryWorkFuctionParam;
        BindingList<CryWorkFuctionParam> _CryWorkFuctionParams;
        FormMulitLightConfig _MulitLightConfig;
        List<FormMoveFocusInfo> _FormMoveFocusInfos = new List<FormMoveFocusInfo>();

        List<PublicFuctionMeth.ImageInfo> _SubImage = new List<PublicFuctionMeth.ImageInfo>();
        FormMove formMove;
        int _SubImageIndex = -1;
        void Init()
        {
            formMove = new FormMove();
            formMove.Dock= DockStyle.Fill;
            _FormMoveFocusInfos.Clear();
            foreach (var item in _WorkerParam._CryWorkFuctionParams)
            {
                _FormMoveFocusInfos.Add(new FormMoveFocusInfo(item.Name, item.FocusAxis));
            }
            formMove.SetCardObj(_Station.GetDeviceCol().mCard, 0, _FormMoveFocusInfos, (a, b) =>
            {
                _WorkerParam._CryWorkFuctionParams[a].FocusAxis = b;
            });

            formMove.Show();
            tbp_move.Controls.Add(formMove);
            _MulitLightConfig = new FormMulitLightConfig(_DevicesCol.lightConfig, new BindingList<LightConfig>());
            _MulitLightConfig.TopLevel = false;
            _MulitLightConfig.FormBorderStyle = FormBorderStyle.None;
            _MulitLightConfig.Dock = DockStyle.Fill;
            tbp_lightControl.Controls.Add(_MulitLightConfig);
            _MulitLightConfig.Show();
            dtgv_workPoints.DataSource = _WorkPoints;
            dtgv_workPoints.Columns["Index"].Width = 30;
            dtgv_workPoints.Columns["WaferRow"].Width = 60;
            dtgv_workPoints.Columns["WaferCol"].Width = 60;

            ppgt_stationParam.SelectedObject = _WorkerParam;
            lbx_cryFuction.DataSource = _WorkerParam._CryWorkFuctionParams;
            if (_WorkerParam._CryWorkFuctionParams.Count>0)
            {
                lbx_cryFuction.SelectedIndex = 0;
            }
            _DevicesCol._SubCameraOperator.SubscribeDisplay(DispSubImage);

            _WorkerParam.LoadChips();

            waferGrid_Ori.SetMapConfig(_Station._StationParam.mMapFormatSettingOri);
            waferGrid_Ori.UpdateMap(_WorkerParam._Chips.Cast<ChipInfoBase>().ToList());
            waferGrid_Ori.SelectedChipChanged += WaferSelect;

            foreach (WorkPoint item in _WorkerParam._WorkPoints)
            {
                waferGrid_Ori.Map.SetBin(new TwoDIndex(item.WaferRow, item.WaferCol), 99);
                waferGrid_Ori.UpdateMap();
            }

            if (_CurCryWorkFuctionParam!=null)
            {
                _CurCryWorkFuctionParam._LightConfigs.ListChanged += SubMeasureLightListChange;
                SubMeasureLightListChange(null, null);

            }



        }
     
        public void WaferSelect(TwoDIndex dIndex)
        {
            //return;
            //获取当前选中晶粒信息,判断是否点击移动轴
            bool isMoveAxis = true;
            double fVel = 50;//轴移动速度
            lbl_curRow.Text = dIndex.row.ToString();
            lbl_curCol.Text = dIndex.col.ToString();
            
            ChipInfo CurChip;

            if (_WorkerParam._Chips.Count>5&& _CurCryWorkFuctionParam!=null)
            {
                //CurChip = waferStatue.m_stfinshChipInfo.arry_FontChipInfo[dIndex.row, dIndex.col];
                CurChip = _WorkerParam._Chips.Find(s => (s.m_waferrow == dIndex.row && s.m_wafercol == dIndex.col));
                if (CurChip == null)
                {
                    return;
                }
                if (vbx_enableMovePlat.Checked)
                {
                    double RowAxis = CurChip.m_AxisRowWorld;
                    double ColAixs = CurChip.m_AxisColWorld;
                    if (_CurCryWorkFuctionParam != null)
                    {
                        RowAxis = RowAxis + _CurCryWorkFuctionParam._FinalOffsetRow + _Station._StationParam.pRowOffset;
                        ColAixs = ColAixs + _CurCryWorkFuctionParam._FinalOffsetCol + _Station._StationParam.pColOffset;
                    }

                    if (isMoveAxis == true)
                    {
                        if (_Station.MoveToLocation(RowAxis, ColAixs, _CurCryWorkFuctionParam.FocusAxis, out string mes))
                        {

                        }

                    }
                }
            

                return;
            }
        
            CurChip = null;
        }
        public void DispSubImage(HObject img)
        {
            hw_sub.DispImage(img);
        }

        private void button_MeasureMsgAdd_Click(object sender, EventArgs e)
        {
            if (lbl_curRow.Text != string.Empty && lbl_curCol.Text != string.Empty)
            {
                int row = Convert.ToInt32(lbl_curRow.Text);
                int col = Convert.ToInt32(lbl_curCol.Text);
                if (_WorkPoints.FirstOrDefault(s => s.WaferRow == row && s.WaferCol == col)!=null)
                {
                    MessageBox.Show("已存在相同坐标晶粒:R_" + row + "C_" + col);
                }

                WorkPoint workPoint = new WorkPoint(_WorkPoints.Count, row, col);
                _WorkPoints.Add(workPoint);
                waferGrid_Ori.Map.SetBin(new TwoDIndex(workPoint.WaferRow, workPoint.WaferCol), 99);
                waferGrid_Ori.UpdateMap();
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
                if (_CurCryWorkFuctionParam != null)
                {
                    _CurCryWorkFuctionParam._LightConfigs.ListChanged -= SubMeasureLightListChange;
                }

                //_CurCryWorkFuctionParam = _CryWorkFuctionParams[lbx_cryFuction.SelectedIndex];
                _CurCryWorkFuctionParam = lbx_cryFuction.SelectedItem as CryWorkFuctionParam;

                _CurCryWorkFuctionParam._LightConfigs.ListChanged += SubMeasureLightListChange;
                SubMeasureLightListChange(null, null);
                _MulitLightConfig?.RecipeChange(_CurCryWorkFuctionParam._LightConfigs);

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
        private void SubMeasureLightListChange(object sender, ListChangedEventArgs e)
        {
            gbx_meaureImageChannel.Controls.Clear();
            if (e==null)
            {
                int locaX = 10;
                int locaY = 15;
                for (int i = 0; i < _CurCryWorkFuctionParam._LightConfigs.Count; i++)
                {
                    RadioButton radioButton = new RadioButton();
                    radioButton.Text = i.ToString();
                    radioButton.Size = new Size(70, 30);
                    radioButton.Location = new Point(locaX + radioButton.Width * i, locaY);
                    radioButton.TabIndex = i;
                    radioButton.CheckedChanged += SubImgChange;
                    gbx_meaureImageChannel.Controls.Add(radioButton);
                }
            }
            else
            {
                if (_CurCryWorkFuctionParam != null && e != null)
                {
                    int locaX = 10;
                    int locaY = 15;

                    if (e.ListChangedType == ListChangedType.ItemAdded || e.ListChangedType == ListChangedType.ItemDeleted)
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
            AutoFocusSystem.FormFocuer FocusForm = new AutoFocusSystem.FormFocuer(_Station.Focuser,_CurCryWorkFuctionParam._AutoFocusParam,_Station.GetDeviceCol()._SubCameraOperator, 0,_CurCryWorkFuctionParam.FocusAxis, (value) =>
            {
                _CurCryWorkFuctionParam.FocusAxis = value;
            }); ;
            FocusForm.Show();
            FocusForm.Dock = DockStyle.Fill;
        }

        private void btn_inspectSet_Click(object sender, EventArgs e)
        {
            if (_CurCryWorkFuctionParam != null)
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
                        sysParam.CamerePixRatio = _DevicesCol.SubCamera.config.PixelRate;
                    }
                }
                _CurCryWorkFuctionParam._VisionInspectPlat.SetSystemParam(sysParam);
                MeasureSystem.Views.FormManualTest formMeasure = new FormManualTest(_CurCryWorkFuctionParam._VisionInspectPlat);
                formMeasure.ShowDialog();
                formMeasure.Dispose();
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
            if (_CurCryWorkFuctionParam != null&&_SubImageIndex!=-1)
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
                        item.Dispose();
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

        private void dtgv_workPoints_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
