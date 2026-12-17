using CommunicationSerial;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Aligner.AlignerForm
{
    public partial class FormHGAligner : UserControl
    {
        public FormHGAligner(OldAligner oldAligner)
        {
            InitializeComponent();
            Aligner = oldAligner;
            Init();
        }

        OldAligner Aligner;

        AlignerParam alignerParam;
        void Init()
        {
            if (comboBox_Size.Items.Count > 0)
                comboBox_Size.SelectedIndex = 0;

            alignerParam = Aligner.mAlignerParam;
            switch (alignerParam.m_WaferSize)
            {
                case WaferSize.inch_2:
                    comboBox_Size.SelectedIndex = 0;
                    break;
                case WaferSize.inch_4:
                    comboBox_Size.SelectedIndex = 1;
                    break;
                case WaferSize.inch_5:
                    comboBox_Size.SelectedIndex = 2;
                    break;
                case WaferSize.inch_6:
                    comboBox_Size.SelectedIndex = 3;
                    break;
                case WaferSize.inch_8:
                    comboBox_Size.SelectedIndex = 4;
                    break;
                default:
                    break;
            }
            if (comboBox_Type.Items.Count > 0)
            {
                comboBox_Type.SelectedIndex = 0;
            }
            switch (alignerParam.m_WaferType)
            {
                case WaferType.notch:
                    comboBox_Type.SelectedIndex = 0;
                    break;
                case WaferType.flat:
                    comboBox_Type.SelectedIndex = 1;
                    break;
                default:
                    break;
            }
            if (comboBox_PositionNum.Items.Count > 0)
                comboBox_PositionNum.SelectedIndex = 0;
            comboBox_PositionNum.Text = alignerParam.m_OffsetPositionNum.ToString();

            textBox_XOffset.Text = alignerParam.m_XOffset.ToString();
            textBox_YOffset.Text = alignerParam.m_YOffset.ToString();
            textBox_ROffset.Text = alignerParam.m_ROffset.ToString();

            checkBox_IsSetSpeed.Checked = alignerParam.isSetSpeed;

            textBox_XSpeed.Text = alignerParam.m_XSpeed.ToString();
            textBox_RSpeed.Text = alignerParam.m_YSpeed.ToString();
            textBox_ZSpeed.Text = alignerParam.m_ZSpeed.ToString();

            CommunicationSerial.formSerial formSerial = new CommunicationSerial.formSerial(Aligner.m_serialManage);
            formSerial.Dock = DockStyle.Fill;
            formSerial.TopLevel = false;
            formSerial.FormBorderStyle = FormBorderStyle.None;
            formSerial.Show();
            gbx_serial.Controls.Add(formSerial);

            return;
        }

        private void button_WafferOffset_Click(object sender, EventArgs e)
        {
            string xOffset = textBox_XOffset.Text;
            string yOffset = textBox_YOffset.Text;
            string rOffset = textBox_ROffset.Text;
            string positionNum = comboBox_PositionNum.Text;

            double x = double.Parse(xOffset);
            double y = double.Parse(yOffset);
            double r = double.Parse(rOffset);
            int num = int.Parse(positionNum);

            alignerParam.m_YOffset = y;
            alignerParam.m_XOffset = x;
            alignerParam.m_ROffset = r;
            alignerParam.m_OffsetPositionNum = num;
            string mes;
            if (!Aligner.SetParam(alignerParam, out mes))
            {
                MessageBox.Show(mes);
            }
        }

        private void button_Home_Click(object sender, EventArgs e)
        {
            if (DialogResult.OK == MessageBox.Show("是否回零", "提示", MessageBoxButtons.OKCancel))
            {
                string mes = "";
                bool bret = Aligner.GoHome(ref mes);
                if (bret == true)
                {
                    MessageBox.Show("寻边器回零成功");
                }
                else
                {
                    MessageBox.Show(mes, "寻边器运动异常");
                }
            }
        }

        private void button_Stop_Click(object sender, EventArgs e)
        {
            Aligner.StopDecelerate();

        }

        private void button_Reset_Click(object sender, EventArgs e)
        {
            bool bret = Aligner.RestError();
            if (bret != true)
            {
                string strError = Aligner.GetErrorStatus();
                MessageBox.Show("复位失败错误码::" + strError);
            }
        }

        private void button_VacuumOn_Click(object sender, EventArgs e)
        {
            bool bret = Aligner.GetWaferState();
            if (bret == true)
            {
                MessageBox.Show("料片存在");
            }
            else
            {
                MessageBox.Show("料片不存在");
            }
        }

        private void button_VacuumOff_Click(object sender, EventArgs e)
        {
            Aligner.VacuumOperate(false);
        }

        private void button_Align_Click(object sender, EventArgs e)
        {
            string mes = "";
            Aligner.SetParam(alignerParam, out mes);
            bool bret = Aligner.Run();
            if (bret != true)
            {
                string strError = Aligner.GetErrorStatus();
                MessageBox.Show("寻边失败错误码::" + strError);
            }
            else
            {
                MessageBox.Show("寻边OK");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int xSpeed = 0, ySpeed = 0, rSpeed = 0, zSpeed = 0;
            bool bret = Aligner.GetMotorSpeed(out xSpeed, out ySpeed, out rSpeed, out zSpeed);
            if (bret)
            {
                textBox_XSpeed.Text = xSpeed.ToString();
                textBox_ZSpeed.Text = zSpeed.ToString();
                textBox_RSpeed.Text = rSpeed.ToString();
            }
            else
            {
                MessageBox.Show("获取速度失败");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int xSpeed = 0, ySpeed = 0, rSpeed = 0, zSpeed = 0;
            int.TryParse(textBox_XSpeed.Text, out xSpeed);
            int.TryParse(textBox_RSpeed.Text, out rSpeed);
            int.TryParse(textBox_ZSpeed.Text, out zSpeed);
            alignerParam.m_XSpeed = xSpeed;
            alignerParam.m_YSpeed = xSpeed;
            alignerParam.m_ZSpeed = zSpeed;
            alignerParam.m_RSpeed = rSpeed;
            string mes = "";
            bool bret = Aligner.SetParam(alignerParam, out mes);
            if (!bret)
            {
                MessageBox.Show("设置速度失败:" + mes);
            }
        }

        private void button_WaferSet_Click(object sender, EventArgs e)
        {
            string waferSize = comboBox_Size.Text;
            string wafertype = comboBox_Type.Text;

            switch (waferSize)
            {
                case "2":
                    alignerParam.m_WaferSize = WaferSize.inch_2;
                    break;
                case "4":
                    alignerParam.m_WaferSize = WaferSize.inch_4;
                    break;
                case "5":
                    alignerParam.m_WaferSize = WaferSize.inch_5;
                    break;
                case "6":
                    alignerParam.m_WaferSize = WaferSize.inch_6;
                    break;
                case "8":
                    alignerParam.m_WaferSize = WaferSize.inch_8;
                    break;
                default:
                    break;
            }

            switch (wafertype)
            {
                case "缺角":
                    alignerParam.m_WaferType = WaferType.notch;
                    break;
                case "平边":
                    alignerParam.m_WaferType = WaferType.flat; ;
                    break;
                default:
                    break;
            }
            string mes = "";
            bool bret = Aligner.SetParam(alignerParam, out mes);
            if (!bret)
            {
                MessageBox.Show("设置尺寸或类型失败:" + mes);
            }

        }

        private void but_clearerr_Click(object sender, EventArgs e)
        {
            
            if (Aligner.ClearError())
            {
                MessageBox.Show("清除报警失败，请尝试调试助手清除！" );
            }
        }
    }
}
