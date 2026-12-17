using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace D_AOISystem.Device.Aligner
{
    public partial class Form_Aligner : Form
    {
        public Form_Aligner()
        {
            InitializeComponent ();
            Init();
        }
        public Form_Aligner(ref CAlignerManage obj)
        {
            InitializeComponent ();
            m_Aligner = obj;
            Init();
        }

        private CAlignerManage m_Aligner = new CAlignerManage();

        public void UpdateSerial(CommunicationSerial.CSerialManage serial)
        {
            m_Aligner.SetSerialInstance (serial);
        }
        public void UpdateForm( ref CAlignerManage obj)
        {
            m_Aligner = obj;
            Init();
        }
        void Init()
        {
            if (comboBox_Size.Items.Count > 0)
                comboBox_Size.SelectedIndex = 0;
            switch(m_Aligner.m_WaferSize)
            {
                case CAlignerManage.WaferSize.inch_2:
                    comboBox_Size.SelectedIndex = 0;
                    break;
                case CAlignerManage.WaferSize.inch_4:
                    comboBox_Size.SelectedIndex = 1;
                    break;
                case CAlignerManage.WaferSize.inch_6:
                    comboBox_Size.SelectedIndex = 2;
                    break;
                case CAlignerManage.WaferSize.inch_8:
                    comboBox_Size.SelectedIndex = 3;
                    break;
                default:
                    //CAlignerManage.WaferSize wafersize = CAlignerManage.WaferSize.inch_0;
                    //m_Aligner.GetWaferSize (out wafersize);
                    //m_Aligner.m_WaferSize = wafersize;
                    //comboBox_Size.Text = ((int)m_Aligner.m_WaferSize).ToString ();
                    break;
            }
            if(comboBox_Type.Items.Count > 0)
            {
                comboBox_Type.SelectedIndex = 0;
            }
            switch(m_Aligner.m_WaferType)
            {
                case CAlignerManage.WaferType.notch:
                    comboBox_Type.SelectedIndex = 0;
                    break;
                case CAlignerManage.WaferType.flat:
                    comboBox_Type.SelectedIndex = 1;
                    break;
                default:
                    //CAlignerManage.WaferType wafertype = CAlignerManage.WaferType.None;
                    //m_Aligner.GetWaferType (out wafertype);
                    //m_Aligner.m_WaferType = wafertype;
                    //comboBox_Type.SelectedIndex = (int)(m_Aligner.m_WaferType) - 1;
                    break;
            }
            if (comboBox_PositionNum.Items.Count > 0)
                comboBox_PositionNum.SelectedIndex = 0;
            comboBox_PositionNum.Text = m_Aligner.m_OffsetPositionNum.ToString ();

            textBox_XOffset.Text = m_Aligner.m_XOffset.ToString ();
            textBox_YOffset.Text = m_Aligner.m_YOffset.ToString ();
            textBox_ROffset.Text = m_Aligner.m_ROffset.ToString ();
            //if(m_Aligner.GetSerialInstance() != null)
            //{
            //    if(m_Aligner.GetSerialInstance().m_IsOpen == true)
            //        m_Aligner.GetSerialInstance ().OpenSerial ();
            //}
            return;
        }

        private void button_WaferSet_Click(object sender, EventArgs e)
        {
            int nIndex = comboBox_Type.SelectedIndex;
            m_Aligner.m_WaferType = (CAlignerManage.WaferType)(nIndex + 1);

            string strSize = comboBox_Size.Text;
            int nSize = int.Parse (strSize);
            m_Aligner.m_WaferSize = (CAlignerManage.WaferSize)nSize;

            m_Aligner.SetWaferType (m_Aligner.m_WaferType);
            m_Aligner.SetWaferSize (m_Aligner.m_WaferSize);
        }

        private void button_WafferOffset_Click(object sender, EventArgs e)
        {
            string xOffset = textBox_XOffset.Text;
            string yOffset = textBox_YOffset.Text;
            string rOffset = textBox_ROffset.Text;
            string positionNum = comboBox_PositionNum.Text;

            double x = double.Parse (xOffset);
            double y = double.Parse (yOffset);
            double r = double.Parse (rOffset);
            int num = int.Parse (positionNum);

            m_Aligner.m_XOffset = x;
            m_Aligner.m_YOffset = y;
            m_Aligner.m_ROffset = r;
            m_Aligner.m_OffsetPositionNum = num;
            m_Aligner.SetParammeter (num, x, y, r);
        }

        private void button_Home_Click(object sender, EventArgs e)
        {
            if(DialogResult.OK == MessageBox.Show("是否回零", "提示", MessageBoxButtons.OKCancel))
            {
                string mes="";
                bool bret = m_Aligner.GoHome (ref mes);
                if(bret == true)
                {
                    MessageBox.Show("寻边器回零成功");
                }
                else
                {
                    MessageBox.Show(mes,"寻边器运动异常");
                }
            }
        }

        private void button_Stop_Click(object sender, EventArgs e)
        {
            m_Aligner.StopDecelerate ();
        }

        private void button_Reset_Click(object sender, EventArgs e)
        {
            bool bret = m_Aligner.Rest ();
            if (bret != true)
            {
                string strError = m_Aligner.GetErrorStatus ();
                MessageBox.Show ("复位失败错误码::" + strError);
            }
            else
            {
               // MessageBox.Show ("复位成功");
            }
        }

        private void button_ErrorRest_Click(object sender, EventArgs e)
        {
            m_Aligner.RestError ();
        }

        private void button_VacuumOn_Click(object sender, EventArgs e)
        {
            //m_Aligner.VacuumOperate (true);
            bool bret = m_Aligner.GetWaferState();
            if(bret == true)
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
            //m_Aligner.VacuumOperate (false);
        }

        private void button_Align_Click(object sender, EventArgs e)
        {
            bool bret =  m_Aligner.Align ();
            if(bret != true)
            {
                string strError = m_Aligner.GetErrorStatus ();
                MessageBox.Show ("寻边失败错误码::" + strError);
            }
            else
            {
                MessageBox.Show ("寻边OK");
            }
        }

        private void button_Serial_Click(object sender, EventArgs e)
        {
            CommunicationSerial.CSerialManage serialManage = null;
            if (m_Aligner.GetSerialInstance() == null)
           {
               serialManage = new CommunicationSerial.CSerialManage ();               
            }
            else
            {
                serialManage = m_Aligner.GetSerialInstance ();
            }
            CommunicationSerial.formSerial form = new CommunicationSerial.formSerial (serialManage);
            form.ShowDialog ();
            m_Aligner.SetSerialInstance (form.serial);
        }

        private void button_Offset_Click(object sender, EventArgs e)
        {
            bool bret = m_Aligner.AlignAndMoveSpecifyPositonInternal ();
            if (bret == false)
            {
                string strError = m_Aligner.GetErrorStatus ();
                MessageBox.Show ("寻边失败错误码::" + strError);
            }
            else
            {
                MessageBox.Show ("寻边OK");
            }
        }
    }
}
