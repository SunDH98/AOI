using SubInspectStation.Enums;
using SubInspectStation.Param;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SubInspectStation
{
    public partial class MainForm : Form
    {
        public MainForm(SubStationHelper subStationHelper)
        {
            InitializeComponent();
            _SubStationHelper = subStationHelper;
            Init();
        }
        public MainForm()
        {
            InitializeComponent();
            _SubStationHelper = SubStationHelper.Instance;
            Init();
        }
        SubStationHelper _SubStationHelper;
        WorkerParam _CurWorkParam;
        public void Init()
        {
            btn_mulitCameraJudge.Visible=false;
            foreach (var item in _SubStationHelper.Stations)
            {
                lbx_stations.Items.Add(item.Name);
            }

            string[] names = Enum.GetNames(typeof(Enums.StationType));
            cbx_stationType.DataSource = names;
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            string name = txt_staionName.Text;
            string type = cbx_stationType.SelectedItem.ToString();

            if (name == string.Empty)
            {
                MessageBox.Show("未设置好新名称！！");
                return;
            }
            if (type == string.Empty)
            {
                MessageBox.Show("未设置好功能类型！!");
                return;
            }
            Enums.StationType stationType;
            try
            {
                 stationType = (Enums.StationType)Enum.Parse(typeof(Enums.StationType), type);
            }
            catch (Exception ex)
            {
                MessageBox.Show("工作台类型转换失败" + ex.Message);
                return;
            }

            if (_SubStationHelper.AddStation(stationType, name))
            {
                lbx_stations.Items.Add(name);
            }   
        }

        private void btn_del_Click(object sender, EventArgs e)
        {
            if (lbx_stations.SelectedIndex!=-1)
            {
                _SubStationHelper.RemoveStation(lbx_stations.SelectedIndex);
                lbx_stations.Items.RemoveAt(lbx_stations.SelectedIndex);
            }
        }

        private void lbx_stations_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbx_stations.SelectedIndex != -1)
            {
                if (gbx_station.Controls.Count>0)
                {
                    for (int i = 0; i < gbx_station.Controls.Count; i++)
                    {
                        gbx_station.Controls[i].Dispose();
                    }
                    gbx_station.Controls.Clear();
                }
                _CurWorkParam= _SubStationHelper.Stations[lbx_stations.SelectedIndex].GetWorkParam();
                ppgt_stationParam.SelectedObject= _SubStationHelper.Stations[lbx_stations.SelectedIndex]._StationParam;
                gbx_station.Controls.Add(_SubStationHelper.Stations[lbx_stations.SelectedIndex].GetStationForm());
                if (_SubStationHelper.Stations[lbx_stations.SelectedIndex]._StationParam.LenAdapterIndex!=-1)
                {
                    btn_mulitCameraJudge.Visible = true;
                }
                else
                {
                    btn_mulitCameraJudge.Visible = false;
                }
            }
        }

       
        private void btn_save_Click_1(object sender, EventArgs e)
        {
            _SubStationHelper.Save();
            _CurWorkParam?.SaveParam();
        }

        private void Btn_cameraCalibration_Click(object sender, EventArgs e)
        {
            if (lbx_stations.SelectedIndex != -1)
            {
                DualCameraCalibration.FormDoubleCameraJudge form = new DualCameraCalibration.FormDoubleCameraJudge(_SubStationHelper.Stations[lbx_stations.SelectedIndex].GetDeviceCol()._MainCameraOperator,
                                                                                                                   _SubStationHelper.Stations[lbx_stations.SelectedIndex].GetDeviceCol()._SubCameraOperator,
                                                                                                                    _SubStationHelper.Stations[lbx_stations.SelectedIndex].GetDeviceCol().mCard,
                                                                                                                      _SubStationHelper.Stations[lbx_stations.SelectedIndex].GetDeviceCol().lightConfig,
                                                                                                                     GetCameraAxisDiff);

                form.ShowDialog();
            }

        }

        public void GetCameraAxisDiff(double rowDiff, double colDiff)
        {
            if (lbx_stations.SelectedIndex != -1)
            {
                _SubStationHelper.Stations[lbx_stations.SelectedIndex]._StationParam.pRowOffset = rowDiff;
                _SubStationHelper.Stations[lbx_stations.SelectedIndex]._StationParam.pColOffset = colDiff;
            }
        }

        private void btn_mulitCameraJudge_Click(object sender, EventArgs e)
        {
            if (lbx_stations.SelectedIndex != -1)
            {
                if (_SubStationHelper.Stations[lbx_stations.SelectedIndex]._StationParam.LenAdapterIndex!=-1)
                {
                    int index = _SubStationHelper.Stations[lbx_stations.SelectedIndex]._StationParam.LenAdapterIndex;
                    LenAdapterSystem.Adapters.BaseAdapter baseAdapter = LenAdapterSystem.LenAdapterManager.Instance.GetAdapters(index);
                    if (baseAdapter!=null)
                    {

                        DualCameraCalibration.FormMulitLenJudge form = new DualCameraCalibration.FormMulitLenJudge(
                                                                                                                    _SubStationHelper.Stations[lbx_stations.SelectedIndex].GetDeviceCol()._SubCameraOperator,
                                                                                                                     _SubStationHelper.Stations[lbx_stations.SelectedIndex].GetDeviceCol().mCard,
                                                                                                                       _SubStationHelper.Stations[lbx_stations.SelectedIndex].GetDeviceCol().lightConfig,
                                                                                                                      baseAdapter);

                        form.ShowDialog();
                    }
                    else
                    {
                        MessageBox.Show("未获取到正确物镜切换器对象，请查看物镜切换器配置数目");
                    }

                }
               
            }

        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Models.DevicesCol devicesCol = _SubStationHelper.GetDevicesCol();
            if (devicesCol!=null)
            {
                if (devicesCol._MainCameraOperator.IsFontCameraContinueShot())
                {
                    devicesCol._MainCameraOperator.CameraContinueShotControl(false);
                }
                if (devicesCol._SubCameraOperator.IsFontCameraContinueShot())
                {
                    devicesCol._SubCameraOperator.CameraContinueShotControl(false);
                }
            }

            for (int i = 0; i < gbx_station.Controls.Count; i++)
            {
                gbx_station.Controls[i]?.Dispose();
            }
        }
    }
}
