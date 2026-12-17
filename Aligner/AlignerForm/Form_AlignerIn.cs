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
    public partial class Form_AlignerIn : Form
    {
        public Form_AlignerIn()
        {
            InitializeComponent ();
            Init();
        }
        public Form_AlignerIn(ref CAlignerManage obj)
        {
            InitializeComponent ();
            m_Aligner = obj;
            Init();
        }

        private CAlignerManage m_Aligner = new CAlignerManage();

        AlignerParam globalParam = new AlignerParam();

      
      
        void Init()
        {
            if (comboBox_Size.Items.Count > 0)
                comboBox_Size.SelectedIndex = 0;

           
            switch (globalParam.m_WaferSize)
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
            if(comboBox_Type.Items.Count > 0)
            {
                comboBox_Type.SelectedIndex = 0;
            }
            switch(globalParam.m_WaferType)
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
            comboBox_PositionNum.Text = globalParam.m_OffsetPositionNum.ToString ();

            textBox_XOffset.Text = globalParam.m_XOffset.ToString ();
            textBox_YOffset.Text = globalParam.m_YOffset.ToString ();
            textBox_ROffset.Text = globalParam.m_ROffset.ToString ();

            checkBox_IsSetSpeed.Checked = globalParam.isSetSpeed;

            textBox_XSpeed.Text = globalParam.m_XSpeed.ToString();
            textBox_RSpeed.Text = globalParam.m_YSpeed.ToString();
            textBox_ZSpeed.Text = globalParam.m_ZSpeed.ToString();
            return;
        }

        private void button_WaferSet_Click(object sender, EventArgs e)
        {
            int nIndex = comboBox_Type.SelectedIndex + 1;
            globalParam.m_WaferType = (WaferType)nIndex;
            string strSize = comboBox_Size.Text;
            int nSize = int.Parse (strSize);
            globalParam.m_WaferSize = (WaferSize)nSize;
            string mes;
            if (!m_Aligner.SetParam(globalParam, out mes))
            {
                MessageBox.Show(mes);
            }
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

            globalParam.m_YOffset = y;
            globalParam.m_XOffset = x;
            globalParam.m_ROffset = r;
            globalParam.m_OffsetPositionNum = num;
            string mes;
            if (!m_Aligner.SetParam(globalParam, out mes))
            {
                MessageBox.Show(mes);
            }

        }

        private void button_Home_Click(object sender, EventArgs e)
        {
            if(DialogResult.OK == MessageBox.Show("是否回零", "提示", MessageBoxButtons.OKCancel))
            {
                string mes="";
                bool bret = m_Aligner._Aligner.GoHome (ref mes);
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
            m_Aligner._Aligner.StopDecelerate ();
        }

        private void button_Reset_Click(object sender, EventArgs e)
        {
            bool bret = m_Aligner._Aligner.RestError ();
            if (bret != true)
            {
                string strError = m_Aligner._Aligner.GetErrorStatus ();
                MessageBox.Show ("复位失败错误码::" + strError);
            }
        }

        private void button_VacuumOn_Click(object sender, EventArgs e)
        {
            //m_Aligner.VacuumOperate (true);
            bool bret = m_Aligner._Aligner.GetWaferState();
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
            m_Aligner._Aligner.VacuumOperate (false);
        }

        private void button_Align_Click(object sender, EventArgs e)
        {
            string mes = "";
            m_Aligner.SetParam(globalParam,out mes);
            bool bret = m_Aligner.Run();
            if(bret != true)
            {
                string strError = m_Aligner._Aligner.GetErrorStatus ();
                MessageBox.Show ("寻边失败错误码::" + strError);
            }
            else
            {
                MessageBox.Show ("寻边OK");
            }
        }

        private void Button2_Click(object sender, EventArgs e)
        {
            int xSpeed = 0, ySpeed = 0, rSpeed = 0, zSpeed = 0;
            bool bret = m_Aligner._Aligner.GetMotorSpeed(out xSpeed, out ySpeed, out rSpeed, out zSpeed);
            if(bret)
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

        private void Button1_Click(object sender, EventArgs e)
        {
            int xSpeed = 0, ySpeed = 0, rSpeed = 0, zSpeed = 0;
            int.TryParse(textBox_XSpeed.Text, out xSpeed);
            int.TryParse(textBox_RSpeed.Text, out rSpeed);
            int.TryParse(textBox_ZSpeed.Text, out zSpeed);
            globalParam.m_XSpeed = xSpeed;
            globalParam.m_YSpeed = xSpeed;
            globalParam.m_ZSpeed = zSpeed;
            globalParam.m_RSpeed = rSpeed;
            string mes = "";
            bool bret = m_Aligner.SetParam(globalParam,out mes);
            if(!bret)
            {
                MessageBox.Show("设置速度失败:"+mes);
            }
          
        }

        private void CheckBox_IsSetSpeed_CheckedChanged(object sender, EventArgs e)
        {
           globalParam.isSetSpeed = checkBox_IsSetSpeed.Checked;
            string mes = "";
            bool bret = m_Aligner.SetParam(globalParam, out mes);
            if (!bret)
            {
                MessageBox.Show("设置速度使能开关失败:" + mes);
            }
        }
    

        public void UpdateParam(AlignerParam Param)
        {
            globalParam = Param;
           // m_Aligner.UpdateRecipeParam(Param);
            Init();
        }
    }
}
