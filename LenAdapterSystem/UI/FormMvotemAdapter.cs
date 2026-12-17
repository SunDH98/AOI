using LenAdapterSystem.Adapters;
using LenAdapterSystem.Model;
using Mvotem.Melt.Communicate.Command;
using Mvotem.Melt.Communicate.Contract;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LenAdapterSystem.UI
{
    public partial class FormMvotemAdapter : Form
    {
        public FormMvotemAdapter(BaseAdapter baseAdapter)
        {
            InitializeComponent();
            if (baseAdapter is MvotemAdapter)
            {
                mvotemAdapter = (MvotemAdapter)baseAdapter;

                Init();
            }
        }

        MvotemAdapter mvotemAdapter;
        CancellationTokenSource cancellationTokenSource;
        void Init()
        {
            SerialPort.GetPortNames().ToList().ForEach(portName =>
            {
                cbx_com.Items.Add(portName);
            });

            cbx_com.SelectedItem = mvotemAdapter.GetParam().PortName;
            cbx_bund.SelectedItem = mvotemAdapter.GetParam().BaudRate;

        }

        private void btn_reset_Click(object sender, EventArgs e)
        {
            mvotemAdapter?.MotorRest();
        }



        private void btn_switchChannel_Click(object sender, EventArgs e)
        {
            if (cbxChannel.SelectedIndex != -1)
            {

                if (!mvotemAdapter.ChangeToHole(cbxChannel.SelectedIndex + 1) || !mvotemAdapter.JuagePos(cbxChannel.SelectedIndex + 1))
                {
                    //MessageBox.Show("切换孔位失败！！");
                }

            }
        }
        private void btn_setPosition_Click(object sender, EventArgs e)
        {
            if (cbxChannel.SelectedIndex != -1 && tslbl_curPosition.Text != string.Empty)
            {
                string curPosition = tslbl_curPosition.Text.Substring(6);//
                if (!mvotemAdapter.SetHolePositions(cbxChannel.SelectedIndex, Convert.ToInt32(curPosition)))
                {
                    MessageBox.Show("设置孔位失败！！");
                }
            }
        }
        private void btnConnect_Click(object sender, EventArgs e)
        {
            mvotemAdapter.GetParam().PortName = cbx_com.SelectedItem.ToString();
            mvotemAdapter.GetParam().BaudRate = cbx_bund.SelectedItem.ToString();

            if (mvotemAdapter?.Connect() == false)
            {
                MessageBox.Show("连接失败！！");
            }
            if (mvotemAdapter.GetDeviceInfo(out AdapterDeviceInfo deviceInfo))
            {
                switch (deviceInfo.AdapterNumType)
                {
                    case Enums.AdapterNumType.TwoHole:
                        for (int i = 0; i < 2; i++)
                        {
                            cbxChannel.Items.Add(i + 1);
                        }
                        break;
                    case Enums.AdapterNumType.ThreeHole:
                        for (int i = 0; i < 3; i++)
                        {
                            cbxChannel.Items.Add(i + 1);
                        }
                        break;
                    case Enums.AdapterNumType.FourHole:
                        for (int i = 0; i < 4; i++)
                        {
                            cbxChannel.Items.Add(i + 1);
                        }
                        break;
                    case Enums.AdapterNumType.FiveHole:
                        for (int i = 0; i < 5; i++)
                        {
                            cbxChannel.Items.Add(i + 1);
                        }
                        break;
                    default:
                        break;
                }
            }

        }
        private void btnDisConnect_Click(object sender, EventArgs e)
        {
            if (mvotemAdapter?.Disconnect() == false)
            {
                MessageBox.Show("断开失败！！");
            }
        }

        private void btn_motorEnable_Click(object sender, EventArgs e)
        {
            if (mvotemAdapter?.Enable() == false)
            {
                MessageBox.Show("启用使能失败！！");
            }
        }

        private void btn_motorDisable_Click(object sender, EventArgs e)
        {
            if (mvotemAdapter?.Disable() == false)
            {
                MessageBox.Show("断开使能失败！！");
            }
        }

        private void btn_readMotorParam_Click(object sender, EventArgs e)
        {
            MotorParam motorParam = null;
            if (mvotemAdapter?.GetMotorParam(out motorParam) == true)
            {
                txt_speed.Text = motorParam.Speed.ToString();
                txt_acc.Text = motorParam.Acceleration.ToString();
                txt_positiveLimit.Text = motorParam.PositiveLimitSoft.ToString();
                txt_negativeLimit.Text = motorParam.NegativeLimitSoft.ToString();
            }
        }

        private void btn_setMotorParam_Click(object sender, EventArgs e)
        {
            MotorParam motorParam = new MotorParam();
            motorParam.Speed = Convert.ToInt32(txt_speed.Text);
            motorParam.Acceleration = Convert.ToInt32(txt_acc.Text);
            motorParam.PositiveLimitSoft = Convert.ToInt32(txt_positiveLimit.Text);
            motorParam.NegativeLimitSoft = Convert.ToInt32(txt_negativeLimit.Text);
            if (mvotemAdapter?.SetMotorParam(motorParam) == false)
            {
                MessageBox.Show("设置电机参数失败！！");
            }
        }

        private void FormMvotemAdapter_Load(object sender, EventArgs e)
        {

            if (cancellationTokenSource != null)
            {
                cancellationTokenSource.Dispose();
            }
            cancellationTokenSource = new CancellationTokenSource();
            Task.Run(() =>
            {
                //获取设备状态
                while (!cancellationTokenSource.IsCancellationRequested)
                {
                    if (!this.IsHandleCreated) return;//
                    mvotemAdapter.GetDeviceState(out AdapterDeviceState _axisStatus);
                    if (_axisStatus != null)
                    {
                        try
                        {
                            this.BeginInvoke(new Action(() =>
                            {
                                if (_axisStatus.AxisEnable)
                                {
                                    tslbl_motorEnablestate.BackColor = Color.Green;
                                }
                                else
                                {
                                    tslbl_motorEnablestate.BackColor = Color.Red;
                                }
                                if (_axisStatus.AxisError)
                                {
                                    tslbl_motorState.BackColor = Color.Red;
                                }
                                else
                                {
                                    tslbl_motorState.BackColor = Color.Green;
                                }
                                if (_axisStatus.AxisNegativeLimit)
                                {
                                    tslbl_motorNegativeLimit.BackColor = Color.Red;
                                }
                                else
                                {
                                    tslbl_motorNegativeLimit.BackColor = Color.Green;
                                }
                                if (_axisStatus.AxisPositiveLimit)
                                {
                                    tslbl_motorPositiveLimit.BackColor = Color.Red;
                                }
                                else
                                {
                                    tslbl_motorPositiveLimit.BackColor = Color.Green;
                                }

                                tslbl_curPosition.Text = "当前轴位置:" + _axisStatus.AxisCurrentPos.ToString();
                                tslbl_connectState.BackColor = Color.Green;
                            }));
                        }
                        catch (Exception)
                        {
                        }


                    }
                    else
                    {
                        try
                        {
                            this.BeginInvoke(new Action(() =>
                            {
                                tslbl_motorEnablestate.BackColor = Color.Red;
                                tslbl_motorState.BackColor = Color.Red;
                                tslbl_motorNegativeLimit.BackColor = Color.Red;
                                tslbl_motorPositiveLimit.BackColor = Color.Red;
                                tslbl_curPosition.Text = "Error:NoPosition";
                                tslbl_connectState.BackColor = Color.Red;
                            }));
                        }
                        catch (Exception)
                        {
                        }

                    }

                    Task.Delay(1000, cancellationTokenSource.Token).Wait();
                }
            });



        }

        private void btn_readMotorParam_Click_1(object sender, EventArgs e)
        {
            mvotemAdapter.GetMotorParam(out MotorParam _motorParam);
            if (_motorParam != null)
            {
                this.BeginInvoke(new Action(() =>
                {
                    txt_speed.Text = _motorParam.Speed.ToString();
                    txt_acc.Text = _motorParam.Acceleration.ToString();
                    txt_negativeLimit.Text = _motorParam.NegativeLimitSoft.ToString();
                    txt_positiveLimit.Text = _motorParam.PositiveLimitSoft.ToString();
                }));
            }
        }

        private void btn_setMotorParam_Click_1(object sender, EventArgs e)
        {
            MotorParam motorParam = new MotorParam();
            motorParam.Speed = Convert.ToInt32(txt_speed.Text);
            motorParam.Acceleration = Convert.ToInt32(txt_acc.Text);
            motorParam.NegativeLimitSoft = Convert.ToInt32(txt_negativeLimit.Text);
            motorParam.PositiveLimitSoft = Convert.ToInt32(txt_positiveLimit.Text);

            if (!mvotemAdapter.SetMotorParam(motorParam))
            {
                MessageBox.Show("保存参数失败!");
            }

        }


        private void btn_moveAbs_Click(object sender, EventArgs e)
        {
            mvotemAdapter.ABSMove(Convert.ToInt32(txt_Point.Text));
        }

        private void btn_moveRelative_Click(object sender, EventArgs e)
        {
            mvotemAdapter.RelativeMove(Convert.ToInt32(nud_moveDistance.Value));

        }

        private void button2_Click(object sender, EventArgs e)
        {
            mvotemAdapter.ABSMove(Convert.ToInt32(txt_Point.Text));
        }

        private void FormMvotemAdapter_FormClosing(object sender, FormClosingEventArgs e)
        {
            cancellationTokenSource.Cancel();
            Thread.Sleep(1000);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int[] _channelPos = null;
            mvotemAdapter.GetPositions(out _channelPos);
            Pos_One.Text = _channelPos[0].ToString();
            Pos_Tow.Text = _channelPos[1].ToString();
            Pos_Three.Text = _channelPos[2].ToString();
            Pos_Frou.Text = _channelPos[3].ToString();
        }
    }
}
